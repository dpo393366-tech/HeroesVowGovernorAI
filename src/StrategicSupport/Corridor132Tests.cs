using System;using System.Collections;using System.Collections.Generic;using System.Linq;using System.Reflection;using UnityEngine;using UnityEngine.AI;
public static class Corridor132Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;static DPEPLODJFLG source,dest,via;static BKEDHFGELMK target,blocker;static GCABJCKPBLL faction;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static T Field<T>(string n)=>(T)typeof(StrategicSupport).GetField(n,F).GetValue(null);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Corridor132: "+why);}
 static void RunSteps(string n,params object[] a){foreach(var _ in (IEnumerable<string>)Call(n,a)){} }
 static List<Wo_DeployTeamCtrl> Teams()=>JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList();
 static object Plan()=>Activator.CreateInstance(typeof(StrategicSupport).GetNestedType("RoutePlan",BindingFlags.NonPublic));
 static T Get<T>(object o,string n)=>(T)o.GetType().GetField(n).GetValue(o);
 static void Setup(bool bypass=false){
  typeof(RouteOrder94Tests).GetMethod("Setup",F).Invoke(null,null);Call("ResetManualOrders");EONGLFEHIGF.EANNGHPLPOJ.Clear();
  source=(DPEPLODJFLG)typeof(RouteOrder94Tests).GetField("source",F).GetValue(null);target=(BKEDHFGELMK)typeof(RouteOrder94Tests).GetField("war",F).GetValue(null);faction=FDJBDOAONLG.FNILOFPFKJE["F"];
  source.BKBGONADDJA=new(0);target.HBDCHNBAMFL=new(100);target.DJCAONNAOAG="original";Wa_Controller.m_warInfo=null;
  blocker=new(){DJCAONNAOAG="blocking",HBDCHNBAMFL=new(50),CMHBAAEHCPF=new[]{10000,40000}};
  JCCFMNEPIHL.NHMPIFHGAEK[99001]=new(){m_id=99001,m_belongPower="F",m_warInfo=blocker,Position=new(50)};
  JCCFMNEPIHL.NHMPIFHGAEK[99002]=new(){m_id=99002,m_belongPower="enemy",m_warInfo=target,Position=new(100)};
  dest=new(){GNBJMIDPNMF="goal",BKBGONADDJA=new(100)};dest.AMPFPDCFKML.FCCCAEMCIEL="enemy";target.OMPCBHNDCGN=dest;
  via=new(){GNBJMIDPNMF="via",BKBGONADDJA=new(50,0,20)};via.AMPFPDCFKML.FCCCAEMCIEL="F";
  AKPDLMELHJO.GLCKKGJNMFO[dest.GNBJMIDPNMF]=dest;AKPDLMELHJO.GLCKKGJNMFO[via.GNBJMIDPNMF]=via;
  source.PPDFGFECLKN.Clear();source.PPDFGFECLKN.Add(dest);if(bypass){source.PPDFGFECLKN.Add(via);via.PPDFGFECLKN.Add(dest);}
  JGPEBEJLCDM.RegionAt=p=>p.x>95?dest:p.z>10?via:source;
  Call("RefreshBattleCorridors",Teams());
 }
 static void Quote(){RunSteps("BattleRouteQuote",source,target,faction,"quote");}
 static bool Saved(out double eta){object[] args={source,target,faction,"quote",Call("RoadPolicyStamp",faction),0d};bool ok=(bool)Call("SavedBattleQuote",args);eta=(double)args[5];return ok;}
 static Wo_DeployTeamCtrl Send()=> (Wo_DeployTeamCtrl)Call("DispatchBattle",source,target,0,10000,60d,false,Teams(),Call("AttackReserved",Teams()),new Func<double,bool>(_=>true));
 public static void Run(){
  Setup();var road=new List<Vector3>{new(0),new(100)};
  Check(ReferenceEquals(Call("FirstCorridorBlock",road,target,faction),blocker),"actual road intersects intervening combat");
  Check(Call("FirstCorridorBlock",new List<Vector3>{new(0,0,6),new(100,0,6)},target,faction)==null,"nearby parallel road outside native radius is not blocked");
  Check(Call("FirstCorridorBlock",new List<Vector3>{new(0,6,0),new(100,6,0)},target,faction)==null,"vertical separation follows native three-coordinate distance");
  blocker.HBDCHNBAMFL=new(110);Call("RefreshBattleCorridors",Teams());Check(Call("FirstCorridorBlock",road,target,faction)==null,"combat beyond target's native join radius cannot block arrival");
  Setup();Quote();Check(Saved(out var eta)&&double.IsPositiveInfinity(eta),"blocked path is not promised as on-time reinforcement");Check(Send()==null&&source.Calls==0,"blocked original front does not recruit then disband");
  int cold=NavMesh.Calls105;for(int i=0;i<500;i++)Check(Saved(out eta)&&double.IsPositiveInfinity(eta),"unchanged blocked quote retained");Check(NavMesh.Calls105==cold,"500 blocked assessments add zero native path calls");
  for(int i=0;i<30;i++)Call("RequestCorridorBreakthrough",source,target,faction);Check(Field<WorkQueue>("work").Count==1,"30 blocked donors request one breakthrough assessment");Call("ResetWork");
  JCCFMNEPIHL.NHMPIFHGAEK.Remove(99001);Call("RefreshBattleCorridors",Teams());Check(!Saved(out eta),"battle ending invalidates negative quote without timeout");Quote();Check(Saved(out eta)&&double.IsFinite(eta)&&Send()!=null,"cleared corridor resumes normal support");
  Setup(true);Quote();Check(Saved(out eta)&&eta>60&&double.IsFinite(eta),"safe alternate road is selected with its real longer ETA");
  var team=Send();Check(team!=null,"safe detour can dispatch");team.StartDeploy();Call("RouteNewRelief",team);Check(team.m_listMovePos.Any(p=>p.z>10),"native movement receives actual alternate road corners");
  Check(Call("FirstCorridorBlock",team.m_listMovePos,target,faction)==null,"installed route cannot silently fall back into blocked direct road");
  cold=NavMesh.Calls105;for(int i=0;i<500;i++)Check(Saved(out eta)&&double.IsFinite(eta),"cached detour retained");Check(NavMesh.Calls105==cold,"500 detour quotes add zero native path calls");
  via.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check(!Saved(out eta),"captured bypass cannot reuse obsolete permissions");Quote();Check(Saved(out eta)&&double.IsPositiveInfinity(eta),"lost bypass switches back to breakthrough planning");
  Setup(true);Quote();blocker.HBDCHNBAMFL=new(50,0,20);Call("RefreshBattleCorridors",Teams());Check(!Saved(out eta),"moving combat invalidates detour");Quote();Check(Saved(out eta)&&Math.Abs(eta-60)<.01,"newly clear direct road replaces old detour");
  Setup(true);Quote();source.Generated=()=>NavMesh.Blocked=true;Check(Send()==null&&source.Last.Dismissed,"physical path change during assembly still rolls back");NavMesh.Blocked=false;
  Setup(true);Quote();source.Generated=()=>{via.AMPFPDCFKML.FCCCAEMCIEL="enemy";};Check(Send()==null&&source.Last.Dismissed,"permission change during assembly still rolls back");
  Setup();blocker.MALCGFIEDGL=new[]{"neutral-a","neutral-b"};Call("RefreshBattleCorridors",Teams());Check(Call("FirstCorridorBlock",road,target,faction)==null,"unrelated neutral battle does not block passage");
  // A fresh war appears during sliced planning: never publish the old route.
  Setup(true);var e=((IEnumerable<string>)Call("BattleRouteQuote",source,target,faction,"quote")).GetEnumerator();int slices=0;
  while(e.MoveNext()){slices++;if(slices==5){blocker.HBDCHNBAMFL=new(50,0,20);Call("RefreshBattleCorridors",Teams());}}e.Dispose();
  if(Saved(out eta)&&double.IsFinite(eta)){var cached=Field<IDictionary>("savedBattleRoads");foreach(var item in cached.Values)if(Get<bool>(item,"Success"))Check(Call("FirstCorridorBlock",Get<List<Vector3>>(item,"Points"),target,faction)==null,"changed combat geometry cannot publish unsafe successful path");}
  // Multi-city blockade: the original front must not keep recruiting while
  // its corridor is blocked, but the blocking front still receives real aid.
  Setup();AKPDLMELHJO.GLCKKGJNMFO.Remove("near");
  var donors=new List<DPEPLODJFLG>{source};
  for(int k=0;k<12;k++)donors.Add((DPEPLODJFLG)typeof(RouteOrder94Tests).GetMethod("Add",F).Invoke(null,new object[]{"donor"+k,-5f*(k+1)}));
  blocker.CMHBAAEHCPF=new[]{10000,15000};
  for(int day=0;day<30;day++){
   FDJBDOAONLG.PLOCBFJAEHB=100+day;
   Call("Assess",target,200d+day*10,false);
   Call("Assess",blocker,200d+day*10,false);
  }
  var deployed=Teams().Where(x=>x.m_belongPower=="F"&&x.m_warInfo==null&&x.m_targetWarInfo!=null).ToList();
  Check(deployed.Count>0&&deployed.All(x=>ReferenceEquals(x.m_targetWarInfo,blocker)),"30 repeated daily decisions recruit for breakthrough, never the blocked destination");
  int committed=deployed.Sum(x=>x.GetSoldierNum(false));
  Check(committed<=18000,"all cities share the blocking front demand; no 30-day exponential drafting");
  Check(donors.All(c=>c.AMPFPDCFKML.PBJLDMLAPFH.Count>0),"multi-city breakthrough preserves source garrisons");
  Console.WriteLine($"Corridor132 multi-city: {donors.Count} donors,30 repeated decisions,breakthrough committed={committed},original-front dispatched=0");Call("ResetWork");
  // Independent segment/sphere oracle across varied road shapes, both sides.
  var random=new Random(132);int evaluated=0;
  for(int seed=0;seed<64;seed++){
   Setup();float z=(float)(random.NextDouble()*20-10);blocker.HBDCHNBAMFL=new(40+(float)random.NextDouble()*20,0,z);Call("RefreshBattleCorridors",Teams());
   bool expected=z*z<20;bool actual=Call("FirstCorridorBlock",road,target,faction)!=null;Check(actual==expected,"random road/radius oracle "+seed);evaluated++;
   blocker.MALCGFIEDGL=new[]{"enemy","F"};Call("RefreshBattleCorridors",Teams());Check((Call("FirstCorridorBlock",road,target,faction)!=null)==expected,"reversed battle side "+seed);
  }
  Setup();var waiting=new Wo_DeployTeamCtrl{m_id=99003,m_belongPower="F",m_assembleCity=source.GNBJMIDPNMF,m_targetWarInfo=target,Position=new(0),m_deployState=BCLMBKEEEMG.Expedition};waiting.m_listMovePos.Add(new(100));
  FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="F";EONGLFEHIGF.EANNGHPLPOJ["local.heroesvow.governor/manual/v1/F/team/99003"]=-1;
  Check(!(bool)Call("CorridorArrivalClear",waiting,target,faction),"blocked existing wave excluded even when not owned by this mod");Check(Field<WorkQueue>("work").Count==0,"unowned/manual order not retasked");
  EONGLFEHIGF.EANNGHPLPOJ.Clear();waiting.Food=100000;waiting.m_dicDeployArmy["u"]=new(){new KABCPBBBEHB()};JCCFMNEPIHL.NHMPIFHGAEK[waiting.m_id]=waiting;
  blocker.CMHBAAEHCPF=new[]{50000,1000};Call("RefreshBattleCorridors",Teams());
  Check(!(bool)Call("CorridorArrivalClear",waiting,target,faction),"loaded automatic support adopted for blocked-route repair");
  var mission=Field<IDictionary>("missions")[waiting.Pointer];Check(mission!=null,"automatic existing order keeps explicit repair owner");
  blocker.MALCGFIEDGL=new[]{"other","enemy"};Call("RefreshBattleCorridors",Teams());
  Check(!(bool)Call("JoinBlockingFront",waiting,mission,faction,blocker)&&waiting.m_targetWarInfo==target,"unrelated third party fight cannot take a domestic column");
  blocker.MALCGFIEDGL=new[]{"F","enemy"};Call("RefreshBattleCorridors",Teams());
  waiting.Food=0;Check(!(bool)Call("JoinBlockingFront",waiting,mission,faction,blocker),"no food cannot force a breakthrough");waiting.Food=100000;
  waiting.Morale=20;RunSteps("RepairCorridorSteps",waiting,mission,faction);
  Check(waiting.m_deployState==BCLMBKEEEMG.Camp&&waiting.m_listMovePos.Count==0&&waiting.m_targetWarInfo==target,"unfit column cannot be forced through the battle");
  int beforeHold=NavMesh.Calls105;for(int i=0;i<50;i++)RunSteps("RepairCorridorSteps",waiting,mission,faction);
  Check(NavMesh.Calls105==beforeHold,"50 held-army decisions reuse blocked geometry without native navigation");
  waiting.Morale=100;RunSteps("RepairCorridorSteps",waiting,mission,faction);
  Check(waiting.m_targetWarInfo==blocker&&waiting.m_deployState==BCLMBKEEEMG.Expedition,"fit column joins even a winning blocker without mobilizing new troops");
  Check(Get<BKEDHFGELMK>(mission,"ResumeWar")==target&&Get<string>(mission,"ResumeWarName")==target.DJCAONNAOAG,"breakthrough keeps original front independently of current target");
  Setup();waiting=new(){m_id=99003,m_belongPower="F",m_assembleCity=source.GNBJMIDPNMF,m_targetWarInfo=target,Position=new(0),m_deployState=BCLMBKEEEMG.Expedition,Food=100000};waiting.m_listMovePos.Add(new(100));waiting.m_dicDeployArmy["u"]=new(){new KABCPBBBEHB()};JCCFMNEPIHL.NHMPIFHGAEK[waiting.m_id]=waiting;
  blocker.CMHBAAEHCPF=new[]{50000,1000};Call("CorridorArrivalClear",waiting,target,faction);mission=Field<IDictionary>("missions")[waiting.Pointer];
  waiting.m_listMovePos.Clear();waiting.m_deployState=BCLMBKEEEMG.Camp;
  RunSteps("ResumeCampRelief",waiting,mission,faction);
  Check(waiting.m_targetWarInfo==blocker&&waiting.m_deployState==BCLMBKEEEMG.Expedition&&waiting.NativeRouteCommits==1&&waiting.COMPGLNOKBL.enabled,"empty path after native camp resumes against the actual obstruction");
  void Park(){
   Setup();Call("ResetWork");JCCFMNEPIHL.NHMPIFHGAEK.Remove(99001);Call("RefreshBattleCorridors",Teams());
   waiting=new(){m_id=99003,m_belongPower="F",m_assembleCity=source.GNBJMIDPNMF,m_targetWarInfo=target,Position=new(0),m_deployState=BCLMBKEEEMG.Camp,Food=100000};
   waiting.m_dicDeployArmy["u"]=new(){new KABCPBBBEHB()};JCCFMNEPIHL.NHMPIFHGAEK[waiting.m_id]=waiting;
   Call("CheckCampRelief",waiting);mission=Field<IDictionary>("missions")[waiting.Pointer];
   Check(mission!=null&&Field<WorkQueue>("work").Count==1,"loaded camp gets one dedicated recovery job");
   Call("CheckCampRelief",waiting);Check(Field<WorkQueue>("work").Count==1,"repeated audit deduplicated");
  }
  Park();RunSteps("ResumeCampRelief",waiting,mission,faction);
  Check(waiting.NativeRouteCommits==1&&waiting.m_deployState==BCLMBKEEEMG.Expedition&&waiting.m_targetWarInfo==target,"clear route resumes original war");
  RunSteps("ResumeCampRelief",waiting,mission,faction);Check(waiting.NativeRouteCommits==1,"moving army never restarted");
  Park();using(var attempt=((IEnumerable<string>)Call("ResumeCampRelief",waiting,mission,faction)).GetEnumerator()){
   Check(attempt.MoveNext(),"yield before navigation");blocker.HBDCHNBAMFL=new(500,0,200);
   JCCFMNEPIHL.NHMPIFHGAEK[99001]=new(){m_id=99001,m_belongPower="F",m_warInfo=blocker};Call("RefreshBattleCorridors",Teams());
   while(attempt.MoveNext()){}
  }
  Check(waiting.NativeRouteCommits==1&&waiting.m_targetWarInfo==target,"unrelated battle revision does not cancel camp restart");
  Park();waiting.m_responseToPlayer=true;RunSteps("ResumeCampRelief",waiting,mission,faction);Check(waiting.NativeRouteCommits==0&&waiting.m_targetWarInfo==target,"manual replacement wins");
  Park();waiting.RejectNativeRouteCommit=true;RunSteps("ResumeCampRelief",waiting,mission,faction);
  Check(waiting.m_deployState==BCLMBKEEEMG.Camp&&waiting.m_targetWarInfo==target&&waiting.m_listMovePos.Count==0,"rejected movement stays recoverable");
  waiting.RejectNativeRouteCommit=false;RunSteps("ResumeCampRelief",waiting,mission,faction);Check(waiting.m_deployState==BCLMBKEEEMG.Expedition,"retry actually reactivates movement");
  Park();NavMesh.Blocked=true;try{RunSteps("ResumeCampRelief",waiting,mission,faction);RunSteps("ResumeCampRelief",waiting,mission,faction);}finally{NavMesh.Blocked=false;}
  Check(waiting.m_targetWarInfo==null&&!Field<IDictionary>("missions").Contains(waiting.Pointer),"unreachable front cannot pin pathless army");
  Call("ResetWork");
  Setup();waiting=new(){m_id=99003,m_belongPower="F",m_assembleCity=source.GNBJMIDPNMF,m_targetWarInfo=target,Position=new(0),m_deployState=BCLMBKEEEMG.Expedition,Food=100000};waiting.m_listMovePos.Add(new(100));waiting.m_dicDeployArmy["u"]=new(){new KABCPBBBEHB()};JCCFMNEPIHL.NHMPIFHGAEK[waiting.m_id]=waiting;
  waiting.Morale=20;blocker.CMHBAAEHCPF=new[]{50000,1000};Call("CorridorArrivalClear",waiting,target,faction);mission=Field<IDictionary>("missions")[waiting.Pointer];RunSteps("RepairCorridorSteps",waiting,mission,faction);
  JCCFMNEPIHL.NHMPIFHGAEK.Remove(99001);Call("RefreshBattleCorridors",Teams());RunSteps("RepairCorridorSteps",waiting,mission,faction);
  Check(waiting.m_targetWarInfo==target&&waiting.m_deployState==BCLMBKEEEMG.Expedition&&waiting.m_listMovePos.Count>0,"blocker ending releases held army toward original target without another recruitment");
  Setup();var longRoad=Enumerable.Range(0,1024).Select(i=>new Vector3(i,0,(float)Math.Sin(i*.01)*5)).ToList();
  for(int k=0;k<128;k++){var distant=new BKEDHFGELMK{DJCAONNAOAG="far"+k,HBDCHNBAMFL=new(k*8,0,100+k),CMHBAAEHCPF=new[]{100,100}};JCCFMNEPIHL.NHMPIFHGAEK[100000+k]=new(){m_id=100000+k,m_belongPower="F",m_warInfo=distant};}
  JCCFMNEPIHL.NHMPIFHGAEK.Remove(99001);Call("RefreshBattleCorridors",Teams());
  for(int i=0;i<10;i++)Call("FirstCorridorBlock",longRoad,target,faction);
  var timer=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<500;i++)Check(Call("FirstCorridorBlock",longRoad,target,faction)==null,"large off-route war set stays clear");timer.Stop();
  Console.WriteLine($"Corridor132 managed geometry: 500 queries,1024 road corners,128 off-route battles,totalMs={timer.Elapsed.TotalMilliseconds:F2}; synthetic CPU benchmark only");
  Call("ResetBattleState");Check(Field<IDictionary>("corridorWars").Count==0,"save reset removes combat topology");Call("ResetDefense");Call("ResetWork");JGPEBEJLCDM.RegionAt=null;
  Console.WriteLine($"PASS Corridor132 {checks} assertions; {evaluated} seeded geometry cases, blocked/detour cache, native-departure rollback and lifecycle. Native movement mocked; not live FPS.");
 }
}
