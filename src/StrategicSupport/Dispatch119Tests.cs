using System;using System.Collections;using System.Collections.Generic;using System.Linq;using System.Reflection;using UnityEngine;
public static class Dispatch119Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;static DPEPLODJFLG source,target;static BKEDHFGELMK war;static GCABJCKPBLL faction;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static T Field<T>(string n)=>(T)typeof(StrategicSupport).GetField(n,F).GetValue(null);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Dispatch119: "+why);}
 static void Setup(){
  typeof(Emergency88Tests).GetMethod("Setup",F).Invoke(null,null);Call("ResetManualOrders");EONGLFEHIGF.EANNGHPLPOJ.Clear();
  source=(DPEPLODJFLG)typeof(BattleIntegrationTests).GetField("source",F).GetValue(null);war=(BKEDHFGELMK)typeof(BattleIntegrationTests).GetField("war",F).GetValue(null);faction=FDJBDOAONLG.FNILOFPFKJE["F"];
  FDJBDOAONLG.PLOCBFJAEHB=100;FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="F";
 }
 static Wo_DeployTeamCtrl Send(){var teams=JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList();return (Wo_DeployTeamCtrl)Call("DispatchBattle",source,war,0,10000,30d,false,teams,Call("AttackReserved",teams),new Func<double,bool>(_=>true));}
 static Wo_DeployTeamCtrl Depart(){var t=Send();t.m_deployState=BCLMBKEEEMG.Expedition;Call("RecordAttackDeparture",t,source);Call("RecordDeployResult",t);return t;}
 static void Cancel(Wo_DeployTeamCtrl t){Call("RecordDismissal",t);t.Dismiss(true,false);}
 static void AttackSetup(){typeof(OffensiveTests).GetMethod("Setup",F).Invoke(null,null);Call("ResetOffense");source=(DPEPLODJFLG)typeof(OffensiveTests).GetField("c",F).GetValue(null);target=(DPEPLODJFLG)typeof(OffensiveTests).GetField("target",F).GetValue(null);faction=FDJBDOAONLG.FNILOFPFKJE["F"];}
 static bool Attack()=>(bool)Call("TryAttack",source,target,faction,"gov");
 static bool Probe(int required)=>(bool)Call("CombatProbeReady",source,"city:"+target.Pointer,required,JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList());
 public static void Run(){
  for(int mode=0;mode<5;mode++){
   Setup();var unit=Send();unit.NativeControl=true;
   var routine=new Wo_DeployTeamCtrl.BFINAJBEEJE{__4__this=mode==1?new Wo_DeployTeamCtrl{m_id=94001,NativeControl=true}:unit};
   object[] args={routine,null};Wo_DeployTeamCtrl.NDFIABLMDEC=false;
   if(mode!=2)Check((bool)Call("GuardAttackStart",unit),"support start allowed");
   if(mode==0){
    var used=new Wo_DeployFollowCtrl();var spare=new Wo_DeployFollowCtrl();
    used.COMPGLNOKBL.enabled=spare.COMPGLNOKBL.enabled=true;
    used.COMPGLNOKBL.transform.position=spare.COMPGLNOKBL.transform.position=new Vector3(999);
    Wo_DeployFollowCtrl.m_listFollowTeamPool=new System.Collections.Generic.List<Wo_DeployFollowCtrl>[]{new(){used},new(){spare}};
    object[] saved={unit,null};Call("BeforeSupportFollower",saved);
    Check(saved[1]!=null&&used.COMPGLNOKBL.transform.position.x==unit.GetPosition().x,"inactive support follower placed before native enable");
    used.gameObject.activeSelf=true;Call("AfterSupportFollower",saved[1],null);
    Check(spare.COMPGLNOKBL.transform.position.x==999&&used.COMPGLNOKBL.transform.position.x!=999,"unused pool head restored");
    Wo_DeployFollowCtrl.m_listFollowTeamPool=null;
   }
   unit.MoveToWarInfo(war,false);if(mode==4)Wo_DeployTeamCtrl.NDFIABLMDEC=true;Call("BeforeNativeMarchStep",args);Wo_DeployTeamCtrl.NDFIABLMDEC=true;
   routine.__1__state=mode>=3?1:2;Call("AfterNativeMarchStep",routine,true,null,args[1]);
   if(mode==2)Check((bool)Call("GuardAttackStart",unit),"existing march before guard");
   Call("RecordDeployResult",unit);
   Check(unit.WarMoveCalls==(mode==0||mode==4?1:2)&&unit.m_listMovePos.Count>0&&unit.m_targetWarInfo==war,"only same newly started march reused "+mode);
   Wo_DeployTeamCtrl.NDFIABLMDEC=false;Call("AfterNativeMarchStep",routine,false,null,args[1]);
  }
  Setup();var t=Depart();Check(t.m_targetWarInfo==war&&t.m_listMovePos.Count>0,"reported LeaveCity + route install + expedition sequence uses real production callbacks");Cancel(t);
  for(int day=100;day<=102;day++){FDJBDOAONLG.PLOCBFJAEHB=day;Check(Send()==null,"early postdeparture rollback is remembered on day "+day);}Check(source.Calls==1,"same support does not regenerate daily after actual LeaveCity");
  FDJBDOAONLG.PLOCBFJAEHB=103;Check(Send()!=null,"bounded retry still permits support rather than permanently disabling it");
  Setup();t=Depart();t.Position=war.HBDCHNBAMFL;Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"near-battle arrival cleanup excluded");
  Setup();t=Depart();t.Position=new Vector3(20);Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"progressed army excluded");
  Setup();t=Depart();t.m_warInfo=war;Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"battle join excluded");
  Setup();t=Depart();t.m_mergeTarget=new();Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"merge excluded");
  Setup();t=Depart();t.m_isEnterCity=true;Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"city entry excluded");
  Setup();t=Depart();t.m_targetWarInfo=new();Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"retargeted army excluded");
  Setup();t=Depart();FDJBDOAONLG.PLOCBFJAEHB=102;Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"later demobilization excluded");
  Setup();t=Depart();var mission=Field<IDictionary>("missions")[t.Pointer];mission.GetType().GetField("DepartureTick").SetValue(mission,Environment.TickCount64-11000);Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"late wall-clock cleanup excluded even while campaign clock stopped");
  Setup();t=Depart();t.m_id++;Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"recycled native pointer excluded");
  Setup();t=Depart();Call("ForgetBattle",war);Cancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"finished battle excluded");
  Setup();var teams=JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList();string before=(string)Call("CombatProbeSignature",source,0,teams);source.AMPFPDCFKML.PBJLDMLAPFH.Add(source.AMPFPDCFKML.PBJLDMLAPFH[0]);string duplicate=(string)Call("CombatProbeSignature",source,0,teams);Call("NormalizeTroopReferences",source);Check(before==duplicate&&before==(string)Call("CombatProbeSignature",source,0,teams),"duplicate reference cleanup cannot masquerade as fresh soldiers and reopen retry");
  RunAttack();
 }
 public static void RunAttack(){
  AttackSetup();source.Generated=()=>source.Last.Morale=20;Check(!Attack()&&source.Last.Dismissed,"production low morale validation cancels assembly");Check(!Attack()&&source.Calls==1,"non-power validation failures also retained");
  AttackSetup();source.Generated=()=>source.Last.Combat=1;Check(!Attack(),"production insufficient actual adjusted power cancelled");target.Power++;Check(!Attack()&&source.Calls==1,"daily enemy estimate fluctuation does not regenerate identical weak army");
  AttackSetup();Call("FailedAttackProbe",source,target,123000,16695,"insufficient-attack-power");Check(!Probe(122999)&&!Probe(140000),"still insufficient threshold changes stay deferred");Check(Probe(16000),"enemy weakens enough for last actual assembled force: immediate reconsideration");
  AttackSetup();Call("FailedAttackProbe",source,target,123000,16695,"insufficient-attack-power");source.Roster.Add(new COAEICEFHJA{GNBJMIDPNMF="new-commander",CommandSlots=5,AMPFPDCFKML=new HeroRow{GDOGLAMADHM=source.GNBJMIDPNMF,FCCCAEMCIEL="F"}});Check(Probe(123000),"additional command capacity reopens failed attack");
  AttackSetup();Check(Attack(),"valid army accepted before native StartDeploy");source.Last.Morale=20;Check(!(bool)Call("GuardAttackStart",source.Last),"changed morale at departure cancels");Check(Field<IDictionary>("failedCombatProbes").Count==1,"late predeparture guard stores cancellation too");
  Call("ResetBattleState");Call("ResetOffense");Call("ResetWork");Call("ResetDefense");Call("ResetManualOrders");
  Console.WriteLine("PASS Dispatch119 "+checks+" production postdeparture rollback, normal lifecycle exclusions, duplicate cleanup, and attack retry checks; native calls mocked, reporter save unavailable.");
 }
}
