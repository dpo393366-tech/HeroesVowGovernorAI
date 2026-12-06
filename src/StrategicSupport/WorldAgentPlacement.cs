using UnityEngine;
using UnityEngine.AI;
public sealed partial class StrategicSupport {
 // Native GetOne activates index zero before assigning the new position.
 // Its two model pools are selected inside the native call. Prime only the
 // inactive heads during an identified support deployment. Restore unused heads.
 sealed class FollowerPlacement {
  public Wo_DeployFollowCtrl Follower;public Vector3 Previous;public FollowerPlacement Next;
 }
 static void BeforeSupportFollower(Wo_DeployTeamCtrl __0,out FollowerPlacement __state){
  __state=null;
  try{
   var t=__0;
   if(!t||enabled?.Value!=true||!missions.TryGetValue(t.Pointer,out var m)||!m.MarchAtDeploy.HasValue||!ValidMission(m)||ManualProtected(t)||t.m_isPrivate||t.IncludePlayer()||t.m_responseToPlayer)return;
   var pools=Wo_DeployFollowCtrl.m_listFollowTeamPool;if(pools==null)return;
   var at=t.GetPosition();
   for(int i=0;i<System.Math.Min(2,pools.Length);i++){
    var pool=pools[i];if(pool==null||pool.Count==0)continue;
    var follower=pool[0];if(!follower||follower.gameObject.activeSelf)continue;
    var agent=follower.COMPGLNOKBL;
    if(!agent||!agent.enabled||!agent.transform||!NavMesh.SamplePosition(at,out var hit,.75f,agent.areaMask)||Vector3.Distance(hit.position,at)>.75f)continue;
    __state=new(){Follower=follower,Previous=agent.transform.position,Next=__state};
    agent.transform.position=hit.position;
   }
  }catch(System.Exception e){Error(e);}
 }
 static System.Exception AfterSupportFollower(FollowerPlacement __state,System.Exception __exception){
  try{
   for(var p=__state;p!=null;p=p.Next){
    var model=p.Follower;if(!model||model.gameObject.activeSelf)continue;
    var agent=model.COMPGLNOKBL;if(agent&&agent.transform)agent.transform.position=p.Previous;
   }
  }catch(System.Exception e){Error(e);}
  return __exception;
 }
 // Native SetPosition enables the pooled agent BEFORE Warp. Enabling at its
 // old pooled position can fail even when the requested placement is valid.
 // Prepare only this explicit placement, never repath or move armies per frame.
 // The road planner accepts endpoints up to 5 units away. Native assembly
 // enables and warps at the city itself. Check the tighter placement radius
 // immediately before creating a team, even when yesterday's road was valid.
 static bool SupportPlacementReady(DPEPLODJFLG city,BKEDHFGELMK war){
  var at=city.BKBGONADDJA;
  if(NavMesh.SamplePosition(at,out var hit,.75f,NavMesh.AllAreas)&&Vector3.Distance(hit.position,at)<=.75f)return true;
  if(Gate("placement-wait:"+city.GNBJMIDPNMF,10))Note($"support-placement-wait source={city.GNBJMIDPNMF} war={war?.DJCAONNAOAG} position={at} reason=no-local-navmesh");
  return false;
 }
 static bool PrepareWorldAgent(NavMeshAgent agent,Vector3 requested,out Vector3 placed){
  placed=requested;
  if(!agent||!agent.transform)return false;
  if(!NavMesh.SamplePosition(requested,out var hit,.75f,agent.areaMask))return false;
  if(Vector3.Distance(hit.position,requested)>.75f)return false;
  agent.enabled=false;agent.transform.position=placed=hit.position;
  return true;
 }
 static void BeforeWorldTeamPosition(Wo_DeployTeamCtrl __instance,ref Vector3 __0){
  if(!enabled.Value||!__instance)return;
  if(PrepareWorldAgent(__instance.COMPGLNOKBL,__0,out var point))__0=point;
 }
 static void BeforeWorldTeamDestination(Wo_DeployTeamCtrl __instance){
  if(!enabled.Value||!__instance)return;
  var agent=__instance.COMPGLNOKBL;
  if(agent&&!agent.isOnNavMesh)PrepareWorldAgent(agent,__instance.GetPosition(),out _);
 }
}
