using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public sealed partial class StrategicSupport {
 // The native moving-army MoveToCity branch calls SetDestination directly.
 // Unlike the stationary branch it does not rebuild the intermediate city
 // queue. Install the very same complete corner chain that was validated.
 [ThreadStatic] static string reliefRouteFailure;
 // Field/village battles have no siege-city reference. Authorize the actual
 // battlefield region only when its owner is already a participant in this war.
 // This does not grant passage through unrelated hostile or neutral regions.
 static string BattleTransitRegion(BKEDHFGELMK war,GCABJCKPBLL faction){
  if(war?.MALCGFIEDGL==null||faction==null||!war.MALCGFIEDGL.Contains(faction.GOFNAOOIJBI))return null;
  var city=war.OMPCBHNDCGN??JGPEBEJLCDM.OMNPCANJLCK(war.HBDCHNBAMFL);
  if(city?.AMPFPDCFKML==null)return null;
  string owner=city.AMPFPDCFKML.FCCCAEMCIEL;
  return string.IsNullOrEmpty(owner)||owner==faction.GOFNAOOIJBI||war.MALCGFIEDGL.Contains(owner)?city.GNBJMIDPNMF:null;
 }
 sealed class RoutePlan {public BKEDHFGELMK CorridorBlocker;public bool CorridorDetour;public bool Success;public double Length;public List<Vector3> Points=new();public string Failure="native-route-or-territory";public List<Vector3> Legs=new();}
 // Planning callers consume one native territory sample per scheduler slice.
 // Final native command validation drains the exact same checks synchronously.
 static bool ReliefPath(Vector3 from,Vector3 to,GCABJCKPBLL f,string allowed,bool escape,out List<Vector3> points,out double length){
  var result=new RoutePlan();foreach(var phase in ReliefPathAvoidSteps(from,to,f,allowed,escape,result,null)){}
  // Only the selected route needs a fresh native physical check. Searching
  // every alternative again here defeated the fixed-road cache on each order.
  if(result.Success){
   var verified=new RoutePlan{Success=true};var at=from;string stamp=RoadPolicyStamp(f);
   foreach(var end in result.Legs){
    var leg=new RoutePlan();foreach(var phase in ReliefPathCoreSteps(at,end,f,allowed,escape&&at.Equals(from),null,leg,false)){}
    if(!leg.Success){verified.Success=false;break;}AppendRoad(verified,leg);verified.Legs.Add(end);at=end;
   }
   if(RoadPolicyStamp(f)!=stamp)verified.Success=false;
   if(!verified.Success)roadChoices.Remove(RoadCacheKey(from,to,f,allowed,escape));
   CopyRoad(result,verified);
  }
  points=result.Points;length=result.Length;reliefRouteFailure=result.Failure;return result.Success;
 }
 static IEnumerable<string> ReliefPathSteps(Vector3 from,Vector3 to,GCABJCKPBLL f,string allowed,bool escape,RoutePlan result){
  foreach(var phase in ReliefPathAvoidSteps(from,to,f,allowed,escape,result,null))yield return phase;
 }
 static IEnumerable<string> ReliefPathAvoidSteps(Vector3 from,Vector3 to,GCABJCKPBLL f,string allowed,bool escape,RoutePlan result,Func<List<Vector3>,bool> passage,bool reuseGeometry=true){
  // Coalesce cheap, read-only graph nodes. Preserve the policy observation
  // boundary and yield BEFORE each native path query. No commands run here.
  // The outer queue still owns the unchanged frame budget and lane fairness.
  using var steps=ReliefPathSearchSteps(from,to,f,allowed,escape,result,passage,reuseGeometry).GetEnumerator();
  while(true){
   long started=System.Diagnostics.Stopwatch.GetTimestamp();int count=0;string phase=null;
   while(count<16){
    if(!steps.MoveNext())yield break;phase=steps.Current;count++;
    if(phase!="route-graph"||(System.Diagnostics.Stopwatch.GetTimestamp()-started)*1000d/System.Diagnostics.Stopwatch.Frequency>=.2)break;
   }
   yield return phase;
  }
 }
 sealed class RoadSearchNode {public double Length;public RoadSearchNode Previous;public RoutePlan Leg;public Vector3 End;}
 static RoutePlan CompleteRoad(RoadSearchNode node,Vector3 from){
  var chain=new Stack<RoadSearchNode>();for(var at=node;at.Previous!=null;at=at.Previous)chain.Push(at);
  var road=new RoutePlan{Success=true,Points=new(){from}};
  while(chain.Count>0){var step=chain.Pop();AppendRoad(road,step.Leg);road.Legs.Add(step.End);}return road;
 }
 static IEnumerable<string> ReliefPathSearchSteps(Vector3 from,Vector3 to,GCABJCKPBLL f,string allowed,bool escape,RoutePlan result,Func<List<Vector3>,bool> passage,bool reuseGeometry){
  result.Success=false;result.Failure="native-route-or-territory";
  var generation=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;string key=RoadCacheKey(from,to,f,allowed,escape),stamp=RoadPolicyStamp(f);
  yield return "route-policy";if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation)yield break;
  if(passage==null&&roadChoices.TryGetValue(key,out var cached)&&cached.World==generation&&cached.Stamp==stamp){
   var at=from;var replay=new RoutePlan{Success=true};
   foreach(var end in cached.Legs){
    var leg=new RoutePlan();foreach(var phase in ReliefPathCoreSteps(at,end,f,allowed,escape&&at.Equals(from),null,leg,reuseGeometry)){yield return phase;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation)yield break;}
    if(!leg.Success){replay.Success=false;break;}AppendRoad(replay,leg);replay.Legs.Add(end);at=end;
   }
   if(replay.Success&&Math.Abs(replay.Length-cached.Length)<.01){
    // Replay can yield after checking passage. Ownership/diplomacy may change
    // before its native path returns, so a cached route needs the same final
    // policy validation as a newly calculated one.
    if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||RoadPolicyStamp(f)!=stamp){result.Success=false;result.Failure="route-policy-changed";yield break;}
    CopyRoad(result,replay);result.Failure="validated-shortest-road-cache";yield break;
   }
   roadChoices.Remove(key);
  }
  var direct=new RoutePlan();foreach(var phase in ReliefPathCoreSteps(from,to,f,allowed,escape,null,direct,reuseGeometry)){yield return phase;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation)yield break;}
  if(direct.Success&&passage!=null&&!passage(direct.Points))direct.Success=false;
  if(!direct.Success)result.Failure=direct.Failure;else {direct.Legs.Add(to);CopyRoad(result,direct);}
  var origin=JGPEBEJLCDM.OMNPCANJLCK(from);var destination=JGPEBEJLCDM.OMNPCANJLCK(to);
  if(origin!=null&&destination!=null&&origin.Pointer!=destination.Pointer){
   bool Friendly(DPEPLODJFLG c){string owner=c?.AMPFPDCFKML?.FCCCAEMCIEL;return c!=null&&(string.IsNullOrEmpty(owner)||owner==f.GOFNAOOIJBI||(f.LJLGEILIFKP.TryGetValue(owner,out var rel)&&rel!=null&&(rel.PAEABACMIMN==EENMIPKGEJO.Ally||rel.PAEABACMIMN==EENMIPKGEJO.ArmyPass)));}
   var open=new List<DPEPLODJFLG>{origin};var settled=new HashSet<IntPtr>();
   var plans=new Dictionary<IntPtr,RoadSearchNode>{{origin.Pointer,new RoadSearchNode{Length=0}}};
   while(open.Count>0){
    yield return "route-graph";if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation){result.Success=false;yield break;}
    int best=0;for(int i=1;i<open.Count;i++)if(plans[open[i].Pointer].Length<plans[open[best].Pointer].Length)best=i;
    var last=open[best];open.RemoveAt(best);if(!settled.Add(last.Pointer))continue;
    var current=plans[last.Pointer];if(result.Success&&current.Length>=result.Length-.001)break;
    if(last.Pointer==destination.Pointer){CopyRoad(result,CompleteRoad(current,from));break;}
    if(last.PPDFGFECLKN==null)continue;
    foreach(var neighbor in last.PPDFGFECLKN.ToArray()){
     if(neighbor==null||settled.Contains(neighbor.Pointer)||(!Friendly(neighbor)&&neighbor.Pointer!=destination.Pointer))continue;
     var leg=new RoutePlan();var end=neighbor.Pointer==destination.Pointer?to:neighbor.BKBGONADDJA;
     var begin=last.Pointer==origin.Pointer?from:last.BKBGONADDJA;
     foreach(var phase in ReliefPathCoreSteps(begin,end,f,allowed,escape&&last.Pointer==origin.Pointer,null,leg,reuseGeometry)){yield return phase;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation){result.Success=false;yield break;}}
     if(!leg.Success||passage!=null&&!passage(leg.Points))continue;double distance=current.Length+leg.Length;
     if(result.Success&&distance>=result.Length-.001||plans.TryGetValue(neighbor.Pointer,out var old)&&old.Length<=distance)continue;
     var candidate=new RoadSearchNode{Length=distance,Previous=current,Leg=leg,End=end};
     plans[neighbor.Pointer]=candidate;if(!open.Any(c=>c.Pointer==neighbor.Pointer))open.Add(neighbor);
    }
   }
  }
  if(RoadPolicyStamp(f)!=stamp){result.Success=false;yield break;}
  if(result.Success){if(direct.Success&&result.Length+.01<direct.Length&&Gate("road-improved:"+key,15))Note($"road-shortest-improved faction={f.GOFNAOOIJBI} from={origin?.GNBJMIDPNMF} to={destination?.GNBJMIDPNMF} presetLength={direct.Length:F2} shortestLength={result.Length:F2} legs={result.Legs.Count} basis=native-road-graph");result.Failure="validated-shortest-native-road-graph";if(passage==null){if(roadChoices.Count>=8192&&!roadChoices.ContainsKey(key))roadChoices.Remove(roadChoices.Keys.First());roadChoices[key]=new RoadChoice{World=generation,Stamp=stamp,Until=long.MaxValue,Length=result.Length,Legs=new(result.Legs)};}}
 }
 static IEnumerable<string> ReliefPathCoreSteps(Vector3 from,Vector3 to,GCABJCKPBLL f,string allowed,bool escape,List<Vector3> forcedLegs,RoutePlan result,bool reuseGeometry=false){
  result.Success=false;var points=new List<Vector3>();double length=0;var generation=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;var origin=JGPEBEJLCDM.OMNPCANJLCK(from);var dest=JGPEBEJLCDM.OMNPCANJLCK(to);
  var legs=new List<Vector3>();var seen=new HashSet<IntPtr>();
  bool Permitted(DPEPLODJFLG c){var owner=c?.AMPFPDCFKML?.FCCCAEMCIEL;return string.IsNullOrEmpty(owner)||owner==f.GOFNAOOIJBI||c.GNBJMIDPNMF==allowed||(f.LJLGEILIFKP.TryGetValue(owner,out var r)&&r!=null&&(r.PAEABACMIMN==EENMIPKGEJO.Ally||r.PAEABACMIMN==EENMIPKGEJO.ArmyPass));}
  if(origin!=null&&!Permitted(origin)&&!escape){result.Failure="origin-territory:"+origin.GNBJMIDPNMF;yield break;}
  if(dest!=null&&!Permitted(dest)){result.Failure="destination-territory:"+dest.GNBJMIDPNMF;yield break;}
  if(forcedLegs==null&&origin!=null&&dest!=null&&origin.Pointer!=dest.Pointer&&origin.EJIFHEPEFFD!=null&&origin.EJIFHEPEFFD.TryGetValue(dest.GNBJMIDPNMF,out var road)&&road?.BKFHEOCAHJO!=null){
   if(road.BKFHEOCAHJO.Count>32)yield break;seen.Add(origin.Pointer);
   foreach(var via in road.BKFHEOCAHJO){if(via==null||!seen.Add(via.Pointer)||!Permitted(via)){result.Failure="native-intermediate-forbidden:"+via?.GNBJMIDPNMF;yield break;}if(via.Pointer!=dest.Pointer)legs.Add(via.BKBGONADDJA);}
  }
  if(forcedLegs!=null)legs.AddRange(forcedLegs);else legs.Add(to);var at=from;
  foreach(var leg in legs){
   FixedRoadLeg geometry=null;
   if(!reuseGeometry||!SavedFixedRoad(at,leg,out geometry)){
    yield return "route-native-path";if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation)yield break;
    if(!CalculateFixedRoad(at,leg,out geometry)){result.Failure="native-path-incomplete:"+origin?.GNBJMIDPNMF+"-"+dest?.GNBJMIDPNMF;yield break;}
   }
   length+=geometry.Length;
   foreach(var p in geometry.Points)if(points.Count==0||Vector3.Distance(points[points.Count-1],p)>.01f){points.Add(p);if(points.Count>1024)yield break;}
   at=geometry.End;
  }
  result.Points=points;result.Length=length;result.Success=points.Count>0&&double.IsFinite(length);
 }
 // Allow the initial exit from the battlefield, but not a second entry
 // on a later segment. The native contact check uses a squared radius of 20.
 static bool ExitRoadClear(Vector3 from,Vector3 center,List<Vector3> road){
  if(road==null||road.Count==0)return false;
  var last=from;bool outside=Vector3.Distance(from,center)>=Math.Sqrt(CorridorRadiusSquared);
  foreach(var p in road){
   if(outside){
    double dx=p.x-last.x,dy=p.y-last.y,dz=p.z-last.z,x=last.x-center.x,y=last.y-center.y,z=last.z-center.z;
    double d=dx*dx+dy*dy+dz*dz,u=d==0?0:Math.Clamp(-(x*dx+y*dy+z*dz)/d,0d,1d);
    x+=u*dx;y+=u*dy;z+=u*dz;
    if(x*x+y*y+z*z<CorridorRadiusSquared)return false;
   }
   last=p;outside|=Vector3.Distance(p,center)>=Math.Sqrt(CorridorRadiusSquared);
  }
  return outside;
 }
 static bool ExitOrder(Wo_DeployTeamCtrl t,out CampaignGoal g)=>campaignGoals.TryGetValue(t.Pointer,out g)&&g.Id==t.m_id&&g.Faction==t.m_belongPower&&g.Returning&&g.ExitWar!=null&&g.ExitWar.DJCAONNAOAG==g.ExitName;
 static bool TeamCityPath(Wo_DeployTeamCtrl t,DPEPLODJFLG city,GCABJCKPBLL f,string allowed,bool escape,out List<Vector3> points,out double length){
  var from=t.GetPosition();var to=city.BKBGONADDJA;
  if(!ExitOrder(t,out var g))return ReliefPath(from,to,f,allowed,escape,out points,out length);
  var center=g.ExitWar.HBDCHNBAMFL;
  // StartDeploy may place the new model on the other side of a region
  // boundary. Reconnect to the already validated route at the launch site.
  if(g.ExitRoad!=null&&Environment.TickCount64-g.ExitRoadAt<=10000&&g.ExitDestination==city.GNBJMIDPNMF&&Vector3.Distance(g.ExitPosition,from)<=5&&
     g.ExitRoadPolicy==RoadPolicyStamp(f)&&Vector3.Distance(g.ExitRoad[g.ExitRoad.Count-1],to)<=5&&ExitRoadClear(from,center,g.ExitRoad)){
   points=new List<Vector3>(g.ExitRoad);length=Vector3.Distance(from,points[0])+CorridorLength(points);return true;
  }
  if(!ReliefPath(from,to,f,allowed,escape,out points,out length))return false;
  if(ExitRoadClear(from,center,points))return true;
  var alt=new RoutePlan();
  foreach(var _ in ReliefPathAvoidSteps(from,to,f,allowed,escape,alt,p=>p.Count>0&&ExitRoadClear(p[0],center,p),false)){}
  if(!alt.Success||!ExitRoadClear(from,center,alt.Points)){points=null;length=double.PositiveInfinity;return false;}
  points=alt.Points;length=alt.Length;return true;
 }
 static bool MoveRelief(Wo_DeployTeamCtrl t,DPEPLODJFLG target,BKEDHFGELMK war,bool enter,GCABJCKPBLL f,bool escape=false)
  =>InstallRelief(t,target,war,enter,f,escape,null);
 static bool InstallRelief(Wo_DeployTeamCtrl t,DPEPLODJFLG target,BKEDHFGELMK war,bool enter,GCABJCKPBLL f,bool escape,Mission departure){
  if(!t||t.m_warInfo!=null||t.m_isPrivate||t.m_responseToPlayer||t.IncludePlayer())return false;
  Vector3 end=war!=null?war.HBDCHNBAMFL:target.BKBGONADDJA;
  string allowed=war!=null?BattleTransitRegion(war,f):!enter&&target?.AMPFPDCFKML!=null&&AttackableOwner(f,target.AMPFPDCFKML.FCCCAEMCIEL)?target.GNBJMIDPNMF:null;
  List<Vector3> points;double length;
  if(war!=null){
   if(missions.TryGetValue(t.Pointer,out var planned)&&ValidMission(planned)&&Same(planned.War,war)&&TrimCorridorRoad(t.GetPosition(),planned.PlannedRoad,out points)&&FirstCorridorBlock(points,war,f)==null)length=CorridorLength(points);
   else if(!PreparedBattlePath(t.GetPosition(),war,f,escape,out points,out length))return false;
  }
  else if(!TeamCityPath(t,target,f,allowed,escape,out points,out length))return false;
  // StartDeploy already calls MoveToWarInfo for a battle target. Starting
  // its iterator again can queue a second city obstacle pass behind the first.
  // Reuse only a new lock acquired by this exact deployment, never a busy
  // global flag alone. Repairs and fresh destinations still issue an order.
  // A valid road can start several units from an off-mesh pooled agent.
  // Let the existing support repair path retry rather than enabling it there.
  if(departure!=null&&ValidMission(departure)&&t.COMPGLNOKBL&&!t.COMPGLNOKBL.isOnNavMesh){
   var origin=t.GetPosition();
   if(!UnityEngine.AI.NavMesh.SamplePosition(origin,out var local,.75f,t.COMPGLNOKBL.areaMask)||Vector3.Distance(origin,local.position)>.75f){
    Note($"support-placement-deferred team={t.m_id} reason=no-local-agent-surface");return false;
   }
  }
  var lease=nativeRouteLease;
  bool reuse=war!=null&&departure?.MarchAtDeploy is long before&&(departure.QueuedAtDeploy||marchGeneration==before+1
    &&lease!=null&&lease.Started&&lease.Team?.Pointer==t.Pointer&&lease.Id==t.m_id)&&Wo_DeployTeamCtrl.NDFIABLMDEC
    &&t.m_deployState==BCLMBKEEEMG.Expedition&&Same(t.m_targetWarInfo,war)&&ValidMission(departure)
    &&!t.m_isEnterCity&&string.IsNullOrEmpty(t.m_targetCity)&&!t.m_attackTarget&&!t.m_mergeTarget;
  if(war!=null){if(!reuse)t.MoveToWarInfo(war,false);}
  else {if(!JCCFMNEPIHL.CCAGIJJGGCE.TryGetValue(target.GNBJMIDPNMF,out var ctrl)||!ctrl)return false;t.MoveToCity(ctrl,enter,false);}
  if(t.m_deployState!=BCLMBKEEEMG.Expedition||t.m_listMovePos==null)return false;
  t.EFKKOGLBEDJ?.Clear();t.m_listMovePos.Clear();foreach(var p in points)t.m_listMovePos.Add(p);
  t.NBJKIDFNAGC=end;t.m_tmpTargetPos=end;t.m_tmpTargetCity="";
  // Supplying corners is not a native movement commit. A recycled/camped
  // team's agent may still be disabled while MoveToCity's coroutine waits.
  // SetDestination's same-endpoint branch activates the native agent and
  // preserves the already validated corridor; no extra path search or speed edit.
  if(!t.COMPGLNOKBL||!t.SetDestination(points[points.Count-1],new Vector3(0,0,0))||!t.COMPGLNOKBL.enabled){
   Note($"relief-route-not-started team={t.m_id} destination={target?.GNBJMIDPNMF} reason=native-movement-commit-unavailable");return false;
  }
  if(war==null&&ExitOrder(t,out var exit)&&exit.ExitRoad==null&&Vector3.Distance(t.GetPosition(),exit.ExitPosition)<=5){
   exit.ExitRoadAt=Environment.TickCount64;exit.ExitRoad=new List<Vector3>(points);exit.ExitDestination=target.GNBJMIDPNMF;exit.ExitRoadPolicy=RoadPolicyStamp(f);
  }
  Note($"relief-route-installed team={t.m_id} destination={target?.GNBJMIDPNMF} war={war?.DJCAONNAOAG} length={length:F1} corners={points.Count} nativeWaypoints={t.EFKKOGLBEDJ?.Count} start={t.GetPosition()} end={end} entry={enter} exactValidatedPath=true nativeMovementCommitted=true reusedNativeMarch={reuse}");return true;
 }
 static void RouteNewRelief(Wo_DeployTeamCtrl t){
  if(!t||ManualProtected(t)||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(t.m_belongPower,out var f))return;
  RestoreJointAttacks();
  if(JointAttackOwned(t)){var group=jointAttackTeams[t.Pointer];var member=group.Members.First(o=>o.Id==t.m_id);RouteJointAttack(member,group);return;}
  if(huntOrders.TryGetValue(t.Pointer,out var joint)&&joint.Id==t.m_id&&joint.Joint!=null){RouteJointHunt(joint);return;}
  RestoreCampaignDeparture(t,f);
  if(t.m_deployState!=BCLMBKEEEMG.Expedition)return;
  if(fieldReliefOrders.ContainsKey(t.Pointer)){RouteFieldDeparture(t);return;}
  if(defenseOrders.TryGetValue(t.Pointer,out var o)&&SameDefense(o)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Target,out var city)){
   o.Routed=MoveRelief(t,city,null,false,f);if(!o.Routed){t.StartCamp();Note($"relief-route-deferred team={t.m_id} target={o.Target}");}
  }else if(coverOrders.TryGetValue(t.Pointer,out var cover)&&ValidCover(cover)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(cover.Target,out var target)){
   cover.Routed=MoveRelief(t,target,null,false,f);if(!cover.Routed)t.StartCamp();
  }else if(missions.TryGetValue(t.Pointer,out var m)&&ValidMission(m)){
   if(!WatchAlliedMarch(m))return;
   if(!InstallRelief(t,m.War.OMPCBHNDCGN,m.War,false,f,false,m)){t.StartCamp();work.Add("battle-route:reroute:"+t.m_id,()=>RepairCorridorSteps(t,m,f).GetEnumerator());Note($"battle-route-install-failed team={t.m_id} war={m.Name} repairQueued=true");}
  }
 }
 static void RestoreCampaignDeparture(Wo_DeployTeamCtrl t,GCABJCKPBLL f){
  // GenDivideTeam builds its model asynchronously. Its eventual StartDeploy
  // calls MoveToCity(...,false,false), which erases an already committed entry
  // order. Restore that same validated order after native initialization.
  if(!campaignGoals.TryGetValue(t.Pointer,out var goal)||goal.Id!=t.m_id||goal.Faction!=t.m_belongPower||!goal.Ordered||!CampaignControlled(t,out _)||t.m_warInfo!=null||t.m_targetWarInfo!=null||OtherCampaignOrder(t))return;
  if(t.m_deployState!=BCLMBKEEEMG.Expedition&&t.m_deployState!=BCLMBKEEEMG.Camp)return;
  if(goal.Returning&&DismissUnprovisioned(t))return;
  bool enter=goal.Returning&&!goal.Staging;
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(goal.OrderTarget??"",out var city))return;
  if(goal.Returning&&!ReturnEndpointSafe(t,city,f,AttackTeams(),enter)){
   goal.Ordered=false;t.ClearTarget(false);t.m_tmpTargetCity="";t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.StartCamp();
   work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,goal).GetEnumerator());return;
  }
  if(MoveRelief(t,city,null,enter,f,true))Note($"campaign-departure-restored team={t.m_id} target={goal.OrderTarget} entry={enter} path={t.m_listMovePos?.Count} reason=native-model-startup-reissued-non-entry-order");
  else {goal.Ordered=false;t.StartCamp();work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,goal).GetEnumerator());}
 }
}
