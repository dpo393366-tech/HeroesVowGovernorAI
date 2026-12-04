using System;using System.Linq;using System.Collections.Generic;using System.Reflection;using BepInEx.Configuration;
public static class Construction127Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int checks;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static void Check(bool b,string why){checks++;if(!b)throw new Exception("Construction127: "+why);}
 static (DPEPLODJFLG,GCABJCKPBLL,FNAFEMNNBKP) Setup(){
  typeof(MaintenanceTests).GetMethod("Setup",F).Invoke(null,null);
  var c=(DPEPLODJFLG)typeof(MaintenanceTests).GetField("c",F).GetValue(null);
  var f=(GCABJCKPBLL)typeof(MaintenanceTests).GetField("f",F).GetValue(null);var d=c.EDENKMNBOCG[0];
  var b=new HLPPHMOHLGP{GNBJMIDPNMF="max-building",GIIPKLLADOL=100};OOAOLFDEOIM.NFDNLJELMEC[b.GNBJMIDPNMF]=b;
  for(int i=0;i<240;i++)d.FHEGCDAKJMK.Add(new(){GNBJMIDPNMF=127000+i,CKACGEEMJAH=d,POOICJGIGFM=b,LKIDHIAAKLF=1000});return(c,f,d);
 }
 static (DPEPLODJFLG,GCABJCKPBLL,FNAFEMNNBKP) UpgradeSetup(){
  var (c,f,d)=Setup();d.FHEGCDAKJMK.Clear();
  var b=OOAOLFDEOIM.NFDNLJELMEC["max-building"];
  OOAOLFDEOIM.NFDNLJELMEC["advanced"]=new(){GNBJMIDPNMF="advanced",MLPFGCCJPMJ=b.GNBJMIDPNMF,GIIPKLLADOL=200,EILLIPCJFLD=5000};
  for(int i=0;i<9;i++)d.FHEGCDAKJMK.Add(new(){GNBJMIDPNMF=128000+i,CKACGEEMJAH=d,POOICJGIGFM=b,LKIDHIAAKLF=1000});return(c,f,d);
 }
 static IEnumerable<bool> Maintenance(DPEPLODJFLG c,GCABJCKPBLL f)=>(IEnumerable<bool>)Call("ConstructionSlices",(IEnumerable<bool>)Call("MaintenanceSteps",c,f),10000d,256);
 public static void Run(){
  var (c,f,d)=Setup();long cash=(long)c.AMPFPDCFKML.HEJGKKKAHMB+f.HEJGKKKAHMB;
  var original=((IEnumerable<bool>)Call("MaintenanceSteps",c,f)).ToList();
  Check(!original.Any(x=>x)&&original.Count>=480,"dense city scans all complete buildings without unnecessary purchases");
  (c,f,d)=Setup();var packed=((IEnumerable<bool>)Call("ConstructionSlices",(IEnumerable<bool>)Call("MaintenanceSteps",c,f),10000d,256)).ToList();
  Check(!packed.Any(x=>x)&&packed.Count<original.Count/20,"same complete maintenance inspection uses fewer queue turns");
  Check(d.FHEGCDAKJMK.Count==240&&cash==(long)c.AMPFPDCFKML.HEJGKKKAHMB+f.HEJGKKKAHMB,"batching neither removes buildings nor changes cash");
  (c,f,d)=Setup();d.FHEGCDAKJMK[239].LKIDHIAAKLF=400;
  using(var steps=((IEnumerable<bool>)Call("ConstructionSlices",(IEnumerable<bool>)Call("MaintenanceSteps",c,f),10000d,256)).GetEnumerator()){
   Check(steps.MoveNext()&&steps.Current,"commit ends batch immediately even after many cheap probes");
   Check(d.FHEGCDAKJMK[239].LKIDHIAAKLF==650,"native repair amount retained");
  }
  (c,f,d)=Setup();
  using(var steps=((IEnumerable<bool>)Call("ConstructionSlices",(IEnumerable<bool>)Call("MaintenanceSteps",c,f),10000d,16)).GetEnumerator()){
   Check(steps.MoveNext()&&!steps.Current,"read-only batch yields at hard step limit");
   d.FHEGCDAKJMK[239].LKIDHIAAKLF=400;c.Siege=true;while(steps.MoveNext())Check(!steps.Current,"siege during queue wait prevents spending");
  }
  Check(d.FHEGCDAKJMK[239].LKIDHIAAKLF==400,"ownership/siege recheck retained after batched wait");
  new StrategicSupport().Load();Check(((ConfigEntry<int>)typeof(StrategicSupport).GetField("buildsPerCity",F).GetValue(null)).Value==8,"fresh configuration permits eight separately budgeted purchases");
  (c,f,d)=UpgradeSetup();cash=(long)c.AMPFPDCFKML.HEJGKKKAHMB+f.HEJGKKKAHMB;
  Check(Maintenance(c,f).Count(x=>x)==8,"nine affordable buildings start exactly eight upgrades per visit");
  Check(d.FHEGCDAKJMK.Count(x=>x.POOICJGIGFM.GNBJMIDPNMF=="advanced")==8&&d.FHEGCDAKJMK.Count(x=>x.FGJGKGCCBOE())==8,"eight distinct upgrades preserve native construction time");
  Check(cash-(long)c.AMPFPDCFKML.HEJGKKKAHMB-f.HEJGKKKAHMB==40000,"eight upgrades paid exactly once each");
  Check(!Maintenance(c,f).Any(),"same maintenance gate prevents duplicate batch");
  (c,f,d)=UpgradeSetup();c.AMPFPDCFKML.HEJGKKKAHMB=20000;f.HEJGKKKAHMB=0;
  Check(Maintenance(c,f).Count(x=>x)==2&&c.AMPFPDCFKML.HEJGKKKAHMB==10000,"batch stops before spending the local reserve");
  (c,f,d)=UpgradeSetup();
  using(var steps=Maintenance(c,f).GetEnumerator()){
   while(steps.MoveNext()&&!steps.Current){}
   Check(d.FHEGCDAKJMK.Count(x=>x.FGJGKGCCBOE())==1,"first purchase yields before second upgrade");
   c.Siege=true;while(steps.MoveNext())Check(!steps.Current,"new siege cancels remaining upgrades");
  }
  Check(d.FHEGCDAKJMK.Count(x=>x.FGJGKGCCBOE())==1,"siege after first upgrade preserves all remaining buildings");
  Console.WriteLine($"PASS Construction127 {checks} production maintenance batching checks; dense city queue yields {original.Count}->{packed.Count}, no game-time acceleration. Native actions mocked.");
 }
}
