using System;using System.Collections;using System.Collections.Generic;using System.Linq;using System.Reflection;
public static class Attack120Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;static DPEPLODJFLG c,target;static GCABJCKPBLL f;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Attack120: "+why);}
 static void Setup(){typeof(OffensiveTests).GetMethod("Setup",F).Invoke(null,null);Call("ResetOffense");c=(DPEPLODJFLG)typeof(OffensiveTests).GetField("c",F).GetValue(null);target=(DPEPLODJFLG)typeof(OffensiveTests).GetField("target",F).GetValue(null);f=FDJBDOAONLG.FNILOFPFKJE["F"];}
 static bool Ready(int required)=>(bool)Call("CombatProbeReady",c,"city:"+target.Pointer,required,JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList());
 static void Fail()=>Call("FailedAttackProbe",c,target,122999,52080,"insufficient-attack-power");
 public static void Run(){
  Setup();var shape=("source",1000L);Call("RecordFormation",c,true,shape,10000L);
  double Sample((string,long) value)=>(double)Call("RecentFormation",c.Pointer,true,value);
  Check((bool)Call("KnownShortfall",new double[]{Sample(shape),Sample(("source",1001L))},100000L),"minor recovery cannot force a second hopeless joint muster");
  Check(!(bool)Call("KnownShortfall",new double[]{Sample(shape),Sample(("new officer",1000L))},100000L),"new donor reopens assembly");
  Check(!(bool)Call("KnownShortfall",new double[]{Sample(shape),Sample(shape)},20000L),"adequate combined power must get native validation");
  Check(double.IsInfinity((double)Call("RecentFormation",c.Pointer,false,shape)),"hunt and siege cannot share a power sample");
  FDJBDOAONLG.PLOCBFJAEHB+=10;Check(double.IsInfinity(Sample(shape)),"unobserved changes receive bounded recheck");
  Setup();Fail();for(int day=1;day<=73;day++){FDJBDOAONLG.PLOCBFJAEHB=100+day;foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH){a.CMHBAAEHCPF++;a.HBNILBFAPJA=day%2==0?LGEJGPLIEHN.Train:LGEJGPLIEHN.None;}Check(!Ready(122999+day%7),"73-day power failure cannot reopen by time, tiny headcount gain, training state, or enemy estimate noise day="+day);}
  Check(c.Calls==0,"read-only 73-day assessments never create/dismiss troops");
  Setup();Fail();Check(Ready(52080),"defender weakens to actual measured assembly power: reopen immediately");
  Setup();Fail();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.CombatValue=(int)(a.KCDPGJMNHBD()*1.01);Check(!Ready(122999),"tiny training power gain cannot trigger same hopeless assembly");
  foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.CombatValue*=3;Check(Ready(122999),"sufficient estimated usable power gain allows actual native validation");
  Setup();Fail();c.Roster.Add(new COAEICEFHJA{GNBJMIDPNMF="commander-new",CommandSlots=5,AMPFPDCFKML=new HeroRow{GDOGLAMADHM=c.GNBJMIDPNMF,FCCCAEMCIEL="F"}});Check(Ready(122999),"additional usable commander capacity reopens");
  Setup();Fail();c.AMPFPDCFKML.PBJLDMLAPFH.Add(c.AMPFPDCFKML.PBJLDMLAPFH[0]);Call("NormalizeTroopReferences",c);Check(!Ready(122999),"duplicate cleanup cannot reopen");
  Setup();Fail();target.AMPFPDCFKML.FCCCAEMCIEL="other";Check(Ready(122999),"target ownership change invalidates prior failure");
  Setup();Fail();c.AMPFPDCFKML.FCCCAEMCIEL="other";Check(Ready(122999),"source ownership change does not carry predecessor policy");
  Setup();Fail();FDJBDOAONLG.PLOCBFJAEHB=99;Check(Ready(122999),"save rollback invalidates future record");
  Setup();Fail();Check((bool)Call("CombatProbeReady",c,"city:other",122999,JCCFMNEPIHL.NHMPIFHGAEK.Values.ToList()),"other target unaffected");
  Setup();Fail();Call("ResetOffense");Check(Ready(122999),"save state reset clears power failures");
  Setup();Fail();var records=(IDictionary)typeof(StrategicSupport).GetField("failedCombatProbes",F).GetValue(null);var record=records[c.GNBJMIDPNMF+"/city:"+target.Pointer];var capacity=record.GetType().GetField("Capacity").GetValue(record);capacity.GetType().GetField("Raw").SetValue(capacity,0L);Check(Ready(122999),"previous zero usable budget becoming positive cannot be permanently stuck");
  Setup();Call("FailedAttackProbe",c,target,122999,0,"insufficient-attack-power");foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.CombatValue=a.KCDPGJMNHBD()*2;Check(Ready(122999),"zero actual result permits a new probe after material source improvement");
  Setup();Call("FailedAttackProbe",c,target,122999,52080,"low-morale");FDJBDOAONLG.PLOCBFJAEHB=130;Check(Ready(122999),"non-power failure retains bounded periodic retry");
  Setup();c.Generated=()=>c.Last.Combat=1;Check(!(bool)Call("TryAttack",c,target,f,"gov")&&c.Last.Dismissed,"actual production attack rejects insufficient assembled power once");
  for(int day=1;day<=73;day++){FDJBDOAONLG.PLOCBFJAEHB=100+day;Check(!(bool)Call("TryAttack",c,target,f,"gov"),"production attack stays deferred day="+day);}
  Check(c.Calls==1,"73 days through production dispatcher cause one failed assembly, not periodic notification storms");
  Call("ResetOffense");Call("ResetWork");Console.WriteLine("PASS Attack120 "+checks+" assertions including two 73-day loops; native generation mocked, no reporter save gameplay verification.");
 }
}
