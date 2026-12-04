using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
public static class Revision74Tests {
 static int checks;const BindingFlags Flags=BindingFlags.Static|BindingFlags.NonPublic;
 static object Call(string n,params object[] args)=>typeof(StrategicSupport).GetMethod(n,Flags).Invoke(null,args);
 static void Setup(Type type)=>type.GetMethod("Setup",Flags).Invoke(null,null);
 static T Get<T>(Type type,string n)=>(T)type.GetField(n,Flags).GetValue(null);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("R74: "+why);}
 public static void Run(){
  Setup(typeof(StatecraftTests));var c=Get<DPEPLODJFLG>(typeof(StatecraftTests),"c");var f=Get<GCABJCKPBLL>(typeof(StatecraftTests),"f");
  var enemy=new DPEPLODJFLG{GNBJMIDPNMF="border",AMPFPDCFKML=new(){FCCCAEMCIEL="enemy"}};c.PPDFGFECLKN.Add(enemy);f.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};
  c.Security=c.Popular=100;COAEICEFHJA.MilitaryWorking=false;Call("AssignDomestic",c,f);
  Check(c.Roster.Count(x=>x.HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.Military)==1,"native accepted military task is counted even without working flag");
  var soldier=c.Roster.First(x=>x.HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.Military);
  Check(!(bool)Call("SafeStateOfficer",c,soldier)&&!(bool)Call("CivilResearchCandidate",c,soldier),"non-working assigned defender cannot be stolen for missions/research");
  Call("AssignDomestic",c,f);Check(c.Roster.Count(x=>x.HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.Military)==1,"next cycle does not assign another phantom vacancy");
  Check(c.Roster.Any(x=>x.HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.Manage),"military acceptance leaves room for management");
  soldier.HGJDKKPPEKO.DEDODPGACMI=DOAHFMMBMJC.Explore;COAEICEFHJA.RejectMilitary=true;
  int managed=c.Roster.Count(x=>x.HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.Manage);Call("AssignDomestic",c,f);
  Check(c.Roster.Count(x=>x.HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.Manage)>managed,"real rejected duty falls through to another useful duty");
  COAEICEFHJA.RejectMilitary=false;COAEICEFHJA.MilitaryWorking=true;
  Setup(typeof(StatecraftTests));c=Get<DPEPLODJFLG>(typeof(StatecraftTests),"c");f=Get<GCABJCKPBLL>(typeof(StatecraftTests),"f");f.LOJDPCMEOKM=5000;f.Production=1000;
  for(int i=0;i<6;i++)f.Strategies.Add(new(){GNBJMIDPNMF="burst"+i,ALHLHDEFDIM=i+20,JEHKKIHCNPA=0,AEMHJOAKNNJ=10,ONDLDJDFKLE=10,KJIEAGGCDEN=new(){new(){DEDODPGACMI=(JEMJDOIFIDC)12,LCLIOIIPGBA=20}}});
  ((IDictionary)Get<object>(typeof(StrategicSupport),"next")).Clear();int yields=0;foreach(var stage in (IEnumerable<string>)Call("FactionStatecraftSteps",f))yields++;
  Check(f.HKGEOLGAFPF.Count==6&&f.LOJDPCMEOKM==4940,"all six affordable distinct strategies with exact cost");Check(yields>=8,"strategy burst yields before and after each transaction");
  foreach(var stage in (IEnumerable<string>)Call("FactionStatecraftSteps",f)){}Check(f.HKGEOLGAFPF.Count==6,"burst never repeats already active strategies");
  var needs=new StatecraftPolicy.Needs{Front=true,Troops=10,Security=1};var mixed=new BFDKMDIGFBB{KJIEAGGCDEN=new(){new(){DEDODPGACMI=(JEMJDOIFIDC)5,LCLIOIIPGBA=20},new(){DEDODPGACMI=(JEMJDOIFIDC)11,LCLIOIIPGBA=-5}}};
  object[] args={mixed,needs,null};Check((double)Call("ScoreStrategy",args)>0,"small research penalty can be outweighed by urgent training");
  mixed.KJIEAGGCDEN.Add(new(){DEDODPGACMI=(JEMJDOIFIDC)999,LCLIOIIPGBA=-1});args=new object[]{mixed,needs,null};Check((double)Call("ScoreStrategy",args)==0,"unknown effects never guessed");
  Setup(typeof(CityIntegrationTests));c=Get<DPEPLODJFLG>(typeof(CityIntegrationTests),"c");f=Get<GCABJCKPBLL>(typeof(CityIntegrationTests),"f");var d=Get<FNAFEMNNBKP>(typeof(CityIntegrationTests),"d");
  OOAOLFDEOIM.NFDNLJELMEC["market"]=new(){GNBJMIDPNMF="market"};
  var stale=d.APOMOHHDBMM[0];stale.EDGHNCJEOKF[0].OMILGEBJBJK=42;
  d.APOMOHHDBMM.Add(new(){CKACGEEMJAH=d});Check((bool)Call("BuildBest",c,f),"occupied native-compatible parcel cannot starve alternative free plot");Check(stale.EDGHNCJEOKF[0].OMILGEBJBJK==42,"never overwrite existing tile occupant");
  var shortPlot=new KCAOHCMKIMB{CKACGEEMJAH=d,INDGOCKMIOA=1,IELKFKHMMAH=1,EDGHNCJEOKF=new GMLKPHPKKOK[]{new(),new(){OMILGEBJBJK=99},null,null}};
  var footprint=(long[])Call("Footprint",shortPlot);Check(footprint.Length==1&&(bool)Call("CurrentPlot",c,d,shortPlot,footprint),"live pooled 1x1 array ignores occupied/null unused slots");
  shortPlot.IELKFKHMMAH=2;shortPlot.EDGHNCJEOKF[1]=new();footprint=(long[])Call("Footprint",shortPlot);Check(footprint.Length==2&&(bool)Call("CurrentPlot",c,d,shortPlot,footprint),"live pooled 1x2 array ignores trailing nulls");
  shortPlot.EDGHNCJEOKF[1].OMILGEBJBJK=3;Check(!(bool)Call("CurrentPlot",c,d,shortPlot,footprint),"occupied active slot still blocks placement");
  var b=new HLPPHMOHLGP{GNBJMIDPNMF="required-base"};var up=new HLPPHMOHLGP{GNBJMIDPNMF="upgrade",MLPFGCCJPMJ=b.GNBJMIDPNMF,GIIPKLLADOL=200};OOAOLFDEOIM.NFDNLJELMEC[b.GNBJMIDPNMF]=b;
  var building=new BKBIKJFPJJC{POOICJGIGFM=b,CKACGEEMJAH=d};d.FHEGCDAKJMK.Add(building);c.PBEIPCKOKGL.Add(new(){EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.BuildingNum,KAHEPPKCPJB=b.GNBJMIDPNMF,IBGKPCKJFOG=1}}});
  Check((bool)Call("CanUpgrade",c,f,building,up),"native direct upgrade preserves base goal after completion");
  d.FHEGCDAKJMK.Add(new(){POOICJGIGFM=b,CKACGEEMJAH=d});Check((bool)Call("CanUpgrade",c,f,building,up),"surplus base building still upgrades");
  int threshold=(int)Call("MobilizationCost",c);Check(threshold>=3000&&threshold<30000,"cheap mobilization independent of 30k research floor");
  Check(OffensivePolicy.Readiness(8,6,2,10000,threshold,0)==null,"new-game treasury permits otherwise-safe attack");
  Check(OffensivePolicy.Readiness(8,6,2,2999,threshold,0)=="treasury","genuine low funds still blocked");
  Setup(typeof(OffensiveTests));c=Get<DPEPLODJFLG>(typeof(OffensiveTests),"c");f=Get<GCABJCKPBLL>(typeof(OffensiveTests),"f");f.HEJGKKKAHMB=10000;
  foreach(var phase in (IEnumerable<string>)Call("OffensiveSteps",c,f,"gov")){}Check(c.Last!=null&&!c.Last.Dismissed,"10k NPC treasury can create actual mocked hostile expedition after all guards");
  Setup(typeof(StatecraftTests));f=Get<GCABJCKPBLL>(typeof(StatecraftTests),"f");
  OOAOLFDEOIM.LDFIPOMBFEI=new(){new(),new()};
  using(var titles=((IEnumerable<string>)Call("TitleSteps",f)).GetEnumerator()){
   Check(titles.MoveNext()&&OOAOLFDEOIM.DBFAOPOHEEP.Values.All(h=>h.AMPFPDCFKML.AOPKMMLKGKP<0),"title scan yields before assigning across registry");
   FDJBDOAONLG.FNILOFPFKJE.Remove(f.GOFNAOOIJBI);while(titles.MoveNext()){}
   Check(OOAOLFDEOIM.DBFAOPOHEEP.Values.All(h=>h.AMPFPDCFKML.AOPKMMLKGKP<0),"faction removal while yielding prevents stale title changes");
  }
  Console.WriteLine($"PASS {checks} R74 diagnosis regressions; native calls stubbed, not live gameplay");
 }
}
