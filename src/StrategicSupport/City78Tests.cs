using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
public static class City78Tests {
 static int checks;static DPEPLODJFLG c;static GCABJCKPBLL f;static FNAFEMNNBKP d;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,a);
 static void Check(bool ok,string why){if(!ok)throw new Exception("R78: "+why);checks++;}
 static void Setup(){typeof(MaintenanceTests).GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);object Field(string n)=>typeof(MaintenanceTests).GetField(n,BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);c=(DPEPLODJFLG)Field("c");f=(GCABJCKPBLL)Field("f");d=(FNAFEMNNBKP)Field("d");OOAOLFDEOIM.DBFAOPOHEEP.Clear();}
 static HLPPHMOHLGP Def(string id,int cap=0,string basis=null){var b=new HLPPHMOHLGP{GNBJMIDPNMF=id,OKEJELMFEKC=cap,MLPFGCCJPMJ=basis};OOAOLFDEOIM.NFDNLJELMEC[id]=b;return b;}
 static BKBIKJFPJJC Add(HLPPHMOHLGP b){var x=new BKBIKJFPJJC{POOICJGIGFM=b,CKACGEEMJAH=d};d.FHEGCDAKJMK.Add(x);return x;}
 static void Overload(){c.Capacity=9;for(int i=0;i<16;i++)c.AMPFPDCFKML.PBJLDMLAPFH.Add(new());}
 public static void Run(){
  Setup();Overload();Check((int)Call("CapacityShortfall",c)==7,"actual 16 units vs 9 capacity gives shortage 7");
  var barrack=Def("barracks",2);var plan=Call("ReadRenewalGoals",c,f);var targets=(IDictionary)plan.GetType().GetField("Buildings").GetValue(plan);
  Check(targets.Contains("barracks")&&c.PBEIPCKOKGL.Count==0,"internal capacity goal without editing native city goals");
  var pending=Add(barrack);pending.PNOHAKFCNCM=0;Check((int)Call("CapacityShortfall",c)==0,"wait for committed capacity construction rather than duplicate blindly");
  pending.PNOHAKFCNCM=100;c.Capacity=11;Check((int)Call("CapacityShortfall",c)==5,"re-evaluate native capacity after completion");
  var up=Def("high-barracks",3,"barracks");pending.POOICJGIGFM=up;pending.PNOHAKFCNCM=0;Check((int)Call("CapacityShortfall",c)==0,"pending direct upgrade also waits");
  Setup();Overload();barrack=Def("barracks",2);barrack.TechAllowed=false;plan=Call("ReadRenewalGoals",c,f);targets=(IDictionary)plan.GetType().GetField("Buildings").GetValue(plan);Check(!targets.Contains("barracks"),"no illegal locked construction");
  Setup();Overload();var damaged=Add(Def("damaged-market"));damaged.LKIDHIAAKLF=400;var basic=Def("barracks",2);var x=Add(basic);up=Def("high-barracks",3,"barracks");
  var rich=Def("rich-market",0,"damaged-market");rich.GIIPKLLADOL=10000;
  var cash=(long)f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
  bool capacityFirst=false;
  foreach(var step in (IEnumerable<bool>)Call("MaintenanceSteps",c,f))if(step&&x.POOICJGIGFM==up&&damaged.POOICJGIGFM.GNBJMIDPNMF=="damaged-market")capacityFirst=true;
  Check(damaged.LKIDHIAAKLF==650&&x.POOICJGIGFM==up,"repair and urgent capacity upgrade both happen in same visit");
  Check(capacityFirst&&damaged.POOICJGIGFM==rich,"capacity upgrade precedes optional economy upgrade within expanded batch");
  Check(cash-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==1238,"repair and both upgrades each paid once");
  Setup();Overload();basic=Def("barracks",2);x=Add(basic);up=Def("high-barracks",3,"barracks");pending=Add(basic);pending.PNOHAKFCNCM=0;
  foreach(var step in (IEnumerable<bool>)Call("MaintenanceSteps",c,f)){}
  Check(x.POOICJGIGFM==basic,"unfinished capacity expansion prevents another optional upgrade");
  Setup();for(int i=0;i<1024;i++)OOAOLFDEOIM.DBFAOPOHEEP["h"+i]=new(){AMPFPDCFKML=new(){FCCCAEMCIEL="other"}};
  var missions=new List<COAEICEFHJA>();var pool=new List<(DPEPLODJFLG City,COAEICEFHJA Hero)>();
  var iterator=((IEnumerable<string>)Call("StateOfficerSteps",new List<DPEPLODJFLG>{c},f,pool,missions)).GetEnumerator();
  Check(iterator.MoveNext()&&iterator.Current=="mission-registry"&&pool.Count==0,"global mission scan yields before processing all officers");
  int steps=1;while(iterator.MoveNext())steps++;iterator.Dispose();Check(steps>=128&&missions.Count==0,"global scan sliced and irrelevant officers excluded");
  Setup();var destination=new DPEPLODJFLG{GNBJMIDPNMF="new-city",Roster=new()};destination.AMPFPDCFKML.FCCCAEMCIEL=f.GOFNAOOIJBI;destination.AMPFPDCFKML.LDLIJCDHLGO="gov";
  AKPDLMELHJO.GLCKKGJNMFO[destination.GNBJMIDPNMF]=destination;c.PPDFGFECLKN.Add(destination);destination.PPDFGFECLKN.Add(c);c.Roster=new();
  for(int i=0;i<10;i++){var h=new COAEICEFHJA{GNBJMIDPNMF="staff"+i,AMPFPDCFKML=new(){FCCCAEMCIEL=f.GOFNAOOIJBI,GDOGLAMADHM=c.GNBJMIDPNMF}};for(int k=0;k<h.Ability.Length;k++)h.Ability[k]=i<5?80:30;c.Roster.Add(h);OOAOLFDEOIM.DBFAOPOHEEP[h.GNBJMIDPNMF]=h;}
  c.Roster[1].IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.Technology;
  foreach(var phase in (IEnumerable<string>)Call("AdministrativeStaffingSteps",f)){}
  var moved=c.Roster.Where(h=>h.MoveCalls>0).ToList();
  Check(moved.Count>=2&&c.AMPFPDCFKML.PBJLDMLAPFH.Count==0&&destination.AMPFPDCFKML.PBJLDMLAPFH.Count==0,"officer relocates with zero source and destination troops");
  Check(moved[0].IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.CityMove&&moved[0].AMPFPDCFKML.GDOGLAMADHM==c.GNBJMIDPNMF,"native travel begins without teleporting city membership");
  Check(string.IsNullOrEmpty(destination.AMPFPDCFKML.BBDPNDGIEFN)&&!string.IsNullOrEmpty(c.AMPFPDCFKML.BBDPNDGIEFN),"mayor is appointed locally, never before arriving");
  Check(moved[0].Ability[0]>=50&&c.Roster[1].MoveCalls==0,"capacity-independent move retains researchers and chooses capable officer");
  var arrived=moved[0];arrived.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.None;arrived.AMPFPDCFKML.GDOGLAMADHM=destination.GNBJMIDPNMF;c.Roster.Remove(arrived);destination.Roster.Add(arrived);
  foreach(var phase in (IEnumerable<string>)Call("AdministrativeStaffingSteps",f)){}
  Check(destination.AMPFPDCFKML.BBDPNDGIEFN==arrived.GNBJMIDPNMF&&arrived.MoveCalls==1,"arrival allows mayor appointment and preserves it without moving back");
  var civilians=c.Roster.Where(h=>h.GNBJMIDPNMF!=c.AMPFPDCFKML.BBDPNDGIEFN&&h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.None).Take(2).ToArray();
  civilians[0].HGJDKKPPEKO.DEDODPGACMI=DOAHFMMBMJC.Manage;
  Check(!(bool)Call("AdministrativeCandidate",civilians[0],c,new List<DPEPLODJFLG>{c,destination}),"sole civil worker retained");
  civilians[1].HGJDKKPPEKO.DEDODPGACMI=DOAHFMMBMJC.Manage;
  Check((bool)Call("AdministrativeCandidate",civilians[0],c,new List<DPEPLODJFLG>{c,destination}),"surplus assigned civil worker can move instead of staffing deadlock");
  void BattleSetup(){typeof(BattleIntegrationTests).GetMethod("Setup",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);}
  object BattleField(string n)=>typeof(BattleIntegrationTests).GetField(n,BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
  BattleSetup();var supportCity=(DPEPLODJFLG)BattleField("source");var war=(BKEDHFGELMK)BattleField("war");
  var originalArmy=new Wo_DeployTeamCtrl{m_id=777,m_belongPower="F",m_assembleCity=supportCity.GNBJMIDPNMF,m_warInfo=war};
  originalArmy.m_dicDeployArmy["original"]=Enumerable.Range(0,20).Select(_=>new KABCPBBBEHB()).ToList();JCCFMNEPIHL.NHMPIFHGAEK[777]=originalArmy;
  Call("Assess",war,0d,true);Call("Assess",war,10d,true);
  Check(supportCity.Calls==1&&supportCity.Last.GetSoldierNum(false)==6000&&supportCity.AMPFPDCFKML.PBJLDMLAPFH.Count==4,"original engaged 20k does not require impossible 18k home reserve from a 10k garrison");
  Check(typeof(StrategicSupport).GetField("battleOriginalReserveExclusions",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null)==null,"battle reserve context restored after support generation");
  BattleSetup();supportCity=(DPEPLODJFLG)BattleField("source");war=(BKEDHFGELMK)BattleField("war");
  var frontier=new DPEPLODJFLG{GNBJMIDPNMF="other-front",Power=20000};frontier.AMPFPDCFKML.FCCCAEMCIEL="enemy";frontier.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=frontier.Power});supportCity.PPDFGFECLKN.Add(frontier);
  Call("Assess",war,0d,true);Call("Assess",war,10d,true);Check(supportCity.Calls==1&&supportCity.Last.GetSoldierNum(false)==4000,"potential nearby border army raises emergency retention to sixty percent without absolute all-neighbours veto");
  Console.WriteLine($"PASS R78 checks={checks}; capacity/repair/sliced mission scan native calls mocked, no gameplay/FPS claim.");
 }
}

public partial class COAEICEFHJA {
 public int MoveCalls;public void HBEFCIIHEGK(string target,int mode,bool immediate){MoveCalls++;IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.CityMove;IPKIALENLGH.AMBCADBFLDK=AMPFPDCFKML.GDOGLAMADHM;IPKIALENLGH.ECGCOGKJHGL=target;}
}
