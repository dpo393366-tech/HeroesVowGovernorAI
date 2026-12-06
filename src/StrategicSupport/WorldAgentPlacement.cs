using UnityEngine;
using UnityEngine.AI;
public sealed partial class StrategicSupport {
 // Native SetPosition enables the pooled agent BEFORE Warp. Enabling at its
 // old pooled position can fail even when the requested placement is valid.
 // Prepare only this explicit placement, never repath or move armies per frame.
 // The road planner accepts endpoints up to 5 units away. Native assembly
 // enables and warps at the city itself. Check the tighter placement radius
 // immediately before creating a team, even when yesterday's road was valid.
 static bool SupportPlacementReady(DPEPLODJFLG city,BKEDHFGELMK war){
  var at=city.BKBGONADDJA;
  if(NavMesh.SamplePosition(at,out var hit,.75f,NavMesh.AllAreas)&&Vector3.Distance(hit.position,at)<=.75f)return true;
  if(Gate("placement-wait:"+city.GNBJMIDPNMF,10))Note($"support-placement-wait source={city.GNBJMIDPNMF} war={war.DJCAONNAOAG} position={at} reason=no-local-navmesh");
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
