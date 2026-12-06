using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AI;
using MarchRoutine=Wo_DeployTeamCtrl.BFINAJBEEJE;

public sealed partial class StrategicSupport {
 // The native iterator owns a global path lock across two frame yields. Its
 // GameObject can be recycled between those yields, bypassing native cleanup.
 // Restore only a lease we actually observed acquiring; never clear somebody
 // else's lock based merely on elapsed wall-clock time or a stationary army.
 sealed class NativeRouteLease {
  public IntPtr Routine;public Wo_DeployTeamCtrl Team;public int Id;
  public bool Started;public float AreaCost;public List<(NavMeshObstacle Obstacle,bool Enabled)> Obstacles=new();
 }
 static NativeRouteLease nativeRouteLease;
 static long marchGeneration;
 void HookNativeMarchLifecycle(Harmony h){
  HarmonyMethod H(string n)=>new HarmonyMethod(typeof(StrategicSupport),n);
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"FinishMove"),prefix:H(nameof(BeforeChangedCityArrival)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployFollowCtrl),"GetOne"),prefix:H(nameof(BeforeSupportFollower)),finalizer:H(nameof(AfterSupportFollower)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"SetPosition"),prefix:H(nameof(BeforeWorldTeamPosition)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"SetDestination"),prefix:H(nameof(BeforeWorldTeamDestination)));
  h.Patch(AccessTools.Method(typeof(MarchRoutine),"MoveNext"),prefix:H(nameof(BeforeNativeMarchStep)),finalizer:H(nameof(AfterNativeMarchStep)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"Recycle"),prefix:H(nameof(BeforeNativeMarchRecycle)));
 }
 static void BeforeNativeMarchStep(MarchRoutine __instance,out NativeRouteLease __state){
  __state=null;
  try{
   var r=__instance;var t=r.__4__this;
   if(nativeRouteLease!=null&&nativeRouteLease.Routine==r.Pointer){__state=nativeRouteLease;return;}
   if(r.__1__state==0&&Wo_DeployTeamCtrl.NDFIABLMDEC&&t&&missions.TryGetValue(t.Pointer,out var pending)&&pending.Id==t.m_id&&pending.MarchAtDeploy.HasValue&&Same(t.m_targetWarInfo,pending.War))pending.PendingRoutine=r.Pointer;
   if((r.__1__state!=0&&r.__1__state!=1)||Wo_DeployTeamCtrl.NDFIABLMDEC||!t||!t.CanControl())return;
   var s=new NativeRouteLease{Routine=r.Pointer,Team=t,Id=t.m_id,AreaCost=NavMesh.GetAreaCost(5)};
   if(JCCFMNEPIHL.CCAGIJJGGCE!=null)foreach(var c in JCCFMNEPIHL.CCAGIJJGGCE.Values){var obstacle=c?c.m_navObstacle:null;if(obstacle)s.Obstacles.Add((obstacle,obstacle.enabled));}
   // Set before native code: Recycle can be called synchronously by a hook.
   nativeRouteLease=__state=s;marchGeneration++;
  }catch(Exception e){Error(e);}
 }
 static Exception AfterNativeMarchStep(MarchRoutine __instance,bool __result,Exception __exception,NativeRouteLease __state){
  try{
   if(__state==null&&__result&&__exception==null&&__instance.__1__state==1&&Wo_DeployTeamCtrl.NDFIABLMDEC){
    var unit=__instance.__4__this;
    if(unit&&missions.TryGetValue(unit.Pointer,out var pending)&&pending.Id==unit.m_id&&pending.MarchAtDeploy.HasValue&&pending.PendingRoutine!=IntPtr.Zero&&pending.PendingRoutine==__instance.Pointer&&Same(unit.m_targetWarInfo,pending.War))pending.QueuedAtDeploy=true;
   }
   if(__state==null||!ReferenceEquals(nativeRouteLease,__state))return __exception;
   if(!Wo_DeployTeamCtrl.NDFIABLMDEC){nativeRouteLease=null;return __exception;}
   if(!__state.Started&&__result&&__exception==null&&__instance.__1__state==2){
    __state.Started=true;
    if(missions.TryGetValue(__state.Team.Pointer,out var m)&&m.Id==__state.Id&&m.MarchAtDeploy.HasValue){
     int changed=0;foreach(var entry in __state.Obstacles)if(entry.Obstacle&&entry.Obstacle.enabled!=entry.Enabled)changed++;
     Note($"support-native-march team={m.Id} war={m.Name} changedCityObstacles={changed} observed={__state.Obstacles.Count}");
    }
   }
   if(__exception!=null||!__result)ReleaseNativeRouteLease(__state,__exception!=null?"iterator-exception":"iterator-ended-with-lock");
  }catch(Exception e){Error(e);}
  return __exception;
 }
 static void BeforeNativeMarchRecycle(Wo_DeployTeamCtrl __instance){
  try{var s=nativeRouteLease;if(s!=null&&s.Team?.Pointer==__instance.Pointer)ReleaseNativeRouteLease(s,"owner-recycled");}catch(Exception e){Error(e);}
 }
 public static void CheckNativeRouteLifecycle(){
  var s=nativeRouteLease;if(s==null)return;
  try{
   if(!Wo_DeployTeamCtrl.NDFIABLMDEC){nativeRouteLease=null;return;}
   if(!s.Team||s.Team.m_id!=s.Id||!s.Team.gameObject.activeInHierarchy)ReleaseNativeRouteLease(s,"owner-inactive-or-reused");
  }catch(Exception e){Error(e);}
 }
 static void ReleaseNativeRouteLease(NativeRouteLease s,string reason){
  if(!ReferenceEquals(nativeRouteLease,s))return;
  // Unity's obstacle updates settle on the next frame, as in native cleanup.
  // Keep the original costs/obstacle state, rather than granting global passage.
  foreach(var entry in s.Obstacles)if(entry.Obstacle&&entry.Obstacle.enabled!=entry.Enabled)entry.Obstacle.enabled=entry.Enabled;
  NavMesh.SetAreaCost(5,s.AreaCost);Wo_DeployTeamCtrl.NDFIABLMDEC=false;nativeRouteLease=null;
  Note($"native-march-lock-released team={s.Id} reason={reason} restoredObstacles={s.Obstacles.Count} originalAreaCost={s.AreaCost} originalOrderPreserved=true");
 }
 static bool RetryNativeMarch(Wo_DeployTeamCtrl t,Vector3 destination,string reason){
  if(!t||t.m_isStarting||t.m_warInfo!=null||t.m_targetWarInfo!=null||ManualProtected(t)||t.m_isPrivate||t.IncludePlayer()||t.m_responseToPlayer||Wo_DeployTeamCtrl.NDFIABLMDEC)return false;
  // No goal mutation / Camp transition / duplicated army generation. Native
  // pathing retains forest, territory and obstacle rules and its own failure.
  if(!Gate("native-march-retry:"+t.m_id,3))return false;
  t.ApproachTarget(destination,true);
  Note($"native-march-retry team={t.m_id} reason={reason} targetCity={t.m_targetCity} targetArmy={t.m_attackTarget?.m_id} entry={t.m_isEnterCity} orderPreserved=true");
  return true;
 }
}
