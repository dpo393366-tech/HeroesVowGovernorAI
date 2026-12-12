using System;using System.Collections.Generic;
public sealed partial class StrategicSupport {
 struct CaptureSnapshot {
  public bool ObserveOnly;public int Id;public string Faction;public IntPtr Response;public Wo_PassCtrl Pass;public Wo_VillageCtrl Village;
 }
 // No polling, world scan or route search in the suppression callback. Only an
 // ownership transition is queued into the existing sliced campaign scheduler.
 static void BeforeCaptureProgress(Wo_DeployTeamCtrl __instance,out CaptureSnapshot __state){
  __state=default;var t=__instance;
  try {
   if(!t||(t.m_deployState!=BCLMBKEEEMG.PassSuppress&&t.m_deployState!=BCLMBKEEEMG.VillageSuppress)||!Ready())return;
   JournalFront(t);
   bool observeOnly=!CaptureArmyEligible(t);
   if(observeOnly&&!journalFront.ContainsKey(t.Pointer))return;
   var pass=t.m_targetPass;var village=t.m_targetVillage;
   if(pass!=null&&pass.m_belongPower!=t.m_belongPower)__state=new(){ObserveOnly=observeOnly,Id=t.m_id,Faction=t.m_belongPower,Response=t.m_responseTeam?.Pointer??IntPtr.Zero,Pass=pass};
   else if(village?.m_village!=null&&village.m_village.FCCCAEMCIEL!=t.m_belongPower)__state=new(){ObserveOnly=observeOnly,Id=t.m_id,Faction=t.m_belongPower,Response=t.m_responseTeam?.Pointer??IntPtr.Zero,Village=village};
  }catch(Exception e){Error(e);}
 }
 static bool CaptureArmyEligible(Wo_DeployTeamCtrl t)=>t&&t.gameObject.activeSelf&&!t.m_isPrivate&&!t.IncludePlayer()&&!ManualProtected(t)
  &&!t.m_isStarting&&t.m_warInfo==null&&InterceptorHasSoldiers(t)
  &&JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(t.m_id,out var registered)&&registered&&registered.Pointer==t.Pointer
  &&!JointOperationOwned(t)&&!defenseOrders.ContainsKey(t.Pointer)&&!coverOrders.ContainsKey(t.Pointer)
  &&!(missions.TryGetValue(t.Pointer,out var mission)&&ValidMission(mission));
 static void AfterCaptureProgress(Wo_DeployTeamCtrl __instance,CaptureSnapshot __state){
  try {
   var t=__instance;var s=__state;
   if(s.Faction==null||!t||t.m_id!=s.Id||t.m_belongPower!=s.Faction||!Ready())return;
   bool captured=s.Pass!=null?s.Pass.m_belongPower==s.Faction:s.Village?.m_village?.FCCCAEMCIEL==s.Faction;
   if(!captured)return;
   JournalCaptured(t);
   if(s.ObserveOnly||!CaptureArmyEligible(t))return;
   // Native already resumed a real battle, city, camp, merge or attack order:
   // keep that destination; a completed intermediate gate is not a new mission.
   bool friendlyReturn=t.m_isEnterCity&&!string.IsNullOrEmpty(t.m_targetCity)
    &&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity,out var returnCity)&&returnCity?.AMPFPDCFKML?.FCCCAEMCIEL==s.Faction;
   bool oldIntercept=t.m_attackTarget&&s.Response!=IntPtr.Zero&&t.m_attackTarget.Pointer==s.Response;
   if(t.m_targetWarInfo!=null||(t.m_isEnterCity&&!friendlyReturn)||(!string.IsNullOrEmpty(t.m_targetCity)&&!friendlyReturn)
    ||(!string.IsNullOrEmpty(t.m_tmpTargetCity)&&(!friendlyReturn||t.m_tmpTargetCity!=t.m_targetCity))
    ||!string.IsNullOrEmpty(t.m_targetCamp)||t.m_mergeTarget||(t.m_attackTarget&&!oldIntercept))return;
   if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(s.Faction,out var f)||!CampSupportPermission(t,f))return;
   var nextPass=t.m_targetPass;var nextVillage=t.m_targetVillage;
   if(nextPass!=null&&nextPass.m_belongPower==s.Faction)nextPass=null;
   if(nextVillage?.m_village?.FCCCAEMCIEL==s.Faction)nextVillage=null;
   var goal=new CampaignGoal{Id=t.m_id,Faction=s.Faction,Goal=t.m_assembleCity,CompletedOrder=true,CaptureHandoff=true,ResumeCity=friendlyReturn?t.m_targetCity:null,ResumePass=nextPass,ResumeVillage=nextVillage};
   campaignGoals[t.Pointer]=goal;
   ReleaseInterceptionRegistry(t,"capture-complete");
   t.ClearTarget(false);t.m_tmpTargetCity="";t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();t.SetDeployState(BCLMBKEEEMG.Camp);t.StartCamp();
   work.Add("campaign:"+t.m_id,()=>SafePhases(RecoverCampaign(t,goal)).GetEnumerator());
   Note($"capture-handoff-queued team={t.m_id} faction={s.Faction} kind={(s.Pass!=null?"pass":"village")} captured={s.Pass?.m_id??s.Village?.m_id} soldiers={t.GetSoldierNum(false)} action=needed-battle-before-next-objective-or-return");
  }catch(Exception e){Error(e);}
 }
 // Remove obsolete interceptor membership as well as its flags. FCNNKGDJPKG
 // iterates GFIDIHDJKHJ and dismisses missing response targets regardless of
 // m_responseToPlayer. Leaving membership behind destroys valid later orders.
 static void ReleaseInterceptionRegistry(Wo_DeployTeamCtrl t,string reason){
  if(!t||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(t.m_belongPower??"",out var f)||f==null)return;
  int removed=RemoveInterceptionMember(f.GFIDIHDJKHJ,t)+RemoveInterceptionMember(f.LOKCAJFAAAI,t);
  var old=t.m_responseTeam;t.m_responseToPlayer=false;t.m_responseTeam=null;t.m_responseTeamAI=null;
  if(old&&t.m_attackTarget&&t.m_attackTarget.Pointer==old.Pointer)t.m_attackTarget=null;
  standoffs.Remove(t.Pointer);
  if(removed>0)Note($"intercept-owner-released team={t.m_id} reason={reason} removed={removed} currentWar={t.m_targetWarInfo!=null} troopsPreserved=true");
 }
 static int RemoveInterceptionMember(Il2CppSystem.Collections.Generic.List<Wo_DeployTeamCtrl> list,Wo_DeployTeamCtrl t){
  int removed=0;if(list==null)return 0;
  for(int i=list.Count-1;i>=0;i--)if(list[i]&&list[i].Pointer==t.Pointer){list.RemoveAt(i);removed++;}
  return removed;
 }
 static bool CommittedSupportOrder(Wo_DeployTeamCtrl t){
  if(!t||!t.gameObject.activeSelf||t.m_isPrivate||t.IncludePlayer()||ManualProtected(t)||t.m_warInfo!=null||t.m_isEnterCity||!InterceptorHasSoldiers(t))return false;
  if(missions.TryGetValue(t.Pointer,out var m)&&ValidMission(m)&&WarSide(m.War,t.m_belongPower)>=0
   &&Soldiers(m.War,0,IsDirect(m.War))>0&&Soldiers(m.War,1,IsDirect(m.War))>0)return true;
  if(defenseOrders.TryGetValue(t.Pointer,out var d)&&SameDefense(d))return true;
  if(coverOrders.TryGetValue(t.Pointer,out var c)&&ValidCover(c))return true;
  return campaignGoals.TryGetValue(t.Pointer,out var g)&&g.Id==t.m_id&&g.Faction==t.m_belongPower&&(g.CaptureHandoff||g.ReliefHandoff)&&SameCamp(t,g);
 }
}
