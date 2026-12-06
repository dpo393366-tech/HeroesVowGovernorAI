using System;using System.Collections;using System.Collections.Generic;using System.Linq;using System.Reflection;using UnityEngine;using UnityEngine.AI;
public static class BattleRetry118Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;static DPEPLODJFLG source;static BKEDHFGELMK war;static GCABJCKPBLL faction;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static T Field<T>(string n)=>(T)typeof(StrategicSupport).GetField(n,F).GetValue(null);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("BattleRetry118: "+why);}
 static void Setup(){
  typeof(Emergency88Tests).GetMethod("Setup",F).Invoke(null,null);Call("ResetManualOrders");EONGLFEHIGF.EANNGHPLPOJ.Clear();
  source=(DPEPLODJFLG)typeof(BattleIntegrationTests).GetField("source",F).GetValue(null);war=(BKEDHFGELMK)typeof(BattleIntegrationTests).GetField("war",F).GetValue(null);faction=FDJBDOAONLG.FNILOFPFKJE["F"];
  FDJBDOAONLG.PLOCBFJAEHB=100;FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="F";
 }
 static Wo_DeployTeamCtrl Send(Func<double,bool> useful=null){var teams=JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList();return (Wo_DeployTeamCtrl)Call("DispatchBattle",source,war,0,10000,30d,false,teams,Call("AttackReserved",teams),useful??(_=>true));}
 static void NativeCancel(Wo_DeployTeamCtrl t){Call("RecordDismissal",t);t.Dismiss(true,false);}
 static string Signature()=>(string)Call("BattleDispatchSignature",source,war,faction,JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList());
 public static void Run(){
  Setup();NavMesh.LocalMissing=true;
  try{Check(Send()==null&&source.Calls==0,"broad road sample cannot authorize missing local placement");}
  finally{NavMesh.LocalMissing=false;}
  Check(Send()!=null,"temporary obstacle cleared without blacklisting the city");
  Setup();Check(Send(_=>false)==null&&source.Calls==1&&source.Last.Dismissed,"first actual arrival rejection rolls back generated army");
  for(int i=0;i<143;i++){FDJBDOAONLG.PLOCBFJAEHB=100+i/143d;Check(Send(_=>false)==null,"repeated failed assessment produces no new army "+i);}
  Check(source.Calls==1,"143 unchanged assessments cause one assembly, not 143 notifications");
  FDJBDOAONLG.PLOCBFJAEHB=101;Send(_=>false);FDJBDOAONLG.PLOCBFJAEHB=102;Send(_=>false);Check(source.Calls==1,"next two daily decisions do not reassemble unchanged rejected force");
  Check(Send(_=>true)!=null&&source.Calls==2,"battle becomes supportable at measured ETA: retry immediately");
  Setup();Send(_=>false);war=new(){DJCAONNAOAG="another war",HBDCHNBAMFL=new(-100)};Check(Send()!=null&&source.Calls==2,"same city may support another battle immediately");
  Setup();Send(_=>false);source.AMPFPDCFKML.PBJLDMLAPFH.Add(new());Check(Send(_=>false)==null&&source.Calls==2,"new local troop roster reopens assessment");
  Setup();Send(_=>false);war.HBDCHNBAMFL=new(80);Send(_=>false);Check(source.Calls==2,"battle movement invalidates rejected road/arrival snapshot");
  Setup();Send(_=>false);FDJBDOAONLG.PLOCBFJAEHB=103;Send(_=>false);Check(source.Calls==2,"bounded periodic retry can detect unobserved native changes");
  FDJBDOAONLG.PLOCBFJAEHB=106;Send(_=>false);Check(source.Calls==2,"second identical failure backs off longer without daily cancellation");
  Setup();var t=Send();Check(t!=null&&source.Calls==1,"native-cancel fixture starts actual mod assembly");NativeCancel(t);
  for(int day=100;day<=102;day++){FDJBDOAONLG.PLOCBFJAEHB=day;Check(Send()==null,"predeparture native cancellation retained on day "+day);}Check(source.Calls==1,"native cancellation memory prevents repeated generation");
  Setup();t=Send();Call("RecordAttackDeparture",t,source);t.Position=war.HBDCHNBAMFL;NativeCancel(t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"normal postdeparture arrival demobilization does not blacklist source");
  Setup();t=Send();t.m_id++;Call("RecordDismissal",t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"pooled army identity mismatch cannot reject new source");
  Setup();t=Send();t.m_warInfo=war;Call("RecordDismissal",t);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"battle cleanup is not predeparture failure");
  Setup();Send(_=>false);Call("ForgetBattle",war);Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"battle recycle clears failure records");
  Setup();Send(_=>false);Call("ResetBattleState");Check(Field<IDictionary>("rejectedBattleDispatches").Count==0,"save switch clears rejected attempts");
  Setup();string signature=Signature();Call("RejectBattleDispatch",source,war,0,false,signature,"journey-food",30d,1,(long)source.AMPFPDCFKML.CJOMACINGIP);source.AMPFPDCFKML.CJOMACINGIP*=2;
  Check((bool)Call("BattleDispatchReady",source,war,0,false,signature,new Func<double,bool>(_=>true)),"food replenishment reopens failed journey without waiting");
  Setup();long originalFood=source.AMPFPDCFKML.CJOMACINGIP;source.Generated=()=>source.AMPFPDCFKML.CJOMACINGIP=0;
  Send();source.AMPFPDCFKML.CJOMACINGIP=(int)originalFood;Send();Check(source.Calls==1,"assembly rollback food refund is not mistaken for new supply");
  Setup();source.Generated=()=>source.Last.m_listHero.Clear();Send();Check(source.Last.Dismissed&&Field<IDictionary>("rejectedBattleDispatches").Count==1,"generator result rejected internally also records cancelled assembly");
  Call("ResetBattleState");Call("ResetWork");Call("ResetDefense");Call("ResetManualOrders");
  Console.WriteLine("PASS BattleRetry118 "+checks+" unchanged failure, native dismissal, early reopen and lifecycle checks; native calls mocked, reporter save not available.");
 }
}
