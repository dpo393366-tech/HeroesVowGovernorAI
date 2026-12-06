using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.AI;

public sealed partial class StrategicSupport
{
    static ConfigEntry<bool> autoSupply;
    static ConfigEntry<float> supplyCover,supplyBuffer,supplyMaxTravel;
    sealed class FoodWatch {
        public Wo_DeployTeamCtrl Team;public int Id;public double NativeBurn;public SupplyObservation Trend=new();
    }
    sealed class FoodOrder {
        public FoodWatch Watch;public DPEPLODJFLG City;public string CityId,Faction;
        public int Amount;public double Due,RouteSeconds,CoverSeconds;public Vector3 Destination;public Wo_TransportTeamCtrl Convoy;
    }
    sealed class FoodBattle {
        public BKEDHFGELMK War;public string Name;public bool Direct;public double Next,Last;
        public readonly Dictionary<IntPtr,FoodWatch> Watches=new();public SupplyObservation DefenseTrend=new();
        public readonly List<FoodOrder> Orders=new();
        public readonly int[] Cursor=new int[2];
        public readonly double[] NextDecision={double.NegativeInfinity,double.NegativeInfinity};
        public readonly int[] DecisionPeriod=new int[2];
        public readonly long[] IncomingStamp=new long[2];
    }
    static readonly Dictionary<IntPtr,FoodBattle> foodBattles=new();
    static bool foodBusy;
    void ConfigureSupply()
    {
        autoSupply=Config.Bind("BattleSupply","Enabled",true,"Predict and deliver food from same-faction cities, including player armies. Native physical convoys debit cargo on departure, travel on the map and credit the recipient only at physical arrival.");
        supplyCover=Config.Bind("BattleSupply","CoverageSeconds",120f,new ConfigDescription("Target food endurance at arrival, in normal-speed simulation seconds.",new AcceptableValueRange<float>(30,600)));
        supplyBuffer=Config.Bind("BattleSupply","EarlyRequestSeconds",30f,new ConfigDescription("Request before predicted exhaustion by ETA plus this safety buffer.",new AcceptableValueRange<float>(10,120)));
        supplyMaxTravel=Config.Bind("BattleSupply","MaxTravelSeconds",600f,new ConfigDescription("Longest accepted supply route including preparation time.",new AcceptableValueRange<float>(30,1800)));
    }
    static void ResetSupply(){foodBattles.Clear();foodLedger.Clear();directDefenseCargo.Clear();directDefenseWar=IntPtr.Zero;defenseScanAt=-1;}
    static void ForgetSupply(BKEDHFGELMK war){if(war!=null){if(foodBattles.TryGetValue(war.Pointer,out var b)&&b.Orders.Count>0)Note($"supply-reset war={b.Name} reason=battle-ended pending={b.Orders.Count}");foodBattles.Remove(war.Pointer);}}
    static long ReservedFood(string id,FoodOrder except=null)
    {
        return 0; // Cargo has already left the city in a native saved convoy.
    }
    static long CityFoodFloor(DPEPLODJFLG city,string faction)
    {
        long soldiers=0;var troops=city.AMPFPDCFKML.PBJLDMLAPFH;
        if(troops!=null)foreach(var t in troops)if(t!=null)soldiers+=Math.Max(0,t.CMHBAAEHCPF);
        bool front=false;
        if(city.PPDFGFECLKN!=null)foreach(var n in city.PPDFGFECLKN)
            if(n?.AMPFPDCFKML!=null&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(faction,out var own)&&War(own,n.AMPFPDCFKML.FCCCAEMCIEL)){front=true;break;}
        return Math.Max(10000,soldiers*(front?60L:30L));
    }
    static bool SafeFoodCity(DPEPLODJFLG c,string faction)
    {
        if(c?.AMPFPDCFKML?.FCCCAEMCIEL!=faction||c.NPKOEOFGNCK())return false;
        if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(faction,out var owner)||owner==null)return false;
        if(JCCFMNEPIHL.NHMPIFHGAEK!=null)foreach(var kv in JCCFMNEPIHL.NHMPIFHGAEK){var t=kv.Value;
            if(t&&War(owner,t.m_belongPower)&&(t.m_targetCity==c.GNBJMIDPNMF||t.m_warInfo?.OMPCBHNDCGN?.GNBJMIDPNMF==c.GNBJMIDPNMF))return false;
        }
        return true;
    }
    static int FoodSpare(DPEPLODJFLG c,string faction,FoodOrder except=null)
        =>SafeFoodCity(c,faction)?SupplyPolicy.Available(c.AMPFPDCFKML.CJOMACINGIP,CityFoodFloor(c,faction),ReservedFood(c.GNBJMIDPNMF,except)):0;
    static bool FoodMember(FoodBattle b,FoodWatch watch)
    {
        var t=watch.Team;if(!t||t.m_id!=watch.Id||!Same(t.m_warInfo,b.War)||t.GetSoldierNum(false)<=0)return false;
        if(b.War.DJCAONNAOAG!=b.Name||b.War.CAEGJINKHHG==null)return false;
        foreach(var group in b.War.CAEGJINKHHG)if(group!=null)foreach(var member in group)
            if(member&&member.Pointer==t.Pointer&&member.m_id==watch.Id)return true;
        return false;
    }
    static bool SupplyRoute(DPEPLODJFLG city,BKEDHFGELMK war,string faction,out double eta)
    {
        eta=double.PositiveInfinity;
        double speed=Wo_TransportTeamCtrl.GetMoveSpeed(faction);
        if(!double.IsFinite(speed)||speed<=0)return false;
        if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(faction,out var owner)||owner==null)return false;
        if(!ReliefPath(city.BKBGONADDJA,war.HBDCHNBAMFL,owner,BattleTransitRegion(war,owner),false,out _,out double length))return false;
        eta=10+length/speed;
        return double.IsFinite(eta)&&eta<=supplyMaxTravel.Value;
    }
    // 자국 공급 후보를 먼저 평가한다. 동맹 수송은 실물 화물을 사용하고 도착 때 재검증한다.
    static bool TryAllyCargo(FoodBattle b,FoodWatch watch,SupplyForecast forecast,double safety){
        var t=watch.Team;string ally=t.m_belongPower;
        if(!FoodMember(b,watch)||b.Orders.Count>=16||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(ally,out var recipient)||recipient?.LJLGEILIFKP==null)return false;
        int side=WarSide(b.War,ally);if(side<0)return false;string foe=b.War.MALCGFIEDGL[1-side];
        if(b.Orders.Any(o=>o.Convoy&&o.Watch?.Team?.m_belongPower==ally&&o.Faction!=ally))return false;
        int probes=0;
        foreach(var link in recipient.LJLGEILIFKP){
            string id=link.Key;
            if(link.Value?.PAEABACMIMN!=EENMIPKGEJO.Ally||!AllyCargoAllowed(id,t)||!DayReady("aid-food:"+id,5)||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(id,out var f)||HomeFirst(f,AttackTeams()))continue;
            foreach(var c in ProtectedCities(f).OrderBy(c=>Vector3.Distance(c.BKBGONADDJA,b.War.HBDCHNBAMFL))){
                if(!AidBase(c,f,foe))continue;
                int spare=FoodSpare(c,id)/4;if(spare<=0)continue;
                if(++probes>2)return false;
                if(!SupplyRoute(c,b.War,id,out double eta))continue;
                int amount=forecast.Shipment(eta+5+Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()),supplyCover.Value,safety,spare);
                if(amount<=0)continue;
                var order=new FoodOrder{Watch=watch,City=c,CityId=c.GNBJMIDPNMF,Faction=id,Amount=amount,Due=b.Last+eta,RouteSeconds=eta,Destination=b.War.HBDCHNBAMFL};
                if(!DispatchFoodConvoy(b,order))continue;
                b.Orders.Add(order);DayReady("aid-food:"+id,0,true);
                Note($"ally-supply donor={id} ally={ally} source={c.GNBJMIDPNMF} team={t.m_id} convoy={order.Convoy.m_id} food={amount} eta={eta:F1}");return true;
            }
        }
        return false;
    }
    static void SupplyTick(BKEDHFGELMK war,double now,bool direct)
    {
        if(!autoSupply.Value){ResetSupply();return;}
        if(foodBusy||war==null||!double.IsFinite(now)||war.MALCGFIEDGL==null||war.MALCGFIEDGL.Length!=2||war.CAEGJINKHHG==null)return;
        foodBusy=true;
        try{
            if(!foodBattles.TryGetValue(war.Pointer,out var b)||b.Name!=war.DJCAONNAOAG||b.Direct!=direct||now<b.Last)
                {if(b!=null&&b.Orders.Count>0)Note($"supply-reset war={b.Name} reason=identity-mode-or-clock pending={b.Orders.Count} previousClock={b.Last:F1} clock={now:F1}");foodBattles[war.Pointer]=b=new FoodBattle{War=war,Name=war.DJCAONNAOAG,Direct=direct};}
            b.Last=now;if(now<b.Next)return;b.Next=now+5;
            var incoming=IncomingFood(war,direct);
            var seen=new HashSet<IntPtr>();var requests=new List<FoodWatch>();bool assessDefense=false;var defenseCity=DefenseSupplyCity(war,war.MALCGFIEDGL[1]);
            for(int side=0;side<Math.Min(2,war.CAEGJINKHHG.Length);side++){
                var group=war.CAEGJINKHHG[side];if(group==null)continue;
                string sideFaction=war.MALCGFIEDGL[side];int period=DecisionDays(sideFaction);
                long stamp=IncomingFoodStamp(incoming,sideFaction);
                bool assess=b.DecisionPeriod[side]!=period||now>=b.NextDecision[side]||b.IncomingStamp[side]!=stamp;b.IncomingStamp[side]=stamp;
                if(assess){b.DecisionPeriod[side]=period;b.NextDecision[side]=now+DecisionInterval(sideFaction,5);}
                foreach(var t in group){if(!t||!Same(t.m_warInfo,war)||t.m_belongPower!=war.MALCGFIEDGL[side]||!seen.Add(t.Pointer))continue;
                    if(!b.Watches.TryGetValue(t.Pointer,out var watch)||watch.Id!=t.m_id)b.Watches[t.Pointer]=watch=new FoodWatch{Team=t,Id=t.m_id};
                    int food=t.GetFood(),dailyFood=Math.Max(0,t.GetOneDayFood());double nativeBurn=dailyFood/Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD());
                    int previousFood=watch.Trend.Food;double sampleSeconds=now-watch.Trend.Time;
                    bool sampled=watch.Trend.Samples>0;bool demandChanged=sampled&&nativeBurn>watch.NativeBurn+.001;watch.NativeBurn=nativeBurn;
                    watch.Trend.Sample(now,food,t.GetSoldierNum(false),t.GetMorale(),nativeBurn);
                    if(Gate("supply-watch:"+t.m_id,30))Note($"supply-watch war={b.Name} team={t.m_id} food={food} soldiers={watch.Trend.Soldiers} nativeDailyFood={dailyFood} nativeBurn={nativeBurn:F2}/s measuredBurn={watch.Trend.Burn:F2}/s netFoodChange={(sampled?food-previousFood:0)} sampleSimulationSeconds={sampleSeconds:F1} morale={watch.Trend.Morale} attribution=net-sample-not-strategy-proof");
                    if((assess||demandChanged)&&watch.Trend.Soldiers>0){if(side==1&&defenseCity!=null)assessDefense=true;else requests.Add(watch);}
                }
            }
            var obsolete=new List<IntPtr>();foreach(var p in b.Watches)if(!seen.Contains(p.Key))obsolete.Add(p.Key);foreach(var key in obsolete)b.Watches.Remove(key);
            ObservePhysicalSupplies(b,now);
            if(assessDefense)DefenseSupplyTick(b,defenseCity,incoming);
            var forecasts=new Dictionary<FoodWatch,SupplyForecast>();
            foreach(var watch in requests)forecasts[watch]=FoodForecast(b,watch,now,incoming);
            double horizon=supplyMaxTravel.Value+supplyBuffer.Value+20;
            requests.Sort((a,z)=>forecasts[a].EmptyAt(horizon).CompareTo(forecasts[z].EmptyAt(horizon)));
            // Bounded path work per assessment, across both sides. Requests do not require troop losses.
            int routes=0,ordered=0;var sideRoutes=new int[2];
            foreach(var watch in requests){if(routes>=6||ordered>=2||b.Orders.Count>=16)break;
                string faction=watch.Team.m_belongPower;int side=war.MALCGFIEDGL[0]==faction?0:1;
                double safety=supplyBuffer.Value+DecisionInterval(faction,5)+Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD());
                var forecast=forecasts[watch];double emptyAt=forecast.EmptyAt(supplyMaxTravel.Value+safety);
                if(sideRoutes[side]>=3||emptyAt>supplyMaxTravel.Value+safety)continue;
                var cities=new List<DPEPLODJFLG>();foreach(var kv in AKPDLMELHJO.GLCKKGJNMFO)if(kv.Value?.AMPFPDCFKML?.FCCCAEMCIEL==faction)cities.Add(kv.Value);
                cities=cities.Select(c=>(City:c,Eta:SupplyRank(c,war,faction))).Where(x=>double.IsFinite(x.Eta)).OrderBy(x=>x.Eta).Select(x=>x.City).ToList();
                FoodOrder best=null;double bestEta=double.PositiveInfinity;int inspected=0;
                for(int j=0;j<cities.Count&&routes<6&&sideRoutes[side]<3&&inspected<3;j++){
                    var city=cities[j];int spare=FoodSpare(city,faction);if(spare<=0)continue;
                    routes++;sideRoutes[side]++;inspected++;if(!SupplyRoute(city,war,faction,out double eta)){RememberSupplyRoute(city,war,faction,double.PositiveInfinity);continue;}RememberSupplyRoute(city,war,faction,eta);
                    int amount=forecast.Shipment(eta+5+Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()),supplyCover.Value,safety,spare);
                    // Starvation itself causes accelerating losses. Do not turn
                    // that symptom into a permanent denial of food. Delivery
                    // revalidates the living recipient and returns cargo if gone.
                    if(eta>=bestEta)continue;
                    bestEta=eta;best=new FoodOrder{Watch=watch,City=city,CityId=city.GNBJMIDPNMF,Faction=faction,Amount=amount,Due=now+eta,RouteSeconds=eta,CoverSeconds=Math.Max(supplyCover.Value,eta+safety),Destination=war.HBDCHNBAMFL};
                }
                if(cities.Count>0)b.Cursor[side]=(b.Cursor[side]+Math.Max(1,inspected))%cities.Count;
                if(best==null||best.Amount<=0){if(TryAllyCargo(b,watch,forecast,safety)){ordered++;continue;}if(Gate("supply-unfilled:"+watch.Id,30))Note($"supply-unfilled war={b.Name} team={watch.Id} food={watch.Trend.Food} rankedSources={cities.Count} inspected={inspected} routesUsed={sideRoutes[side]} burn={watch.Trend.Burn:F2} soldierLoss={watch.Trend.Loss:F2} reason={(cities.Count==0?"no-ready-safe-source-route":best!=null&&best.Amount<=0?"pending-covered-or-not-due":"source-policy-or-route-rejected")}");continue;}if(!DispatchFoodConvoy(b,best))continue;b.Orders.Add(best);ordered++;
                Note($"supply-request war={b.Name} team={watch.Id} source={best.CityId} food={best.Amount} eta={bestEta:F1}s projectedEmpty={emptyAt:F1}s incomingArmies={incoming.Count(x=>x.Faction==faction)} pendingForArmy={b.Orders.Count(o=>ReferenceEquals(o.Watch,watch))} safeArrival={bestEta+5+Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD())<emptyAt} coverSeconds={best.CoverSeconds:F1} endurance={watch.Trend.Food/Math.Max(.001,watch.Trend.Burn):F1}s morale={watch.Trend.Morale} moraleLoss={watch.Trend.MoraleLoss:F3}/s soldierLoss={watch.Trend.Loss:F3}/s");
            }
        }catch(Exception e){Error(e);}finally{foodBusy=false;}
    }
}
