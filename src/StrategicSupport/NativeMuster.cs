using System;using System.Linq;using System.Collections.Generic;using UnityEngine;
public sealed partial class StrategicSupport {
 static bool MusterStarted(Wo_DeployTeamCtrl t)=>t.m_startAssembleDay>0||(t.m_listAssemblyCtrl?.Count??0)>0;
 // Native OnEnable/GBCLBBLAIOB sets m_isStarting before yielding a frame.
 // Our pending hosts are deliberately inactive during cooperative approval;
 // that coroutine cannot clear the flag until reactivation. It does not mean
 // soldiers have departed. Preserve the flag; native startup owns clearing it.
 static bool CanNativeMuster(Wo_DeployTeamCtrl t)=>t&&t.m_deployState==BCLMBKEEEMG.Assemble&&!MusterStarted(t)&&t.m_warInfo==null&&t.m_targetWarInfo==null;
 static string MusterState(Wo_DeployTeamCtrl t)=>t?$"team:{t.m_id},state:{t.m_deployState},starting:{t.m_isStarting},started:{t.m_startAssembleDay},children:{t.m_listAssemblyCtrl?.Count??0},battle:{t.m_warInfo!=null},targetBattle:{t.m_targetWarInfo!=null}":"missing-team";
 static void PrepareNativeMuster(Wo_DeployTeamCtrl t,DPEPLODJFLG stage){
  // This is the vanilla rally host, not troops teleported from a donor. Native
  // StartDeploy creates Wo_AssembleCtrl children from each hero's home city.
  // Only native child completion may promote the host out of Assemble.
  t.m_isInstantTeam=false;t.m_assembleCity=stage.GNBJMIDPNMF;t.m_assembleDay=0;t.m_startAssembleDay=0;
  t.SetPosition(stage.BKBGONADDJA);t.m_tmpTargetPos=stage.BKBGONADDJA;
  t.m_listMovePos.Clear();t.EFKKOGLBEDJ.Clear();
 }
 static void CancelPendingMuster(Wo_DeployTeamCtrl t,string source){
  // Before native LeaveCity the nominated units are still at their origin.
  // Native Dismiss must not return those nominations to the staging city.
  if(t.m_deployState==BCLMBKEEEMG.Assemble&&!MusterStarted(t)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(source,out var city)){
   t.m_assembleCity=source;t.SetPosition(city.BKBGONADDJA);
  }
 }
 const string JointHuntPrefix="local.heroesvow.governor/native-hunt/v1/";
 static IntPtr jointHuntRestoreWorld;
 static void SaveJointHunt(JointHunt g){
  if(EONGLFEHIGF.EANNGHPLPOJ==null)return;
  foreach(var o in g.Members){o.JournalKey=JointHuntPrefix+string.Join("/",new[]{g.Faction,g.TargetId.ToString(),g.Staging.GNBJMIDPNMF,o.Source,o.Governor??"",o.Id.ToString(),((long)Math.Ceiling(g.Until*1000)).ToString(),o.Team.m_listHero[0].GNBJMIDPNMF,g.Target.m_listHero?.Count>0?g.Target.m_listHero[0].GNBJMIDPNMF:""}.Select(Uri.EscapeDataString));QueueWrite(o.JournalKey,1);}
 }
 static void DeleteJointHuntSave(HuntOrder o){if(!string.IsNullOrEmpty(o.JournalKey)&&EONGLFEHIGF.EANNGHPLPOJ!=null)EONGLFEHIGF.EANNGHPLPOJ.Remove(o.JournalKey);}
 static void RestoreJointHunts(){
  if(AKPDLMELHJO.GLCKKGJNMFO==null||EONGLFEHIGF.EANNGHPLPOJ==null||jointHuntRestoreWorld==AKPDLMELHJO.GLCKKGJNMFO.Pointer)return;
  jointHuntRestoreWorld=AKPDLMELHJO.GLCKKGJNMFO.Pointer;
  var keys=new List<string>();foreach(var e in EONGLFEHIGF.EANNGHPLPOJ)if(e.Value==1&&e.Key.StartsWith(JointHuntPrefix,StringComparison.Ordinal))keys.Add(e.Key);
  foreach(var key in keys)try{
   var a=key.Substring(JointHuntPrefix.Length).Split('/').Select(Uri.UnescapeDataString).ToArray();
   if(a.Length!=9||!int.TryParse(a[1],out int targetId)||!int.TryParse(a[5],out int id)||!long.TryParse(a[6],out long until)
    ||!JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(targetId,out var target)||!Raider(target)
    ||!JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(id,out var t)||!t||t.m_belongPower!=a[0]||t.m_assembleCity!=a[2]
    ||t.m_listHero==null||!t.m_listHero.ToArray().Any(h=>h?.GNBJMIDPNMF==a[7])
    ||a[8].Length>0&&(target.m_listHero==null||!target.m_listHero.ToArray().Any(h=>h?.GNBJMIDPNMF==a[8]))
    ||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(a[2],out var stage)){EONGLFEHIGF.EANNGHPLPOJ.Remove(key);continue;}
   if(huntOrders.ContainsKey(t.Pointer))continue;
   string group=MusterKey(a[0],target);if(!jointHunts.TryGetValue(group,out var g)){g=new(){Key=group,Faction=a[0],World=jointHuntRestoreWorld,Target=target,TargetId=targetId,Staging=stage,Approved=true,NativeMuster=true,Started=FDJBDOAONLG.PLOCBFJAEHB,Until=until/1000d};jointHunts[group]=g;}
   var o=new HuntOrder{Team=t,Target=target,Id=id,TargetId=targetId,Faction=a[0],Source=a[3],Governor=a[4],RallyCity=a[2],Started=g.Started,ProgressDay=g.Started,Position=t.GetPosition(),Joint=g,JournalKey=key,NativeMuster=true};g.Members.Add(o);huntOrders[t.Pointer]=o;
  }catch(Exception e){Note("native-hunt-restore-skipped "+e.GetType().Name);}
 }
}
