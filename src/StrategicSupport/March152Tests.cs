using System;using System.Reflection;using UnityEngine;using UnityEngine.AI;
namespace UnityEngine.AI {public class NavMeshObstacle {public bool enabled;public static implicit operator bool(NavMeshObstacle x)=>x!=null;}}
public partial class Wo_DeployTeamCtrl {
 public static bool NDFIABLMDEC;public int NativeMarchRetries;public Vector3 RetryDestination;
 public void ApproachTarget(Vector3 p,bool force){NativeMarchRetries++;RetryDestination=p;}
 public class BFINAJBEEJE:Native {public int __1__state;public Wo_DeployTeamCtrl __4__this;public bool MoveNext()=>false;}
}
public static class March152Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int count;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static void Check(bool b,string why){count++;if(!b)throw new Exception("March152: "+why);}
 static (Wo_DeployTeamCtrl,BFIN,NavMeshObstacle,object) Begin(){
  Wo_DeployTeamCtrl.NDFIABLMDEC=false;StrategicSupport.CheckNativeRouteLifecycle();
  JCCFMNEPIHL.CCAGIJJGGCE.Clear();var obstacle=new NavMeshObstacle{enabled=false};JCCFMNEPIHL.CCAGIJJGGCE["city"]=new(){m_navObstacle=obstacle};NavMesh.AreaCost=7;
  GameObject.WorldVisible=true;var t=new Wo_DeployTeamCtrl{m_id=152,NativeControl=true};t.gameObject.SetActive(true);var r=new BFIN{__4__this=t};
  object[] args={r,null};Call("BeforeNativeMarchStep",args);var state=args[1];Check(state!=null,"native control path captures lease before mutation");
  Wo_DeployTeamCtrl.NDFIABLMDEC=true;obstacle.enabled=true;NavMesh.AreaCost=25;r.__1__state=2;
  return(t,r,obstacle,state);
 }
 // Alias shim keeps fixture setup readable without changing production types.
 class BFIN:Wo_DeployTeamCtrl.BFINAJBEEJE {}
 public static void Run(){
  var (t,r,o,s)=Begin();Call("AfterNativeMarchStep",r,true,null,s);Check(Wo_DeployTeamCtrl.NDFIABLMDEC&&o.enabled,"normal yielded coroutine retains lock");
  Call("BeforeNativeMarchRecycle",new Wo_DeployTeamCtrl{m_id=153});Check(Wo_DeployTeamCtrl.NDFIABLMDEC,"unrelated recycled army cannot release owner lock");
  Call("BeforeNativeMarchRecycle",t);Check(!Wo_DeployTeamCtrl.NDFIABLMDEC&&!o.enabled&&NavMesh.AreaCost==7,"owner recycling restores original obstacle and path cost");
  (t,r,o,s)=Begin();var fault=new Exception("native test fault");Check(ReferenceEquals(Call("AfterNativeMarchStep",r,false,fault,s),fault)&&!Wo_DeployTeamCtrl.NDFIABLMDEC&&!o.enabled,"exception cleanup preserves original exception");
  (t,r,o,s)=Begin();Call("AfterNativeMarchStep",r,false,null,s);Check(!Wo_DeployTeamCtrl.NDFIABLMDEC,"native caught error returning false cannot strand lock");
  (t,r,o,s)=Begin();t.gameObject.SetActive(false);StrategicSupport.CheckNativeRouteLifecycle();Check(!Wo_DeployTeamCtrl.NDFIABLMDEC&&!o.enabled,"inactive coroutine owner cleaned without time-based lock guessing");
  (t,r,o,s)=Begin();GameObject.WorldVisible=false;StrategicSupport.CheckNativeRouteLifecycle();Check(!Wo_DeployTeamCtrl.NDFIABLMDEC&&!o.enabled,"hidden world parent also cancels coroutine and releases its lease");GameObject.WorldVisible=true;
  (t,r,o,s)=Begin();Wo_DeployTeamCtrl.NDFIABLMDEC=false;o.enabled=false;NavMesh.AreaCost=1;Call("AfterNativeMarchStep",r,false,null,s);Check(NavMesh.AreaCost==1,"normal native completion is untouched");
  Wo_DeployTeamCtrl.NDFIABLMDEC=true;object[] args={new BFIN{__4__this=t},null};Call("BeforeNativeMarchStep",args);Check(args[1]==null,"unknown existing owner never stolen");Wo_DeployTeamCtrl.NDFIABLMDEC=false;
  typeof(Camp117Tests).GetMethod("Setup",F).Invoke(null,new object[]{2});
  t=(Wo_DeployTeamCtrl)typeof(Camp117Tests).GetField("t",F).GetValue(null);t.m_deployState=BCLMBKEEEMG.Expedition;t.m_targetCity="near117";
  Call("WatchCampaignMarch",t);FDJBDOAONLG.PLOCBFJAEHB+=4;Wo_DeployTeamCtrl.NDFIABLMDEC=true;Call("WatchCampaignMarch",t);
  Check(t.m_targetCity=="near117"&&t.NativeMarchRetries==0&&t.m_deployState==BCLMBKEEEMG.Expedition,"pending native path does not trigger cancellation or duplicate retry");
  Wo_DeployTeamCtrl.NDFIABLMDEC=false;Call("WatchCampaignMarch",t);Check(t.NativeMarchRetries==1&&t.m_targetCity=="near117","released path retries same objective");
  Call("ResetWork");Console.WriteLine($"PASS March152 {count} native path lease, recycling, exceptions and non-destructive watchdog checks; native lifecycle mocked, live verification pending.");
 }
}
