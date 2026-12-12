using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public sealed partial class StrategicSupport {

 // 동맹 지원은 자국의 방어·출진·보급을 먼저 확인한 뒤 남는 자원만 사용한다.
 static bool Treaty(string a,string b){
  if(string.IsNullOrEmpty(a)||string.IsNullOrEmpty(b)||a==b)return false;
  var powers=FDJBDOAONLG.FNILOFPFKJE;
  return powers!=null&&powers.TryGetValue(a,out var x)&&powers.TryGetValue(b,out var y)&&x?.LJLGEILIFKP!=null&&y?.LJLGEILIFKP!=null
   &&x.LJLGEILIFKP.TryGetValue(b,out var ab)&&ab?.PAEABACMIMN==EENMIPKGEJO.Ally&&y.LJLGEILIFKP.TryGetValue(a,out var ba)&&ba?.PAEABACMIMN==EENMIPKGEJO.Ally;
 }
 static bool HomeFirst(GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams){
  string id=f.GOFNAOOIJBI;
  if(CoverPlanning(id)||jointAttacks.Values.Any(g=>g.Faction==id&&!g.Ending)||attackOrders.Values.Any(o=>o.Faction==id&&SameAttack(o)))return true;
  foreach(var t in teams){
   if(!t)continue;
   if(t.m_belongPower==id){
    if(t.m_deployState==BCLMBKEEEMG.Assemble||t.m_targetWarInfo!=null||t.m_warInfo!=null||(!t.m_isEnterCity&&!string.IsNullOrEmpty(t.m_targetCity))||t.m_attackTarget)return true;
   }else if(War(f,t.m_belongPower)&&((t.m_attackTarget&&t.m_attackTarget.m_belongPower==id)||(!t.m_isEnterCity&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity??"",out var dest)&&dest?.AMPFPDCFKML?.FCCCAEMCIEL==id)))return true;
  }
  return false;
 }
 static bool AidBase(DPEPLODJFLG c,GCABJCKPBLL f,string foe){
  return c?.AMPFPDCFKML!=null&&SupportCity(c,f)&&AttackPermission(c,f,c.AMPFPDCFKML.LDLIJCDHLGO,foe)
    &&!StateBorder(c,f)&&!IncomingHostile(c,f)&&!FoodEmergency(c)&&!c.NPKOEOFGNCK();
 }
 sealed class AllyGuard {public Wo_DeployTeamCtrl Team,Enemy;public int Id,Target;public string Owner,Ally,Foe;public double Start;}
 static readonly Dictionary<IntPtr,AllyGuard> allyGuards=new();
 static string AttackedAlly(Wo_DeployTeamCtrl e,GCABJCKPBLL f){
  if(NativeOffenseDisabled()||!LiveArmy(e)||e.m_warInfo!=null||e.m_targetWarInfo!=null||e.m_isEnterCity||e.m_isPrivate||e.IncludePlayer()||!War(f,e.m_belongPower)||e.m_deployState!=BCLMBKEEEMG.Expedition)return null;
  string a=LiveArmy(e.m_attackTarget)?e.m_attackTarget.m_belongPower:AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(e.m_targetCity??"",out var c)?c?.AMPFPDCFKML?.FCCCAEMCIEL:null;
  return Treaty(f.GOFNAOOIJBI,a)&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(a,out var ally)&&War(ally,e.m_belongPower)?a:null;
 }
 static IEnumerable<string> AllyPatrol(GCABJCKPBLL f){
  string id=f.GOFNAOOIJBI;
  if(battleSupport?.Value!=true||f.LJLGEILIFKP==null||!AIGate("ally-scan:"+id,id,4))yield break;
  bool any=false;foreach(var rel in f.LJLGEILIFKP)if(rel.Value?.PAEABACMIMN==EENMIPKGEJO.Ally){any=true;break;}
  if(!any)yield break;
  var teams=AttackTeams();if(HomeFirst(f,teams))yield break;
  foreach(var e in teams){
   string ally=AttackedAlly(e,f);if(ally==null)continue;
   int target=e.m_id;string foe=e.m_belongPower;
   if(teams.Any(t=>t&&t.m_attackTarget?.Pointer==e.Pointer&&(t.m_belongPower==id||Treaty(t.m_belongPower,ally))))continue;
   foreach(var c in ProtectedCities(f).OrderBy(c=>Vector3.Distance(c.BKBGONADDJA,e.GetPosition())).Take(10)){
    yield return "allied-source";
    if(!Ready()||!CurrentFaction(f)||!e||e.m_id!=target||AttackedAlly(e,f)!=ally)yield break;
    if(!AidBase(c,f,foe))continue;
    var route=new RoutePlan();var pos=e.GetPosition();
    foreach(var phase in ReliefPathSteps(c.BKBGONADDJA,pos,f,null,false,route))yield return phase;
    if(!route.Success||!Ready()||!CurrentFaction(f)||!e||e.m_id!=target||e.m_belongPower!=foe||AttackedAlly(e,f)!=ally||!AidBase(c,f,foe))continue;
    teams=AttackTeams();if(HomeFirst(f,teams)||teams.Any(t=>t&&t.m_attackTarget?.Pointer==e.Pointer&&Treaty(t.m_belongPower,ally)))yield break;
    var reserved=AttackReserved(teams);if(!ViableSource(c,teams,reserved))continue;
    long home=0;foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&!reserved.Contains(a.Pointer))home+=Math.Max(0,a.CMHBAAEHCPF);
    if(home<40000||!DayReady("ally-guard:"+id,10))continue;
    Wo_DeployTeamCtrl t;int oldSlots=supportDestinationSlots;
    try{supportDestinationSlots=Math.Max(1,c.AMPFPDCFKML.PBJLDMLAPFH.Count/3);t=GenerateSupport(c,Math.Max(1,Power(c)/4),teams,reserved);}finally{supportDestinationSlots=oldSlots;}
    if(!t)continue;
    double eta=route.Length/Math.Max(.01,t.GetMoveSpeed())+mobilizeSeconds.Value;
    if(t.GetMoveSpeed()<=0||t.GetMorale()<40||t.GetSoldierNum(false)>home/3||t.GetCombatVal()<e.GetCombatVal()*1.1||eta>maxTravelSeconds.Value||!RelayFoodSafe(t,c,eta)||AttackedAlly(e,f)!=ally||!AidBase(c,f,foe)){DismissSupport(t);continue;}
    t.m_targetCity="";t.m_isEnterCity=false;t.m_attackTarget=e;
    allyGuards[t.Pointer]=new(){Team=t,Id=t.m_id,Owner=id,Ally=ally,Enemy=e,Target=target,Foe=foe,Start=FDJBDOAONLG.PLOCBFJAEHB};
    DayReady("ally-guard:"+id,0,true);if(!t.gameObject.activeSelf)t.gameObject.SetActive(true);
    Note($"ally-intercept owner={id} ally={ally} team={t.m_id} enemy={target} source={c.GNBJMIDPNMF} soldiers={t.GetSoldierNum(false)} eta={eta:F1}");yield break;
   }
  }
 }
 static void WatchAllyGuard(AllyGuard g){
  var t=g.Team;if(!allyGuards.TryGetValue(t.Pointer,out var live)||!ReferenceEquals(g,live))return;
  if(!LiveArmy(t)||t.m_id!=g.Id||t.m_belongPower!=g.Owner||t.m_warInfo!=null||t.m_targetWarInfo!=null||ManualProtected(t)||t.IncludePlayer()||t.m_isPrivate||t.m_responseToPlayer||t.m_attackTarget?.Pointer!=g.Enemy.Pointer){allyGuards.Remove(t.Pointer);return;}
  if(support.Value&&battleSupport.Value&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(g.Owner,out var f)&&LiveArmy(g.Enemy)&&g.Enemy.m_id==g.Target&&g.Enemy.m_belongPower==g.Foe&&AttackedAlly(g.Enemy,f)==g.Ally&&FDJBDOAONLG.PLOCBFJAEHB-g.Start<45&&!HomeFirst(f,AttackTeams().Where(x=>x.Pointer!=t.Pointer).ToList()))return;
  allyGuards.Remove(t.Pointer);Report($"ally-recall team={g.Id} owner={g.Owner} ally={g.Ally}",()=>Military(g.Owner,"요격대 소환",JTeam(t)+" · "+JFaction(g.Ally)));
  if(t.m_deployState==BCLMBKEEEMG.Assemble){DismissSupport(t);return;}
  t.ClearTarget(false);t.StartCamp();var goal=new CampaignGoal{Id=g.Id,Faction=g.Owner,Goal=t.m_assembleCity,Returning=true};campaignGoals[t.Pointer]=goal;
  work.Add("campaign:"+g.Id,()=>RecoverCampaign(t,goal).GetEnumerator());
 }
 sealed class DefenseOrder {public Wo_DeployTeamCtrl Team;public int Id;public string Faction,Source,Target;public bool Routed,Moving;public Vector3 Position,ProgressPosition;public double Day,ProgressDay;}
 static readonly Dictionary<IntPtr,DefenseOrder> defenseOrders=new();
 static readonly Dictionary<string,(double Eta,long Until,string Stamp)> battleRoutes=new();
 static readonly Dictionary<int,string> defenseSignatures=new();
 static double defenseDay=-1;static long defensePollAt;
 static void ResetDefense(){allyGuards.Clear();fieldReliefOrders.Clear();coverPlanning.Clear();coverPlannedDay.Clear();reliefLoans.Clear();coverOrders.Clear();defenseOrders.Clear();defenseSignatures.Clear();battleRoutes.Clear();savedBattleRoads.Clear();defenseDay=-1;defensePollAt=0;}
 static void ScheduleRegularDefense(GCABJCKPBLL f){
  string key="regular-defense:"+f.GOFNAOOIJBI;if(!DecisionDue(key,f.GOFNAOOIJBI,f.Pointer,"",false))return;
  if(ScheduleDefense(f))DecisionDue(key,f.GOFNAOOIJBI,f.Pointer,"",true);
 }
 static bool ScheduleDefense(GCABJCKPBLL f){
  if(f==null||!support.Value)return false;
  // Threat events retain the fast allied response. NPC events use the same
  // short interval multiplied by three, rather than bypassing NPC cadence.
  if(!AIGate("defense-evaluation:"+f.GOFNAOOIJBI,f.GOFNAOOIJBI,2))return false;
  long queuedAt=Environment.TickCount64;double queuedDay=FDJBDOAONLG.PLOCBFJAEHB;
  return work.Add("defense:"+f.GOFNAOOIJBI,()=>LoggedDefenseSteps(f,queuedAt,queuedDay).GetEnumerator());
 }
 static IEnumerable<string> LoggedDefenseSteps(GCABJCKPBLL f,long queuedAt,double queuedDay){
  bool report=Gate("defense-work:"+f.GOFNAOOIJBI,10);
  if(report)Note($"defense-work-start faction={f.GOFNAOOIJBI} queuedDay={queuedDay:F4} startDay={FDJBDOAONLG.PLOCBFJAEHB:F4} queueWaitMs={Environment.TickCount64-queuedAt}");
  foreach(var phase in DefenseSteps(f))yield return phase;
  if(Ready()&&CurrentFaction(f)&&support.Value)foreach(var phase in AllyPatrol(f))yield return phase;
  if(report)Note($"defense-work-end faction={f.GOFNAOOIJBI} endDay={FDJBDOAONLG.PLOCBFJAEHB:F4} totalMs={Environment.TickCount64-queuedAt}");
 }
 static void NotifyDefense(Wo_DeployTeamCtrl t){
  if(t==null||!support.Value||!Ready())return;
  if(AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity??"",out var c)&&c.AMPFPDCFKML!=null&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(c.AMPFPDCFKML.FCCCAEMCIEL,out var f))ScheduleDefense(f);
  defensePollAt=0;
 }
 static void PollDefense(){
  if(!support.Value||Environment.TickCount64<defensePollAt)return;
  defensePollAt=Environment.TickCount64+2000;
  // Watch already committed defenders independently of the whole-world census.
  foreach(var o in defenseOrders.Values.ToArray())ScheduleDefenseWatch(o,"periodic");
  work.Add("defense-pulse",()=>DefensePulse().GetEnumerator());
 }
 static void ScheduleDefenseWatch(DefenseOrder o,string cause){
  if(o==null)return;long queued=Environment.TickCount64;
  work.Add("defense-watch:"+o.Id,()=>DefenseWatchSteps(o,cause,queued).GetEnumerator());
 }
 static IEnumerable<string> DefenseWatchSteps(DefenseOrder o,string cause,long queued){
  if(!Ready()||!support.Value||!o.Team||!defenseOrders.TryGetValue(o.Team.Pointer,out var current)||!ReferenceEquals(current,o))yield break;
  if(!AIGate("relay-watch:"+o.Id,o.Faction,2))yield break;
  if(Gate("defense-watch-log:"+o.Id,10))Note($"defense-watch team={o.Id} target={o.Target} cause={cause} queueWaitMs={Environment.TickCount64-queued} state={o.Team.m_deployState}");
  CheckDefenseOrder(o);yield break;
 }
 static void NotifyDefenseCamp(Wo_DeployTeamCtrl t){
  if(t&&defenseOrders.TryGetValue(t.Pointer,out var o)&&SameDefense(o))ScheduleDefenseWatch(o,"camp-event");
 }
 static bool RetainThreatenedLocalDefense(Wo_DeployTeamCtrl t,CampaignGoal goal,GCABJCKPBLL f){
  if(!support.Value||!SameCamp(t,goal)||!CampaignControlled(t,out var current)||current.Pointer!=f.Pointer)return false;
  if(t.GetFood()<(long)Math.Max(1,t.GetOneDayFood())*5||t.GetMorale()<30)return false;
  var city=JGPEBEJLCDM.OMNPCANJLCK(t.GetPosition());
  if(city?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||goal.DeclinedDefenseCity==city.GNBJMIDPNMF||!DefenseThreat(city,f,AttackTeams()))return false;
  // A full garrison prevents admission, not field defense. Keep an existing
  // local defender assigned until the threat ends instead of distributing it
  // to unrelated empty cities. No troops/resources are created or moved here.
  var order=new DefenseOrder{Team=t,Id=t.m_id,Faction=f.GOFNAOOIJBI,Source=t.m_assembleCity,Target=city.GNBJMIDPNMF,Position=t.GetPosition(),ProgressPosition=t.GetPosition(),Day=FDJBDOAONLG.PLOCBFJAEHB,ProgressDay=FDJBDOAONLG.PLOCBFJAEHB};
  defenseOrders[t.Pointer]=order;campaignGoals.Remove(t.Pointer);
  t.ClearTarget(false);t.m_tmpTargetCity="";t.m_isEnterCity=false;
  Note($"campaign-defense-retained team={t.m_id} city={city.GNBJMIDPNMF} soldiers={t.GetSoldierNum(false)} reason=local-threat-before-return capacityAdmissionRequired=false");
  ScheduleDefenseWatch(order,"local-defense-handoff");return true;
 }
 static IEnumerable<string> DefensePulse(){
  double day=Math.Floor((double)FDJBDOAONLG.PLOCBFJAEHB);bool daily=day!=defenseDay;defenseDay=day;
  var factions=new HashSet<string>();
  // Snapshot before yields: native city/team registries can change on arrival.
  if(daily){
  var cities=new Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<DPEPLODJFLG>(AKPDLMELHJO.GLCKKGJNMFO.Count);AKPDLMELHJO.GLCKKGJNMFO.Values.CopyTo(cities,0);
  foreach(var c in cities){yield return "daily-city";if(!Ready())yield break;
   if(daily&&c?.AMPFPDCFKML!=null&&DistributionCity(c,out var f)){
    if(factions.Add(f.GOFNAOOIJBI)){ScheduleRegularDefense(f);ScheduleStaffing(f);ScheduleBanditHunt(f);}
    // Run the existing sliced governor decisions daily, not the whole native
    // monolithic governor routine, which also carries unrelated side effects.
    ScheduleCity(c);
   }
  }
  }
  var teams=AttackTeams();var ids=new HashSet<int>();
  foreach(var faction in teams.Select(t=>t.m_belongPower).Distinct())if(FDJBDOAONLG.FNILOFPFKJE.TryGetValue(faction??"",out var owner)&&owner!=null&&teams.Any(t=>t&&((t.m_belongPower==faction&&(t.m_warInfo!=null||t.m_targetWarInfo!=null))||FieldThreat(t,owner,out _)))&&AIGate("mobile-relief:"+faction,faction,2))work.Add("mobile-relief:"+faction,()=>SafePhases(MobileReliefSteps(owner)).GetEnumerator());
  foreach(var guard in allyGuards.Values.ToArray()){yield return "allied-watch";WatchAllyGuard(guard);}
  foreach(var order in fieldReliefOrders.Values.ToArray()){yield return "field-relief-watch";CheckFieldRelief(order);}
  foreach(var t in teams){yield return "incoming-order";if(!t)continue;ids.Add(t.m_id);
   // Reuse the existing sliced scan; do not add a per-frame global army scan.
   // This also recovers orphaned Expedition survivors loaded from a save.
   RestoreSavedHunt(t);if(YieldForeignSiege(t)||RepairAbandonedAssembly(t))continue;AdoptCompletedCityOrder(t);AuditCampState(t);RecoverHostileStandoff(t);WatchCampaignMarch(t);ScheduleReturnWatch(t);
   if(CampIdle(t))AfterCampaignDay(t);
   string signature=t.m_belongPower+"|"+t.m_targetCity+"|"+(int)t.m_deployState+"|attack="+t.m_attackTarget?.m_id+"|war="+t.m_targetWarInfo?.DJCAONNAOAG;
   if(!defenseSignatures.TryGetValue(t.m_id,out var previous)||previous!=signature){
    defenseSignatures[t.m_id]=signature;
    Note($"defense-threat-seen team={t.m_id} faction={t.m_belongPower} target={t.m_targetCity} state={t.m_deployState} gameDay={FDJBDOAONLG.PLOCBFJAEHB:F4} daily={daily}");NotifyDefense(t);
    if(previous!=null){var parts=previous.Split('|');if(parts.Length>1&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(parts[1],out var old)&&old?.AMPFPDCFKML!=null&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(old.AMPFPDCFKML.FCCCAEMCIEL,out var of))ScheduleDefense(of);}
   }
  }
  foreach(int id in defenseSignatures.Keys.ToArray())if(!ids.Contains(id))defenseSignatures.Remove(id);
  RestoreJointAttacks();
  foreach(var group in jointAttacks.Values.ToArray()){yield return "joint-offense-progress";try{CheckJointAttack(group);}catch(Exception e){Error(e);EndJointAttack(group,"monitor-error");}}
  foreach(var hunt in huntOrders.Values.ToArray()){yield return "hunt-progress";try{CheckHunt(hunt);}catch(Exception e){Error(e);}}
  foreach(var cover in coverOrders.Values.ToArray()){yield return "regional-cover-progress";try{if(AIGate("cover-watch:"+cover.Id,cover.Faction,2))CheckRegionalCover(cover);}catch(Exception e){Error(e);}}
  foreach(var phase in RegionalLoanSteps())yield return phase;
  foreach(var o in defenseOrders.Values.ToArray()){yield return "relay-progress";ScheduleDefenseWatch(o,"census-fallback");}
 }
 static bool SameDefense(DefenseOrder o)=>o.Team&&!ManualProtected(o.Team)&&o.Team.m_id==o.Id&&o.Team.m_belongPower==o.Faction&&!o.Team.m_isPrivate&&!o.Team.m_responseToPlayer&&!o.Team.IncludePlayer();
 static bool DefenseBattleMatches(BKEDHFGELMK war,DPEPLODJFLG target,GCABJCKPBLL f)=>target!=null&&f!=null&&war!=null&&war.MALCGFIEDGL!=null&&war.MALCGFIEDGL.Contains(f.GOFNAOOIJBI)&&BattleTransitRegion(war,f)==target.GNBJMIDPNMF;
 static bool DefenseThreat(DPEPLODJFLG target,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams)=>teams.Any(t=>t&&War(f,t.m_belongPower)&&(t.m_targetCity==target.GNBJMIDPNMF||DefenseBattleMatches(t.m_warInfo,target,f)));
 static void SampleDefenseProgress(DefenseOrder o){
  var t=o.Team;if(!SameDefense(o)||t.m_deployState!=BCLMBKEEEMG.Expedition)return;
  var position=t.GetPosition();
  if(Vector3.Distance(o.ProgressPosition,position)>.1f){o.ProgressPosition=position;o.ProgressDay=FDJBDOAONLG.PLOCBFJAEHB;}
 }
 static void ReleaseDefense(DefenseOrder o,string reason,bool returnHome){
  if(!SameDefense(o)){defenseOrders.Remove(o.Team.Pointer);return;}
  var t=o.Team;Note($"defense-release team={o.Id} target={o.Target} reason={reason} return={returnHome}");
  if(!returnHome||t.m_warInfo!=null){
   defenseOrders.Remove(t.Pointer);
   if(reason=="joined-battle")campaignGoals[t.Pointer]=new CampaignGoal{Id=t.m_id,Faction=o.Faction,Goal=o.Target,Returning=true};
   return;
  }
  if(t.m_deployState==BCLMBKEEEMG.Assemble){defenseOrders.Remove(t.Pointer);DismissSupport(t);return;}
  // Keep our ownership marker during StartCamp's callback so campaign recovery
  // cannot enqueue an obsolete offensive order re-entrantly.
  t.StartCamp();t.m_targetCity="";t.m_targetWarInfo=null;
  defenseOrders.Remove(t.Pointer);
  // A real retreat due to failed routing/supply must not be recaptured by the
  // local-defense handoff in the very next recovery step. This applies only to
  // this return intent, not future armies, recruitment or threat detection.
  var goal=new CampaignGoal{Id=t.m_id,Faction=o.Faction,Goal=o.Target,Returning=true,DeclinedDefenseCity=reason=="threat-ended"?null:o.Target};campaignGoals[t.Pointer]=goal;
  work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,goal).GetEnumerator());
 }
 static void CheckDefenseOrder(DefenseOrder o){
  if(!SameDefense(o)){defenseOrders.Remove(o.Team.Pointer);return;}var t=o.Team;
  if(OtherCampaignOrder(t)||(!string.IsNullOrEmpty(t.m_targetCity)&&t.m_targetCity!=o.Target)) {ReleaseDefense(o,"replacement-order",false);return;}
  if(t.m_warInfo!=null){
   AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Target,out var arrivalCity);FDJBDOAONLG.FNILOFPFKJE.TryGetValue(o.Faction,out var arrivalFaction);
   bool matched=DefenseBattleMatches(t.m_warInfo,arrivalCity,arrivalFaction);
   Report($"defense-battle-arrival team={o.Id} intended={o.Target} actual={BattleTransitRegion(t.m_warInfo,arrivalFaction)} matched={matched}",()=>Military(o.Faction,matched?"방어 합류":"도중 교전",JTeam(t)+" · "+JCity(t.m_warInfo?.OMPCBHNDCGN?.GNBJMIDPNMF)));ReleaseDefense(o,matched?"joined-battle":"unexpected-battle",false);return;
  }
  if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(o.Faction,out var f)||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Target,out var target)||target.AMPFPDCFKML?.FCCCAEMCIEL!=o.Faction){ReleaseDefense(o,"destination-lost",true);return;}
  var teams=AttackTeams();bool threat=DefenseThreat(target,f,teams);
  if(!threat){ReleaseDefense(o,"threat-ended",true);return;}
  if(t.m_deployState==BCLMBKEEEMG.Assemble){if(FDJBDOAONLG.PLOCBFJAEHB-o.Day>5)Note($"defense-assembly-delayed team={o.Id} target={o.Target} days={FDJBDOAONLG.PLOCBFJAEHB-o.Day:F1}");return;}
  t.m_isEnterCity=false;
  float moved=Vector3.Distance(o.Position,t.GetPosition());if(!o.Moving&&moved>.1f){o.Moving=true;Note($"defense-moving team={o.Id} target={o.Target} distance={moved:F2}");}
  if(Vector3.Distance(o.ProgressPosition,t.GetPosition())>.1f){o.ProgressPosition=t.GetPosition();o.ProgressDay=FDJBDOAONLG.PLOCBFJAEHB;}
  else if(t.m_deployState==BCLMBKEEEMG.Expedition&&FDJBDOAONLG.PLOCBFJAEHB-o.ProgressDay>2){
   t.StartCamp();o.Routed=false;o.ProgressDay=FDJBDOAONLG.PLOCBFJAEHB;Note($"defense-stalled team={o.Id} target={o.Target} repath=true");
  }
  var war=teams.Select(x=>x.m_warInfo).FirstOrDefault(w=>DefenseBattleMatches(w,target,f));
  if(war!=null){if(!Same(t.m_targetWarInfo,war)){if(!MoveRelief(t,target,war,false,f)){ReleaseDefense(o,"battle-route-unavailable",true);return;}Note($"defense-join-order team={o.Id} target={o.Target} war={war.DJCAONNAOAG}");}return;}
  if(t.m_targetWarInfo!=null){ReleaseDefense(o,"replacement-battle-order",false);return;}
  if(t.GetFood()<(long)Math.Max(1,t.GetOneDayFood())*5||t.GetMorale()<30){ReleaseDefense(o,"food-or-morale",true);return;}
  if(Vector3.Distance(t.GetPosition(),target.BKBGONADDJA)<2.2f){
   if(Gate("defense-hold:"+o.Id,30))Note($"defense-holding team={o.Id} target={o.Target} soldiers={t.GetSoldierNum(false)} outsideCity=true");return;
  }
  if(!o.Routed||(t.m_deployState==BCLMBKEEEMG.Camp&&Gate("defense-repath:"+o.Id,10))){
   if(!RouteSeconds(t.GetPosition(),target.BKBGONADDJA,f,t.GetMoveSpeed(),out double travel)||!JCCFMNEPIHL.CCAGIJJGGCE.TryGetValue(o.Target,out var ctrl)){ReleaseDefense(o,"route-unavailable",true);return;}
   if(!MoveRelief(t,target,null,false,f)){ReleaseDefense(o,"route-install-failed",true);return;}o.Routed=true;
   if(t.m_listMovePos==null||t.m_listMovePos.Count==0){ReleaseDefense(o,"native-route-empty",true);return;}
   Note($"defense-route team={o.Id} target={o.Target} travelSeconds={travel:F1} path={t.m_listMovePos.Count} outsideCity=true");
  }
 }
 static bool GuardDefenseEntry(Wo_DeployTeamCtrl t,DPEPLODJFLG c){
  if(t==null||!defenseOrders.TryGetValue(t.Pointer,out var o)||!SameDefense(o))return true;
  // Relief armies stay deployed; entering a full city can cause desertion.
  if(c?.GNBJMIDPNMF==o.Target){t.StartCamp();t.m_targetCity="";t.m_isEnterCity=false;return false;}return true;
 }
 static bool RouteSeconds(Vector3 from,Vector3 to,GCABJCKPBLL f,float speed,out double seconds,string allowedDestination=null){
  seconds=double.PositiveInfinity;
  if(speed<=0||!ReliefPath(from,to,f,allowedDestination,false,out var points,out double length))return false;
  seconds=length/speed;return double.IsFinite(seconds);
 }
 static double DefenseHomePower(DPEPLODJFLG target,List<Wo_DeployTeamCtrl> teams)=>DefenseRosterPower(target,AttackReserved(teams));
 static double DefenseRosterPower(DPEPLODJFLG target,HashSet<IntPtr> deployed){
  // KCDPGJMNHBD(city) pairs expedition-eligible commanders with ready units;
  // it can be zero for an occupied city that still has defending soldiers.
  var seen=new HashSet<IntPtr>();long soldiers=0,raw=0;int units=0;
  if(target.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in target.AMPFPDCFKML.PBJLDMLAPFH){
   if(a==null||a.CMHBAAEHCPF<=0||deployed.Contains(a.Pointer)||!seen.Add(a.Pointer))continue;
   units++;soldiers+=a.CMHBAAEHCPF;raw+=Math.Max(0,a.KCDPGJMNHBD());
  }
  double expedition=Power(target),power=Math.Max(expedition,raw);
  if(Gate("defense-home:"+target.GNBJMIDPNMF,15))Note($"defense-home city={target.GNBJMIDPNMF} units={units} soldiers={soldiers} rawPower={raw} expeditionPower={expedition:F0} defensePower={power:F0} excludesDeployed=true");
  return power;
 }
 static double TeamArrival(Wo_DeployTeamCtrl t,Vector3 target){
  if(!t||t.GetMoveSpeed()<=0)return double.PositiveInfinity;
  if(t.m_deployState==BCLMBKEEEMG.Camp&&Vector3.Distance(t.GetPosition(),target)>2.2f)return double.PositiveInfinity;
  if(t.m_deployState==BCLMBKEEEMG.Expedition&&(t.m_listMovePos==null||t.m_listMovePos.Count==0)&&Vector3.Distance(t.GetPosition(),target)>2.2f)return double.PositiveInfinity;
  double length=ArmyRemainingRoad(t,target);return length/t.GetMoveSpeed()+Math.Max(0,t.GetLeftAssembleDay())*JGPEBEJLCDM.LFNFDGLKAMD();
 }
 static bool BattleRouteEta(DPEPLODJFLG c,BKEDHFGELMK w,GCABJCKPBLL f,out double eta){
  string key=w.Pointer+":"+w.DJCAONNAOAG+":"+f.GOFNAOOIJBI+":"+c.GNBJMIDPNMF;
  if(SavedBattleQuote(c,w,f,key,RoadPolicyStamp(f),out eta))return double.IsFinite(eta);
  if(schedulerOnline){work.Add("battle-route:"+key,()=>BattleRouteQuote(c,w,f,key).GetEnumerator());eta=double.PositiveInfinity;return false;}
  foreach(var phase in BattleRouteQuote(c,w,f,key)){}eta=battleRoutes.TryGetValue(key,out var quote)?quote.Eta:double.PositiveInfinity;return double.IsFinite(eta);
 }
 static bool RelayFoodSafe(Wo_DeployTeamCtrl t,DPEPLODJFLG source,double travel){
  double duration=Math.Ceiling(travel/Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()))+TransitArrivalReserveDays;if(!double.IsFinite(duration)||duration>180)return false;
  int days=(int)Math.Max(1,duration);
  long need=Math.Max(0,(long)Math.Max(1,t.GetOneDayFood())*days-t.GetFood());
  // Assembly still lists the departing units at home. Their own provisions
  // are already included in need and must not be reserved a second time.
  var seen=TeamTroops(t);long home=0;
  foreach(var a in source.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&seen.Add(a.Pointer))home+=Math.Max(0,a.CMHBAAEHCPF);
  if(source.AMPFPDCFKML.CJOMACINGIP-ReservedFood(source.GNBJMIDPNMF)-need<home*5)return false;
  t.m_targetFoodDay=Math.Max(t.m_targetFoodDay,days);return true;
 }
 static IEnumerable<string> BattleRouteQuote(DPEPLODJFLG c,BKEDHFGELMK w,GCABJCKPBLL f,string key){
  yield return "path-prepare";
  if(!CurrentFaction(f)||c.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||w.MALCGFIEDGL==null||!w.MALCGFIEDGL.Contains(f.GOFNAOOIJBI))yield break;
  string battlefield=BattleTransitRegion(w,f);
  var route=new RoutePlan();var destination=w.HBDCHNBAMFL;var generation=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;string stamp=RoadPolicyStamp(f);
  foreach(var phase in ReliefPathSteps(c.BKBGONADDJA,destination,f,battlefield,false,route)){
   yield return phase;
   if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f)||c.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||Vector3.Distance(destination,w.HBDCHNBAMFL)>.01f)yield break;
  }
  if(RoadPolicyStamp(f)!=stamp)yield break;
  foreach(var phase in AvoidBattleCorridors(c.BKBGONADDJA,w,f,route)){yield return phase;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||RoadPolicyStamp(f)!=stamp)yield break;}
  SaveBattleRoad(c,w,f,route,stamp);
  float speed=Wo_DeployTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI,false);bool ok=route.Success&&speed>0;double eta=ok?route.Length/speed:double.PositiveInfinity;reliefRouteFailure=route.Failure;
  if(Gate("battle-route-result:"+key,15))Note($"battle-route-result source={c.GNBJMIDPNMF} faction={f.GOFNAOOIJBI} war={w.DJCAONNAOAG} destination={w.OMPCBHNDCGN?.GNBJMIDPNMF} battlefield={battlefield} accepted={ok} eta={(ok?eta+mobilizeSeconds.Value:double.PositiveInfinity):F1} reason={(ok?"validated-complete-path":reliefRouteFailure)}");
  if(battleRoutes.Count>2048)battleRoutes.Clear();
  battleRoutes[key]=(ok?eta+mobilizeSeconds.Value:double.PositiveInfinity,Environment.TickCount64+15000,RoadPolicyStamp(f));
  // Do not wait another observation interval just because path work was queued.
  if(battles.TryGetValue(w.Pointer,out var state)&&state.Name==w.DJCAONNAOAG){
   int side=w.MALCGFIEDGL[0]==f.GOFNAOOIJBI?0:1;
   if(state.RouteAwaiting[side]&&ok){state.RouteAwaiting[side]=false;state.SideNext[side]=double.NegativeInfinity;state.Next=double.NegativeInfinity;}
  }
 }
 static IEnumerable<string> DefenseSteps(GCABJCKPBLL f){
  if(!Ready()||!support.Value||!CurrentFaction(f))yield break;
  var teams=AttackTeams();var threatened=new HashSet<string>();var reserved=new HashSet<IntPtr>();
  foreach(var t in teams){yield return "threat-scan";Reserve(t,reserved);
   if(War(f,t.m_belongPower)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity??"",out var c)&&c.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI)threatened.Add(c.GNBJMIDPNMF);
  }
  var owned=f.LHGKFIOICMM()?.ToArray();if(owned==null)yield break;
  foreach(string id in threatened){
   if(!CurrentFaction(f)||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(id,out var target)||target.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)continue;
   if(target.NPKOEOFGNCK()){
    if(Gate("defense-battle-handoff:"+id,10))Note($"defense-handoff target={id} faction={f.GOFNAOOIJBI} gameDay={FDJBDOAONLG.PLOCBFJAEHB:F4} reason=already-in-battle evaluator=battle-support");continue;
   }
   var foes=new List<ReinforcementTimeline.Wave>();var friends=new List<ReinforcementTimeline.Wave>();
   foreach(var t in teams){yield return "arrival-scan";
    bool relay=defenseOrders.TryGetValue(t.Pointer,out var o)&&SameDefense(o)&&o.Target==id;
    if(t.m_warInfo!=null||(!relay&&t.m_targetCity!=id))continue;
    double at=TeamArrival(t,target.BKBGONADDJA);if(!double.IsFinite(at))continue;
    if(t.m_belongPower==f.GOFNAOOIJBI)friends.Add(new(at,Math.Max(0,t.GetCombatVal())));
    else if(War(f,t.m_belongPower))foes.Add(new(at,Math.Max(0,t.GetCombatVal())));
   }
   if(foes.Count==0)continue;
   double contact=foes.Min(x=>x.At),horizon=foes.Max(x=>x.At)+Math.Max(30,JGPEBEJLCDM.LFNFDGLKAMD()*10);
   var sources=new List<(DPEPLODJFLG City,double Eta)>();
   foreach(var c in owned){yield return "source-route";
    if(c==null||c.Pointer==target.Pointer||!DistributionCity(c,out _))continue;
    string why=SupportSourceRules(c,teams,reserved,true);if(why!=null){DefenseBlocked(f,id,c.GNBJMIDPNMF,why);continue;}
    var route=new RoutePlan();foreach(var phase in ReliefPathSteps(c.BKBGONADDJA,target.BKBGONADDJA,f,null,false,route)){yield return phase;if(!CurrentFaction(f)||target.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)yield break;}
    float routeSpeed=Wo_DeployTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI,false);
    if(!route.Success||routeSpeed<=0){DefenseBlocked(f,id,c.GNBJMIDPNMF,"no-complete-permitted-route");continue;}double eta=route.Length/routeSpeed;
    eta+=mobilizeSeconds.Value;if(eta>maxTravelSeconds.Value){DefenseBlocked(f,id,c.GNBJMIDPNMF,"arrival-too-late");continue;}sources.Add((c,eta));
   }
   sources.Sort((x,y)=>x.Eta.CompareTo(y.Eta));int sent=0;
   foreach(var candidate in sources){yield return "relay-source";
    if(!CurrentFaction(f)||target.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||target.NPKOEOFGNCK())break;
    teams=AttackTeams();if(!DefenseThreat(target,f,teams))break;reserved.Clear();foreach(var t in teams)Reserve(t,reserved);
    RefreshDefenseWaves(f,target,teams,friends,foes);if(foes.Count==0)break;
    contact=foes.Min(x=>x.At);horizon=foes.Max(x=>x.At)+Math.Max(30,JGPEBEJLCDM.LFNFDGLKAMD()*10);
    var c=candidate.City;string why=SupportSourceRules(c,teams,reserved,true);if(why!=null){DefenseBlocked(f,id,c.GNBJMIDPNMF,why);continue;}
    // Before contact, there is no observed casualty rate. Use a labelled
    // conservative planning assumption, not fabricated combat telemetry.
    double eta=candidate.Eta,own=DefenseRosterPower(target,reserved),loss=foes.Sum(x=>x.Strength)/Math.Max(60,JGPEBEJLCDM.LFNFDGLKAMD()*20);
    int need=ReinforcementTimeline.Need(own,0,loss,0,eta,Math.Max(eta,horizon),friends,foes,coverage.Value,contact,out string reason,out double hold,true);
    Note($"defense-forecast faction={f.GOFNAOOIJBI} target={id} source={c.GNBJMIDPNMF} ownPower={own} enemyPower={foes.Sum(x=>x.Strength):F0} enemyEta={contact:F1} supportEta={eta:F1} friendlyWaves={friends.Count} lossPowerPerSec={loss:F1} lossBasis=precontact-assumption-capped-25pct holdSeconds={hold:F1} needPower={need} reason={reason}");
    if(need<=0)continue;
    var tnew=GenerateMarchRelief(c,target,f,need,candidate.Eta,teams,reserved);if(!tnew){DefenseBlocked(f,id,c.GNBJMIDPNMF,"assembly-rejected-see-assembly-block");continue;}
    bool committed=false;
    try {
    var latest=AttackTeams();
    if(!CurrentFaction(f)||target.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||target.NPKOEOFGNCK()||!DefenseThreat(target,f,latest)||IncomingHostile(c,f)){
     DismissSupport(tnew);DefenseBlocked(f,id,c.GNBJMIDPNMF,"ownership-battle-or-source-threat-changed");continue;
    }
    if(!RouteSeconds(c.BKBGONADDJA,target.BKBGONADDJA,f,tnew.GetMoveSpeed(),out double actual)){DismissSupport(tnew);DefenseBlocked(f,id,c.GNBJMIDPNMF,"generated-route-rejected");continue;}
    actual+=Math.Max(mobilizeSeconds.Value,Math.Max(0,tnew.GetLeftAssembleDay())*JGPEBEJLCDM.LFNFDGLKAMD());
    if(actual>maxTravelSeconds.Value||!RelayFoodSafe(tnew,c,actual)||ReinforcementTimeline.Need(own,0,loss,0,actual,Math.Max(actual,horizon),friends,foes,coverage.Value,contact,out _,out _,true)<=0){DismissSupport(tnew);DefenseBlocked(f,id,c.GNBJMIDPNMF,"actual-arrival-food-or-demand-changed");continue;}
    // Native assembly uses a friendly city transfer destination. After native
    // departure we switch to non-entry rally routing; the entry hook protects
    // against a very short route arriving before that queued reassessment.
    tnew.m_targetCity=id;tnew.m_isEnterCity=true;
    defenseOrders[tnew.Pointer]=new DefenseOrder{Team=tnew,Id=tnew.m_id,Faction=f.GOFNAOOIJBI,Source=c.GNBJMIDPNMF,Target=id,Position=tnew.GetPosition(),ProgressPosition=tnew.GetPosition(),Day=FDJBDOAONLG.PLOCBFJAEHB,ProgressDay=FDJBDOAONLG.PLOCBFJAEHB};
    committed=true;if(!tnew.gameObject.activeSelf)tnew.gameObject.SetActive(true);
    friends.Add(new(actual,Math.Max(0,tnew.GetCombatVal())));sent++;BackfillAfterCommit(c,target,f);
    Note($"defense-relay-ordered sourceGovernor={c.AMPFPDCFKML.LDLIJCDHLGO} targetGovernor={target.AMPFPDCFKML.LDLIJCDHLGO} faction={f.GOFNAOOIJBI} target={id} source={c.GNBJMIDPNMF} team={tnew.m_id} eta={actual:F1} soldiers={tnew.GetSoldierNum(false)} power={tnew.GetCombatVal()} wave={friends.Count} nativeDeparturePending=true");
    } catch {if(!committed&&tnew){try{DismissSupport(tnew);}catch{}}throw;}
   }
   Note($"defense-summary faction={f.GOFNAOOIJBI} target={id} candidates={sources.Count} sent={sent} waves={friends.Count}");
  }
 }
 static void RefreshDefenseWaves(GCABJCKPBLL f,DPEPLODJFLG target,List<Wo_DeployTeamCtrl> teams,List<ReinforcementTimeline.Wave> friends,List<ReinforcementTimeline.Wave> foes){
  friends.Clear();foes.Clear();
  foreach(var t in teams){
   bool relay=defenseOrders.TryGetValue(t.Pointer,out var o)&&SameDefense(o)&&o.Target==target.GNBJMIDPNMF;
   if(t.m_warInfo!=null||(!relay&&t.m_targetCity!=target.GNBJMIDPNMF))continue;
   double at=TeamArrival(t,target.BKBGONADDJA);if(!double.IsFinite(at))continue;
   if(relay){
    // Queue latency is not lack of movement. Sample the live position before
    // applying the stall exclusion, including when the watch job has not run.
    SampleDefenseProgress(o);
    if(t.m_deployState==BCLMBKEEEMG.Expedition&&FDJBDOAONLG.PLOCBFJAEHB-o.ProgressDay>2){
     if(Gate("defense-wave-stalled:"+o.Id,10))Note($"defense-wave-excluded team={o.Id} target={o.Target} reason=position-unchanged days={FDJBDOAONLG.PLOCBFJAEHB-o.ProgressDay:F2}");continue;
    }
   }
   if(relay&&t.m_deployState==BCLMBKEEEMG.Assemble){
    double age=Math.Max(0,FDJBDOAONLG.PLOCBFJAEHB-o.Day)*JGPEBEJLCDM.LFNFDGLKAMD();if(age>Math.Max(30,5*JGPEBEJLCDM.LFNFDGLKAMD()))continue;
    at+=Math.Max(0,mobilizeSeconds.Value-age-Math.Max(0,t.GetLeftAssembleDay())*JGPEBEJLCDM.LFNFDGLKAMD());
   }
   if(t.m_belongPower==f.GOFNAOOIJBI)friends.Add(new(at,Math.Max(0,t.GetCombatVal())));
   else if(War(f,t.m_belongPower))foes.Add(new(at,Math.Max(0,t.GetCombatVal())));
  }
 }
 static void DefenseBlocked(GCABJCKPBLL f,string target,string source,string why){if(Gate("defense-block:"+target+":"+source+":"+why,15))Note($"defense-blocked faction={f.GOFNAOOIJBI} target={target} source={source} reason={why}");}
}
