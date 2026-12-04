using System;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;
public static class Decision93Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int count;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static object Fixture(Type t,string n,params object[] a)=>t.GetMethod(n,F).Invoke(null,a);
 static void Check(bool ok,string why){count++;if(!ok)throw new Exception("Decision93: "+why);}
 static void Drain(string n,params object[] a){int steps=0;foreach(var phase in (IEnumerable<string>)Call(n,a))if(++steps>20000)throw new Exception("unbounded "+n);}
 static void Setup(){Fixture(typeof(Relief86Tests),"Setup");((IDictionary)typeof(StrategicSupport).GetField("threatRoads",F).GetValue(null)).Clear();}
 static DPEPLODJFLG City(string id,float x)=>(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City",id,x);
 static List<Wo_DeployTeamCtrl> Teams()=>JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList();
 static Wo_DeployTeamCtrl Send(DPEPLODJFLG s,DPEPLODJFLG d,GCABJCKPBLL f)=>(Wo_DeployTeamCtrl)Call("GenerateMarchRelief",s,d,f,999999,30d,Teams(),Call("AttackReserved",Teams()));
 public static void Run(){
  Setup();var f=FDJBDOAONLG.FNILOFPFKJE["F"];var city=City("Lujiang",0);var shield=City("friendly-screen",10);var enemy=City("enemy-road",20);enemy.AMPFPDCFKML.FCCCAEMCIEL="enemy";city.PPDFGFECLKN.Add(enemy);enemy.EJIFHEPEFFD[city.GNBJMIDPNMF]=new(){BKFHEOCAHJO=new(){shield}};
  Check((long)Call("BorderThreat",city,f,Teams())==0,"enemy behind a native friendly intermediate is not direct home threat");
  object[] args={city,f,Teams(),null};var waves=(List<TimedBorderDefense.Wave>)Call("CounterattackWaves",args);Check(waves.Count==0&&((string)args[3]).Contains("screened-by:friendly-screen"),"screening reason retained in timing diagnostic");
  shield.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check((long)Call("BorderThreat",city,f,Teams())>0,"capture of screening city immediately restores actual threat");
  NavMesh.Detour=50;((IDictionary)typeof(StrategicSupport).GetField("threatRoads",F).GetValue(null)).Clear();args=new object[]{city,f,Teams(),null};waves=(List<TimedBorderDefense.Wave>)Call("CounterattackWaves",args);Check(waves.Count==1&&waves[0].At>50,"counterattack ETA uses physical road detour instead of straight distance");
  Setup();f=FDJBDOAONLG.FNILOFPFKJE["F"];city=City("Lujiang",0);var front=AKPDLMELHJO.GLCKKGJNMFO["front"];for(int i=0;i<3;i++)city.AMPFPDCFKML.PBJLDMLAPFH.Add(new());Fixture(typeof(Relief86Tests),"Expose",city,1000f);
  Check(Call("GenerateSupport",city,999999,Teams(),Call("AttackReserved",Teams()))==null,"reproduce thirteen-unit source blocked by absolute border sum");
  var sent=Send(city,front,f);Check(sent!=null&&sent.GetSoldierNum(false)>0,"confirmed incoming attack permits close first wave before battle begins");
  Check(Send(city,front,f)==null,"repeated urgent wave cannot recursively drain baseline reserve");
  Call("BackfillAfterCommit",city,front,f);Check(((WorkQueue)typeof(StrategicSupport).GetField("work",F).GetValue(null)).Count>0,"successful first wave immediately schedules rear replenishment assessment");
  JCCFMNEPIHL.NHMPIFHGAEK[901]=new(){m_id=901,m_belongPower="enemy",m_targetCity=city.GNBJMIDPNMF};Check(Send(city,front,f)==null,"actual redirected attack at donor blocks further export");
  Setup();f=FDJBDOAONLG.FNILOFPFKJE["F"];city=City("A",0);front=AKPDLMELHJO.GLCKKGJNMFO["front"];var rear=City("rear",10);Fixture(typeof(Relief86Tests),"Link",city,rear);Fixture(typeof(Relief86Tests),"Expose",city,1000f);
  Drain("RegionalCoverSteps",city,front,new HashSet<string>());Check(((IDictionary)typeof(StrategicSupport).GetField("coverOrders",F).GetValue(null)).Count==1,"real rear order exists before any loan credit");
  sent=Send(city,front,f);Check(sent!=null&&sent.GetSoldierNum(false)==1000,"urgent branch now consumes real timely rear cover with no phantom troops");
  rear.Last.m_targetCity="manual";Check(Send(city,front,f)==null|| (long)Call("HomeSoldiers",city,Teams())>=3500,"cancelled cover cannot lend below persistent physical floor");
  Setup();f=FDJBDOAONLG.FNILOFPFKJE["F"];var target=City("target",0);var near=City("looks-near",5);var far=City("looks-far",20);var via=City("long-road",100);near.EJIFHEPEFFD[target.GNBJMIDPNMF]=new(){BKFHEOCAHJO=new(){via}};JGPEBEJLCDM.RegionAt=p=>p.x>90?via:p.x>10?far:p.x>2?near:target;
  var ranked=new List<(DPEPLODJFLG City,double Length)>();Drain("RankCityRoutes",new[]{near,far},target,f,true,ranked);Check(ranked.Count==2&&ranked[0].City==far&&ranked[0].Length==20&&ranked[1].Length==195,"all city priorities rank real road length, not map proximity");
  var army=new Wo_DeployTeamCtrl{m_belongPower="F",Position=new(0),m_deployState=BCLMBKEEEMG.Expedition};army.m_listMovePos.Add(new(5));NavMesh.Detour=30;Check((double)Call("ArmyRemainingRoad",army,new Vector3(10))==70,"partial army route resolves actual remaining detour");NavMesh.Blocked=true;Check(double.IsPositiveInfinity((double)Call("ArmyRemainingRoad",army,new Vector3(10))),"unreachable tail cannot create fictional straight-line arrival");NavMesh.Blocked=false;NavMesh.Detour=0;JGPEBEJLCDM.RegionAt=null;
  Missions();Call("ResetWork");Call("ResetDefense");Console.WriteLine($"PASS Decision93 {count} real-road ranking, screened threat, urgent relay and native rescue/raid checks; native actions mocked, not gameplay.");
 }
 static void Missions(){
  Fixture(typeof(StatecraftTests),"Setup");var f=FDJBDOAONLG.FNILOFPFKJE["F"];var cities=f.LHGKFIOICMM().ToArray().ToList();var home=cities[0];var prison=new DPEPLODJFLG{GNBJMIDPNMF="prison"};prison.AMPFPDCFKML.FCCCAEMCIEL="enemy";AKPDLMELHJO.GLCKKGJNMFO[prison.GNBJMIDPNMF]=prison;f.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};home.PPDFGFECLKN.Add(prison);
  var captive=new COAEICEFHJA{GNBJMIDPNMF="captured-ally",NJGELJHBCOF=true,AMPFPDCFKML=new(){FCCCAEMCIEL="F",GDOGLAMADHM=home.GNBJMIDPNMF}};prison.MGPAICLDMPP.Add(captive);
  var pool=(List<(DPEPLODJFLG City,COAEICEFHJA Hero)>)Call("StateOfficers",cities,f);
  Drain("ActiveSchemeSteps",f,cities,pool,new List<COAEICEFHJA>(),true);var rescue=home.Roster.SingleOrDefault(h=>h.IPKIALENLGH.ECILMAJEDLI==MPIIMPCPOKJ.Rescue&&h.MissionCalls==1);Check(rescue!=null&&rescue.Target==prison.GNBJMIDPNMF&&rescue.IPKIALENLGH.CCGJKEPPCCN==captive.GNBJMIDPNMF,"native Rescue uses actual prison city, not captive former home");
  Check((bool)Call("CaptiveMissionPending",new List<COAEICEFHJA>{rescue},captive.GNBJMIDPNMF),"rescue prevents duplicate ransom");
  var ransom=new COAEICEFHJA();ransom.PGPOHNHKHLI("enemy",new(){DEDODPGACMI=IIDJKNAKBOM.ReturnCaptive,HHDEKBPPBEO=captive.GNBJMIDPNMF});Check((bool)Call("CaptiveMissionPending",new List<COAEICEFHJA>{ransom},captive.GNBJMIDPNMF),"native ransom proposal prevents duplicate rescue after reload");
  var victim=new COAEICEFHJA{GNBJMIDPNMF="enemy-officer",AMPFPDCFKML=new(){FCCCAEMCIEL="enemy",GDOGLAMADHM=prison.GNBJMIDPNMF}};prison.Roster=new(){victim};pool=(List<(DPEPLODJFLG City,COAEICEFHJA Hero)>)Call("StateOfficers",cities,f);
  Drain("ActiveSchemeSteps",f,cities,pool,(List<COAEICEFHJA>)Call("ActiveMissions",f),false);Check(home.Roster.Any(h=>h.MissionCalls==1&&h.IPKIALENLGH.ECILMAJEDLI==MPIIMPCPOKJ.Murder&&h.IPKIALENLGH.CCGJKEPPCCN==victim.GNBJMIDPNMF),"native raid travels to eligible hostile officer without forcing outcome");
  victim.NJGELJHBCOF=true;Check(!(bool)Call("SchemeTargetPresent",prison,victim,f,MPIIMPCPOKJ.Murder),"already captured enemy is not a raid target");
  Check(StatecraftPolicy.MissionSlots(3,0,0,false)==0&&StatecraftPolicy.MissionSlots(6,0,0,true)==0,"rear and border retain minimum local staff");
  Check(StatecraftPolicy.MissionSlots(24,0,0,false)==4&&StatecraftPolicy.MissionSlots(20,0,4,false)==0,"more active missions still enforce shared cap");
 }
}
