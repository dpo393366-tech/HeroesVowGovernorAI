using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;

public sealed class AIWorkDriver:MonoBehaviour
{
 public AIWorkDriver(IntPtr p):base(p){}
 public void Update(){StrategicSupport.CheckNativeRouteLifecycle();StrategicSupport.PumpEconomy();}
 public void OnApplicationQuit(){for(int i=0;i<8;i++)AsyncJournal.Flush(true);}
}
public sealed partial class StrategicSupport
{
 static readonly WorkQueue work=new();static bool schedulerOnline,pumping;
 static ConfigEntry<float> workBudget;
 void ConfigurePerformance(){
  workBudget=Config.Bind("Performance","BudgetMilliseconds",2f,new ConfigDescription("Soft main-thread AI work budget per frame. Native calls cannot be interrupted; unfinished work continues next frame.",new AcceptableValueRange<float>(0.5f,8f)));
  AsyncJournal.Start(Path.Combine(Paths.BepInExRootPath,"StrategicSupport-investment.log"));
 }
 void StartWorkScheduler(){
  schedulerOnline=AddComponent<AIWorkDriver>()!=null;
  Note("ai-scheduler online="+schedulerOnline+" budgetMs="+workBudget.Value+" performanceRecording=false actionLogging=background-batched");
 }
 static readonly Dictionary<string,(double Day,IntPtr City,string Owner,string Governor)> cityAdmissions=new();
 sealed class ConstructionVisit {public IntPtr City;public string Owner,Governor;public double Day;public int Remaining;}
 static readonly Dictionary<string,ConstructionVisit> constructionVisits=new();
 static void OpenConstructionVisit(DPEPLODJFLG c,GCABJCKPBLL f,string governor){
  double day=Math.Floor((double)FDJBDOAONLG.PLOCBFJAEHB);
  if(constructionVisits.TryGetValue(c.GNBJMIDPNMF,out var old)&&old.City==c.Pointer&&old.Owner==f.GOFNAOOIJBI&&old.Governor==governor){
   if(day>=old.Day&&day-old.Day<DecisionDays(f.GOFNAOOIJBI))return;
   old.Day=day;old.Remaining=buildsPerCity.Value;return;
  }
  constructionVisits[c.GNBJMIDPNMF]=new(){City=c.Pointer,Owner=f.GOFNAOOIJBI,Governor=governor,Day=day,Remaining=buildsPerCity.Value};
 }
 static void ResetWork(){recruitMissions=null;emptySearch=null;officerIndex=null;work.Clear();ResetFixedRoads();constructionVisits.Clear();coverPlanning.Clear();decisionStamps.Clear();foreach(var key in aiGatePeriods.Keys)next.Remove(key);aiGatePeriods.Clear();cityAdmissions.Clear();}
 static bool CurrentCity(DPEPLODJFLG c,GCABJCKPBLL f,string governor)=>c!=null&&f!=null&&c.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI
  &&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(c.GNBJMIDPNMF,out var registered)&&registered?.Pointer==c.Pointer
  &&c.AMPFPDCFKML.LDLIJCDHLGO==governor&&Eligible(c,out var current)&&current.Pointer==f.Pointer&&!c.NPKOEOFGNCK();
 static bool CurrentFaction(GCABJCKPBLL f)=>f!=null&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(f.GOFNAOOIJBI,out var current)&&current?.Pointer==f.Pointer;
 static void ScheduleCity(DPEPLODJFLG c){
  try{
   if(c?.AMPFPDCFKML==null||!Ready())return;
   var stamp=(Math.Floor((double)FDJBDOAONLG.PLOCBFJAEHB),c.Pointer,c.AMPFPDCFKML.FCCCAEMCIEL,c.AMPFPDCFKML.LDLIJCDHLGO);
   string id=c.GNBJMIDPNMF;
   ObserveOccupation(c);
   if(!DecisionDue("city:"+id,stamp.Item3,stamp.Item2,stamp.Item4,false))return;
   if(work.Add("city:"+id,()=>CityWork(c))){cityAdmissions[id]=stamp;DecisionDue("city:"+id,stamp.Item3,stamp.Item2,stamp.Item4,true);}
  }catch(Exception e){Error(e);}
 }
 static void ScheduleFaction(GCABJCKPBLL f){if(f!=null)ScheduleStaffing(f);if(f!=null&&DecisionDue("faction:"+f.GOFNAOOIJBI,f.GOFNAOOIJBI,f.Pointer,"",false)&&work.Add("faction:"+f.GOFNAOOIJBI,()=>FactionWork(f)))DecisionDue("faction:"+f.GOFNAOOIJBI,f.GOFNAOOIJBI,f.Pointer,"",true);}
 static IEnumerator<string> CityWork(DPEPLODJFLG c){
  if(!Ready()||c?.AMPFPDCFKML==null||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(c.AMPFPDCFKML.FCCCAEMCIEL,out var f)||f==null)yield break;
  ScheduleFaction(f);string governor=c.AMPFPDCFKML.LDLIJCDHLGO;
  work.Add("capacity-emergency:"+c.GNBJMIDPNMF,()=>SafePhases(CapacityTransferSteps(c,f)).GetEnumerator());
  if(!CurrentCity(c,f,governor)){InvestmentAudit(c,"excluded:"+Eligibility(c,out _));yield break;}
  work.Add("city-offense:"+c.GNBJMIDPNMF,()=>SafePhases(OffensiveSteps(c,f,governor)).GetEnumerator());
  if(investment.Value&&AIGate("invest:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,2)){
   OpenConstructionVisit(c,f,governor);
   work.Add("income:"+c.GNBJMIDPNMF,()=>SafePhases(AuditCityIncomeSteps(c,f)).GetEnumerator());
   work.Add("economy:research:"+f.GOFNAOOIJBI+":"+governor,()=>CityResearchWork(c,f,governor));
   work.Add("economy:maintenance:"+c.GNBJMIDPNMF,()=>CityMaintenanceWork(c,f,governor));
   ScheduleConstruction(c,f,governor);
   // Goal-driven demolition has its own slot; a long vacant-plot search or
   // an existing cached construction plan cannot suppress redevelopment.
   work.Add("economy:renewal:"+c.GNBJMIDPNMF,()=>CityRenewalWork(c,f,governor));
   yield return "city-investment-admitted";
   if(!Ready()||!investment.Value||!CurrentCity(c,f,governor))yield break;
   AuditDevelopmentAgenda(c,f);yield return "city-agenda";
   if(!Ready()||!investment.Value||!CurrentCity(c,f,governor))yield break;
   var row=c.AMPFPDCFKML;
   if(budget.Value&&row.PBJLDMLAPFH!=null&&row.PBJLDMLAPFH.Count<c.PADAAGAGELK()&&row.DNNLCFGBLNI>0){
    Fund(c,true);if(row.HEJGKKKAHMB>=50001&&AIGate("staff-invest:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,10))c.KOHFPFADOEF();
   }
   yield return "city-recruitment";
   if(!Ready()||!CurrentCity(c,f,governor))yield break;
  }
  ScheduleStaffing(f);yield return "city-admitted";
  if(CurrentCity(c,f,governor)&&domestic.Value&&AIGate("domestic:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,30)&&DayReady("domestic:"+c.GNBJMIDPNMF,DecisionDays(f.GOFNAOOIJBI))){
   DayReady("domestic:"+c.GNBJMIDPNMF,0,true);AssignDomestic(c,f);
  }yield return "domestic";
 }
 static IEnumerator<string> CityResearchWork(DPEPLODJFLG c,GCABJCKPBLL f,string governor){
  if(!Ready()||!investment.Value||!CurrentCity(c,f,governor))yield break;
   for(int pass=0;pass<4;pass++){
    if(!CurrentCity(c,f,governor))yield break;
    if(pass>0)next.Remove("research-invest:"+f.GOFNAOOIJBI+":"+governor);
    // Collect only ranking inputs across frames. Eligibility, funds, staff
    // and all actual research orders stay inside the live native callback.
    if(!Ready()||!investment.Value||!research.Value||!f.FCMJCOGCDFK.TryGetValue(governor,out var g)||g==null)yield break;
    ResearchNeeds prepared=null;
    if(CanGate("research-invest:"+f.GOFNAOOIJBI+":"+governor)&&!NativeResearchBanned(f)&&f.HEJGKKKAHMB>ResearchFundsReserve(f)){
     var cities=g.LHGKFIOICMM()?.ToArray();
     if(cities!=null&&cities.Length>1){
      prepared=new();
      foreach(var member in cities){
       if(member?.AMPFPDCFKML?.LDLIJCDHLGO!=governor)yield break;
       AccumulateResearchNeeds(prepared,member,f);
       yield return "research-city";
       if(!Ready()||!investment.Value||!CurrentCity(c,f,governor)||!f.FCMJCOGCDFK.TryGetValue(governor,out var live)||live?.Pointer!=g.Pointer)yield break;
      }
     }
    }
    int beforeResearch=f.HEJGKKKAHMB;
    try{scheduledNeeds=prepared;scheduledGovernor=g.Pointer;TryResearch(c,f);}
    catch(Exception e){Error(e);}finally{scheduledNeeds=null;scheduledGovernor=IntPtr.Zero;researchOwner=null;researchGovernor=null;researchTeam=null;researchHomes=null;}
    yield return "research";
    if(f.HEJGKKKAHMB>=beforeResearch)break;
   }
   if(!CurrentCity(c,f,governor))yield break;
 }
 static IEnumerator<string> CityMaintenanceWork(DPEPLODJFLG c,GCABJCKPBLL f,string governor){
  if(!Ready()||!investment.Value||!CurrentCity(c,f,governor))yield break;
   if(maintenance.Value){using(var steps=ConstructionSlices(MaintenanceSteps(c,f)).GetEnumerator())while(true){
    bool more;try{more=steps.MoveNext();}catch(Exception e){Error(e);break;}if(!more)break;
    yield return steps.Current?"maintenance-commit":"maintenance-scan";if(!CurrentCity(c,f,governor))yield break;
   }}yield return "maintenance";
 }
 static void ScheduleConstruction(DPEPLODJFLG c,GCABJCKPBLL f,string governor)=>work.Add("economy:construction:"+c.GNBJMIDPNMF,()=>CityConstructionWork(c,f,governor));
 static void ScheduleLayout(DPEPLODJFLG c,GCABJCKPBLL f,string governor)=>work.Add("layout:"+c.GNBJMIDPNMF,()=>CityLayoutWork(c,f,governor));
 static IEnumerator<string> CityConstructionWork(DPEPLODJFLG c,GCABJCKPBLL f,string governor){
  if(!Ready()||!investment.Value||!construction.Value||!CurrentCity(c,f,governor))yield break;
  if(!constructionVisits.TryGetValue(c.GNBJMIDPNMF,out var visit)||visit.City!=c.Pointer||visit.Owner!=f.GOFNAOOIJBI||visit.Governor!=governor)yield break;
  int built=0;
  for(int n=0;n<buildsPerCity.Value&&visit.Remaining>0;n++){
   if(!investment.Value||!construction.Value||!CurrentCity(c,f,governor))yield break;
   if(layoutIntents.TryGetValue(c.GNBJMIDPNMF,out var empty)&&empty.Keys.Count==0&&empty.Revision!=null&&empty.City==c.Pointer&&empty.Governor==governor&&empty.Faction==f.GOFNAOOIJBI){
    foreach(var phase in CheckEmptyLayout(c,f,governor,empty))yield return phase;
    yield break;
   }
   if(WorkQueue.InStep&&WorkQueue.FrameBusy){
    yield return "construction-admission";
    if(!Ready()||!investment.Value||!construction.Value||!CurrentCity(c,f,governor)||!constructionVisits.TryGetValue(c.GNBJMIDPNMF,out var liveVisit)||!ReferenceEquals(liveVisit,visit)||visit.Remaining<=0)yield break;
   }
   long alloc=GC.GetAllocatedBytesForCurrentThread(),at=Stopwatch.GetTimestamp();int gc=GC.CollectionCount(0);
   int result=ExecuteSavedLayout(c,f,out bool refresh);
   double ms=(Stopwatch.GetTimestamp()-at)*1000d/Stopwatch.Frequency;
   if(ms>=8)Note($"construction-step city={c.GNBJMIDPNMF} result={result} ms={ms:F2} allocated={GC.GetAllocatedBytesForCurrentThread()-alloc} collections={GC.CollectionCount(0)-gc}");
   if(refresh)ScheduleLayout(c,f,governor);
   if(result!=1){
    if(Gate("construction-wait:"+c.GNBJMIDPNMF,30))Note($"construction-wait city={c.GNBJMIDPNMF} state={(result==2?"plan-waiting-conditions":"awaiting-plan")} refresh={refresh} remainingAllowance={visit.Remaining} planned={(layoutIntents.TryGetValue(c.GNBJMIDPNMF,out var pending)?pending.Keys.Count:0)} treasury={f.HEJGKKKAHMB} cityCash={c.AMPFPDCFKML.HEJGKKKAHMB}");
    break;
   }
   visit.Remaining--;built++;yield return "build-commit";
  }
  if(built>0)InvestmentAudit(c,$"evaluated built={built} treasury={f.HEJGKKKAHMB} cityCash={c.AMPFPDCFKML.HEJGKKKAHMB} cachedPlan=true scheduled=true");
 }
 static IEnumerator<string> CityLayoutWork(DPEPLODJFLG c,GCABJCKPBLL f,string governor){
  if(!Ready()||!investment.Value||!construction.Value||!CurrentCity(c,f,governor))yield break;
  if(Gate("layout-start:"+c.GNBJMIDPNMF,30))Note($"layout-job-start city={c.GNBJMIDPNMF} scheduling=reserved-economy-share");
  using(var scan=ConstructionSlices(BuildScanSteps(c,f,true)).GetEnumerator())while(scan.MoveNext()){
   yield return "layout-scan";if(!investment.Value||!construction.Value||!CurrentCity(c,f,governor))yield break;
  }
  if(layoutIntents.TryGetValue(c.GNBJMIDPNMF,out var plan)&&plan.Keys.Count>0)ScheduleConstruction(c,f,governor);
 }
 static IEnumerator<string> CityRenewalWork(DPEPLODJFLG c,GCABJCKPBLL f,string governor){
  if(!Ready()||!investment.Value||!CurrentCity(c,f,governor))yield break;
  using(var scan=ConstructionSlices(RenewalSteps(c,f),.35,64).GetEnumerator())while(scan.MoveNext()){
   yield return scan.Current?"renewal-commit":"renewal-scan";if(!investment.Value||!CurrentCity(c,f,governor))yield break;
  }
 }
 // Geometry searches yield for individual cells and the optimizer yields for
 // tiny candidate batches. Sending every such yield behind all world cities
 // stretches a small CPU job across game months. Coalesce read-only scan steps
 // within a small CPU slice, still inside the unchanged global frame budget.
 // A mutation always returns immediately so the caller rechecks ownership.
 static IEnumerable<bool> ConstructionSlices(IEnumerable<bool> source,double sliceMs=.5,int maxSteps=256){
  using var scan=source.GetEnumerator();var timer=Stopwatch.StartNew();int count=0;
  while(scan.MoveNext()){
   bool committed=scan.Current;
   if(committed||++count>=maxSteps||timer.Elapsed.TotalMilliseconds>=sliceMs){
    yield return committed;count=0;timer.Restart();
   }
  }
 }
 static IEnumerable<string> SafePhases(IEnumerable<string> phases){using(var it=phases.GetEnumerator())while(true){bool more;try{more=it.MoveNext();}catch(Exception e){Error(e);yield break;}if(!more)yield break;yield return it.Current;}}
 static System.Reflection.MethodInfo awardsApi;
 static IEnumerator<string> FactionWork(GCABJCKPBLL f){
  if(!Ready()||!CurrentFaction(f))yield break;
  foreach(var phase in SafePhases(FactionStatecraftSteps(f)))yield return phase;
  if(!CurrentFaction(f)||StateCities(f).Count==0||!AIGate("administration:"+f.GOFNAOOIJBI,f.GOFNAOOIJBI,30)||!DayReady("administration:"+f.GOFNAOOIJBI,DecisionDays(f.GOFNAOOIJBI)))yield break;
  DayReady("administration:"+f.GOFNAOOIJBI,0,true);
  // Officer movement has its own daily queue, independent of strategies and awards.
  if(!CurrentFaction(f))yield break;
  if(titles.Value)foreach(var phase in SafePhases(TitleSteps(f)))yield return phase;yield return "titles";
  if(CurrentFaction(f)&&awards.Value&&f.GOFNAOOIJBI==FDJBDOAONLG.MLPIBOOODNN?.AMPFPDCFKML?.FCCCAEMCIEL){
   if(awardsApi==null){var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("TreasuryAwards")).FirstOrDefault(t=>t!=null);awardsApi=type?.GetMethod("RunScopedAutomaticSteps");}
   // Do not silently run the legacy monolithic API if the companion DLL is
   // older. The manual award button remains available in that case.
   if(awardsApi==null){if(Gate("treasury-api-missing",120))Note("treasury-auto skipped: incremental API requires TreasuryAwards 1.4.4");}
   else if(awardsApi.Invoke(null,new object[]{f,(Func<COAEICEFHJA,bool>)AutomaticAwardEligible}) is IEnumerable<string> steps){
    foreach(var phase in SafePhases(steps)){
     if(phase.StartsWith("result:"))JournalTreasury(phase.Substring(7));
     yield return phase.StartsWith("result:")?"treasury-result":phase;
     if(!CurrentFaction(f))yield break;
    }
   }
  }yield return "treasury";
 }
 static bool CurrentBattleJob(string key){
  var w=Wa_Controller.m_warInfo;if(w==null)return false;
  // Only battle transport planning and its route/cover transport dependencies.
  // Pausing campaign days does not unlock construction, recruitment or tactical unit commands.
  return key.StartsWith("battle-support-plan:"+w.Pointer+":")||key.StartsWith("battle-route:"+w.Pointer+":")
   ||(key.StartsWith("supply-route:")&&key.Contains(":"+w.Pointer+":"+w.DJCAONNAOAG+":"))
   ||key.StartsWith("threat-route:")||key.StartsWith("defense-cover:");
 }
 // Sparse managed-scheduler diagnostics only: no hooks on native game Update,
 // no allocation census, and no per-step text/file writes. Existing async log.
 static long lastDriverStart,lastDriverEnd;
 static int collectionsAtStart;
 static string longestStage;
 static double longestMs;
 static void SlowWorkSlice(string phase,double elapsed){
  if(elapsed>longestMs){longestMs=elapsed;longestStage=phase;}
  if(Gate("work-slice-overrun",5))Note($"work-slice-overrun stage={phase} cpuMs={elapsed:F2} collections={WorkQueue.LastSlowCollections} queued={work.Count} frameBudgetMs={workBudget.Value:F2} nativeCallMayBeIndivisible=true");
 }
 internal static void PumpEconomy(){
  if(!schedulerOnline||pumping)return;
  long start=Stopwatch.GetTimestamp();
  int collections=GC.CollectionCount(0);
  if(lastDriverStart!=0&&start-lastDriverStart>=Stopwatch.Frequency/10){
   double interval=(start-lastDriverStart)*1000d/Stopwatch.Frequency;
   double driver=(lastDriverEnd-lastDriverStart)*1000d/Stopwatch.Frequency;
   Note($"frame-gap intervalMs={interval:F2} aiDriverMs={driver:F2} outsideDriverMs={interval-driver:F2} longestSliceMs={longestMs:F2} stage={longestStage??"none-over-8ms"} managedCollections={collections-collectionsAtStart} queued={work.Count}");
  }
  lastDriverStart=start;collectionsAtStart=collections;longestMs=0;longestStage=null;
  try{
   pumping=true;
   SyncWorldVisuals();
   try{SweepCargoHud();}catch(Exception e){Error(e);}
   bool campaignRunning=!OOAOLFDEOIM.BCGKLGIAKBM;
   bool directRunning=Wa_Controller.m_warInfo!=null&&!Wa_Controller.m_isBeforeWar&&!Wa_Controller.m_isQuiting&&!Wa_Controller.m_isByEvent&&Wa_Controller.m_mockInfo==null&&Wa_Controller.m_battleSpeed>0&&(Wa_Controller.m_isRoundMode||campaignRunning);
   if(Ready()&&Time.timeScale>0&&(campaignRunning||directRunning)){
    if(campaignRunning){PollManualOrders();PollDefense();PollBuildings();}
    // Cheap yielded probes previously hit the eight-step cap far below the
    // time budget, stretching a city scan into minutes on a populated map.
    // Retain the frame budget and priority lanes without profiling game Update.
    work.Pump(workBudget.Value,128,null,Error,campaignRunning?null:CurrentBattleJob,SlowWorkSlice);
   }
  }catch(Exception e){Error(e);}finally{lastDriverEnd=Stopwatch.GetTimestamp();pumping=false;}
 }
}
