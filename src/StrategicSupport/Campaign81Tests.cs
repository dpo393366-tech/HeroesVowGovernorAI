using System;
using System.Linq;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class Ci_CityCtrl:Native {public NavMeshObstacle m_navObstacle;public DPEPLODJFLG City;public DPEPLODJFLG m_cityObject=>City;public static implicit operator bool(Ci_CityCtrl c)=>c!=null;}
public static partial class JCCFMNEPIHL {public static Dictionary<string,Ci_CityCtrl> CCAGIJJGGCE=new();}
public sealed class MockMovementAgent:UnityEngine.AI.NavMeshAgent {}
public partial class Wo_DeployTeamCtrl {
 public MockMovementAgent COMPGLNOKBL=new();public int NativeRouteCommits;public bool RejectNativeRouteCommit;
 public bool SetDestination(Vector3 end,Vector3 offset){NativeRouteCommits++;if(RejectNativeRouteCommit||COMPGLNOKBL==null||m_listMovePos.Count==0||Vector3.Distance(m_listMovePos.Last(),end)>.0001f)return false;COMPGLNOKBL.enabled=true;return true;}

 public Vector3 NBJKIDFNAGC,m_tmpTargetPos;
 public string m_belongGroup="gov",m_tmpTargetCity,m_targetCamp;
 public Wo_VillageCtrl m_targetVillage;public Wo_PassCtrl m_targetPass;public Wo_DeployTeamCtrl m_attackTarget,m_mergeTarget;
 public int Wounds,CityMoves;public bool RejectCityMove;
 public bool MissingCampVisual;public void SetDeployState(BCLMBKEEEMG state){m_deployState=state;}
 public List<Vector3> EFKKOGLBEDJ=new();public bool NativeControl=true;public bool CanControl()=>NativeControl;
 public int GetWoundNum()=>Wounds;public void UpdateOneDay(){}public void EnterCity(DPEPLODJFLG c){}public void StartCamp(){if(!MissingCampVisual)m_deployState=BCLMBKEEEMG.Camp;typeof(StrategicSupport).GetMethod("AfterCampaignCamp",System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.NonPublic).Invoke(null,new object[]{this});}
 public void MoveToCity(Ci_CityCtrl c,bool enter,bool option){CityMoves++;if(RejectCityMove)return;m_targetCity=!enter&&c.City.AMPFPDCFKML.FCCCAEMCIEL==m_belongPower?"":c.City.GNBJMIDPNMF;m_isEnterCity=enter;m_deployState=BCLMBKEEEMG.Expedition;m_listMovePos.Add(c.City.BKBGONADDJA);}
}
public static class Campaign81Tests {
 static int checks;static DPEPLODJFLG home,target;static GCABJCKPBLL f;static Wo_DeployTeamCtrl t;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,a);
 static IDictionary Goals=>(IDictionary)typeof(StrategicSupport).GetField("campaignGoals",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
 static void Check(bool b,string s){checks++;if(!b)throw new Exception("R81: "+s);}
 static void Setup(){
  typeof(OffensiveTests).GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
  home=(DPEPLODJFLG)typeof(OffensiveTests).GetField("c",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
  target=(DPEPLODJFLG)typeof(OffensiveTests).GetField("target",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
  f=FDJBDOAONLG.FNILOFPFKJE["F"];home.Capacity=30;home.BKBGONADDJA=new(0);target.BKBGONADDJA=new(100);
  JCCFMNEPIHL.CCAGIJJGGCE.Clear();foreach(var c in AKPDLMELHJO.GLCKKGJNMFO.Values)JCCFMNEPIHL.CCAGIJJGGCE[c.GNBJMIDPNMF]=new(){City=c};
  t=new(){m_id=318,m_assembleCity=home.GNBJMIDPNMF,m_targetCity=target.GNBJMIDPNMF,m_belongPower="F",m_deployState=BCLMBKEEEMG.Camp,Position=new(50),Food=20000};
  t.m_dicDeployArmy["troops"]=new(){new(){CMHBAAEHCPF=10000}};JCCFMNEPIHL.NHMPIFHGAEK[318]=t;Call("Ready");Goals.Clear();Call("RememberCampaign",t);
 }
 static void Run(){if(Goals.Contains(t.Pointer))foreach(var step in (IEnumerable<string>)Call("RecoverCampaign",t,Goals[t.Pointer])){} }
 static void Revision182(){
  Setup();Call("ResetWork");target.Siege=true;t.m_deployState=BCLMBKEEEMG.Expedition;
  var w=new BKEDHFGELMK{OMPCBHNDCGN=target,MALCGFIEDGL=new[]{"third","enemy"}};
  var parent=new Wo_DeployTeamCtrl{m_id=470,m_belongPower="third",m_warInfo=w};
  JCCFMNEPIHL.NHMPIFHGAEK[470]=parent;
  t.m_isPrivate=true;Check(!(bool)Call("YieldForeignSiege",t),"private order protected");t.m_isPrivate=false;
  t.m_targetWarInfo=w;Check(!(bool)Call("YieldForeignSiege",t),"allied reinforcement mission preserved");t.m_targetWarInfo=null;
  w.MALCGFIEDGL[0]="F";Check(!(bool)Call("YieldForeignSiege",t),"own battle retains attack");
  w.MALCGFIEDGL[0]="third";Check((bool)Call("YieldForeignSiege",t)&&string.IsNullOrEmpty(t.m_targetCity)&&!t.Dismissed,"foreign battle after departure hands off physically");
  Setup();Call("ResetWork");t.m_targetCity="";t.Position=home.BKBGONADDJA;t.ReturnUnitsOnDismiss=true;
  var g=Goals[t.Pointer];void Set(string k,object v)=>g.GetType().GetField(k).SetValue(g,v);
  Set("Returning",true);Set("ReliefHandoff",true);Set("Goal",home.GNBJMIDPNMF);
  home.AMPFPDCFKML.CJOMACINGIP=0;NavMesh.Blocked=true;Run();NavMesh.Blocked=false;
  Check(t.Dismissed,"stranded relief at safe origin reclaimed once without a road");
  Setup();Call("ResetWork");g=Goals[t.Pointer];Set("Returning",true);Set("Ordered",true);Set("ExitWar",w);Set("ExitName",w.DJCAONNAOAG);Set("ExitPosition",t.Position);Set("ExitParent",470);Set("OrderedDay",(double)FDJBDOAONLG.PLOCBFJAEHB);
  Set("Goal",home.GNBJMIDPNMF);Set("OrderTarget",home.GNBJMIDPNMF);t.m_targetCity=home.GNBJMIDPNMF;t.m_isEnterCity=true;t.m_deployState=BCLMBKEEEMG.Expedition;
  parent.m_belongPower="F";w.MALCGFIEDGL[0]="F";
  var merge=typeof(StrategicSupport).GetNestedType("ArmyTransferScope",BindingFlags.NonPublic).GetMethod("BeginMergeTransfer",BindingFlags.NonPublic|BindingFlags.Static);
  t.m_isStarting=true;t.m_isEnterCity=false;t.m_targetCity="";
  Check(!(bool)Call("BeforeSplitReadmission",w,t),"protect original battle before model startup restores the return order");
  t.m_isPrivate=true;Check((bool)Call("BeforeSplitReadmission",w,t),"private order takes precedence");t.m_isPrivate=false;
  t.m_isStarting=false;t.m_targetCity=home.GNBJMIDPNMF;t.m_isEnterCity=true;
  t.m_targetWarInfo=w;Check((bool)Call("BeforeSplitReadmission",w,t),"explicit new reinforcement permitted");t.m_targetWarInfo=null;
  Check(!(bool)merge.Invoke(null,new object[]{t,parent,null}),"outbound child cannot immediately merge into its parent");
  Check(!(bool)Call("LeavingSplitFront",t,new BKEDHFGELMK()),"different battle unaffected");
  t.NativePlayerTeam=true;
  Check(!(bool)merge.Invoke(null,new object[]{t,parent,null}),"player faction automatic return is not a manual order");
  t.m_responseToPlayer=true;Check((bool)merge.Invoke(null,new object[]{t,parent,null}),"player response still takes priority");t.m_responseToPlayer=false;
  Set("OrderedDay",(double)FDJBDOAONLG.PLOCBFJAEHB-3);t.m_isEnterCity=false;t.m_targetCity="";t.m_mergeTarget=parent;
  Check(!(bool)Call("BeforeSplitReadmission",w,t),"cleared order plus automatic parent contact still protected after two days");
  t.m_warInfo=w;Check(!(bool)merge.Invoke(null,new object[]{t,parent,null}),"original battle assigned before native merge still protected");
  t.m_warInfo=null;t.m_mergeTarget=new(){m_id=471};Check((bool)Call("BeforeSplitReadmission",w,t),"different merge target wins");t.m_mergeTarget=null;
  t.Position=new(100);Set("Goal","previous");Set("Ordered",false);
  Check((bool)Call("LeavingSplitFront",t,w),"return ownership survives separation and re-partition");
  Check(!(bool)merge.Invoke(null,new object[]{t,parent,null}),"return detour cannot merge into its originating battle");
  Check(!(bool)Call("ExitRoadClear",new Vector3(20),new Vector3(0),new List<Vector3>{new(-20)}),"crossing the battle between two outside corners is rejected");
  Check(!(bool)Call("ExitRoadClear",new Vector3(0),new Vector3(0),new List<Vector3>{new(8),new(-8)}),"depart then reenter is rejected");
  Check((bool)Call("ExitRoadClear",new Vector3(0),new Vector3(0),new List<Vector3>{new(2),new(10),new(20)}),"one outbound crossing permitted");
  Set("Returning",false);Check(!(bool)Call("LeavingSplitFront",t,w),"replacement mission ends return protection");
  Call("ResetWork");Console.WriteLine("PASS r182 foreign siege handoff, own/allied orders, stranded home relief and split departure boundaries");
 }
 public static void RunAll(){
  Revision182();
  Setup();Run();Check(t.CityMoves==1&&t.m_targetCity==target.GNBJMIDPNMF&&!t.m_isEnterCity,"strong provisioned camp resumes actual goal through native movement");Check(t.Position.x==50&&!t.Dismissed,"no teleport or forced dismissal");
  Setup();f.FCMJCOGCDFK["gov"].HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Run();Check(t.m_isEnterCity&&t.m_targetCity==home.GNBJMIDPNMF,"StopWar returns instead of attacking");
  Setup();t.Combat=1;Run();Check(t.m_isEnterCity,"weak army returns");
  Setup();t.Morale=20;Run();Check(t.m_isEnterCity,"low morale returns");
  Setup();t.Wounds=6000;Run();Check(t.m_isEnterCity,"heavy wounded returns");
  Setup();t.Food=400;Run();Check(t.m_isEnterCity,"food sufficient only for return triggers retreat");
  Setup();target.AMPFPDCFKML.FCCCAEMCIEL="neutral-power";Run();Check(t.m_isEnterCity,"peace or changed owner does not declare war");
  Setup();target.AMPFPDCFKML.FCCCAEMCIEL="F";target.Capacity=20;Run();Check(t.m_isEnterCity,"captured target changes to friendly return");
  Setup();t.m_warInfo=new();Run();Check(t.CityMoves==0,"active battle untouched");
  Setup();t.m_targetWarInfo=new();Run();Check(t.CityMoves==0,"en route reinforcement order untouched");
  Setup();t.m_targetCamp="manual";Run();Check(t.CityMoves==0,"explicit camp order untouched");
  Setup();t.m_responseToPlayer=true;Run();Check(t.CityMoves==0,"player following army untouched");
  Setup();t.m_isPrivate=true;Run();Check(t.CityMoves==0,"private army untouched");
  Setup();t.m_targetCity="manual-new-goal";Run();Check(t.CityMoves==0,"user redirected army untouched");
  Setup();t.m_id++;Run();Check(t.CityMoves==0,"recycled native pointer untouched");
  Setup();NavMesh.Blocked=true;Run();Check(t.CityMoves==0&&!t.Dismissed,"unreachable route no teleport or destruction");
  Setup();t.Combat=1;home.Capacity=0;Run();Check(t.CityMoves==1&&!t.m_isEnterCity&&t.m_targetCity==""&&t.m_listMovePos.Count>0&&Vector3.Distance(t.m_listMovePos.Last(),home.BKBGONADDJA)<.1f,"native friendly staging clears city target but keeps path without overflowing garrison");
  Setup();t.Combat=1;home.Capacity=0;t.Position=home.BKBGONADDJA;t.ReturnUnitsOnDismiss=true;
  var returned=t.m_dicDeployArmy["troops"][0];Run();
  Check(t.CityMoves==0&&t.Dismissed&&!JCCFMNEPIHL.NHMPIFHGAEK.ContainsKey(t.m_id),"full friendly staging point uses native dismissal instead of camping forever");
  Check(home.AMPFPDCFKML.PBJLDMLAPFH.Count(x=>x.Pointer==returned.Pointer)==1&&returned.CMHBAAEHCPF==10000,"dismiss delegates troop return without deleting, duplicating or changing soldiers");
  foreach(string protectedCase in new[]{"manual","private","battle","reinforcement","hostile-city","distant","capacity-open"}){
   Setup();t.Combat=1;home.Capacity=0;t.Position=home.BKBGONADDJA;
   if(protectedCase=="manual")t.m_responseToPlayer=true;
   if(protectedCase=="private")t.m_isPrivate=true;
   if(protectedCase=="battle")t.m_warInfo=new();
   if(protectedCase=="reinforcement")t.m_targetWarInfo=new();
   if(protectedCase=="hostile-city")home.AMPFPDCFKML.FCCCAEMCIEL="enemy";
   if(protectedCase=="distant")t.Position=new(50);
   if(protectedCase=="capacity-open")home.Capacity=30;
   Run();Check(!t.Dismissed,"capacity fallback preserves "+protectedCase);
  }
  Setup();var steps=((IEnumerable<string>)Call("RecoverCampaign",t,Goals[t.Pointer])).GetEnumerator();t.Combat=1;steps.MoveNext();t.m_warInfo=new();while(steps.MoveNext()){}Check(t.CityMoves==0,"battle starting between scheduler slices cancels order");
  Setup();t.Combat=1;home.Capacity=11;var inbound=new Wo_DeployTeamCtrl{m_id=999,m_belongPower="F",m_targetCity=home.GNBJMIDPNMF};inbound.m_dicDeployArmy["x"]=new(){new(),new()};JCCFMNEPIHL.NHMPIFHGAEK[999]=inbound;Run();Check(!t.m_isEnterCity,"incoming armies reserve destination capacity");
  Setup();Run();t.m_deployState=BCLMBKEEEMG.Camp;t.m_listMovePos.Clear();t.Combat=1;Run();Check(t.m_isEnterCity,"new battle losses cause reevaluation");
  Setup();t.Combat=1;Run();Check((bool)Call("GuardCampaignEntry",t,home),"valid arrival allowed");home.Capacity=0;Check(!(bool)Call("GuardCampaignEntry",t,home)&&t.m_deployState==BCLMBKEEEMG.Camp,"capacity shrinking during travel delays entry without desertion");
  Setup();t.Combat=1;Run();home.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check(!(bool)Call("GuardCampaignEntry",t,home),"city captured during return blocks forced entry");
  Setup();t.RejectCityMove=true;Run();Run();t.RejectCityMove=false;Run();Check(t.m_isEnterCity,"repeated rejected advance falls back to return");
  Setup();Call("AfterCampaignDay",t);var queue=(WorkQueue)typeof(StrategicSupport).GetField("work",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);Check(queue.Count==1,"native daily callback enqueues camp reassessment");Call("AfterCampaignDay",t);Check(queue.Count==1,"same day callback does not duplicate work");queue.Pump(10000,500,(s,ms)=>{},e=>throw e);Check(t.CityMoves==1,"daily scheduled work actually reaches native movement");
  Setup();t.Combat=1;home.Capacity=0;Run();t.Position=home.BKBGONADDJA;t.StartCamp();home.Capacity=30;FDJBDOAONLG.PLOCBFJAEHB++;Call("AfterCampaignDay",t);queue.Pump(10000,500,(s,ms)=>{},e=>throw e);Check(t.m_isEnterCity,"staged army retries and enters after capacity opens");
  Setup();Call("AfterCampaignCamp",t);queue.Pump(10000,500,(s,ms)=>{},e=>throw e);Check(t.CityMoves==1&&t.NativeControl,"delegated player-controllable army resumes despite vanilla CanControl exclusion");
  Setup();var second=new Wo_DeployTeamCtrl{m_id=352,m_assembleCity=t.m_assembleCity,m_targetCity=t.m_targetCity,m_belongPower="F",m_deployState=BCLMBKEEEMG.Camp,Position=t.Position,Food=20000};second.m_dicDeployArmy["troops"]=new(){new(){CMHBAAEHCPF=10000}};JCCFMNEPIHL.NHMPIFHGAEK[352]=second;Call("AfterCampaignDay",t);Call("AfterCampaignDay",second);queue.Pump(10000,500,(s,ms)=>{},e=>throw e);Check(t.CityMoves==1&&second.CityMoves==1,"two armies stalled at same point are both reassessed independently");
  Console.WriteLine("R81 campaign checks: "+checks);
 }
}
