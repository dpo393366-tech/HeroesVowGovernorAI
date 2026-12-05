using System;using System.Collections.Generic;using System.Reflection;using System.Linq;
public static class Manual144Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int n;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethods(F).Single(x=>x.Name==name&&x.GetParameters().Length==args.Length&&(name!="ManualProtected"||x.GetParameters()[0].ParameterType==args[0].GetType())).Invoke(null,args);
 static void Check(bool ok,string why){n++;if(!ok)throw new Exception("Manual144: "+why);}
 static void Setup()=>typeof(Manual98Tests).GetMethod("Setup",F).Invoke(null,null);
 static Wo_DeployTeamCtrl Army(int id=24995){var h=new COAEICEFHJA{GNBJMIDPNMF="manual"+id,AMPFPDCFKML=new(){FCCCAEMCIEL="F",GDOGLAMADHM="CS1034"}};var a=new KABCPBBBEHB{GNBJMIDPNMF=id,FCCCAEMCIEL="F",CMHBAAEHCPF=360000};return new(){m_id=id,m_belongPower="F",m_assembleCity="CS1034",m_targetCity="CS1033",m_deployState=BCLMBKEEEMG.Assemble,m_listHero=new(){h},m_dicDeployArmy=new(){{h.GNBJMIDPNMF,new(){a}}}};}
 static bool Protected(object t)=>(bool)Call("ManualProtected",t);
 static object Begin(){object[] a={null};Call("BeginManualDeploy",a);return a[0];}
 static void Commit(Wo_DeployTeamCtrl t){var scope=Begin();try{Call("AfterManualAssembly",t);}finally{Call("EndManualDeploy",scope);}}
 public static void Run(){
  Setup();var t=Army();Call("AfterManualAssembly",t);Check(!Protected(t),"ordinary leader refresh does not adopt AI army");
  FreshRegistration161();Setup();t=Army();
  object[] click={0};Call("BeginManualInput",click);try{Call("AfterManualAssembly",t);Check(!Protected(t),"opening UI or HUD alone does not claim AI army");}finally{Call("EndManualInput",click[0]);}
  // Native UI writes fields and refreshes the leader, then yields. No team
  // command method is called until StartDeploy resumes outside the UI scope.
  Commit(t);Check(Protected(t),"auto-assembly committed before delayed StartDeploy");Check(Protected(t.m_listHero[0])&&Protected(t.m_dicDeployArmy[t.m_listHero[0].GNBJMIDPNMF][0]),"officers and 360000 soldiers protected together");
  FDJBDOAONLG.PLOCBFJAEHB=170;Check((bool)Call("GuardAttackStart",t)&&!t.Dismissed,"assembly remains protected beyond 30 days");t.m_deployState=BCLMBKEEEMG.Expedition;
  object[] candidate={t,null};Check(!(bool)Call("MarchAttackCandidate",candidate),"automatic strength withdrawal excludes manual invasion");
  foreach(var phase in (IEnumerable<string>)Call("CheckAttackMarch",t,t.m_id,"CS1033")){}Check(t.m_targetCity=="CS1033"&&t.m_deployState==BCLMBKEEEMG.Expedition&&!t.Dismissed,"queued march recheck cannot divert manual invasion");
  Call("ResetManualOrders");Check(Protected(t),"assembly authority survives saved-flag restoration");
  t.m_targetCity="";t.m_deployState=BCLMBKEEEMG.Camp;Call("ObserveManualTeam",t);FDJBDOAONLG.PLOCBFJAEHB=174.999;Check(Protected(t),"full five days after actual completion");FDJBDOAONLG.PLOCBFJAEHB=175;Check(!Protected(t),"released at five days");
  Setup();t=Army();Commit(t);object[] released={t,null};Call("BeforeManualTeamRelease",released);var hero=t.m_listHero[0];var troop=t.m_dicDeployArmy[hero.GNBJMIDPNMF][0];t.m_listHero.Clear();t.m_dicDeployArmy.Clear();Call("AfterManualTeamRelease",released[1]);Check(!Protected(t)&&!Protected(hero)&&!Protected(troop),"explicit disband remains immediate release");
  Setup();t=Army();var outer=Begin();var inner=Begin();Call("EndManualDeploy",inner);Call("AfterManualAssembly",t);Call("EndManualDeploy",outer);Check(Protected(t),"nested confirmation restores parent scope");var ai=Army(24996);Call("AfterManualAssembly",ai);Check(!Protected(ai),"scope ends after coroutine step");
  Setup();t=Army();outer=Begin();Call("BeginManualGovernor");try{Call("AfterManualAssembly",t);}finally{Call("EndManualGovernor");Call("EndManualDeploy",outer);}Check(!Protected(t),"native AI nested in confirmation does not acquire authority");
  Setup();t=Army();outer=Begin();try{throw new Exception("cancel");}catch{}finally{Call("EndManualDeploy",outer);}Call("AfterManualAssembly",t);Check(!Protected(t),"exception/cancel leaves no authority scope");
  Setup();t=Army();t.m_listHero.Clear();Commit(t);Check(!Protected(t),"uncommitted empty roster not protected");
  Setup();t=Army();t.m_belongPower="E";Commit(t);Check(!Protected(t),"enemy team not claimed by player");
  Setup();t=Army();click=new object[]{0};Call("BeginManualInput",click);try{Check((bool)Call("GuardAttackStart",t)&&Protected(t),"synchronous manual order is captured before AI guard");}finally{Call("EndManualInput",click[0]);}
  Setup();for(int i=0;i<100;i++){var scope=Begin();Call("EndManualDeploy",scope);}t=Army();Call("AfterManualAssembly",t);Check(!Protected(t),"100 yielded frames do not leak authority to later AI work");
  // Use a fully valid autonomous attack fixture as the positive control, so
  // the manual exclusion cannot pass just because the city/faction is absent.
  typeof(Offense141Tests).GetMethod("Setup",F).Invoke(null,null);
  t=(Wo_DeployTeamCtrl)typeof(Offense141Tests).GetField("army",F).GetValue(null);
  t.m_listHero.Add(new(){GNBJMIDPNMF="commander",AMPFPDCFKML=new(){FCCCAEMCIEL="F"}});
  var goal=t.m_targetCity;candidate=new object[]{t,null};Check((bool)Call("MarchAttackCandidate",candidate),"positive control autonomous march is eligible");
  FDJBDOAONLG.MLPIBOOODNN=new(){GNBJMIDPNMF="player",AMPFPDCFKML=new(){FCCCAEMCIEL="F"}};
  typeof(Offense141Tests).GetMethod("Enemy",F).Invoke(null,new object[]{14400,200000,140000,"enemy"});
  using(var check=((IEnumerable<string>)Call("CheckAttackMarch",t,t.m_id,goal)).GetEnumerator()){
   Check(check.MoveNext(),"automatic check queued before manual override");Commit(t);
   while(check.MoveNext()){}Check(t.m_targetCity==goal&&t.m_deployState==BCLMBKEEEMG.Expedition&&!t.Dismissed,"real queued check respects newly committed manual authority");
  }
  Call("ResetWork");Call("ResetDefense");Call("ResetOffense");Setup();
  Console.WriteLine($"PASS Manual144 {n} native confirmation sequence, delayed departure, queued withdrawal, five-day grace and scope isolation checks; native actions mocked.");
 }
 static void FreshRegistration161(){
  Setup();var t=Army(6827);Call("AfterManualArmyRegistered",t);Check(!Protected(t),"native AI registration outside confirmation stays automatic");
  object[] click={0};Call("BeginManualInput",click);Call("AfterManualArmyRegistered",t);Call("EndManualInput",click[0]);Check(!Protected(t),"unrelated UI activity does not claim registered armies");
  // Current native branch copies the roster, assigns an ID in registration,
  // and never calls RefreshLeader. StartDeploy occurs after confirmation ends.
  var scope=Begin();try{t.m_id=6844;Call("AfterManualArmyRegistered",t);}finally{Call("EndManualDeploy",scope);}
  Check(Protected(t),"fresh regular army protected without RefreshLeader");
  Check((int)Call("QueueRead",Call("ManualKey","F","team","6827"))==0,"pooled pre-registration ID never protected");
  Check(Protected(t.m_listHero[0])&&Protected(t.m_dicDeployArmy[t.m_listHero[0].GNBJMIDPNMF][0]),"registered regular army protects actual participants");
  FDJBDOAONLG.PLOCBFJAEHB+=31;
  Check((bool)Call("GuardAttackStart",t)&&!t.Dismissed,"delayed departure retains direct command authority");
  Setup();t=Army();scope=Begin();Call("BeginManualGovernor");try{Call("AfterManualArmyRegistered",t);}finally{Call("EndManualGovernor");Call("EndManualDeploy",scope);}Check(!Protected(t),"nested AI registration remains excluded");
  Setup();t=Army();t.m_dicDeployArmy.Clear();scope=Begin();Call("AfterManualArmyRegistered",t);Call("EndManualDeploy",scope);Check(!Protected(t),"incomplete registration does not protect empty roster");
  Setup();t=Army();t.m_belongPower="E";scope=Begin();Call("AfterManualArmyRegistered",t);Call("EndManualDeploy",scope);Check(!Protected(t),"enemy registration does not acquire player authority");
  foreach(var policy in new[]{ALLNEMONIFJ.StopWar,ALLNEMONIFJ.AttackPower})foreach(bool direct in new[]{false,true}){
   typeof(DepartureTests).GetMethod("Setup",F).Invoke(null,new object[]{true});Call("ResetManualOrders");
   var c=(DPEPLODJFLG)typeof(DepartureTests).GetField("c",F).GetValue(null);t=c.Last;
   var f=FDJBDOAONLG.FNILOFPFKJE["F"];f.FCMJCOGCDFK["gov"].HJDLBLHKFGL=policy;f.FCMJCOGCDFK["gov"].HNKGEINDHNC="different";
   FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="F";
   if(direct){scope=Begin();Call("AfterManualArmyRegistered",t);Call("EndManualDeploy",scope);}else Call("AfterManualArmyRegistered",t);
   bool allowed=(bool)Call("GuardAttackStart",t);
   Check(allowed==direct&&t.Dismissed!=direct,"native "+policy+" cancels AI but preserves confirmed player registration");
  }
 }
}
