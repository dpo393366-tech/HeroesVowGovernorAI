using System;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;
public static class Hunt94Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int count;static DPEPLODJFLG source;static GCABJCKPBLL faction;static Wo_DeployTeamCtrl enemy;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static object Fixture(Type t,string n,params object[] a)=>t.GetMethod(n,F).Invoke(null,a);
 static IDictionary Orders=>(IDictionary)typeof(StrategicSupport).GetField("huntOrders",F).GetValue(null);
 static void Check(bool ok,string reason){count++;if(!ok)throw new Exception("Hunt94: "+reason);}
 static void Setup(int multiplier=50){
  Fixture(typeof(Relief86Tests),"Setup");Orders.Clear();JCCFMNEPIHL.NHMPIFHGAEK.Clear();AKPDLMELHJO.GLCKKGJNMFO.Clear();Call("ResetOffense");
  FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="F";FDJBDOAONLG.PLOCBFJAEHB=100;
  source=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","Runan",0f);faction=FDJBDOAONLG.FNILOFPFKJE["F"];
  source.Generated=()=>source.Last.Combat=(int)source.Last.m_dicDeployArmy.Values.SelectMany(x=>x).Sum(a=>(long)a.KCDPGJMNHBD()*multiplier);
  enemy=new(){m_id=1407,m_belongPower="",m_bma=new(){GNBJMIDPNMF="BMA100109"},Position=new(20),Combat=165781,m_deployState=BCLMBKEEEMG.Camp};enemy.m_dicDeployArmy["raiders"]=new(){new(){CMHBAAEHCPF=34500}};JCCFMNEPIHL.NHMPIFHGAEK[enemy.m_id]=enemy;
  JGPEBEJLCDM.RegionAt=p=>source;NavMesh.Blocked=false;NavMesh.Detour=0;
 }
 static void RunHunt(){int n=0;foreach(var phase in (IEnumerable<string>)Call("HuntSteps",faction))if(++n>10000)throw new Exception("unbounded hunt");}
 static void Allied178(){
  for(int mode=0;mode<15;mode++){
   Setup();Call("ResetBattleState");FDJBDOAONLG.PLOCBFJAEHB=300+mode*20;
   foreach(var unit in source.AMPFPDCFKML.PBJLDMLAPFH)unit.CMHBAAEHCPF=10000;
   var a=new GCABJCKPBLL{GOFNAOOIJBI="ally"};FDJBDOAONLG.FNILOFPFKJE["ally"]=a;
   faction.LJLGEILIFKP["ally"]=new(){PAEABACMIMN=EENMIPKGEJO.Ally};a.LJLGEILIFKP["F"]=new(){PAEABACMIMN=EENMIPKGEJO.Ally};
   a.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};
   int side=mode==1?1:0;var w=new BKEDHFGELMK{HBDCHNBAMFL=new(20),DJCAONNAOAG="aid"+mode};
   w.MALCGFIEDGL[side]="ally";w.MALCGFIEDGL[1-side]="enemy";w.CMHBAAEHCPF[side]=10000;w.CMHBAAEHCPF[1-side]=40000;
   enemy.m_bma=null;enemy.m_belongPower="enemy";enemy.m_warInfo=w;w.CAEGJINKHHG[1-side].Add(enemy);
   var own=new Wo_DeployTeamCtrl{m_id=1333,m_belongPower="ally",m_warInfo=w};w.CAEGJINKHHG[side].Add(own);JCCFMNEPIHL.NHMPIFHGAEK[1333]=own;
   if(mode==12){
    var siege=new DPEPLODJFLG{GNBJMIDPNMF="siege"};siege.AMPFPDCFKML.FCCCAEMCIEL="enemy";w.OMPCBHNDCGN=siege;
    Check((string)Call("ArmyBattleRegion",w,faction)=="siege"&&Call("BattleTransitRegion",w,faction)==null,"isolated army passage");
    siege.AMPFPDCFKML.FCCCAEMCIEL="neutral";Check(Call("ArmyBattleRegion",w,faction)==null,"no neutral bypass");w.OMPCBHNDCGN=null;
   }
   if(mode==2)faction.LJLGEILIFKP.Remove("ally");
   if(mode==3)faction.LJLGEILIFKP.Remove("enemy");
   if(mode==4)JCCFMNEPIHL.NHMPIFHGAEK[1444]=new(){m_belongPower="F",m_targetCity="target"};
   if(mode==5)w.CMHBAAEHCPF[side]=80000;
   if(mode==6)NavMesh.Blocked=true;
   if(mode==7)source.AMPFPDCFKML.CJOMACINGIP=0;
   bool direct=mode==11;Wa_Controller.m_warInfo=direct?w:null;GameObject.WorldVisible=!direct;
   Call("Assess",w,0d,direct);
   var t=source.Last;
   if(mode>=2&&mode<=7){Check(t==null||t.Dismissed,"blocked "+mode);continue;}
   Check(t!=null&&!t.Dismissed&&t.m_targetWarInfo==w&&t.m_belongPower=="F"&&t.m_warInfo==null,"allied dispatch "+mode+" calls="+source.Calls);
   Check((bool)Call("AlliedTransit",t,w,side)&&!(bool)Call("AlliedTransit",t,w,1-side)&&t.GetSoldierNum(false)<=50000,"right side and reserve");
   if(mode==0)Check(t.GetSoldierNum(false)==40000,"expanded aid with existing reserve actual="+t.GetSoldierNum(false));
   Call("Assess",w,100d,direct);Check(source.Calls==1,"no duplicate");
   if(mode==0){a.LJLGEILIFKP.Clear();Call("OwnedMovement",t);Check(t.Dismissed,"treaty recall");}
   if(mode==1){Call("ForgetBattle",w);Check(t.Dismissed,"ended battle");}
   if(mode==8){t.m_targetCity="manual";Call("OwnedMovement",t);Check(!t.Dismissed&&t.m_targetCity=="manual","manual preserved");}
   if(mode==9){faction.LJLGEILIFKP.Remove("enemy");Call("OwnedMovement",t);Check(t.Dismissed,"peace recall");}
   if(mode==13){FDJBDOAONLG.PLOCBFJAEHB++;JCCFMNEPIHL.NHMPIFHGAEK[1777]=new(){m_belongPower="F",m_targetCity="new"};Call("OwnedMovement",t);Check(t.Dismissed,"domestic reprioritization");}
   if(mode==14){t.StartDeploy();a.LJLGEILIFKP.Clear();Call("OwnedMovement",t);Check(!t.Dismissed&&t.m_warInfo==null&&t.m_targetWarInfo==null&&t.m_listMovePos.Count==0,"physical return");}
   if(mode==10){var ms=(IDictionary)typeof(StrategicSupport).GetField("missions",F).GetValue(null);ms.Clear();Call("RestoreAlliedMarch",t,w);Check(ms.Count==1,"reload mission");}
   if(direct){typeof(StrategicSupport).GetField("battleClock",F).SetValue(null,100d);for(int i=0;i<15;i++)Call("AdvanceMissions",w,1f);Check(t.m_warInfo==w&&t.m_belongPower=="F"&&t.Moves==10,"physical tactical arrival");}
  }
  Wa_Controller.m_warInfo=null;GameObject.WorldVisible=true;Call("ResetBattleState");Console.WriteLine("PASS Allied178 both sides, home priority, diplomacy, route, food, manual, reload, expiry and simulated tactical arrival");
 }
 static void PatrolTest(){
  Setup();foreach(var unit in source.AMPFPDCFKML.PBJLDMLAPFH)unit.CMHBAAEHCPF=10000;
  var ally=new GCABJCKPBLL{GOFNAOOIJBI="ally"};FDJBDOAONLG.FNILOFPFKJE["ally"]=ally;
  faction.LJLGEILIFKP["ally"]=new(){PAEABACMIMN=EENMIPKGEJO.Ally};ally.LJLGEILIFKP["F"]=new(){PAEABACMIMN=EENMIPKGEJO.Ally};
  ally.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};
  var city=new DPEPLODJFLG{GNBJMIDPNMF="allyCity"};city.AMPFPDCFKML.FCCCAEMCIEL="ally";AKPDLMELHJO.GLCKKGJNMFO["allyCity"]=city;
  enemy.m_bma=null;enemy.m_belongPower="enemy";enemy.m_targetCity="allyCity";enemy.m_deployState=BCLMBKEEEMG.Expedition;enemy.Combat=15000;enemy.gameObject.SetActive(true);
  Check((string)Call("AttackedAlly",enemy,faction)=="ally","mutual ally and common enemy");
  foreach(var step in (IEnumerable<string>)Call("AllyPatrol",faction)){}
  Check(source.Last!=null&&source.Last.m_attackTarget==enemy&&!source.Last.Dismissed,"actual allied interception order "+source.Calls);
  var guards=(IDictionary)typeof(StrategicSupport).GetField("allyGuards",F).GetValue(null);
  ally.LJLGEILIFKP.Clear();Call("WatchAllyGuard",guards[source.Last.Pointer]);Check(guards.Count==0&&source.Last.Dismissed,"cancel allied muster");
  Console.WriteLine("PASS ally interception and treaty revocation");
 }
 public static void Run(){
  PatrolTest();Allied178();
  Setup();var units183=source.AMPFPDCFKML.PBJLDMLAPFH;units183.Clear();
  for(int i=0;i<11;i++)units183.Add(new(){CMHBAAEHCPF=10000});
  var army183=new Wo_DeployTeamCtrl{m_targetFoodDay=60,Food=0};
  army183.m_dicDeployArmy["leader"]=new(){units183[0],units183[1],units183[2]};
  source.PPDFGFECLKN.Add(new DPEPLODJFLG{GNBJMIDPNMF="border183",AMPFPDCFKML=new(){FCCCAEMCIEL="enemy"}});
  source.AMPFPDCFKML.CJOMACINGIP=3606381;
  Check((long)Call("HuntHomeFloor",source,faction,army183)==2400000,"only remaining 80k need local reserve");
  Check((bool)Call("HuntFoodSafe",source,faction,army183),"historical food covers garrison and journey");
  source.AMPFPDCFKML.CJOMACINGIP=2300000;Check(!(bool)Call("HuntFoodSafe",source,faction,army183),"reserve never spent");
  Call("WaitForHuntFood",source,faction,enemy,army183);Check((bool)Call("WaitingForHuntFood",source,enemy),"skip unchanged underfunded muster");
  source.AMPFPDCFKML.CJOMACINGIP=3606381;Check(!(bool)Call("WaitingForHuntFood",source,enemy),"delivery wakes immediately");
  Console.WriteLine("PASS r183 hunt food: 110k roster, 30k leaving, reserve and supply wakeup");
  Setup(100);
  var border181=new DPEPLODJFLG{GNBJMIDPNMF="fort181",BKBGONADDJA=new(-10)};
  border181.AMPFPDCFKML.FCCCAEMCIEL="enemy";border181.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=90000,CMHBAAEHCPF=90000});
  source.PPDFGFECLKN.Add(border181);
  var teams181=JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList();
  var siege181=((int Home,int Ready,long Power,long Budget))Call("AttackStock",source,faction,teams181);
  var local181=((int Home,int Ready,long Power,long Budget))Call("HuntStock",source,faction,teams181);
  Check(siege181.Budget==0&&local181.Budget>0,"passive strong border keeps ordinary siege blocked but permits local patrol");
  RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy,"live hunt generation uses the same risk budget");
  long required181=(long)Math.Ceiling(local181.Power*(double)Call("Retention",source,faction));
  Check((long)Call("ReserveCityPower",source,JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList())>=required181,"actual native team retains risk-based combat floor");
  JCCFMNEPIHL.NHMPIFHGAEK[181]=new(){m_id=181,m_belongPower="enemy",m_targetCity=source.GNBJMIDPNMF};
  Check(!(bool)Call("GuardHuntStart",source.Last)&&Orders.Count==0,"new invasion prevents departure");
  Setup();var other181=(DPEPLODJFLG)Fixture(typeof(Relief86Tests),"City","other181",-20f);
  JCCFMNEPIHL.NHMPIFHGAEK[181]=new(){m_id=181,m_belongPower="enemy",m_targetCity=other181.GNBJMIDPNMF};
  source.PPDFGFECLKN.Add(other181);
  RunHunt();Check(source.Calls==0&&Orders.Count==0,"adjacent invasion takes priority");
  source.PPDFGFECLKN.Clear();RunHunt();Check(Orders.Count==1,"distant invasion does not veto safe local hunt");
  JCCFMNEPIHL.NHMPIFHGAEK.Remove(181);RunHunt();Check(Orders.Count==1,"resumes after invasion clears");
  Console.WriteLine("PASS r181 passive border, active invasion, other home city and defense release");

  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100108";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy, "BMA100108");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100208";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100208");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100209";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy, "BMA100209");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100109";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy, "BMA100109");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100309";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy, "BMA100309");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100409";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy, "BMA100409");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100509";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy, "BMA100509");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100609";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy, "BMA100609");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100709";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy, "BMA100709");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100160";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100160");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100260";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100260");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100118";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100118");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100360";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100360");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA101160";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA101160");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100460";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100460");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA101360";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA101360");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100760";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100760");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA101060";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA101060");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100860";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100860");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA101260";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA101260");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100560";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100560");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100960";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100960");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA100660";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA100660");
  Setup();enemy.m_bma.GNBJMIDPNMF="UNKNOWN";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "UNKNOWN");
  Setup();enemy.m_bma.GNBJMIDPNMF="BMA1001eyqs2";enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=37000;RunHunt();Check(Orders.Count==0&&source.Calls==0, "BMA1001eyqs2");
  Setup();enemy.m_bma=null;RunHunt();Check(Orders.Count==0&&source.Calls==0,"removed mod: missing definition");
  Setup();enemy.m_bma.GNBJMIDPNMF=null;RunHunt();Check(Orders.Count==0&&source.Calls==0,"missing ID");
  Setup();enemy.m_bma.GNBJMIDPNMF="";RunHunt();Check(Orders.Count==0&&source.Calls==0,"empty ID");
  Setup();RunHunt();Check(Orders.Count==1,"initial hunt");enemy.m_bma=null;Check(!(bool)Call("GuardHuntStart",source.Last)&&Orders.Count==0,"definition removed before departure");
  Setup();enemy.m_belongPower="Other";Check(!(bool)Call("Raider",enemy),"faction protection");enemy.m_belongPower="";enemy.m_isPrivate=true;Check(!(bool)Call("Raider",enemy),"private protection");
  Console.WriteLine("PASS 24 definitions + unknown + ownership guards");
  Setup();Check((int)Call("HuntPower",enemy)==223805,"reproduce observed 34500 raiders with required adjusted power223805");
  RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy&&!source.Last.Dismissed,"low raw surplus and high commander-adjusted real assembly can hunt");
  Check((long)Call("RawArmy",source.Last)<223805&&source.Last.GetCombatVal()>=223805,"raw retention and actual battle power are kept distinct");
  Check((long)Call("ReserveCityPower",source,JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList())>=4000,"command bonus does not remove physical home reserve");
  Check((bool)Call("GuardHuntStart",source.Last),"same native power comparison approves departure");int calls=source.Calls;RunHunt();Check(source.Calls==calls&&Orders.Count==1,"existing hunt cannot create duplicate expedition");
  enemy.Combat=1000000;Check(!(bool)Call("GuardHuntStart",source.Last)&&source.Last.Dismissed&&Orders.Count==0,"enemy growth before departure cancels now-underpowered force");
  Setup(1);RunHunt();Check(source.Calls==1&&source.Last.Dismissed&&Orders.Count==0,"truly weak assembled force is dismissed before departure");RunHunt();Check(source.Calls==1,"unchanged failed roster does not create repeated armies");
  source.Roster[0].GNBJMIDPNMF="new-commander";RunHunt();Check(source.Calls==2,"new available commander immediately reopens comparison");
  FDJBDOAONLG.PLOCBFJAEHB+=3;source.AMPFPDCFKML.PBJLDMLAPFH[0].CMHBAAEHCPF++;RunHunt();Check(source.Calls==2,"minor replenishment cannot trigger another hopeless army");
  FDJBDOAONLG.PLOCBFJAEHB+=27;RunHunt();Check(source.Calls==3,"deep shortage has bounded live recheck");
  Setup();source.AMPFPDCFKML.PBJLDMLAPFH.RemoveRange(1,9);RunHunt();Check(source.Calls==0,"last garrison unit cannot be exported even with giant commander bonus");
  Setup();faction.FCMJCOGCDFK["gov"].HJDLBLHKFGL=ALLNEMONIFJ.StopWar;RunHunt();Check(source.Calls==0,"StopWar remains authoritative");
  Setup();NavMesh.Blocked=true;RunHunt();Check(source.Calls==0,"blocked actual map path never assembles a hunter");NavMesh.Blocked=false;
  Setup();source.Generated=()=>{source.Last.Combat=500000;faction.FCMJCOGCDFK["gov"].HJDLBLHKFGL=ALLNEMONIFJ.StopWar;};RunHunt();Check(source.Last.Dismissed&&Orders.Count==0,"policy change during native generation rolls back");
  Setup();source.Generated=()=>{source.Last.Combat=500000;JCCFMNEPIHL.NHMPIFHGAEK.Remove(1407);};RunHunt();Check(source.Last.Dismissed&&Orders.Count==0,"target removed during native creation cannot receive an order");
  Setup();enemy.m_isPrivate=true;RunHunt();Check(source.Calls==0,"private army is not treated as a raider");
  Setup();source.ThrowGeneration=true;try{RunHunt();}catch(InvalidOperationException){}Check(!(bool)typeof(StrategicSupport).GetField("offenseGenerating",F).GetValue(null)&&Orders.Count==0,"native exception restores generation scope");
  Fixture(typeof(OffensiveTests),"Setup");var t=typeof(OffensiveTests);source=(DPEPLODJFLG)t.GetField("c",F).GetValue(null);var target=(DPEPLODJFLG)t.GetField("target",F).GetValue(null);faction=FDJBDOAONLG.FNILOFPFKJE["F"];
  target.Power=50000;source.Generated=()=>source.Last.Combat=500000;Fixture(t,"RunPlan");Check(source.Last!=null&&!source.Last.Dismissed&&(bool)Fixture(t,"Start"),"ordinary city attack no longer compares raw surplus against adjusted defenders");
  Setup();RunHunt();var hunter=source.Last;var order=Orders[hunter.Pointer];
  FDJBDOAONLG.PLOCBFJAEHB+=8;Call("CheckHunt",order);hunter.m_deployState=BCLMBKEEEMG.Expedition;
  FDJBDOAONLG.PLOCBFJAEHB++;Call("CheckHunt",order);Check(Orders.Count==1&&hunter.m_attackTarget==enemy&&!hunter.Dismissed,"eight-day assembly is not counted as stationary marching");
  FDJBDOAONLG.PLOCBFJAEHB+=3;Call("CheckHunt",order);Check(Orders.Count==1&&hunter.m_attackTarget==enemy&&hunter.NativeMarchRetries==1,"stationary valid hunt retries same raider without recall/disband loop");
  Orders.Clear();Call("RestoreSavedHunt",hunter);Check(Orders.Count==1&&hunter.m_attackTarget==enemy,"load restores monitoring of existing raider target");
  Call("RestoreSavedHunt",hunter);Check(Orders.Count==1,"restored order is not duplicated");
  Orders.Clear();hunter.m_isPrivate=true;Call("RestoreSavedHunt",hunter);Check(Orders.Count==0,"private hunt remains untouched");
  Setup();RunHunt();hunter=source.Last;enemy.Combat=439339;enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=100000;hunter.Combat=587553;
  Check((string)Call("HuntStrengthBlock",587553L,enemy,false)=="departure-power-insufficient","observed under-margin army still cannot newly launch");
  Check(Call("HuntStrengthBlock",587553L,enemy,true)==null,"observed 0.9 percent margin drop cannot recall committed hunt");
  enemy.Combat=400000;
  Check(Call("HuntStrengthBlock",200000L,enemy,true)==null,"exact half power and soldiers continue");
  Check((string)Call("HuntStrengthBlock",199999L,enemy,true)=="major-power-deficit","strictly below half power withdraws");
  enemy.Combat=165781;enemy.m_dicDeployArmy["raiders"][0].CMHBAAEHCPF=34500;hunter.Combat=200000;
  hunter.m_deployState=BCLMBKEEEMG.Assemble;Check((string)Call("HuntBlock",Orders[hunter.Pointer])=="departure-power-insufficient","assemble guard keeps original advantage");
  hunter.m_deployState=BCLMBKEEEMG.Expedition;Check(Call("HuntBlock",Orders[hunter.Pointer])==null,"same valid force continues once marching");
  Call("ResetWork");Call("ResetOffense");Orders.Clear();JGPEBEJLCDM.RegionAt=null;Console.WriteLine($"PASS Hunt94 {count} observed scale-mismatch, native assembly, home reserve, failure retry and ordinary attack checks; native calls mocked, not gameplay.");
 }
}
