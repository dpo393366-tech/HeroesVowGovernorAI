using System;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Reflection;using BepInEx.Configuration;using UnityEngine;using UnityEngine.AI;
public static class JointOffense162Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int count;static DPEPLODJFLG home,target,b,c,d;static GCABJCKPBLL faction;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static IDictionary Groups=>(IDictionary)typeof(StrategicSupport).GetField("jointAttacks",F).GetValue(null);
 static void Check(bool yes,string why){count++;if(!yes)throw new Exception("JointOffense162: "+why);}
 static void Set<T>(string n,T v)=>((ConfigEntry<T>)typeof(StrategicSupport).GetField(n,F).GetValue(null)).Value=v;
 static void Drain(){int n=0;foreach(var p in (IEnumerable<string>)Call("JointAttackSteps",home,target,faction))if(++n>3000)throw new Exception("unbounded joint planning");}
 static List<Wo_DeployTeamCtrl> Members()=>JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>(bool)Call("JointAttackOwned",t)).ToList();
 static void Tick(){FDJBDOAONLG.PLOCBFJAEHB+=1;foreach(var g in Groups.Values.Cast<object>().ToArray())Call("CheckJointAttack",g);}
 static DPEPLODJFLG City(string name,float pos)=> (DPEPLODJFLG)typeof(Relief86Tests).GetMethod("City",F).Invoke(null,new object[]{name,pos});
 static void Setup(int power=300000){
  typeof(OffensiveTests).GetMethod("Setup",F).Invoke(null,null);Call("ResetOffense");Call("ResetManualOrders");Call("ResetBattleCorridors");EONGLFEHIGF.EANNGHPLPOJ=new();
  home=(DPEPLODJFLG)typeof(OffensiveTests).GetField("c",F).GetValue(null);target=(DPEPLODJFLG)typeof(OffensiveTests).GetField("target",F).GetValue(null);faction=FDJBDOAONLG.FNILOFPFKJE["F"];
  FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="F";
  home.BKBGONADDJA=new(0);target.BKBGONADDJA=new(40);target.Power=500000;Set("attackAdvantage",1.1f);Set("attackMaxDays",45);KOGPOGOOCEH.HJNPHCKEEID=1;JGPEBEJLCDM.Region=null;JGPEBEJLCDM.RegionAt=null;
  JCCFMNEPIHL.CCAGIJJGGCE[home.GNBJMIDPNMF]=new(){City=home};JCCFMNEPIHL.CCAGIJJGGCE[target.GNBJMIDPNMF]=new(){City=target};
  b=City("donorB",-10);c=City("donorC",-20);d=City("donorD",-30);
  foreach(var x in new[]{b,c,d}){home.PPDFGFECLKN.Add(x);x.PPDFGFECLKN.Add(home);}
  foreach(var x in new[]{home,b,c,d}){x.Generated=()=>{x.Last.Combat=power;x.Last.Food=10000000;x.Last.Position=x.BKBGONADDJA;};}
 }
 static void Arrive(){foreach(var t in Members()){t.m_deployState=BCLMBKEEEMG.Camp;t.Position=home.BKBGONADDJA;t.m_listMovePos.Clear();t.EFKKOGLBEDJ.Clear();}}
 static void LateSiege(){
  Setup();Drain();Arrive();var members=Members();Check(members.Count>0,"r186 group ready");
  var war=new BKEDHFGELMK{OMPCBHNDCGN=target,MALCGFIEDGL=new[]{"third","enemy"}};
  war.CMHBAAEHCPF[0]=50000;war.CMHBAAEHCPF[1]=40000;
  JCCFMNEPIHL.NHMPIFHGAEK[9186]=new(){m_id=9186,m_belongPower="third",m_warInfo=war};
  Check((bool)Call("JointTargetBusy",target,"F"),"live siege even before city flag");
  target.Siege=true;war.MALCGFIEDGL[0]="F";
  Check(!(bool)Call("JointTargetBusy",target,"F"),"own battle preserved");
  war.MALCGFIEDGL[0]="third";Tick();
  Check(Groups.Count==0&&members.All(t=>t.m_targetCity!=target.GNBJMIDPNMF),"third party siege after approval cancels hostile dispatch");
  Setup();bool injected=false;
  foreach(var phase in (IEnumerable<string>)Call("JointAttackSteps",home,target,faction))if(phase=="joint-offense-assemble"){target.Siege=true;injected=true;}
  Check(injected&&Groups.Count==0&&home.Calls+b.Calls+c.Calls+d.Calls==0,"city battle starts before generation");
 }
 public static void Run(){
  LateSiege();
  DPEPLODJFLG Extra(string id,float distance,int strength){
   var x=City(id,-distance);home.PPDFGFECLKN.Add(x);x.PPDFGFECLKN.Add(home);
   x.Generated=()=>{x.Last.Combat=strength;x.Last.Food=10000000;x.Last.Position=x.BKBGONADDJA;};return x;
  }
  Setup();
  foreach(var x in new[]{b,c,d})AKPDLMELHJO.GLCKKGJNMFO.Remove(x.GNBJMIDPNMF);
  Check(!((IEnumerable<string>)Call("JointAttackSteps",home,target,faction)).Any()&&Groups.Count==0,"one city never enters joint routing");
  Setup();foreach(var x in new[]{b,c,d})x.AMPFPDCFKML.PBJLDMLAPFH.Clear();
  var excluded=new HashSet<string>();
  var screened=((IEnumerable<string>)Call("PlanJointAttack",home,target,faction,excluded)).ToList();
  Check(excluded.Contains(target.AMPFPDCFKML.FCCCAEMCIEL),"donor shortage retained only for this source pass");
  var another=new DPEPLODJFLG();another.AMPFPDCFKML.FCCCAEMCIEL=target.AMPFPDCFKML.FCCCAEMCIEL;
  Check(!((IEnumerable<string>)Call("PlanJointAttack",home,another,faction,excluded)).Any(),"same enemy no duplicate donor pass");
  Check(!((IEnumerable<string>)Call("JointAttackSteps",home,target,faction)).Any(),"same donor set skipped across independent passes");
  b.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CMHBAAEHCPF=10000});
  Check(((IEnumerable<string>)Call("JointAttackSteps",home,target,faction)).Any(),"new garrison invalidates the negative pool without waiting");
  Console.WriteLine("PASS r183 negative donor cache and live garrison invalidation");
  Console.WriteLine("PASS r182 joint donor exclusion across targets");
  Check(screened.Count>0&&screened.All(p=>p=="joint-offense-source")&&Groups.Count==0,"one viable city uses no pathfinding");
  Console.WriteLine("PASS r180 joint operation: zero route phases for one city or one eligible source");
  Setup();
  var review=Activator.CreateInstance(typeof(StrategicSupport).GetNestedType("JointCapacity",BindingFlags.NonPublic),true);
  var stages=(IEnumerable<string>)Call("JointCapacitySteps",home,target,faction,550000,review);
  Check(stages.Count()==2&&(bool)review.GetType().GetField("Ready").GetValue(review),"candidate review yields per donor and stops when two qualify");
  Setup(100000);Wo_DeployTeamCtrl.Speed105=2;Extra("E",50,100000);var last=Extra("F6",160,100000);Drain();
  Check(Members().Count==6&&last.Calls==1,"day 40 sixth source admitted");
  Call("ResetOffense");Call("RestoreJointAttacks");Check(Members().Count==6,"six armies restored");
  Arrive();Tick();Check(Groups.Count==0&&JCCFMNEPIHL.NHMPIFHGAEK.Values.Any(x=>x.m_targetCity==target.GNBJMIDPNMF&&!x.Dismissed),"six arrivals merged and departed");
  Setup(100000);Extra("E",50,100000);var far=Extra("F6",161,100000);Drain();
  Check(Groups.Count==0&&far.Calls==0,"day 41 excluded");
  Setup(85000);Extra("E",50,85000);Extra("F6",60,85000);var seventh=Extra("G",70,85000);Drain();
  Check(Groups.Count==0&&seventh.Calls==0,"seventh source excluded");
  Console.WriteLine("PASS r177 40/41 days, 6/7 donors, restore, merge and departure");
  Setup(150000);Drain();Check(Members().Count==4,"four real donors meet threshold");Arrive();Tick();Check(Groups.Count==0&&JCCFMNEPIHL.NHMPIFHGAEK.Values.Any(x=>x.m_targetCity==target.GNBJMIDPNMF&&!x.Dismissed),"four-donor physical merge and attack");
  Setup();home.Generated=()=>{home.Last.Combat=300000;home.Last.Food=10000000;home.Last.Morale=35;};Drain();
  Check(Groups.Count==1&&Members().Count==2&&home.Last.Dismissed,"reject weak first donor without canceling the rest");
  Setup();NavMesh.Blocked=true;Drain();NavMesh.Blocked=false;Check(Groups.Count==0,"blocked stage");
  foreach(var phase in (IEnumerable<string>)Call("JointAttackSteps",b,target,faction)){}
  Check(Groups.Count==1,"new staging city not blocked by previous failure");
  Console.WriteLine("PASS stage-specific retry, donor substitution and four-city advance");
  Setup(3000000);
  using(var scan=((IEnumerable<string>)Call("JointAttackSteps",home,target,faction)).GetEnumerator()){
   Check(scan.MoveNext()&&Groups.Count==1,"joint route scan started");
   Check((bool)Call("TryAttack",home,target,faction,home.AMPFPDCFKML.LDLIJCDHLGO),"solo can preempt route scan");
   Check(!scan.MoveNext()&&Groups.Count==0&&Members().Count==0,"no second dispatch after solo");
  }
  Setup(3000000);
  foreach(var phase in (IEnumerable<string>)Call("OffensiveSteps",home,faction,home.AMPFPDCFKML.LDLIJCDHLGO)){}
  Check(home.Last!=null&&home.Last.m_targetCity==target.GNBJMIDPNMF&&!home.Last.Dismissed,"adjacent launch");
  Console.WriteLine("PASS neighboring attack and solo priority");
  Setup();foreach(var source in new[]{home,b,c,d}){
   int originalSoldiers=source.AMPFPDCFKML.PBJLDMLAPFH.Sum(a=>a.CMHBAAEHCPF);int reservePerSoldier=ReferenceEquals(source,home)?10:5;
   source.Generated=()=>{var t=source.Last;t.Combat=300000;t.Morale=50;t.Food=0;t.DailyFood=100;t.Position=source.BKBGONADDJA;source.AMPFPDCFKML.CJOMACINGIP=Math.Max(10000,(originalSoldiers-t.GetSoldierNum(false))*reservePerSoldier)+12500;};
  }
  Drain();Check(Groups.Count==1&&Members().Count==2&&Members().All(t=>(bool)Call("GuardAttackStart",t)),"joint preparation and native departure use remaining-garrison food, not departing soldiers twice");
  home.AMPFPDCFKML.CJOMACINGIP--;Check(!(bool)Call("GuardAttackStart",Members().First(t=>t.m_assembleCity==home.GNBJMIDPNMF))&&Groups.Count==0,"joint departure still rejects actual one-ration shortage");
  Setup();int interrupted=0;foreach(var phase in (IEnumerable<string>)Call("JointAttackSteps",home,target,faction)){
   foreach(var t in Members()){
    bool approved=(bool)Groups.Values.Cast<object>().First().GetType().GetField("Approved").GetValue(Groups.Values.Cast<object>().First());
    if(!approved){interrupted++;Check(!(bool)Call("GuardAttackStart",t)&&!t.Dismissed&&Groups.Count==1,"native departure during cooperative preparation waits without canceling group");}
   }
  }
  Check(interrupted>0&&Groups.Count==1&&Members().Count==2,"preparation survives native departure callbacks between donor assemblies");
  Check(Members().All(t=>t.gameObject.activeSelf),"approved participants resume native assembly updates");
  Setup();bool canceled=false;int canceledCalls=0;
  foreach(var phase in (IEnumerable<string>)Call("JointAttackSteps",home,target,faction)){
   if(!canceled&&Members().Count>0){var g=Groups.Values.Cast<object>().First();Call("EndJointAttack",g,"test-cancel-during-preparation");canceled=true;canceledCalls=home.Calls+b.Calls+c.Calls+d.Calls;}
  }
  Check(canceled&&Groups.Count==0&&home.Calls+b.Calls+c.Calls+d.Calls==canceledCalls,"resuming canceled planning never creates an orphan contingent");
  Setup(600000);Drain();Check(Groups.Count==1&&Members().Count==1,"one sufficient donor does not fail merely because no second army is needed");Arrive();Tick();Check(Groups.Count==0&&JCCFMNEPIHL.NHMPIFHGAEK.Values.Any(t=>t.m_targetCity==target.GNBJMIDPNMF&&!t.Dismissed),"sufficient single donor follows physical arrival and attack validation");
  Setup();Drain();Check(Groups.Count==1&&Members().Count==2,"two individually weak cities pool sufficient real power");var members=Members();Check(members.All(t=>t.GetCombatVal()<550000),"each contingent is individually insufficient");
  Check(members.All(t=>(bool)Call("GuardAttackStart",t)),"departure guard uses approved joint intent, not each city's solo power");
  int calls=home.Calls+b.Calls+c.Calls+d.Calls,paths=NavMesh.Calls105;for(int i=0;i<1000;i++)Drain();Check(calls==home.Calls+b.Calls+c.Calls+d.Calls&&paths==NavMesh.Calls105,"1000 duplicate decisions create no army or path search");
  Check(members.All(t=>t.m_deployState==BCLMBKEEEMG.Assemble&&t.m_assembleCity==home.GNBJMIDPNMF&&t.Position.x==0),"vanilla rally hosts remain Assemble at staging before children arrive");
  foreach(var t in members){t.m_deployState=BCLMBKEEEMG.Expedition;t.Position=t==b.Last?b.BKBGONADDJA:home.BKBGONADDJA;Call("RouteNewRelief",t);}
  Check(b.Last.Position.x==-10&&!b.Last.m_isEnterCity&&b.Last.NativeRouteCommits>0,"rendezvous uses actual native movement without teleport or city admission");Tick();Check(Groups.Count==1,"no early solo attack before real arrival");
  long men=members.Sum(t=>(long)t.GetSoldierNum(false)),food=members.Sum(t=>(long)t.GetFood());var troopIds=members.SelectMany(t=>t.m_dicDeployArmy.Values.SelectMany(v=>v)).Select(t=>t.Pointer).ToHashSet();
  target.Power=600000;Arrive();Tick();Check(Groups.Count==0,"modest enemy growth does not cancel approved assembly");var leader=JCCFMNEPIHL.NHMPIFHGAEK.Values.Single(t=>t.m_targetCity==target.GNBJMIDPNMF);Check(leader.m_deployState==BCLMBKEEEMG.Expedition&&!leader.Dismissed,"merged army really starts attack");
  Check(leader.GetSoldierNum(false)==men&&leader.GetFood()==food&&troopIds.SetEquals(leader.m_dicDeployArmy.Values.SelectMany(v=>v).Select(t=>t.Pointer)),"merge conserves all troop identities soldiers and provisions");
  Setup(200000);Drain();Check(Members().Count==3&&d.Calls==0,"three city cap and no unnecessary fourth donor");
  Setup(100000);Drain();Check(Groups.Count==0&&d.Calls==1,"insufficient four-city force never activates");calls=home.Calls+b.Calls+c.Calls+d.Calls;FDJBDOAONLG.PLOCBFJAEHB+=100;for(int i=0;i<1000;i++)Drain();Check(calls==home.Calls+b.Calls+c.Calls+d.Calls,"unchanged failed capacity does not repeatedly assemble and dismiss");
  foreach(string protection in new[]{"governor","mayor","stop-war"}){
   Setup();if(protection=="governor")b.AMPFPDCFKML.LDLIJCDHLGO=FDJBDOAONLG.NAOOFCELAOB;
   if(protection=="mayor")b.AMPFPDCFKML.BBDPNDGIEFN=FDJBDOAONLG.NAOOFCELAOB;
   if(protection=="stop-war"){faction.FCMJCOGCDFK["stop"]=new(){FCCCAEMCIEL="F",HJDLBLHKFGL=ALLNEMONIFJ.StopWar};b.AMPFPDCFKML.LDLIJCDHLGO="stop";}
   Drain();Check(b.Calls==0&&Groups.Count==1,"protected donor excluded while authorized alternatives remain: "+protection);
  }
  Setup();FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="unrelated-player";Drain();Check(Groups.Count==1,"same algorithm applies to enemy faction");
  Setup();Drain();var manual=Members().First();object[] scope={0};Call("BeginManualInput",scope);Call("AfterManualTeamCommand",manual);Call("EndManualInput",scope[0]);var oldTarget=manual.m_targetCity;Tick();Check(!manual.Dismissed&&manual.m_targetCity==oldTarget&&Groups.Count==0,"direct command supersedes group and is never undone");
  Setup();Drain();members=Members();foreach(var t in members){t.m_deployState=BCLMBKEEEMG.Camp;t.Position=home.BKBGONADDJA;}
  Check(!(bool)Call("CampaignControlled",new object[]{members[0],null}),"generic return logic cannot steal a rendezvous");
  Check((string)Call("NonCityOrderPurpose",members[0],new HashSet<IntPtr>())!=null,"native orphan sweep recognizes committed rendezvous");
  Call("ResetOffense");Call("RestoreJointAttacks");Check(Groups.Count==1&&Members().Count==members.Count,"saved group restores with native team and hero identity");Arrive();Tick();Check(Groups.Count==0,"restored group continues to attack instead of orphan dismissal");
  Setup();Drain();members=Members();foreach(var t in members){t.m_deployState=BCLMBKEEEMG.Expedition;t.Position=new(-5);t.m_listMovePos.Clear();}
  FDJBDOAONLG.PLOCBFJAEHB+=51;Tick();Check(Groups.Count==0&&members.All(t=>!t.Dismissed),"deadline ends wait with physical return, not mass instant dismissal");
  calls=home.Calls+b.Calls+c.Calls+d.Calls;FDJBDOAONLG.PLOCBFJAEHB+=100;Drain();Check(calls==home.Calls+b.Calls+c.Calls+d.Calls,"timed-out group cannot recreate unchanged formation");
  Setup();Check(Math.Abs((double)Call("Retention",home,faction)-.35)<.001,"low risk retains 35 percent");target.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=100000});Check(Math.Abs((double)Call("Retention",home,faction)-.6)<.001,"credible border threat keeps original 60 percent");
  Setup();NavMesh.Blocked=true;Drain();Check(Groups.Count==0&&home.Calls+b.Calls+c.Calls+d.Calls==0,"blocked paths never create armies");
  Setup();Drain();members=Members();foreach(var t in members){t.m_deployState=BCLMBKEEEMG.Expedition;t.Food=0;}Tick();Check(Groups.Count==0,"empty supplies terminate pending rendezvous");
  Setup();Drain();members=Members();foreach(var t in members)t.m_deployState=BCLMBKEEEMG.Expedition;
  var war=new BKEDHFGELMK{DJCAONNAOAG="Joint-city-test",MALCGFIEDGL=new[]{"F","enemy"},CMHBAAEHCPF=new[]{100000,100000},HBDCHNBAMFL=target.BKBGONADDJA,OMPCBHNDCGN=target};members[0].m_warInfo=war;Tick();Check(Groups.Count==0&&!members[0].Dismissed&&members[1].m_targetWarInfo==war,"battle beginning transfers existing partners to support, not a new invasion");
  Setup();Drain();members=Members();var oldFlags=EONGLFEHIGF.EANNGHPLPOJ.Count;AKPDLMELHJO.GLCKKGJNMFO=new();Tick();Check(Groups.Count==0&&members.All(t=>!t.Dismissed)&&EONGLFEHIGF.EANNGHPLPOJ.Count==oldFlags,"stale group never modifies a newly loaded world's flags or armies");
  Setup();Drain();members=Members();members[1].m_targetCity="manual-replacement";Tick();Check(!members[1].Dismissed&&members[1].m_targetCity=="manual-replacement","replacement order is not cleared during group cancellation");
  Setup();Drain();members=Members();faction.GFIDIHDJKHJ=new();foreach(var t in members)faction.GFIDIHDJKHJ.Add(t);var original=faction.GFIDIHDJKHJ;object[] interception={faction,new Il2CppSystem.Collections.Generic.List<Wo_DeployTeamCtrl>(),null};Call("BeforeNativeInterception",interception);Check(faction.GFIDIHDJKHJ.Count==0,"native interception cannot steal joint city attack");Call("AfterNativeInterception",interception[2]);Check(ReferenceEquals(original,faction.GFIDIHDJKHJ),"native registry restored after scoped filtering");
  Setup();Drain();members=Members();home.AMPFPDCFKML.CJOMACINGIP=0;members[0].Food=0;Tick();Check(Groups.Count==0,"pre-departure source supply is rechecked");
  Setup();Drain();members=Members();Arrive();members[1].m_dicDeployArmy["duplicate"]=members[0].m_dicDeployArmy.Values.First();Tick();Check(Groups.Count==0&&members.All(t=>t.m_targetCity!=target.GNBJMIDPNMF),"duplicate troop identities cannot be merged into fake power");
  Setup();Drain();members=Members();target.Power=2000000;Arrive();Tick();Check(Groups.Count==0&&members.All(t=>t.m_targetCity!=target.GNBJMIDPNMF),"major power deficit still blocks committed assault");
  Setup();target.Power=200000;Check((bool)Call("TryAttack",home,target,faction,"gov"),"solo sufficient attack commits");target.Power=350000;Check((bool)Call("GuardAttackStart",home.Last)&&!home.Last.Dismissed,"minor post-approval growth cannot flip solo assembly into cancellation");
  target.Power=1000000;Check(!(bool)Call("GuardAttackStart",home.Last)&&home.Last.Dismissed,"major deficit still cancels an un-departed solo army");
  Call("ResetOffense");Call("ResetWork");
  Console.WriteLine("PASS JointOffense162 "+count+" checks (native calls mocked; not gameplay)");
 }
}
