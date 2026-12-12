using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport {
 static void ScheduleStaffing(GCABJCKPBLL f){
  ScheduleRecruitment(f);ScheduleDiplomaticWork(f);
  foreach(string stage in new[]{"occupation","quality","food"}){
   string task="staffing-"+stage+":"+f.GOFNAOOIJBI;
   if(DecisionDue(task,f.GOFNAOOIJBI,f.Pointer,"",false)&&work.Add(task,()=>SafePhases(stage=="occupation"?OccupationReliefSteps(f):stage=="food"?CityFoodBalanceSteps(f):OfficerQualitySteps(f)).GetEnumerator()))DecisionDue(task,f.GOFNAOOIJBI,f.Pointer,"",true);
  }
  string key=(DecisionDays(f.GOFNAOOIJBI)==1?"staffing-urgent:":"staffing:")+f.GOFNAOOIJBI;
  if(!DecisionDue(key,f.GOFNAOOIJBI,f.Pointer,"",false))return;
  double day=FDJBDOAONLG.PLOCBFJAEHB;long at=Environment.TickCount64;
  if(work.Add(key,()=>StaffingWork(f,day,at).GetEnumerator()))DecisionDue(key,f.GOFNAOOIJBI,f.Pointer,"",true);
 }
 static IEnumerable<string> StaffingWork(GCABJCKPBLL f,double queuedDay,long at){
  if(!Ready()||!CurrentFaction(f))yield break;
  Note($"officer-work-start faction={f.GOFNAOOIJBI} queuedDay={queuedDay:F4} startDay={FDJBDOAONLG.PLOCBFJAEHB:F4} waitMs={Environment.TickCount64-at} periodDays={DecisionDays(f.GOFNAOOIJBI)} paused={OOAOLFDEOIM.BCGKLGIAKBM}");
  foreach(var phase in SafePhases(AdministrativeStaffingSteps(f)))yield return phase;

  Note($"officer-work-end faction={f.GOFNAOOIJBI} gameDay={FDJBDOAONLG.PLOCBFJAEHB:F4} totalMs={Environment.TickCount64-at}");
 }

 static bool RelocationHome(COAEICEFHJA h,DPEPLODJFLG c)=>h?.AMPFPDCFKML!=null&&!h.NJGELJHBCOF&&(int)h.DEDODPGACMI<=1
  &&h.AMPFPDCFKML.FCCCAEMCIEL==c.AMPFPDCFKML.FCCCAEMCIEL&&h.AMPFPDCFKML.GDOGLAMADHM==c.GNBJMIDPNMF&&!ManualProtected(h)
  &&h.IPKIALENLGH!=null&&(h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.None||h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.Technology||h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.PrivateMilitary)
  &&h.GNBJMIDPNMF!=FDJBDOAONLG.NAOOFCELAOB&&FDJBDOAONLG.MFIFIONMACH?.Contains(h.GNBJMIDPNMF)!=true;
 static string AssignedOfficerCity(COAEICEFHJA h,GCABJCKPBLL f){
  if(h?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||h.NJGELJHBCOF||(int)h.DEDODPGACMI>1||h.GNBJMIDPNMF==FDJBDOAONLG.NAOOFCELAOB)return null;
  string id=h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.CityMove?h.IPKIALENLGH.ECGCOGKJHGL:h.AMPFPDCFKML.GDOGLAMADHM;
  return !string.IsNullOrEmpty(id)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(id,out var c)&&c.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI?id:null;
 }
 static bool MayorCandidate(COAEICEFHJA h,DPEPLODJFLG c,List<DPEPLODJFLG> owned)=>RelocationHome(h,c)&&h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.None&&h.GNBJMIDPNMF!=c.AMPFPDCFKML.FCCCAEMCIEL
   &&!owned.Any(x=>x.AMPFPDCFKML.LDLIJCDHLGO==h.GNBJMIDPNMF||x.AMPFPDCFKML.BBDPNDGIEFN==h.GNBJMIDPNMF);
 static bool AdministrativeCandidate(COAEICEFHJA h,DPEPLODJFLG c,List<DPEPLODJFLG> owned)=>AdministrativeCandidateIndexed(h,c,owned,null);
 static bool AdministrativeCandidateIndexed(COAEICEFHJA h,DPEPLODJFLG c,List<DPEPLODJFLG> owned,List<COAEICEFHJA> local){
  if(!DistributionCity(c,out var owner)||!StaffingDestination(c,owner)||!RelocationHome(h,c)||FamilyRelocationProtected(h)||h.GNBJMIDPNMF==c.AMPFPDCFKML.FCCCAEMCIEL||owned.Any(x=>x.AMPFPDCFKML.LDLIJCDHLGO==h.GNBJMIDPNMF||x.AMPFPDCFKML.BBDPNDGIEFN==h.GNBJMIDPNMF))return false;
  if(h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.PrivateMilitary)return true;
  if(h.IPKIALENLGH.DEDODPGACMI!=CGDBHKICJEJ.None)return false;
  var duty=h.HGJDKKPPEKO?.DEDODPGACMI??DOAHFMMBMJC.None;
  if(duty==DOAHFMMBMJC.None||duty==DOAHFMMBMJC.Explore)return true;
  // Fully staffed cities must not deadlock because every spare officer was
  // assigned a civil duty. Retain one local worker per civil duty and enough
  // military staff to command the remaining units. Research jobs stay excluded.
  int retain=duty==DOAHFMMBMJC.Military?Math.Max(2,((c.AMPFPDCFKML.PBJLDMLAPFH?.Count??0)+1)/2):1;
  int workers=0;var roster=local??(c.KMPECJMDLEB==null?new List<COAEICEFHJA>():c.KMPECJMDLEB.ToArray().ToList());foreach(var other in roster)if(RelocationHome(other,c)&&other.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.None&&other.HGJDKKPPEKO?.DEDODPGACMI==duty)workers++;
  return workers>retain;
 }
 static IEnumerable<string> AdministrativeStaffingSteps(GCABJCKPBLL f){
  if(!domestic.Value&&!rebalanceGarrisons.Value)yield break;
  var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;bool Valid()=>AKPDLMELHJO.GLCKKGJNMFO?.Pointer==world&&CurrentFaction(f);
  var owned=new List<DPEPLODJFLG>();var cities=new List<DPEPLODJFLG>();var native=f.LHGKFIOICMM();
  if(native!=null)foreach(var c in native)if(c?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI){owned.Add(c);if(StaffingDestination(c,f)&&!c.NPKOEOFGNCK())cities.Add(c);else if(Gate("staffing-excluded:"+c.GNBJMIDPNMF,30))Note($"officer-destination-excluded city={c.GNBJMIDPNMF} faction={f.GOFNAOOIJBI} reason={Eligibility(c,out _)} battle={c.NPKOEOFGNCK()}");}
  if(cities.Count==0)yield break;
  var heroes=new List<COAEICEFHJA>();int probes=0;
  // Include native CityMove jobs after save/load, not only transfers initiated
  // in this session. No army or soldier is required or modified by this path.
  var index=CurrentOfficerIndex();
  while(index.Advance()){yield return "staffing-roster";if(!Valid()||!index.Current())yield break;}
  foreach(var id in index.Ids(f.GOFNAOOIJBI)){
   if(probes++%32==0){yield return "staffing-roster";if(!Valid()||!index.Current())yield break;}
   if(!OOAOLFDEOIM.DBFAOPOHEEP.TryGetValue(id,out var h))continue;
   if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&!h.NJGELJHBCOF)heroes.Add(h);
  }
  var cache=new Dictionary<string,OfficerBalancePolicy.Officer>();
  // Index once per assessment; never re-scan the whole faction in sorting,
  // candidate comparisons or reporting. Refresh the two affected cities in
  // bounded slices before issuing each command, including native arrivals.
  var homes=new Dictionary<string,List<COAEICEFHJA>>();var arrivals=new Dictionary<string,List<COAEICEFHJA>>();var assigned=new Dictionary<string,int>();
  void Add(Dictionary<string,List<COAEICEFHJA>> map,string id,COAEICEFHJA h){if(string.IsNullOrEmpty(id))return;if(!map.TryGetValue(id,out var list))map[id]=list=new();list.Add(h);}
  foreach(var h in heroes){
   if(probes++%8==0){yield return "relocation-index";if(!Valid())yield break;}
   var id=h.AMPFPDCFKML?.GDOGLAMADHM;
   if(id!=null&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(id,out var city)&&RelocationHome(h,city))Add(homes,id,h);
   if(h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.CityMove)Add(arrivals,h.IPKIALENLGH.ECGCOGKJHGL,h);
   string planned=AssignedOfficerCity(h,f);if(planned!=null){assigned.TryGetValue(planned,out int count);assigned[planned]=count+1;}
  }
  List<COAEICEFHJA> Home(DPEPLODJFLG city)=>homes.TryGetValue(city.GNBJMIDPNMF,out var list)?list:new();
  List<COAEICEFHJA> Arriving(DPEPLODJFLG city)=>arrivals.TryGetValue(city.GNBJMIDPNMF,out var list)?list:new();
  List<OfficerBalancePolicy.Officer> Ratings(IEnumerable<COAEICEFHJA> list){
   var result=new List<OfficerBalancePolicy.Officer>();foreach(var h in list)if(cache.TryGetValue(h.GNBJMIDPNMF,out var rating))result.Add(rating);return result;
  }
  // Preserve every existing appointment. The vanilla Mayor UI assigns this
  // saved field directly (RowPress); only a present idle officer is appointed.
  if(domestic.Value)foreach(var c in cities){
   yield return "mayor-check";if(!Valid())yield break;if(!Eligible(c,out _)||!string.IsNullOrEmpty(c.AMPFPDCFKML.BBDPNDGIEFN))continue;
   var pool=c.OHMPACBIHCJ(1,false,true,false,false,false,false);COAEICEFHJA best=null;double score=double.NegativeInfinity;
   if(pool!=null)foreach(var h in pool.ToArray()){yield return "mayor-candidate";if(!Valid())yield break;if(!MayorCandidate(h,c,owned))continue;
    var a=ReadOfficer(h).Ability;double value=(a[0]+a[1]+a[2]+a[3]+a[4]+a[5])/6+a[11]+a[8]*.5;
    if(value>score){score=value;best=h;}
   }
   if(best!=null&&Eligible(c,out _)&&string.IsNullOrEmpty(c.AMPFPDCFKML.BBDPNDGIEFN)&&MayorCandidate(best,c,owned)){
    c.AMPFPDCFKML.BBDPNDGIEFN=best.GNBJMIDPNMF;Report($"mayor-appoint city={c.GNBJMIDPNMF} faction={f.GOFNAOOIJBI} officer={best.GNBJMIDPNMF} score={score:F1} vacantOnly=true",()=>Civil(c,"태수 임명",JHero(best.GNBJMIDPNMF)));
   }else if(best==null)Note($"mayor-blocked city={c.GNBJMIDPNMF} reason=no-local-idle-candidate home={Home(c).Count} arriving={Arriving(c).Count}");
  }
  if(!rebalanceGarrisons.Value||cities.Count<2)yield break;
  int Assigned(DPEPLODJFLG city)=>assigned.TryGetValue(city.GNBJMIDPNMF,out int count)?count:0;
  int total=cities.Sum(c=>Assigned(c));
  int fair=(total+cities.Count-1)/cities.Count,sent=0;
  var tiers=cities.ToDictionary(c=>c.GNBJMIDPNMF,c=>BorderTier(c,f));
  var vulnerable=cities.ToDictionary(c=>c.GNBJMIDPNMF,c=>OccupationVulnerable(c));
  var quotas=OfficerDeploymentPolicy.Quotas(cities.Select(c=>new OfficerDeploymentPolicy.City{Id=c.GNBJMIDPNMF,Tier=tiers[c.GNBJMIDPNMF],Minimum=OfficerDemand(c,f,c.AMPFPDCFKML.PBJLDMLAPFH?.Count??0),Vulnerable=vulnerable[c.GNBJMIDPNMF]}).ToList(),total);
  // No native ability reads for balanced/single-city factions. Mayor
  // appointments above still use live ability and manual order checks.
  if(!cities.Any(c=>Home(c).Count>Math.Max(2,quotas[c.GNBJMIDPNMF]))||
     !cities.Any(c=>OfficerDeploymentPolicy.NeedsRelocation(Home(c).Count+Arriving(c).Count,Assigned(c),quotas[c.GNBJMIDPNMF],vulnerable[c.GNBJMIDPNMF]||IncomingHostile(c,f))))yield break;
  foreach(var h in heroes){
   if(probes++%8==0){yield return "staffing-ability";if(!Valid())yield break;}
   if(!string.IsNullOrEmpty(h.GNBJMIDPNMF))cache[h.GNBJMIDPNMF]=ReadOfficer(h);
  }
  Note($"officer-quota faction={f.GOFNAOOIJBI} cities=[{string.Join(";",cities.Select(c=>c.GNBJMIDPNMF+":tier"+tiers[c.GNBJMIDPNMF]+":home"+Home(c).Count+":incoming"+Arriving(c).Count+":target"+quotas[c.GNBJMIDPNMF]))}]");
  int batchLimit=Math.Min(256,total);bool progress=true;
  var corridorPlans=new Dictionary<IntPtr,HashSet<IntPtr>>();
  // Re-evaluate all recipients after each round. Incoming CityMove jobs count
  // immediately, so two donors never fill the same vacancy twice.
  while(progress&&sent<batchLimit){
   progress=false;
   foreach(var target in cities.OrderByDescending(c=>vulnerable[c.GNBJMIDPNMF]).ThenBy(c=>(Home(c).Count+Arriving(c).Count)/(double)Math.Max(1,quotas[c.GNBJMIDPNMF]))){
    yield return "relocation-target";if(!Valid())yield break;
    if(sent>=batchLimit)break;if(!StaffingDestination(target,f)||target.NPKOEOFGNCK())continue;
    var at=Home(target);var incoming=Arriving(target);int wanted=quotas[target.GNBJMIDPNMF];
    bool urgent=vulnerable[target.GNBJMIDPNMF]||IncomingHostile(target,f);
    if(!OfficerDeploymentPolicy.NeedsRelocation(at.Count+incoming.Count,Assigned(target),wanted,urgent))continue;
    DPEPLODJFLG source=null;COAEICEFHJA chosen=null;double bestGain=double.NegativeInfinity;int keep=0,days=0;var rejected=new Dictionary<string,int>();
    void Reject(string why){rejected.TryGetValue(why,out int n);rejected[why]=n+1;}
    var b=new OfficerBalancePolicy.Profile(Ratings(at.Concat(incoming)),OfficerAbilityDimensions);
    foreach(var candidateCity in cities){
     yield return "relocation-source";if(!Valid())yield break;
     if(candidateCity.Pointer==target.Pointer||!StaffingDestination(candidateCity,f)||IncomingHostile(candidateCity,f))continue;
     var home=Home(candidateCity);int reserve=Math.Max(OfficerDemand(candidateCity,f,candidateCity.AMPFPDCFKML.PBJLDMLAPFH?.Count??0),Math.Max(2,quotas[candidateCity.GNBJMIDPNMF]));
     if(home.Count<=reserve){Reject("home-officer-reserve");continue;}
     if(!corridorPlans.TryGetValue(candidateCity.Pointer,out var corridor)){
      var reachable=new List<DPEPLODJFLG>();foreach(var phase in CapacityDestinationSteps(candidateCity,f,reachable)){yield return phase;if(!Valid())yield break;}
      corridorPlans[candidateCity.Pointer]=corridor=new HashSet<IntPtr>(reachable.Select(n=>n.Pointer));
     }
     if(!corridor.Contains(target.Pointer)){Reject("no-friendly-corridor");continue;}
     var a=new OfficerBalancePolicy.Profile(Ratings(home),OfficerAbilityDimensions);
     yield return "relocation-native-pool";if(!Valid())yield break;
     var pool=candidateCity.OHMPACBIHCJ(1,false,true,false,false,false,false);
     var movePool=(pool?.ToArray()??Array.Empty<COAEICEFHJA>()).Concat(home.Where(h=>h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.PrivateMilitary)).GroupBy(h=>h.GNBJMIDPNMF).Select(g=>g.First()).ToArray();
     if(movePool.Length==0){Reject("native-eligible-pool-empty");continue;}
     foreach(var h in movePool){
      if(probes++%8==0){yield return "relocation-candidate";if(!Valid())yield break;}
      if(!AdministrativeCandidateIndexed(h,candidateCity,owned,home)||!cache.TryGetValue(h.GNBJMIDPNMF,out var ability)){Reject("assigned-or-protected");continue;}
      if(!CanGate("officer-balance:"+h.GNBJMIDPNMF)){Reject("officer-cooldown");continue;}
      int travel=h.MKJOFALBFLG(target.GNBJMIDPNMF,false);if(travel<=0||travel>90){Reject("native-route");continue;}
      double gain=OfficerDeploymentPolicy.Transfer(a,b,ability,tiers[candidateCity.GNBJMIDPNMF],tiers[target.GNBJMIDPNMF]) + (vulnerable[target.GNBJMIDPNMF]?2d/(1+travel):0);if(!double.IsFinite(gain)){Reject("specialist-reserve");continue;}
      if(gain>bestGain){bestGain=gain;source=candidateCity;chosen=h;keep=reserve;days=travel;}
     }
    }
    if(chosen==null){if(Gate("staffing-block:"+target.GNBJMIDPNMF,30))Note($"officer-relocation-blocked target={target.GNBJMIDPNMF} home={at.Count} arriving={incoming.Count} wanted={wanted} reasons=[{string.Join(";",rejected.Select(x=>x.Key+":"+x.Value))}]");continue;}
    // Reuse graph reachability for scoring only. A capture/new invasion during
    // sliced planning must still cancel a now unsafe movement before commit.
    var currentCorridor=new List<DPEPLODJFLG>();foreach(var phase in CapacityDestinationSteps(source,f,currentCorridor)){yield return phase;if(!Valid())yield break;}
    corridorPlans[source.Pointer]=new HashSet<IntPtr>(currentCorridor.Select(n=>n.Pointer));
    if(!corridorPlans[source.Pointer].Contains(target.Pointer))continue;
    var freshSource=new List<COAEICEFHJA>();var freshTarget=new List<COAEICEFHJA>();var freshArrivals=new List<COAEICEFHJA>();int freshAssigned=0;
    foreach(var h in heroes){
     if(probes++%8==0){yield return "relocation-revalidate";if(!Valid())yield break;}
     var location=h.AMPFPDCFKML?.GDOGLAMADHM;
     if(location==source.GNBJMIDPNMF&&RelocationHome(h,source))freshSource.Add(h);
     else if(location==target.GNBJMIDPNMF&&RelocationHome(h,target))freshTarget.Add(h);
     if(AssignedOfficerCity(h,f)==target.GNBJMIDPNMF)freshAssigned++;
     if(h.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&!h.NJGELJHBCOF&&h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.CityMove&&h.IPKIALENLGH.ECGCOGKJHGL==target.GNBJMIDPNMF)freshArrivals.Add(h);
    }
    homes[source.GNBJMIDPNMF]=freshSource;homes[target.GNBJMIDPNMF]=freshTarget;arrivals[target.GNBJMIDPNMF]=freshArrivals;
    yield return "relocation-validation";if(!Valid())yield break;
    if(WorkQueue.InStep&&WorkQueue.FrameBusy){yield return "relocation-admission";if(!Valid())yield break;}
    var validationAt=System.Diagnostics.Stopwatch.GetTimestamp();
    if(!StaffingDestination(source,f)||!StaffingDestination(target,f)||IncomingHostile(source,f)||target.NPKOEOFGNCK())continue;
    // A unit can leave or arrive while the sliced census is suspended. Check
    // local records again at commit without another whole-faction traversal.
    var sourceNow=new List<COAEICEFHJA>();var targetNow=new List<COAEICEFHJA>();var seen=new HashSet<string>();
    foreach(var h in freshSource)if(RelocationHome(h,source))sourceNow.Add(h);
    if(sourceNow.Count<=keep||!AdministrativeCandidateIndexed(chosen,source,owned,sourceNow))continue;
    void Include(COAEICEFHJA h){if(h!=null&&!seen.Contains(h.GNBJMIDPNMF)&&RelocationHome(h,target)){seen.Add(h.GNBJMIDPNMF);targetNow.Add(h);}}
    foreach(var h in freshTarget)Include(h);
    var local=target.KMPECJMDLEB;if(local!=null)foreach(var h in local)Include(h);
    foreach(var h in freshArrivals)if(h.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&!h.NJGELJHBCOF&&h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.CityMove&&h.IPKIALENLGH.ECGCOGKJHGL==target.GNBJMIDPNMF&&seen.Add(h.GNBJMIDPNMF))targetNow.Add(h);
    keep=Math.Max(keep,OfficerDemand(source,f,source.AMPFPDCFKML.PBJLDMLAPFH?.Count??0));
    if(sourceNow.Count<=keep||!OfficerDeploymentPolicy.NeedsRelocation(targetNow.Count,freshAssigned,wanted,OccupationVulnerable(target)||IncomingHostile(target,f)))continue;
    double checkedGain=OfficerBalancePolicy.Gain(Ratings(sourceNow),Ratings(targetNow),cache[chosen.GNBJMIDPNMF]);if(!double.IsFinite(checkedGain))continue;
    // Native independent CityMove, one command per hero, many commands per
    // assessment; no teleport, and no army or troop capacity prerequisite.
    var commandAt=System.Diagnostics.Stopwatch.GetTimestamp();
    if(WorkQueue.InStep)WorkQueue.NativeMoveIssued=true;
    chosen.HBEFCIIHEGK(target.GNBJMIDPNMF,0,false);
    double commandMs=(System.Diagnostics.Stopwatch.GetTimestamp()-commandAt)*1000d/System.Diagnostics.Stopwatch.Frequency;
    bool started=chosen.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.CityMove&&chosen.IPKIALENLGH.ECGCOGKJHGL==target.GNBJMIDPNMF;
    if(started)next["officer-balance:"+chosen.GNBJMIDPNMF]=Environment.TickCount64+300000;
    Report($"officer-relocation source={source.GNBJMIDPNMF} target={target.GNBJMIDPNMF} sourceGovernor={source.AMPFPDCFKML.LDLIJCDHLGO} targetGovernor={target.AMPFPDCFKML.LDLIJCDHLGO} crossDistrict={source.AMPFPDCFKML.LDLIJCDHLGO!=target.AMPFPDCFKML.LDLIJCDHLGO} officer={chosen.GNBJMIDPNMF} travelDays={days} abilityGain={checkedGain:F4} started={started} gameDay={FDJBDOAONLG.PLOCBFJAEHB:F4} paused={OOAOLFDEOIM.BCGKLGIAKBM} independentOfTroops=true validationMs={(commandAt-validationAt)*1000d/System.Diagnostics.Stopwatch.Frequency:F2} nativeMs={commandMs:F2} sourceBefore={sourceNow.Count} targetProjectedBefore={targetNow.Count} wanted={wanted} targetTier={tiers[target.GNBJMIDPNMF]} occupationPriority={vulnerable[target.GNBJMIDPNMF]}",()=>{if(started)Record(f.GOFNAOOIJBI,"장수 전근",JHero(chosen.GNBJMIDPNMF)+" · "+JMove(source.GNBJMIDPNMF,target.GNBJMIDPNMF));});
    if(started){Home(source).Remove(chosen);Add(arrivals,target.GNBJMIDPNMF,chosen);assigned[source.GNBJMIDPNMF]=Math.Max(0,Assigned(source)-1);assigned[target.GNBJMIDPNMF]=freshAssigned+1;sent++;progress=true;}yield return "relocation-commit";if(!Valid())yield break;
   }
  }
  Note($"officer-relocation-batch faction={f.GOFNAOOIJBI} sent={sent} fairTarget={fair} initialAvailable={total} cities={cities.Count} reason={(sent>=batchLimit?"work-limit":"balanced-or-safety-blocked")} projected=[{string.Join(";",cities.Select(c=>c.GNBJMIDPNMF+":"+Home(c).Count+"+"+Arriving(c).Count))}]");
 }
}
