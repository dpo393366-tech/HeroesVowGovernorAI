using System;using System.Collections;using System.Collections.Generic;using System.Reflection;
public partial class Wo_DeployTeamCtrl {public bool NativePlayerTeam;public bool IsPlayerTeam()=>NativePlayerTeam;}
public static class Orphan155Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int count;static Wo_DeployTeamCtrl army;static BKEDHFGELMK war;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,args);
 static void Check(bool value,string why){count++;if(!value)throw new Exception("Orphan155: "+why);}
 static void Setup(){
  typeof(Camp89Tests).GetMethod("Setup",F).Invoke(null,null);
  army=(Wo_DeployTeamCtrl)typeof(Camp89Tests).GetField("army",F).GetValue(null);
  war=(BKEDHFGELMK)typeof(Camp89Tests).GetField("war",F).GetValue(null);
  army.gameObject.activeSelf=true;army.ClearTarget(false);army.m_responseTeam=null;army.m_responseToPlayer=false;
  army.m_deployState=BCLMBKEEEMG.Expedition;army.m_targetWarInfo=war;
  army.m_listHero.Add(new(){GNBJMIDPNMF="support-leader"});army.m_listMovePos.Add(new(60));
 }
 static bool Vanilla()=>!army.IsPlayerTeam()&&army.m_id>=100&&!army.m_responseToPlayer&&army.m_warInfo==null&&army.m_bma==null&&army.m_targetCity==""
  &&(!army.m_responseTeam||army.m_responseTeam.m_warInfo!=null||army.m_responseTeam.m_listHero.Count==0);
 static void Sweep()=>Call("BeforeNativeOrphanCleanup");
 public static void Run(){
  Setup();Check(Vanilla(),"recorded empty-city battle reinforcement satisfies exact native dismissal branch");
  int food=army.GetFood(),men=army.GetSoldierNum(false);var pos=army.GetPosition();Sweep();
  Check(!army.Dismissed&&army.m_targetWarInfo==war,"battle destination recognized without a runtime mission registry (save/load)");
  Check(army.GetFood()==food&&army.GetSoldierNum(false)==men&&army.GetPosition().x==pos.x&&!army.m_responseToPlayer&&army.m_targetCity=="","no fake city, response flag, soldier or position mutation");
  for(int i=0;i<30;i++)Sweep();Check(!army.Dismissed,"thirty daily sweeps preserve same valid support order");
  Setup();army.m_targetWarInfo=null;army.m_targetPass=new(){m_id="Hulao",m_belongPower="enemy"};army.m_deployState=BCLMBKEEEMG.PassSuppress;
  Check(Vanilla(),"recorded capture state also satisfies old native branch");Sweep();Check(!army.Dismissed&&army.m_targetPass!=null,"ongoing pass capture survives daily sweep");
  Setup();army.m_targetWarInfo=null;army.m_targetVillage=new(){m_id="village",m_village=new()};Sweep();Check(!army.Dismissed,"village order survives");
  Setup();war.CMHBAAEHCPF=new[]{0,20000};Sweep();Check(army.Dismissed,"ended battle is not a permanent exemption");
  Setup();army.m_targetWarInfo=new(){MALCGFIEDGL=new[]{"F","enemy"},CMHBAAEHCPF=new[]{10000,10000}};Sweep();Check(army.Dismissed,"unregistered stale battle is not preserved");
  Setup();army.m_targetWarInfo=null;army.m_listMovePos.Clear();Sweep();Check(army.Dismissed,"true orphan still uses native disband");
  Setup();foreach(var g in army.m_dicDeployArmy.Values)foreach(var u in g)u.CMHBAAEHCPF=0;Sweep();Check(army.Dismissed,"empty army not protected by a destination");
  foreach(var kind in new[]{"player","low-id","response","battle","bandit","city","null-city","valid-response"}){
   Setup();army.m_targetWarInfo=null;
   if(kind=="player")army.NativePlayerTeam=true;if(kind=="low-id")army.m_id=99;
   if(kind=="response")army.m_responseToPlayer=true;if(kind=="battle")army.m_warInfo=war;
   if(kind=="bandit")army.m_bma=new();if(kind=="city")army.m_targetCity="some-city";if(kind=="null-city")army.m_targetCity=null;
   if(kind=="valid-response"){army.m_responseTeam=new();army.m_responseTeam.m_listHero.Add(new());}
   Check(!Vanilla(),"native exclusion baseline "+kind);Sweep();Check(!army.Dismissed,"native exclusion unchanged "+kind);
  }
  Setup();var orphan=new Wo_DeployTeamCtrl{m_id=99001,m_targetCity="",m_belongPower="F"};JCCFMNEPIHL.NHMPIFHGAEK[orphan.m_id]=orphan;
  var second=new Wo_DeployTeamCtrl{m_id=99002,m_targetCity="",m_belongPower="F"};JCCFMNEPIHL.NHMPIFHGAEK[second.m_id]=second;
  Sweep();Check(!army.Dismissed&&orphan.Dismissed&&!second.Dismissed,"valid first entry does not starve real cleanup; native one dismissal limit retained");
  typeof(CaptureHandoff154Tests).GetMethod("Setup",F).Invoke(null,null);
  army=(Wo_DeployTeamCtrl)typeof(CaptureHandoff154Tests).GetField("army",F).GetValue(null);
  var before=typeof(CaptureHandoff154Tests).GetMethod("Begin",F).Invoke(null,null);
  army.m_targetPass.m_belongPower=army.m_belongPower;
  typeof(CaptureHandoff154Tests).GetMethod("Finish",F).Invoke(null,new[]{before});Sweep();
  Check(!army.Dismissed,"daily orphan sweep between capture completion and queued handoff preserves army");
  typeof(CaptureHandoff154Tests).GetMethod("Pump",F).Invoke(null,null);Sweep();
  Check(!army.Dismissed&&army.m_targetWarInfo!=null,"capture -> handoff -> battle support survives actual second cleanup path");
  Setup();Call("ResetWork");Call("ResetBattleState");Console.WriteLine($"PASS Orphan155 {count} exact native predicate and daily cleanup regressions; native callbacks simulated.");
 }
}
