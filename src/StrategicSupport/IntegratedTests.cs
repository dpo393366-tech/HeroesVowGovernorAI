using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
public static class IntegratedTests {
 static int count;static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,a);
 static void Check(bool b,string s){count++;if(!b)throw new Exception("Integrated: "+s);}
 static T Field<T>(Type t,string n)=>(T)t.GetField(n,BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
 static void Setup(Type t)=>t.GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
 static void Clear()=>Field<IDictionary>(typeof(StrategicSupport),"next").Clear();
 public static void Run(){
  Setup(typeof(MaintenanceTests));var c=Field<DPEPLODJFLG>(typeof(MaintenanceTests),"c");var f=Field<GCABJCKPBLL>(typeof(MaintenanceTests),"f");var d=Field<FNAFEMNNBKP>(typeof(MaintenanceTests),"d");
  var old=new HLPPHMOHLGP{GNBJMIDPNMF="base"};var up=new HLPPHMOHLGP{GNBJMIDPNMF="material-upgrade",MLPFGCCJPMJ="base",IIHHKPMBCDG="ore",KJLNBJFGJHO=3,GIIPKLLADOL=200,EILLIPCJFLD=3000};OOAOLFDEOIM.NFDNLJELMEC[old.GNBJMIDPNMF]=old;OOAOLFDEOIM.NFDNLJELMEC[up.GNBJMIDPNMF]=up;
  var x=new BKBIKJFPJJC{POOICJGIGFM=old,CKACGEEMJAH=d};d.FHEGCDAKJMK.Add(x);
  Check(!(bool)Call("CanUpgrade",c,f,x,up),"material upgrade requires real stock");
  var ore1=new BLMMJJOKCIG{GNBJMIDPNMF="ore",CCEPLGKOGKF=2};var ore2=new BLMMJJOKCIG{GNBJMIDPNMF="ore",CCEPLGKOGKF=2};f.NIJKHODDONC.Add(ore1);f.IEIDLMDKKDB.Add(ore2);
  Check((bool)Call("CanUpgrade",c,f,x,up),"stock across stacks permits native upgrade");
  int cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
  try{Call("SpendBuilding",c,f,up,(Action)(()=>throw new Exception("before mutation")),(Func<bool>)(()=>false));}catch(TargetInvocationException){}
  Check(ore1.CCEPLGKOGKF==2&&ore2.CCEPLGKOGKF==2&&f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB==cash,"failed purchase restores material stacks and money");
  Check((bool)Call("SpendBuilding",c,f,up,(Action)(()=>x.IIKDACALCJI(up.GNBJMIDPNMF,false)),(Func<bool>)(()=>x.POOICJGIGFM==up)),"native material upgrade registers");
  Check(!f.NIJKHODDONC.Contains(ore1)&&ore2.CCEPLGKOGKF==1&&cash-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==3000&&x.FGJGKGCCBOE(),"exact material/cash cost, zero stack removed, no free completion");
  Setup(typeof(MaintenanceTests));c=Field<DPEPLODJFLG>(typeof(MaintenanceTests),"c");f=Field<GCABJCKPBLL>(typeof(MaintenanceTests),"f");d=Field<FNAFEMNNBKP>(typeof(MaintenanceTests),"d");
  var repair=new HLPPHMOHLGP{GNBJMIDPNMF="repair"};x=new(){POOICJGIGFM=repair,CKACGEEMJAH=d,LKIDHIAAKLF=1};d.FHEGCDAKJMK.Add(x);cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
  using(var it=((IEnumerable<bool>)Call("MaintenanceSteps",c,f)).GetEnumerator()){Check(it.MoveNext()&&!it.Current&&x.LKIDHIAAKLF==1,"maintenance yields before native mutation");c.AMPFPDCFKML.FCCCAEMCIEL="captured";while(it.MoveNext()){} }
  Check(x.LKIDHIAAKLF==1&&cash==f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB,"ownership change while yielding cannot spend old owner's funds");
  Setup(typeof(CityIntegrationTests));c=Field<DPEPLODJFLG>(typeof(CityIntegrationTests),"c");f=Field<GCABJCKPBLL>(typeof(CityIntegrationTests),"f");d=Field<FNAFEMNNBKP>(typeof(CityIntegrationTests),"d");
  var goal=new HLPPHMOHLGP{GNBJMIDPNMF="future-relief",TechAllowed=false,DEDODPGACMI=BCOOOJIGDJK.Civil,GIIPKLLADOL=0};OOAOLFDEOIM.NFDNLJELMEC[goal.GNBJMIDPNMF]=goal;c.PBEIPCKOKGL.Add(new(){EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.BuildingNum,KAHEPPKCPJB=goal.GNBJMIDPNMF,IBGKPCKJFOG=1}}});
  var sites=Call("FutureGoalSites",c,f,Call("ReadGoals",c),false);Check(!(bool)Call("ConsumesFutureSite",d.APOMOHHDBMM[0],new HLPPHMOHLGP{GNBJMIDPNMF="market"},sites),"locked future goal does not permanently leave usable land empty");
  Check(!(bool)Call("ConsumesFutureSite",d.APOMOHHDBMM[0],goal,sites),"goal itself can use its reservation");
  Setup(typeof(OffensiveTests));c=Field<DPEPLODJFLG>(typeof(OffensiveTests),"c");f=Field<GCABJCKPBLL>(typeof(OffensiveTests),"f");var target=Field<DPEPLODJFLG>(typeof(OffensiveTests),"target");
  target.AMPFPDCFKML.FCCCAEMCIEL="";f.HEJGKKKAHMB=50000;foreach(var step in (IEnumerable<string>)Call("OffensiveSteps",c,f,"gov")){}
  Check(c.Last!=null&&!c.Last.Dismissed,"50k treasury can mobilize a cheap safe neutral occupation");
  Check(c.Last.GetSoldierNum(false)<=18000,"safe interior retains at least 10 percent soldiers");
  Field<IDictionary>(typeof(StrategicSupport),"attackOrders").Clear();f.FCMJCOGCDFK["gov"].HJDLBLHKFGL=ALLNEMONIFJ.StopWar;
  Check(!(bool)Call("GuardAttackStart",c.Last)&&c.Last.Dismissed,"untracked vanilla or loaded-save army respects StopWar");
  Setup(typeof(OffensiveTests));c=Field<DPEPLODJFLG>(typeof(OffensiveTests),"c");f=Field<GCABJCKPBLL>(typeof(OffensiveTests),"f");foreach(var step in (IEnumerable<string>)Call("OffensiveSteps",c,f,"gov")){}Field<IDictionary>(typeof(StrategicSupport),"attackOrders").Clear();c.Last.m_responseToPlayer=true;f.FCMJCOGCDFK["gov"].HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Check((bool)Call("GuardAttackStart",c.Last),"explicit player response remains under player control");
  Setup(typeof(OfficerBalanceTests));var make=typeof(OfficerBalanceTests).GetMethod("City",BindingFlags.NonPublic|BindingFlags.Static);var a=(DPEPLODJFLG)make.Invoke(null,new object[]{"exchange-a",8,90d});var b=(DPEPLODJFLG)make.Invoke(null,new object[]{"exchange-b",8,20d});
  Check((bool)Call("TryOfficerExchange",a),"equal counts allow paired native exchange");
  Check(a.Last.m_targetCity==b.GNBJMIDPNMF&&b.Last.m_targetCity==a.GNBJMIDPNMF&&a.Roster.Count==8&&b.Roster.Count==8,"both armies target reciprocal cities without teleporting rosters");
  Setup(typeof(OfficerBalanceTests));a=(DPEPLODJFLG)make.Invoke(null,new object[]{"exchange-a",8,90d});b=(DPEPLODJFLG)make.Invoke(null,new object[]{"exchange-b",8,20d});b.ThrowGeneration=true;
  try{Call("TryOfficerExchange",a);}catch(TargetInvocationException){}Check(a.Last!=null&&a.Last.Dismissed&&a.Roster.Count==8&&b.Roster.Count==8,"second native generation failure cancels first exchange army");
  var high=Enumerable.Range(0,8).Select(i=>new OfficerBalancePolicy.Officer("h"+i,90d,90d)).ToList();var low=Enumerable.Range(0,8).Select(i=>new OfficerBalancePolicy.Officer("l"+i,20d,20d)).ToList();
  for(int i=0;i<4;i++){var h=high.First(v=>v.Ability[0]==90);var l=low.First(v=>v.Ability[0]==20);Check(OfficerBalancePolicy.ExchangeGain(high,low,h,l)>0,"successive equal-count swaps improve means");high.Remove(h);low.Remove(l);high.Add(l);low.Add(h);}
  Check(high.Average(v=>v.Ability[0])==55&&low.Average(v=>v.Ability[0])==55,"four paired exchanges equalize 90/20 means without changing counts");
  var future=Enumerable.Range(0,6).Select(i=>new DevelopmentPolicy.Action{Id="p"+i,Key="p"+i,District="block",Cost=100,Priority=1,Limit=1,BaseValue=100,Money=100,MoneyBonus=.1,Tiles=new[]{(long)i}}).ToList();
  List<int> planned=null;int slices=0;foreach(var step in DevelopmentPolicy.PlanSteps(future,new(),1000,1000,1000,result=>planned=result))slices++;
  Check(planned.Count==6&&slices>1,"six-building synergy planned across multiple bounded slices");
  Check(planned.SequenceEqual(DevelopmentPolicy.Plan(future,new(),1000,1000,1000)),"incremental plan matches synchronous reference for same inputs");
  Setup(typeof(PlanningTests));c=Field<DPEPLODJFLG>(typeof(PlanningTests),"c");var heroes=new List<COAEICEFHJA>();for(int i=0;i<20;i++)heroes.Add(new(){GNBJMIDPNMF="specialist"+i,AMPFPDCFKML=new(){GDOGLAMADHM=c.GNBJMIDPNMF,FCCCAEMCIEL="F"}});heroes[0].Ability[8]=100;heroes[0].Ability[9]=100;heroes[1].Ability[0]=200;heroes[1].Ability[1]=200;c.Roster=heroes;
  var keep=(HashSet<string>)Call("ProtectedCivilOfficers",c);Check(keep.Contains("specialist0")&&keep.Contains("specialist1"),"research retains actual command and civil specialists, not arbitrary remaining names");
  Setup(typeof(CityIntegrationTests));c=Field<DPEPLODJFLG>(typeof(CityIntegrationTests),"c");d=Field<FNAFEMNNBKP>(typeof(CityIntegrationTests),"d");var plot=d.APOMOHHDBMM[0];var footprint=(long[])Call("Footprint",plot);Check((bool)Call("CurrentPlot",c,d,plot,footprint),"original vacant parcel accepted");plot.EDGHNCJEOKF[0].OMILGEBJBJK=99;Check(!(bool)Call("CurrentPlot",c,d,plot,footprint),"another building occupying planned site prevents overwrite");
  Setup(typeof(OffensiveTests));c=Field<DPEPLODJFLG>(typeof(OffensiveTests),"c");f=Field<GCABJCKPBLL>(typeof(OffensiveTests),"f");foreach(var step in (IEnumerable<string>)Call("OffensiveSteps",c,f,"gov")){}foreach(var hero in c.Roster.Where(h=>!c.Last.m_listHero.Contains(h)))hero.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.Technology;Check(!(bool)Call("GuardAttackStart",c.Last)&&c.Last.Dismissed,"research workers cannot masquerade as idle home commanders");
  Console.WriteLine($"PASS {count} integrated regressions; native calls mocked, no gameplay/FPS claim");
 }
}
