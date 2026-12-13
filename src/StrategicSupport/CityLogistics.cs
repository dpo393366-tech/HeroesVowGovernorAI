using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public sealed partial class StrategicSupport {
 // Native convoys own/save their cargo. Never credit a destination early or
 // store a second cargo ledger that could duplicate soldiers after loading.
 static List<Wo_TransportTeamCtrl> CityConvoys(){
  var result=new List<Wo_TransportTeamCtrl>();
  if(JCCFMNEPIHL.MAFOJGCMMMI!=null)foreach(var pair in JCCFMNEPIHL.MAFOJGCMMMI){var t=pair.Value;if(t&&!t.m_isPrivate&&t.m_listArmy!=null&&ReadSupplyConvoy(t)==null)result.Add(t);}
  return result;
 }
 static void AddConvoyUnits(DPEPLODJFLG city,HashSet<IntPtr> units,Wo_TransportTeamCtrl except=null){
  foreach(var t in CityConvoys())if(t.Pointer!=except?.Pointer&&t.m_belongPower==city.AMPFPDCFKML.FCCCAEMCIEL&&t.m_toCity==city.GNBJMIDPNMF)
   foreach(var a in t.m_listArmy)if(a!=null)units.Add(a.Pointer);
 }
 static long ConvoyFood(DPEPLODJFLG city)=>CityConvoys().Where(t=>t.m_belongPower==city.AMPFPDCFKML.FCCCAEMCIEL&&t.m_toCity==city.GNBJMIDPNMF).Sum(t=>(long)Math.Max(0,t.m_food));
 static long TimelyConvoyDefense(DPEPLODJFLG city,GCABJCKPBLL f,double deadline,HashSet<IntPtr> counted,out int units){
  units=0;long power=0;
  foreach(var t in CityConvoys()){
   if(t.m_belongPower!=f.GOFNAOOIJBI||t.m_toCity!=city.GNBJMIDPNMF||t.m_listMovePos==null||t.m_listMovePos.Count==0)continue;
   double length=0;var at=t.GetPosition();foreach(var point in t.m_listMovePos){length+=Vector3.Distance(at,point);at=point;}
   length+=CompleteMapLeg(at,city.BKBGONADDJA);
   double speed=Wo_TransportTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI);if(speed<=0||!double.IsFinite(speed)||!double.IsFinite(length)||length/speed>deadline)continue;
   foreach(var a in t.m_listArmy)if(a!=null&&counted.Add(a.Pointer)){power+=Math.Max(0,a.KCDPGJMNHBD());units++;}
  }return power;
 }
 static bool LogisticsUnit(KABCPBBBEHB a,HashSet<IntPtr> reserved)=>a!=null&&!ManualProtected(a)&&a.CMHBAAEHCPF>0&&!reserved.Contains(a.Pointer)
  &&(a.HBNILBFAPJA==LGEJGPLIEHN.None||a.HBNILBFAPJA==LGEJGPLIEHN.Train||a.HBNILBFAPJA==LGEJGPLIEHN.Supplement)
  &&string.IsNullOrEmpty(a.OBCCEJPMFHE); // Do not cancel a native officer assignment as a side effect.
 static bool SafeLogisticsEndpoint(DPEPLODJFLG c,GCABJCKPBLL f)=>c?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&!c.NPKOEOFGNCK()&&!IncomingHostile(c,f);
 static long ResidentFoodNeed(DPEPLODJFLG city){
  var troops=new Dictionary<IntPtr,int>();void Add(KABCPBBBEHB a){if(a!=null)troops[a.Pointer]=Math.Max(0,a.CMHBAAEHCPF);}
  if(city.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in city.AMPFPDCFKML.PBJLDMLAPFH)Add(a);
  foreach(var t in AttackTeams())if(t.m_belongPower==city.AMPFPDCFKML.FCCCAEMCIEL&&t.m_isEnterCity&&t.m_targetCity==city.GNBJMIDPNMF&&t.m_dicDeployArmy!=null)foreach(var group in t.m_dicDeployArmy)if(group.Value!=null)foreach(var a in group.Value)Add(a);
  foreach(var t in CityConvoys())if(t.m_belongPower==city.AMPFPDCFKML.FCCCAEMCIEL&&t.m_toCity==city.GNBJMIDPNMF)foreach(var a in t.m_listArmy)Add(a);
  return troops.Values.Sum(x=>(long)x);
 }
 static IEnumerable<string> CityFoodBalanceSteps(GCABJCKPBLL f){
  if(!autoSupply.Value||!CurrentFaction(f))yield break;
  var cities=ProtectedCities(f);var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  bool Valid()=>Ready()&&CurrentFaction(f)&&AKPDLMELHJO.GLCKKGJNMFO?.Pointer==world&&autoSupply.Value;
  foreach(var target in cities){
   yield return "city-food-target";if(!Valid())yield break;if(!SafeLogisticsEndpoint(target,f))continue;
   long Need(int days){long residents=ResidentFoodNeed(target);return Math.Max(0,Math.Max(CityFoodFloor(target,f.GOFNAOOIJBI),residents*30)+residents*days-target.AMPFPDCFKML.CJOMACINGIP-ConvoyFood(target));}
   if(Need(0)<=0)continue;
   var ranked=new List<(DPEPLODJFLG City,double Length)>();foreach(var phase in RankCityRoutes(cities,target,f,true,ranked)){yield return "food-"+phase;if(!Valid())yield break;}
   foreach(var candidate in ranked){
    yield return "city-food-source";if(!Valid())yield break;var source=candidate.City;
    if(Need(0)<=0)break;if(source.Pointer==target.Pointer||!SafeLogisticsEndpoint(source,f)||!SafeLogisticsEndpoint(target,f))continue;
    int days=CapacityJourneyDays(candidate.Length,Wo_TransportTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI),JGPEBEJLCDM.LFNFDGLKAMD());if(days<1)continue;
    long spare=Math.Max(0,(long)source.AMPFPDCFKML.CJOMACINGIP-ReservedFood(source.GNBJMIDPNMF)-Math.Max(CityFoodFloor(source,f.GOFNAOOIJBI),ResidentFoodNeed(source)*30));
    int amount=(int)Math.Min(int.MaxValue,Math.Min(spare,Need(days)));if(amount<=0)continue;
    var route=new RoutePlan();if(DispatchCityConvoy(source,target,f,new List<KABCPBBBEHB>(),amount,route,days,"food-balance"))Note($"city-food-balanced source={source.GNBJMIDPNMF} target={target.GNBJMIDPNMF} sourceGovernor={source.AMPFPDCFKML.LDLIJCDHLGO} targetGovernor={target.AMPFPDCFKML.LDLIJCDHLGO} food={amount} etaDays={days} factionWide=true");
   }
  }
 }
 static IEnumerable<string> CityShipmentSteps(DPEPLODJFLG source,DPEPLODJFLG target,GCABJCKPBLL f,int maximumUnits,long wantedPower,string reason){
  foreach(var phase in CityShipmentCore(source,target,f,maximumUnits,wantedPower,reason,true))yield return phase;
 }
 static IEnumerable<string> CityShipmentCore(DPEPLODJFLG source,DPEPLODJFLG target,GCABJCKPBLL f,int maximumUnits,long wantedPower,string reason,bool allowBackfill){
  var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  bool Valid()=>Ready()&&(!DirectDistrict(source)||reason=="capacity-overflow"&&overflowCities.ContainsKey(source.GNBJMIDPNMF))&&CurrentFaction(f)&&AKPDLMELHJO.GLCKKGJNMFO?.Pointer==world&&source.Pointer!=target.Pointer&&SafeLogisticsEndpoint(source,f)&&SafeLogisticsEndpoint(target,f);
  if(!Valid()||maximumUnits<=0)yield break;
  var route=new RoutePlan();foreach(var phase in ReliefPathSteps(source.BKBGONADDJA,target.BKBGONADDJA,f,null,false,route)){yield return "logistics-"+phase;if(!Valid())yield break;}
  if(!route.Success){Note($"city-logistics-block source={source.GNBJMIDPNMF} target={target.GNBJMIDPNMF} reason=route:{route.Failure}");yield break;}
  double speed=Wo_TransportTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI);int days=CapacityJourneyDays(route.Length,speed,JGPEBEJLCDM.LFNFDGLKAMD());if(days<1)yield break;
  // Fresh admission after the yielded route search; incoming native convoys
  // and deployed armies reserve the same destination slots.
  var teams=AttackTeams();var reserved=AttackReserved(teams);var row=source.AMPFPDCFKML;
  var home=row.PBJLDMLAPFH.ToArray().AsEnumerable().Where(a=>a!=null&&!reserved.Contains(a.Pointer)).GroupBy(a=>a.Pointer).Select(g=>g.First()).ToList();
  long homePower=home.Sum(a=>(long)Math.Max(0,a.KCDPGJMNHBD()));
  bool overflow=reason=="capacity-overflow";
  long keepPower=overflow?0:reason=="hunt-muster"?HuntDefenseFloor(source,f,teams):BorderThreat(source,f,teams);
  int keepUnits=overflow?Math.Max(0,source.PADAAGAGELK()):(OccupationVulnerable(source)?Math.Max(2,minUnits.Value):minUnits.Value);
  if(reason=="hunt-muster"){double retention=Retention(source,f);keepPower=Math.Max(keepPower,(long)Math.Ceiling(homePower*retention));keepUnits=Math.Max(keepUnits,(int)Math.Ceiling(home.Count*retention));}
  int limit=Math.Min(maximumUnits,CapacityRoom(target,teams));
  if(reason=="capacity-overflow")limit=Math.Min(limit,Math.Max(0,home.Count-source.PADAAGAGELK()));
  else if(reason!="hunt-muster")wantedPower=Math.Min(wantedPower,HomeProtectionNeed(target,f,teams));
  var selected=new List<KABCPBBBEHB>();long movedPower=0;
  // If the source is already below border defense needs, retain its strongest
  // troops. Else save more soldiers per scarce destination slot first.
  bool criticalDefense=overflow&&BorderThreat(source,f,teams)>=homePower*.6;
  var marked=overflow?RefreshExcess(source):null;
  bool personal=DirectDistrict(source);
  foreach(var a in home.Where(a=>(!personal||marked?.Contains(a.Pointer)==true)&&LogisticsUnit(a,reserved)).OrderByDescending(a=>marked?.Contains(a.Pointer)==true).ThenByDescending(a=>overflow?(criticalDefense?-(long)a.KCDPGJMNHBD():(long)a.CMHBAAEHCPF):(long)a.KCDPGJMNHBD())){
   if(selected.Count>=limit||reason!="capacity-overflow"&&movedPower>=wantedPower)break;
   long value=Math.Max(0,a.KCDPGJMNHBD());
   if(home.Count-selected.Count-1<keepUnits||homePower-movedPower-value<keepPower)continue;
   selected.Add(a);movedPower+=value;
  }
  if(selected.Count==0){if(Gate("logistics-block:"+source.GNBJMIDPNMF+":"+target.GNBJMIDPNMF,15))Note($"city-logistics-block source={source.GNBJMIDPNMF} target={target.GNBJMIDPNMF} reason=no-unassigned-surplus units={home.Count} eligible={home.Count(a=>LogisticsUnit(a,reserved))} homePower={homePower} room={limit} keepPower={keepPower} overflow={overflow}");yield break;}
  long movingSoldiers=selected.Sum(a=>(long)Math.Max(0,a.CMHBAAEHCPF));
  long keptSoldiers=home.Sum(a=>(long)Math.Max(0,a.CMHBAAEHCPF))-movingSoldiers;
  var targetUnits=new Dictionary<IntPtr,int>();
  foreach(var a in target.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null)targetUnits[a.Pointer]=Math.Max(0,a.CMHBAAEHCPF);
  foreach(var t in teams)if(t.m_belongPower==f.GOFNAOOIJBI&&t.m_targetCity==target.GNBJMIDPNMF&&t.m_dicDeployArmy!=null)foreach(var group in t.m_dicDeployArmy)foreach(var a in group.Value)if(a!=null)targetUnits[a.Pointer]=Math.Max(0,a.CMHBAAEHCPF);
  foreach(var t in CityConvoys())if(t.m_belongPower==f.GOFNAOOIJBI&&t.m_toCity==target.GNBJMIDPNMF)foreach(var a in t.m_listArmy)if(a!=null)targetUnits[a.Pointer]=Math.Max(0,a.CMHBAAEHCPF);
  long destinationSoldiers=targetUnits.Values.Sum(n=>(long)n);
  // Supply existing residents while the cargo travels plus five days for the
  // resulting garrison. Cargo is carried stock, not expedition upkeep.
  long targetFoodGoal=(destinationSoldiers+movingSoldiers)*5+destinationSoldiers*days;
  long incomingFood=overflow?TimelyCargoFood(target,days):ConvoyFood(target);
  long required=Math.Max(0,targetFoodGoal-target.AMPFPDCFKML.CJOMACINGIP-incomingFood);
  long spare=Math.Max(0,(long)row.CJOMACINGIP-ReservedFood(source.GNBJMIDPNMF)-Math.Max(10000,keptSoldiers*5));
  if(overflow&&allowBackfill&&required>spare&&autoSupply?.Value==true){
   // Another safe city can fund evacuation; the already overfull source does
   // not have to finance all of the recipient's residents on its own.
   foreach(var phase in CapacityFoodBackfillSteps(source,target,f,Math.Max(0,targetFoodGoal-spare),days))yield return phase;
   if(!Valid())yield break;
   // Rebuild selection, capacity, food and road after yields. Only one funding
   // pass is allowed; failed funding cannot cause recursive dispatch loops.
   foreach(var phase in CityShipmentCore(source,target,f,maximumUnits,wantedPower,reason,false))yield return phase;
   yield break;
  }
  if(required>spare||required>int.MaxValue){Note($"city-logistics-block source={source.GNBJMIDPNMF} target={target.GNBJMIDPNMF} reason=destination-provisions need={required} spare={spare} overflow={overflow} sourceFood={row.CJOMACINGIP} keptSoldiers={keptSoldiers} targetFood={target.AMPFPDCFKML.CJOMACINGIP} timelyIncomingFood={incomingFood} targetSoldiers={destinationSoldiers} movingSoldiers={movingSoldiers} etaDays={days}");yield break;}
  if(!Valid()||CapacityRoom(target,AttackTeams())<selected.Count)yield break;
  DispatchCityConvoy(source,target,f,selected,(int)required,route,days,reason);
 }
 static bool DispatchCityConvoy(DPEPLODJFLG source,DPEPLODJFLG target,GCABJCKPBLL f,List<KABCPBBBEHB> selected,int food,RoutePlan route,int days,string reason){
  if(selected.Count>0&&DirectDistrict(source)&&!MixedExportAllowed(source,selected,reason))return false;
  if(!JCCFMNEPIHL.CCAGIJJGGCE.TryGetValue(target.GNBJMIDPNMF,out var cityCtrl)||!cityCtrl||JCCFMNEPIHL.MAFOJGCMMMI==null)return false;
  var row=source.AMPFPDCFKML;var original=row.PBJLDMLAPFH.ToArray();int oldFood=row.CJOMACINGIP,oldMoney=row.HEJGKKKAHMB;
  var states=selected.Select(a=>(Unit:a,Job:a.HBNILBFAPJA,Worker:a.OBCCEJPMFHE)).ToList();Wo_TransportTeamCtrl convoy=null;bool touched=false,committed=false;
  try{
   if(!SafeLogisticsEndpoint(source,f)||!SafeLogisticsEndpoint(target,f)||food<0||food>oldFood||selected.Count>CapacityRoom(target,AttackTeams())||selected.Any(a=>!original.Contains(a)||!LogisticsUnit(a,AttackReserved(AttackTeams()))))return false;
   if(!ReliefPath(source.BKBGONADDJA,target.BKBGONADDJA,f,null,false,out var freshPoints,out double freshLength))return false;
   route.Points=freshPoints;route.Length=freshLength;
   convoy=Wo_TransportTeamCtrl.GetOne(false,false);if(!convoy)return false;
   convoy.m_belongPower=f.GOFNAOOIJBI;convoy.m_fromCity=source.GNBJMIDPNMF;convoy.m_toCity=target.GNBJMIDPNMF;convoy.m_money=0;convoy.m_food=food;
   convoy.m_listArmy.Clear();foreach(var a in selected)convoy.m_listArmy.Add(a);
   convoy.SetPosition(source.BKBGONADDJA);convoy.MoveToCity(cityCtrl,true,false);
   if(convoy.m_toCity!=target.GNBJMIDPNMF||convoy.m_listMovePos==null)throw new InvalidOperationException("Native convoy rejected destination");
   convoy.EFKKOGLBEDJ?.Clear();convoy.m_listMovePos.Clear();foreach(var p in route.Points)convoy.m_listMovePos.Add(p);convoy.NBJKIDFNAGC=target.BKBGONADDJA;
   if(convoy.m_listMovePos.Count==0)throw new InvalidOperationException("Empty convoy path");
   touched=true;convoy.RemoveFromCity();
   if(selected.Any(a=>row.PBJLDMLAPFH.Contains(a))||row.CJOMACINGIP!=oldFood-food||convoy.m_food!=food)throw new InvalidOperationException("Native convoy cargo debit mismatch");
   JCCFMNEPIHL.CJJENBPHGLC(convoy);if(!JCCFMNEPIHL.MAFOJGCMMMI.TryGetValue(convoy.m_id,out var registered)||registered.Pointer!=convoy.Pointer)throw new InvalidOperationException("Convoy registration failed");
   convoy.gameObject.SetActive(true);committed=true;
   try{TrackOverflowCargo(source,convoy,selected);}catch(Exception e){Error(e);}
   Report($"city-logistics-order convoy={convoy.m_id} source={source.GNBJMIDPNMF} target={target.GNBJMIDPNMF} units={selected.Count} soldiers={selected.Sum(a=>(long)a.CMHBAAEHCPF)} foodCargo={food} etaDays={days} reason={reason} method=native-transport officers=independent-city-move",()=>Record(f.GOFNAOOIJBI,"도시 수송",JMove(source.GNBJMIDPNMF,target.GNBJMIDPNMF)+" · 병력 "+JNum(selected.Sum(a=>(long)a.CMHBAAEHCPF))+" · 군량 "+JNum(food)));
   ScheduleStaffing(f);return true;
  }catch(Exception e){Error(e);return false;}
  finally{if(!committed&&convoy){
   if(JCCFMNEPIHL.MAFOJGCMMMI.TryGetValue(convoy.m_id,out var entry)&&entry.Pointer==convoy.Pointer)JCCFMNEPIHL.MAFOJGCMMMI.Remove(convoy.m_id);
   if(touched){row.PBJLDMLAPFH.Clear();foreach(var a in original)row.PBJLDMLAPFH.Add(a);row.CJOMACINGIP=oldFood;row.HEJGKKKAHMB=oldMoney;foreach(var s in states){s.Unit.HBNILBFAPJA=s.Job;s.Unit.OBCCEJPMFHE=s.Worker;}}
   convoy.m_listArmy.Clear();convoy.m_food=0;convoy.m_money=0;convoy.Recycle();
  }}
 }
}
