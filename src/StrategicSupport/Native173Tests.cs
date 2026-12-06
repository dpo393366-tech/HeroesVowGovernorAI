using System;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;using UnityEngine;
public static class Native173Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int n;
 static object Call(string m,params object[] a)=>typeof(StrategicSupport).GetMethod(m,F).Invoke(null,a);
 static object Fixture(Type t,string m,params object[] a)=>t.GetMethod(m,F).Invoke(null,a);
 static T Field<T>(Type t,string f)=>(T)t.GetField(f,F).GetValue(null);
 static IDictionary Map(string f)=>Field<IDictionary>(typeof(StrategicSupport),f);
 static void Check(bool yes,string why){n++;if(!yes)throw new Exception("Native173: "+why);}
 static void Plan(){Fixture(typeof(JointOffense162Tests),"Setup",300000);Fixture(typeof(JointOffense162Tests),"Drain");}
 static List<Wo_DeployTeamCtrl> AttackMembers()=>JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>(bool)Call("JointAttackOwned",t)).ToList();
 static void TickAttack()=>Fixture(typeof(JointOffense162Tests),"Tick");
 static BKEDHFGELMK war;static DPEPLODJFLG source,city;static Wo_DeployTeamCtrl army;
 static void SupplySetup(bool defense=true){
  Fixture(typeof(SupplyTests),"Setup");war=Field<BKEDHFGELMK>(typeof(SupplyTests),"war");source=Field<DPEPLODJFLG>(typeof(SupplyTests),"city");army=Field<Wo_DeployTeamCtrl>(typeof(SupplyTests),"army");
  if(!defense)return;
  city=new(){GNBJMIDPNMF="fort",BKBGONADDJA=war.HBDCHNBAMFL,Siege=true};city.AMPFPDCFKML.FCCCAEMCIEL="F";city.AMPFPDCFKML.CJOMACINGIP=0;AKPDLMELHJO.GLCKKGJNMFO["fort"]=city;JCCFMNEPIHL.CCAGIJJGGCE["fort"]=new(){City=city};
  war.MALCGFIEDGL=new[]{"enemy","F"};war.CAEGJINKHHG[0].Clear();war.CAEGJINKHHG[1].Add(army);war.OMPCBHNDCGN=city;war.DEDODPGACMI=1;army.Food=0;
 }
 static void Supply(double t)=>Call("SupplyTick",war,t,true);
 static Wo_TransportTeamCtrl Cargo()=>JCCFMNEPIHL.MAFOJGCMMMI.Values.Single(c=>c);
 static void PutAtCity(Wo_TransportTeamCtrl c){c.SetPosition(city.BKBGONADDJA);c.m_listMovePos.Clear();c.EFKKOGLBEDJ.Clear();}
 public static void Run(){
  Plan();var teams=AttackMembers();Check(teams.Count==2&&teams.All(t=>t.m_deployState==BCLMBKEEEMG.Assemble&&t.m_assembleCity==Field<DPEPLODJFLG>(typeof(JointOffense162Tests),"home").GNBJMIDPNMF),"native rally hosts use one staging destination");
  foreach(var t in teams){t.m_startAssembleDay=1;t.m_listAssemblyCtrl.Add(new());}
  TickAttack();Check(Map("jointAttacks").Count==1&&teams.All(t=>!t.Dismissed&&t.m_targetCity==""),"placeholder location cannot qualify as arrived troops");
  foreach(var t in teams)Check(!(bool)Call("GuardAttackStart",t),"delayed native callback cannot spawn duplicate children");
  foreach(var c in AKPDLMELHJO.GLCKKGJNMFO.Values)if(c.AMPFPDCFKML.FCCCAEMCIEL=="F")c.AMPFPDCFKML.CJOMACINGIP=0;
  TickAttack();Check(Map("jointAttacks").Count==1,"already debited native children not charged source food again");
  Call("ResetOffense");Call("RestoreJointAttacks");Check(AttackMembers().Count==2&&Map("jointAttacks").Count==1,"save boundary restores native group and original donor identities");
  teams[0].m_listAssemblyCtrl.Clear();teams[0].m_deployState=BCLMBKEEEMG.Expedition;TickAttack();Check(Map("jointAttacks").Count==1,"one completed native donor waits for other native children");
  teams[1].m_listAssemblyCtrl.Clear();teams[1].m_deployState=BCLMBKEEEMG.Expedition;TickAttack();Check(Map("jointAttacks").Count==0&&JCCFMNEPIHL.NHMPIFHGAEK.Values.Any(t=>!t.Dismissed&&t.m_targetCity=="enemy-city"),"all native arrivals merge then attack actual objective");
  Plan();teams=AttackMembers();var remote=Field<DPEPLODJFLG>(typeof(JointOffense162Tests),"b");var rt=remote.Last;Call("EndJointAttack",Map("jointAttacks").Values.Cast<object>().Single(),"test-before-start");Check(rt.Dismissed&&rt.m_assembleCity==remote.GNBJMIDPNMF&&rt.Position.x==remote.BKBGONADDJA.x,"cancel before child creation returns native nominations to real source");
  Fixture(typeof(Joint145Tests),"Setup");Fixture(typeof(Joint145Tests),"Drain","HuntSteps",new object[]{FDJBDOAONLG.FNILOFPFKJE["F"]});
  var hunters=JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>Map("huntOrders").Contains(t.Pointer)).ToList();Check(hunters.Count==2,"hunt creates native joint assembly");
  foreach(var t in hunters){t.m_startAssembleDay=1;t.m_listAssemblyCtrl.Add(new());}
  Map("huntOrders").Clear();Call("ResetOffense");Call("RestoreJointHunts");Check(Map("jointHunts").Count==1&&hunters.All(t=>Map("huntOrders").Contains(t.Pointer)),"hunt saved identity restores child-based plan");
  foreach(var t in hunters)Check(!(bool)Call("GuardHuntStart",t),"hunt delayed startup cannot duplicate live assembly");
  Call("ResetOffense");Map("huntOrders").Clear();
  for(int failure=0;failure<3;failure++){SupplySetup();Wo_TransportTeamCtrl.FailMove=failure==0;Wo_TransportTeamCtrl.FailDebit=failure==1;Wo_TransportTeamCtrl.FailRegister=failure==2;Supply(0);Check(source.AMPFPDCFKML.CJOMACINGIP==100000&&SupplyTests.Cargo()==0,"defense native failure rolls back exact source/cargo "+failure);}
  SupplySetup();Supply(0);var convoy=Cargo();int amount=convoy.m_food;
  Check(amount>0&&convoy.m_toCity=="fort"&&convoy.m_belongGroup==""&&Map("supplyConvoys").Count==0,"defender uses only native city convoy, no tagged battle convoy");
  Supply(5);Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==1&&SupplyTests.Cargo()==amount,"native incoming cargo suppresses duplicate defense dispatch");
  SupplyTests.Travel(war,9);Check(city.AMPFPDCFKML.CJOMACINGIP==0&&army.Food==0,"defense forecast never credits before real arrival");
  SupplyTests.Travel(war,1);Check(city.AMPFPDCFKML.CJOMACINGIP==amount-1&&army.Food==1&&SupplyTests.Cargo()==0,"native siege unload deposits city once and transfers one real ration to restart native consumption");
  Check((long)source.AMPFPDCFKML.CJOMACINGIP+city.AMPFPDCFKML.CJOMACINGIP+army.Food==100000,"native defense delivery conserves every ration");
  SupplyTests.Travel(war,10);Check(city.AMPFPDCFKML.CJOMACINGIP+army.Food==amount,"repeated direct frames cannot deliver twice");
  Check(Field<IntPtr>(typeof(StrategicSupport),"defenseUnloadCity")==IntPtr.Zero&&city.NPKOEOFGNCK(),"siege state restored after arrival");
  SupplySetup();city.AMPFPDCFKML.CJOMACINGIP=500000;Supply(0);Check(SupplyTests.Cargo()==0&&army.Food==1&&city.AMPFPDCFKML.CJOMACINGIP==499999,"rich defending city wakes depleted army instead of unnecessary convoy");
  SupplySetup();Supply(0);convoy=Cargo();PutAtCity(convoy);object[] scope={convoy,null};Call("BeforeDefenseUnload",scope);var error=new Exception("native-finish-error");Check(ReferenceEquals(Call("AfterDefenseUnload",scope[1],error),error)&&Field<IntPtr>(typeof(StrategicSupport),"defenseUnloadCity")==IntPtr.Zero,"unload exception always restores scoped siege query and preserves error");
  SupplySetup();Supply(0);convoy=Cargo();foreach(var variant in new[]{"distant","enemy","troops","money","private"}){
   PutAtCity(convoy);city.AMPFPDCFKML.FCCCAEMCIEL="F";convoy.m_listArmy.Clear();convoy.m_money=0;convoy.m_isPrivate=false;
   if(variant=="distant")convoy.Position=new(0);if(variant=="enemy")city.AMPFPDCFKML.FCCCAEMCIEL="enemy";if(variant=="troops")convoy.m_listArmy.Add(new());if(variant=="money")convoy.m_money=1;if(variant=="private")convoy.m_isPrivate=true;
   scope=new object[]{convoy,null};Call("BeforeDefenseUnload",scope);Check(Field<IntPtr>(typeof(StrategicSupport),"defenseUnloadCity")==IntPtr.Zero,"no siege override for "+variant);Call("AfterDefenseUnload",scope[1],null);
  }
  SupplySetup();Supply(0);convoy=Cargo();amount=convoy.m_food;FDJBDOAONLG.FNILOFPFKJE["F"].InstantTransport172=true;SupplyTests.Travel(war,1);Check(SupplyTests.Cargo()==0&&army.Food+city.AMPFPDCFKML.CJOMACINGIP==amount,"native instant transport effect credits city without duplicate army shipment");
  SupplySetup();Supply(0);convoy=Cargo();object[] update={convoy,null};Check(!(bool)Call("BeforeSupplyConvoyUpdate",update),"native world update cannot double-move direct defense convoy");Call("AfterSupplyConvoyUpdate",convoy,update[1],null);
  Time.timeScale=0;SupplyTests.Travel(war,3);Check(convoy.Position.x==0&&city.AMPFPDCFKML.CJOMACINGIP==0,"paused direct defense cannot move or deliver");
  SupplySetup(false);Supply(0);convoy=Cargo();amount=convoy.m_food;int stock=source.AMPFPDCFKML.CJOMACINGIP;
  city=new(){GNBJMIDPNMF="fort",BKBGONADDJA=war.HBDCHNBAMFL,Siege=true};city.AMPFPDCFKML.FCCCAEMCIEL="F";AKPDLMELHJO.GLCKKGJNMFO["fort"]=city;JCCFMNEPIHL.CCAGIJJGGCE["fort"]=new(){City=city};war.OMPCBHNDCGN=city;war.DEDODPGACMI=1;war.MALCGFIEDGL=new[]{"enemy","F"};war.CAEGJINKHHG[0].Clear();war.CAEGJINKHHG[1].Add(army);
  Wo_TransportTeamCtrl.FailMove=true;Supply(5);Check(convoy.m_belongGroup.StartsWith("HVSUP1:")&&convoy.m_food==amount&&source.AMPFPDCFKML.CJOMACINGIP==stock,"failed legacy conversion retains original route mission and cargo");Wo_TransportTeamCtrl.FailMove=false;Supply(10);Check(convoy.m_toCity=="fort"&&convoy.m_belongGroup==""&&source.AMPFPDCFKML.CJOMACINGIP==stock&&SupplyTests.Cargo()==amount,"legacy defense shipment migrates to native city without second debit or duplication");
  SupplySetup();Supply(0);convoy=Cargo();amount=convoy.m_food;Call("ResetSupply");Supply(0);Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==1&&SupplyTests.Cargo()==amount,"native city convoy survives mod state reload and prevents duplicate shipment");
  var second=new Wo_DeployTeamCtrl{m_id=992,m_belongPower="F",m_warInfo=war,Food=0};second.m_dicDeployArmy["s"]=new(){new(){CMHBAAEHCPF=1000}};war.CAEGJINKHHG[1].Add(second);JCCFMNEPIHL.NHMPIFHGAEK[992]=second;
  Supply(5);Check(JCCFMNEPIHL.MAFOJGCMMMI.Values.All(c=>c.m_toCity=="fort"&&c.m_belongGroup==""),"defender reinforcement uses shared city supply, never one tagged shipment per army");
  SupplySetup();Supply(0);convoy=Cargo();amount=convoy.m_food;PutAtCity(convoy);war.CAEGJINKHHG[1].Clear();army.m_warInfo=null;city.Siege=false;convoy.FinishMove(0);Call("RemoveSupplyConvoy",convoy);Check(city.AMPFPDCFKML.CJOMACINGIP==amount&&army.Food==0,"ended siege falls back to normal native city delivery without army credit");
  SupplySetup();Supply(0);convoy=Cargo();PutAtCity(convoy);city.AMPFPDCFKML.FCCCAEMCIEL="enemy";convoy.FinishMove(0);Check(city.AMPFPDCFKML.CJOMACINGIP==0&&army.Food==0,"captured destination cannot receive defender bridge credit");
  SupplySetup();war.DEDODPGACMI=0;Check(Call("DefenseSupplyCity",war,"F")==null,"field fight near an independently besieged city is not a city defense");Supply(0);Check(Cargo().m_belongGroup.StartsWith("HVSUP1:"),"field battle with nearest-city metadata still receives army-targeted convoy");
  SupplySetup(false);var enemySource=new DPEPLODJFLG{GNBJMIDPNMF="EC",BKBGONADDJA=new(40)};enemySource.AMPFPDCFKML.FCCCAEMCIEL="enemy";enemySource.AMPFPDCFKML.CJOMACINGIP=100000;AKPDLMELHJO.GLCKKGJNMFO["EC"]=enemySource;JCCFMNEPIHL.CCAGIJJGGCE["EC"]=new(){City=enemySource};
  FDJBDOAONLG.FNILOFPFKJE["enemy"]=new(){GOFNAOOIJBI="enemy"};var enemy=new Wo_DeployTeamCtrl{m_id=991,m_belongPower="enemy",m_warInfo=war};enemy.m_dicDeployArmy["e"]=new(){new(){CMHBAAEHCPF=1000}};war.CAEGJINKHHG[1].Add(enemy);JCCFMNEPIHL.NHMPIFHGAEK[991]=enemy;
  Supply(0);Check(war.OMPCBHNDCGN==null&&JCCFMNEPIHL.MAFOJGCMMMI.Count==2&&JCCFMNEPIHL.MAFOJGCMMMI.Values.All(c=>c.m_belongGroup.StartsWith("HVSUP1:")),"road encounter sends real battle convoys to BOTH factions without city requirement");
  var manifest=JCCFMNEPIHL.MAFOJGCMMMI.Values.ToDictionary(c=>c.m_belongPower,c=>c.m_food);SupplyTests.Travel(war,10);Check(army.Food==200+manifest["F"]&&enemy.Food==200+manifest["enemy"]&&SupplyTests.Cargo()==0,"road encounter both sides receive cargo only on physical arrival");
  Console.WriteLine($"PASS Native173 {n} native assembly, saves, city siege separation, rollback, no duplicate resources, direct battle and two-sided road encounter checks (native boundary doubles, not gameplay)");
 }
}
