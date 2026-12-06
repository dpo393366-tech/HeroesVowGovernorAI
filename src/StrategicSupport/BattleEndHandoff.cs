using System;
public sealed partial class StrategicSupport {
 // Native Wo_DeployTeamCtrl.Update (RVA 30c2b69 on build 27134488) clears
 // targetWar when its first participant list is empty. Recycle empties that
 // list. Preserve intent BEFORE that transition, not by suppressing Dismiss.
 // This scan runs once per retired battle, never once per army/frame.
 static void HandoffRetiringBattle(BKEDHFGELMK ending){
  if(!enabled.Value||!battleSupport.Value)return;
  foreach(var m in missions.Values)if(Same(m.ResumeWar,ending)){m.ResumeWar=null;m.ResumeWarName=null;}
  foreach(var g in campaignGoals.Values){if(Same(g.ExitWar,ending))g.ExitWar=null;if(Same(g.ResumeWar,ending)){g.ResumeWar=null;g.ResumeWarName=null;}}
  foreach(var t in AttackTeams()){
   if(!t)continue;
   missions.TryGetValue(t.Pointer,out var m);
   bool tracked=m!=null&&m.Id==t.m_id&&m.Faction==t.m_belongPower&&Same(m.War,ending)&&m.Name==ending.DJCAONNAOAG;
   if(!Same(t.m_targetWarInfo,ending)&&!(tracked&&t.m_targetWarInfo==null))continue;
   if(!CanHandoffRelief(t,ending,out var f))continue;
   var preferred=tracked?m.ResumeWar:null;string preferredName=tracked?m.ResumeWarName:null;
   var goal=new CampaignGoal{Id=t.m_id,Faction=t.m_belongPower,Goal=t.m_assembleCity,
    Returning=true,CompletedOrder=true,CaptureHandoff=true,ReliefHandoff=true,
    ResumeWar=preferred,ResumeWarName=preferredName};
   campaignGoals[t.Pointer]=goal;missions.Remove(t.Pointer);
   // A defense/cover owner will perform its own arrival/return handoff.
   // New manual, city, pursuit and merge orders are excluded above.
   ReleaseInterceptionRegistry(t,"battle-ended");
   t.ClearTarget(false);t.m_tmpTargetCity="";t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.StartCamp();
   if(!t||t.m_id!=goal.Id||t.m_belongPower!=goal.Faction)continue; // StartCamp callbacks may dismiss depleted armies.
   work.Add("campaign:"+t.m_id,()=>SafePhases(RecoverCampaign(t,goal)).GetEnumerator());
   Note($"battle-end-handoff team={t.m_id} faction={f.GOFNAOOIJBI} ended={ending.DJCAONNAOAG} resume={preferredName} soldiers={t.GetSoldierNum(false)} savedMission={tracked} action=reassess-support-before-return");
  }
 }
 static bool CanHandoffRelief(Wo_DeployTeamCtrl t,BKEDHFGELMK ending,out GCABJCKPBLL f){
  f=null;
  if(!t||!t.gameObject.activeSelf||t.m_isPrivate||t.IncludePlayer()||t.IsPlayerTeam()||ManualProtected(t)
   ||t.m_warInfo!=null||t.m_isStarting||t.m_isEnterCity||!string.IsNullOrEmpty(t.m_targetCity)
   ||!string.IsNullOrEmpty(t.m_tmpTargetCity)||OtherCampaignOrder(t)
   ||(t.m_targetWarInfo!=null&&!Same(t.m_targetWarInfo,ending))||!InterceptorHasSoldiers(t)
   ||JointOperationOwned(t)||defenseOrders.ContainsKey(t.Pointer)||coverOrders.ContainsKey(t.Pointer)||fieldReliefOrders.ContainsKey(t.Pointer)
   ||!JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(t.m_id,out var registered)||!registered||registered.Pointer!=t.Pointer
   ||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(t.m_belongPower??"",out f)||!CampSupportPermission(t,f))return false;
  return true;
 }
}
