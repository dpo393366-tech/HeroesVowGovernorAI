using System;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Reflection;using UnityEngine;
public static class Audit92Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int count;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static void Check(bool ok,string why){count++;if(!ok)throw new Exception("R92: "+why);}
 static object Fixture(Type t,string name,params object[] a)=>t.GetMethod(name,F).Invoke(null,a);
 static void Drain(string n,params object[] a){foreach(var step in (IEnumerable<string>)Call(n,a)){} }
 static IEnumerable<string> Busy(){while(true)yield return "unrelated-strategy-scan";}
 public static void Run(){
  Fixture(typeof(City80Tests),"Setup",new object[]{new[]{21,9,5}});
  var cities=AKPDLMELHJO.GLCKKGJNMFO.Values.ToList();var faction=FDJBDOAONLG.FNILOFPFKJE["F"];var source=cities[0];
  foreach(var h in source.Roster.Take(11))h.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.PrivateMilitary;
  foreach(var h in source.Roster.Skip(11))h.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.Technology;
  Drain("AdministrativeStaffingSteps",faction);
  Check(source.Roster.Any(h=>h.MoveCalls>0),"21/9/5 imbalance can move private trainers even when native idle pool is empty");
  Check(source.Roster.Skip(11).All(h=>h.MoveCalls==0),"researchers counted locally but never exported");
  var before=source.Roster.Sum(h=>h.MoveCalls);Drain("AdministrativeStaffingSteps",faction);Check(source.Roster.Sum(h=>h.MoveCalls)==before,"native incoming orders prevent duplicate batch transfers");
  Fixture(typeof(StatecraftTests),"Setup");faction=FDJBDOAONLG.FNILOFPFKJE["F"];cities=faction.LHGKFIOICMM().ToArray().ToList();
  var lower=new BFDKMDIGFBB{GNBJMIDPNMF="explore20",ALHLHDEFDIM=23,JEHKKIHCNPA=0,HHOMNPNALFD=0,ONDLDJDFKLE=10};lower.KJIEAGGCDEN.Add(new(){DEDODPGACMI=(JEMJDOIFIDC)8,LCLIOIIPGBA=20,JENFJDPMOJM=1});
  var higher=new BFDKMDIGFBB{GNBJMIDPNMF="explore30",ALHLHDEFDIM=23,JEHKKIHCNPA=0,HHOMNPNALFD=0,ONDLDJDFKLE=20};higher.KJIEAGGCDEN.Add(new(){DEDODPGACMI=(JEMJDOIFIDC)8,LCLIOIIPGBA=30,JENFJDPMOJM=1});
  faction.HKGEOLGAFPF.Add(new(){ABFNAABEOGI=lower});faction.Strategies.Add(higher);int points=faction.LOJDPCMEOKM;
  Check((bool)Call("TryStateStrategy",faction,cities)&&faction.HKGEOLGAFPF.Count==1&&faction.HKGEOLGAFPF[0].ABFNAABEOGI==higher&&faction.LOJDPCMEOKM==points-higher.AEMHJOAKNNJ,"stronger permanent same-family strategy replaces weaker one and pays exactly once");
  Check(!(bool)Call("StrategyDominates",lower,higher),"weaker option cannot replace stronger active strategy");higher.KJIEAGGCDEN.Add(new(){DEDODPGACMI=(JEMJDOIFIDC)11,LCLIOIIPGBA=-5});Check(!(bool)Call("StrategyDominates",higher,lower),"upgrade cannot silently introduce research penalty");
  var research=new BFDKMDIGFBB{GNBJMIDPNMF="research35",ALHLHDEFDIM=10,HHOMNPNALFD=300};faction.DEADJJAOADM[research.GNBJMIDPNMF]=79;
  Check((string)Call("StrategyBlock",faction,research)=="native-cooldown:79","real observed research cooldown explicitly reported and preserved");
  Fixture(typeof(GovernorFeatureTests),"Setup");faction=FDJBDOAONLG.FNILOFPFKJE["F"];cities=faction.LHGKFIOICMM().ToArray().ToList();
  var prisoner=(COAEICEFHJA)Fixture(typeof(GovernorFeatureTests),"Candidate","woman",JDIMJKHCJGI.Female,90,true);
  var queue=(WorkQueue)typeof(StrategicSupport).GetField("work",F).GetValue(null);queue.Clear();queue.Add("faction:F",()=>Busy().GetEnumerator());
  StrategicSupport.StartRecruitmentQueue(30,2);for(int i=0;i<1500&&!cities.SelectMany(c=>c.Roster).Any(h=>h.IPKIALENLGH.CCGJKEPPCCN==prisoner.GNBJMIDPNMF);i++)queue.Pump(10,128,(k,t)=>{},e=>throw e);
  Check(cities.SelectMany(c=>c.Roster).Any(h=>h.IPKIALENLGH.CCGJKEPPCCN==prisoner.GNBJMIDPNMF),"female30 queue starts while unrelated faction strategy coroutine never ends");queue.Clear();
  Fixture(typeof(Relief86Tests),"Setup");faction=FDJBDOAONLG.FNILOFPFKJE["F"];var pathCities=new List<DPEPLODJFLG>();
  for(int i=0;i<8;i++){var c=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","route"+i,(float)i*10);pathCities.Add(c);if(i>0)Fixture(typeof(Relief86Tests),"Link",pathCities[i-1],c);}
  var bad=new DPEPLODJFLG{GNBJMIDPNMF="blocked-city"};bad.AMPFPDCFKML.FCCCAEMCIEL="third";
  pathCities[0].EJIFHEPEFFD[pathCities[7].GNBJMIDPNMF]=new(){BKFHEOCAHJO=new(){bad}};
  JGPEBEJLCDM.RegionAt=v=>pathCities[Math.Clamp((int)Math.Round(v.x/10),0,7)];
  object[] route={pathCities[0].BKBGONADDJA,pathCities[7].BKBGONADDJA,faction,2f,0d,null};
  Check((bool)Call("RouteSeconds",route)&&Math.Abs((double)route[4]-35)<.01,"seven-edge friendly alternative not truncated by old four-city limit");
  pathCities[4].AMPFPDCFKML.FCCCAEMCIEL="third";Check(!(bool)Call("RouteSeconds",route),"unpermitted real intermediate remains blocked");JGPEBEJLCDM.RegionAt=null;
  Partition();CaptiveMutation();BuildGoal();Call("ResetWork");Call("ResetBattleState");Call("ResetDefense");
  Console.WriteLine($"PASS R92 {count} private-trainer transfers, independent recruitment/diplomacy, strategy upgrade, native topology and distributed return checks; native actions mocked.");
 }
 static void Partition(){
  Fixture(typeof(Relief86Tests),"Setup");JCCFMNEPIHL.NHMPIFHGAEK.Clear();AKPDLMELHJO.GLCKKGJNMFO.Clear();JCCFMNEPIHL.CCAGIJJGGCE.Clear();
  var f=FDJBDOAONLG.FNILOFPFKJE["F"];var cities=new List<DPEPLODJFLG>();
  for(int i=0;i<4;i++){var c=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","return"+i,(float)i*10);c.AMPFPDCFKML.PBJLDMLAPFH.Clear();c.Capacity=2;cities.Add(c);if(i>0)Fixture(typeof(Relief86Tests),"Link",cities[i-1],c);}
  var army=new Wo_DeployTeamCtrl{m_id=9200,m_belongPower="F",m_belongGroup="gov",m_assembleCity=cities[0].GNBJMIDPNMF,Food=90000,Combat=6000,m_deployState=BCLMBKEEEMG.Camp,Position=new(0)};
  for(int i=0;i<6;i++){var h=cities[0].Roster[i];army.m_listHero.Add(h);army.m_dicDeployArmy[h.GNBJMIDPNMF]=new(){new KABCPBBBEHB{CMHBAAEHCPF=1000,CombatValue=1000}};}
  JCCFMNEPIHL.NHMPIFHGAEK[army.m_id]=army;JGPEBEJLCDM.RegionAt=v=>cities[Math.Clamp((int)Math.Round(v.x/10),0,3)];Call("RememberCampaign",army);
  var goals=(IDictionary)typeof(StrategicSupport).GetField("campaignGoals",F).GetValue(null);var goal=goals[army.Pointer];goal.GetType().GetField("Returning").SetValue(goal,true);
  Drain("ReturnPartitionSteps",army,goal,f);
  var teams=JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>t.m_belongPower=="F").ToList();
  Check(teams.Sum(t=>t.GetSoldierNum(false))==6000&&teams.Sum(t=>t.GetFood())==90000&&teams.Sum(t=>t.m_listHero.Count)==6,"partition preserves every officer, soldier and ration");
  Check(teams.Count(t=>t.m_isEnterCity)>=2&&teams.Where(t=>t.m_isEnterCity).Select(t=>t.m_targetCity).Distinct().Count()>=2,"army larger than every single city divides into multiple real native return orders");
  foreach(var c in cities)Check(teams.Where(t=>t.m_targetCity==c.GNBJMIDPNMF).Sum(t=>((HashSet<IntPtr>)Call("TeamTroops",t)).Count)<=c.Capacity,"incoming detachments cannot double-book destination capacity");
  JGPEBEJLCDM.RegionAt=null;
 }
 static void CaptiveMutation(){
  Fixture(typeof(StatecraftTests),"Setup");var f=FDJBDOAONLG.FNILOFPFKJE["F"];var c=f.LHGKFIOICMM()[0];var captor=new GCABJCKPBLL{GOFNAOOIJBI="captor"};FDJBDOAONLG.FNILOFPFKJE["captor"]=captor;
  OOAOLFDEOIM.DBFAOPOHEEP["captor"]=new(){GNBJMIDPNMF="captor",AMPFPDCFKML=new(){GDOGLAMADHM="foreign",FCCCAEMCIEL="captor"}};
  captor.Captives90.Add(new(){GNBJMIDPNMF="prisoner",AMPFPDCFKML=new(){FCCCAEMCIEL="F"}});
  var pool=c.Roster.Select(h=>(c,h)).ToList();var scan=((IEnumerable<string>)Call("CaptiveDiplomacySteps",f,pool,new List<COAEICEFHJA>())).GetEnumerator();
  while(scan.MoveNext())if(scan.Current=="ransom-captive")captor.Captives90.Clear();scan.Dispose();Check(c.Roster.All(h=>h.MissionCalls==0),"captive list changing during yielded assessment neither throws nor sends stale release request");
  captor.Captives90.Add(new(){GNBJMIDPNMF="prisoner2",AMPFPDCFKML=new(){FCCCAEMCIEL="F"}});
  Call("ResetWork");var queue=(WorkQueue)typeof(StrategicSupport).GetField("work",F).GetValue(null);queue.Add("faction:F",()=>Busy().GetEnumerator());Call("ScheduleDiplomaticWork",f);
  for(int i=0;i<1000&&!c.Roster.Any(h=>h.Proposal==IIDJKNAKBOM.ReturnCaptive);i++)queue.Pump(10,128,(k,t)=>{},e=>throw e);
  Check(c.Roster.Any(h=>h.Proposal==IIDJKNAKBOM.ReturnCaptive&&h.AidCity=="prisoner2"),"release proposal runs independently of indefinitely busy strategy scan");queue.Clear();

 }
 static void BuildGoal(){
  var fixture=((BKBIKJFPJJC,BKBIKJFPJJC,HLPPHMOHLGP))Fixture(typeof(RenewalTests),"FullGrid");
  var c=(DPEPLODJFLG)typeof(RenewalTests).GetField("c",F).GetValue(null);var f=FDJBDOAONLG.FNILOFPFKJE["F"];var d=(FNAFEMNNBKP)typeof(RenewalTests).GetField("d",F).GetValue(null);
  c.PBEIPCKOKGL.Add(new(){GoalCheck=city=>city.NNJENCFINMD("small-a",false,true).Count>0});int before=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
  Fixture(typeof(RenewalTests),"Run");
  Check(d.FHEGCDAKJMK.Contains(fixture.Item1)&&d.FHEGCDAKJMK.Contains(fixture.Item2)&&before==f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB,"native goal rejection restores originals and money without aborting city scheduler");
  Check(!(bool)Call("DayReady","rebuild-rejected:"+c.GNBJMIDPNMF+":"+fixture.Item3.GNBJMIDPNMF,3d,false),"rejected replacement is not repeated unchanged on the next day");
 }

}
