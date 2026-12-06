using System;using System.Linq;using System.Reflection;using System.Collections.Generic;using UnityEngine;using UnityEngine.AI;
public static class Emergency88Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int count;static DPEPLODJFLG source;static BKEDHFGELMK war;static GCABJCKPBLL f;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static void Check(bool b,string s){count++;if(!b)throw new Exception("Emergency88: "+s);}
 static void Setup(){typeof(BattleIntegrationTests).GetMethod("Setup",F).Invoke(null,null);Call("ResetBattleState");Call("ResetDefense");Call("ResetWork");NavMesh.Blocked=false;NavMesh.Detour=0;JGPEBEJLCDM.Region=null;JGPEBEJLCDM.RegionAt=null;source=(DPEPLODJFLG)typeof(BattleIntegrationTests).GetField("source",F).GetValue(null);war=(BKEDHFGELMK)typeof(BattleIntegrationTests).GetField("war",F).GetValue(null);f=FDJBDOAONLG.FNILOFPFKJE["F"];}
 static Wo_DeployTeamCtrl Send(){var teams=JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList();var used=(HashSet<IntPtr>)Call("AttackReserved",teams);return (Wo_DeployTeamCtrl)Call("GenerateEmergencyRelief",source,war,99999,30d,teams,used);}
 public static void Run(){
  Setup();var defended=new DPEPLODJFLG{GNBJMIDPNMF="defended"};defended.AMPFPDCFKML.FCCCAEMCIEL="F";war.OMPCBHNDCGN=defended;war.MALCGFIEDGL=new[]{"enemy","F"};
  Check(Send()?.GetSoldierNum(false)==7000,"own city defense sends seven while preserving at least one quarter of power");Check(Send()==null,"own city emergency cannot drain reserve on repeated scans");
  Setup();war.OMPCBHNDCGN=defended;war.MALCGFIEDGL=new[]{"enemy","F"};source.AMPFPDCFKML.PBJLDMLAPFH.RemoveRange(2,8);source.HomeOfficerCount=2;
  var roster=source.AMPFPDCFKML.PBJLDMLAPFH;roster[0].CMHBAAEHCPF=7000;roster[1].CMHBAAEHCPF=3000;roster[0].CombatValue=700;roster[1].CombatValue=300;
  Check(Send()?.GetSoldierNum(false)==7000,"whole stronger unit can leave a real defending unit and commander");
  Setup();war.OMPCBHNDCGN=defended;war.MALCGFIEDGL=new[]{"enemy","F"};
  var nearby=new DPEPLODJFLG{GNBJMIDPNMF="counter",BKBGONADDJA=new(2)};nearby.AMPFPDCFKML.FCCCAEMCIEL="enemy";nearby.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=100000});source.PPDFGFECLKN.Add(nearby);
  Check(Send()?.GetSoldierNum(false)==4000,"even a friendly siege cannot empty a donor facing immediate counterattack");
  Setup();var first=Send();Check(first!=null&&first.GetSoldierNum(false)==6000,"urgent request sends six of ten rather than ordinary four");Check(Send()==null,"same-battle repeated request keeps initial 35-percent floor instead of recursively emptying city");
  var secondWar=new BKEDHFGELMK{DJCAONNAOAG="other battle"};war=secondWar;Check(Send()==null,"same source cannot reset its home floor by switching to a different battle");
  Setup();var abroad=new Wo_DeployTeamCtrl{m_id=900,m_belongPower="F",m_assembleCity=source.GNBJMIDPNMF};abroad.m_dicDeployArmy["away"]=Enumerable.Range(0,40).Select(_=>new KABCPBBBEHB()).ToList();JCCFMNEPIHL.NHMPIFHGAEK[900]=abroad;Check(Send()?.GetSoldierNum(false)==6000,"already unavailable army does not create an impossible home reserve");
  Setup();source.AMPFPDCFKML.PBJLDMLAPFH.RemoveRange(2,8);source.HomeOfficerCount=2;Check(Send()?.GetSoldierNum(false)==1000,"two-unit two-officer city sends one and preserves one commander and unit");Check(Send()==null,"last physical unit and commander never sent");
  Setup();f.FCMJCOGCDFK["gov"].HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Check(Send()!=null,"StopWar permits urgent defense support");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK[900]=new(){m_id=900,m_belongPower="enemy",m_targetCity=source.GNBJMIDPNMF};Check(Send()==null,"real enemy marching at home blocks urgent export");
  Setup();var border=new DPEPLODJFLG{GNBJMIDPNMF="near-threat",BKBGONADDJA=new(2)};border.AMPFPDCFKML.FCCCAEMCIEL="enemy";border.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=100000});source.PPDFGFECLKN.Add(border);Check(Send()?.GetSoldierNum(false)==4000,"potential close enemy raises retained share to60 without demanding impossible100k home power");
  Setup();source.Generated=()=>JCCFMNEPIHL.NHMPIFHGAEK[901]=new(){m_id=901,m_belongPower="enemy",m_targetCity=source.GNBJMIDPNMF};Check(Send()==null&&source.Last.Dismissed,"attack appears during native creation: transaction cancelled");
  Setup();source.Generated=()=>f.FCMJCOGCDFK["gov"].HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Check(Send()!=null&&!source.Last.Dismissed,"StopWar selected during assembly does not cancel defense");
  Setup();source.ThrowGeneration=true;try{Send();}catch(TargetInvocationException){}Check(typeof(StrategicSupport).GetField("emergencyContext",F).GetValue(null)==null,"native exception restores urgent scope");
  Setup();source.AMPFPDCFKML.CJOMACINGIP=0;Check(Send()==null,"no-food city not emptied");
  Setup();source.PathBlocked=true;Call("Assess",war,0d,true);Check(source.Last!=null&&!source.Last.Dismissed,"obsolete native direct-route veto cannot reject a fully validated physical relief path");
  Routes();Call("ResetBattleState");Call("ResetWork");Call("ResetDefense");Console.WriteLine($"PASS Emergency88 {count} urgent budgets, rollback, multi-front ledger and friendly-route fallback checks; native calls mocked.");
 }
 static void Routes(){
  Setup();source.GNBJMIDPNMF="Runan";source.BKBGONADDJA=new(0);
  var via=new DPEPLODJFLG{GNBJMIDPNMF="Xinye",BKBGONADDJA=new(0,0,20)};via.AMPFPDCFKML.FCCCAEMCIEL="F";
  var dest=new DPEPLODJFLG{GNBJMIDPNMF="Xuchang",BKBGONADDJA=new(40)};dest.AMPFPDCFKML.FCCCAEMCIEL="enemy";
  var blocked=new DPEPLODJFLG{GNBJMIDPNMF="other-hostile"};blocked.AMPFPDCFKML.FCCCAEMCIEL="enemy";
  var rear=new DPEPLODJFLG{GNBJMIDPNMF="Shouchun",BKBGONADDJA=new(-20)};rear.AMPFPDCFKML.FCCCAEMCIEL="F";
  source.PPDFGFECLKN.Add(dest);source.PPDFGFECLKN.Add(via);via.PPDFGFECLKN.Add(dest);rear.PPDFGFECLKN.Add(source);
  source.EJIFHEPEFFD[dest.GNBJMIDPNMF]=new(){BKFHEOCAHJO=new(){blocked}};
  rear.EJIFHEPEFFD[dest.GNBJMIDPNMF]=new(){BKFHEOCAHJO=new(){source,blocked}};
  JGPEBEJLCDM.RegionAt=p=>p.x< -15?rear:p.x>38?dest:p.x>10&&p.x<30&&p.z<2?blocked:p.z>1?via:source;
  object[] args={source.BKBGONADDJA,dest.BKBGONADDJA,f,dest.GNBJMIDPNMF,false,null,0d};
  Check((bool)Call("ReliefPath",args)&&((List<Vector3>)args[5]).Any(p=>p.z==20),"Runan direct line crosses foreign territory: find actual Xinye corridor");
  args[0]=rear.BKBGONADDJA;Check((bool)Call("ReliefPath",args)&&((List<Vector3>)args[5]).Any(p=>p.z==20),"Shouchun through Runan can use the same extra friendly detour");
  war.OMPCBHNDCGN=dest;war.HBDCHNBAMFL=dest.BKBGONADDJA;var moving=new Wo_DeployTeamCtrl{m_belongPower="F",Position=rear.BKBGONADDJA,m_deployState=BCLMBKEEEMG.Expedition};
  Check((bool)Call("MoveRelief",moving,dest,war,false,f,false)&&moving.m_listMovePos.Any(p=>p.z==20),"validated alternate waypoints reach the actual native movement list");
  via.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check(!(bool)Call("ReliefPath",args),"captured detour cannot be treated as a friendly corridor");
  JGPEBEJLCDM.RegionAt=null;JGPEBEJLCDM.Region=null;
 }
}
