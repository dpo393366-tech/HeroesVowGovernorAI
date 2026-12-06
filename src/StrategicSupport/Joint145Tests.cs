using System;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;
public partial class Wo_DeployTeamCtrl {public void MoveToDes(Vector3 pos,bool a,bool b){ClearTarget(false);m_deployState=BCLMBKEEEMG.Expedition;m_listMovePos.Clear();m_listMovePos.Add(pos);}}
public static class Joint145Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int count;static DPEPLODJFLG a,b,c;static Wo_DeployTeamCtrl enemy;static GCABJCKPBLL faction;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,args);
 static IDictionary Groups=>(IDictionary)typeof(StrategicSupport).GetField("jointHunts",F).GetValue(null);
 static IDictionary Orders=>(IDictionary)typeof(StrategicSupport).GetField("huntOrders",F).GetValue(null);
 static void Check(bool ok,string why){count++;if(!ok)throw new Exception("Joint145: "+why);}
 static void Drain(string n,params object[] args){int steps=0;foreach(var phase in (IEnumerable<string>)Call(n,args))if(++steps>20000)throw new Exception("unbounded "+n);}
 static void Setup(){
  typeof(Hunt94Tests).GetMethod("Setup",F).Invoke(null,new object[]{2});Call("ResetManualOrders");Call("ResetBattleCorridors");EONGLFEHIGF.EANNGHPLPOJ=new();
  a=AKPDLMELHJO.GLCKKGJNMFO["Runan"];a.Capacity=10;
  b=(DPEPLODJFLG)typeof(Relief86Tests).GetMethod("City",F).Invoke(null,new object[]{"Xiangping",-10f});c=(DPEPLODJFLG)typeof(Relief86Tests).GetMethod("City",F).Invoke(null,new object[]{"Youbeiping",-20f});
  a.PPDFGFECLKN.Add(b);a.PPDFGFECLKN.Add(c);b.PPDFGFECLKN.Add(a);c.PPDFGFECLKN.Add(a);
  faction=FDJBDOAONLG.FNILOFPFKJE["F"];enemy=JCCFMNEPIHL.NHMPIFHGAEK[1407];enemy.Combat=359514;enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=100000;
  a.Generated=()=>{a.Last.Combat=321120;a.Last.Food=10000000;a.Last.Position=a.BKBGONADDJA;};b.Generated=()=>{b.Last.Combat=250057;b.Last.Food=10000000;b.Last.Position=b.BKBGONADDJA;};c.Generated=()=>{c.Last.Combat=297442;c.Last.Food=10000000;c.Last.Position=c.BKBGONADDJA;};
 }
 static List<Wo_DeployTeamCtrl> Hunters()=>JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>Orders.Contains(t.Pointer)).ToList();
 static object Group()=>Groups.Values.Cast<object>().Single();
 static void Tick(){FDJBDOAONLG.PLOCBFJAEHB+=1;foreach(var g in Groups.Values.Cast<object>().ToArray())Call("CheckJointHunt",g);}
 static void Arrive(){foreach(var t in Hunters()){t.m_deployState=BCLMBKEEEMG.Camp;t.Position=a.BKBGONADDJA;t.m_listMovePos.Clear();t.EFKKOGLBEDJ.Clear();}}
 public static void Run(){
  Setup();var noGroups=new HashSet<IntPtr>{a.Pointer,b.Pointer,c.Pointer};
  var anchors=new List<(DPEPLODJFLG City,int Days)>{(a,1)};
  var revisit=((IEnumerable<string>)Call("JointHuntSteps",faction,enemy,anchors,noGroups)).ToList();
  Check(!revisit.Any(x=>x=="joint-hunt-donor"||x=="joint-hunt-assemble")&&a.Calls+b.Calls+c.Calls==0,"no second assembly after solo rejection");
  Console.WriteLine("PASS r182 unavailable solo hunt cities stay usable as anchors but avoid repeated assembly");
  Setup();foreach(var city in new[]{a,b,c})city.AMPFPDCFKML.PBJLDMLAPFH.RemoveRange(1,9);
  var phases181=((IEnumerable<string>)Call("HuntSteps",faction)).ToList();
  Check(phases181.Count(p=>p=="joint-hunt-review")==3&&!phases181.Any(p=>p=="joint-hunt-donor"||p=="joint-hunt-anchor"),"three unavailable donors screened once each before any joint paths");
  Setup();var fort181=new DPEPLODJFLG{GNBJMIDPNMF="border181",BKBGONADDJA=new(-50)};
  fort181.AMPFPDCFKML.FCCCAEMCIEL="enemy";fort181.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=90000,CMHBAAEHCPF=90000});
  foreach(var city in new[]{a,b,c})city.PPDFGFECLKN.Add(fort181);
  Drain("HuntSteps",faction);
  Check(Groups.Count==1&&Hunters().Count==2,"joint hunt uses actual assembled power despite strong static border");
  foreach(var city in new[]{a,b,c})Check((long)Call("ReserveCityPower",city,JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList())>=6000,"each donor retains configured frontier reserve");
  Setup();bool invasion181=false;
  foreach(var step in (IEnumerable<string>)Call("HuntSteps",faction))if(step=="joint-hunt-assemble"&&!invasion181){
   invasion181=true;JCCFMNEPIHL.NHMPIFHGAEK[181]=new(){m_id=181,m_belongPower="enemy",m_targetCity=c.GNBJMIDPNMF};
  }
  Check(invasion181&&Groups.Count==0&&Hunters().Count==0,"fresh invasion after screening cancels joint generation");
  Console.WriteLine("PASS r181 one donor review per city and fresh joint-defense guard");
  Setup();Drain("HuntSteps",faction);Check(Groups.Count==1,"full cities can form a joint field expedition");var hunters=Hunters();Check(hunters.Count==2,"nearest sufficient two-city force instead of draining all three");Check(hunters.All(t=>t.m_attackTarget==null),"no weak contingent attacks before rendezvous");
  Check((long)Call("JointHuntPower",Group())>=485344,"actual safe commander-adjusted power pooled");Check(hunters.All(t=>t.GetCombatVal()<485344),"neither individual army could previously pass");Check(hunters.All(t=>(bool)Call("GuardHuntStart",t)),"departure guard accepts jointly sufficient staged contingents");
  int calls=a.Calls+b.Calls+c.Calls;Drain("HuntSteps",faction);Check(calls==a.Calls+b.Calls+c.Calls,"active joint target prevents duplicate recruitment");
  int paths=NavMesh.Calls105;for(int i=0;i<1000;i++)Drain("HuntSteps",faction);Check(paths==NavMesh.Calls105&&calls==a.Calls+b.Calls+c.Calls,"1000 active-plan decisions perform no new path search or army generation");
  Check(hunters.All(t=>t.m_deployState==BCLMBKEEEMG.Assemble&&t.m_assembleCity==a.GNBJMIDPNMF),"native rally hosts wait in Assemble at shared destination");
  foreach(var t in hunters){t.m_deployState=BCLMBKEEEMG.Expedition;t.Position=t==b.Last?b.BKBGONADDJA:a.BKBGONADDJA;Call("RouteNewRelief",t);}
  Check(hunters.All(t=>!t.m_isEnterCity),"field gathering consumes no city slots");Check(b.Last.Position.x==-10,"route installation never teleports donor");
  Tick();Check(Hunters().All(t=>t.m_attackTarget==null)&&Groups.Count==1,"early arrival waits for distant real arrival");
  var refs=hunters.SelectMany(t=>t.m_dicDeployArmy.Values.SelectMany(x=>x)).Select(u=>u.Pointer).ToHashSet();long soldiers=hunters.Sum(t=>(long)t.GetSoldierNum(false)),food=hunters.Sum(t=>(long)t.Food);int heroes=hunters.Sum(t=>t.m_listHero.Count);
  Arrive();Tick();Check(Groups.Count==0&&Hunters().Count==1,"physically arrived contingents consolidated through native merge");var leader=Hunters().Single();Check(leader.m_attackTarget==enemy&&leader.GetCombatVal()>=485344,"merged real power rechecked before attack");Check(leader.GetSoldierNum(false)==soldiers&&leader.Food==food&&leader.m_listHero.Count==heroes&&refs.SetEquals(leader.m_dicDeployArmy.Values.SelectMany(x=>x).Select(u=>u.Pointer)),"native merge conserves exact troops officers and food");
  Setup();Drain("HuntSteps",faction);enemy.Combat=2000000;Tick();Check(Groups.Count==0&&Hunters().Count==0,"enemy growth cancels insufficient total before solo attack");
  Setup();Drain("HuntSteps",faction);var manual=Hunters().First();object[] input={0};Call("BeginManualInput",input);Call("AfterManualTeamCommand",manual);Call("EndManualInput",input[0]);Tick();Check(Groups.Count==0&&!manual.Dismissed,"manual override excluded and never cancelled by joint cleanup");
  Setup();Drain("HuntSteps",faction);b.AMPFPDCFKML.FCCCAEMCIEL="enemy";Tick();Check(Groups.Count==0,"captured donor cancels shared commitment");
  Setup();Drain("HuntSteps",faction);faction.FCMJCOGCDFK["gov"].HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Tick();Check(Groups.Count==0,"StopWar respected during rendezvous");
  Setup();Drain("HuntSteps",faction);foreach(var t in Hunters())t.m_deployState=BCLMBKEEEMG.Expedition;Hunters()[0].Food=0;Tick();Check(Groups.Count==0,"food loss cannot strand waiting army");
  Setup();Drain("HuntSteps",faction);JCCFMNEPIHL.NHMPIFHGAEK.Remove(enemy.m_id);Tick();Check(Groups.Count==0,"removed target releases all commitments");
  Setup();Drain("HuntSteps",faction);foreach(var t in Hunters()){t.m_deployState=BCLMBKEEEMG.Expedition;Call("RouteNewRelief",t);}for(int i=0;i<8;i++)Tick();Check(Groups.Count==0,"immobile donor cannot cause infinite camp");
  Setup();Drain("HuntSteps",faction);Arrive();var list=Hunters();list[1].m_dicDeployArmy["duplicate"]=list[0].m_dicDeployArmy.Values.First();Tick();Check(Groups.Count==0,"same troop cannot provide double power credit");
  Setup();Drain("HuntSteps",faction);foreach(var t in Hunters())t.m_deployState=BCLMBKEEEMG.Expedition;NavMesh.Blocked=true;Tick();Check(Groups.Count==0,"physical route failure aborts field move");NavMesh.Blocked=false;
  Setup();a.Generated=()=>{a.Last.Combat=10000;a.Last.Food=10000000;};b.Generated=()=>{b.Last.Combat=10000;b.Last.Food=10000000;};c.Generated=()=>{c.Last.Combat=10000;c.Last.Food=10000000;};Drain("HuntSteps",faction);Check(Groups.Count==0,"truly insufficient surrounding cities do not launch suicide hunt");
  Setup();Drain("HuntSteps",faction);enemy.Position=a.BKBGONADDJA;Tick();Check(Groups.Count==0,"moving raider cannot enter a supposedly safe staging point unchecked");
  Setup();Drain("HuntSteps",faction);faction.GFIDIHDJKHJ=new();foreach(var t in Hunters())faction.GFIDIHDJKHJ.Add(t);var original=faction.GFIDIHDJKHJ;object[] interception={faction,new Il2CppSystem.Collections.Generic.List<Wo_DeployTeamCtrl>(),null};Call("BeforeNativeInterception",interception);Check(faction.GFIDIHDJKHJ.Count==0,"native interception cannot steal gathering armies");Call("AfterNativeInterception",interception[2]);Check(ReferenceEquals(faction.GFIDIHDJKHJ,original),"native registry restored after scoped interception filter");
  Setup();Drain("HuntSteps",faction);a.AMPFPDCFKML.CJOMACINGIP=0;Tick();Check(Groups.Count==0,"source food reserve enforced before actual departure");
  Setup();Drain("HuntSteps",faction);var together=Hunters();foreach(var t in together)t.m_deployState=BCLMBKEEEMG.Expedition;
  var war=new BKEDHFGELMK{DJCAONNAOAG="Wuhuan",MALCGFIEDGL=new[]{"F",""},CMHBAAEHCPF=new[]{100000,100000},HBDCHNBAMFL=enemy.Position};enemy.m_warInfo=war;together[0].m_warInfo=war;Tick();
  Check(Groups.Count==0&&!together[0].Dismissed&&together[1].m_targetWarInfo==war,"ambushed rendezvous hands partners to battle support instead of abandoning battle");
  Setup();Drain("HuntSteps",faction);var stale=Hunters();AKPDLMELHJO.GLCKKGJNMFO=new();Tick();Check(Groups.Count==0&&stale.All(t=>!t.Dismissed),"world replacement discards old plans without mutating old or restored armies");
  for(int seed=0;seed<60;seed++){
   Setup();var random=new Random(seed);int pa=random.Next(250000,340000),pb=random.Next(250000,340000);
   a.Generated=()=>{a.Last.Combat=pa;a.Last.Food=10000000;a.Last.Position=a.BKBGONADDJA;};b.Generated=()=>{b.Last.Combat=pb;b.Last.Food=10000000;b.Last.Position=b.BKBGONADDJA;};Drain("HuntSteps",faction);
   Check(Groups.Count==1,"seeded joint plan "+seed);var wave=Hunters();long men=wave.Sum(t=>(long)t.GetSoldierNum(false));long supply=wave.Sum(t=>(long)t.GetFood());
   Check(wave.All(t=>t.m_attackTarget==null)&&wave.Count==2,"seeded no premature or excess dispatch "+seed);
   Check(a.AMPFPDCFKML.PBJLDMLAPFH.Count>=4&&b.AMPFPDCFKML.PBJLDMLAPFH.Count>=4,"seeded local garrison preserved "+seed);
   if(seed%3==0){enemy.Combat=2000000;Tick();Check(Groups.Count==0&&wave.All(t=>t.m_attackTarget==null),"seeded enemy growth abort "+seed);}
   else if(seed%3==1){Arrive();Tick();Check(Groups.Count==0&&Hunters().Single().GetSoldierNum(false)==men&&Hunters().Single().GetFood()==supply,"seeded physical merge conservation "+seed);}
   else {foreach(var t in wave)t.m_deployState=BCLMBKEEEMG.Expedition;NavMesh.Blocked=true;Tick();Check(Groups.Count==0&&wave.All(t=>t.m_attackTarget==null),"seeded route failure no attack "+seed);NavMesh.Blocked=false;}
  }
  // Changli reproduction: a full frontier city is the only city adjacent to
  // the raider; sufficient donors are behind it, not adjacent to the enemy.
  Setup();b.PPDFGFECLKN.Clear();c.PPDFGFECLKN.Clear();b.Generated=()=>{b.Last.Combat=400000;b.Last.Food=10000000;b.Last.Position=b.BKBGONADDJA;};
  Check(!(bool)Call("RaiderNear",b,faction,enemy),"rear donor genuinely outside original adjacency gate");
  Drain("HuntSteps",faction);Check(Groups.Count==1&&Hunters().Count==2&&Hunters().Any(t=>t==b.Last),"rear donor joins full frontier city in field");
  Check(Hunters().All(t=>t.m_attackTarget==null),"rear contingent cannot attack raider alone");
  Arrive();Tick();var rearLead=Hunters().Single();Check(rearLead.m_assembleCity==b.GNBJMIDPNMF&&rearLead.m_attackTarget==enemy,"strong rear leader retains real home after merge");
  Check((bool)Call("GuardHuntStart",rearLead),"rear origin no longer cancels valid merged hunt");
  Orders.Clear();Call("RestoreSavedHunt",rearLead);Check((bool)Call("GuardHuntStart",rearLead),"native saved hunt restores target-area anchor for remote leader");
  Setup();b.PPDFGFECLKN.Clear();c.PPDFGFECLKN.Clear();b.BKBGONADDJA=c.BKBGONADDJA=new(-10000);Drain("HuntSteps",faction);Check(Groups.Count==0,"distant rear cities cannot bypass travel limit");
  Setup();b.PPDFGFECLKN.Clear();c.PPDFGFECLKN.Clear();b.AMPFPDCFKML.FCCCAEMCIEL=c.AMPFPDCFKML.FCCCAEMCIEL="enemy";Drain("HuntSteps",faction);Check(Groups.Count==0,"foreign donors excluded");
  Setup();b.PPDFGFECLKN.Clear();c.PPDFGFECLKN.Clear();a.Generated=()=>{a.Last.Combat=10000;a.Last.Food=10000000;};b.Generated=()=>{b.Last.Combat=10000;b.Last.Food=10000000;};c.Generated=()=>{c.Last.Combat=10000;c.Last.Food=10000000;};Drain("HuntSteps",faction);
  Check(Groups.Count==0,"insufficient coalition does not launch");int failedCalls=a.Calls+b.Calls+c.Calls;Drain("HuntSteps",faction);Check(failedCalls==a.Calls+b.Calls+c.Calls,"unchanged failed coalition avoids repeated army creation");
  b.Roster[0].GNBJMIDPNMF="new-rear-commander";b.Generated=()=>{b.Last.Combat=500000;b.Last.Food=10000000;};Drain("HuntSteps",faction);Check(Groups.Count==1,"rear roster improvement reopens coalition while local solo probe remains cooling down");
  // Xiongnu reproduction: local troops are all retained; rear cities can
  // still meet at that friendly city without exporting the local garrison.
  Setup();b.PPDFGFECLKN.Clear();c.PPDFGFECLKN.Clear();a.AMPFPDCFKML.PBJLDMLAPFH.RemoveRange(1,9);
  Drain("HuntSteps",faction);Check(Groups.Count==1&&Hunters().Count==2,"zero-surplus frontier remains a rendezvous for two rear armies");
  Check(a.Calls==0&&a.AMPFPDCFKML.PBJLDMLAPFH.Count==1,"local retained garrison never exported");
  Check(Hunters().All(t=>(t==b.Last||t==c.Last)&&t.m_attackTarget==null),"only rear donors move before physical gathering");
  Arrive();Tick();Check(Hunters().Count==1&&Hunters()[0].m_attackTarget==enemy,"rear-only force merges and hunts after arrival");
  Setup();b.PPDFGFECLKN.Clear();c.PPDFGFECLKN.Clear();a.AMPFPDCFKML.PBJLDMLAPFH.RemoveRange(1,9);b.Generated=()=>{b.Last.Combat=600000;b.Last.Food=10000000;b.Last.Position=b.BKBGONADDJA;};
  Drain("HuntSteps",faction);Check(Groups.Count==1&&Hunters().Count==1&&c.Calls==0,"one sufficient rear army avoids unnecessary second donor");
  Arrive();Tick();Check(Hunters().Single().m_attackTarget==enemy,"single sufficient rear army proceeds after rendezvous");
  Setup();b.PPDFGFECLKN.Clear();c.PPDFGFECLKN.Clear();a.Roster.Clear();b.Generated=()=>{b.Last.Combat=300000;b.Last.Food=10000000;};c.Generated=()=>{c.Last.Combat=300000;c.Last.Food=10000000;};
  Drain("HuntSteps",faction);Check(Groups.Count==1&&Hunters().All(t=>t==b.Last||t==c.Last),"native no-officer donor does not cancel other viable donors");
  Setup();Drain("HuntSteps",faction);var committed=Hunters();foreach(var t in committed){t.Combat=210000;t.m_deployState=BCLMBKEEEMG.Expedition;t.Position=new(-10);}
  Tick();Check(Groups.Count==1,"committed coalition below departure margin keeps gathering");Arrive();Tick();
  Check(Groups.Count==0&&Hunters().Count==1&&Hunters()[0].m_attackTarget==enemy,"merge accepts still-capable force below launch margin");
  Check((bool)Call("GuardHuntStart",Hunters()[0]),"post-merge hunt uses committed threshold");
  Call("ResetWork");Call("ResetOffense");Orders.Clear();JGPEBEJLCDM.RegionAt=null;Console.WriteLine($"PASS Joint145 {count} full-city coalition, real arrival, conservation, manual orders, policy, food, target changes and stalled routes; native actions mocked.");
 }
}
