using System;using System.Linq;using System.Collections.Generic;using UnityEngine;
public sealed partial class StrategicSupport {
 sealed class JointAttack {
  public string Key,Faction,Enemy;public DPEPLODJFLG Target,Stage;public IntPtr World;
  public long Capacity;public double Deadline,Checked=-1;public int Required;public bool Approved,Ending,NativeMuster;
  public readonly List<AttackOrder> Members=new();
 }
 static readonly Dictionary<string,JointAttack> jointAttacks=new();
 static readonly Dictionary<IntPtr,JointAttack> jointAttackTeams=new();
 static readonly Dictionary<string,(double Until,long Capacity,int Required)> jointAttackRetries=new();
 // Only negative availability is shared. Never reuse approval, a path,
 // combat strength or a reservation. The donor set is stage-dependent.
 static readonly Dictionary<string,(double Day,int Stamp)> shortPools=new();
 static string PoolKey(GCABJCKPBLL f,string enemy,List<DPEPLODJFLG> pool)=>
  f.GOFNAOOIJBI+"/"+enemy+"/"+string.Join(",",pool.Select(x=>x.Pointer.ToInt64()).OrderBy(x=>x));
 static int PoolStamp(GCABJCKPBLL f,List<DPEPLODJFLG> pool,List<Wo_DeployTeamCtrl> teams){
  var stamp=new HashCode();stamp.Add(f.HEJGKKKAHMB/10000);
  foreach(var c in pool.OrderBy(c=>c.Pointer.ToInt64())){
   var row=c.AMPFPDCFKML;stamp.Add(row?.FCCCAEMCIEL);stamp.Add(row?.LDLIJCDHLGO);stamp.Add(c.NPKOEOFGNCK());
   if(row==null)continue;
   if(f.FCMJCOGCDFK.TryGetValue(row.LDLIJCDHLGO??"",out var g)&&g!=null){stamp.Add(g.HJDLBLHKFGL);stamp.Add(g.HNKGEINDHNC);}
   stamp.Add(c.KMPECJMDLEB?.Count??0);stamp.Add(row.CJOMACINGIP/100000);
   if(row.PBJLDMLAPFH!=null)foreach(var unit in row.PBJLDMLAPFH)if(unit!=null){
    stamp.Add(unit.Pointer);stamp.Add(unit.CMHBAAEHCPF/1000);stamp.Add(unit.HBNILBFAPJA);
   }
  }
  foreach(var t in teams)if(t.m_belongPower==f.GOFNAOOIJBI||!string.IsNullOrEmpty(t.m_targetCity)&&War(f,t.m_belongPower)){
   stamp.Add(t.m_id);stamp.Add(t.m_targetCity);stamp.Add(t.m_deployState);
  }
  return stamp.ToHashCode();
 }
 static bool ShortPool(GCABJCKPBLL f,string enemy,List<DPEPLODJFLG> pool,List<Wo_DeployTeamCtrl> teams){
  if(shortPools.Count==0)return false;
  string key=PoolKey(f,enemy,pool);if(!shortPools.TryGetValue(key,out var prev))return false;
  double age=FDJBDOAONLG.PLOCBFJAEHB-prev.Day;
  if(age<0||age>=9||prev.Stamp!=PoolStamp(f,pool,teams)){shortPools.Remove(key);return false;}
  if(Gate("joint-pool-wait:"+key,15))Note($"joint-pool-wait faction={f.GOFNAOOIJBI} enemy={enemy} donors={pool.Count} age={age:F1} reason=unchanged-shortage");
  return true;
 }
 static string JointAttackKey(string faction,string target)=>faction+"/"+target;
 static bool JointAttackOwned(Wo_DeployTeamCtrl t)=>t&&jointAttackTeams.TryGetValue(t.Pointer,out var g)&&!g.Ending&&g.World==AKPDLMELHJO.GLCKKGJNMFO?.Pointer&&g.Members.Any(o=>o.Id==t.m_id&&o.Team.Pointer==t.Pointer&&o.Faction==t.m_belongPower);
 static bool JointOperationOwned(Wo_DeployTeamCtrl t)=>JointHuntOwned(t)||JointAttackOwned(t);
 static bool JointSourceHeld(string city)=>jointAttacks.Values.Any(g=>!g.Ending&&g.Members.Any(o=>o.City==city));
 static List<DPEPLODJFLG> JointDonors(DPEPLODJFLG stage,GCABJCKPBLL f){var pool=new List<DPEPLODJFLG>();foreach(var entry in AKPDLMELHJO.GLCKKGJNMFO)if(entry.Value?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI)pool.Add(entry.Value);if(pool.Count<2)return pool;var position=stage.BKBGONADDJA;return pool.OrderBy(c=>Vector3.Distance(c.BKBGONADDJA,position)).Take(12).ToList();}
 sealed class JointCapacity {public bool Ready;}
 static IEnumerable<string> JointCapacitySteps(DPEPLODJFLG stage,DPEPLODJFLG target,GCABJCKPBLL f,int required,JointCapacity review){
  string key=JointAttackKey(f.GOFNAOOIJBI,target.GNBJMIDPNMF);
  bool retrying=jointAttackRetries.TryGetValue(key+"/"+stage.GNBJMIDPNMF,out var retry);
  if(jointAttacks.ContainsKey(key)||retrying&&FDJBDOAONLG.PLOCBFJAEHB<retry.Until)yield break;
  long capacity=0;int donors=0;
  var pool=JointDonors(stage,f);if(pool.Count<2||ShortPool(f,target.AMPFPDCFKML.FCCCAEMCIEL,pool,AttackTeams()))yield break;
  foreach(var c in pool){
   yield return "joint-candidate-capacity";
   if(jointAttacks.ContainsKey(key)||!CurrentFaction(f)||target?.AMPFPDCFKML==null)yield break;
   if(!JointAttackSource(c,target,f,AttackTeams(),out long budget))continue;
   capacity+=budget;
   if(++donors>=2&&(!retrying||capacity>retry.Capacity*1.1||required<retry.Required*.9)){
    review.Ready=true;yield break;
   }
  }
 }
 static bool JointMemberSafe(AttackOrder o)=>LiveTeam(o.Team)&&o.Team.m_id==o.Id&&o.Team.m_belongPower==o.Faction&&!ManualProtected(o.Team)&&!o.Team.m_isPrivate&&!o.Team.IncludePlayer()&&!o.Team.m_responseToPlayer;
 static long JointAttackPower(JointAttack g){
  long power=0;var units=new HashSet<IntPtr>();var heroes=new HashSet<string>();
  foreach(var o in g.Members){if(!JointMemberSafe(o))continue;var t=o.Team;if(t.m_dicDeployArmy==null||t.m_listHero==null)return 0;
   foreach(var h in t.m_listHero)if(h==null||!heroes.Add(h.GNBJMIDPNMF))return 0;
   foreach(var row in t.m_dicDeployArmy)if(row.Value!=null)foreach(var a in row.Value)if(a==null||!units.Add(a.Pointer))return 0;
   power+=Math.Max(0,t.GetCombatVal());
  }return power;
 }
 static bool JointAttackSource(DPEPLODJFLG c,DPEPLODJFLG target,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,out long budget,HashSet<IntPtr> reserved=null){
  budget=0;reserved??=AttackReserved(teams);
  return c?.AMPFPDCFKML!=null&&AttackReadinessWithRoster(c,f,c.AMPFPDCFKML.LDLIJCDHLGO,teams,out budget,reserved)==null&&budget>0
   &&AttackPermission(c,f,c.AMPFPDCFKML.LDLIJCDHLGO,target.AMPFPDCFKML.FCCCAEMCIEL)&&!HuntMusterCity(c)
   &&ViableSource(c,teams,reserved)&&HomeOfficers(c,teams).Count>2;
 }
 static IEnumerable<string> JointAttackSteps(DPEPLODJFLG stage,DPEPLODJFLG target,GCABJCKPBLL f)=>PlanJointAttack(stage,target,f,new());
 static IEnumerable<string> PlanJointAttack(DPEPLODJFLG stage,DPEPLODJFLG target,GCABJCKPBLL f,HashSet<string> unavailable){
  string enemy=target.AMPFPDCFKML.FCCCAEMCIEL??"";
  if(unavailable.Contains(enemy))yield break;
  RestoreJointAttacks();string key=JointAttackKey(f.GOFNAOOIJBI,target.GNBJMIDPNMF);
  bool retrying=jointAttackRetries.TryGetValue(key+"/"+stage.GNBJMIDPNMF,out var retry);
  if(jointAttacks.ContainsKey(key)||!CurrentFaction(f)||retrying&&FDJBDOAONLG.PLOCBFJAEHB<retry.Until)yield break;
  var donors=JointDonors(stage,f);if(donors.Count<2)yield break;
  var snapshot=AttackTeams();
  if(ShortPool(f,enemy,donors,snapshot)||!EnemyTarget(stage,target,f,stage.AMPFPDCFKML.LDLIJCDHLGO,snapshot))yield break;
  int required=AttackDefense(target,snapshot);
  var choices=new List<(DPEPLODJFLG City,int Days)>();long capacity=0;
  var g=new JointAttack{Key=key,Faction=f.GOFNAOOIJBI,Enemy=target.AMPFPDCFKML.FCCCAEMCIEL,Target=target,Stage=stage,World=AKPDLMELHJO.GLCKKGJNMFO.Pointer,Required=required,Capacity=capacity};jointAttacks[key]=g;
  Note($"offense-joint-preparing faction={g.Faction} target={target.GNBJMIDPNMF} stage={stage.GNBJMIDPNMF} requiredAdjusted={required} donorCandidates={donors.Count}");
  bool committed=false;string preparationReason="preparation-incomplete";
  try{
   // Reserve the target while yielding so solo dispatch can still preempt.
   // Do not ask the pathfinder for any road until two donors are plausible.
   var eligible=new List<DPEPLODJFLG>();
   var measured=new Dictionary<IntPtr,double>();
   foreach(var c in donors){
    yield return "joint-offense-source";
    if(g.Ending||g.World!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer||!CurrentFaction(f)||target.AMPFPDCFKML?.FCCCAEMCIEL!=g.Enemy)yield break;
    var current=AttackTeams();var used=AttackReserved(current);
    if(JointAttackSource(c,target,f,current,out long budget,used)){
     capacity+=budget;eligible.Add(c);
     measured[c.Pointer]=formationSamples.ContainsKey((c.Pointer,false))?RecentFormation(c.Pointer,false,HuntReadiness(c,current,used)):double.PositiveInfinity;
    }
   }
   g.Capacity=capacity;
   if(eligible.Count<2){
    if(shortPools.Count>512)shortPools.Clear();
    shortPools[PoolKey(f,g.Enemy,donors)]=(FDJBDOAONLG.PLOCBFJAEHB,PoolStamp(f,donors,AttackTeams()));
    unavailable.Add(g.Enemy??"");preparationReason="fewer-than-two-eligible-sources";yield break;
   }
   if(retrying&&capacity<=retry.Capacity*1.1&&required>=retry.Required*.9){ReleaseJointAttack(g);yield break;}
   var attackPath=new RoutePlan();foreach(var phase in AttackRouteSteps(stage,target,f,attackPath)){yield return "joint-offense-"+phase;if(g.Ending)yield break;}
   if(!attackPath.Success){preparationReason="attack-route-blocked";yield break;}
   int march=CapacityJourneyDays(attackPath.Length,Wo_DeployTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI,false),JGPEBEJLCDM.LFNFDGLKAMD());
   if(march>attackMaxDays.Value){preparationReason="stage-too-distant days="+march;yield break;}
   foreach(var c in eligible){
    yield return "joint-offense-road";
    if(g.Ending||g.World!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer||!CurrentCity(stage,f,stage.AMPFPDCFKML.LDLIJCDHLGO)||!AttackableOwner(f,g.Enemy)||target.AMPFPDCFKML.FCCCAEMCIEL!=g.Enemy){preparationReason="planning-context-changed";yield break;}

    var road=new RoutePlan();foreach(var phase in ReliefPathSteps(c.BKBGONADDJA,stage.BKBGONADDJA,f,null,false,road)){yield return "joint-offense-"+phase;if(g.Ending)yield break;}
    if(!road.Success||FirstCorridorBlock(road.Points,null,f)!=null)continue;
    int days=c.Pointer==stage.Pointer?0:CapacityJourneyDays(road.Length,Wo_DeployTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI,false),JGPEBEJLCDM.LFNFDGLKAMD());
    if(days<0||days>Math.Min(40,attackMaxDays.Value))continue;choices.Add((c,days));
   }
   if(choices.Count<2){preparationReason="fewer-than-two-reachable-sources";yield break;}
   if(KnownShortfall(choices.Select(x=>measured[x.City.Pointer]),required)){
    Note($"joint-preflight target={target.GNBJMIDPNMF} reason=measured-shortfall noArmyCreated=true");ReleaseJointAttack(g);yield break;
   }
   foreach(var choice in choices.OrderBy(x=>x.Days)){
    if(g.Members.Count>=6||JointAttackPower(g)>=required)break;
    yield return "joint-offense-assemble";var c=choice.City;var teams=AttackTeams();
    if(g.Ending){preparationReason="planning-ended";yield break;}
    if(JointTargetBusy(target,g.Faction)){preparationReason="target-battle-started";yield break;}
    var reserved=AttackReserved(teams);if(!JointAttackSource(c,target,f,teams,out _,reserved)||!CurrentFaction(f))continue;
    Wo_DeployTeamCtrl t;int previous=capacityTransferFoodDays;offenseGenerating=true;
    try{capacityTransferFoodDays=attackMaxDays.Value+80;t=GenerateSupport(c,int.MaxValue,teams,reserved);}finally{offenseGenerating=false;capacityTransferFoodDays=previous;}
    if(!t)continue;
    var o=new AttackOrder{Team=t,Id=t.m_id,City=c.GNBJMIDPNMF,Target=target.GNBJMIDPNMF,Faction=f.GOFNAOOIJBI,Enemy=g.Enemy,Governor=c.AMPFPDCFKML.LDLIJCDHLGO,Day=FDJBDOAONLG.PLOCBFJAEHB};
    g.Members.Add(o);jointAttackTeams[t.Pointer]=g;t.m_targetCity="";t.m_isEnterCity=false;t.m_attackTarget=null;t.m_tmpTargetPos=stage.BKBGONADDJA;t.m_targetFoodDay=attackMaxDays.Value+80;
    // A frame may elapse before the next donor is built. Keep the native
    // assembly dormant until the whole group is approved; StartDeploy also
    // guards callbacks already queued by the native generator.
    if(t.gameObject.activeSelf)t.gameObject.SetActive(false);
    int attackDays=CapacityJourneyDays(attackPath.Length,t.GetMoveSpeed(),JGPEBEJLCDM.LFNFDGLKAMD());
    if(!JointMemberSafe(o)){preparationReason="member-ownership-changed";yield break;}
    int morale=t.GetMorale();
    string blocked=attackDays<=0||attackDays>attackMaxDays.Value?"travel-too-long":morale<AttackLaunchMorale?"low-morale":
     !AttackPermission(c,f,o.Governor,g.Enemy)?"governor-or-control":!AttackFoodSafe(c,f,t,t.m_targetFoodDay)?"food-reserve":null;
    if(blocked!=null){
      Note($"offense-joint-skip source={o.City} target={o.Target} travelDays={attackDays} morale={morale} reason={blocked}");
      g.Members.Remove(o);jointAttackTeams.Remove(t.Pointer);ReturnJointMember(o,g);continue;
     }
   }
   if(g.Ending)yield break;
   long finalPower=JointAttackPower(g);if(g.Members.Count==0||finalPower<required){preparationReason=$"insufficient-combined-power actual={finalPower} required={required}";yield break;}
   var approvalBlock=JointAttackBlock(g);if(approvalBlock!=null){preparationReason="approval-"+approvalBlock;yield break;}
   if(g.Members.Any(o=>!CanNativeMuster(o.Team))){preparationReason="native-muster-state-changed "+string.Join(";",g.Members.Select(o=>MusterState(o.Team)));yield break;}
   g.NativeMuster=true;foreach(var o in g.Members)PrepareNativeMuster(o.Team,stage);
   g.Deadline=FDJBDOAONLG.PLOCBFJAEHB+50;g.Approved=true;SaveJointAttack(g);committed=true;
   foreach(var o in g.Members){DayReady("attack-source:"+o.City,0,true);if(!o.Team.gameObject.activeSelf)o.Team.gameObject.SetActive(true);}
   Note($"offense-joint-approved faction={g.Faction} target={target.GNBJMIDPNMF} stage={stage.GNBJMIDPNMF} teams=[{string.Join(",",g.Members.Select(o=>o.Id))}] combinedAdjusted={JointAttackPower(g)} requiredAdjusted={required} deadline={g.Deadline} nativeAssembly=true actualChildArrivalRequired=true");
  }finally{if(!committed)EndJointAttack(g,preparationReason);}
 }
 static bool RouteJointAttack(AttackOrder o,JointAttack g){
  var t=o.Team;if(!g.Approved||!JointMemberSafe(o)||t.m_isStarting||t.m_deployState==BCLMBKEEEMG.Assemble||t.m_warInfo!=null||t.m_targetWarInfo!=null)return false;
  if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(g.Faction,out var f))return false;
  if(Vector3.Distance(t.GetPosition(),g.Stage.BKBGONADDJA)<=1){t.ClearTarget(false);t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.StartCamp();return true;}
  // MoveRelief installs a validated physical path and enables the native agent.
  return MoveRelief(t,g.Stage,null,false,f);
 }
 static void ReleaseJointAttack(JointAttack g){
  g.Ending=true;if(jointAttacks.TryGetValue(g.Key,out var current)&&ReferenceEquals(current,g))jointAttacks.Remove(g.Key);
  bool sameWorld=g.World==AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  if(g.Approved&&sameWorld&&g.Stage!=null)jointAttackRetries[g.Key+"/"+g.Stage.GNBJMIDPNMF]=(FDJBDOAONLG.PLOCBFJAEHB+15,-1,g.Required);
  foreach(var o in g.Members){if(jointAttackTeams.TryGetValue(o.Team.Pointer,out var held)&&ReferenceEquals(held,g))jointAttackTeams.Remove(o.Team.Pointer);if(sameWorld)DeleteJointAttackSave(g,o);}
 }
 static void EndJointAttack(JointAttack g,string reason){
  if(g.Ending)return;ReleaseJointAttack(g);Report($"offense-joint-ended faction={g.Faction} target={g.Target?.GNBJMIDPNMF} reason={reason} members={g.Members.Count}",()=>Military(g.Faction,"합동 작전 종료",JCity(g.Target?.GNBJMIDPNMF)+" 방면"));
  if(g.World!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer)return;
  bool insufficient=reason.StartsWith("insufficient-combined-power",StringComparison.Ordinal)||reason.StartsWith("deadline-",StringComparison.Ordinal);
  if(g.Stage!=null&&reason!="fewer-than-two-eligible-sources")jointAttackRetries[g.Key+"/"+g.Stage.GNBJMIDPNMF]=(FDJBDOAONLG.PLOCBFJAEHB+15,insufficient?g.Capacity:-1,g.Required);
  foreach(var o in g.Members)ReturnJointMember(o,g);
 }
 static void ReturnJointMember(AttackOrder o,JointAttack g){
  var t=o.Team;if(!JointMemberSafe(o)||t.m_warInfo!=null||t.m_targetWarInfo!=null||t.m_isEnterCity||OtherCampaignOrder(t)||(!string.IsNullOrEmpty(t.m_targetCity)&&t.m_targetCity!=g.Stage.GNBJMIDPNMF))return;
  if(t.m_deployState==BCLMBKEEEMG.Assemble){if(g.NativeMuster)CancelPendingMuster(t,o.City);DismissSupport(t);return;}
  campaignGoals[t.Pointer]=new(){Id=t.m_id,Faction=t.m_belongPower,Goal=o.City,Returning=true};
  t.ClearTarget(false);t.m_targetCity="";t.m_tmpTargetCity="";t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.StartCamp();AfterCampaignDay(t);
 }

 static bool GuardJointAttack(Wo_DeployTeamCtrl t){
  if(!JointAttackOwned(t))return true;var g=jointAttackTeams[t.Pointer];var o=g.Members.First(x=>x.Team.Pointer==t.Pointer&&x.Id==t.m_id);
  if(!JointMemberSafe(o)){EndJointAttack(g,"member-player-command");return true;}
  // Preparation is cooperative, not a rejected plan. A native callback in
  // between donor steps must wait rather than dismiss the first contingent.
  if(!g.Approved)return false;
  if(g.NativeMuster&&(t.m_listAssemblyCtrl?.Count??0)>0)return false;
  string block=JointAttackBlock(g);if(block==null)return true;
  EndJointAttack(g,"departure-"+block);return false;
 }
 // A plan can outlive the initial target scan. A third party may begin
 // a siege while donors are travelling. The city's flag and roster can
 // update on different ticks, so check both at the actual commitment.
 static bool JointTargetBusy(DPEPLODJFLG target,string owner){
  bool blocked=target.NPKOEOFGNCK();
  var live=JCCFMNEPIHL.NHMPIFHGAEK;
  if(live!=null)foreach(var pair in live){
   var t=pair.Value;if(!t)continue;
   var w=t.m_warInfo;
   if(w?.OMPCBHNDCGN?.Pointer!=target.Pointer||!CorridorWarAlive(w))continue;
   if(WarSide(w,owner)>=0)return false;
   blocked=true;
  }
  return blocked;
 }
 static string JointAttackBlock(JointAttack g){
  if(g.World!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer)return "world-changed";
  if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(g.Faction,out var f)||!CurrentFaction(f)||NativeOffenseDisabled()||offensive?.Value!=true)return "faction-or-policy";
  if(g.Target?.AMPFPDCFKML?.FCCCAEMCIEL!=g.Enemy||!AttackableOwner(f,g.Enemy))return "target-changed";
  if(JointTargetBusy(g.Target,g.Faction))return "target-battle-started";
  if(JointAttackPower(g)<=0&&g.Members.Count>0)return "invalid-or-duplicate-roster";
  if(g.Stage?.AMPFPDCFKML?.FCCCAEMCIEL!=g.Faction||!AttackPermission(g.Stage,f,g.Stage.AMPFPDCFKML.LDLIJCDHLGO,g.Enemy)||IncomingHostile(g.Stage,f))return "staging-unsafe";
  foreach(var o in g.Members){var t=o.Team;
   if(!JointMemberSafe(o))return "member-lost-or-player-command";
   if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.City,out var c)||!AttackPermission(c,f,o.Governor,g.Enemy))return "source-protected-or-policy";
   if(t.m_deployState==BCLMBKEEEMG.Assemble&&IncomingHostile(c,f))return "source-under-attack";
   if(t.m_deployState==BCLMBKEEEMG.Assemble&&!(g.NativeMuster&&MusterStarted(t))&&!AttackFoodSafe(c,f,t,t.m_targetFoodDay))return "source-food-reserve";
   if(t.m_warInfo!=null||t.m_targetWarInfo!=null)continue;
   if(t.GetMorale()<40)return "low-morale";
   if(t.m_deployState!=BCLMBKEEEMG.Assemble&&t.GetFood()<=0)return "no-food";
   if(t.m_isEnterCity||OtherCampaignOrder(t)||(!string.IsNullOrEmpty(t.m_targetCity)&&t.m_targetCity!=g.Stage.GNBJMIDPNMF))return "replacement-order";
  }return null;
 }
 static void CheckJointAttack(JointAttack g){
  if(g.Ending||!g.Approved||FDJBDOAONLG.PLOCBFJAEHB-g.Checked<1)return;g.Checked=FDJBDOAONLG.PLOCBFJAEHB;
  if(HandoffJointAttackBattle(g))return;
  string block=JointAttackBlock(g);if(block!=null){EndJointAttack(g,block);return;}
  var arrived=g.Members.Where(o=>o.Team.m_deployState!=BCLMBKEEEMG.Assemble&&(o.Team.m_listAssemblyCtrl?.Count??0)==0&&!o.Team.m_isStarting&&Vector3.Distance(o.Team.GetPosition(),g.Stage.BKBGONADDJA)<=1).ToList();
  bool expired=FDJBDOAONLG.PLOCBFJAEHB>=g.Deadline;
  if(arrived.Count!=g.Members.Count&&!expired){foreach(var o in g.Members)if(o.Team.m_deployState==BCLMBKEEEMG.Expedition&&(o.Team.m_listMovePos?.Count??0)==0)RouteJointAttack(o,g);return;}
  // Deadline never extends. Only real arrivals count; late members are returned.
  long ready=arrived.Sum(o=>(long)o.Team.GetCombatVal());
  if(arrived.Count==0||(arrived.Count!=g.Members.Count&&ready<g.Required)){EndJointAttack(g,"deadline-insufficient-arrivals");return;}
  foreach(var late in g.Members.Except(arrived).ToArray()){
   DeleteJointAttackSave(g,late);jointAttackTeams.Remove(late.Team.Pointer);g.Members.Remove(late);
   ReturnJointMember(late,g);
  }
  var lead=arrived.OrderByDescending(o=>o.Team.GetCombatVal()).First();long men=arrived.Sum(o=>(long)o.Team.GetSoldierNum(false));
  foreach(var o in arrived.Where(o=>!ReferenceEquals(o,lead))){
   if(JointAttackBlock(g)!=null||Vector3.Distance(o.Team.GetPosition(),lead.Team.GetPosition())>2){EndJointAttack(g,"merge-precondition");return;}
   o.Team.MergeToTeam(lead.Team);
   if(LiveTeam(o.Team)&&o.Team.GetSoldierNum(false)>0){EndJointAttack(g,"native-merge-failed");return;}
   DeleteJointAttackSave(g,o);jointAttackTeams.Remove(o.Team.Pointer);g.Members.Remove(o);
  }
  var t=lead.Team;var f=FDJBDOAONLG.FNILOFPFKJE[g.Faction];var required=AttackDefense(g.Target,AttackTeams());
  // Departure margin is frozen at commitment; only a major deficit cancels a committed army.
  double parity=DefenderPower(required);
  if(t.GetSoldierNum(false)!=men||t.GetCombatVal()<parity*.5||!AttackRoute(g.Stage,g.Target,f,out double length)){EndJointAttack(g,"merged-power-or-route");return;}
  int days=CapacityJourneyDays(length,t.GetMoveSpeed(),JGPEBEJLCDM.LFNFDGLKAMD());
  if(days<=0||days>attackMaxDays.Value||t.GetFood()<(long)Math.Max(1,t.GetOneDayFood())*(days+TransitArrivalReserveDays)){EndJointAttack(g,"merged-food-or-distance");return;}
  if(JointTargetBusy(g.Target,g.Faction)){EndJointAttack(g,"target-battle-started");return;}
  if(!MoveRelief(t,g.Target,null,false,f)){t.m_targetCity="";t.m_tmpTargetCity="";EndJointAttack(g,"attack-movement-failed");return;}
  ReleaseJointAttack(g);t.m_assembleCity=lead.City;RememberCampaign(t);
  Report($"offense-joint-departed faction={g.Faction} target={g.Target.GNBJMIDPNMF} team={t.m_id} power={t.GetCombatVal()} soldiers={men} physicalArrivalVerified=true",()=>Military(g.Faction,"합류 후 진격",JTeam(t)+" → "+JCity(g.Target.GNBJMIDPNMF),men));
 }
 static bool HandoffJointAttackBattle(JointAttack g){
  if(g.World!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(g.Faction,out var f))return false;
  var war=g.Members.Select(o=>o.Team?.m_warInfo).FirstOrDefault(w=>w!=null);
  if(war==null)war=AttackTeams().Select(t=>t.m_warInfo).FirstOrDefault(w=>w?.OMPCBHNDCGN?.Pointer==g.Target.Pointer&&WarSide(w,g.Faction)>=0);
  if(war==null||WarSide(war,g.Faction)<0)return false;
  ReleaseJointAttack(g);
  foreach(var o in g.Members){var t=o.Team;if(!JointMemberSafe(o)||t.m_warInfo!=null||t.m_targetWarInfo!=null||t.m_isEnterCity||OtherCampaignOrder(t)||(!string.IsNullOrEmpty(t.m_targetCity)&&t.m_targetCity!=g.Stage.GNBJMIDPNMF))continue;
   if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.City,out var c)||!AttackPermission(c,f,o.Governor,g.Enemy)){ReturnJointMember(o,g);continue;}
   if(!PreparedBattlePath(t.GetPosition(),war,f,false,out var road,out double length)){ReturnJointMember(o,g);continue;}
   int days=CapacityJourneyDays(length,t.GetMoveSpeed(),JGPEBEJLCDM.LFNFDGLKAMD());if(days<0||days>attackMaxDays.Value||t.m_deployState!=BCLMBKEEEMG.Assemble&&t.GetFood()<(long)Math.Max(1,t.GetOneDayFood())*(days+10)){ReturnJointMember(o,g);continue;}
   if(t.m_deployState==BCLMBKEEEMG.Assemble){t.m_targetCity="";t.m_attackTarget=null;t.m_targetWarInfo=war;}
   else if(!MoveRelief(t,war.OMPCBHNDCGN,war,false,f)){t.m_targetWarInfo=null;t.m_targetCity="";t.m_tmpTargetCity="";ReturnJointMember(o,g);continue;}
   missions[t.Pointer]=new(){Team=t,Id=t.m_id,War=war,Name=war.DJCAONNAOAG,Side=WarSide(war,g.Faction),Faction=g.Faction,Source=o.City,Direct=IsDirect(war),ReadyAt=battleClock,PlannedRoad=road};
   Note($"offense-joint-battle-support team={t.m_id} war={war.DJCAONNAOAG} existingContingent=true");
  }return true;
 }
}
