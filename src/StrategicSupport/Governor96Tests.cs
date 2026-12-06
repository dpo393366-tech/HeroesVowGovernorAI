using System;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;
public static class Governor96Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static object Fixture(Type t,string n,params object[] a)=>t.GetMethod(n,F).Invoke(null,a);
 static T Field<T>(Type t,string n)=>(T)t.GetField(n,F).GetValue(null);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Governor96: "+why);}
 static void Drain(string n,params object[] a){foreach(var phase in (IEnumerable<string>)Call(n,a)){} }
 static string Governor(string mode)=>mode=="personal"?FDJBDOAONLG.NAOOFCELAOB:mode=="unassigned"?"":"gov2";
 static void Policy(DPEPLODJFLG c,GCABJCKPBLL f,string mode){c.AMPFPDCFKML.LDLIJCDHLGO=Governor(mode);c.HOIIMEELNCK=false;if(mode=="other")f.FCMJCOGCDFK["gov2"]=new(){FCCCAEMCIEL=f.GOFNAOOIJBI,HJDLBLHKFGL=ALLNEMONIFJ.StopWar};}
 public static void Run(){
  new StrategicSupport().Load();
  foreach(string mode in new[]{"personal","unassigned","other"}){
   Fixture(typeof(IntegrationTests),"Prepare");Call("Ready");Call("ResetDefense");Call("ResetWork");UnityEngine.AI.NavMesh.Blocked=false;UnityEngine.AI.NavMesh.Detour=0;JGPEBEJLCDM.Region=null;JGPEBEJLCDM.RegionAt=null;
   var f=FDJBDOAONLG.FNILOFPFKJE["F"];var target=AKPDLMELHJO.GLCKKGJNMFO["target"];var source=AKPDLMELHJO.GLCKKGJNMFO["source"];Policy(target,f,mode);
   Drain("DefenseSteps",f);
   var orders=(IDictionary)typeof(StrategicSupport).GetField("defenseOrders",F).GetValue(null);
   Check(source.Last!=null&&source.Last.m_targetCity==target.GNBJMIDPNMF&&orders.Contains(source.Last.Pointer),mode+" city receives native preventive assembly from other governor");
   Check(target.AMPFPDCFKML.LDLIJCDHLGO==Governor(mode)&&!target.HOIIMEELNCK,mode+" support does not alter destination governor or management toggle");
   Fixture(typeof(BattleIntegrationTests),"Setup");Call("ResetDefense");Call("ResetWork");Call("ResetBattleState");typeof(StrategicSupport).GetField("schedulerOnline",F).SetValue(null,false);
   f=FDJBDOAONLG.FNILOFPFKJE["F"];source=Field<DPEPLODJFLG>(typeof(BattleIntegrationTests),"source");var war=Field<BKEDHFGELMK>(typeof(BattleIntegrationTests),"war");target=new(){GNBJMIDPNMF="held-"+mode};target.AMPFPDCFKML.FCCCAEMCIEL="F";Policy(target,f,mode);AKPDLMELHJO.GLCKKGJNMFO[target.GNBJMIDPNMF]=target;war.OMPCBHNDCGN=target;
   Call("Assess",war,0d,true);Call("Assess",war,10d,true);
   Check(source.Last!=null&&source.Last.m_targetWarInfo==war&&source.Last.Starts==1,mode+" ongoing battle receives actual support order and native departure start");
   // Interior, established city with three officers and mayor: r95 excluded
   // this recipient because it was neither frontier nor a vulnerable capture.
   Fixture(typeof(Relief86Tests),"Setup");JCCFMNEPIHL.NHMPIFHGAEK.Clear();AKPDLMELHJO.GLCKKGJNMFO.Clear();JCCFMNEPIHL.CCAGIJJGGCE.Clear();OOAOLFDEOIM.DBFAOPOHEEP.Clear();
   f=FDJBDOAONLG.FNILOFPFKJE["F"];source=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","donor96-"+mode,0f);target=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","recipient96-"+mode,10f);Fixture(typeof(Relief86Tests),"Link",source,target);
   source.AMPFPDCFKML.PBJLDMLAPFH.Clear();target.AMPFPDCFKML.PBJLDMLAPFH.Clear();Policy(target,f,mode);target.Roster=target.Roster.Take(3).ToList();target.AMPFPDCFKML.BBDPNDGIEFN=target.Roster[0].GNBJMIDPNMF;
   foreach(var h in source.Roster.Concat(target.Roster))OOAOLFDEOIM.DBFAOPOHEEP[h.GNBJMIDPNMF]=h;
   Check(!(bool)Call("OccupationVulnerable",target)&&(int)Call("BorderTier",target,f)==1,"fixture is established safe interior, not previous exception");
   Check((bool)Call("StaffingDestination",target,f)==(mode=="other"),mode+" staffing requires an appointed nonplayer governor");
   Drain("AdministrativeStaffingSteps",f);
   Check(source.Roster.Any(h=>h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.CityMove&&h.IPKIALENLGH.ECGCOGKJHGL==target.GNBJMIDPNMF)==(mode=="other"),mode+" independent staffing restricted; another appointed district allowed");
   Check(target.AMPFPDCFKML.LDLIJCDHLGO==Governor(mode)&&!target.HOIIMEELNCK&&target.Roster.All(h=>h.IPKIALENLGH.DEDODPGACMI!=CGDBHKICJEJ.CityMove),mode+" incoming staffing preserves manual city officers and settings");
   target.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check(!(bool)Call("StaffingDestination",target,f),"captured or foreign recipient excluded immediately");
   // The user's expanded requirement includes outgoing resources from personal
   // or unassigned sources, independently of domestic automation permissions.
   Fixture(typeof(IntegrationTests),"Prepare");Call("Ready");Call("ResetDefense");Call("ResetWork");
   f=FDJBDOAONLG.FNILOFPFKJE["F"];source=AKPDLMELHJO.GLCKKGJNMFO["source"];target=AKPDLMELHJO.GLCKKGJNMFO["target"];Policy(source,f,mode);Drain("DefenseSteps",f);
   Check(source.Last!=null&&source.Last.m_targetCity==target.GNBJMIDPNMF,mode+" source can send defensive support irrespective of governor policy");
   Check(source.AMPFPDCFKML.LDLIJCDHLGO==Governor(mode)&&!source.HOIIMEELNCK,mode+" outgoing resource permission does not enable domestic management");
   Fixture(typeof(Logistics93Tests),"Setup");JCCFMNEPIHL.NHMPIFHGAEK.Clear();AKPDLMELHJO.GLCKKGJNMFO.Clear();JCCFMNEPIHL.CCAGIJJGGCE.Clear();OOAOLFDEOIM.DBFAOPOHEEP.Clear();
   f=FDJBDOAONLG.FNILOFPFKJE["F"];source=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","source96-"+mode,0f);target=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","destination96-"+mode,10f);Fixture(typeof(Relief86Tests),"Link",source,target);Policy(source,f,mode);Policy(target,f,"unassigned");
   source.Capacity=8;target.Capacity=30;target.AMPFPDCFKML.PBJLDMLAPFH.Clear();int totalSoldiers=source.AMPFPDCFKML.PBJLDMLAPFH.Sum(a=>a.CMHBAAEHCPF);
   Drain("CapacityTransferSteps",source,f);
   var cargo=JCCFMNEPIHL.MAFOJGCMMMI.Values.ToList();Check(cargo.Count==1&&cargo[0].m_fromCity==source.GNBJMIDPNMF&&cargo[0].m_toCity==target.GNBJMIDPNMF&&cargo[0].m_listArmy.Count==2,mode+" overflow exports native convoy into unassigned city");
   Check(source.AMPFPDCFKML.PBJLDMLAPFH.Sum(a=>a.CMHBAAEHCPF)+cargo.Sum(t=>t.m_listArmy.Sum(a=>a.CMHBAAEHCPF))==totalSoldiers&&source.Last==null,"cross-governor transfer conserves soldiers and does not assemble a marching army");
   source.AMPFPDCFKML.PBJLDMLAPFH.Clear();target.AMPFPDCFKML.PBJLDMLAPFH.Clear();target.Roster=target.Roster.Take(3).ToList();target.AMPFPDCFKML.BBDPNDGIEFN=target.Roster[0].GNBJMIDPNMF;
   foreach(var h in source.Roster.Concat(target.Roster))OOAOLFDEOIM.DBFAOPOHEEP[h.GNBJMIDPNMF]=h;
   Drain("AdministrativeStaffingSteps",f);
   Check(!source.Roster.Any(h=>h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.CityMove&&h.IPKIALENLGH.ECGCOGKJHGL==target.GNBJMIDPNMF),mode+" unassigned destination never receives automatic officers");
   JCCFMNEPIHL.MAFOJGCMMMI.Clear();source.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CMHBAAEHCPF=1000});target.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CMHBAAEHCPF=1000});source.AMPFPDCFKML.CJOMACINGIP=100000;target.AMPFPDCFKML.CJOMACINGIP=0;
   Drain("CityFoodBalanceSteps",f);cargo=JCCFMNEPIHL.MAFOJGCMMMI.Values.ToList();
   Check(cargo.Count==1&&cargo[0].m_food>=30000&&cargo[0].m_listArmy.Count==0,mode+" pure-food native convoy fills recipient deficit without moving soldiers");
   Check(source.AMPFPDCFKML.CJOMACINGIP+cargo[0].m_food==100000&&source.AMPFPDCFKML.CJOMACINGIP>=30000&&target.AMPFPDCFKML.CJOMACINGIP==0,"food debited once, donor reserve protected, destination not credited before arrival");
   Drain("CityFoodBalanceSteps",f);Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==1,"in-transit food prevents duplicate balancing orders");
   Fixture(typeof(SupplyTests),"Setup");source=Field<DPEPLODJFLG>(typeof(SupplyTests),"city");var battle=Field<BKEDHFGELMK>(typeof(SupplyTests),"war");var army=Field<Wo_DeployTeamCtrl>(typeof(SupplyTests),"army");f=FDJBDOAONLG.FNILOFPFKJE["F"];Policy(source,f,mode);
   Call("SupplyTick",battle,0d,true);army.Food=0;SupplyTests.Travel(battle,10);Call("SupplyTick",battle,24d,true);Check(army.Food>0&&source.AMPFPDCFKML.CJOMACINGIP<100000,mode+" source supplies a field army after real estimated delivery time");
  }
  for(int failure=1;failure<=3;failure++){
   Fixture(typeof(Logistics93Tests),"Setup");JCCFMNEPIHL.NHMPIFHGAEK.Clear();AKPDLMELHJO.GLCKKGJNMFO.Clear();JCCFMNEPIHL.CCAGIJJGGCE.Clear();
   var f=FDJBDOAONLG.FNILOFPFKJE["F"];var source=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","food-fault-source",0f);var target=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","food-fault-target",10f);Fixture(typeof(Relief86Tests),"Link",source,target);Policy(source,f,"personal");Policy(target,f,"unassigned");source.AMPFPDCFKML.CJOMACINGIP=1000000;target.AMPFPDCFKML.CJOMACINGIP=0;
   Wo_TransportTeamCtrl.FailMove=failure==1;Wo_TransportTeamCtrl.FailDebit=failure==2;Wo_TransportTeamCtrl.FailRegister=failure==3;Drain("CityFoodBalanceSteps",f);
   Check(source.AMPFPDCFKML.CJOMACINGIP==1000000&&target.AMPFPDCFKML.CJOMACINGIP==0&&JCCFMNEPIHL.MAFOJGCMMMI.Count==0,"food-only native failure rolls back cargo and source debit: "+failure);
  }
  Wo_TransportTeamCtrl.FailMove=Wo_TransportTeamCtrl.FailDebit=Wo_TransportTeamCtrl.FailRegister=false;
  Call("ResetDefense");Call("ResetWork");Call("ResetBattleState");JGPEBEJLCDM.Region=null;JGPEBEJLCDM.RegionAt=null;
  Drain("DefensePulse");var queue=Field<WorkQueue>(typeof(StrategicSupport),"work");Check(queue.Count>0,"daily distribution is scheduled even with only personal and unassigned cities");
  Call("ResetDefense");Call("ResetWork");
  Console.WriteLine($"PASS Governor96 {checks} cross-governor, personal and unassigned recipient dispatch/staffing checks; native movement mocked, not gameplay.");
 }
}
