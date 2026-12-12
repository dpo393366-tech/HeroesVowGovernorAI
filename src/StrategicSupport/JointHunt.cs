using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
public sealed partial class StrategicSupport {
 sealed class JointHunt {
  public string Key,Faction;public IntPtr World;public Wo_DeployTeamCtrl Target;public int TargetId;public DPEPLODJFLG Staging;
  public readonly List<HuntOrder> Members=new();public bool Approved,Ending,NativeMuster;public double Started,Until;
 }
 static readonly Dictionary<string,JointHunt> jointHunts=new();
 static bool JointHuntOwned(Wo_DeployTeamCtrl t)=>t&&huntOrders.TryGetValue(t.Pointer,out var o)&&o.Id==t.m_id&&o.Joint!=null;
 static bool JointMemberLive(HuntOrder o)=>LiveTeam(o.Team)&&o.Team.m_id==o.Id&&o.Team.m_belongPower==o.Faction;
 static string JointHuntBlock(JointHunt g){
  if(!CurrentHuntTarget(g))return "target-ended";
  if(Vector3.Distance(g.Staging.BKBGONADDJA,g.Target.GetPosition())<8)return "raider-entered-rendezvous";
  if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(g.Faction,out var f)||!CurrentFaction(f)||g.Staging?.AMPFPDCFKML?.FCCCAEMCIEL!=g.Faction||!SafeLogisticsEndpoint(g.Staging,f)||IncomingHostile(g.Staging,f))return "staging-no-longer-safe";
  if(FDJBDOAONLG.PLOCBFJAEHB>g.Until)return "rendezvous-deadline";
  if((!g.Approved||g.Members.Any(o=>JointMemberLive(o)&&o.Team.m_deployState==BCLMBKEEEMG.Assemble))&&HuntDefensePending(g.Staging,f,AttackTeams(),!g.Approved))return "active-home-defense";
  foreach(var o in g.Members){
   if(!JointMemberLive(o))return "member-lost";var t=o.Team;
   if(ManualProtected(t)||t.m_isPrivate||t.IncludePlayer()||t.m_responseToPlayer)return "member-player-order";
   if(t.m_warInfo!=null||t.m_targetWarInfo!=null)return "member-joined-battle";
   if(!huntOrders.TryGetValue(t.Pointer,out var held)||!ReferenceEquals(held,o))return "member-order-replaced";
   if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Source,out var city)||city.AMPFPDCFKML?.FCCCAEMCIEL!=g.Faction||!AttackPermission(city,f,city.AMPFPDCFKML.LDLIJCDHLGO)||IncomingHostile(city,f))return "source-policy-or-defense";
   if(t.GetMorale()<(g.Approved&&t.m_deployState!=BCLMBKEEEMG.Assemble?40:60))return "low-morale";
   if(t.m_deployState==BCLMBKEEEMG.Assemble&&!(g.NativeMuster&&MusterStarted(t))&&!HuntFoodSafe(city,f,t))return "source-food-reserve";
   if(t.m_deployState!=BCLMBKEEEMG.Assemble&&t.GetFood()<(long)Math.Max(1,t.GetOneDayFood())*Math.Max(10,g.Until-FDJBDOAONLG.PLOCBFJAEHB))return "rendezvous-food";
  }
  return null;
 }
 static bool CurrentHuntTarget(JointHunt g)=>g.World==AKPDLMELHJO.GLCKKGJNMFO?.Pointer&&g.Target&&g.Target.m_id==g.TargetId&&Raider(g.Target)&&g.Target.m_warInfo==null;
 static long JointHuntPower(JointHunt g){
  long power=0;var units=new HashSet<IntPtr>();var officers=new HashSet<string>();var teams=new HashSet<IntPtr>();
  foreach(var o in g.Members){if(!JointMemberLive(o)||!teams.Add(o.Team.Pointer))return 0;var t=o.Team;
   if(t.m_listHero==null||t.m_dicDeployArmy==null)return 0;
   foreach(var h in t.m_listHero)if(h==null||!officers.Add(h.GNBJMIDPNMF))return 0;
   foreach(var row in t.m_dicDeployArmy)if(row.Value!=null)foreach(var a in row.Value)if(a==null||!units.Add(a.Pointer))return 0;
   power+=Math.Max(0,t.GetCombatVal());
  }return power;
 }
 static bool JointStagingRoad(List<Vector3> points,Wo_DeployTeamCtrl enemy,GCABJCKPBLL f)=>
  FirstCorridorBlock(points,null,f)==null&&!double.IsFinite(CorridorContact(points,enemy.GetPosition()));
 static IEnumerable<string> JointHuntSteps(GCABJCKPBLL f,Wo_DeployTeamCtrl enemy,List<(DPEPLODJFLG City,int Days)> candidates,HashSet<IntPtr> unavailable){
  if(!CurrentFaction(f)||!Raider(enemy)||enemy.m_warInfo!=null||candidates.Count==0)yield break;
  string key=MusterKey(f.GOFNAOOIJBI,enemy);if(jointHunts.ContainsKey(key)||huntOrders.Values.Any(o=>o.Faction==f.GOFNAOOIJBI&&o.TargetId==enemy.m_id&&JointMemberLive(o)))yield break;
  var anchors=candidates.GroupBy(x=>x.City.Pointer).Select(x=>x.First()).OrderBy(x=>x.Days).ToList();
  // Eligibility and failed-probe signatures are per donor/target, independent
  // of the rendezvous. Never carry this shortlist into the next assessment.
  var cities=f.LHGKFIOICMM()?.ToArray();if(cities==null||cities.Length<2)yield break;
  var donors=new List<DPEPLODJFLG>();var seen=new HashSet<IntPtr>();
  string probe="joint:"+key;int reviewed=0;var capacity=new HuntFailure();
  foreach(var c in cities){
   yield return "joint-hunt-review";
   if(!CurrentFaction(f)||!Raider(enemy)||enemy.m_warInfo!=null)yield break;
   if(c?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||unavailable.Contains(c.Pointer)||WaitingForHuntFood(c,enemy)||!seen.Add(c.Pointer)||!AttackPermission(c,f,c.AMPFPDCFKML.LDLIJCDHLGO))continue;
   var teams=AttackTeams();var reserved=AttackReserved(teams);reviewed++;
   if(!ViableSource(c,teams,reserved)||MissionStock(c,f,teams,true,reserved).Budget<=0||
      teams.Any(t=>t.m_belongPower==f.GOFNAOOIJBI&&t.m_assembleCity==c.GNBJMIDPNMF&&t.m_deployState==BCLMBKEEEMG.Assemble))continue;
   var officers=HomeOfficers(c,teams);if(officers.Count<2)continue;
   donors.Add(c);capacity.Sources[c.Pointer]=FormationRoster(c,reserved,officers);
  }

  if(Gate("joint-hunt-review:"+key,15))Note($"hunt-joint-review faction={f.GOFNAOOIJBI} target={enemy.m_id} reviewed={reviewed} donors={donors.Count} anchors={anchors.Count}");
  if(donors.Count==0)yield break;
  var location=enemy.GetPosition();capacity.Policy=RoadPolicyStamp(f);
  var reviewKey=probe+"/review/"+string.Join(",",anchors.Select(x=>x.City.Pointer+"@"+x.Days))+"/"+Math.Floor(location.x)+"/"+Math.Floor(location.z)+"/"+HuntPower(enemy);
  if(!HuntRetryNeeded(reviewKey,HuntPower(enemy),capacity))yield break;
  // A friendly field rendezvous uses no city garrison slot. It must be outside
  // the raider's contact zone, with complete physical roads for each donor.
  foreach(var anchor in anchors){
   yield return "joint-hunt-anchor";if(!CurrentFaction(f)||!Raider(enemy)||enemy.m_warInfo!=null)yield break;
   var staging=anchor.City;
   if(donors.Count==1&&donors[0].Pointer==staging.Pointer)continue;
   if(!SafeLogisticsEndpoint(staging,f)||Vector3.Distance(staging.BKBGONADDJA,enemy.GetPosition())<8)continue;
   var selected=new List<(DPEPLODJFLG City,int Days)>();int longest=0;
   foreach(var donor in donors.OrderBy(c=>Vector3.Distance(c.BKBGONADDJA,staging.BKBGONADDJA))){
    yield return "joint-hunt-donor";
    if(!CurrentFaction(f)||!Raider(enemy)||enemy.m_warInfo!=null)yield break;
    if(unavailable.Contains(donor.Pointer)||donor.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)continue;
    double speed=Wo_DeployTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI,false),seconds=JGPEBEJLCDM.LFNFDGLKAMD();
    if(speed<=0||seconds<=0||Math.Max(0,Vector3.Distance(donor.BKBGONADDJA,staging.BKBGONADDJA)-10.01)>speed*seconds*20)continue;
    var choice=(City:donor,Days:anchor.Days);
    var path=new RoutePlan();foreach(var phase in ReliefPathSteps(choice.City.BKBGONADDJA,staging.BKBGONADDJA,f,null,false,path))yield return "joint-hunt-"+phase;
    if(!CurrentFaction(f)||!Raider(enemy)||enemy.m_warInfo!=null)yield break;
    if(!path.Success||!JointStagingRoad(path.Points,enemy,f))continue;
    int days=CapacityJourneyDays(path.Length,Wo_DeployTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI,false),JGPEBEJLCDM.LFNFDGLKAMD());
    if(days<0||days>20)continue;selected.Add((choice.City,days));longest=Math.Max(longest,days);
   }
   if(selected.Count==0||selected.Count==1&&selected[0].City.Pointer==staging.Pointer)continue; // local solo attempt already evaluated
   var reachable=new HuntFailure();
   foreach(var item in selected)reachable.Sources[item.City.Pointer]=capacity.Sources[item.City.Pointer];
   var routeKey=probe+"/"+string.Join(",",reachable.Sources.Keys.Select(p=>p.ToInt64()).OrderBy(p=>p))+"/"+longest+"/"+anchor.Days;
   if(selected.Count==1&&!HuntRetryNeeded(HuntWaitKey(selected[0].City,enemy),HuntPower(enemy),reachable))continue;
   if(!HuntRetryNeeded(routeKey,HuntPower(enemy),reachable))continue;
   if(KnownShortfall(reachable.Sources.Select(x=>RecentFormation(x.Key,true,x.Value)),HuntPower(enemy))){
    if(Gate("hunt-measured:"+key,10))Note($"hunt-preflight target={enemy.m_id} donors={selected.Count} reason=measured-shortfall noArmyCreated=true");
    continue;
   }
   var g=new JointHunt{Key=key,World=AKPDLMELHJO.GLCKKGJNMFO.Pointer,Faction=f.GOFNAOOIJBI,Target=enemy,TargetId=enemy.m_id,Staging=staging,Started=FDJBDOAONLG.PLOCBFJAEHB,Until=FDJBDOAONLG.PLOCBFJAEHB+longest+35};jointHunts[key]=g;
   bool committed=false;string failure="preparation-interrupted";
   try {
    foreach(var choice in selected.OrderBy(x=>x.Days)){
     if(g.Members.Count>=1&&JointHuntPower(g)>=HuntPower(enemy))break;
     yield return "joint-hunt-assemble";
     var c=choice.City;var stop=JointHuntBlock(g);if(stop!=null){failure=stop;yield break;}if(!AttackPermission(c,f,c.AMPFPDCFKML.LDLIJCDHLGO)||IncomingHostile(c,f))continue;
     var teams=AttackTeams();var reserved=AttackReserved(teams);
     if(HuntDefensePending(c,f,teams))continue;
     if(!ViableSource(c,teams,reserved)||f.HEJGKKKAHMB<MobilizationCost(c)||teams.Any(t=>t.m_belongPower==f.GOFNAOOIJBI&&t.m_assembleCity==c.GNBJMIDPNMF&&t.m_deployState==BCLMBKEEEMG.Assemble))continue;
     Wo_DeployTeamCtrl team;offenseGenerating=true;int previous=capacityTransferFoodDays;
     try{capacityTransferFoodDays=longest+35+anchor.Days*2+TransitArrivalReserveDays;team=AssembleMission(c,int.MaxValue,teams,reserved,true);}finally{capacityTransferFoodDays=previous;offenseGenerating=false;}
     if(!team){if(noExportableGroup)unavailable.Add(c.Pointer);Note($"hunt-joint-donor-skip target={g.TargetId} source={c.GNBJMIDPNMF} reason={supportGenerationFailure}");continue;}
     team.m_targetFoodDay=longest+35+anchor.Days*2+TransitArrivalReserveDays;
     if(!HuntFoodSafe(c,f,team)){
      unavailable.Add(c.Pointer);WaitForHuntFood(c,f,enemy,team);DismissSupport(team);
      Note($"hunt-joint-donor-skip target={g.TargetId} source={c.GNBJMIDPNMF} reason=source-food-reserve");continue;
     }
     var o=new HuntOrder{Team=team,Target=enemy,Id=team.m_id,TargetId=enemy.m_id,Faction=f.GOFNAOOIJBI,Source=c.GNBJMIDPNMF,RallyCity=staging.GNBJMIDPNMF,Governor=c.AMPFPDCFKML.LDLIJCDHLGO,Started=g.Started,ProgressDay=FDJBDOAONLG.PLOCBFJAEHB,Position=team.GetPosition(),Joint=g};
     g.Members.Add(o);huntOrders[team.Pointer]=o;team.m_targetCity="";team.m_isEnterCity=false;team.m_attackTarget=null;team.m_tmpTargetPos=c.BKBGONADDJA;
     if(team.gameObject.activeSelf)team.gameObject.SetActive(false);
    }
    var blocked=JointHuntBlock(g);long power=JointHuntPower(g);
    if(blocked!=null||power<HuntPower(enemy)){
     failure=blocked??(g.Members.Count==0?"no-eligible-donor":"insufficient-combined-power");
     if(blocked!=null)yield break;
     RememberHuntFailure(routeKey,reachable,power);
     continue;
    }
    if(g.Members.Any(o=>!CanNativeMuster(o.Team))){Note("hunt-native-muster-rejected "+string.Join(";",g.Members.Select(o=>MusterState(o.Team))));yield break;}
    huntFailures.Remove(routeKey);g.NativeMuster=true;foreach(var o in g.Members){o.NativeMuster=true;PrepareNativeMuster(o.Team,staging);}
    g.Started=FDJBDOAONLG.PLOCBFJAEHB;g.Until=g.Started+longest+35;g.Approved=true;SaveJointHunt(g);committed=true;
    foreach(var o in g.Members){o.Team.m_tmpTargetPos=staging.BKBGONADDJA;if(!o.Team.gameObject.activeSelf)o.Team.gameObject.SetActive(true);RouteJointHunt(o);}
    Note($"hunt-joint-approved target={g.TargetId} staging={staging.GNBJMIDPNMF} sources=[{string.Join(",",g.Members.Select(o=>o.Source))}] teams=[{string.Join(",",g.Members.Select(o=>o.Id))}] combinedAdjusted={JointHuntPower(g)} requiredAdjusted={HuntPower(enemy)} rendezvousDays={longest} nativeAssembly=true actualChildArrivalRequired=true citySlotsRequired=0");
    yield break;
   } finally {if(!committed){
    AbortJointHunt(g,failure);
   }}
  }
  // Only after exhausting all rendezvous, and only until the next material change.
  RememberHuntFailure(reviewKey,capacity,0);
 }
 static bool RouteJointHunt(HuntOrder o){
  var g=o.Joint;var t=o.Team;if(g==null||g.Ending||!JointMemberLive(o)||ManualProtected(t)||t.m_isStarting||t.m_deployState==BCLMBKEEEMG.Assemble||t.m_warInfo!=null)return false;
  if(!g.Approved){t.StartCamp();return true;}
  if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(g.Faction,out var f))return false;
  if(Vector3.Distance(t.GetPosition(),g.Staging.BKBGONADDJA)<=1){t.ClearTarget(false);t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.StartCamp();o.JointRouted=true;return true;}
  if(!ReliefPath(t.GetPosition(),g.Staging.BKBGONADDJA,f,null,false,out var points,out double length)||!JointStagingRoad(points,g.Target,f))return false;
  int days=CapacityJourneyDays(length,t.GetMoveSpeed(),JGPEBEJLCDM.LFNFDGLKAMD());if(days<0||days>20)return false;
  t.MoveToDes(g.Staging.BKBGONADDJA,false,false);
  if(t.m_deployState!=BCLMBKEEEMG.Expedition||t.m_listMovePos==null)return false;
  t.EFKKOGLBEDJ?.Clear();t.m_listMovePos.Clear();foreach(var p in points)t.m_listMovePos.Add(p);
  t.NBJKIDFNAGC=g.Staging.BKBGONADDJA;t.m_tmpTargetPos=g.Staging.BKBGONADDJA;t.m_targetCity="";t.m_tmpTargetCity="";o.JointRouted=true;o.ProgressDay=FDJBDOAONLG.PLOCBFJAEHB;o.Position=t.GetPosition();
  Note($"hunt-joint-route team={o.Id} staging={g.Staging.GNBJMIDPNMF} roadLength={length:F1} etaDays={days} physicalTravel=true");return true;
 }
 static void AbortJointHunt(JointHunt g,string reason){
  if(g.Ending)return;g.Ending=true;jointHunts.Remove(g.Key);
  Note($"hunt-joint-cancel target={g.TargetId} reason={reason} members={g.Members.Count}");
  foreach(var o in g.Members.ToArray()){
   if(!huntOrders.TryGetValue(o.Team.Pointer,out var own)||!ReferenceEquals(own,o))continue;
   DeleteJointHuntSave(o);huntOrders.Remove(o.Team.Pointer);o.Joint=null;
   if(g.World!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer||!JointMemberLive(o)||ManualProtected(o.Team)||o.Team.m_isPrivate||o.Team.IncludePlayer()||o.Team.m_responseToPlayer||o.Team.m_warInfo!=null||o.Team.m_targetWarInfo!=null)continue;
   EndHunt(o,"joint-"+reason);
  }
 }
 static void CheckJointHunt(JointHunt g){
  if(g.Ending||!g.Approved||!DecisionDue("hunt-joint:"+g.Key,g.Faction,g.Target.Pointer,"",true))return;
  if(HandoffJointBattle(g))return;
  string block=JointHuntBlock(g);if(block!=null){AbortJointHunt(g,block);return;}
  string strength=HuntStrengthBlock(JointHuntPower(g),g.Target,true);
  if(strength!=null){AbortJointHunt(g,strength);return;}
  bool arrived=true;double day=FDJBDOAONLG.PLOCBFJAEHB;
  foreach(var o in g.Members){var t=o.Team;
   if(t.m_isStarting||t.m_deployState==BCLMBKEEEMG.Assemble||(t.m_listAssemblyCtrl?.Count??0)>0){arrived=false;continue;}
   if(Vector3.Distance(t.GetPosition(),g.Staging.BKBGONADDJA)<=1){if(t.m_deployState!=BCLMBKEEEMG.Camp)RouteJointHunt(o);continue;}
   arrived=false;if(!o.JointRouted){if(!RouteJointHunt(o)){AbortJointHunt(g,"rendezvous-route-blocked");return;}}
   if(t.m_listMovePos?.Count>0&&!JointStagingRoad(t.m_listMovePos.ToArray().ToList(),g.Target,FDJBDOAONLG.FNILOFPFKJE[g.Faction])){AbortJointHunt(g,"rendezvous-corridor-changed");return;}
   if(Vector3.Distance(t.GetPosition(),o.Position)>.5){o.Position=t.GetPosition();o.ProgressDay=day;}
   else if(day-o.ProgressDay>=6){AbortJointHunt(g,"rendezvous-no-progress");return;}
  }
  if(!arrived)return;
  // Only physically co-located armies are merged using the game's own API.
  // Recheck the resulting army's actual commander-adjusted power afterward.
  var lead=g.Members.OrderByDescending(o=>o.Team.GetCombatVal()).First();long before=g.Members.Sum(o=>(long)o.Team.GetSoldierNum(false));
  try {
   foreach(var o in g.Members.Where(o=>!ReferenceEquals(o,lead)).ToArray()){
    if(JointHuntBlock(g)!=null||Vector3.Distance(o.Team.GetPosition(),lead.Team.GetPosition())>2){AbortJointHunt(g,"merge-precondition-changed");return;}
    o.Team.MergeToTeam(lead.Team);
    if(LiveTeam(o.Team)&&o.Team.m_id==o.Id&&o.Team.GetSoldierNum(false)>0){huntOrders[o.Team.Pointer]=o;AbortJointHunt(g,"native-merge-not-completed");return;}
    DeleteJointHuntSave(o);huntOrders.Remove(o.Team.Pointer);
    g.Members.Remove(o);
   }
   var team=lead.Team;int days;
   if(JointHuntBlock(g)!=null||team.GetSoldierNum(false)!=before||HuntStrengthBlock(team.GetCombatVal(),g.Target,true)!=null||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(g.Faction,out var f)||!HuntRoute(g.Staging,f,g.Target,out days)||team.GetFood()<(long)Math.Max(1,team.GetOneDayFood())*(days*2+TransitArrivalReserveDays)){AbortJointHunt(g,"merged-power-route-or-food");return;}
   DeleteJointHuntSave(lead);jointHunts.Remove(g.Key);g.Ending=true;lead.Joint=null;team.m_assembleCity=lead.Source;lead.ProgressDay=day;lead.Position=team.GetPosition();lead.Started=day;team.SetAttackTarget(g.Target,false);
   Report($"hunt-joint-attack team={team.m_id} target={g.TargetId} soldiersBefore={before} soldiersAfter={team.GetSoldierNum(false)} actualAdjusted={team.GetCombatVal()} requiredAdjusted={HuntPower(g.Target)} nativeMerge=true physicalArrivalVerified=true",()=>Military(g.Faction,"토벌 개시",JTeam(team),team.GetSoldierNum(false)));
  } catch {AbortJointHunt(g,"native-merge-error");throw;}
 }
 static bool HandoffJointBattle(JointHunt g){
  var war=g.Target?.m_warInfo;if(g.Ending||g.World!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer||war==null||WarSide(war,g.Faction)<0||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(g.Faction,out var f))return false;
  // If the gathering is attacked, do not send its partners home while one
  // member fights. Transfer real troops to the existing battle-support flow.
  g.Ending=true;jointHunts.Remove(g.Key);
  foreach(var o in g.Members.ToArray()){
   if(!huntOrders.TryGetValue(o.Team.Pointer,out var held)||!ReferenceEquals(held,o))continue;
   DeleteJointHuntSave(o);huntOrders.Remove(o.Team.Pointer);o.Joint=null;var t=o.Team;
   if(!JointMemberLive(o)||ManualProtected(t)||t.m_isPrivate||t.IncludePlayer()||t.m_responseToPlayer)continue;
   if(t.m_warInfo!=null){EndHunt(o,"joined-battle");continue;}
   if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Source,out var city)||city.AMPFPDCFKML?.FCCCAEMCIEL!=g.Faction||!AttackPermission(city,f,city.AMPFPDCFKML.LDLIJCDHLGO)||IncomingHostile(city,f)||!PreparedBattlePath(t.GetPosition(),war,f,false,out var road,out double length)){EndHunt(o,"joint-battle-route-or-policy");continue;}
   int days=CapacityJourneyDays(length,t.GetMoveSpeed(),JGPEBEJLCDM.LFNFDGLKAMD());
   if(days<0||days>20||t.m_deployState!=BCLMBKEEEMG.Assemble&&t.GetFood()<(long)Math.Max(1,t.GetOneDayFood())*(days+10)){EndHunt(o,"joint-battle-food-or-travel");continue;}
   if(t.m_deployState==BCLMBKEEEMG.Assemble){t.m_targetCity="";t.m_attackTarget=null;t.m_targetWarInfo=war;}
   else if(!MoveRelief(t,war.OMPCBHNDCGN,war,false,f)){EndHunt(o,"joint-battle-movement-failed");continue;}
   missions[t.Pointer]=new(){Team=t,Id=t.m_id,War=war,Name=war.DJCAONNAOAG,Side=WarSide(war,g.Faction),Faction=g.Faction,Source=o.Source,Direct=IsDirect(war),ReadyAt=battleClock,PlannedRoad=road};
   Note($"hunt-joint-battle-relief team={t.m_id} target={g.TargetId} war={war.DJCAONNAOAG} etaDays={days} existingContingent=true");
  }return true;
 }
}
