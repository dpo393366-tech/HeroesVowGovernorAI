using System;using System.Collections;using System.Collections.Generic;using System.Reflection;using UnityEngine;
public partial class Wo_DeployTeamCtrl {
 public int PassMoves,VillageMoves;
 public void MoveToPass(Wo_PassCtrl p,bool option){PassMoves++;ClearTarget(false);m_targetPass=p;m_deployState=BCLMBKEEEMG.Expedition;m_listMovePos.Add(new(80));}
 public void MoveToVillage(Wo_VillageCtrl p,bool option){VillageMoves++;ClearTarget(false);m_targetVillage=p;m_deployState=BCLMBKEEEMG.Expedition;m_listMovePos.Add(new(80));}
 public void UpdateSuppressProgress(ref Il2CppSystem.Collections.Generic.List<Wo_VillageCtrl> v,ref Il2CppSystem.Collections.Generic.List<Wo_PassCtrl> p){}
}
public static class CaptureHandoff154Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int count;static Wo_DeployTeamCtrl army;static BKEDHFGELMK war;static GCABJCKPBLL faction;
 static object Call(string name,params object[] a)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,a);
 static object Field(Type t,string name)=>t.GetField(name,F).GetValue(null);
 static void Check(bool b,string why){count++;if(!b)throw new Exception("Capture154: "+why);}
 static void Setup(){
  typeof(Camp89Tests).GetMethod("Setup",F).Invoke(null,null);army=(Wo_DeployTeamCtrl)Field(typeof(Camp89Tests),"army");war=(BKEDHFGELMK)Field(typeof(Camp89Tests),"war");faction=FDJBDOAONLG.FNILOFPFKJE[army.m_belongPower];
  army.gameObject.activeSelf=true;army.ClearTarget(false);army.m_tmpTargetCity="";army.m_deployState=BCLMBKEEEMG.PassSuppress;army.m_targetPass=new(){m_id="gate",m_belongPower="enemy"};
  army.m_listHero.Add(new(){GNBJMIDPNMF="capturer"});faction.GFIDIHDJKHJ.Add(army);faction.LOKCAJFAAAI.Add(army);
 }
 static object Begin(){object[] a={army,null};Call("BeforeCaptureProgress",a);return a[1];}
 static void Finish(object state)=>Call("AfterCaptureProgress",army,state);
 static void Pump()=>((WorkQueue)Field(typeof(StrategicSupport),"work")).Pump(10000,10000,(a,b)=>{},e=>throw e);
 static object BeginNative(){object[] a={faction,new Il2CppSystem.Collections.Generic.List<Wo_DeployTeamCtrl>(),null};Call("BeforeNativeInterception",a);return a[2];}
 static void NativeCleanup(){for(int i=faction.GFIDIHDJKHJ.Count-1;i>=0;i--){var t=faction.GFIDIHDJKHJ[i];if(t.m_warInfo==null&&t.m_responseTeam==null){if((bool)Call("RecordDismissal",t))t.Dismiss(false,false);faction.GFIDIHDJKHJ.RemoveAt(i);}}}
 public static void Run(){
  Setup();var pass=army.m_targetPass;pass.m_name=new(){Text="무관"};StrategicSupport.ClearActivity();
  Begin();var state=Begin();
  var lines=StrategicSupport.ActivityView(0,1);
  Check(lines.Length==1&&lines[0][0].Contains("관문 압제")&&lines[0][1].Contains("무관")&&lines[0][2]=="red","repeated pass progress logged once, even without departure");
  int soldiers=army.GetSoldierNum(false),food=army.GetFood();var pos=army.GetPosition();pass.m_belongPower=army.m_belongPower;army.m_targetPass=null;Finish(state);
  Check(StrategicSupport.ActivityView(0,1).Length==2&&StrategicSupport.ActivityView(0,1)[0][0].Contains("관문 점령"),"ownership transition recorded once");
  Check(army.m_deployState==BCLMBKEEEMG.Camp&&faction.GFIDIHDJKHJ.Count==0&&faction.LOKCAJFAAAI.Count==0,"captured gate transfers ownership and detaches stale interception before cleanup");
  Pump();Check(army.m_targetWarInfo==war&&army.m_listMovePos.Count>0&&army.COMPGLNOKBL.enabled,"capture -> needed battle -> committed native route, no immediate disband");
  Check(army.GetSoldierNum(false)==soldiers&&army.GetFood()==food&&army.GetPosition().x==pos.x&&!army.Dismissed,"troops food and position conserved");
  // Simulate native re-registration followed by exact missing-response cleanup.
  faction.GFIDIHDJKHJ.Add(army);faction.GFIDIHDJKHJ.Add(army);faction.LOKCAJFAAAI.Add(army);var native=BeginNative();NativeCleanup();Call("AfterNativeInterception",native);
  Check(!army.Dismissed&&army.m_targetWarInfo==war&&faction.GFIDIHDJKHJ.Count==0,"valid reinforcement survives native orphan cleanup, including duplicate membership");
  Check((bool)Call("RecordDismissal",army),"ordinary dismissal outside interception remains native");
  Setup();state=Begin();Finish(state);Pump();Check(army.m_targetWarInfo==null&&army.m_targetPass!=null,"unfinished hostile gate is not interrupted");
  Setup();native=BeginNative();NativeCleanup();Call("AfterNativeInterception",native);Check(!army.Dismissed&&army.m_targetPass!=null&&army.m_deployState==BCLMBKEEEMG.PassSuppress,"native cleanup cannot delete an ongoing gate capture before handoff");
  Setup();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;var next=new Wo_VillageCtrl{m_id="next",m_village=new(){FCCCAEMCIEL="enemy"}};army.m_targetPass=null;army.m_targetVillage=next;war.CMHBAAEHCPF=new[]{50000,1000};Finish(state);Pump();
  Check(army.m_targetVillage==next&&army.VillageMoves==1&&army.m_targetWarInfo==null&&!army.Dismissed,"no support need resumes native next suppression exactly once");
  Setup();army.m_targetPass=null;army.m_targetVillage=new(){m_id="village",m_village=new(){FCCCAEMCIEL="enemy"}};army.m_deployState=BCLMBKEEEMG.VillageSuppress;state=Begin();army.m_targetVillage.m_village.FCCCAEMCIEL=army.m_belongPower;Finish(state);Pump();Check(army.m_targetWarInfo==war,"village completion uses same needed battle handoff");
  foreach(string kind in new[]{"private","player-battle","new-war","new-city","new-camp","recycled","dead","foreign-owner"}){
   Setup();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;
   if(kind=="private")army.m_isPrivate=true;if(kind=="player-battle")army.m_warInfo=war;if(kind=="new-war")army.m_targetWarInfo=war;
   if(kind=="new-city")army.m_targetCity="new-order";if(kind=="new-camp")army.m_targetCamp="camp";if(kind=="recycled")army.m_id++;
   if(kind=="dead")foreach(var group in army.m_dicDeployArmy.Values)foreach(var u in group)u.CMHBAAEHCPF=0;
   if(kind=="foreign-owner")army.m_targetPass.m_belongPower="neutral";
   Finish(state);Check(army.m_deployState==BCLMBKEEEMG.PassSuppress,"completion never steals protected or invalid order: "+kind);
  }
  Setup();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;Finish(state);army.m_targetCity="new-user-order";Pump();Check(army.m_targetWarInfo==null,"new order between scheduler slices cancels handoff");
  Setup();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;Finish(state);war.CMHBAAEHCPF=new[]{0,20000};Pump();Check(army.m_targetWarInfo==null,"finished friendly battle is not reinforced");
  Setup();army.m_responseToPlayer=true;army.m_responseTeam=null;Call("RepairOrphanResponse",army);Check(faction.GFIDIHDJKHJ.Count==0&&faction.LOKCAJFAAAI.Count==0&&!army.m_responseToPlayer&&army.m_targetPass!=null,"orphan repair detaches lists while retaining uncompleted capture");
  Setup();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;Finish(state);Pump();war.CMHBAAEHCPF=new[]{0,20000};faction.GFIDIHDJKHJ.Add(army);native=BeginNative();Check(faction.GFIDIHDJKHJ.Count==1,"ended battle does not gain support cleanup exemption");Call("AfterNativeInterception",native);
  Setup();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;army.m_targetPass=null;army.m_targetCity=army.m_assembleCity;army.m_isEnterCity=true;Finish(state);Pump();Check(army.m_targetWarInfo==war&&!army.m_isEnterCity,"needed battle precedes automatic friendly-city return after capture");
  Setup();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;army.m_targetPass=null;army.m_targetCity=army.m_assembleCity;army.m_isEnterCity=true;war.CMHBAAEHCPF=new[]{50000,1000};Finish(state);Pump();Check(army.m_targetWarInfo==null&&army.m_isEnterCity&&!army.Dismissed,"no support need retains real return travel");
  Setup();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;army.Morale=20;Finish(state);Pump();Check(army.m_targetWarInfo==null&&army.m_isEnterCity,"low morale is never forced into follow-up battle");
  Setup();army.m_isPrivate=true;var privateState=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;Finish(privateState);Check(army.m_deployState==BCLMBKEEEMG.PassSuppress,"private capture not enrolled in handoff");
  Setup();FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL=army.m_belongPower;var key=Call("ManualKey",army.m_belongPower,"team",army.m_id.ToString());Call("QueueWrite",key,-1);StrategicSupport.ClearActivity();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;Finish(state);Check(army.m_deployState==BCLMBKEEEMG.PassSuppress,"explicit player order never enrolled");Check(StrategicSupport.ActivityView(0,1).Length==2,"report capture without handing manual army to AI");Call("QueueWrite",key,0);Call("ResetManualOrders");
  Setup();state=Begin();army.m_targetPass.m_belongPower=army.m_belongPower;army.MissingCampVisual=true;Finish(state);Pump();Check(army.m_targetWarInfo==war,"missing camp visual cannot prevent capture support handoff");
  Setup();StrategicSupport.ClearActivity();army.m_targetPass=null;army.m_warInfo=war;army.m_deployState=BCLMBKEEEMG.Battle;
  Call("JournalFront",army);Call("JournalFront",army);
  Check(StrategicSupport.ActivityView(0,1).Length==1&&StrategicSupport.ActivityView(0,1)[0][0].Contains("교전"),"battle observed once even when loaded in progress");
  Call("ResetWork");Call("ResetBattleState");Console.WriteLine($"PASS Capture154 {count} captured-objective handoff and native early-dismissal regressions; native callbacks simulated.");
 }
}
