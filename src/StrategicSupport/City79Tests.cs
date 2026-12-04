using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
public static class City79Tests {
 static int checks;static DPEPLODJFLG c,target;static GCABJCKPBLL f;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,a);
 static void Check(bool b,string why){checks++;if(!b)throw new Exception("R79: "+why);}
 static void Setup(){typeof(StrategicSafetyTests).GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);c=(DPEPLODJFLG)typeof(StrategicSafetyTests).GetField("c",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);f=FDJBDOAONLG.FNILOFPFKJE["F"];OOAOLFDEOIM.DBFAOPOHEEP.Clear();c.Capacity=6;JCCFMNEPIHL.MAFOJGCMMMI.Clear();Wo_TransportTeamCtrl.FailMove=Wo_TransportTeamCtrl.FailDebit=Wo_TransportTeamCtrl.FailRegister=false;
  target=new(){GNBJMIDPNMF="recipient",Roster=new()};target.AMPFPDCFKML.FCCCAEMCIEL="F";target.AMPFPDCFKML.LDLIJCDHLGO="gov";c.PPDFGFECLKN.Add(target);target.PPDFGFECLKN.Add(c);AKPDLMELHJO.GLCKKGJNMFO[target.GNBJMIDPNMF]=target;JCCFMNEPIHL.CCAGIJJGGCE[target.GNBJMIDPNMF]=new(){City=target};
 }
 static void RunTransfer(){foreach(var phase in (IEnumerable<string>)Call("CapacityTransferSteps",c,f)){} }
 static List<Wo_DeployTeamCtrl> Teams()=>JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList();
 static int Room()=>(int)Call("CapacityRoom",target,Teams(),null);
 static COAEICEFHJA Hero(string id,string city,string faction="F"){var h=new COAEICEFHJA{GNBJMIDPNMF=id,AMPFPDCFKML=new(){FCCCAEMCIEL=faction,GDOGLAMADHM=city}};OOAOLFDEOIM.DBFAOPOHEEP[id]=h;return h;}
 static void ClearTimers()=>((IDictionary)typeof(StrategicSupport).GetField("next",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Clear();
 public static void Run(){
  Setup();c.Roster=new();c.Roster.Add(Hero(FDJBDOAONLG.NAOOFCELAOB,c.GNBJMIDPNMF));
  for(int i=0;i<82;i++){var h=Hero("owned"+i,c.GNBJMIDPNMF);c.Roster.Add(h);FDJBDOAONLG.BJKBMIBJOOD.Add(h.GNBJMIDPNMF);}
  for(int i=0;i<7;i++)c.Roster.Add(Hero("neutral"+i,c.GNBJMIDPNMF,""));
  var home=(HashSet<string>)Call("HomeOfficers",c,new List<Wo_DeployTeamCtrl>());
  Check(home.Count==82&&!home.Contains("neutral0"),"actual 83 owned/82 JMI pattern retains 82 faction officers, not seven neutral residents");
  FDJBDOAONLG.MFIFIONMACH.Add("owned0");c.Roster[2].IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.Technology;c.Roster[3].IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.CityMove;
  home=(HashSet<string>)Call("HomeOfficers",c,new List<Wo_DeployTeamCtrl>());
  Check(home.Count==79&&!home.Contains("owned0")&&!home.Contains("owned1")&&!home.Contains("owned2"),"actual party, research and travelling officers excluded from command reserve");
  foreach(var phase in (IEnumerable<string>)Call("AdministrativeStaffingSteps",f)){}
  var moved=c.Roster.Where(h=>h.MoveCalls>0).ToList();
  Check(moved.Count>12&&moved[0].AMPFPDCFKML.FCCCAEMCIEL=="F"&&moved[0].GNBJMIDPNMF!="owned0","independent Xinye relocation works with 82-entry nonparty list");
  var arriving=moved[0];arriving.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.None;arriving.AMPFPDCFKML.GDOGLAMADHM=target.GNBJMIDPNMF;c.Roster.Remove(arriving);target.Roster.Add(arriving);
  foreach(var phase in (IEnumerable<string>)Call("AdministrativeStaffingSteps",f)){}
  Check(target.AMPFPDCFKML.BBDPNDGIEFN==arriving.GNBJMIDPNMF,"actual-party correction allows local appointment after mocked native arrival");
  Setup();var before=c.AMPFPDCFKML.PBJLDMLAPFH.ToArray();c.AMPFPDCFKML.PBJLDMLAPFH.Add(before[0]);Call("NormalizeTroopReferences",c);
  Check(before.SequenceEqual(c.AMPFPDCFKML.PBJLDMLAPFH)&&before.Sum(a=>a.CMHBAAEHCPF)==10000,"only duplicate pointer removed; equal IDs/types in distinct native units preserved");
  var generated=(Wo_DeployTeamCtrl)Call("GenerateSupport",c,500,Teams(),new HashSet<IntPtr>());generated.ReturnUnitsOnDismiss=true;Call("DismissSupport",generated);
  Check(before.SequenceEqual(c.AMPFPDCFKML.PBJLDMLAPFH),"native cancellation returning already-home troops cannot duplicate roster");
  Check(Call("GenerateSupport",c,500,Teams(),new HashSet<IntPtr>())!=null,"another support attempt succeeds after cancellation");
  Setup();RunTransfer();var convoy=JCCFMNEPIHL.MAFOJGCMMMI.Values.Single();
  Check(c.Last==null&&convoy.m_toCity==target.GNBJMIDPNMF&&convoy.m_listArmy.Sum(a=>a.CMHBAAEHCPF)==4000,"overflow uses four-unit native convoy without army assembly");
  Check(target.AMPFPDCFKML.PBJLDMLAPFH.Count==0&&c.AMPFPDCFKML.PBJLDMLAPFH.Count==6,"cargo debited at departure but never credited early");
  Check(Room()==6,"inbound convoy reserves destination slots");
  ClearTimers();RunTransfer();Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==1,"departed cargo cannot be dispatched twice");
  Setup();target.Capacity=2;RunTransfer();Check(JCCFMNEPIHL.MAFOJGCMMMI.Values.Single().m_listArmy.Count==2,"destination room limits convoy");
  Setup();target.Capacity=0;RunTransfer();Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==0,"full destination blocked");
  Setup();target.AMPFPDCFKML.CJOMACINGIP=0;RunTransfer();Check(JCCFMNEPIHL.MAFOJGCMMMI.Values.Single().m_food>0,"food shortage supplied with troop cargo");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK[901]=new(){m_id=901,m_belongPower="enemy",m_targetCity=c.GNBJMIDPNMF};RunTransfer();Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==0,"invaded source never emptied into a civilian convoy");
  Setup();c.HomeOfficerCount=2;RunTransfer();Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==1&&c.Last==null,"troop cargo does not consume the last commanders");
  Setup();target.Capacity=8;var shared=new KABCPBBBEHB();target.AMPFPDCFKML.PBJLDMLAPFH.Add(shared);var inbound=new Wo_DeployTeamCtrl{m_id=901,m_belongPower="F",m_targetCity=target.GNBJMIDPNMF};inbound.m_dicDeployArmy["x"]=new(){shared};JCCFMNEPIHL.NHMPIFHGAEK[901]=inbound;Check(Room()==7,"home/incoming overlap counted once");
  Check(BattlePolicy.AssessNeed(1000,2000,100,0,9,0,1.15,out var reason)==0&&reason=="collapse-before-arrival","late rescue logged separately from covered battle");
  Check(BattlePolicy.AssessNeed(10000,5000,0,0,10,0,1.15,out reason)==0&&reason=="covered-at-arrival","covered forecast labelled accurately");
  Check(BattlePolicy.AssessNeed(1000,2000,0,300,10,0,1.15,out reason)==0&&reason=="enemy-projected-defeated","projected enemy defeat distinguished");
  Setup();target.Capacity=0;var middle=new DPEPLODJFLG{GNBJMIDPNMF="middle",Capacity=0};middle.AMPFPDCFKML.FCCCAEMCIEL="F";middle.AMPFPDCFKML.LDLIJCDHLGO="gov";AKPDLMELHJO.GLCKKGJNMFO["middle"]=middle;target.PPDFGFECLKN.Add(middle);middle.PPDFGFECLKN.Add(target);
  var far=new DPEPLODJFLG{GNBJMIDPNMF="far",Capacity=4};far.AMPFPDCFKML.FCCCAEMCIEL="F";far.AMPFPDCFKML.LDLIJCDHLGO="gov";AKPDLMELHJO.GLCKKGJNMFO["far"]=far;middle.PPDFGFECLKN.Add(far);far.PPDFGFECLKN.Add(middle);JCCFMNEPIHL.CCAGIJJGGCE["far"]=new(){City=far};RunTransfer();Check(JCCFMNEPIHL.MAFOJGCMMMI.Values.Any(t=>t.m_toCity=="far"),"three-hop friendly recipient found when nearer cities are full");
  Setup();var iterator=((IEnumerable<string>)Call("CapacityTransferSteps",c,f)).GetEnumerator();Check(iterator.MoveNext(),"capacity scan yields before native commit");c.Capacity=20;while(iterator.MoveNext()){}iterator.Dispose();Check(c.Last==null,"new capacity completed during scan cancels obsolete redistribution");
  var rng=new Random(7918);for(int i=0;i<200;i++){Setup();int capacity=rng.Next(2,11),space=rng.Next(0,11);c.Capacity=capacity;target.Capacity=space;RunTransfer();int sent=JCCFMNEPIHL.MAFOJGCMMMI.Values.Sum(t=>t.m_listArmy.Count);Check(sent<=10-capacity&&sent<=space&&sent<=8&&Room()>=0,"random transfers honor source surplus, destination slots and minimum garrison");}
  Console.WriteLine($"PASS R79 {checks} checks; native roster/relocation/capacity lifecycle mocked, not live-game proof.");
 }
}
