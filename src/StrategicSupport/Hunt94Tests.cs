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
 public static void Run(){
  Setup();Check((int)Call("HuntPower",enemy)==223805,"reproduce observed 34500 raiders with required adjusted power223805");
  RunHunt();Check(Orders.Count==1&&source.Last.m_attackTarget==enemy&&!source.Last.Dismissed,"low raw surplus and high commander-adjusted real assembly can hunt");
  Check((long)Call("RawArmy",source.Last)<223805&&source.Last.GetCombatVal()>=223805,"raw retention and actual battle power are kept distinct");
  Check((long)Call("ReserveCityPower",source,JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList())>=4000,"command bonus does not remove physical home reserve");
  Check((bool)Call("GuardHuntStart",source.Last),"same native power comparison approves departure");int calls=source.Calls;RunHunt();Check(source.Calls==calls&&Orders.Count==1,"existing hunt cannot create duplicate expedition");
  enemy.Combat=1000000;Check(!(bool)Call("GuardHuntStart",source.Last)&&source.Last.Dismissed&&Orders.Count==0,"enemy growth before departure cancels now-underpowered force");
  Setup(1);RunHunt();Check(source.Calls==1&&source.Last.Dismissed&&Orders.Count==0,"truly weak assembled force is dismissed before departure");RunHunt();Check(source.Calls==1,"unchanged failed roster does not create repeated armies");
  source.Roster[0].GNBJMIDPNMF="new-commander";RunHunt();Check(source.Calls==2,"new available commander immediately reopens comparison");
  FDJBDOAONLG.PLOCBFJAEHB+=3;RunHunt();Check(source.Calls==3,"unchanged failure has a bounded game-day retry");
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
