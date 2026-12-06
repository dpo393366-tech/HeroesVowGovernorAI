using System;using System.Collections;using System.Collections.Generic;using System.Linq;using System.Reflection;
public static class CityPlanning128Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int checks;
 static object Call(string name,params object[] a)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,a);
 static T Field<T>(Type type,string name)=>(T)type.GetField(name,F).GetValue(null);
 static void Check(bool b,string why){checks++;if(!b)throw new Exception("CityPlanning128: "+why);}
 static (DPEPLODJFLG,GCABJCKPBLL,FNAFEMNNBKP) Setup(){
  typeof(CityIntegrationTests).GetMethod("Setup",F).Invoke(null,null);Call("ResetWork");
  var c=Field<DPEPLODJFLG>(typeof(CityIntegrationTests),"c");var f=Field<GCABJCKPBLL>(typeof(CityIntegrationTests),"f");var d=c.EDENKMNBOCG[0];
  d.APOMOHHDBMM.Clear();for(int i=0;i<4;i++)d.APOMOHHDBMM.Add(new(){CKACGEEMJAH=d});
  OOAOLFDEOIM.NFDNLJELMEC.Clear();OOAOLFDEOIM.NFDNLJELMEC["market"]=new(){GNBJMIDPNMF="market",GIIPKLLADOL=100,EILLIPCJFLD=600};return(c,f,d);
 }
 static void Plan(DPEPLODJFLG c,GCABJCKPBLL f){foreach(var _ in (IEnumerable<bool>)Call("BuildScanSteps",c,f,true)){} }
 static int Execute(DPEPLODJFLG c,GCABJCKPBLL f,out bool refresh){object[] a={c,f,false};int result=(int)Call("ExecuteSavedLayout",a);refresh=(bool)a[2];return result;}
 static void Drain(IEnumerator<string> steps){using(steps)while(steps.MoveNext()){} }
 static IEnumerator<string> Busy(Action hit){while(true){hit();yield return "busy";}}
 static void Check182(){
  var (city,owner,district)=Setup();Plan(city,owner);
  Check(Execute(city,owner,out _)==1,"first saved purchase");
  var market=OOAOLFDEOIM.NFDNLJELMEC["market"];market.TechAllowed=false;
  Check(Execute(city,owner,out bool refresh)==0&&refresh&&district.FHEGCDAKJMK.Count==1,"catalog change after one payment invalidates the next");
  var tech=OOAOLFDEOIM.HJMOGPOMJDN;var old=tech.ToArray();tech.Clear();
  try{
   tech["21"]=new(){GJDCMMGEPDI=new(){"base","link"}};tech["link"]=new(){GJDCMMGEPDI=new(){"base","21"}};
   owner.ICIPFONAGCC["21"]=new(){LEKEIDCCIDP="21"};
   var needs=Activator.CreateInstance(typeof(StrategicSupport).GetNestedType("ResearchNeeds",BindingFlags.NonPublic),true);
   var scores=(Dictionary<string,double>)Call("PrerequisiteScores",needs,owner);
   Check(Math.Abs(scores["base"]-255)<.001&&!scores.ContainsKey("21"),"cycle-safe shortest prerequisite discount");
   owner.ICIPFONAGCC["21"].BOHHODIGJPA=10000;
   Check(((Dictionary<string,double>)Call("PrerequisiteScores",needs,owner)).Count==0,"finished descendant contributes nothing");
  }finally{tech.Clear();foreach(var kv in old)tech[kv.Key]=kv.Value;}
  Console.WriteLine("PASS r182 paid layout invalidation and shared research prerequisite scores");
 }
 public static void Run(){
  Check182();
  var (c,f,d)=Setup();long cash=(long)c.AMPFPDCFKML.HEJGKKKAHMB+f.HEJGKKKAHMB;Plan(c,f);
  Check(d.FHEGCDAKJMK.Count==0&&cash==(long)c.AMPFPDCFKML.HEJGKKKAHMB+f.HEJGKKKAHMB,"background planning cannot buy or reserve funds");
  Check(Execute(c,f,out bool refresh)==1&&!refresh&&d.FHEGCDAKJMK.Count==1,"cached plan buys without another layout scan");
  d.FHEGCDAKJMK[0].PNOHAKFCNCM=100;
  Check(Execute(c,f,out refresh)==1&&!refresh&&d.FHEGCDAKJMK.Count==2,"completion keeps remaining geometry and does not replan whole city");
  Check(cash-(long)c.AMPFPDCFKML.HEJGKKKAHMB-f.HEJGKKKAHMB==1200,"two cached purchases pay exactly twice");
  (c,f,d)=Setup();Plan(c,f);c.AMPFPDCFKML.HEJGKKKAHMB=0;f.HEJGKKKAHMB=0;
  Check(Execute(c,f,out refresh)==2&&!refresh&&d.FHEGCDAKJMK.Count==0,"cash shortage retains existing plan without requesting layout work");
  c.AMPFPDCFKML.HEJGKKKAHMB=100000;
  Check(Execute(c,f,out refresh)==1&&!refresh,"cash increase resumes same plan immediately");
  (c,f,d)=Setup();Plan(c,f);c.Scale++;
  Check(Execute(c,f,out refresh)==0&&refresh&&d.FHEGCDAKJMK.Count==0,"expansion requests new plan before stale purchase");
  (c,f,d)=Setup();Plan(c,f);OOAOLFDEOIM.NFDNLJELMEC["market"].TechAllowed=false;
  Check(Execute(c,f,out refresh)==0&&refresh,"research/catalogue change invalidates cached execution");
  (c,f,d)=Setup();Plan(c,f);c.AMPFPDCFKML.LDLIJCDHLGO="other";
  Check(Execute(c,f,out refresh)==0&&refresh,"governor handover never consumes previous command");
  (c,f,d)=Setup();Plan(c,f);foreach(var plot in d.APOMOHHDBMM)foreach(var tile in plot.EDGHNCJEOKF)tile.OMILGEBJBJK=9999;
  Check(Execute(c,f,out refresh)==0&&refresh&&d.FHEGCDAKJMK.Count==0,"occupied parcels rejected even if no registered building was added");
  (c,f,d)=Setup();d.APOMOHHDBMM.Clear();
  var definition=OOAOLFDEOIM.NFDNLJELMEC["market"];
  var emptyScan=((IEnumerable<bool>)Call("BuildScanSteps",c,f,true)).GetEnumerator();
  while(true){definition.CatalogueReads181=0;if(!emptyScan.MoveNext())break;}
  emptyScan.Dispose();
  Check(definition.CatalogueReads181<=2,"empty completion needs at most one catalogue revision plus the definition check");
  Console.WriteLine($"PASS r181 empty layout completion catalogue reads={definition.CatalogueReads181}");
  Check(Execute(c,f,out refresh)==2&&!refresh,"no-vacancy result retained instead of scanning every day");
  d.APOMOHHDBMM.Add(new(){CKACGEEMJAH=d});Check(Execute(c,f,out refresh)==0&&refresh,"new vacant plot wakes cached empty plan");
  (c,f,d)=Setup();for(int i=0;i<6;i++)d.APOMOHHDBMM.Add(new(){CKACGEEMJAH=d});Plan(c,f);
  string governor=c.AMPFPDCFKML.LDLIJCDHLGO;Call("OpenConstructionVisit",c,f,governor);
  Drain((IEnumerator<string>)Call("CityConstructionWork",c,f,governor));
  Check(d.FHEGCDAKJMK.Count==8,"one city visit starts at most eight cached buildings");
  Call("OpenConstructionVisit",c,f,governor);Drain((IEnumerator<string>)Call("CityConstructionWork",c,f,governor));
  Check(d.FHEGCDAKJMK.Count==8,"background callbacks or duplicate same-day admissions cannot refill construction allowance");
  FDJBDOAONLG.PLOCBFJAEHB+=3;Call("OpenConstructionVisit",c,f,governor);Drain((IEnumerator<string>)Call("CityConstructionWork",c,f,governor));
  Check(d.FHEGCDAKJMK.Count==10,"next NPC management period resumes remaining planned buildings");
  // Other districts may finish independent upgrades while this district's
  // reserved footprint is still safe to execute during background replanning.
  (c,f,d)=Setup();var other=new FNAFEMNNBKP{GNBJMIDPNMF="other",JAPMDGNEFOE=c};c.EDENKMNBOCG.Add(other);Plan(c,f);
  other.FHEGCDAKJMK.Add(new(){GNBJMIDPNMF=128999,CKACGEEMJAH=other,POOICJGIGFM=OOAOLFDEOIM.NFDNLJELMEC["market"]});
  Check(Execute(c,f,out refresh)==1&&refresh&&d.FHEGCDAKJMK.Count==1,"unaffected district continues while changed district requests replanning");
  // Production dispatcher must enqueue independent lanes without draining an
  // existing long attack/planning coroutine before admitting research.
  (c,f,d)=Setup();var queue=Field<WorkQueue>(typeof(StrategicSupport),"work");int attack=0;
  queue.Add("city-offense:"+c.GNBJMIDPNMF,()=>Busy(()=>attack++));Drain((IEnumerator<string>)Call("CityWork",c));
  Check(attack==0&&queue.Count>=6,"dispatcher schedules economy independently of an active attack job");
  int research=0;f.FCMJCOGCDFK["gov"].OnResearch=()=>research++;
  for(int i=0;i<200&&research==0;i++)queue.Pump(10000,1,null,e=>throw e);
  Check(research>0,"research executes while attack coroutine is still active");Call("ResetWork");
  var q=new WorkQueue();int urgent=0,normal=0,battle=0,recruit=0,recovery=0;var economy=new int[24];
  for(int i=0;i<180;i++){q.Add("defense:"+i,()=>Busy(()=>urgent++));q.Add("city:"+i,()=>Busy(()=>normal++));}
  q.Add("battle-support-plan:w",()=>Busy(()=>battle++));q.Add("recruit-queue:f",()=>Busy(()=>recruit++));q.Add("campaign:t",()=>Busy(()=>recovery++));
  for(int i=0;i<economy.Length;i++){int k=i;q.Add("economy:construction:"+i,()=>Busy(()=>economy[k]++));}
  for(int i=0;i<3000;i++)q.Pump(10000,1,null,e=>throw e);
  Check(economy.All(n=>n>0)&&urgent>0&&normal>0&&battle>0&&recruit>0&&recovery>0,"saturated mixed workload preserves every lane and every city's economy turn");
  Check(economy.Max()-economy.Min()<=1,"economy cities remain FIFO fair under permanent battle load");
  int before=economy.Sum();q.Pump(0,128,null,e=>throw e);Check(economy.Sum()-before<=1,"economy priority never bypasses global frame time budget");q.Clear();
  foreach(var rival in new[]{"battle-support-plan:only","recruit-queue:only","campaign:only"}){
   var pair=new WorkQueue();int rivalHits=0,economyHits=0;
   pair.Add(rival,()=>Busy(()=>rivalHits++));pair.Add("economy:construction:only",()=>Busy(()=>economyHits++));
   for(int i=0;i<128;i++)pair.Pump(10000,1,null,e=>throw e);
   Check(rivalHits>0&&economyHits>0,"economy remains runnable with only one other priority lane: "+rival);pair.Clear();
  }
  (c,f,d)=Setup();var oldBuilding=OOAOLFDEOIM.NFDNLJELMEC["market"];
  var upgraded=new HLPPHMOHLGP{GNBJMIDPNMF="upgraded",GIIPKLLADOL=300,EILLIPCJFLD=900,MLPFGCCJPMJ="market"};
  OOAOLFDEOIM.NFDNLJELMEC["upgraded"]=upgraded;
  for(int i=0;i<40;i++)OOAOLFDEOIM.NFDNLJELMEC["banned"+i]=new(){GNBJMIDPNMF="banned"+i,ABOLIJHDGIF=true};
  var instance=new BKBIKJFPJJC{GNBJMIDPNMF=12901,CKACGEEMJAH=d,POOICJGIGFM=oldBuilding};d.FHEGCDAKJMK.Add(instance);
  using(var scan=((IEnumerable<bool>)Call("BuildScanSteps",c,f,true)).GetEnumerator()){
   Check(scan.MoveNext(),"scan yields before planning");instance.POOICJGIGFM=upgraded;
   while(scan.MoveNext()){}
  }
  Check(Execute(c,f,out refresh)==1,"upgrade during scan refreshes effects and starts a building instead of discarding geometry");
  (c,f,d)=Setup();using(var scan=((IEnumerable<bool>)Call("BuildScanSteps",c,f,true)).GetEnumerator()){
   Check(scan.MoveNext(),"expansion probe yields");c.Scale++;while(scan.MoveNext()){}
  }
  Check(Execute(c,f,out refresh)==0&&refresh,"expansion during scan still rejects obsolete geometry");
  var fair=new WorkQueue();int planning=0,regularEconomy=0,otherWork=0;
  for(int i=0;i<160;i++){fair.Add("city:pending"+i,()=>Busy(()=>otherWork++));fair.Add("economy:maintenance:pending"+i,()=>Busy(()=>regularEconomy++));}
  fair.Add("layout:waiting-city",()=>Busy(()=>planning++));
  fair.Add("battle-support-plan:busy",()=>Busy(()=>{}));fair.Add("recruit-queue:busy",()=>Busy(()=>{}));fair.Add("campaign:busy",()=>Busy(()=>{}));
  int quanta=0;while(planning<50&&quanta<2000){fair.Pump(10000,1,null,e=>throw e);quanta++;}
  Check(planning>=50&&regularEconomy>0&&otherWork>0,"layout advances without waiting behind 160 cities while preserving other lanes");
  Console.WriteLine($"CityPlanning130 reserved layout: 50 scan slices in {quanta} queue steps with 320 unrelated permanent jobs");fair.Clear();
  // A finished plan must not wait behind every city's maintenance again
  // between purchases. Run the real construction coroutine, not a counter.
  (c,f,d)=Setup();for(int i=0;i<4;i++)d.APOMOHHDBMM.Add(new(){CKACGEEMJAH=d});Plan(c,f);
  Call("OpenConstructionVisit",c,f,c.AMPFPDCFKML.LDLIJCDHLGO);
  var commitQueue=new WorkQueue();int upkeep133=0,plan133=0,battle133=0,recruit133=0,recovery133=0,world133=0;
  for(int i=0;i<160;i++){
   commitQueue.Add("economy:maintenance:city"+i,()=>Busy(()=>upkeep133++));
   commitQueue.Add("city:world"+i,()=>Busy(()=>world133++));
  }
  commitQueue.Add("layout:other",()=>Busy(()=>plan133++));
  commitQueue.Add("battle-support-plan:busy",()=>Busy(()=>battle133++));
  commitQueue.Add("recruit-queue:busy",()=>Busy(()=>recruit133++));
  commitQueue.Add("campaign:busy",()=>Busy(()=>recovery133++));
  commitQueue.Add("economy:construction:ready",()=>(IEnumerator<string>)Call("CityConstructionWork",c,f,c.AMPFPDCFKML.LDLIJCDHLGO));
  int commitQuanta=0;while(d.FHEGCDAKJMK.Count<8&&commitQuanta<600){commitQueue.Pump(10000,1,null,e=>throw e);commitQuanta++;}
  Check(d.FHEGCDAKJMK.Count==8,"ready eight-building plan executes within 600 slices despite 320 unrelated permanent jobs");
  Check(upkeep133>0&&plan133>0&&battle133>0&&recruit133>0&&recovery133>0&&world133>0,"ready construction preserves planning maintenance defense recruitment recovery and world work");
  Console.WriteLine($"CityPlanning133 real eight-building execution in {commitQuanta} queue steps with 320 unrelated permanent jobs");commitQueue.Clear();
  (c,f,d)=Setup();var market=OOAOLFDEOIM.NFDNLJELMEC["market"];
  using(var scan=((IEnumerable<bool>)Call("BuildScanSteps",c,f,true)).GetEnumerator()){
   Check(scan.MoveNext(),"research invalidation fixture yields");market.TechAllowed=false;while(scan.MoveNext()){}
  }
  var plans=Field<System.Collections.IDictionary>(typeof(StrategicSupport),"layoutIntents");
  Check(!plans.Contains(c.GNBJMIDPNMF),"interrupted solver cannot publish a cached no-build result");
  (c,f,d)=Setup();for(int i=0;i<5;i++)c.PBEIPCKOKGL.Add(new(){DKLNNBIEKJD=i,Complete=true});Plan(c,f);
  Call("OpenConstructionVisit",c,f,c.AMPFPDCFKML.LDLIJCDHLGO);Drain((IEnumerator<string>)Call("CityConstructionWork",c,f,c.AMPFPDCFKML.LDLIJCDHLGO));
  Check(d.FHEGCDAKJMK.Count==4,"all five city goals completed and no upgrades still fills four safe vacant plots");
  // Existing full-city goal rebuild path must still run while ordinary vacant
  // construction has no possible choice.
  typeof(RenewalTests).GetMethod("FullGrid",F).Invoke(null,null);c=Field<DPEPLODJFLG>(typeof(RenewalTests),"c");f=Field<GCABJCKPBLL>(typeof(RenewalTests),"f");d=Field<FNAFEMNNBKP>(typeof(RenewalTests),"d");
  var prior=d.FHEGCDAKJMK.Select(x=>x.Pointer).ToHashSet();
  Drain((IEnumerator<string>)Call("CityRenewalWork",c,f,c.AMPFPDCFKML.LDLIJCDHLGO));
  Check(d.FHEGCDAKJMK.Any(x=>!prior.Contains(x.Pointer))&&prior.Any(p=>!d.FHEGCDAKJMK.Any(x=>x.Pointer==p)),"goal redevelopment removes blocking low-value buildings and starts replacement");
  Call("ResetWork");Console.WriteLine($"PASS CityPlanning128 {checks} production cached execution, ownership/research/expansion/occupancy invalidation, independent research, queue fairness and goal demolition checks. Native APIs mocked; not gameplay.");
 }
}
