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
  ReliefOwnership();NativeDefenseOwnership();
  Setup();Call("ResetWork");Call("ResetBattleState");Console.WriteLine($"PASS Orphan155 {count} exact native predicate and daily cleanup regressions; native callbacks simulated.");
 }
 static IDictionary Registry(string name)=>(IDictionary)typeof(StrategicSupport).GetField(name,F).GetValue(null);
 static object Track(string name,string type){
  army.m_targetWarInfo=null;var o=Activator.CreateInstance(typeof(StrategicSupport).GetNestedType(type,BindingFlags.NonPublic),true);
  foreach(var kv in new Dictionary<string,object>{{"Team",army},{"Id",army.m_id},{"Faction",army.m_belongPower},{"Target",army.m_assembleCity}})o.GetType().GetField(kv.Key).SetValue(o,kv.Value);
  Registry(name)[army.Pointer]=o;return o;
 }
 static void ReliefOwnership(){
  foreach(var pair in new[]{("coverOrders","CoverOrder"),("defenseOrders","DefenseOrder")}){
   Setup();Track(pair.Item1,pair.Item2);int soldiers=army.GetSoldierNum(false),food=army.GetFood();
   Check(Vanilla(),pair.Item1+" actual native orphan predicate reproduced with coordinate movement");
   for(int i=0;i<30;i++)Sweep();
   Check(!army.Dismissed&&army.GetSoldierNum(false)==soldiers&&army.GetFood()==food,pair.Item1+" thirty sweeps conserve moving reinforcement");
   army.StartCamp();Sweep();Check(!army.Dismissed,pair.Item1+" arrived defender remains owned while waiting for battle");
   Registry(pair.Item1).Remove(army.Pointer);Sweep();Check(army.Dismissed,pair.Item1+" removed mission is not an immortal exemption");
   Setup();var o=Track(pair.Item1,pair.Item2);o.GetType().GetField("Id").SetValue(o,army.m_id+1);Sweep();Check(army.Dismissed,pair.Item1+" recycled army identity rejected");
   Setup();Track(pair.Item1,pair.Item2);AKPDLMELHJO.GLCKKGJNMFO[army.m_assembleCity].AMPFPDCFKML.FCCCAEMCIEL="enemy";Sweep();Check(army.Dismissed,pair.Item1+" lost destination cannot retain stale exemption");
   Setup();Track(pair.Item1,pair.Item2);var overrideArmy=new Wo_DeployTeamCtrl{m_id=16601,m_belongPower="F"};JCCFMNEPIHL.NHMPIFHGAEK[overrideArmy.m_id]=overrideArmy;army.m_mergeTarget=overrideArmy;
   Check(Call("TrackedReliefPurpose",army)==null,pair.Item1+" newer explicit merge is not claimed by obsolete support owner");
  }
 }
 static void NativeDefenseOwnership(){
  typeof(Intercept90Tests).GetMethod("Setup",F).Invoke(null,null);
  army=(Wo_DeployTeamCtrl)typeof(Intercept90Tests).GetField("army",F).GetValue(null);
  var enemy=(Wo_DeployTeamCtrl)typeof(Intercept90Tests).GetField("enemy",F).GetValue(null);
  army.m_responseToPlayer=false;army.m_attackTarget=null;army.m_targetCity="";army.m_targetWarInfo=null;army.m_deployState=BCLMBKEEEMG.Camp;army.m_listMovePos.Clear();army.EFKKOGLBEDJ.Clear();
  Registry("campaignGoals").Remove(army.Pointer);
  Check((bool)Call("NativeDefensePending",army),"Tianshui: false response flag does not erase registered hostile defense intent");
  Call("AfterCampaignDay",army);
  Check(!Registry("campaignGoals").Contains(army.Pointer)&&!Registry("defenseOrders").Contains(army.Pointer),"native post-assembly camp not adopted into unrelated relief/return");
  Check(army.m_responseTeam==enemy&&!army.m_responseToPlayer&&army.m_deployState==BCLMBKEEEMG.Camp,"ownership check does not force flags, movement, premature departure or merge");
  // Native FCNNKGDJPKG assigns SetAttackTarget in its subsequent defense pass.
  army.SetAttackTarget(enemy,true);Check(army.m_attackTarget==enemy,"original native defense can issue pursuit after assembly gap");
  army.m_attackTarget=null;army.m_listMovePos.Clear();army.m_deployState=BCLMBKEEEMG.Camp;enemy.m_targetCity="";
  Check(!(bool)Call("NativeDefensePending",army),"ended threat releases native ownership");
  enemy.m_targetCity=army.m_assembleCity;JCCFMNEPIHL.NHMPIFHGAEK.Remove(enemy.m_id);
  Check(!(bool)Call("NativeDefensePending",army),"removed opponent reference cannot suppress ordinary recovery");
  JCCFMNEPIHL.NHMPIFHGAEK[enemy.m_id]=new Wo_DeployTeamCtrl{m_id=enemy.m_id};
  Check(!(bool)Call("NativeDefensePending",army),"same id different native object is not original opponent");
  JCCFMNEPIHL.NHMPIFHGAEK[enemy.m_id]=enemy;army.m_isPrivate=true;
  Check(!(bool)Call("NativeDefensePending",army),"private/direct player army remains outside automatic ownership");
  Call("ResetWork");Call("ResetBattleState");
 }

}
