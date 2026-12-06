using System;using System.Collections;using System.Collections.Generic;using System.Reflection;using UnityEngine;using UnityEngine.AI;
namespace UnityEngine {public class Transform {public Vector3 position;public static implicit operator bool(Transform t)=>t!=null;}}
namespace UnityEngine.AI {public class NavMeshAgent {public bool enabled,isOnNavMesh;public int areaMask=-1;public Transform transform=new();public static implicit operator bool(NavMeshAgent a)=>a!=null;}}
public class Wo_DeployFollowCtrl:Native{
 public static List<Wo_DeployFollowCtrl>[] m_listFollowTeamPool;
 public NavMeshAgent COMPGLNOKBL=new();public GameObject gameObject=new();
 public static implicit operator bool(Wo_DeployFollowCtrl x)=>x!=null;
}
public static class Recovery168Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;static Wo_DeployTeamCtrl army,enemy;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static IDictionary Map(string n)=>(IDictionary)typeof(StrategicSupport).GetField(n,F).GetValue(null);
 static void Check(bool b,string why){checks++;if(!b)throw new Exception("Recovery168: "+why);}
 static void Setup(){
  typeof(Intercept90Tests).GetMethod("Setup",F).Invoke(null,null);
  army=(Wo_DeployTeamCtrl)typeof(Intercept90Tests).GetField("army",F).GetValue(null);
  enemy=(Wo_DeployTeamCtrl)typeof(Intercept90Tests).GetField("enemy",F).GetValue(null);
  army.gameObject.activeSelf=true;army.m_deployState=BCLMBKEEEMG.Expedition;army.m_attackTarget=enemy;
  army.m_listMovePos.Add(new(90));army.EFKKOGLBEDJ.Add(new(95));Map("campaignGoals").Remove(army.Pointer);
 }
 static void Sweep()=>Call("BeforeNativeOrphanCleanup");
 static void Pump()=>((WorkQueue)typeof(StrategicSupport).GetField("work",F).GetValue(null)).Pump(10000,10000,(a,b)=>{},e=>throw e);
 public static void Run(){
  Setup();int men=army.GetSoldierNum(false),food=army.GetFood();var at=army.Position;JCCFMNEPIHL.NHMPIFHGAEK.Remove(enemy.m_id);
  Call("RepairOrphanResponse",army);
  Check(army.m_listMovePos.Count==0&&army.EFKKOGLBEDJ.Count==0&&!army.m_responseToPlayer,"lost target clears BOTH obsolete path lists");
  for(int i=0;i<30;i++){Sweep();Check(!army.Dismissed,"queued handoff survives daily sweep "+i);}
  Check(men==army.GetSoldierNum(false)&&food==army.GetFood()&&at.x==army.Position.x,"handoff conserves men provisions and location");
  Pump();Check((!string.IsNullOrEmpty(army.m_targetCity)&&army.m_listMovePos.Count>0)||army.m_targetWarInfo!=null,"lost pursuit produces physical return or needed support");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK.Remove(enemy.m_id);Call("RepairOrphanResponse",army);
  army.m_listMovePos.Add(new(88));army.m_deployState=BCLMBKEEEMG.Camp; // already-running native iterator finishes after cancellation
  Sweep();Check(!army.Dismissed,"delayed native road cannot orphan a queued Camp handoff");
  Call("WatchCampaignMarch",army);FDJBDOAONLG.PLOCBFJAEHB+=10;Call("WatchCampaignMarch",army);Sweep();Pump();
  Check(!army.Dismissed&&(army.m_targetWarInfo!=null||!string.IsNullOrEmpty(army.m_targetCity)),"delayed cancelled native route is bounded and replaced with actual order");
  foreach(string kind in new[]{"city","war","private","new-army","merge","pass"}){
   Setup();JCCFMNEPIHL.NHMPIFHGAEK.Remove(enemy.m_id);
   if(kind=="city")army.m_targetCity="new-city";if(kind=="war")army.m_targetWarInfo=new();if(kind=="private")army.m_isPrivate=true;
   if(kind=="new-army")army.m_attackTarget=new(){m_id=999};if(kind=="merge")army.m_mergeTarget=new();if(kind=="pass")army.m_targetPass=new();
   Call("RepairOrphanResponse",army);Check(army.m_listMovePos.Count==1&&army.EFKKOGLBEDJ.Count==1,"new explicit/protected order preserved "+kind);
  }
  Setup();Call("RepairOrphanResponse",army);Check(army.m_responseToPlayer&&army.m_listMovePos.Count==1,"live registered pursuit untouched");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK.Remove(enemy.m_id);army.m_responseToPlayer=false;army.m_responseTeam=null;army.m_attackTarget=null;army.m_listMovePos.Clear();
  Call("RememberCampaign",army);Check(Map("campaignGoals").Contains(army.Pointer),"Xu Huang: lone waypoint does not exclude progress watcher");
  Call("WatchCampaignMarch",army);Sweep();Check(!army.Dismissed&&army.EFKKOGLBEDJ.Count==1,"pending native waypoint gets time to progress");
  FDJBDOAONLG.PLOCBFJAEHB+=10;Call("WatchCampaignMarch",army);Sweep();Check(!army.Dismissed&&army.EFKKOGLBEDJ.Count==0,"stationary targetless waypoint transitions to owned recovery");
  Pump();Check((!string.IsNullOrEmpty(army.m_targetCity)&&army.m_listMovePos.Count>0)||army.m_targetWarInfo!=null,"stalled army gets actual onward order");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK.Remove(enemy.m_id);army.m_responseToPlayer=false;army.m_responseTeam=null;army.m_attackTarget=null;Call("RememberCampaign",army);Call("WatchCampaignMarch",army);
  FDJBDOAONLG.PLOCBFJAEHB+=10;army.Position=new(60);Call("WatchCampaignMarch",army);Check(army.m_listMovePos.Count==1,"healthy movement preserves native path");
  Interior();Placement();Call("ResetWork");Console.WriteLine($"PASS Recovery168 {checks} stale-target, waypoint, interior reserve and nav-placement checks; native calls simulated.");
 }
 static void Interior(){
  typeof(OffensiveTests).GetMethod("Setup",F).Invoke(null,null);
  var c=(DPEPLODJFLG)typeof(OffensiveTests).GetField("c",F).GetValue(null);var f=(GCABJCKPBLL)typeof(OffensiveTests).GetField("f",F).GetValue(null);
  var n=(DPEPLODJFLG)typeof(OffensiveTests).GetField("target",F).GetValue(null);n.AMPFPDCFKML.FCCCAEMCIEL=f.GOFNAOOIJBI;c.AMPFPDCFKML.BBDPNDGIEFN="resident-mayor";
  Check((bool)Call("SafeInterior",c,f),"known friendly adjacency and established city is safe interior");
  Check((double)Call("Retention",c,f)==.10&&(double)Call("SupportRetention",c,f)==.10&&(int)Call("HomeUnitFloor",c,f)==1,"attack support generation and departure use same 10 percent / one unit policy");
  Check((double)Call("EmergencyFraction",c,f,new List<Wo_DeployTeamCtrl>(),99d)==.10,"emergency support uses same interior floor");
  n.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check(!(bool)Call("SafeInterior",c,f)&&(int)Call("HomeUnitFloor",c,f)==2,"border retains configured unit floor");
  n.AMPFPDCFKML.FCCCAEMCIEL=f.GOFNAOOIJBI;var foe=new Wo_DeployTeamCtrl{m_id=16890,m_belongPower="enemy",m_targetCity=c.GNBJMIDPNMF};JCCFMNEPIHL.NHMPIFHGAEK[foe.m_id]=foe;
  Check(!(bool)Call("SafeInterior",c,f),"approaching enemy overrides friendly adjacency");JCCFMNEPIHL.NHMPIFHGAEK.Remove(foe.m_id);
  c.AMPFPDCFKML.BBDPNDGIEFN=FDJBDOAONLG.NAOOFCELAOB;Check(!(bool)Call("SafeInterior",c,f),"personal mayor city keeps existing reserve policy");
  c.PPDFGFECLKN.Clear();Check(!(bool)Call("SafeInterior",c,f),"missing map adjacency does not assume safety");
 }
 static void Placement(){
  NavMesh.Blocked=false;var a=new NavMeshAgent{enabled=true};a.transform.position=new(999);
  object[] args={a,new Vector3(10),null};Check((bool)Call("PrepareWorldAgent",args)&&!a.enabled&&a.transform.position.x==10,"valid intended placement applied before native agent enable");
  NavMesh.Blocked=true;args=new object[]{a,new Vector3(900),null};Check(!(bool)Call("PrepareWorldAgent",args)&&a.transform.position.x==10,"no nearby navigable surface leaves original placement behavior untouched");NavMesh.Blocked=false;
 }
}
