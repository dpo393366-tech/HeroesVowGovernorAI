using System;using System.Reflection;using System.Collections;using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;
public static class Offense141Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;static Wo_DeployTeamCtrl army;static DPEPLODJFLG home,target;static GCABJCKPBLL faction;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static T Field<T>(Type type,string n)=>(T)type.GetField(n,F).GetValue(null);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Offense141: "+why);}
 static void Drain(string n,params object[] a){int steps=0;foreach(var phase in (IEnumerable<string>)Call(n,a))if(++steps>30000)throw new Exception("unbounded iterator "+n);}
 static void Setup(){
  typeof(Campaign81Tests).GetMethod("Setup",F).Invoke(null,null);army=Field<Wo_DeployTeamCtrl>(typeof(Campaign81Tests),"t");home=Field<DPEPLODJFLG>(typeof(Campaign81Tests),"home");target=Field<DPEPLODJFLG>(typeof(Campaign81Tests),"target");faction=FDJBDOAONLG.FNILOFPFKJE["F"];
  Call("ResetWork");Call("ResetDefense");Call("ResetManualOrders");Call("ResetOffense");NavMesh.Blocked=false;JGPEBEJLCDM.RegionAt=null;JGPEBEJLCDM.Region=target;
  army.m_deployState=BCLMBKEEEMG.Expedition;army.m_listMovePos.Clear();army.m_listMovePos.Add(target.BKBGONADDJA);army.Combat=100000;target.Power=0;target.AMPFPDCFKML.PBJLDMLAPFH.Clear();target.PPDFGFECLKN.Clear();
 }
 static Wo_DeployTeamCtrl Enemy(int id,int combat,int men,string owner="enemy"){
  var t=new Wo_DeployTeamCtrl{m_id=id,m_belongPower=owner,m_deployState=BCLMBKEEEMG.Camp,Combat=combat,Position=target.BKBGONADDJA};t.m_dicDeployArmy["commander"]=new(){new(){CMHBAAEHCPF=men}};JCCFMNEPIHL.NHMPIFHGAEK[id]=t;return t;
 }
 static (int,long) Strength()=>(ValueTuple<int,long>)Call("AttackStrength",target,new List<Wo_DeployTeamCtrl>(JCCFMNEPIHL.NHMPIFHGAEK.Values));
 public static void Run(){
  foreach(var sample in new[]{(1166704,1216562,true),(100000,104000,true),(100000,125000,true),(100000,140000,true),(70000,100000,true),(60000,100000,true),(50000,100000,true),(50005,100010,true),(49999,100000,false),(40000,100000,false)}){
   Setup();army.Combat=sample.Item1;army.m_dicDeployArmy["troops"][0].CMHBAAEHCPF=20000;Enemy(15300,sample.Item2,20000);
   Drain("CheckAttackMarch",army,army.m_id,target.GNBJMIDPNMF);
   Check((army.m_deployState==BCLMBKEEEMG.Expedition)==sample.Item3,"committed march 50% boundary and observed live values "+sample);
   Check(!army.Dismissed,"power check never instantly dismisses "+sample);
  }
  Setup();Enemy(14100,1000,200000);JCCFMNEPIHL.NHMPIFHGAEK.Remove(army.m_id);home.Generated=()=>home.Last.Combat=10000000;
  Check((bool)Call("TryAttack",home,target,faction,"gov")&&home.Last!=null&&!home.Last.Dismissed,"sufficient actual combat power permits elite army despite lower headcount");
  Setup();var defender=Enemy(14101,200000,140000);var s=Strength();Check(s.Item1==270000&&s.Item2==140000,"empty native city power still counts local camp defender without targetCity");
  JCCFMNEPIHL.NHMPIFHGAEK[14102]=defender;s=Strength();Check(s.Item1==270000&&s.Item2==140000,"same field pointer cannot be counted twice");
  target.AMPFPDCFKML.PBJLDMLAPFH.Add(defender.m_dicDeployArmy["commander"][0]);s=Strength();Check(s.Item2==140000,"roster references to deployed soldiers excluded from home census");
  Setup();target.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CMHBAAEHCPF=15000});s=Strength();Check(s.Item2==15000&&s.Item1>1350,"no commander expedition power does not erase defending garrison");
  Setup();defender=Enemy(14103,200000,140000);JGPEBEJLCDM.RegionAt=p=>home;s=Strength();Check(s.Item1==1350&&s.Item2==0,"remote unrelated army excluded");defender.m_targetCity=target.GNBJMIDPNMF;s=Strength();Check(s.Item2==140000,"explicit incoming enemy support counted outside target region");
  Setup();defender=Enemy(14104,100000,50000);defender.m_deployState=BCLMBKEEEMG.Assemble;s=Strength();Check(s.Item2==0,"assembly references do not duplicate city troops");
  Setup();defender=Enemy(14105,240000,140000);Drain("CheckAttackMarch",army,army.m_id,target.GNBJMIDPNMF);Check(army.m_deployState==BCLMBKEEEMG.Camp&&!army.Dismissed,"weaker autonomous march stops for physical recovery, not dismissal");
  var goal=Field<IDictionary>(typeof(StrategicSupport),"campaignGoals")[army.Pointer];Check((bool)goal.GetType().GetField("Returning").GetValue(goal),"return commitment prevents next-day attack oscillation");
  int men=army.GetSoldierNum(false),food=army.Food;var position=army.Position;
  var queue=Field<WorkQueue>(typeof(StrategicSupport),"work");queue.Pump(10000,500,(p,ms)=>{},e=>throw e);Check(army.GetSoldierNum(false)==men&&army.Food==food&&army.Position.x==position.x&&!army.Dismissed,"return preserves soldiers food and physical position");
  Setup();Enemy(14106,1000,200000);army.Combat=1000000;Drain("CheckAttackMarch",army,army.m_id,target.GNBJMIDPNMF);Check(army.m_deployState==BCLMBKEEEMG.Expedition,"headcount alone does not reverse an approved elite attack");
  foreach(int protectedKind in new[]{0,1,2,3,4}){
   Setup();Enemy(14107,200000,140000);if(protectedKind==0)army.m_isPrivate=true;if(protectedKind==1)army.m_targetWarInfo=new();if(protectedKind==2)army.m_warInfo=new();if(protectedKind==3)army.m_isEnterCity=true;if(protectedKind==4)army.m_attackTarget=new();
   Drain("CheckAttackMarch",army,army.m_id,target.GNBJMIDPNMF);Check(army.m_listMovePos.Count==1&&!army.Dismissed,"private/support/combat/return/explicit army order untouched "+protectedKind);
  }
  Setup();Enemy(14108,150000,20000);var friend=Enemy(14109,100000,15000,"F");friend.m_deployState=BCLMBKEEEMG.Expedition;friend.m_targetCity=target.GNBJMIDPNMF;friend.Position=new(75);friend.m_listMovePos.Add(target.BKBGONADDJA);
  Drain("CheckAttackMarch",army,army.m_id,target.GNBJMIDPNMF);Check(army.m_deployState==BCLMBKEEEMG.Expedition,"timely converging army prevents mistaken retreat of joint attack");
  Setup();Drain("WarmAttackRoads",army,army.m_id,target.GNBJMIDPNMF);var roads=Field<IDictionary>(typeof(StrategicSupport),"savedBattleRoads");Check(roads.Count>0,"march prepares real road quotes before battle");
  var war=new BKEDHFGELMK{OMPCBHNDCGN=target,HBDCHNBAMFL=target.BKBGONADDJA};object[] args={home,war,faction,"prewarm-test",Call("RoadPolicyStamp",faction),0d};Check((bool)Call("SavedBattleQuote",args)&&double.IsFinite((double)args[5]),"battle at prepared endpoint reuses distance and validates corridors");
  target.AMPFPDCFKML.FCCCAEMCIEL="changed";args[4]=Call("RoadPolicyStamp",faction);Check(!(bool)Call("SavedBattleQuote",args),"ownership change invalidates prewar quote");
  Setup();NavMesh.Blocked=true;Drain("WarmAttackRoads",army,army.m_id,target.GNBJMIDPNMF);Check(Field<IDictionary>(typeof(StrategicSupport),"savedBattleRoads").Count==0,"unreachable prewar road is never published as reachable");NavMesh.Blocked=false;
  Setup();Enemy(14110,210000,180599);
  army.m_dicDeployArmy["troops"][0].CMHBAAEHCPF=70000;
  army.Combat=708025;army.Food=315516;army.Morale=93;
  army.m_deployState=BCLMBKEEEMG.Camp;army.m_listMovePos.Clear();
  Drain("RecoverCampaign",army,Field<IDictionary>(typeof(StrategicSupport),"campaignGoals")[army.Pointer]);
  Check(army.CityMoves==1&&!army.m_isEnterCity&&army.m_targetCity==target.GNBJMIDPNMF,"Jian Ning 70000 resumes after village suppression against 180599 defenders");
  foreach(int power in new[]{99999,100000}){
   Setup();Enemy(14111,200000,180599);army.Combat=power;army.Food=315516;
   army.m_deployState=BCLMBKEEEMG.Camp;army.m_listMovePos.Clear();
   var currentGoal=Field<IDictionary>(typeof(StrategicSupport),"campaignGoals")[army.Pointer];
   var block=(string)Call("CampaignAttackBlock",army,currentGoal,target,faction,new List<Wo_DeployTeamCtrl>(JCCFMNEPIHL.NHMPIFHGAEK.Values),5);
   Check(block==(power<100000?"insufficient-power":null),"resumed march half-power threshold "+power+" result="+block);
   Drain("RecoverCampaign",army,currentGoal);
   Check((army.CityMoves>0&&!army.m_isEnterCity&&army.m_targetCity==target.GNBJMIDPNMF)==(power>=100000),"resumed march dispatch threshold "+power+" moves="+army.CityMoves+" entry="+army.m_isEnterCity);
  }
  Check(!(bool)Call("BeforeRelationChange",faction,"F"),"self diplomacy delta is discarded");
  Check((bool)Call("BeforeRelationChange",faction,"enemy"),"foreign diplomacy delta reaches native code");
  Muster();JGPEBEJLCDM.RegionAt=null;JGPEBEJLCDM.Region=null;Call("ResetWork");Call("ResetOffense");Call("ResetDefense");Console.WriteLine($"PASS Offense141 {checks} defender census, march protection, staged hunt and prewar road regressions; native actions mocked.");
 }
 static void Muster(){
  typeof(Muster123Tests).GetMethod("Setup",F).Invoke(null,null);var city=AKPDLMELHJO.GLCKKGJNMFO["Runan"];var enemy=JCCFMNEPIHL.NHMPIFHGAEK[1407];var f=FDJBDOAONLG.FNILOFPFKJE["F"];
  var samples=Field<IDictionary>(typeof(StrategicSupport),"huntPowerSamples");foreach(var x in samples.Values){x.GetType().GetField("Raw").SetValue(x,1000L);x.GetType().GetField("Budget").SetValue(x,1000000L);x.GetType().GetField("Adjusted").SetValue(x,10000);}
  Check((long)Call("HuntMusterMissing",city,f,enemy)>0,"failed actual assembly cannot be hidden by larger unused roster budget");
  Drain("HuntMusterSteps",f,enemy);Check(JCCFMNEPIHL.MAFOJGCMMMI.Count>0,"measured shortfall triggers joint native troop shipments");
  int before=JCCFMNEPIHL.MAFOJGCMMMI.Count;Drain("HuntMusterSteps",f,enemy);Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==before,"inbound reservation prevents repeated shipments");
  typeof(Hunt94Tests).GetMethod("Setup",F).Invoke(null,new object[]{2});city=AKPDLMELHJO.GLCKKGJNMFO["Runan"];f=FDJBDOAONLG.FNILOFPFKJE["F"];bool requestedAll=false;
  city.AssemblyModel=(c,leave,power,eligible)=>{requestedAll=power==int.MaxValue;return null;};Drain("HuntSteps",f);Check(requestedAll,"hunt asks native allocator for safe pool instead of underfilled threshold army");
 }
}
