using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class StrategicSupport {
 // Native KDNMJMEGCJM at RVA 0x36f2469 loads squared distance 20.0;
 // 0x36f2528 compares all three coordinates, then calls LHJOHJKDCJA.
 // Check the road polyline against that sphere, NOT the nearest city or
 // a straight line between endpoints. No collision rule is patched.
 const double CorridorRadiusSquared=20;
 sealed class CorridorWar {public BKEDHFGELMK War;public string Name,A,B;public Vector3 Position;}
 static readonly Dictionary<IntPtr,CorridorWar> corridorWars=new();
 static long corridorRevision;
 static bool CorridorWarAlive(BKEDHFGELMK w)=>w?.MALCGFIEDGL?.Length==2&&w.CMHBAAEHCPF?.Length==2&&w.CMHBAAEHCPF[0]>0&&w.CMHBAAEHCPF[1]>0;
 static void ResetBattleCorridors(){corridorWars.Clear();corridorRevision++;}
 static void ForgetCorridor(BKEDHFGELMK w){if(corridorWars.Remove(w.Pointer))corridorRevision++;}
 static void RefreshBattleCorridors(List<Wo_DeployTeamCtrl> teams){
  var seen=new HashSet<IntPtr>();
  void Add(BKEDHFGELMK w){if(!CorridorWarAlive(w)||!seen.Add(w.Pointer))return;
   if(corridorWars.TryGetValue(w.Pointer,out var old)&&old.Name==w.DJCAONNAOAG&&old.A==w.MALCGFIEDGL[0]&&old.B==w.MALCGFIEDGL[1]&&old.Position.Equals(w.HBDCHNBAMFL))return;
   corridorWars[w.Pointer]=new(){War=w,Name=w.DJCAONNAOAG,A=w.MALCGFIEDGL[0],B=w.MALCGFIEDGL[1],Position=w.HBDCHNBAMFL};corridorRevision++;
  }
  foreach(var t in teams)if(t)Add(t.m_warInfo);
  if(!Wa_Controller.m_isQuiting)Add(Wa_Controller.m_warInfo);
  foreach(var key in corridorWars.Keys.ToArray())if(!seen.Contains(key)){corridorWars.Remove(key);corridorRevision++;}
 }
 // Return first sphere-entry distance along a real road. Infinity means no
 // entry (including a tangent: the native comparison is strictly < 20).
 readonly struct CorridorSegment {
  public readonly Vector3 A,B;public readonly double Length,Start;
  public CorridorSegment(Vector3 a,Vector3 b,double start){A=a;B=b;Start=start;Length=Vector3.Distance(a,b);}
 }
 sealed class CorridorTrace {
  readonly CorridorSegment[] segments;readonly Vector3 first;readonly bool empty;
  readonly double minX,maxX,minY,maxY,minZ,maxZ;const double radius=4.472135955;
  public CorridorTrace(IReadOnlyList<Vector3> points){
   empty=points==null||points.Count==0;segments=new CorridorSegment[empty?0:Math.Max(0,points.Count-1)];if(empty)return;first=points[0];
   double lx=first.x,hx=first.x,ly=first.y,hy=first.y,lz=first.z,hz=first.z,walked=0;
   for(int i=0;i<points.Count;i++){var p=points[i];lx=Math.Min(lx,p.x);hx=Math.Max(hx,p.x);ly=Math.Min(ly,p.y);hy=Math.Max(hy,p.y);lz=Math.Min(lz,p.z);hz=Math.Max(hz,p.z);if(i>0){segments[i-1]=new(points[i-1],p,walked);walked+=segments[i-1].Length;}}
   minX=lx-radius;maxX=hx+radius;minY=ly-radius;maxY=hy+radius;minZ=lz-radius;maxZ=hz+radius;
  }
  public double Contact(Vector3 center){
   if(empty||center.x<minX||center.x>maxX||center.y<minY||center.y>maxY||center.z<minZ||center.z>maxZ)return double.PositiveInfinity;
   double fx=first.x-center.x,fy=first.y-center.y,fz=first.z-center.z;if(fx*fx+fy*fy+fz*fz<CorridorRadiusSquared)return 0;
   foreach(var s in segments){var a=s.A;var b=s.B;
    if(center.x<Math.Min(a.x,b.x)-radius||center.x>Math.Max(a.x,b.x)+radius||center.y<Math.Min(a.y,b.y)-radius||center.y>Math.Max(a.y,b.y)+radius||center.z<Math.Min(a.z,b.z)-radius||center.z>Math.Max(a.z,b.z)+radius)continue;
    double x=a.x-center.x,y=a.y-center.y,z=a.z-center.z,c=x*x+y*y+z*z-CorridorRadiusSquared;if(c<0)return s.Start;
    double dx=b.x-a.x,dy=b.y-a.y,dz=b.z-a.z,aa=dx*dx+dy*dy+dz*dz;if(aa<=1e-12)continue;
    double bb=x*dx+y*dy+z*dz,disc=bb*bb-aa*c;
    if(disc>0){double at=(-bb-Math.Sqrt(disc))/aa;if(at>=0&&at<1)return s.Start+at*s.Length;}
   }
   return double.PositiveInfinity;
  }
 }
 static double CorridorContact(IReadOnlyList<Vector3> points,Vector3 center)=>new CorridorTrace(points).Contact(center);
 static BKEDHFGELMK FirstCorridorBlock(IReadOnlyList<Vector3> points,BKEDHFGELMK target,GCABJCKPBLL f){
  if(points==null||points.Count==0||f==null)return null;
  // An overlap at exactly the same entry distance is ambiguous: do not
  // advertise it as guaranteed arrival at the desired battle.
  var trace=new CorridorTrace(points);double first=target==null?double.PositiveInfinity:trace.Contact(target.HBDCHNBAMFL);BKEDHFGELMK found=null;
  foreach(var b in corridorWars.Values){
   if(Same(b.War,target)||!CorridorWarAlive(b.War)||b.War.DJCAONNAOAG!=b.Name)continue;
   if(b.A!=f.GOFNAOOIJBI&&b.B!=f.GOFNAOOIJBI&&!War(f,b.A)&&!War(f,b.B))continue;
   double at=trace.Contact(b.Position);if(double.IsFinite(at)&&at<=first){first=at;found=b.War;}
  }
  return found;
 }
 static IEnumerable<string> AvoidBattleCorridors(Vector3 from,BKEDHFGELMK target,GCABJCKPBLL f,RoutePlan result){
  if(!result.Success)yield break;
  var blocker=FirstCorridorBlock(result.Points,target,f);if(blocker==null)yield break;
  long version=corridorRevision;var alternative=new RoutePlan();
  foreach(var phase in ReliefPathAvoidSteps(from,target.HBDCHNBAMFL,f,BattleTransitRegion(target,f),false,alternative,p=>FirstCorridorBlock(p,target,f)==null)){
   yield return phase;if(version!=corridorRevision){result.Success=false;result.Failure="corridor-changed-during-plan";yield break;}
  }
  if(alternative.Success){CopyRoad(result,alternative);result.CorridorDetour=true;result.Failure="battle-corridor-detour";}
  else {result.Success=false;result.CorridorBlocker=blocker;result.Failure="battle-corridor-blocked:"+blocker.DJCAONNAOAG;}
 }
 static bool ValidateBattleDeparture(DPEPLODJFLG source,BKEDHFGELMK war,GCABJCKPBLL f,out List<Vector3> points,out double length){
  points=null;length=0;
  if(savedBattleRoads.TryGetValue(BattleRoadKey(source,war,f),out var cached)&&cached.Detour&&cached.Success&&cached.Stamp==RoadPolicyStamp(f)&&cached.Legs?.Count>0){
   var result=new RoutePlan{Success=true};var at=source.BKBGONADDJA;
   foreach(var end in cached.Legs){var leg=new RoutePlan();foreach(var phase in ReliefPathCoreSteps(at,end,f,BattleTransitRegion(war,f),false,null,leg)){}
    if(!leg.Success||FirstCorridorBlock(leg.Points,war,f)!=null)return false;AppendRoad(result,leg);at=end;
   }
   points=result.Points;length=result.Length;return true;
  }
  return ReliefPath(source.BKBGONADDJA,war.HBDCHNBAMFL,f,BattleTransitRegion(war,f),false,out points,out length)&&FirstCorridorBlock(points,war,f)==null;
 }
 static bool PreparedBattlePath(Vector3 from,BKEDHFGELMK war,GCABJCKPBLL f,bool escape,out List<Vector3> points,out double length)=>PreparedBattlePathChecked(from,war,f,escape,out points,out length,null);
 static bool PreparedBattlePathChecked(Vector3 from,BKEDHFGELMK war,GCABJCKPBLL f,bool escape,out List<Vector3> points,out double length,string stamp){
  points=null;length=0;string key=RoadCacheKey(from,war.HBDCHNBAMFL,f,BattleTransitRegion(war,f),false);
  if(savedBattleRoads.TryGetValue(key,out var cached)&&cached.Success&&cached.Points?.Count>0&&cached.World==AKPDLMELHJO.GLCKKGJNMFO?.Pointer&&cached.Stamp==(stamp??RoadPolicyStamp(f))&&FirstCorridorBlock(cached.Points,war,f)==null){points=cached.Points;length=cached.Length;return true;}
  if(!ReliefPath(from,war.HBDCHNBAMFL,f,BattleTransitRegion(war,f),escape,out points,out length))return false;
  var blocked=FirstCorridorBlock(points,war,f);if(blocked==null)return true;
  reliefRouteFailure="battle-corridor-blocked:"+blocked.DJCAONNAOAG;return false;
 }
 static void RequestCorridorBreakthrough(DPEPLODJFLG source,BKEDHFGELMK target,GCABJCKPBLL f){
  if(!savedBattleRoads.TryGetValue(BattleRoadKey(source,target,f),out var road)||road.Corridors!=corridorRevision||road.Blocker==null)return;
  var blocker=road.Blocker;int side=WarSide(blocker,f.GOFNAOOIJBI);if(side<0||!CorridorWarAlive(blocker))return;
  // One deduplicated request per blocking front, not per source/original
  // target. Its normal forecast accounts for all already-committed waves.
  work.Add("battle-route:breakthrough:"+blocker.Pointer+":"+f.GOFNAOOIJBI,()=>CorridorBreakthroughSteps(blocker,f,target.DJCAONNAOAG).GetEnumerator());
  if(Gate("corridor-block:"+target.Pointer+":"+source.GNBJMIDPNMF,30))Note($"battle-corridor-blocked source={source.GNBJMIDPNMF} original={target.DJCAONNAOAG} blocker={blocker.DJCAONNAOAG} action=assess-breakthrough originalArrivalCredit=0");
 }
 static IEnumerable<string> CorridorBreakthroughSteps(BKEDHFGELMK blocker,GCABJCKPBLL f,string original){
  yield return "corridor-breakthrough";
  if(!enabled.Value||!battleSupport.Value||!CurrentFaction(f)||!CorridorWarAlive(blocker)||!corridorWars.TryGetValue(blocker.Pointer,out var live)||live.Name!=blocker.DJCAONNAOAG)yield break;
  // Retain normal player/NPC decision gates; don't bypass the demand or
  // source reserve rules merely because another battle depends on this one.
  Assess(blocker,IsDirect(blocker)?battleClock:FDJBDOAONLG.PLOCBFJAEHB*(double)JGPEBEJLCDM.LFNFDGLKAMD(),IsDirect(blocker));
 }
 static bool CorridorArrivalClear(Wo_DeployTeamCtrl t,BKEDHFGELMK target,GCABJCKPBLL f){
  bool stranded=PathlessRelief(t);
  if(!stranded&&corridorWars.Count==0)return true;
  var points=new List<Vector3>{t.GetPosition()};if(t.m_listMovePos!=null)foreach(var p in t.m_listMovePos)points.Add(p);
  if(points.Count==1&&t.m_deployState==BCLMBKEEEMG.Assemble)return true; // source plan checks departure
  var blocked=FirstCorridorBlock(points,target,f);if(blocked==null&&points.Count>1)return true;
  if(ManualProtected(t)||t.m_isPrivate||t.IncludePlayer()||t.m_responseToPlayer||!CampSupportPermission(t,f))return false;
  if(stranded&&missions.TryGetValue(t.Pointer,out var obsolete)&&!ValidMission(obsolete)){EndAlly(obsolete);missions.Remove(t.Pointer);}
  if(!missions.TryGetValue(t.Pointer,out var mission)){
   int side=WarSide(target,f.GOFNAOOIJBI);if(side<0)return false;
   missions[t.Pointer]=mission=new Mission{Team=t,Id=t.m_id,War=target,Name=target.DJCAONNAOAG,Side=side,Faction=f.GOFNAOOIJBI,Source=t.m_assembleCity,Direct=IsDirect(target),ReadyAt=battleClock};
   Note($"battle-corridor-adopt team={t.m_id} source={t.m_assembleCity} original={target.DJCAONNAOAG} manualProtected=false");
  }
  if(ValidMission(mission)){
   if(stranded){
    double day=FDJBDOAONLG.PLOCBFJAEHB;
    if(day>=mission.CampRetryDay||day<mission.CampRetryDay-1)
     work.Add("campaign-rest:relief:"+t.m_id,()=>ResumeCampRelief(t,mission,f).GetEnumerator());
   }else work.Add("battle-route:reroute:"+t.m_id,()=>RepairCorridorSteps(t,mission,f).GetEnumerator());
  }
  return false;
 }
 static bool PathlessRelief(Wo_DeployTeamCtrl t)=>t&&t.m_deployState==BCLMBKEEEMG.Camp&&!t.m_isStarting&&t.m_warInfo==null&&t.m_targetWarInfo!=null&&
  (t.m_listMovePos?.Count??0)==0&&(t.EFKKOGLBEDJ?.Count??0)==0&&!t.m_isEnterCity&&!OtherCampaignOrder(t)&&string.IsNullOrEmpty(t.m_targetCity);
 static void CheckCampRelief(Wo_DeployTeamCtrl t){
  if(!enabled.Value||!battleSupport.Value||!PathlessRelief(t)||!CampaignControlled(t,out var f))return;
  RestoreAlliedMarch(t,t.m_targetWarInfo);
  CorridorArrivalClear(t,t.m_targetWarInfo,f);
 }
 // Use a separate recovery lane for a stationary column. A change at an
 // unrelated front must not cancel this search on every yielded graph leg.
 static IEnumerable<string> ResumeCampRelief(Wo_DeployTeamCtrl t,Mission m,GCABJCKPBLL f){
  var w=m.War;var worldId=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  bool Owned()=>enabled.Value&&battleSupport.Value&&worldId==AKPDLMELHJO.GLCKKGJNMFO?.Pointer&&PathlessRelief(t)&&
   ValidMission(m)&&Same(w,m.War)&&missions.TryGetValue(t.Pointer,out var owner)&&ReferenceEquals(owner,m)&&
   CurrentFaction(f)&&CampaignControlled(t,out var cf)&&cf.Pointer==f.Pointer&&CampSupportPermission(t,f)&&
   !huntOrders.ContainsKey(t.Pointer)&&!fieldReliefOrders.ContainsKey(t.Pointer)&&!capacityOrders.ContainsKey(t.Pointer)&&
   JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(t.m_id,out var registered)&&registered&&registered.Pointer==t.Pointer;
  if(!Owned())yield break;
  var start=t.GetPosition();if(Vector3.Distance(start,m.CampPoint)>1)m.CampAttempts=0;
  m.CampPoint=start;m.CampRetryDay=FDJBDOAONLG.PLOCBFJAEHB+1;
  bool Live()=>w.MALCGFIEDGL?.Length==2&&Soldiers(w,0,IsDirect(w))>0&&Soldiers(w,1,IsDirect(w))>0&&
   (m.Partner!=null?AlliedTransit(t,w):BattleOpponent(f,w,WarSide(w,f.GOFNAOOIJBI)));
  bool alive=Live();string reason=alive?"no-road":"front-ended-or-diplomacy";
  if(alive&&m.CampAttempts<2){
   var end=w.HBDCHNBAMFL;var policy=RoadPolicyStamp(f);var road=new RoutePlan();
   foreach(var phase in ReliefPathSteps(start,end,f,ArmyBattleRegion(w,f),true,road)){
    yield return phase;if(!Owned())yield break;
   }
   if(!Owned()||!end.Equals(w.HBDCHNBAMFL)||policy!=RoadPolicyStamp(f)||Vector3.Distance(start,t.GetPosition())>=.1f)yield break;
   if(road.Success&&road.Points?.Count>0&&Live()){
    RefreshBattleCorridors(AttackTeams());
    var path=new List<Vector3>{start};foreach(var p in road.Points)if(Vector3.Distance(path[path.Count-1],p)>.01f)path.Add(p);
    var block=FirstCorridorBlock(path,w,f);
    if(block!=null){
     if(JoinBlockingFront(t,m,f,block))yield break;
     reason="blocked";
     var alternative=new RoutePlan();
     foreach(var phase in ReliefPathAvoidSteps(start,end,f,ArmyBattleRegion(w,f),true,alternative,p=>FirstCorridorBlock(p,w,f)==null)){
      yield return phase;if(!Owned())yield break;
     }
     if(!Owned()||!end.Equals(w.HBDCHNBAMFL)||policy!=RoadPolicyStamp(f)||Vector3.Distance(start,t.GetPosition())>=.1f)yield break;
     RefreshBattleCorridors(AttackTeams());
     path=alternative.Success?alternative.Points:null;
    }
    if(path?.Count>0&&Live()&&end.Equals(w.HBDCHNBAMFL)&&policy==RoadPolicyStamp(f)&&Vector3.Distance(start,t.GetPosition())<.1f&&FirstCorridorBlock(path,w,f)==null){
     if(m.Partner!=null&&!WatchAlliedMarch(m))yield break;
     if(!Owned())yield break;
     reason="movement-rejected";
     if(InstallCorridorRoad(t,w,path)){
      m.PlannedRoad=path;m.FailedCorridor=null;m.CampAttempts++;
      Note($"battle-camp-resumed team={t.m_id} war={m.Name} corners={path.Count} nativeCommit=true attempts={m.CampAttempts}");yield break;
     }
    }
   }else reason=road.Failure??"road-or-front-changed";
  }
  if(!Owned())yield break;
  if(alive&&++m.CampAttempts<2){Note($"battle-camp-retry team={m.Id} war={m.Name} reason={reason}");yield break;}
  // Reuse the existing campaign handoff, without dismissing, teleporting,
  // or fabricating an arrival. Keep the original authority until commit.
  EndAlly(m);missions.Remove(t.Pointer);
  var goal=new CampaignGoal{Id=m.Id,Faction=m.Faction,Goal=m.Source,Returning=true,CompletedOrder=true,ReliefHandoff=true};
  campaignGoals[t.Pointer]=goal;t.ClearTarget(false);t.m_targetWarInfo=null;t.m_tmpTargetCity="";
  Note($"battle-camp-release team={m.Id} war={m.Name} reason={reason} action=physical-return");
  if(SameCamp(t,goal))foreach(var p in RecoverCampaign(t,goal))yield return p;
 }
 // A relief column already on the road is not a request to mobilize
 // another donor. Clear its actual obstruction even if that side is winning.
 static bool JoinBlockingFront(Wo_DeployTeamCtrl t,Mission m,GCABJCKPBLL f,BKEDHFGELMK b){
  if(!enabled.Value||!battleSupport.Value||b==null||Same(b,m.War)||Same(b,m.ResumeWar)||!CorridorWarAlive(b)||!corridorWars.TryGetValue(b.Pointer,out var live)||live.Name!=b.DJCAONNAOAG||
     !ValidMission(m)||!CampSupportPermission(t,f)||t.m_isStarting||t.m_isEnterCity||OtherCampaignOrder(t)||!string.IsNullOrEmpty(t.m_targetCity)||
     t.m_deployState!=BCLMBKEEEMG.Expedition&&t.m_deployState!=BCLMBKEEEMG.Camp||ManualProtected(t)||t.IncludePlayer()||t.m_isPrivate||t.m_responseToPlayer||
     t.GetMorale()<40||t.GetSoldierNum(false)<=0||t.GetWoundNum()>t.GetSoldierNum(false)/2||t.GetMoveSpeed()<=0)return false;
  var teams=AttackTeams();if(!teams.Any(x=>x&&Same(x.m_warInfo,b)))return false;
  int side=WarSide(b,f.GOFNAOOIJBI);bool ally=side<0;
  if(ally){
   // Never divert a domestic relief order to a foreign battle.
   side=AlliedSide(b,f);
   if(side<0||m.Partner==null||!AlliedTransit(t,m.War)||!support.Value||NativeOffenseDisabled()||
      !AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(m.Source,out var home)||!AidBase(home,f,b.MALCGFIEDGL[1-side])||
      HomeFirst(f,teams.Where(x=>x.Pointer!=t.Pointer).ToList()))return false;
  }else if(!BattleOpponent(f,b,side))return false;
  var start=t.GetPosition();
  if(!ReliefPath(start,b.HBDCHNBAMFL,f,ArmyBattleRegion(b,f),true,out var road,out double length)||
     road==null||road.Count<2||FirstCorridorBlock(road,b,f)!=null)return false;
  double eta=length/t.GetMoveSpeed();
  if(!double.IsFinite(eta)||eta>maxTravelSeconds.Value||t.GetFood()<(long)Math.Max(1,t.GetOneDayFood())*(Math.Ceiling(eta/Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()))+TransitArrivalReserveDays))return false;
  var original=m.War;string name=m.Name;
  if(!InstallCorridorRoad(t,b,road))return false;
  if(!t||t.m_id!=m.Id||!Same(t.m_targetWarInfo,b))return false;
  if(m.Partner!=null)EndAlly(m);
  if(m.ResumeWar==null){m.ResumeWar=original;m.ResumeWarName=name;}
  m.War=b;m.Name=b.DJCAONNAOAG;m.Side=side;m.Direct=IsDirect(b);m.ReadyAt=battleClock;
  m.FailedCorridor=null;m.PlannedRoad=road;m.Partner=m.Foe=m.Marker=null;m.HomeCheck=double.NegativeInfinity;
  if(ally){
   m.Partner=b.MALCGFIEDGL[side];m.Foe=b.MALCGFIEDGL[1-side];
   if(EONGLFEHIGF.EANNGHPLPOJ!=null&&t.m_listHero?.Count>0){m.Marker=AllyKey(t,b,side);QueueWrite(m.Marker,1);}
  }
  Report($"battle-corridor-reroute team={t.m_id} original={name} blocker={m.Name} action=breakthrough soldiers={t.GetSoldierNum(false)} ally={ally} originalArrivalCredit=0",()=>Military(t.m_belongPower,"지원 경로 변경",JTeam(t)+" · "+(false?"우회":"돌파")));return true;
 }
 static IEnumerable<string> RepairCorridorSteps(Wo_DeployTeamCtrl t,Mission mission,GCABJCKPBLL f){
  bool Valid()=>enabled.Value&&battleSupport.Value&&ValidMission(mission)&&missions.TryGetValue(t.Pointer,out var current)&&ReferenceEquals(current,mission)&&!ManualProtected(t)&&!t.m_responseToPlayer&&!t.m_isPrivate&&!t.IncludePlayer()&&CurrentFaction(f);
  if(!Valid())yield break;var target=mission.War;var start=t.GetPosition();long revision=corridorRevision;var route=new RoutePlan();
  if(t.m_isStarting||t.m_deployState==BCLMBKEEEMG.Assemble||t.m_isEnterCity||OtherCampaignOrder(t)||!string.IsNullOrEmpty(t.m_targetCity))yield break;
  // Use the live outgoing polyline before considering a freshly computed road.
  if(mission.FailedCorridor==null&&t.m_listMovePos?.Count>0){
   var active=new List<Vector3>{start};foreach(var point in t.m_listMovePos)active.Add(point);
   if(JoinBlockingFront(t,mission,f,FirstCorridorBlock(active,target,f)))yield break;
  }
  string policy=RoadPolicyStamp(f);
  if(mission.FailedCorridor?.CorridorBlocker!=null&&mission.FailedCorridorRevision==revision&&mission.FailedCorridorPolicy==policy&&mission.FailedCorridorStart.Equals(start))route=mission.FailedCorridor;
  else {
   foreach(var phase in ReliefPathSteps(start,target.HBDCHNBAMFL,f,mission.Partner==null?BattleTransitRegion(target,f):ArmyBattleRegion(target,f),false,route)){yield return phase;if(!Valid()||revision!=corridorRevision)yield break;}
   if(route.Success&&TrimCorridorRoad(t.GetPosition(),route.Points,out var remaining)&&policy==RoadPolicyStamp(f)&&
      JoinBlockingFront(t,mission,f,FirstCorridorBlock(remaining,target,f)))yield break;
   foreach(var phase in AvoidBattleCorridors(start,target,f,route)){yield return phase;if(!Valid()||revision!=corridorRevision)yield break;}
  }
  if(policy!=RoadPolicyStamp(f))yield break;
  if(!Valid()||t.m_isStarting||t.m_isEnterCity||OtherCampaignOrder(t)||!string.IsNullOrEmpty(t.m_targetCity))yield break;
  if(route.Success){
   // The route may have moved less than a unit while planning: include the
   // connecting segment in the final combat check before installing it.
   if(!TrimCorridorRoad(t.GetPosition(),route.Points,out var install))yield break;
   if(FirstCorridorBlock(install,target,f)!=null)yield break;
   if(!InstallCorridorRoad(t,target,install))yield break;mission.PlannedRoad=install;Report($"battle-corridor-reroute team={t.m_id} original={mission.Name} action=detour corners={install.Count}",()=>Military(t.m_belongPower,"지원 경로 변경",JTeam(t)+" · "+(true?"우회":"돌파")));yield break;
  }
  var blocker=route.CorridorBlocker;
  if(blocker!=null&&ReferenceEquals(route,mission.FailedCorridor)&&JoinBlockingFront(t,mission,f,blocker))yield break;
  if(mission.Partner!=null){WatchAlliedMarch(mission,true);yield break;}
  if(blocker==null||WarSide(blocker,f.GOFNAOOIJBI)<0)yield break;
  mission.FailedCorridor=route;mission.FailedCorridorRevision=revision;mission.FailedCorridorPolicy=policy;mission.FailedCorridorStart=start;
  if(t.GetFood()<(long)Math.Max(1,t.GetOneDayFood())*5){missions.Remove(t.Pointer);t.ClearTarget(false);t.StartCamp();Note($"battle-corridor-release team={t.m_id} original={mission.Name} reason=low-food action=campaign-reassessment");yield break;}
  if(Vector3.Distance(t.GetPosition(),blocker.HBDCHNBAMFL)>Math.Sqrt(CorridorRadiusSquared)&&t.m_deployState!=BCLMBKEEEMG.Camp){t.StartCamp();t.m_targetWarInfo=target;t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();}
  if(Gate("corridor-hold:"+t.m_id,30))Note($"battle-corridor-hold team={t.m_id} original={mission.Name} blocker={blocker.DJCAONNAOAG} reason=unsafe-or-unreachable originalArrivalCredit=0");
 }
 static double CorridorLength(IReadOnlyList<Vector3> points){double length=0;for(int i=1;i<points.Count;i++)length+=Vector3.Distance(points[i-1],points[i]);return length;}
 static bool TrimCorridorRoad(Vector3 current,List<Vector3> original,out List<Vector3> remaining){
  remaining=null;if(original==null||original.Count<2)return false;
  int best=-1;double distance=double.PositiveInfinity;
  for(int i=1;i<original.Count;i++){
   var a=original[i-1];var b=original[i];double dx=b.x-a.x,dy=b.y-a.y,dz=b.z-a.z,len=dx*dx+dy*dy+dz*dz;
   double at=len<1e-12?0:Math.Clamp(((current.x-a.x)*dx+(current.y-a.y)*dy+(current.z-a.z)*dz)/len,0,1);
   double x=current.x-a.x-at*dx,y=current.y-a.y-at*dy,z=current.z-a.z-at*dz,d=x*x+y*y+z*z;
   if(d<distance){best=i;distance=d;}
  }
  if(best<0||distance>1)return false;
  remaining=new(){current};for(int i=best;i<original.Count;i++)remaining.Add(original[i]);return true;
 }
 static bool InstallCorridorRoad(Wo_DeployTeamCtrl t,BKEDHFGELMK war,List<Vector3> points){
  if(!t||points==null||points.Count==0||!t.COMPGLNOKBL||t.m_listMovePos==null)return false;
  int id=t.m_id;var previous=t.m_targetWarInfo;
  t.MoveToWarInfo(war,false);
  if(!t||t.m_id!=id||t.m_warInfo!=null||!Same(t.m_targetWarInfo,war)||ManualProtected(t)||OtherCampaignOrder(t))return false;
  t.EFKKOGLBEDJ?.Clear();t.m_listMovePos.Clear();foreach(var p in points)t.m_listMovePos.Add(p);t.m_tmpTargetPos=war.HBDCHNBAMFL;t.NBJKIDFNAGC=war.HBDCHNBAMFL;t.m_tmpTargetCity="";
  if(t.m_deployState==BCLMBKEEEMG.Expedition&&t.SetDestination(points[points.Count-1],new Vector3(0,0,0))&&t.COMPGLNOKBL.enabled)return true;
  if(t&&t.m_id==id&&t.m_warInfo==null&&Same(t.m_targetWarInfo,war)&&!ManualProtected(t)&&!OtherCampaignOrder(t)){
   t.m_listMovePos.Clear();t.EFKKOGLBEDJ?.Clear();t.m_targetWarInfo=previous;t.StartCamp();
  }
  return false;
 }
 static void ObserveCorridorOutcome(Mission m){
  if(!m.Team||m.Team.m_id!=m.Id||m.Team.m_belongPower!=m.Faction)return;
  var actual=m.Team.m_warInfo;
  if(actual!=null)Report($"battle-support-arrival team={m.Id} source={m.Source} original={m.Name} actual={actual.DJCAONNAOAG} intercepted={!Same(actual,m.War)} soldiers={m.Team.GetSoldierNum(false)}",()=>Military(m.Faction,Same(actual,m.War)?"증원 합류":"도중 교전",JMove(m.Source,actual.OMPCBHNDCGN?.GNBJMIDPNMF),m.Team.GetSoldierNum(false)));
 }
}
