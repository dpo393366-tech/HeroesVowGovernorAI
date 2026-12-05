using System;using System.Collections;using System.Collections.Generic;using System.Reflection;using System.Linq;using UnityEngine;
public static class BattleEnd167Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int count;static Wo_DeployTeamCtrl army;static BKEDHFGELMK original,ending;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static IDictionary Map(string n)=>(IDictionary)typeof(StrategicSupport).GetField(n,F).GetValue(null);
 static void Check(bool b,string s){count++;if(!b)throw new Exception("BattleEnd167: "+s);}
 static object Track(){
  var m=Activator.CreateInstance(typeof(StrategicSupport).GetNestedType("Mission",BindingFlags.NonPublic),true);
  foreach(var x in new Dictionary<string,object>{{"Team",army},{"Id",army.m_id},{"Faction",army.m_belongPower},{"Source",army.m_assembleCity},{"War",ending},{"Name",ending.DJCAONNAOAG},{"ResumeWar",original},{"ResumeWarName",original.DJCAONNAOAG}})m.GetType().GetField(x.Key).SetValue(m,x.Value);
  Map("missions")[army.Pointer]=m;return m;
 }
 static void Setup(bool track=true){
  typeof(Camp89Tests).GetMethod("Setup",F).Invoke(null,null);
  army=(Wo_DeployTeamCtrl)typeof(Camp89Tests).GetField("army",F).GetValue(null);original=(BKEDHFGELMK)typeof(Camp89Tests).GetField("war",F).GetValue(null);
  original.DJCAONNAOAG="TianShui";army.ClearTarget(false);army.m_tmpTargetCity="";army.m_deployState=BCLMBKEEEMG.Expedition;army.gameObject.activeSelf=true;army.m_listHero.Add(new(){GNBJMIDPNMF="leader"});
  ending=new(){DJCAONNAOAG="intermediate",HBDCHNBAMFL=new(55)};
  var fighter=new Wo_DeployTeamCtrl{m_id=16701,m_belongPower="F",m_warInfo=ending};JCCFMNEPIHL.NHMPIFHGAEK[fighter.m_id]=fighter;ending.CAEGJINKHHG[0].Add(fighter);
  army.m_targetWarInfo=ending;army.m_listMovePos.Add(new(55));Map("campaignGoals").Remove(army.Pointer);if(track)Track();
 }
 static void Recycle(){
  Call("ForgetBattle",ending);ending.CAEGJINKHHG[0].Clear();ending.CAEGJINKHHG[1].Clear();ending.CMHBAAEHCPF=new[]{0,0};
  // Exact native Update branch: first roster emptied -> target is cleared,
  // but native leaves the already installed movement points behind.
  foreach(var t in JCCFMNEPIHL.NHMPIFHGAEK.Values){if(t.m_targetWarInfo==ending)t.m_targetWarInfo=null;if(t.m_warInfo==ending)t.m_warInfo=null;}
 }
 static void Sweep()=>Call("BeforeNativeOrphanCleanup");
 static void Pump()=>((WorkQueue)typeof(StrategicSupport).GetField("work",F).GetValue(null)).Pump(10000,10000,(a,b)=>{},e=>throw e);
 public static void Run(){
  Setup();int men=army.GetSoldierNum(false),food=army.GetFood();var pos=army.Position;Recycle();
  for(int i=0;i<30;i++)Sweep();Check(!army.Dismissed,"native daily cleanup cannot delete handoff while scheduler waits");
  Check(army.m_listMovePos.Count==0&&army.m_targetWarInfo==null,"obsolete road stopped instead of marching to retired battle");
  Pump();Check(army.m_targetWarInfo==original&&army.m_listMovePos.Count>0,"retired intermediate -> original live front -> real route");
  Check(men==army.GetSoldierNum(false)&&food==army.GetFood()&&pos.x==army.Position.x&&!army.Dismissed,"men food and position conserved");
  Setup(false);Recycle();Sweep();Pump();Check(army.m_targetWarInfo==original&&!army.Dismissed,"save-loaded support without managed mission still handed off");
  Setup();army.m_targetWarInfo=null;Recycle();Pump();Check(army.m_targetWarInfo==original,"native target cleared just before recycle retains tracked intent");
  Setup();original.CMHBAAEHCPF=new[]{0,0};Recycle();Sweep();Pump();Check(army.m_targetWarInfo==null&&army.m_isEnterCity,"both battles ended -> ordinary physical return, no forced new attack");
  Setup();original.CMHBAAEHCPF=new[]{50000,1000};Recycle();Pump();Check(army.m_targetWarInfo==null&&army.m_isEnterCity,"fully covered original battle does not attract surplus reinforcement");
  Setup();army.Morale=20;Recycle();Pump();Check(army.m_targetWarInfo==null&&army.m_isEnterCity,"low morale preserves existing return policy");
  Setup();army.Food=0;Recycle();Pump();Check(army.Dismissed,"zero food still uses requested immediate native dismissal");
  Setup();Recycle();int queued=((WorkQueue)typeof(StrategicSupport).GetField("work",F).GetValue(null)).Count;
  for(int i=0;i<1000;i++)Call("ForgetBattle",ending);Check(((WorkQueue)typeof(StrategicSupport).GetField("work",F).GetValue(null)).Count==queued,"repeated retirement cannot multiply jobs");Pump();Check(army.m_targetWarInfo==original,"idempotent retirement still resumes");
  foreach(string kind in new[]{"private","player","manual","city","tmp-city","new-war","merge","attack","camp","battle","recycled","unregistered","empty","defense","cover","starting"}){
   Setup();string manual=null;
   if(kind=="private")army.m_isPrivate=true;if(kind=="player")army.NativePlayerTeam=true;
   if(kind=="manual"){FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL=army.m_belongPower;manual=(string)Call("ManualKey",army.m_belongPower,"team",army.m_id.ToString());Call("QueueWrite",manual,-1);}
   if(kind=="city")army.m_targetCity="new-order";if(kind=="tmp-city")army.m_tmpTargetCity="new-order";if(kind=="new-war")army.m_targetWarInfo=original;
   if(kind=="merge")army.m_mergeTarget=new();if(kind=="attack")army.m_attackTarget=new();if(kind=="camp")army.m_targetCamp="new-camp";if(kind=="battle")army.m_warInfo=ending;
   if(kind=="recycled")army.m_id++;if(kind=="unregistered")JCCFMNEPIHL.NHMPIFHGAEK.Remove(army.m_id);
   if(kind=="empty")foreach(var group in army.m_dicDeployArmy.Values)foreach(var u in group)u.CMHBAAEHCPF=0;
   if(kind=="defense"||kind=="cover"){string type=kind=="defense"?"DefenseOrder":"CoverOrder";Map(kind+"Orders")[army.Pointer]=Activator.CreateInstance(typeof(StrategicSupport).GetNestedType(type,BindingFlags.NonPublic),true);}
   if(kind=="starting")army.m_isStarting=true;
   Call("ForgetBattle",ending);Check(!Map("campaignGoals").Contains(army.Pointer),"do not steal protected or replaced order: "+kind);
   if(manual!=null){Call("QueueWrite",manual,0);Call("ResetManualOrders");}
  }
  Setup();Recycle();army.m_targetCity="user-after-queue";Pump();Check(army.m_targetWarInfo==null&&army.m_targetCity=="user-after-queue","new order between slices cancels old handoff");
  Setup();Recycle();Call("ForgetBattle",original);original.CMHBAAEHCPF=new[]{0,0};Pump();Check(army.m_targetWarInfo==null,"original retired while queued cannot be resumed");
  Setup();var cheaper=new BKEDHFGELMK{DJCAONNAOAG="nearby",HBDCHNBAMFL=new(51),CMHBAAEHCPF=new[]{1,20000}};
  JCCFMNEPIHL.NHMPIFHGAEK[16702]=new(){m_id=16702,m_belongPower="F",m_warInfo=cheaper};Recycle();Pump();Check(army.m_targetWarInfo==original,"still-needed original front wins over a higher-scoring nearby front");
  Setup();original.CMHBAAEHCPF=new[]{50000,1000};cheaper=new(){DJCAONNAOAG="needed",HBDCHNBAMFL=new(51),CMHBAAEHCPF=new[]{3000,20000}};
  JCCFMNEPIHL.NHMPIFHGAEK[16702]=new(){m_id=16702,m_belongPower="F",m_warInfo=cheaper};Recycle();Pump();Check(army.m_targetWarInfo==cheaper,"covered original redirects to another genuinely needed front");
  Setup();original.MALCGFIEDGL=new[]{"enemy","F"};original.CMHBAAEHCPF=new[]{20000,3000};Recycle();Pump();Check(army.m_targetWarInfo==original,"reversed battle sides use same handoff policy");
  Setup();int searches=UnityEngine.AI.NavMesh.Calls105;Recycle();for(int i=0;i<1000;i++)Sweep();Check(UnityEngine.AI.NavMesh.Calls105==searches,"retirement and waiting cleanup do not perform pathfinding");
  Pump();Check(army.m_targetWarInfo==original,"waiting does not suppress eventual route installation");
  Setup();var m=Map("missions")[army.Pointer];Call("ForgetBattle",original);Check(m.GetType().GetField("ResumeWar").GetValue(m)==null&&army.m_targetWarInfo==ending,"original ending does not interrupt live intermediate and removes recycled reference");
  Setup();Recycle();var iterator=((IEnumerable<string>)Call("RecoverCampaign",army,Map("campaignGoals")[army.Pointer])).GetEnumerator();
  while(iterator.MoveNext()){Sweep();Check(!army.Dismissed,"daily sweep interleaved with each handoff slice");}iterator.Dispose();
  Check(army.m_targetWarInfo==original,"slice-interleaved cleanup retains destination");
  Call("ResetWork");Call("ResetBattleState");Map("campaignGoals").Clear();
  Console.WriteLine($"PASS BattleEnd167 {count} native roster-clear / target-loss / cleanup / handoff regressions; callbacks simulated, live gameplay not claimed.");
 }
}
