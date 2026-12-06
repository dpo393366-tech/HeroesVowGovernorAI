using System;using System.Collections;using System.Collections.Generic;using System.Linq;using System.Reflection;
using BepInEx.Configuration;using UnityEngine;
public static class Perf169Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int checks;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static T Field<T>(string n)=>(T)typeof(StrategicSupport).GetField(n,F).GetValue(null);
 static T Data<T>(object o,string n)=>(T)o.GetType().GetField(n).GetValue(o);
 static void Set(string n,object v)=>typeof(StrategicSupport).GetField(n,F).SetValue(null,v);
 static void Check(bool v,string n){checks++;if(!v)throw new Exception("Perf169: "+n);}
 static void Setup(Type fixture)=>fixture.GetMethod("Setup",F).Invoke(null,null);
 static T Fix<T>(Type fixture,string n)=>(T)fixture.GetField(n,F).GetValue(null);
 static object Begin(DPEPLODJFLG c){object[] a={c,null};Call("BeginRecruitRead",a);return a[1];}
 static void Recruitment(){
  Setup(typeof(StrategicSafetyTests));var c=Fix<DPEPLODJFLG>(typeof(StrategicSafetyTests),"c");var f=Fix<GCABJCKPBLL>(typeof(StrategicSafetyTests),"f");
  var normal=new PKFFMIMDFAH{GNBJMIDPNMF="basic",IMHLPCCPBIP=2};var elite=new PKFFMIMDFAH{GNBJMIDPNMF="elite",IMHLPCCPBIP=2,APKKCGCMNKH=3};
  c.Recruitable.Add(normal);object state=Begin(c);var scope=Field<object>("recruitRead");Check(scope!=null,"native selection gets scoped read snapshot");
  var native=new Il2CppSystem.Collections.Generic.List<PKFFMIMDFAH>{normal,elite};Call("CaptureRecruitCandidates",c,true,native);native.Clear();
  object[] choose={c,normal};Call("ChooseRecruitQuality",choose);Check(ReferenceEquals(choose[1],elite),"native mutation of candidate list cannot erase eligible quality upgrade");
  object[] cap={f,normal,0,null};Check((bool)Call("ReuseRecruitLimit",cap),"first cap computed natively");Call("RememberRecruitLimit",f,normal,4);
  var cities=new Il2CppSystem.Collections.Generic.List<DPEPLODJFLG>{c};Call("RememberRecruitCities",f,cities);object[] cityArgs={f,null};Check(!(bool)Call("ReuseRecruitCities",cityArgs)&&ReferenceEquals(cityArgs[1],cities),"cap loop reuses exact faction city enumeration");
  var officers=new Il2CppSystem.Collections.Generic.List<COAEICEFHJA>{new()};Call("RememberRecruitOfficers",c,2,true,false,true,false,true,false,officers);
  object[] roster={c,2,true,false,true,false,true,false,null};Check(!(bool)Call("ReuseRecruitOfficers",roster)&&ReferenceEquals(roster[8],officers),"identical eligibility arguments reuse cap-only roster");
  roster[2]=false;Check((bool)Call("ReuseRecruitOfficers",roster),"different eligibility flag cannot reuse roster");
  Call("EndRecruitLimit",cap[3]);cityArgs[1]=null;Check((bool)Call("ReuseRecruitCities",cityArgs),"staffing outside cap read retains native enumeration");
  cap=new object[]{f,normal,0,null};Check(!(bool)Call("ReuseRecruitLimit",cap)&&(int)cap[2]==4,"same selection cap reused");Call("EndRecruitLimit",cap[3]);
  object outer=Begin(c);Check(ReferenceEquals(outer,scope)&&!ReferenceEquals(Field<object>("recruitRead"),scope),"nested native selection isolated");Call("EndRecruitRead",outer);Check(ReferenceEquals(Field<object>("recruitRead"),scope),"nested finalizer restores outer scope");
  Call("EndRecruitRead",state);Check(Field<object>("recruitRead")==null&&Field<int>("recruitLimitDepth")==0,"normal or exceptional finalizer removes scope");
  state=Begin(c);cap=new object[]{f,normal,0,null};Check((bool)Call("ReuseRecruitLimit",cap),"later selection recomputes cap after army or ownership changes");Call("EndRecruitLimit",cap[3]);
  choose=new object[]{c,normal};Call("ChooseRecruitQuality",choose);Check(ReferenceEquals(choose[1],normal),"later selection cannot see previous eligible elite");Call("EndRecruitRead",state);
  Field<ConfigEntry<bool>>("preferVeterans").Value=false;state=Begin(c);Check(Field<object>("recruitRead")==null,"disabled selection feature does not override native reads");Call("EndRecruitRead",state);Field<ConfigEntry<bool>>("preferVeterans").Value=true;
 }
 static void Goals(){
  var c=new DPEPLODJFLG();c.PBEIPCKOKGL.Add(new(){Complete=true,EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.CityMoneyIncome,IBGKPCKJFOG=100}}});
  Call("ReadGoals",c);Check(c.MetricReads169.Sum()==0,"completed goals perform zero extra native metric scans");
  c.PBEIPCKOKGL[0].Complete=false;c.PBEIPCKOKGL[0].EIMKHBHMAAJ.Add(new(){DEDODPGACMI=NBEOAEMKHIF.CityMoneyIncome,IBGKPCKJFOG=200});
  var plan=Call("ReadGoals",c);Check(c.MetricReads169.Sum()==1&&c.MetricReads169[2]==1,"same metric across conditions evaluated once, unrelated metrics skipped");
  var needs=Data<Dictionary<string,DevelopmentPolicy.Need>>(plan,"Needs");Check(needs["money"].Missing==200,"largest missing goal unchanged");
  c.MoneyIncome=150;plan=Call("ReadGoals",c);Check(Data<Dictionary<string,DevelopmentPolicy.Need>>(plan,"Needs")["money"].Missing==50&&c.MetricReads169[2]==2,"next decision reads new output without stale cache");
 }
 static IEnumerator<string> Work(Action run){run();yield return "test";}
 static void Supply(){
  Setup(typeof(SupplyTests));var c=Fix<DPEPLODJFLG>(typeof(SupplyTests),"city");var w=Fix<BKEDHFGELMK>(typeof(SupplyTests),"war");var army=Fix<Wo_DeployTeamCtrl>(typeof(SupplyTests),"army");
  var far=new DPEPLODJFLG{GNBJMIDPNMF="far",BKBGONADDJA=new(-180)};far.AMPFPDCFKML.FCCCAEMCIEL="F";far.AMPFPDCFKML.CJOMACINGIP=100000;AKPDLMELHJO.GLCKKGJNMFO[far.GNBJMIDPNMF]=far;
  Check((double)Call("SupplyRank",c,w,"F")==20&&(double)Call("SupplyRank",far,w,"F")==110,"known near and distant route ETAs");
  string key=(string)Call("SupplyQuoteKey",c,w,"F");var quotes=Field<IDictionary>("supplyQuotes");var old=quotes[key];old.GetType().GetField("Until").SetValue(old,Environment.TickCount64-1);
  Set("schedulerOnline",true);try{
   Check((double)Call("SupplyRank",c,w,"F")==20,"expired near quote remains advisory while refresh waits");
   Call("SupplyTick",w,0d,true);var state=Field<IDictionary>("foodBattles")[w.Pointer];var orders=Data<IList>(state,"Orders");Check(orders.Count==1&&Data<string>(orders[0],"CityId")==c.GNBJMIDPNMF,"queued refresh cannot force 110s distant supply instead of 20s nearby route");
   army.Food=0;Call("SupplyTick",w,5d,true);Check(army.Food==0&&orders.Count>=1&&Data<Wo_TransportTeamCtrl>(orders[0],"Convoy").GetPosition().x==0,"empty army never teleports reserved food or restarts original ETA; changed consumption may add a reservation");SupplyTests.Travel(w,10);Call("SupplyTick",w,24d,true);Check(army.Food>0&&army.Food+c.AMPFPDCFKML.CJOMACINGIP+SupplyTests.Cargo()==100000,"fresh path commit preserves exact debit-credit conservation with supplemental orders");
   c.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check(double.IsPositiveInfinity((double)Call("SupplyRank",c,w,"F")),"captured source rejected despite cached route");
  }finally{Set("schedulerOnline",false);Field<WorkQueue>("work").Clear();}
  Setup(typeof(SupplyTests));c=Fix<DPEPLODJFLG>(typeof(SupplyTests),"city");w=Fix<BKEDHFGELMK>(typeof(SupplyTests),"war");Call("RememberSupplyRoute",c,w,"F",double.PositiveInfinity);Check(double.IsPositiveInfinity((double)Call("SupplyRank",c,w,"F")),"rejected fresh route cannot recycle stale positive quote");
  quotes=Field<IDictionary>("supplyQuotes");quotes.Clear();var qt=typeof(StrategicSupport).GetNestedType("SupplyQuote",BindingFlags.NonPublic);
  for(int i=0;i<1025;i++){var q=Activator.CreateInstance(qt);qt.GetField("Until").SetValue(q,(long)i);Call("StoreSupplyQuote","q"+i,q);}
  Check(quotes.Count==1024&&!quotes.Contains("q0")&&quotes.Contains("q1")&&quotes.Contains("q1024"),"cache capacity evicts only oldest quote without flushing other fronts");
  var queue=new WorkQueue();bool supplied=false;int ordinary=0;for(int i=0;i<600;i++)queue.Add("city:test"+i,()=>Work(()=>ordinary++));queue.Add("supply-route:critical",()=>Work(()=>supplied=true));queue.Pump(1000,4,null,e=>throw e);
  Check(supplied&&ordinary>0,"supply route gets priority amid 600 jobs while city work keeps progressing");
 }
 static void FoodAudit(){
  Setup(typeof(SupplyTests));var army=Fix<Wo_DeployTeamCtrl>(typeof(SupplyTests),"army");
  Field<Dictionary<string,long>>("next")["supply-food-ledger:"+army.m_id]=Environment.TickCount64+60000;
  object[] a={army,null};Call("BeforeFoodDay",a);Call("ObserveNativeDailyFood",army,20);army.Food-=20;Call("AfterFoodDay",army,a[1]);
  var ledger=Field<IDictionary>("foodLedger")[army.Pointer];Check(Data<long>(ledger,"DailySpent")==20&&army.Food==180,"food audit observes native consumption without altering food");
  army.Food-=70;a=new object[]{army,null};Call("BeforeFoodDay",a);Call("ObserveNativeDailyFood",army,20);army.Food-=20;Call("AfterFoodDay",army,a[1]);
  Check(Data<long>(ledger,"BetweenDaysDelta")==-70&&Data<long>(ledger,"DailySpent")==40,"external food loss distinguished from daily consumption, not labelled strategy without evidence");
  a=new object[]{army,null};Call("BeforeFoodDay",a);Call("AfterFoodDay",army,a[1]);Check(Field<object>("foodDayAudit")==null&&army.Food==90,"native failure cleanup preserves food and clears audit scope");
 }
 public static void Run(){Recruitment();Goals();Supply();FoodAudit();Console.WriteLine($"PASS {checks} r169 scoped recruitment, lazy goals, priority supply and conservation checks (fixtures, not gameplay)");}
}
