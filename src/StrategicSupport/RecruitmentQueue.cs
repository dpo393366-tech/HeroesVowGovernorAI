using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport {
 const string RecruitPrefix="local.heroesvow.governor/recruit/v1/";
 static string PlayerRecruitKey()=>RecruitPrefix+(FDJBDOAONLG.MLPIBOOODNN?.AMPFPDCFKML?.FCCCAEMCIEL??"")+"/";
 static int QueueRead(string key)=>EONGLFEHIGF.EANNGHPLPOJ!=null&&EONGLFEHIGF.EANNGHPLPOJ.TryGetValue(key,out int value)?value:0;
 static void QueueWrite(string key,int value)=>EONGLFEHIGF.EANNGHPLPOJ[key]=value;
 // Native saved integer flags bind this queue to the loaded save, not a global
 // config file. Targets and envoy IDs are encoded in keys without pointer IDs.
 sealed class EmptySearch {
  public OfficerIndex Index;public int Generation,Gender,Goal;public string Owner;public double Day;public HashSet<string> Prisoners;
 }
 static EmptySearch emptySearch;
 // Only the queue writes these mission keys. Rebuild on registration, load
 // or queue change. Job outcomes and ownership are always read live.
 sealed class MissionIndex {
  public IntPtr Save;public string Prefix;public int Generation;
  public readonly List<(string Key,string Target,string Actor)> Rows=new();
 }
 static MissionIndex recruitMissions;
 static MissionIndex ReadMissionIndex(string prefix,int gen){
  var save=EONGLFEHIGF.EANNGHPLPOJ;var x=recruitMissions;
  if(x!=null&&x.Save==save.Pointer&&x.Prefix==prefix&&x.Generation==gen)return x;
  x=new(){Save=save.Pointer,Prefix=prefix,Generation=gen};
  foreach(var item in save){
   if(Math.Abs((long)item.Value)!=gen||!item.Key.StartsWith(prefix,StringComparison.Ordinal))continue;
   var parts=item.Key.Substring(prefix.Length).Split('/');
   if(parts.Length==2)x.Rows.Add((item.Key,Uri.UnescapeDataString(parts[0]),Uri.UnescapeDataString(parts[1])));
  }
  return recruitMissions=x;
 }
 static bool SkipEmptySearch(OfficerIndex index,string owner,int gen,int gender,int goal,HashSet<string> prisoners){
  var e=emptySearch;double day=FDJBDOAONLG.PLOCBFJAEHB;
  return e!=null&&ReferenceEquals(index,e.Index)&&e.Owner==owner&&e.Generation==gen&&e.Gender==gender&&e.Goal==goal&&
    day>=e.Day&&day-e.Day<5&&e.Prisoners.SetEquals(prisoners);
 }
 static void ScheduleRecruitment(GCABJCKPBLL f){
  if(f==null||f.GOFNAOOIJBI!=FDJBDOAONLG.MLPIBOOODNN?.AMPFPDCFKML?.FCCCAEMCIEL||EONGLFEHIGF.EANNGHPLPOJ==null)return;
  string k=RecruitPrefix+f.GOFNAOOIJBI+"/",task="recruit-queue:"+f.GOFNAOOIJBI;
  EnsureRecruitList(k);if(!ActivateRecruitHead(k))return;
  if(QueueRead(k+"generation")<=0||(QueueRead(k+"enabled")!=1&&QueueRead(k+"pending")==0&&QueueRead(RecruitItem(k,QueueRead(k+"queue/active"))+"status")!=RecruitClosing))return;
  if(DecisionDue(task,f.GOFNAOOIJBI,f.Pointer,"",false)&&work.Add(task,()=>SafeMissionPhases(RecruitmentQueueSteps(f)).GetEnumerator())){
   DecisionDue(task,f.GOFNAOOIJBI,f.Pointer,"",true);Note($"recruit-queue-scheduled faction={f.GOFNAOOIJBI} goal={QueueRead(k+"goal")} gender={QueueRead(k+"gender")} day={FDJBDOAONLG.PLOCBFJAEHB}");
  }
 }
 static bool RecruitJob(CGDBHKICJEJ job)=>job==CGDBHKICJEJ.Recruit||job==CGDBHKICJEJ.StartRecruit||job==CGDBHKICJEJ.EndRecruit;
 static bool RecruitGender(COAEICEFHJA h,int filter)=>filter==0||filter==1&&h.IEPIBONNOID==JDIMJKHCJGI.Male||filter==2&&h.IEPIBONNOID==JDIMJKHCJGI.Female;
 static DPEPLODJFLG CaptiveLocation(GCABJCKPBLL f,COAEICEFHJA h){
  var cities=f.LHGKFIOICMM();if(cities!=null)foreach(var c in cities)if(c?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&c.MGPAICLDMPP!=null)foreach(var p in c.MGPAICLDMPP)if(p?.GNBJMIDPNMF==h.GNBJMIDPNMF)return c;return null;
 }
 static bool RecruitEligible(GCABJCKPBLL f,COAEICEFHJA h)=>h?.AMPFPDCFKML!=null&&h.AMPFPDCFKML.FCCCAEMCIEL!=f.GOFNAOOIJBI&&(int)h.DEDODPGACMI<=1
  &&(h.NJGELJHBCOF?CaptiveLocation(f,h)!=null:f.BLHPCAMCFFF(h,false));
 static IEnumerable<string> RecruitmentActiveSteps(GCABJCKPBLL f){
  if(f.GOFNAOOIJBI!=FDJBDOAONLG.MLPIBOOODNN?.AMPFPDCFKML?.FCCCAEMCIEL||EONGLFEHIGF.EANNGHPLPOJ==null)yield break;
  string k=RecruitPrefix+f.GOFNAOOIJBI+"/";int gen=QueueRead(k+"generation"),goal=QueueRead(k+"goal");if(gen<=0||goal<=0)yield break;
  var save=EONGLFEHIGF.EANNGHPLPOJ;bool Valid()=>CurrentFaction(f)&&f.GOFNAOOIJBI==FDJBDOAONLG.MLPIBOOODNN?.AMPFPDCFKML?.FCCCAEMCIEL&&save.Pointer==EONGLFEHIGF.EANNGHPLPOJ?.Pointer&&QueueRead(k+"generation")==gen;
  long startedAt=Environment.TickCount64;
  Note($"recruit-queue-start faction={f.GOFNAOOIJBI} generation={gen} goal={goal} gender={QueueRead(k+"gender")} day={FDJBDOAONLG.PLOCBFJAEHB}");
  var registry=OOAOLFDEOIM.DBFAOPOHEEP;if(registry==null)yield break;
  string prefix=k+"mission/";var records=ReadMissionIndex(prefix,gen).Rows;
  int done=0,pending=0;var claimed=new HashSet<string>();
  int inspected=0;
  foreach(var (record,target,actor) in records){
   if(inspected++%16==0){yield return "recruit-result";if(!Valid())yield break;}
   int state=QueueRead(record);if(Math.Abs((long)state)!=gen)continue;
   if(state== -gen){done++;claimed.Add(target);continue;}
   registry.TryGetValue(target,out var h);registry.TryGetValue(actor,out var envoy);
   if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&!h.NJGELJHBCOF){QueueWrite(record,-gen);done++;claimed.Add(target);Report($"recruit-queue-joined faction={f.GOFNAOOIJBI} officer={target} completed={done} goal={goal}",()=>Record(f.GOFNAOOIJBI,"등용 성공",JHero(target)+" 합류"));}
   else if(envoy?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&envoy.IPKIALENLGH!=null&&RecruitJob(envoy.IPKIALENLGH.DEDODPGACMI)&&envoy.IPKIALENLGH.CCGJKEPPCCN==target){pending++;claimed.Add(target);}
   else {QueueWrite(record,0);QueueWrite(k+"retry/"+target,(int)FDJBDOAONLG.PLOCBFJAEHB+7);Report($"recruit-queue-failed faction={f.GOFNAOOIJBI} officer={target} retryDays=7",()=>Record(f.GOFNAOOIJBI,"등용 실패",JHero(target)+" · 7일 후 재시도 가능"));}
  }
  QueueWrite(k+"done",done);QueueWrite(k+"pending",pending);
  if(done>=goal){
   QueueWrite(k+"enabled",0);
   if(QueueRead(k+"notified")!=gen&&QueueRead(RecruitItem(k,gen)+"status")!=RecruitClosing){QueueWrite(k+"notified",gen);UI_NotifyUI.OpenUI($"자동 등용 완료: 요청한 {goal}명의 장수가 합류했습니다.",true,FDJBDOAONLG.MLPIBOOODNN,false,false,null);}
   yield break;
  }
  if(QueueRead(k+"enabled")!=1||done+pending>=goal)yield break;
  var cities=StateCities(f);var prisoners=new HashSet<string>();foreach(var c in cities)if(c.MGPAICLDMPP!=null)foreach(var h in c.MGPAICLDMPP)if(h!=null)prisoners.Add(h.GNBJMIDPNMF);
  // Recheck live eligibility, current orders and newly captured officers on each pass.
  int probes=0;
  var owned=new List<COAEICEFHJA>();var potential=new List<COAEICEFHJA>();var targeted=new HashSet<string>();
  int gender=QueueRead(k+"gender");
  var index=CurrentOfficerIndex();
  // Always reconcile pending jobs first. A new queue, captive, registry or
  // save bypasses the empty-result cache, with a bounded live recheck.
  if(pending==0&&SkipEmptySearch(index,f.GOFNAOOIJBI,gen,gender,goal,prisoners)){
   if(Gate("recruit-empty-wait:"+f.GOFNAOOIJBI,15))Note($"recruit-empty-wait faction={f.GOFNAOOIJBI} generation={gen} priorDay={emptySearch.Day} rosterSkipped=true");
   yield break;
  }
  emptySearch=null;
  while(index.Advance()){yield return "recruit-roster";if(!Valid()||!index.Current())yield break;}
  // Prisoners are read live even when a foreign officer just changed status.
  foreach(var id in index.Ids(f.GOFNAOOIJBI).Concat(index.Free[gender is 1 or 2?gender:0]).Concat(prisoners).Distinct()){
   if(++probes%32==0){yield return "recruit-roster";if(!Valid()||!index.Current())yield break;}
   if(!registry.TryGetValue(id,out var h))continue;
   if(h==null||string.IsNullOrEmpty(h.GNBJMIDPNMF))continue;
   var data=h.AMPFPDCFKML;if(data==null)continue;string owner=data.FCCCAEMCIEL;
   if(owner==f.GOFNAOOIJBI){
    owned.Add(h);
   }else if((string.IsNullOrEmpty(owner)||prisoners.Contains(h.GNBJMIDPNMF))&&(int)h.DEDODPGACMI<=1&&RecruitGender(h,gender))potential.Add(h);
  }
  int probesAtCensus=probes;var choices=new List<(COAEICEFHJA Hero,double Score)>();
  foreach(var h in potential){
   if(++probes%8==0){yield return "recruit-candidate";if(!Valid())yield break;}
   if(h.AMPFPDCFKML==null||(int)h.DEDODPGACMI>1||h.GNBJMIDPNMF==FDJBDOAONLG.NAOOFCELAOB||claimed.Contains(h.GNBJMIDPNMF)||!RecruitGender(h,gender))continue;
   if(h.AMPFPDCFKML.FCCCAEMCIEL==f.GOFNAOOIJBI||!string.IsNullOrEmpty(h.AMPFPDCFKML.FCCCAEMCIEL)&&!prisoners.Contains(h.GNBJMIDPNMF))continue;
   if(QueueRead(k+"retry/"+h.GNBJMIDPNMF)>FDJBDOAONLG.PLOCBFJAEHB||!RecruitEligible(f,h))continue;
   choices.Add((h,OfficerDeploymentPolicy.Talent(ReadOfficer(h),3)));
  }
  // A census with no viable target needs no native job lookups.
  if(choices.Count>0){
   for(int i=0;i<owned.Count;i++){
    if(i>0&&i%32==0){yield return "recruit-orders";if(!Valid())yield break;}
    var job=owned[i].IPKIALENLGH;
    if(job!=null&&RecruitJob(job.DEDODPGACMI))targeted.Add(job.CCGJKEPPCCN??"");
   }
   choices.RemoveAll(x=>targeted.Contains(x.Hero.GNBJMIDPNMF));
  }
  Note($"recruit-queue-candidates faction={f.GOFNAOOIJBI} roster={probesAtCensus} candidates={choices.Count} captives={choices.Count(x=>x.Hero.NJGELJHBCOF)} elapsedMs={Environment.TickCount64-startedAt}");
  if(choices.Count==0){
   if(pending==0&&Valid())emptySearch=new(){Index=index,Owner=f.GOFNAOOIJBI,Generation=gen,Gender=gender,Goal=goal,Day=FDJBDOAONLG.PLOCBFJAEHB,Prisoners=prisoners};
   Note($"recruit-queue-assess faction={f.GOFNAOOIJBI} candidates=0 noEnvoyOrRoute=0 completed={done} pending={pending} goal={goal} screened={potential.Count} elapsedMs={Environment.TickCount64-startedAt}");yield break;
  }
  var used=new HashSet<string>();var homes=new Dictionary<string,List<COAEICEFHJA>>();var byCity=new Dictionary<string,DPEPLODJFLG>();int blocked=0;
  foreach(var c in cities){homes[c.GNBJMIDPNMF]=new();byCity[c.GNBJMIDPNMF]=c;}
  // Previously cities * entire officer registry ran in one MoveNext (217ms
  // observed). Index once, with bounded slices and one eligibility read.
  foreach(var h in owned){
   if(++probes%8==0){yield return "recruit-home-index";if(!Valid())yield break;}
   string city=h.AMPFPDCFKML?.GDOGLAMADHM;if(city!=null&&byCity.TryGetValue(city,out var c)&&RelocationHome(h,c))homes[city].Add(h);
  }
  // BBGAPBMGDPL is a player/current-city authority predicate, not envoy
  // availability (verified native reads of player city/governor/ruler).
  // Use the actual owning faction, job, protected duties and road instead.
  var envoys=new List<(DPEPLODJFLG City,COAEICEFHJA Hero)>();
  foreach(var c in cities){
   yield return "recruit-envoy-pool";if(!Valid())yield break;
   var home=homes[c.GNBJMIDPNMF];if(home.Count<4||IncomingHostile(c,f))continue;
   foreach(var h in home){
    if(++probes%8==0){yield return "recruit-envoy-pool";if(!Valid())yield break;}
    if(h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.None&&AdministrativeCandidateIndexed(h,c,cities,home))envoys.Add((c,h));
   }
  }
  var envoysByCity=envoys.ToLookup(e=>e.City.GNBJMIDPNMF,StringComparer.Ordinal);
  Note($"recruit-queue-envoys faction={f.GOFNAOOIJBI} eligible={envoys.Count} cities={cities.Count}");
  foreach(var choice in choices.OrderByDescending(x=>x.Score).ThenBy(x=>x.Hero.GNBJMIDPNMF,StringComparer.Ordinal)){
   if(done+pending>=goal||envoys.All(e=>used.Contains(e.Hero.GNBJMIDPNMF)||e.Hero.IPKIALENLGH?.DEDODPGACMI!=CGDBHKICJEJ.None))break;
   (DPEPLODJFLG City,COAEICEFHJA Hero) best=default;double score=double.NegativeInfinity;
   // The pool already checked home staffing, office and family restrictions.
   // Rank per hero (speeds differ), then revalidate the winner live.
   string Destination()=>choice.Hero.NJGELJHBCOF?CaptiveLocation(f,choice.Hero)?.GNBJMIDPNMF:choice.Hero.AMPFPDCFKML?.GDOGLAMADHM;
   string destination=Destination();if(string.IsNullOrEmpty(destination))continue;
   var threatByCity=new Dictionary<IntPtr,bool>();
   // The native distant branch constructs an NPC and starts world travel
   // synchronously. A qualified local envoy uses the original local job
   // branch. Keep candidate order and rank all eligible locals by ability.
   foreach(bool local in new[]{true,false}){
    if(best.Hero!=null)break;
    foreach(var entry in local?envoysByCity[destination]:envoys){
     var c=entry.City;var h=entry.Hero;
     if(!local&&destination==c.GNBJMIDPNMF)continue;
     yield return "recruit-envoy";if(!Valid())yield break;
     if(used.Contains(h.GNBJMIDPNMF)||h.IPKIALENLGH?.DEDODPGACMI!=CGDBHKICJEJ.None||!RelocationHome(h,c))continue;
     if(!threatByCity.TryGetValue(c.Pointer,out bool threatened))threatByCity[c.Pointer]=threatened=IncomingHostile(c,f);
     if(threatened)continue;
     if(local&&!AdministrativeCandidateIndexed(h,c,cities,homes[c.GNBJMIDPNMF]))continue;
     int days=local?0:h.MKJOFALBFLG(destination,false);if(days<0||days==0&&!local)continue;
     double value=h.DPBOMEKBFCD()/(1+days/30d);if(value>score){score=value;best=(c,h);}
    }
   }
   if(best.Hero==null){blocked++;if(blocked<=3)Note($"recruit-queue-block target={choice.Hero.GNBJMIDPNMF} reason=no-idle-eligible-envoy-or-road cities={cities.Count}");continue;}
   yield return "recruit-commit";
   if(!Valid()||QueueRead(k+"enabled")!=1)yield break;
   var currentHome=homes[best.City.GNBJMIDPNMF].Where(h=>RelocationHome(h,best.City)).ToList();
   if(currentHome.Count<4||IncomingHostile(best.City,f)||destination!=Destination()||RecruitTargetBusy(f,choice.Hero.GNBJMIDPNMF,owned)||!RecruitEligible(f,choice.Hero)||!RecruitGender(choice.Hero,gender)||best.Hero.IPKIALENLGH?.DEDODPGACMI!=CGDBHKICJEJ.None||!AdministrativeCandidateIndexed(best.Hero,best.City,cities,currentHome))continue;
   string record=prefix+Uri.EscapeDataString(choice.Hero.GNBJMIDPNMF)+"/"+Uri.EscapeDataString(best.Hero.GNBJMIDPNMF);recruitMissions=null;QueueWrite(record,gen);QueueWrite(k+"pending",pending+1); // reserve before native callbacks
   long nativeStart=Environment.TickCount64;
   best.Hero.OBCHIOKMFME(choice.Hero.GNBJMIDPNMF,false,false,false);
   long nativeElapsed=Environment.TickCount64-nativeStart;
   bool started=RecruitJob(best.Hero.IPKIALENLGH.DEDODPGACMI)&&best.Hero.IPKIALENLGH.CCGJKEPPCCN==choice.Hero.GNBJMIDPNMF;
   if(choice.Hero.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&!choice.Hero.NJGELJHBCOF){QueueWrite(record,-gen);done++;QueueWrite(k+"done",done);QueueWrite(k+"pending",pending);used.Add(best.Hero.GNBJMIDPNMF);}
   else if(started){pending++;QueueWrite(k+"pending",pending);used.Add(best.Hero.GNBJMIDPNMF);}else{QueueWrite(record,0);QueueWrite(k+"pending",pending);QueueWrite(k+"retry/"+choice.Hero.GNBJMIDPNMF,(int)FDJBDOAONLG.PLOCBFJAEHB+3);}
   Report($"recruit-queue-order nativeMs={nativeElapsed} local={destination==best.City.GNBJMIDPNMF} source={best.City.GNBJMIDPNMF} destination={destination} target={choice.Hero.GNBJMIDPNMF} envoy={best.Hero.GNBJMIDPNMF} talent={choice.Score:F1} captive={prisoners.Contains(choice.Hero.GNBJMIDPNMF)} started={started} completed={done} pending={pending} goal={goal}",()=>{if(started)Civil(best.City,"등용 파견",JHero(best.Hero.GNBJMIDPNMF)+" → "+JHero(choice.Hero.GNBJMIDPNMF));});
  }
  Note($"recruit-queue-assess faction={f.GOFNAOOIJBI} candidates={choices.Count} noEnvoyOrRoute={blocked} completed={done} pending={pending} goal={goal} elapsedMs={Environment.TickCount64-startedAt}");
 }
}
