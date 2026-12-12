using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public sealed partial class StrategicSupport {
 sealed class CampaignGoal {
  public int Id; public string Faction,Goal,OrderTarget,DeclinedDefenseCity; public bool Returning,Ordered,MovingLogged,Staging,CompletedOrder;
  public bool CaptureHandoff;public string ResumeCity;public Wo_PassCtrl ResumePass;public Wo_VillageCtrl ResumeVillage;
  public bool OrphanMarch;public bool InterceptHandoff;public bool ReliefHandoff;public BKEDHFGELMK ResumeWar;public string ResumeWarName;
  public Vector3 Position; public double OrderedDay,CheckedDay=-1; public int Failures,CheckedPeriod;
  public BKEDHFGELMK ExitWar;public string ExitName;public int ExitParent;public Vector3 ExitPosition;public long ExitRoadAt;public List<Vector3> ExitRoad;public string ExitRoadPolicy,ExitDestination;
  public Vector3 ProgressPosition;public double ProgressDay=-1;public string ProgressTarget;
  public readonly Dictionary<string,double> RetryAfter=new();
 }
 static readonly Dictionary<IntPtr,CampaignGoal> campaignGoals=new();
 static bool CampaignControlled(Wo_DeployTeamCtrl t,out GCABJCKPBLL f){
  f=null;
  if(!t||ManualProtected(t)||JointOperationOwned(t)||defenseOrders.ContainsKey(t.Pointer)||coverOrders.ContainsKey(t.Pointer)||t.m_isPrivate||t.m_responseToPlayer||t.IncludePlayer()||t.m_isStarting||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(t.m_belongPower??"",out f))return false;
  if(NativeDefensePending(t))return false;
  if(campaignGoals.TryGetValue(t.Pointer,out var completed)&&completed.Id==t.m_id&&completed.Faction==t.m_belongPower&&completed.CompletedOrder)return true;
  if(AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity??"",out var home)&&home.AMPFPDCFKML?.FCCCAEMCIEL==t.m_belongPower)return DistributionCity(home,out _);
  // An army whose origin was conquered can still return. Protect personal armies.
  return !string.IsNullOrEmpty(t.m_belongGroup)&&t.m_belongGroup!=FDJBDOAONLG.NAOOFCELAOB&&f.FCMJCOGCDFK.TryGetValue(t.m_belongGroup,out var g)&&g.FCCCAEMCIEL==t.m_belongPower;
 }
 static bool OtherCampaignOrder(Wo_DeployTeamCtrl t)=>!string.IsNullOrEmpty(t.m_targetCamp)||t.m_targetVillage!=null||t.m_targetPass!=null||t.m_attackTarget||t.m_mergeTarget;
 // Native battle cleanup can leave Expedition with no goal/path and isStatic.
 // Only adopt truly orphaned marches; an explicit city order or pending native
 // waypoint still belongs to native movement and must not be replaced here.
 static bool CampIdle(Wo_DeployTeamCtrl t)=>t&&!t.m_isStarting&&t.m_warInfo==null&&t.m_targetWarInfo==null&&!OtherCampaignOrder(t)&&(t.m_listMovePos==null||t.m_listMovePos.Count==0)&&
  (t.m_deployState==BCLMBKEEEMG.Camp||(t.m_deployState==BCLMBKEEEMG.Expedition&&string.IsNullOrEmpty(t.m_targetCity)&&string.IsNullOrEmpty(t.m_tmpTargetCity)&&(t.EFKKOGLBEDJ==null||t.EFKKOGLBEDJ.Count==0)));
 static void RememberCampaign(Wo_DeployTeamCtrl t){
  if(NativeDefensePending(t)){
   if(Gate("native-defense-owned:"+t.m_id,30))Note($"native-defense-order-preserved team={t.m_id} opponent={t.m_responseTeam.m_id} state={t.m_deployState} responseFlag={t.m_responseToPlayer} orphanAdoptionSkipped=true");
   return;
  }
  if(!CampaignControlled(t,out _)||OtherCampaignOrder(t))return;
  string goal=!string.IsNullOrEmpty(t.m_targetCity)?t.m_targetCity:t.m_tmpTargetCity;
  if(string.IsNullOrEmpty(goal)){
   bool orphanMarch=!CampIdle(t)&&(t.m_deployState==BCLMBKEEEMG.Expedition||t.m_deployState==BCLMBKEEEMG.Camp)&&t.m_warInfo==null&&t.m_targetWarInfo==null
    &&!missions.ContainsKey(t.Pointer)&&!capacityOrders.ContainsKey(t.Pointer)&&!fieldReliefOrders.ContainsKey(t.Pointer)&&!huntOrders.ContainsKey(t.Pointer);
   if(!CampIdle(t)&&!orphanMarch)return;
   if(campaignGoals.TryGetValue(t.Pointer,out var known)&&known.Id==t.m_id&&known.Faction==t.m_belongPower){if(orphanMarch)known.OrphanMarch=true;return;}
   // A surviving/merged battle army can be a NEW native object. Reconstruct
   // intent from current position, not from a lost pre-battle pointer.
   goal=JGPEBEJLCDM.OMNPCANJLCK(t.GetPosition())?.GNBJMIDPNMF??t.m_assembleCity;
   campaignGoals[t.Pointer]=new CampaignGoal{Id=t.m_id,Faction=t.m_belongPower,Goal=goal,OrphanMarch=orphanMarch};
   Note($"campaign-orphan-adopted team={t.m_id} faction={t.m_belongPower} state={t.m_deployState} source={t.m_assembleCity} location={goal} soldiers={t.GetSoldierNum(false)} reason={(orphanMarch?"targetless-native-waypoints":"no-goal-no-path")}");return;
  }
  if(!campaignGoals.TryGetValue(t.Pointer,out var s)||s.Id!=t.m_id||s.Faction!=t.m_belongPower)
   campaignGoals[t.Pointer]=new CampaignGoal{Id=t.m_id,Faction=t.m_belongPower,Goal=goal,Returning=t.m_isEnterCity};
  else if(goal!=s.Goal&&goal!=s.OrderTarget){s.Goal=goal;s.Returning=t.m_isEnterCity;s.Ordered=false;s.Failures=0;}
 }
 static void BeforeCampaignDay(Wo_DeployTeamCtrl __instance){try{if(Ready()){JournalFront(__instance);RememberCampaign(__instance);}}catch(Exception e){Error(e);}}
 static void AfterCampaignCamp(Wo_DeployTeamCtrl __instance){
  try{
   var t=__instance;if(!Ready())return;NotifyDefenseCamp(t);RepairCampMotion(t);if(!CampaignControlled(t,out _)||OtherCampaignOrder(t))return;
   // Native StartCamp can erase the waypoints before the next battle forecast.
   CheckCampRelief(t);
   if(Gate("campaign-camp:"+t.m_id,5)){
    var pos=t.GetPosition();double gap=-1;
    if(AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity??"",out var city))gap=Vector3.Distance(pos,city.BKBGONADDJA);
    Note($"campaign-camp team={t.m_id} faction={t.m_belongPower} source={t.m_assembleCity} target={t.m_targetCity} nativeControl={t.CanControl()} state={t.m_deployState} war={t.m_warInfo!=null} targetWar={t.m_targetWarInfo!=null} path={t.m_listMovePos?.Count} waypoints={t.EFKKOGLBEDJ?.Count} position={pos} goalDistance={gap:F2}");
   }
   AfterCampaignDay(t);
  }catch(Exception e){Error(e);}
 }
 // Native StartCamp sets the label/state only; UpdateMove consumes a surviving
 // path even in Camp. Stop stale travel for delegated world armies, including
 // loaded saves, before their existing cover/interception/campaign owner acts.
 static void RepairCampMotion(Wo_DeployTeamCtrl t){
  if(!t||ManualProtected(t)||t.m_deployState!=BCLMBKEEEMG.Camp||t.m_isStarting||t.m_isPrivate||t.IncludePlayer()||t.m_warInfo!=null||t.m_targetWarInfo!=null)return;
  if((t.m_listMovePos?.Count??0)+(t.EFKKOGLBEDJ?.Count??0)==0)return;
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity??"",out var origin)||!DistributionCity(origin,out var f)||f.GOFNAOOIJBI!=t.m_belongPower)return;
  if(t.m_responseToPlayer&&(!t.m_responseTeam||!War(f,t.m_responseTeam.m_belongPower)))return;
  RememberCampaign(t);
  int points=t.m_listMovePos?.Count??0;t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();
  Note($"camp-motion-repaired team={t.m_id} source={t.m_assembleCity} stalePoints={points} state=Camp action=stop-stale-route-and-reassess");
 }
 static bool GuardCampaignEntry(Wo_DeployTeamCtrl __instance,DPEPLODJFLG __0){
  var t=__instance;
  if(!GuardCoverEntry(t,__0))return false;
  if(!GuardDefenseEntry(t,__0))return false;
  if(!t||!campaignGoals.TryGetValue(t.Pointer,out var s)||s.Id!=t.m_id||!s.Returning||!s.Ordered||s.OrderTarget!=__0?.GNBJMIDPNMF||!t.m_isEnterCity)return true;
  try {
   if(!Ready()||!CampaignControlled(t,out var f))return true;
   if(__0.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&CanAdmitReturn(__0,t)&&!__0.NPKOEOFGNCK())return true;
   // Admission uses actual occupants, not every future reservation. Otherwise
   // two arrivals can each reserve the last space and reject one another forever.
   s.Ordered=false;s.Staging=false;s.CheckedDay=-1;
   t.ClearTarget(false);t.m_tmpTargetCity="";t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.StartCamp();
   work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,s).GetEnumerator());
   Note($"campaign-entry-delayed team={t.m_id} city={__0.GNBJMIDPNMF} reason=ownership-battle-or-physical-capacity-changed action=release-reservation-and-replan");return false;
  }catch(Exception e){Error(e);return true;}
 }
 static bool CanAdmitReturn(DPEPLODJFLG city,Wo_DeployTeamCtrl t){
  var units=TeamTroops(t);
  if(city.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in city.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null)units.Add(a.Pointer);
  return units.Count<=city.PADAAGAGELK();
 }
 static void AfterCampaignDay(Wo_DeployTeamCtrl __instance){
  try{
   if(!Ready())return;ObserveManualTeam(__instance);if(ManualProtected(__instance))return;AdoptCompletedCityOrder(__instance);if(!CampaignControlled(__instance,out _))return;
   var t=__instance;if(YieldForeignSiege(t)||RepairAbandonedAssembly(t)||DismissUnprovisioned(t))return;CheckCampRelief(t);RememberCampaign(t);ScheduleAttackMarch(t);WatchCampaignMarch(t);ScheduleReturnWatch(t);
   if(!campaignGoals.TryGetValue(t.Pointer,out var s))return;
   if(s.Ordered&&(s.OrderTarget==t.m_targetCity||(s.Staging&&string.IsNullOrEmpty(t.m_targetCity)))){
    float moved=Vector3.Distance(s.Position,t.GetPosition());
    if(moved>.1f&&!s.MovingLogged){s.MovingLogged=true;Note($"campaign-moving team={t.m_id} target={s.OrderTarget} distance={moved:F2} state={t.m_deployState}");}
    if(CampIdle(t)&&!s.MovingLogged&&FDJBDOAONLG.PLOCBFJAEHB>s.OrderedDay){s.Failures++;s.RetryAfter[s.OrderTarget]=FDJBDOAONLG.PLOCBFJAEHB+3;s.Ordered=false;Note($"campaign-no-progress team={t.m_id} target={s.OrderTarget} retryAfterDays=3");}
   }
   double day=Math.Floor((double)FDJBDOAONLG.PLOCBFJAEHB);
   int period=DecisionDays(t.m_belongPower);
   if(!CampIdle(t)||(s.CheckedPeriod==period&&s.CheckedDay>=0&&day>=s.CheckedDay&&day-s.CheckedDay<period))return;
   // Mark a decision day only after the queue actually accepts the work.
   if(work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,s).GetEnumerator())){s.CheckedDay=day;s.CheckedPeriod=period;}
  }catch(Exception e){Error(e);}
 }
 static void WatchCampaignMarch(Wo_DeployTeamCtrl t){
  // A pending native order gets a full decision period to start. Watch actual
  // position, not the Expedition label or merely having a path. Dedicated
  // support/interception owners and manual commands retain their own control.
  if(!t||(t.m_deployState!=BCLMBKEEEMG.Expedition&&t.m_deployState!=BCLMBKEEEMG.Camp)||t.m_warInfo!=null||t.m_targetWarInfo!=null||OtherCampaignOrder(t)||!CampaignControlled(t,out _)
   ||missions.ContainsKey(t.Pointer)||capacityOrders.ContainsKey(t.Pointer)||fieldReliefOrders.ContainsKey(t.Pointer)||huntOrders.ContainsKey(t.Pointer))return;
  RememberCampaign(t);if(!campaignGoals.TryGetValue(t.Pointer,out var s)||s.Id!=t.m_id||s.Faction!=t.m_belongPower)return;
  var position=t.GetPosition();double day=FDJBDOAONLG.PLOCBFJAEHB;string target=t.m_targetCity+"|"+t.m_tmpTargetCity+"|"+t.m_isEnterCity;
  if(s.ProgressDay<0||day<s.ProgressDay||s.ProgressTarget!=target||Vector3.Distance(s.ProgressPosition,position)>.1f){s.ProgressDay=day;s.ProgressPosition=position;s.ProgressTarget=target;return;}
  if(day-s.ProgressDay<DecisionDays(t.m_belongPower))return;
  double stalled=day-s.ProgressDay;
  // A stationary army with a valid objective is still an ordered army. The
  // former Camp transition let native NPC management dismiss it before queued
  // recovery could run, creating assemble/march/dismiss loops in every faction.
  if(Wo_DeployTeamCtrl.NDFIABLMDEC)return;
  string key=!string.IsNullOrEmpty(t.m_targetCity)?t.m_targetCity:t.m_tmpTargetCity;
  if(AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(key??"",out var destination)&&destination!=null){
   if(RetryNativeMarch(t,destination.BKBGONADDJA,"stationary-city-order"))s.ProgressDay=day;
   return;
  }
  int points=(t.m_listMovePos?.Count??0)+(t.EFKKOGLBEDJ?.Count??0);
  if(points==0&&CampIdle(t)&&s.Returning&&string.IsNullOrEmpty(key)&&!s.Ordered)return;
  s.ProgressDay=day;s.Ordered=false;s.Staging=false;s.CheckedDay=-1;s.OrphanMarch=false;s.InterceptHandoff=true;
  t.ClearTarget(false);t.m_targetCity="";t.m_tmpTargetCity="";t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.StartCamp();
  work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,s).GetEnumerator());
  Note($"campaign-march-stalled team={t.m_id} previous={target} idleDays={stalled:F3} stalePoints={points} action=reassess-advance-support-partition-return");
 }
 static bool SameCamp(Wo_DeployTeamCtrl t,CampaignGoal s)=>CampIdle(t)&&t.m_id==s.Id&&t.m_belongPower==s.Faction&&CampaignControlled(t,out _)&&campaignGoals.TryGetValue(t.Pointer,out var actual)&&ReferenceEquals(actual,s)&&
  (string.IsNullOrEmpty(t.m_targetCity)||t.m_targetCity==s.Goal||t.m_targetCity==s.OrderTarget);
 // Compute from the army's CURRENT position, never its assembly city. One
 // path per scheduler slice, with bounded ownership samples.
 static bool CampaignRoute(Wo_DeployTeamCtrl t,DPEPLODJFLG target,GCABJCKPBLL f,out int days)=>CampaignRouteDistance(t,target,f,out days,out _);

 static string CampaignAttackBlock(Wo_DeployTeamCtrl t,CampaignGoal s,DPEPLODJFLG target,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,int days){
  if(NativeOffenseDisabled())return "native-no-war-option";
  if(s.Returning)return "return-already-selected";
  if(s.Failures>=2)return "repeated-no-movement";
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity??"",out var home)||!AttackPermission(home,f,home.AMPFPDCFKML.LDLIJCDHLGO,target.AMPFPDCFKML.FCCCAEMCIEL??""))return "governor-policy-or-origin-changed";
  if(!AttackableOwner(f,target.AMPFPDCFKML.FCCCAEMCIEL))return "target-no-longer-hostile";
  if(target.NPKOEOFGNCK())return "target-already-in-battle";
  if(t.GetMorale()<40)return "low-morale";
  if(t.GetWoundNum()>t.GetSoldierNum(false)/2)return "heavy-wounds";
  int required=AttackDefense(target,teams);
  if(s.Goal==target.GNBJMIDPNMF&&!s.CompletedOrder)required=(int)Math.Ceiling(DefenderPower(required)*.5);
  if(t.GetCombatVal()<required)return "insufficient-power";
  if(t.GetSoldierNum(false)<=0)return "empty-attack-army";
  if(t.GetFood()<(long)Math.Max(1,t.GetOneDayFood())*(days*2+TransitArrivalReserveDays))return "insufficient-roundtrip-food";
  return null;
 }
 // Return destination safety is independent of food carried by the army.
 // Cancelling a retreat because its provisions fall below ETA+2 strands it
 // outside the city and rejects every subsequent rescue/return attempt.
 static bool ReturnEndpointSafe(Wo_DeployTeamCtrl t,DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,bool enter){
  if(c?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||c.NPKOEOFGNCK()||IncomingHostile(c,f))return false;
  return !enter||CapacityRoom(c,teams,t)>=TeamTroops(t).Count;
 }
 // Keep journey provisions mandatory before detaching additional troops from
 // an ongoing winning battle. ReturnProvisionSteps handles existing armies.
 static bool ReturnSafe(Wo_DeployTeamCtrl t,DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,int days,bool enter)
  =>ReturnEndpointSafe(t,c,f,teams,enter)&&t.GetFood()>=(long)Math.Max(1,t.GetOneDayFood())*(days+2);
 static bool CampaignMove(Wo_DeployTeamCtrl t,CampaignGoal s,DPEPLODJFLG target,bool enter,string reason,int days){
  if(!SameCamp(t,s)||!JCCFMNEPIHL.CCAGIJJGGCE.TryGetValue(target.GNBJMIDPNMF,out var ctrl)||!ctrl)return false;
  s.Position=t.GetPosition();s.OrderedDay=FDJBDOAONLG.PLOCBFJAEHB;s.OrderTarget=target.GNBJMIDPNMF;s.MovingLogged=false;s.Staging=s.Returning&&!enter;
  if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(s.Faction,out var owner)||!MoveRelief(t,target,null,enter,owner,true)){
   s.Ordered=false;s.Failures++;s.RetryAfter[target.GNBJMIDPNMF]=FDJBDOAONLG.PLOCBFJAEHB+3;
   Note($"campaign-order-rejected team={t.m_id} target={target.GNBJMIDPNMF} reason=route-or-native-movement");return false;
  }
  // Native MoveToCity deliberately clears targetCity for friendly non-entry
  // travel, while retaining its world-space path. Do not mistake that for failure.
  s.Ordered=(t.m_targetCity==target.GNBJMIDPNMF||(s.Staging&&string.IsNullOrEmpty(t.m_targetCity)))&&t.m_deployState==BCLMBKEEEMG.Expedition&&t.m_listMovePos?.Count>0;
  if(!s.Ordered){s.Failures++;s.RetryAfter[target.GNBJMIDPNMF]=FDJBDOAONLG.PLOCBFJAEHB+3;}
  double endpointGap=t.m_listMovePos?.Count>0?Vector3.Distance(t.m_listMovePos[t.m_listMovePos.Count-1],target.BKBGONADDJA):-1;
  Note($"campaign-route team={t.m_id} target={target.GNBJMIDPNMF} position={s.Position} cityPosition={target.BKBGONADDJA} pathEndGap={endpointGap:F2} waypoints={t.EFKKOGLBEDJ?.Count} nativeControl={t.CanControl()}");
  Report($"campaign-decision team={t.m_id} faction={s.Faction} goal={s.Goal} target={target.GNBJMIDPNMF} action={(enter?"return-enter":s.Returning?"return-staging":"advance")} reason={reason} power={t.GetCombatVal()} soldiers={t.GetSoldierNum(false)} morale={t.GetMorale()} food={t.GetFood()} travelDays={days} state={t.m_deployState} path={t.m_listMovePos?.Count} accepted={s.Ordered}",()=>{if(s.Ordered)Military(s.Faction,enter||s.Returning?"회군":"진군",JTeam(t)+" → "+JCity(target.GNBJMIDPNMF),t.GetSoldierNum(false));});
  if(s.Ordered)AIGate("return-watch:"+t.m_id,t.m_belongPower,2);
  return s.Ordered;
 }
 static bool CampaignAdvance(Wo_DeployTeamCtrl t,CampaignGoal s,DPEPLODJFLG target,GCABJCKPBLL f,string reason,int days){
  long required=Math.Max(1000,(long)Math.Ceiling(AttackDefense(target,AttackTeams())*1.3));
  if(t.GetCombatVal()>required*2&&t.m_listHero?.Count>1){
   var child=SplitFieldArmy(t,required);
   if(child){
    var order=new CampaignGoal{Id=child.m_id,Faction=f.GOFNAOOIJBI,Goal=target.GNBJMIDPNMF,CompletedOrder=s.CompletedOrder};campaignGoals[child.Pointer]=order;
    if(CampaignAttackBlock(child,order,target,f,AttackTeams(),days)==null&&CampaignMove(child,order,target,false,reason+"-limited-detachment",days)){
     s.Returning=true;s.Ordered=false;work.Add("campaign-rest:"+t.m_id,()=>RecoverCampaign(t,s).GetEnumerator());
     Note($"aftermath-limited-advance original={t.m_id} attacking={child.m_id} attackMen={child.GetSoldierNum(false)} remainder={t.GetSoldierNum(false)} target={target.GNBJMIDPNMF} remainderRole=redistribute-or-return");return true;
    }
    campaignGoals.Remove(child.Pointer);child.MergeToTeam(t);
   }
  }
  return CampaignMove(t,s,target,false,reason,days);
 }
 static IEnumerable<string> RecoverCampaign(Wo_DeployTeamCtrl t,CampaignGoal s){
  // StartCamp synchronously invokes our postfix. A caller may then replace
  // its provisional orphan goal with an explicit return goal while the same
  // queue key is already pending. Resolve that handoff at execution time.
  // Never transfer a queued task to a recycled object or a new manual order.
  if(t&&t.m_id==s.Id&&t.m_belongPower==s.Faction&&CampaignControlled(t,out _)&&campaignGoals.TryGetValue(t.Pointer,out var latest)&&latest.Id==s.Id&&latest.Faction==s.Faction&&!ReferenceEquals(latest,s)){
   if(Gate("campaign-handoff:"+t.m_id,15))Note($"campaign-goal-handoff team={t.m_id} previous={s.Goal} current={latest.Goal} returning={latest.Returning} reason=new-intent-before-queued-work");
   s=latest;
  }
  int id=t?.m_id??-1;long started=Environment.TickCount64;double day=FDJBDOAONLG.PLOCBFJAEHB;
  bool report=Gate("campaign-recovery:"+id,15);
  if(report)Note($"campaign-recovery-start team={id} state={t?.m_deployState} goal={s.Goal} order={s.OrderTarget} returning={s.Returning} ordered={s.Ordered} day={day:F3}");
  int steps=0;double cpuMs=0;string lastPhase="start";
  try{using(var it=RecoverCampaignCore(t,s).GetEnumerator())while(true){
   long at=System.Diagnostics.Stopwatch.GetTimestamp();bool more;
   try{more=it.MoveNext();}finally{cpuMs+=(System.Diagnostics.Stopwatch.GetTimestamp()-at)*1000d/System.Diagnostics.Stopwatch.Frequency;}
   if(!more)break;steps++;lastPhase=it.Current;
   if(Environment.TickCount64-started>=5000&&Gate("campaign-progress:"+id,5))Note($"campaign-recovery-progress team={id} phase={lastPhase} steps={steps} cpuMs={cpuMs:F2} elapsedMs={Environment.TickCount64-started} queue={work.Count}");
   yield return lastPhase;
  }}
  finally{if(report&&t&&t.m_id==id)Note($"campaign-recovery-end team={id} elapsedMs={Environment.TickCount64-started} elapsedDays={FDJBDOAONLG.PLOCBFJAEHB-day:F3} state={t.m_deployState} target={t.m_targetCity} entry={t.m_isEnterCity} path={t.m_listMovePos?.Count} follow={t.m_responseToPlayer} war={t.m_warInfo!=null} targetWar={t.m_targetWarInfo!=null} stillIdle={CampIdle(t)} ordered={s.Ordered} steps={steps} cpuMs={cpuMs:F2} lastPhase={lastPhase}");}
 }
 // Keep ordinary marches, battle participants, private/player/manual armies,
 // threatened defenders and armies outside friendly cities on their original path.
 static bool DismissCapacityBlockedCamp(Wo_DeployTeamCtrl t,CampaignGoal s,DPEPLODJFLG city,GCABJCKPBLL f){
  if(!s.Returning||!SameCamp(t,s)||city==null||Vector3.Distance(t.GetPosition(),city.BKBGONADDJA)>=5
   ||!ReturnEndpointSafe(t,city,f,AttackTeams(),false)||RetainThreatenedLocalDefense(t,s,f)
   ||CapacityRoom(city,AttackTeams(),t)>=TeamTroops(t).Count)return false;
  // The native dismissal resolves each officer/troop's home and redistribution.
  // Do not fake EnterCity, delete units or force all soldiers into the staging city.
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity??"",out var home)||home.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)return false;
  int id=t.m_id;long soldiers=t.GetSoldierNum(false);string source=t.m_assembleCity;
  Report($"campaign-capacity-dismiss team={id} city={city.GNBJMIDPNMF} source={source} soldiers={soldiers} reason=no-compatible-officer-group-capacity action=native-dismiss",()=>Military(city.AMPFPDCFKML.FCCCAEMCIEL,"수용 한도 해산",JCity(city.GNBJMIDPNMF),soldiers));
  DismissSupport(t);return true;
 }
 static IEnumerable<string> RecoverCampaignCore(Wo_DeployTeamCtrl t,CampaignGoal s){
  if(!SameCamp(t,s)||!CampaignControlled(t,out var f)){
   if(t&&Gate("campaign-skip:"+t.m_id,15))Note($"campaign-recovery-skipped team={t.m_id} idle={CampIdle(t)} controlled={CampaignControlled(t,out _)} sameIdentity={t.m_id==s.Id&&t.m_belongPower==s.Faction} currentGoal={campaignGoals.TryGetValue(t.Pointer,out var current)&&ReferenceEquals(current,s)} manual={ManualProtected(t)} state={t.m_deployState} target={t.m_targetCity} intended={s.Goal} path={t.m_listMovePos?.Count}");
   yield break;
  }
  if(DismissUnprovisioned(t))yield break;
  if(RetainThreatenedLocalDefense(t,s,f))yield break;
  bool captureChecked=s.CaptureHandoff;
  if(s.CaptureHandoff){
   foreach(var phase in CampBattleSteps(t,s,f))yield return phase;
   if(!SameCamp(t,s))yield break;
   s.CaptureHandoff=false;
   if(!string.IsNullOrEmpty(s.ResumeCity)){s.Goal=s.ResumeCity;s.Returning=true;}
   if(s.ResumePass!=null&&s.ResumePass.m_belongPower!=s.Faction&&AttackableOwner(f,s.ResumePass.m_belongPower)){t.MoveToPass(s.ResumePass,false);campaignGoals.Remove(t.Pointer);yield break;}
   if(s.ResumeVillage?.m_village!=null&&s.ResumeVillage.m_village.FCCCAEMCIEL!=s.Faction&&AttackableOwner(f,s.ResumeVillage.m_village.FCCCAEMCIEL)){t.MoveToVillage(s.ResumeVillage,false);campaignGoals.Remove(t.Pointer);yield break;}
  }
  foreach(var phase in AftermathHomeSteps(t,s,f))yield return phase;
  if(!SameCamp(t,s))yield break;
  if(!s.Returning&&!captureChecked)foreach(var phase in CampBattleSteps(t,s,f))yield return phase;
  if(!SameCamp(t,s))yield break;
  string reason="goal-missing";var teams=AttackTeams();
  if(!s.Returning&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(s.Goal??"",out var target)&&target.AMPFPDCFKML!=null){
   if(CampaignRoute(t,target,f,out int days)){
    reason=CampaignAttackBlock(t,s,target,f,teams,days);
    if(reason==null){CampaignAdvance(t,s,target,f,"goal-still-feasible",days);yield break;}
   }else reason="goal-route-blocked";
  }
  yield return "campaign-goal";
  if(!SameCamp(t,s))yield break;
  // Reassess a completed/missing objective before falling back to return.
  // Search only the present region's frontier, with one route per slice.
  var anchor=JGPEBEJLCDM.OMNPCANJLCK(t.GetPosition());
  if(anchor==null)AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(s.Goal??"",out anchor);
  if(anchor==null)AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity??"",out anchor);
  var advances=new List<(DPEPLODJFLG City,int Days,double Score)>();
  if(!s.Returning&&anchor?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&!IncomingHostile(anchor,f)&&anchor.PPDFGFECLKN!=null){
   foreach(var next in anchor.PPDFGFECLKN.ToArray()){
    if(!SameCamp(t,s))yield break;
    teams=AttackTeams();string blocked="not-hostile";
    if(next?.AMPFPDCFKML!=null&&AttackableOwner(f,next.AMPFPDCFKML.FCCCAEMCIEL)){
     blocked="route-blocked";
     if(CampaignRoute(t,next,f,out int days)){
      blocked=CampaignAttackBlock(t,s,next,f,teams,days);
      if(blocked==null&&days>attackMaxDays.Value)blocked="too-far";
      if(blocked==null&&teams.Any(a=>a.Pointer!=t.Pointer&&a.m_belongPower==s.Faction&&a.m_targetCity==next.GNBJMIDPNMF))blocked="already-targeted";
      if(blocked==null)advances.Add((next,days,days+10.0*AttackDefense(next,teams)/Math.Max(1,t.GetCombatVal())));
     }
     Note($"campaign-next-candidate team={t.m_id} target={next.GNBJMIDPNMF} result={blocked??"feasible"}");
    }
    yield return "campaign-next-target";
   }
  }
  foreach(var next in advances.OrderBy(x=>x.Score)){
   if(!SameCamp(t,s))yield break;
   teams=AttackTeams();
   if(IncomingHostile(anchor,f)||anchor.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||!CampaignRoute(t,next.City,f,out int days)||CampaignAttackBlock(t,s,next.City,f,teams,days)!=null)continue;
   if(teams.Any(a=>a.Pointer!=t.Pointer&&a.m_belongPower==s.Faction&&a.m_targetCity==next.City.GNBJMIDPNMF))continue;
   if(CampaignAdvance(t,s,next.City,f,"completed-goal-next-frontier",days)){if(!s.Returning)s.Goal=next.City.GNBJMIDPNMF;yield break;}
   yield return "campaign-next-retry";
  }
  if(RetainThreatenedLocalDefense(t,s,f))yield break;
  s.Returning=true;
  foreach(var phase in ReturnPartitionSteps(t,s,f))yield return phase;
  if(!SameCamp(t,s))yield break;
  // Preserve admission-first policy, but find the next exact nearest road
  // lazily. A single indivisible group cannot make useful partitions; it must
  // not rescan the entire empire again just to choose a safe staging city.
  foreach(bool enter in new[]{true,false}){
   var roads=new NearestReturnRoads(t.GetPosition(),f);
   bool Eligible(DPEPLODJFLG c){if(s.RetryAfter.TryGetValue(c.GNBJMIDPNMF,out var until)&&until>FDJBDOAONLG.PLOCBFJAEHB)return false;var roster=AttackTeams();return ReturnEndpointSafe(t,c,f,roster,enter)&&(!enter||DestinationFoodSafe(c,roster,t));}
   while(SameCamp(t,s)){
   foreach(var phase in roads.Next(()=>SameCamp(t,s),Eligible))yield return "campaign-return-"+phase;
   var city=roads.City;if(city==null)break;
   teams=AttackTeams();
   if(!SameCamp(t,s))yield break;
   if(!CampaignRoute(t,city,f,out int days)||!ReturnEndpointSafe(t,city,f,teams,enter)||enter&&!DestinationFoodSafe(city,teams,t))continue;
   // Only after partitioning and all legal admission destinations fail, use
   // native dismissal at the safe friendly staging city instead of camping forever.
   if(!enter&&Vector3.Distance(t.GetPosition(),city.BKBGONADDJA)<5){
    if(DismissCapacityBlockedCamp(t,s,city,f))yield break;
    yield return "campaign-next-staging";continue;
   }
   if(CampaignMove(t,s,city,enter,reason,days))yield break;
   yield return "campaign-return-retry";
   }
  }
  // A retired reinforcement can still be sitting at its own gate when
  // no usable route exists (including a zero-length road). Let the native
  // home roster reclaim it only after all physical return attempts failed.
  if(s.ReliefHandoff&&s.Returning&&SameCamp(t,s)&&ProvisionControlled(t)&&
     AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity??"",out var home)&&home!=null&&
     Vector3.Distance(t.GetPosition(),home.BKBGONADDJA)<5&&ReturnEndpointSafe(t,home,f,AttackTeams(),false)&&
     !RetainThreatenedLocalDefense(t,s,f)){
   Note($"campaign-home-release team={t.m_id} source={t.m_assembleCity} reason=no-usable-return-at-home");
   DismissSupport(t);yield break;
  }
  Note($"campaign-blocked team={t.m_id} goal={s.Goal} reason={reason};no-safe-reachable-return soldiers={t.GetSoldierNum(false)} food={t.GetFood()} retry=next-day");
 }
}
