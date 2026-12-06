using System;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;using UnityEngine;
public static class Native174Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int n;
 static object Call(string m,params object[] a)=>typeof(StrategicSupport).GetMethod(m,F).Invoke(null,a);
 static object Fixture(Type t,string m,params object[] a)=>t.GetMethod(m,F).Invoke(null,a);
 static T Field<T>(Type t,string f)=>(T)t.GetField(f,F).GetValue(null);
 static IDictionary Map(string name)=>Field<IDictionary>(typeof(StrategicSupport),name);
 static void Check(bool ok,string why){n++;if(!ok)throw new Exception("Native174: "+why);}
 static void StartupFlags(){foreach(var c in AKPDLMELHJO.GLCKKGJNMFO.Values){var original=c.Generated;c.Generated=()=>{original?.Invoke();if(c.Last){c.Last.m_isStarting=true;c.Last.gameObject.SetActive(true);}};}}
 public static void Run(){
  Fixture(typeof(JointOffense162Tests),"Setup",300000);StartupFlags();Fixture(typeof(JointOffense162Tests),"Drain");
  var teams=JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>(bool)Call("JointAttackOwned",t)).ToList();
  Check(teams.Count==2&&Map("jointAttacks").Count==1,"real native first-frame startup flags cannot cancel sufficient joint attack");
  Check(teams.All(t=>t.m_isStarting&&t.gameObject.activeSelf&&!t.Dismissed),"approval preserves startup flag for native coroutine and reactivates hosts");
  foreach(var t in teams){Check((bool)Call("CanNativeMuster",t),"starting without departed children is preparable");t.m_isStarting=false;Check((bool)Call("GuardAttackStart",t),"native resumed startup allowed exactly before child creation");t.m_startAssembleDay=1;t.m_listAssemblyCtrl.Add(new());Check(!(bool)Call("CanNativeMuster",t),"already started children never get relocated");Check(!(bool)Call("GuardAttackStart",t),"repeated startup cannot duplicate children");}
  Fixture(typeof(JointOffense162Tests),"Tick");Check(Map("jointAttacks").Count==1,"host coordinates are not physical arrival");
  foreach(var t in teams){t.m_listAssemblyCtrl.Clear();t.m_deployState=BCLMBKEEEMG.Camp;}
  long men=teams.Sum(t=>(long)t.GetSoldierNum(false)),food=teams.Sum(t=>(long)t.GetFood());Fixture(typeof(JointOffense162Tests),"Tick");
  var lead=JCCFMNEPIHL.NHMPIFHGAEK.Values.Single(t=>t.m_targetCity==Field<DPEPLODJFLG>(typeof(JointOffense162Tests),"target").GNBJMIDPNMF&&!t.Dismissed);Check(lead.GetSoldierNum(false)==men&&lead.GetFood()==food&&Map("jointAttacks").Count==0,"native arrivals merge and attack conserving soldiers and food");
  foreach(string state in new[]{"battle","target","march","started"}){var t=new Wo_DeployTeamCtrl{m_isStarting=true};if(state=="battle")t.m_warInfo=new();if(state=="target")t.m_targetWarInfo=new();if(state=="march")t.m_deployState=BCLMBKEEEMG.Expedition;if(state=="started")t.m_startAssembleDay=1;Check(!(bool)Call("CanNativeMuster",t),"startup relaxation cannot adopt "+state);}
  Fixture(typeof(Joint145Tests),"Setup");StartupFlags();Fixture(typeof(Joint145Tests),"Drain","HuntSteps",new object[]{FDJBDOAONLG.FNILOFPFKJE["F"]});
  var hunters=JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>Map("huntOrders").Contains(t.Pointer)).ToList();Check(hunters.Count==2&&Map("jointHunts").Count==1,"native startup flags cannot cancel joint hunt");
  Check(hunters.All(t=>t.m_isStarting&&!t.Dismissed&&t.gameObject.activeSelf),"hunt also preserves native startup and resumes hosts");

  // Observation hooks must neither modify armies nor mistake recycling for loss.
  foreach(string mode in new[]{"merge","returned","retained","missing","error","private"}){
   Fixture(typeof(Native173Tests),"SupplySetup",true);
   var w=Field<BKEDHFGELMK>(typeof(Native173Tests),"war");var recipient=Field<Wo_DeployTeamCtrl>(typeof(Native173Tests),"army");var home=Field<DPEPLODJFLG>(typeof(Native173Tests),"source");
   var donor=new Wo_DeployTeamCtrl{m_id=99999,m_belongPower="F",m_targetWarInfo=w,m_assembleCity=home.GNBJMIDPNMF,Food=1234};
   donor.m_dicDeployArmy["audit-unit"]=new(){new(){CMHBAAEHCPF=321}};JCCFMNEPIHL.NHMPIFHGAEK[donor.m_id]=donor;
   if(mode=="private")donor.m_isPrivate=true;
   var before=Call("CaptureArmyTransfer",donor,mode=="merge"?recipient:null,mode);
   Check(donor.Food==1234&&donor.GetSoldierNum(false)==321,"capture is read-only "+mode);
   if(mode=="private"){Check(before==null,"private army not observed");continue;}
   if(mode=="merge")donor.MergeToTeam(recipient);
   if(mode=="returned"){home.AMPFPDCFKML.PBJLDMLAPFH.Add(donor.m_dicDeployArmy["audit-unit"][0]);JCCFMNEPIHL.NHMPIFHGAEK.Remove(donor.m_id);}
   if(mode=="missing")JCCFMNEPIHL.NHMPIFHGAEK.Remove(donor.m_id);
   string expected=mode=="merge"?"battle-units-present":mode=="returned"?"returned-home":mode=="missing"?"handoff-not-verified":mode=="error"?"native-error":"army-retained";
   Check((string)Call("ArmyTransferResult",before,mode=="error"?new Exception("test"):null)==expected,"actual troop identities distinguish "+mode);
   Check((mode=="merge"?recipient.Food:donor.Food)==1234,"result leaves native food unchanged "+mode);
  }
  Console.WriteLine($"PASS Native174 {n} native initial-frame assembly regressions (boundary doubles, not gameplay)");
 }
}
