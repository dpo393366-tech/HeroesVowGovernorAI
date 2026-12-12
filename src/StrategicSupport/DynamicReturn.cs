using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
public sealed partial class StrategicSupport {
 // One native dismissal, never raw deletion or a fabricated city entry. Only
 // autonomous, noncombat world armies are eligible; pending work rechecks ID.
 static bool ProvisionControlled(Wo_DeployTeamCtrl t)=>t&&CampaignControlled(t,out _)&&t.m_warInfo==null&&t.m_targetWarInfo==null
  &&(t.m_deployState==BCLMBKEEEMG.Camp||t.m_deployState==BCLMBKEEEMG.Expedition)
  &&JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(t.m_id,out var live)&&live.Pointer==t.Pointer;
 static bool DismissUnprovisioned(Wo_DeployTeamCtrl t,int returnDays=-1,string destination=null){
  if(!ProvisionControlled(t))return false;
  long food=t.GetFood(),daily=Math.Max(0,t.GetOneDayFood());
  long need=returnDays<0?0:daily*(long)returnDays;
  if(food>0&&(returnDays<0||food>=need))return false;
  int id=t.m_id;string faction=t.m_belongPower;long men=t.GetSoldierNum(false);
  Report($"campaign-provisions-dismiss team={id} faction={faction} food={food} dailyFood={daily} returnDays={returnDays} required={need} destination={destination} soldiers={men} reason={(food<=0?"food-exhausted":"insufficient-nearest-return-food")} action=native-field-dismiss",()=>Military(faction,"군량 부족 해산","귀환 불가 · 남은 군량 "+JNum(food),men));
  DismissSupport(t);campaignGoals.Remove(t.Pointer);return true;
 }
 static IEnumerable<string> ReturnProvisionSteps(Wo_DeployTeamCtrl t,CampaignGoal s,GCABJCKPBLL f){
  if(!s.Returning||!ProvisionControlled(t))yield break;
  if(DismissUnprovisioned(t))yield break;
  var start=t.GetPosition();int id=t.m_id;var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  bool Valid()=>Ready()&&world==AKPDLMELHJO.GLCKKGJNMFO?.Pointer&&CurrentFaction(f)&&ProvisionControlled(t)&&t.m_id==id&&s.Id==id&&s.Faction==t.m_belongPower
   &&campaignGoals.TryGetValue(t.Pointer,out var current)&&ReferenceEquals(current,s)&&s.Returning&&(SameCamp(t,s)||ReturningMarch(t,s));
  var roads=new NearestReturnRoads(start,f);
  // A full friendly city may still accept native dismissal on arrival. Test
  // the nearest safe physical endpoint, not a distant former assembly city.
  bool Safe(DPEPLODJFLG c)=>ReturnEndpointSafe(t,c,f,AttackTeams(),false);
  foreach(var phase in roads.Next(Valid,Safe))yield return "return-provisions-"+phase;
  if(!Valid()||roads.City==null||!Safe(roads.City))yield break; // Unknown path is not proof of insufficient food.
  double length=roads.Length;
  if(Vector3.Distance(start,t.GetPosition())>.1f&&!CampaignRouteDistance(t,roads.City,f,out _,out length))yield break;
  double speed=t.GetMoveSpeed(),seconds=JGPEBEJLCDM.LFNFDGLKAMD();
  if(speed<=0||seconds<=0||!double.IsFinite(length)||length<0)yield break;
  double eta=Math.Ceiling(length/speed/seconds);if(!double.IsFinite(eta)||eta>int.MaxValue)yield break;
  DismissUnprovisioned(t,(int)Math.Max(0,eta),roads.City.GNBJMIDPNMF);
 }
 static bool ReturnGroupFits(Wo_DeployTeamCtrl t,int room){
  if(room<=0)return false;if(TeamTroops(t).Count<=room)return true;
  if(t.m_listHero==null||t.m_listHero.Count<2||t.m_dicDeployArmy==null)return false;
  foreach(var g in t.m_dicDeployArmy)if(g.Value!=null){var units=new HashSet<IntPtr>();foreach(var a in g.Value)if(a!=null)units.Add(a.Pointer);if(units.Count>0&&units.Count<=room)return true;}return false;
 }
 static bool ReturningMarch(Wo_DeployTeamCtrl t,CampaignGoal s)=>t&&s.Returning&&s.Id==t.m_id&&s.Faction==t.m_belongPower&&t.m_deployState==BCLMBKEEEMG.Expedition&&((t.m_listMovePos?.Count??0)+(t.EFKKOGLBEDJ?.Count??0)>0)&&!OtherCampaignOrder(t)&&t.m_warInfo==null&&t.m_targetWarInfo==null&&CampaignControlled(t,out _)&&campaignGoals.TryGetValue(t.Pointer,out var current)&&ReferenceEquals(s,current);
 static void ScheduleReturnWatch(Wo_DeployTeamCtrl t){
  if(!t||t.m_deployState!=BCLMBKEEEMG.Expedition||!CampaignControlled(t,out _)||OtherCampaignOrder(t)||t.m_warInfo!=null||t.m_targetWarInfo!=null)return;
  RememberCampaign(t);if(!campaignGoals.TryGetValue(t.Pointer,out var s)||!ReturningMarch(t,s)||!AIGate("return-watch:"+t.m_id,t.m_belongPower,2))return;
  work.Add("campaign-return:"+t.m_id,()=>SafePhases(ReturnWatchSteps(t,s)).GetEnumerator());
 }
 static bool CampaignRouteDistance(Wo_DeployTeamCtrl t,DPEPLODJFLG target,GCABJCKPBLL f,out int days,out double length){
  days=0;length=double.PositiveInfinity;float speed=t.GetMoveSpeed(),seconds=JGPEBEJLCDM.LFNFDGLKAMD();
  if(speed<=0||seconds<=0||!TeamCityPath(t,target,f,target.GNBJMIDPNMF,true,out _,out length))return false;
  double duration=Math.Ceiling(length/speed/seconds);if(!double.IsFinite(duration)||duration>90)return false;days=Math.Max(1,(int)duration);return true;
 }
 static IEnumerable<string> ReturnWatchSteps(Wo_DeployTeamCtrl t,CampaignGoal s){
  if(!ReturningMarch(t,s)||!CampaignControlled(t,out var f))yield break;
  foreach(var phase in ReturnProvisionSteps(t,s,f))yield return phase;
  if(!ReturningMarch(t,s))yield break;
  var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;string previous=t.m_targetCity;var start=t.GetPosition();
  string committed=s.Staging?s.OrderTarget:previous;
  bool Valid()=>Ready()&&ReturningMarch(t,s)&&CurrentFaction(f)&&world==AKPDLMELHJO.GLCKKGJNMFO?.Pointer&&t.m_targetCity==previous;
  // Keep a provisioned, admitted retreat. Re-ranking it for a slightly
  // closer, partially full city sent the same army back through its battle.
  if(!s.Staging&&ExitOrder(t,out var exit)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(committed??"",out var booked)){
   var roster=AttackTeams();var bookedPath=t.m_listMovePos?.ToArray().ToList();
   if(ReturnEndpointSafe(t,booked,f,roster,true)&&DestinationFoodSafe(booked,roster,t)&&
      ExitRoadClear(start,exit.ExitWar.HBDCHNBAMFL,bookedPath)&&Vector3.Distance(bookedPath[bookedPath.Count-1],booked.BKBGONADDJA)<=5&&
      t.GetMoveSpeed()>0&&t.GetFood()>=(long)Math.Max(1,t.GetOneDayFood())*(2+Math.Ceiling((Vector3.Distance(start,bookedPath[0])+CorridorLength(bookedPath))/t.GetMoveSpeed()/Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()))))yield break;
  }
  var roads=new NearestReturnRoads(start,f);
  // Rank real roads, not population/officer quotas or an empty city's priority.
  // Capacity and the entire route are checked again immediately before commit.
  while(Valid()){
   foreach(var phase in roads.Next(Valid,c=>ReturnGroupFits(t,CapacityRoom(c,AttackTeams(),t))&&SafeLogisticsEndpoint(c,f)))yield return "return-live-"+phase;
   if(roads.City==null)break;
   yield return "return-live-choice";if(!Valid())yield break;
   var city=roads.City;var teams=AttackTeams();int room=CapacityRoom(city,teams,t),units=TeamTroops(t).Count;
   if(!ReturnGroupFits(t,room)||!CampaignRouteDistance(t,city,f,out int days,out double distance)||!ReturnEndpointSafe(t,city,f,teams,false))continue;
   if(room>=units&&!DestinationFoodSafe(city,teams,t))continue;
   // A moving origin can change while the yielded scan runs. Keep a still
   // valid current order when its fresh real road is already shorter.
   if(AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(committed??"",out var current)&&ReturnEndpointSafe(t,current,f,teams,true)&&DestinationFoodSafe(current,teams,t)&&CampaignRouteDistance(t,current,f,out int oldDays,out double oldDistance)){
    if(current.Pointer==city.Pointer||oldDistance-distance<=Math.Max(t.GetMoveSpeed(),oldDistance*.1))yield break;
   }
   if(room<units){
    // Keep a valid staging journey intact. The ordinary arrival/day recovery
    // retries actual partitioning; don't cancel it every two seconds merely
    // because it was intentionally too large to enter as a single army.
    if(s.Staging&&s.Ordered&&committed==city.GNBJMIDPNMF&&ReturnEndpointSafe(t,city,f,teams,false))yield break;
    t.ClearTarget(false);t.StartCamp();s.Ordered=false;s.Staging=false;
    Note($"return-live-replan team={t.m_id} previous={previous} nearest={city.GNBJMIDPNMF} room={room} units={units} road={distance:F2} action=split-nearest-compatible-groups");
    work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,s).GetEnumerator());yield break;
   }
   if(!MoveRelief(t,city,null,true,f,true))continue;
   s.Goal=city.GNBJMIDPNMF;s.OrderTarget=city.GNBJMIDPNMF;s.Ordered=true;s.Staging=false;s.Position=t.GetPosition();s.OrderedDay=FDJBDOAONLG.PLOCBFJAEHB;s.MovingLogged=false;
   Note($"return-live-replan team={t.m_id} previous={previous} target={city.GNBJMIDPNMF} room={room} units={units} road={distance:F2} etaDays={days} action=nearest-safe-city capacityIncludesInbound=true");yield break;
  }
  if(!Valid())yield break;
  var fresh=AttackTeams();
  if(AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(committed??"",out var old)&&CampaignRoute(t,old,f,out int remaining)&&ReturnEndpointSafe(t,old,f,fresh,!s.Staging)&&(s.Staging||DestinationFoodSafe(old,fresh,t)))yield break;
  t.ClearTarget(false);t.StartCamp();s.Ordered=false;s.Staging=false;
  Note($"return-live-replan team={t.m_id} previous={previous} action=reassess-split-or-safe-staging reason=no-longer-admissible");
  work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,s).GetEnumerator());
 }
}
