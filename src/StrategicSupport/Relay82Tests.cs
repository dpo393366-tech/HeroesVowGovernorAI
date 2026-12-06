using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using UnityEngine;
public partial class Wo_DeployTeamCtrl {
 public int WarMoveCalls;public void MoveToWarInfo(BKEDHFGELMK w,bool option){WarMoveCalls++;m_targetWarInfo=w;m_targetCity="";m_deployState=BCLMBKEEEMG.Expedition;m_listMovePos.Clear();m_listMovePos.Add(w.HBDCHNBAMFL);}
}
public static class Relay82Tests {
 static int checks;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,a);
 static void Check(bool b,string s){checks++;if(!b)throw new Exception("R82: "+s);}
 static int Need(double at,List<ReinforcementTimeline.Wave> waves,out string reason)=>ReinforcementTimeline.Need(10000,30000,100,0,at,at,waves,new List<ReinforcementTimeline.Wave>(),1.15,0,out reason,out _);
 public static void RunAll(){
  Check(Need(120,new List<ReinforcementTimeline.Wave>(),out string reason)==0&&reason=="collapse-before-wave","far city alone cannot rescue a collapsed front");
  Check(Need(40,new List<ReinforcementTimeline.Wave>(),out _)>0,"near city can send before collapse despite insufficient final strength");
  Check(Need(120,new List<ReinforcementTimeline.Wave>(){new(40,5000)},out _)>0,"near first wave extends survival for later distant wave");
  Check(Need(170,new List<ReinforcementTimeline.Wave>(){new(40,5000),new(120,6000)},out _)>0,"second wave extends survival for third wave");
  Check(Need(120,new List<ReinforcementTimeline.Wave>(){new(130,50000)},out reason)==0&&reason=="collapse-before-wave","late incoming soldiers not counted before arrival");
  Check(Need(120,new List<ReinforcementTimeline.Wave>(){new(100,5000)},out reason)==0,"arrival exactly at collapse is not assumed safe");
  Check(Need(120,new List<ReinforcementTimeline.Wave>(){new(40,50000)},out reason)==0&&reason=="covered-by-timed-waves","adequate timely wave prevents redundant armies");
  Check(Need(120,new List<ReinforcementTimeline.Wave>(){new(40,1000)},out reason)==0,"too-small first wave does not falsely enable late rescue");
  Check(ReinforcementTimeline.Need(10000,10000,0,0,20,20,new List<ReinforcementTimeline.Wave>(),new List<ReinforcementTimeline.Wave>(),1.15,0,out _,out _)==0,"equal stable front avoids reciprocal arms race");
  Check(ReinforcementTimeline.Need(10000,10000,0,0,20,60,new List<ReinforcementTimeline.Wave>(),new List<ReinforcementTimeline.Wave>(){new(40,20000)},1.15,0,out _,out _)>0,"known enemy follow-up triggers preventive reinforcement");
  Check(ReinforcementTimeline.Need(10000,0,100,0,20,80,new List<ReinforcementTimeline.Wave>(),new List<ReinforcementTimeline.Wave>(){new(60,30000)},1.15,60,out _,out _)>0,"precontact defender not depleted before enemy arrives");
  Check(ReinforcementTimeline.Need(10000,30000,10,10000,20,20,new List<ReinforcementTimeline.Wave>(),new List<ReinforcementTimeline.Wave>(),1.15,0,out _,out _)>0,"short enemy casualty burst never promises total victory");
  ObservedAttrition160();
  Check(ReinforcementTimeline.Need(10000,30000,100,0,double.PositiveInfinity,120,new List<ReinforcementTimeline.Wave>(),new List<ReinforcementTimeline.Wave>(),1.15,0,out _,out _)==0,"invalid ETA rejected");
  Check(ReinforcementTimeline.Need(10000,30000,100,0,20,20,new List<ReinforcementTimeline.Wave>(){new(double.NaN,5000)},new List<ReinforcementTimeline.Wave>(),1.15,0,out _,out _)==0,"invalid arrival rejected");
  // Reset/load and day-boundary scheduling use real iterator/queue integration.
  typeof(Campaign81Tests).GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
  Call("ResetDefense");Call("ResetWork");
  foreach(var step in (IEnumerable<string>)Call("DefensePulse")){}
  var queue=(WorkQueue)typeof(StrategicSupport).GetField("work",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
  Check(queue.Count>=2,"daily pulse schedules defense and city decisions without native governor callback");
  int n=queue.Count;foreach(var step in (IEnumerable<string>)Call("DefensePulse")){}Check(queue.Count==n,"same-day duplicate jobs coalesced");
  Call("ResetWork");foreach(var step in (IEnumerable<string>)Call("DefensePulse")){}Check(queue.Count==0,"unchanged day does not requeue complete city analysis");
  FDJBDOAONLG.PLOCBFJAEHB++;foreach(var step in (IEnumerable<string>)Call("DefensePulse")){}Check(queue.Count>=2,"next day resumes governor decisions");
  Call("ResetWork");Call("ResetDefense");
  BattleRelay();DefenseLifecycle();
  var random=new Random(8219);
  for(int i=0;i<1000;i++){
   double own=random.Next(1000,50000),foe=random.Next(50000,100000),loss=random.Next(1,50),eta=random.Next(1,15);
   int baseline=ReinforcementTimeline.Need(own,foe,loss,0,eta,eta,new List<ReinforcementTimeline.Wave>(),new List<ReinforcementTimeline.Wave>(),1.15,0,out _,out _);
   int aided=ReinforcementTimeline.Need(own,foe,loss,0,eta,eta,new List<ReinforcementTimeline.Wave>{new(0,1000)},new List<ReinforcementTimeline.Wave>(),1.15,0,out _,out _);
   Check(aided<=baseline,"earlier real reinforcement cannot increase needed additional soldiers");
  }
  Console.WriteLine($"PASS {checks} R82 relay timeline and daily scheduler checks; native movement not verified");
 }
 static void ObservedAttrition160(){
  var empty=Array.Empty<ReinforcementTimeline.Wave>();
  int Forecast(double a,double b,double al,double bl,double eta,IReadOnlyList<ReinforcementTimeline.Wave> friends=null,IReadOnlyList<ReinforcementTimeline.Wave> enemies=null)
   =>ReinforcementTimeline.Need(a,b,al,bl,eta,eta,friends??empty,enemies??empty,1.15,0,out _,out _);
  // Actual 22:09:55 battle: slightly fewer troops, but enemy losses are higher.
  // Old logic requested 28,088 at 70.8 seconds, then consumed every incoming
  // wave in the forecast and dispatched 26 armies across successive passes.
  foreach(double eta in new[]{0d,20,70.8,77.6,92.4,99.6,111.2,116.7,120,127.3,142.2,157,190.4,220.6,300}){
   Check(Forecast(91609,94996,919.5,1248.5,eta)==0,"live slight disadvantage does not recruit all cities at ETA "+eta);
   Check(Forecast(82975,82665,931,1284.5,eta)==0,"live improving front does not invent late deficit at ETA "+eta);
  }
  Check(Forecast(50000,100000,100,200,300)>0,"real large deficit still requests support under common confidence interval");
  Check(Forecast(50000,100000,100,200,300,new[]{new ReinforcementTimeline.Wave(100,40000)})==0,"committed timely wave covers genuine deficit without invented later attrition");
  Check(Forecast(50000,100000,100,200,300,new[]{new ReinforcementTimeline.Wave(301,40000)})>0,"late wave cannot cover current candidate arrival");
  Check(Forecast(91609,94996,919.5,1248.5,100,null,new[]{new ReinforcementTimeline.Wave(80,50000)})>0,"known enemy reinforcements still trigger aid after confidence cutoff");
  Check(Forecast(91609,94996,2000,100,20)>0,"worsening losses trigger reachable early support");
  Check(ReinforcementTimeline.Need(91609,94996,2000,100,70,70,empty,empty,1.15,0,out var reason,out var hold)==0&&reason=="collapse-before-wave"&&Math.Abs(hold-91609d/2000)<.001,"real collapse before arrival is not hidden by confidence cap");
  int original=Forecast(50000,100000,100,200,300);
  Check(Forecast(50000,100000,100,200,300,new[]{new ReinforcementTimeline.Wave(25,0),new ReinforcementTimeline.Wave(125,0),new ReinforcementTimeline.Wave(275,0)})==original,"splitting timeline never renews loss confidence budget");
  Check(ReinforcementTimeline.Need(10000,30000,10,10000,20,20,empty,empty,1.15,0,out _,out _,true)>0,"precontact safety allowance remains bounded and conservative");
 }
 static T Field<T>(Type t,string n)=>(T)t.GetField(n,BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
 static void BattleRelay(){
  typeof(BattleIntegrationTests).GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
  UnityEngine.AI.NavMesh.Blocked=false;UnityEngine.AI.NavMesh.Detour=0;JGPEBEJLCDM.Region=null;
  Vow.Waves.ReserveWaves.Set(null,90);
  var near=Field<DPEPLODJFLG>(typeof(BattleIntegrationTests),"source");
  DPEPLODJFLG City(string name,float x){var c=(DPEPLODJFLG)typeof(BattleIntegrationTests).GetMethod("City",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{name,"F"});c.BKBGONADDJA=new(x);return c;}
  var far=City("far",-160);var last=City("last",-190);var w=Field<BKEDHFGELMK>(typeof(BattleIntegrationTests),"war");var g=FDJBDOAONLG.FNILOFPFKJE["F"].FCMJCOGCDFK["gov"];
  g.HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Wa_Controller.m_myCurSoldierNum=30000;Wa_Controller.m_enemyCurSoldierNum=60000;
  Call("Assess",w,0d,true);Wa_Controller.m_myCurSoldierNum=28000;Call("Assess",w,10d,true);
  Check(near.Calls+far.Calls+last.Calls>0,"StopWar permits defensive support");
  typeof(BattleIntegrationTests).GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);near=Field<DPEPLODJFLG>(typeof(BattleIntegrationTests),"source");far=City("far",-160);last=City("last",-190);w=Field<BKEDHFGELMK>(typeof(BattleIntegrationTests),"war");g=FDJBDOAONLG.FNILOFPFKJE["F"].FCMJCOGCDFK["gov"];Wa_Controller.m_enemyCurSoldierNum=60000;
  Wa_Controller.m_myCurSoldierNum=26000;g.HJDLBLHKFGL=ALLNEMONIFJ.Auto;Call("Assess",w,20d,true);
  Check(near.Calls==1&&far.Calls==1&&last.Calls==1,"three cities dispatch in a connected survival chain despite old two-pending limit");
  Check(near.Last.Starts==1&&far.Last.Starts==1&&last.Last.Starts==1,"each real native assembly starts once");
  Check(near.Last.GetSoldierNum(false)==6000&&far.Last.GetSoldierNum(false)==6000&&last.Last.GetSoldierNum(false)==6000,"all three source garrisons retain four of ten units under urgent 35 percent floor");
  Check(near.Last.Position.x==0&&far.Last.Position.x==-160&&last.Last.Position.x==-190,"new relief orders never teleport to battlefield");
  Call("Assess",w,30d,true);Check(near.Calls==1&&far.Calls==1&&last.Calls==1,"ongoing waves and source cooldown prevent duplicate armies");
  typeof(BattleIntegrationTests).GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
  w=Field<BKEDHFGELMK>(typeof(BattleIntegrationTests),"war");near=Field<DPEPLODJFLG>(typeof(BattleIntegrationTests),"source");near.HomeOfficerCount=0;
  for(int i=0;i<11;i++){var blocked=City("blocked"+i,i);blocked.HomeOfficerCount=0;}
  var fallback=City("fallback",-100);Call("Assess",w,0d,true);Call("Assess",w,10d,true);Call("Assess",w,20d,true);
  Check(fallback.Calls==1,"bounded scan resumes beyond twelve blocked sources instead of starving farther city");
 }
 static void DefenseLifecycle(){
  void Setup(){typeof(IntegrationTests).GetMethod("Prepare",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);Call("Ready");Call("ResetDefense");Call("ResetWork");UnityEngine.AI.NavMesh.Blocked=false;UnityEngine.AI.NavMesh.Detour=0;JGPEBEJLCDM.Region=null;}
  DPEPLODJFLG Source()=>Field<DPEPLODJFLG>(typeof(IntegrationTests),"source");
  GCABJCKPBLL Faction()=>FDJBDOAONLG.FNILOFPFKJE["F"];
  void Run(){foreach(var step in (IEnumerable<string>)Call("DefenseSteps",Faction())){}}
  IDictionary Orders()=>(IDictionary)typeof(StrategicSupport).GetField("defenseOrders",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
  Setup();Source().AMPFPDCFKML.PBJLDMLAPFH.RemoveRange(2,8);Run();
  Check(Orders().Count==1&&Source().Last.GetSoldierNum(false)==1000,"two-unit donor can respond to an actual inbound enemy before siege");
  var relief=Source().Last;relief.Food=0;relief.DailyFood=100;Source().AMPFPDCFKML.CJOMACINGIP=8500;
  Check((bool)Call("RelayFoodSafe",relief,Source(),0d),"departure provisions and retained unit paid once");
  Source().AMPFPDCFKML.CJOMACINGIP--;Check(!(bool)Call("RelayFoodSafe",relief,Source(),0d),"missing relief ration still blocks departure");
  Setup();Call("NotifyDefense",JCCFMNEPIHL.NHMPIFHGAEK[1]);var queue=Field<WorkQueue>(typeof(StrategicSupport),"work");Check(queue.Count==1,"enemy departure schedules defense without governor invocation");
  Run();var t=Source().Last;Check(t!=null&&Orders().Count==1,"preventive reinforcement registered");
  Check(!(bool)Call("CampaignControlled",t,null),"campaign recovery cannot override defensive rally");
  var target=AKPDLMELHJO.GLCKKGJNMFO["target"];JCCFMNEPIHL.CCAGIJJGGCE["target"]=new(){City=target};
  t.m_deployState=BCLMBKEEEMG.Expedition;t.m_listMovePos.Add(target.BKBGONADDJA);t.Food=10000;
  Call("CheckDefenseOrder",Orders()[t.Pointer]);Check(!t.m_isEnterCity,"relief stays outside city rather than overfilling barracks");
  Check(!(bool)Call("GuardDefenseEntry",t,target),"native entry cannot exceed city capacity through relief order");
  var war=new BKEDHFGELMK{OMPCBHNDCGN=target,MALCGFIEDGL=new[]{"F","enemy"}};JCCFMNEPIHL.NHMPIFHGAEK[1].m_warInfo=war;
  Call("CheckDefenseOrder",Orders()[t.Pointer]);Check(t.m_targetWarInfo==war,"rallied force gets a native battle destination when siege starts");
  t.m_warInfo=war;Call("CheckDefenseOrder",Orders()[t.Pointer]);Check(Orders().Count==0,"arrival releases campaign tracking to battle lifecycle");
  Setup();Run();t=Source().Last;JCCFMNEPIHL.NHMPIFHGAEK.Remove(1);Call("CheckDefenseOrder",Orders()[t.Pointer]);Check(t.Dismissed&&Orders().Count==0,"cancelled threat cancels only our unstarted assembly");
  Setup();Run();t=Source().Last;t.m_targetCity="manual-change";Call("CheckDefenseOrder",Orders()[t.Pointer]);Check(!t.Dismissed&&t.m_targetCity=="manual-change"&&Orders().Count==0,"manual redirection relinquishes automation");
  Setup();target=AKPDLMELHJO.GLCKKGJNMFO["target"];target.BKBGONADDJA=new(100);JCCFMNEPIHL.CCAGIJJGGCE["target"]=new(){City=target};
  var invader=JCCFMNEPIHL.NHMPIFHGAEK[1];invader.Position=new(300);invader.m_listMovePos.Clear();invader.m_listMovePos.Add(target.BKBGONADDJA);
  Run();t=Source().Last;t.m_deployState=BCLMBKEEEMG.Expedition;t.m_listMovePos.Add(target.BKBGONADDJA);t.Food=10000;
  Call("CheckDefenseOrder",Orders()[t.Pointer]);Check(t.CityMoves==1&&t.m_targetCity==""&&t.m_listMovePos.Count>0,"native friendly non-entry routing may clear goal while relay retains its destination");
  Call("CheckDefenseOrder",Orders()[t.Pointer]);Check(t.CityMoves==1&&Orders().Count==1,"valid ongoing rally is not repeatedly restarted");
  FDJBDOAONLG.PLOCBFJAEHB+=3;Call("CheckDefenseOrder",Orders()[t.Pointer]);Check(t.CityMoves==2,"stalled army receives a new native route after progress timeout");
  Setup();Run();t=Source().Last;t.m_deployState=BCLMBKEEEMG.Expedition;t.m_listMovePos.Clear();t.Position=new(100);
  Check(double.IsPositiveInfinity((double)Call("TeamArrival",t,new Vector3(0))),"pathless stalled relief cannot suppress further support");
  Setup();var c=Source();var f=Faction();var it=((IEnumerable<string>)Call("DefenseSteps",f)).GetEnumerator();it.MoveNext();c.AMPFPDCFKML.FCCCAEMCIEL="enemy";while(it.MoveNext()){}Check(c.Calls==0,"source captured between slices cannot supply friendly relief");
  Setup();UnityEngine.AI.NavMesh.Blocked=true;Run();Check(Source().Calls==0,"blocked native route prevents imaginary support");UnityEngine.AI.NavMesh.Blocked=false;
  Setup();Source().Generated=()=>AKPDLMELHJO.GLCKKGJNMFO["target"].AMPFPDCFKML.FCCCAEMCIEL="enemy";Run();Check(Source().Last.Dismissed&&Orders().Count==0,"target capture during native assembly is revalidated before activation");
  Setup();Source().Generated=()=>JCCFMNEPIHL.NHMPIFHGAEK[90]=new(){m_id=90,m_targetCity="source",m_belongPower="enemy"};Run();Check(Source().Last.Dismissed&&Orders().Count==0,"new source invasion during native assembly cancels lending");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK[1].Combat=40000;
  var f2=Faction();
  foreach(string id in new[]{"remote1","remote2"}){
   var c2=new DPEPLODJFLG{GNBJMIDPNMF=id};c2.AMPFPDCFKML.FCCCAEMCIEL="F";c2.AMPFPDCFKML.LDLIJCDHLGO="gov";for(int j=0;j<10;j++)c2.AMPFPDCFKML.PBJLDMLAPFH.Add(new());AKPDLMELHJO.GLCKKGJNMFO[id]=c2;
  }
  Run();Check(Orders().Count==3,"all owned cities considered for preventive relay without two-hop or two-army cap");
  Check(AKPDLMELHJO.GLCKKGJNMFO["remote1"].Last!=null&&AKPDLMELHJO.GLCKKGJNMFO["remote2"].Last!=null,"distant source candidates are actual native armies, not paper reservations");
  Call("ResetWork");Call("ResetDefense");
 }
}
