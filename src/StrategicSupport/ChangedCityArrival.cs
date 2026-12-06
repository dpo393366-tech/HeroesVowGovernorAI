using System;using UnityEngine;
public sealed partial class StrategicSupport {
 // Only autonomous hostile city orders. Battle missions carry a war target,
 // and a treaty by itself never converts a siege into an allied mission.
 static bool YieldForeignSiege(Wo_DeployTeamCtrl t){
  if(!t||string.IsNullOrEmpty(t.m_targetCity)||t.m_isEnterCity||t.m_warInfo!=null||t.m_targetWarInfo!=null||
     (t.m_deployState!=BCLMBKEEEMG.Expedition&&t.m_deployState!=BCLMBKEEEMG.Assemble)||
     !AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity,out var city)||city?.AMPFPDCFKML==null||!city.NPKOEOFGNCK()||
     !Ready()||!enabled.Value||!offensive.Value||t.IsPlayerTeam()||OtherCampaignOrder(t)||missions.ContainsKey(t.Pointer)||
     fieldReliefOrders.ContainsKey(t.Pointer)||huntOrders.ContainsKey(t.Pointer)||capacityOrders.ContainsKey(t.Pointer)||
     !CampaignControlled(t,out var f)||!War(f,city.AMPFPDCFKML.FCCCAEMCIEL))return false;
  BKEDHFGELMK siege=null;
  foreach(var member in AttackTeams()){
   var w=member.m_warInfo;if(w?.OMPCBHNDCGN?.Pointer!=city.Pointer||w.MALCGFIEDGL?.Length!=2)continue;
   if(WarSide(w,t.m_belongPower)>=0)return false;
   if(WarSide(w,city.AMPFPDCFKML.FCCCAEMCIEL)>=0&&CorridorWarAlive(w))siege=w;
  }
  if(siege==null)return false;
  int id=t.m_id;string destination=t.m_targetCity;bool assembling=t.m_deployState==BCLMBKEEEMG.Assemble;
  if(assembling&&(t.m_listAssemblyCtrl?.Count??0)>0)return false;
  attackOrders.Remove(t.Pointer);
  if(assembling)DismissSupport(t);
  else{
   var goal=new CampaignGoal{Id=id,Faction=t.m_belongPower,Goal=t.m_assembleCity,Returning=true,CompletedOrder=true,ReliefHandoff=true,CaptureHandoff=true};
   campaignGoals[t.Pointer]=goal;ReleaseInterceptionRegistry(t,"foreign-siege");
   t.ClearTarget(false);t.m_targetCity="";t.m_tmpTargetCity="";t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.StartCamp();
   if(t&&t.m_id==id&&t.m_belongPower==goal.Faction)work.Add("campaign:"+id,()=>SafePhases(RecoverCampaign(t,goal)).GetEnumerator());
  }
  Note($"foreign-siege-handoff team={id} city={destination} war={siege.DJCAONNAOAG} assembly={assembling}");return true;
 }
 static bool BeforeChangedCityArrival(Wo_DeployTeamCtrl __instance){
  try {
   var t=__instance;if(YieldForeignSiege(t))return false;
   if(!Ready()||!battleSupport.Value||!t||t.m_isPrivate||t.IncludePlayer()||t.IsPlayerTeam()||ManualProtected(t)
     ||t.m_deployState!=BCLMBKEEEMG.Expedition||t.m_isStarting||t.m_responseToPlayer||t.m_isEnterCity||t.m_warInfo!=null||t.m_targetWarInfo!=null
     ||OtherCampaignOrder(t)||JointOperationOwned(t)||defenseOrders.ContainsKey(t.Pointer)||coverOrders.ContainsKey(t.Pointer)
     ||!campaignGoals.TryGetValue(t.Pointer,out var previous)||previous.Id!=t.m_id||previous.Faction!=t.m_belongPower
     ||(previous.Goal!=t.m_targetCity&&previous.OrderTarget!=t.m_targetCity)
     ||!InterceptorHasSoldiers(t)||!CampaignControlled(t,out var f)
     ||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity??"",out var target)||target?.AMPFPDCFKML==null
     ||AttackableOwner(f,target.AMPFPDCFKML.FCCCAEMCIEL)||target.NPKOEOFGNCK()
     ||Vector3.Distance(t.GetPosition(),target.BKBGONADDJA)>2)return true;
   // A city ownership/diplomacy change made the offensive obsolete. Native
   // FinishMove dismisses AI on this branch after StartCamp, before our queued
   // recovery can run. Transfer intent at arrival, before that destructive tail.
   // Do not interfere with actual city entry, battle joining or hostile attack.
   foreach(var member in AttackTeams())if(member.m_warInfo!=null&&member.m_warInfo.OMPCBHNDCGN?.Pointer==target.Pointer)return true;
   string destination=target.GNBJMIDPNMF;
   var goal=new CampaignGoal{Id=t.m_id,Faction=t.m_belongPower,Goal=t.m_assembleCity,Returning=true,CompletedOrder=true,ReliefHandoff=true};
   campaignGoals[t.Pointer]=goal;ReleaseInterceptionRegistry(t,"city-no-longer-hostile");
   t.ClearTarget(false);t.m_tmpTargetCity="";t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.StartCamp();
   if(t&&t.m_id==goal.Id&&t.m_belongPower==goal.Faction)work.Add("campaign:"+t.m_id,()=>SafePhases(RecoverCampaign(t,goal)).GetEnumerator());
   Note($"city-arrival-handoff team={goal.Id} city={destination} reason=target-no-longer-hostile action=reassess-support-or-physical-return diplomacyUnchanged=true");return false;
  }catch(Exception e){Error(e);return true;}
 }
}
