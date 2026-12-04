using System;using System.Linq;using System.Reflection;using System.Collections.Generic;using UnityEngine;
public static class Wall133Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int checks;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static void Check(bool b,string why){checks++;if(!b)throw new Exception("Wall133: "+why);}
 static (DPEPLODJFLG,GCABJCKPBLL,FNAFEMNNBKP,HLPPHMOHLGP) Setup(){
  typeof(CityIntegrationTests).GetMethod("Setup",F).Invoke(null,null);Call("ResetWork");
  var c=(DPEPLODJFLG)typeof(CityIntegrationTests).GetField("c",F).GetValue(null);
  var f=(GCABJCKPBLL)typeof(CityIntegrationTests).GetField("f",F).GetValue(null);
  c.KKFJGGKBJBD=new(-160,0,-210);c.EDENKMNBOCG.Clear();
  var d=new FNAFEMNNBKP{GNBJMIDPNMF="wall",JAPMDGNEFOE=c,CGNMGLNJLLF=true,EDGHNCJEOKF=new()};c.EDENKMNBOCG.Add(d);
  var row=new Il2CppSystem.Collections.Generic.List<GMLKPHPKKOK>();d.EDGHNCJEOKF.Add(row);
  // Captured Sangdang positions: serial socket indices are not ground tiles.
  var positions=new[]{new Vector3(-70,8.7f,206),new Vector3(156,8.7f,140),new Vector3(-156,8.7f,-140),new Vector3(-90,8.7f,-206)};
  for(int i=0;i<positions.Length;i++)row.Add(new(){CKACGEEMJAH=d,DEDODPGACMI=1,PIKAHOMBDJG=new[]{4,1,3,2}[i],PLFPDKHCMPL=i+1,EJFKFDKAGAI=positions[i]});
  var b=new HLPPHMOHLGP{GNBJMIDPNMF="JZ40009",DEDODPGACMI=BCOOOJIGDJK.Wall,NPELFPKLIKE=1,GPLBPOGEPLO=1,EILLIPCJFLD=500,JAMBOLFOCOB=20};
  OOAOLFDEOIM.NFDNLJELMEC.Clear();OOAOLFDEOIM.NFDNLJELMEC[b.GNBJMIDPNMF]=b;return(c,f,d,b);
 }
 static void Repair(DPEPLODJFLG c,GCABJCKPBLL f){foreach(var _ in (IEnumerable<bool>)Call("RepairWallRegistrations",c,f)){} }
 public static void Run(){
  var(c,f,d,b)=Setup();long cash=(long)c.AMPFPDCFKML.HEJGKKKAHMB+f.HEJGKKKAHMB;
  for(int i=0;i<4;i++)Check((bool)Call("BuildBest",c,f),"four real-coordinate wall sockets construct");
  Check(d.GroundWallCalls==0&&d.WallCalls==4,"wall construction never uses ground parcel registration");
  Check(cash-c.AMPFPDCFKML.HEJGKKKAHMB-f.HEJGKKKAHMB==2000,"normal native recipe charged once");
  foreach(var q in d.EDGHNCJEOKF[0]){
   var x=d.FHEGCDAKJMK.Single(t=>t.GNBJMIDPNMF==q.OMILGEBJBJK);
   Check((x.EJFKFDKAGAI-(q.EJFKFDKAGAI-c.KKFJGGKBJBD-d.EJFKFDKAGAI)).sqrMagnitude<.0001,"wall position includes height and city/district origins");
   Check(c.CMMOBJPCLMH.Contains(x)&&x.NPPGECGIAKF==q.PIKAHOMBDJG,"native wall work list and socket side both linked");
   Check(x.PNOHAKFCNCM==0&&x.HBEBOCNGAFE==20,"native construction duration retained, not instant-completed");
  }
  for(int side=1;side<=4;side++)c.DAEIKODOFGJ(5,side);
  Check(d.FHEGCDAKJMK.All(x=>x.PNOHAKFCNCM==5),"side-directed native work contract advances all four properly linked projects");
  Check(!(bool)Call("BuildBest",c,f),"all sockets occupied prevents repeated placement");
  var ids=d.FHEGCDAKJMK.Select(x=>x.GNBJMIDPNMF).ToArray();Repair(c,f);
  Check(ids.SequenceEqual(d.FHEGCDAKJMK.Select(x=>x.GNBJMIDPNMF)),"valid zero-percent projects are preserved");
  // A lying native registrar that adds a row but not the wall work is rejected.
  (c,f,d,b)=Setup();d.FailWallLink=true;cash=(long)c.AMPFPDCFKML.HEJGKKKAHMB+f.HEJGKKKAHMB;
  try{Call("BuildBest",c,f);}catch(TargetInvocationException){}
  Check(d.FHEGCDAKJMK.Count==0&&c.CMMOBJPCLMH.Count==0,"failed socket linking rolls back registered row");
  Check(cash==(long)c.AMPFPDCFKML.HEJGKKKAHMB+f.HEJGKKKAHMB,"failed wall registration refunds purchase");
  (c,f,d,b)=Setup();var bad=new BKBIKJFPJJC{GNBJMIDPNMF=24128,POOICJGIGFM=b,CKACGEEMJAH=d,EJFKFDKAGAI=new(30,0,10),PNOHAKFCNCM=0,HBEBOCNGAFE=20};d.FHEGCDAKJMK.Add(bad);
  var duplicate=new BKBIKJFPJJC{GNBJMIDPNMF=24229,POOICJGIGFM=b,CKACGEEMJAH=d,EJFKFDKAGAI=new(30,0,10),PNOHAKFCNCM=0,HBEBOCNGAFE=20};d.FHEGCDAKJMK.Add(duplicate);
  var completed=new BKBIKJFPJJC{GNBJMIDPNMF=21350,POOICJGIGFM=b,CKACGEEMJAH=d,EJFKFDKAGAI=new(30,0,10),PNOHAKFCNCM=20,HBEBOCNGAFE=20};d.FHEGCDAKJMK.Add(completed);
  var groundProgress=new BKBIKJFPJJC{GNBJMIDPNMF=25000,POOICJGIGFM=b,CKACGEEMJAH=d,EJFKFDKAGAI=new(50,0,10),PNOHAKFCNCM=3,HBEBOCNGAFE=20};d.FHEGCDAKJMK.Add(groundProgress);
  c.CMMOBJPCLMH.Add(bad);for(int side=1;side<=4;side++)c.DAEIKODOFGJ(5,side);
  Check(bad.PNOHAKFCNCM==0,"legacy row remains at zero despite being listed because wall side was never assigned");
  int local=c.AMPFPDCFKML.HEJGKKKAHMB;Repair(c,f);
  Check(!d.FHEGCDAKJMK.Contains(bad)&&!d.FHEGCDAKJMK.Contains(duplicate),"captured duplicate ground-grid zero-progress signature removed");
  Check(d.FHEGCDAKJMK.Contains(completed)&&d.FHEGCDAKJMK.Contains(groundProgress),"completed and progressing buildings preserved even at ground coordinates");
  Check(c.AMPFPDCFKML.HEJGKKKAHMB==local+1000,"two malformed starts refund exactly two original gold-only recipes");Repair(c,f);
  Check(c.AMPFPDCFKML.HEJGKKKAHMB==local+1000,"repeat repair cannot duplicate refund");
  Check((bool)Call("BuildBest",c,f),"normal wall construction resumes after malformed entries are removed");
  foreach(string protection in new[]{"private","material","points"}){
   (c,f,d,b)=Setup();if(protection=="private")b.FNDHJLOHABN=GHDPIEAINGP.Private;
   if(protection=="material")b.IIHHKPMBCDG="mod-ore";if(protection=="points")b.DMOLOMJCFJH=20;
   d.FHEGCDAKJMK.Add(new(){GNBJMIDPNMF=24128,POOICJGIGFM=b,CKACGEEMJAH=d,EJFKFDKAGAI=new(30,0,10),PNOHAKFCNCM=0,HBEBOCNGAFE=20});
   local=c.AMPFPDCFKML.HEJGKKKAHMB;Repair(c,f);
   Check(d.FHEGCDAKJMK.Count==1&&c.AMPFPDCFKML.HEJGKKKAHMB==local,"repair refuses unverified refund/ownership case: "+protection);
  }
  (c,f,d,b)=Setup();d.FHEGCDAKJMK.Add(new(){GNBJMIDPNMF=24128,POOICJGIGFM=b,CKACGEEMJAH=d,EJFKFDKAGAI=new(30,0,10),PNOHAKFCNCM=0,HBEBOCNGAFE=20});
  using(var repair=((IEnumerable<bool>)Call("RepairWallRegistrations",c,f)).GetEnumerator()){
   Check(repair.MoveNext()&&!repair.Current,"repair yields before mutation");c.AMPFPDCFKML.FCCCAEMCIEL="captured";while(repair.MoveNext()){}
  }Check(d.FHEGCDAKJMK.Count==1,"ownership change cancels pending repair");
  Console.WriteLine($"PASS Wall133 {checks} real-coordinate registration, native wall-list verification, rollback and legacy duplicate recovery checks; native execution mocked, not gameplay.");
 }
}
