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
        public Wo_DeployTeamCtrl Team;public int Id;public SupplyObservation Trend=new();
    }
    sealed class FoodOrder {
        public FoodWatch Watch;public DPEPLODJFLG City;public string CityId,Faction;
        public int Amount;public double Due,RouteSeconds;public Vector3 Destination;
    }
    sealed class FoodBattle {
        public BKEDHFGELMK War;public string Name;public bool Direct;public double Next,Last;
        public readonly Dictionary<IntPtr,FoodWatch> Watches=new();
        public readonly List<FoodOrder> Orders=new();
        public readonly int[] Cursor=new int[2];
        public readonly double[] NextDecision={double.NegativeInfinity,double.NegativeInfinity};
        public readonly int[] DecisionPeriod=new int[2];
    }
    static readonly Dictionary<IntPtr,FoodBattle> foodBattles=new();
    static bool foodBusy;
    void ConfigureSupply()
    {
        autoSupply=Config.Bind("BattleSupply","Enabled",true,"Predict and deliver food from same-faction cities, including player armies. Timed reservations; city debit and army credit commit together at arrival. No physical convoy object.");
        supplyCover=Config.Bind("BattleSupply","CoverageSeconds",120f,new ConfigDescription("Target food endurance at arrival, in normal-speed simulation seconds.",new AcceptableValueRange<float>(30,600)));
        supplyBuffer=Config.Bind("BattleSupply","EarlyRequestSeconds",30f,new ConfigDescription("Request before predicted exhaustion by ETA plus this safety buffer.",new AcceptableValueRange<float>(10,120)));
        supplyMaxTravel=Config.Bind("BattleSupply","MaxTravelSeconds",600f,new ConfigDescription("Longest accepted supply route including preparation time.",new AcceptableValueRange<float>(30,1800)));
    }
    static void ResetSupply(){foodBattles.Clear();foodLedger.Clear();}
    static void ForgetSupply(BKEDHFGELMK war){if(war!=null){if(foodBattles.TryGetValue(war.Pointer,out var b)&&b.Orders.Count>0)Note($"supply-reset war={b.Name} reason=battle-ended pending={b.Orders.Count}");foodBattles.Remove(war.Pointer);}}
    static long ReservedFood(string id,FoodOrder except=null)
    {
        long n=0;foreach(var b in foodBattles.Values)foreach(var o in b.Orders)
            if(!ReferenceEquals(o,except)&&o.CityId==id)n+=o.Amount;
        return n;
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
    static void SupplyTick(BKEDHFGELMK war,double now,bool direct)
    {
        if(!autoSupply.Value){ResetSupply();return;}
        if(foodBusy||war==null||!double.IsFinite(now)||war.MALCGFIEDGL==null||war.MALCGFIEDGL.Length!=2||war.CAEGJINKHHG==null)return;
        foodBusy=true;
        try{
            if(!foodBattles.TryGetValue(war.Pointer,out var b)||b.Name!=war.DJCAONNAOAG||b.Direct!=direct||now<b.Last)
                {if(b!=null&&b.Orders.Count>0)Note($"supply-reset war={b.Name} reason=identity-mode-or-clock pending={b.Orders.Count} previousClock={b.Last:F1} clock={now:F1}");foodBattles[war.Pointer]=b=new FoodBattle{War=war,Name=war.DJCAONNAOAG,Direct=direct};}
            b.Last=now;if(now<b.Next)return;b.Next=now+5;
            // Each queued quantity is only a reservation. Cancellation, loading another save,
            // leaving battle, or a mode change cannot lose/duplicate food. Native city expenses
            // can consume reservations, so delivery revalidates current stock and defense needs.
            bool delivered=false;var deferredCredits=new HashSet<IntPtr>();
            for(int i=b.Orders.Count-1;i>=0;i--){var o=b.Orders[i];
                string invalid=null;
                if(!FoodMember(b,o.Watch))invalid="army-left-or-recycled";
                else if(o.Watch.Team.m_belongPower!=o.Faction)invalid="army-owner-changed";
                AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.CityId,out var current);
                if(invalid==null&&(current==null||current.Pointer!=o.City.Pointer))invalid="source-replaced";
                if(invalid==null&&!SafeFoodCity(current,o.Faction))invalid="source-unsafe-or-owner-changed";
                if(invalid==null&&Vector3.Distance(o.Destination,war.HBDCHNBAMFL)>5)invalid="battle-moved";
                if(invalid!=null){Note($"supply-cancel war={b.Name} team={o.Watch.Id} source={o.CityId} reason={invalid} remainingSeconds={o.Due-now:F1}");b.Orders.RemoveAt(i);continue;}
                if(now<o.Due){
                    if(o.Watch.Team.GetFood()<=0&&Gate("supply-pending-empty:"+o.Watch.Id,20))Note($"supply-pending-empty war={b.Name} team={o.Watch.Id} source={o.CityId} reserved={o.Amount} remainingSimulationSeconds={o.Due-now:F1} originalEta={o.RouteSeconds:F1}");
                    continue;
                }
                // A changed territorial route invalidates the order instead of teleporting cargo.
                if(!SupplyRoute(current,war,o.Faction,out double currentRoute)){RememberSupplyRoute(current,war,o.Faction,double.PositiveInfinity);Note($"supply-cancel war={b.Name} team={o.Watch.Id} source={o.CityId} reason=route-unavailable");b.Orders.RemoveAt(i);continue;}
                // A newly opened detour or slower transport cannot retain the
                // old shorter ETA. Faster routes never create an early delivery.
                if(currentRoute>o.RouteSeconds+.01){o.Due+=currentRoute-o.RouteSeconds;o.RouteSeconds=currentRoute;Note($"supply-detour war={b.Name} team={o.Watch.Id} source={o.CityId} remainingSimulationSeconds={o.Due-now:F1} newEta={currentRoute:F1}");if(now<o.Due)continue;}
                var team=o.Watch.Team;int beforeFood=Math.Max(0,team.GetFood());
                double burn=Math.Max(o.Watch.Trend.Burn,Math.Max(0,team.GetOneDayFood())/Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()));
                int need=(int)Math.Clamp(Math.Ceiling(burn*supplyCover.Value-beforeFood),0,int.MaxValue);
                int amount=Math.Min(o.Amount,Math.Min(need,Math.Min(FoodSpare(current,o.Faction,o),int.MaxValue-beforeFood)));
                b.Orders.RemoveAt(i); // Remove before credit; a callback/retry cannot credit twice.
                if(amount<=0){Note($"supply-no-credit war={b.Name} team={o.Watch.Id} source={o.CityId} need={need} spare={FoodSpare(current,o.Faction,o)} food={beforeFood}");continue;}
                int stock=current.AMPFPDCFKML.CJOMACINGIP;
                current.AMPFPDCFKML.CJOMACINGIP=stock-amount;
                Exception creditError=null;
                try{team.AddFood(amount);}catch(Exception e){creditError=e;}
                // A native callback can throw AFTER changing army food, or clamp
                // the credit. Reconcile observed delivery rather than blindly
                // refunding the entire debit and duplicating already delivered food.
                int credited=(int)Math.Clamp((long)team.GetFood()-beforeFood,0,amount);
                int refund=amount-credited;
                if(refund>0)current.AMPFPDCFKML.CJOMACINGIP=(int)Math.Min(int.MaxValue,(long)current.AMPFPDCFKML.CJOMACINGIP+refund);
                if(credited>0){o.Watch.Trend.Credit(credited);delivered=true;}
                if(creditError!=null||credited<amount)deferredCredits.Add(team.Pointer);
                if(creditError!=null)Error(creditError);
                Note($"supply-arrive war={b.Name} team={o.Watch.Id} source={o.CityId} food={credited} cityRemaining={current.AMPFPDCFKML.CJOMACINGIP} delayedSeconds={Math.Max(0,now-o.Due):F1} creditException={creditError!=null}");
            }
            if(delivered&&direct&&IsDirect(war)&&Wa_Controller.m_battleUI!=null)Wa_Controller.RefreshFoodUI();
            var seen=new HashSet<IntPtr>();var requests=new List<FoodWatch>();
            for(int side=0;side<Math.Min(2,war.CAEGJINKHHG.Length);side++){
                var group=war.CAEGJINKHHG[side];if(group==null)continue;
                string sideFaction=war.MALCGFIEDGL[side];int period=DecisionDays(sideFaction);
                bool assess=b.DecisionPeriod[side]!=period||now>=b.NextDecision[side];
                if(assess){b.DecisionPeriod[side]=period;b.NextDecision[side]=now+DecisionInterval(sideFaction,5);}
                foreach(var t in group){if(!t||!Same(t.m_warInfo,war)||t.m_belongPower!=war.MALCGFIEDGL[side]||!seen.Add(t.Pointer))continue;
                    if(!b.Watches.TryGetValue(t.Pointer,out var watch)||watch.Id!=t.m_id)b.Watches[t.Pointer]=watch=new FoodWatch{Team=t,Id=t.m_id};
                    int food=t.GetFood(),dailyFood=Math.Max(0,t.GetOneDayFood());double nativeBurn=dailyFood/Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD());
                    int previousFood=watch.Trend.Food;double sampleSeconds=now-watch.Trend.Time;
                    bool sampled=watch.Trend.Samples>0;
                    watch.Trend.Sample(now,food,t.GetSoldierNum(false),t.GetMorale(),nativeBurn);
                    if(Gate("supply-watch:"+t.m_id,30))Note($"supply-watch war={b.Name} team={t.m_id} food={food} soldiers={watch.Trend.Soldiers} nativeDailyFood={dailyFood} nativeBurn={nativeBurn:F2}/s measuredBurn={watch.Trend.Burn:F2}/s netFoodChange={(sampled?food-previousFood:0)} sampleSimulationSeconds={sampleSeconds:F1} morale={watch.Trend.Morale} attribution=net-sample-not-strategy-proof");
                    bool pending=false;foreach(var o in b.Orders)if(ReferenceEquals(o.Watch,watch)){pending=true;break;}
                    if(assess&&!pending&&watch.Trend.Soldiers>0&&!deferredCredits.Contains(t.Pointer))requests.Add(watch);
                }
            }
            var obsolete=new List<IntPtr>();foreach(var p in b.Watches)if(!seen.Contains(p.Key))obsolete.Add(p.Key);foreach(var key in obsolete)b.Watches.Remove(key);
            requests.Sort((a,z)=>SupplyPolicy.Priority(a.Trend).CompareTo(SupplyPolicy.Priority(z.Trend)));
            // Bounded path work per assessment, across both sides. Requests do not require troop losses.
            int routes=0,ordered=0;var sideRoutes=new int[2];
            foreach(var watch in requests){if(routes>=6||ordered>=2||b.Orders.Count>=16)break;
                string faction=watch.Team.m_belongPower;int side=war.MALCGFIEDGL[0]==faction?0:1;
                if(sideRoutes[side]>=3||SupplyPolicy.Priority(watch.Trend)>supplyMaxTravel.Value+supplyBuffer.Value)continue;
                var cities=new List<DPEPLODJFLG>();foreach(var kv in AKPDLMELHJO.GLCKKGJNMFO)if(kv.Value?.AMPFPDCFKML?.FCCCAEMCIEL==faction)cities.Add(kv.Value);
                cities=cities.Select(c=>(City:c,Eta:SupplyRank(c,war,faction))).Where(x=>double.IsFinite(x.Eta)).OrderBy(x=>x.Eta).Select(x=>x.City).ToList();
                FoodOrder best=null;double bestEta=double.PositiveInfinity;int inspected=0;
                for(int j=0;j<cities.Count&&routes<6&&sideRoutes[side]<3&&inspected<3;j++){
                    var city=cities[j];int spare=FoodSpare(city,faction);if(spare<=0)continue;
                    routes++;sideRoutes[side]++;inspected++;if(!SupplyRoute(city,war,faction,out double eta)){RememberSupplyRoute(city,war,faction,double.PositiveInfinity);continue;}RememberSupplyRoute(city,war,faction,eta);
                    int amount=SupplyPolicy.Amount(watch.Trend,eta,supplyCover.Value,supplyBuffer.Value,spare);
                    if(amount<=0||eta>=bestEta)continue;
                    bestEta=eta;best=new FoodOrder{Watch=watch,City=city,CityId=city.GNBJMIDPNMF,Faction=faction,Amount=amount,Due=now+eta,RouteSeconds=eta,Destination=war.HBDCHNBAMFL};
                }
                if(cities.Count>0)b.Cursor[side]=(b.Cursor[side]+Math.Max(1,inspected))%cities.Count;
                if(best==null){if(Gate("supply-unfilled:"+watch.Id,30))Note($"supply-unfilled war={b.Name} team={watch.Id} food={watch.Trend.Food} rankedSources={cities.Count} inspected={inspected} routesUsed={sideRoutes[side]} burn={watch.Trend.Burn:F2} soldierLoss={watch.Trend.Loss:F2} reason={(cities.Count==0?"no-ready-safe-source-route":"source-policy-or-route-rejected")}");continue;}b.Orders.Add(best);ordered++;
                Note($"supply-request war={b.Name} team={watch.Id} source={best.CityId} food={best.Amount} eta={bestEta:F1}s endurance={watch.Trend.Food/Math.Max(.001,watch.Trend.Burn):F1}s morale={watch.Trend.Morale} moraleLoss={watch.Trend.MoraleLoss:F3}/s soldierLoss={watch.Trend.Loss:F3}/s");
            }
        }catch(Exception e){Error(e);}finally{foodBusy=false;}
    }
}
