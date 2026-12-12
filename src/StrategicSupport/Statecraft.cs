using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;

public sealed partial class StrategicSupport
{
 static ConfigEntry<bool> statecraft,autoStrategies,autoDiplomacy,autoSchemes;
 static readonly Dictionary<string,double> statecraftDays=new();
 public static ConfigEntry<int> PlayerStrategyReserve;
 public static ConfigEntry<bool> UnlimitedPlayerStrategy;
 // Always read live membership. A faction selected before resignation must
 // not keep the player's budget when a deferred plan eventually commits.
 static string StrategyFaction(){
  var player=FDJBDOAONLG.MLPIBOOODNN;
  var id=player?.AMPFPDCFKML?.FCCCAEMCIEL;
  return player==null||player.NJGELJHBCOF||string.IsNullOrWhiteSpace(id)||FDJBDOAONLG.FNILOFPFKJE==null
   ||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(id,out var power)||power==null?null:id;
 }
 public static bool HasStrategyFaction()=>StrategyFaction()!=null;
 static int SpendableStrategy(GCABJCKPBLL f){
  int points=f.LOJDPCMEOKM;
  if(UnlimitedPlayerStrategy?.Value==true||string.IsNullOrEmpty(f.GOFNAOOIJBI)||f.GOFNAOOIJBI!=ManualFaction||f.GOFNAOOIJBI!=StrategyFaction())return points;
  return Math.Max(0,Math.Max(0,points)-(PlayerStrategyReserve?.Value??100));
 }
 void ConfigureStatecraft(){
  PlayerStrategyReserve=Config.Bind("Statecraft","PlayerStrategyReserve",100,new ConfigDescription("Strategy points reserved for manual use in the player faction.",new AcceptableValueRange<int>(1,999999)));
  UnlimitedPlayerStrategy=Config.Bind("Statecraft","UnlimitedPlayerStrategy",false,"Allow player-faction AI to use the reserved points too.");
  statecraft=Config.Bind("Statecraft","Enabled",true,"Situational statecraft for factions with delegated AI cities, using native strategy effects and travelling missions.");
  autoStrategies=Config.Bind("Statecraft","Strategies",true,"Use understood beneficial national/city strategies for actual needs; preserve native unlocks, costs, upkeep and cooldowns.");
  autoDiplomacy=Config.Bind("Statecraft","Diplomacy",true,"Send native ceasefire, allied aid or shared-enemy alliance proposals. Acceptance is decided by the game. No automatic concessions or treaty breaking.");
  autoSchemes=Config.Bind("Statecraft","Schemes",true,"Use native rescue, hostile officer raids and espionage with shared mission limits. Preserve research, governors and defense duties.");
 }
 static bool DayReady(string key,double days,bool commit=false){
  double now=FDJBDOAONLG.PLOCBFJAEHB;
  if(double.IsNaN(now)||double.IsInfinity(now))return false;
  if(statecraftDays.TryGetValue(key,out double then)&&now>=then&&now-then<days)return false;
  if(commit)statecraftDays[key]=now;return true;
 }
 static List<DPEPLODJFLG> StateCities(GCABJCKPBLL f){
  var list=new List<DPEPLODJFLG>();var native=f.LHGKFIOICMM();
  if(native!=null)foreach(var c in native)if(Eligible(c,out var owner)&&owner.Pointer==f.Pointer)list.Add(c);
  return list;
 }
 static bool StateBorder(DPEPLODJFLG c,GCABJCKPBLL f){if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n?.AMPFPDCFKML!=null&&War(f,n.AMPFPDCFKML.FCCCAEMCIEL))return true;return false;}
 static bool IncomingHostile(DPEPLODJFLG c,GCABJCKPBLL f){
  if(c.NPKOEOFGNCK())return true;
  if(JCCFMNEPIHL.NHMPIFHGAEK!=null)foreach(var kv in JCCFMNEPIHL.NHMPIFHGAEK){var t=kv.Value;if(t&&t.m_targetCity==c.GNBJMIDPNMF&&War(f,t.m_belongPower))return true;}
  return false;
 }
 static StatecraftPolicy.Needs StateNeeds(List<DPEPLODJFLG> cities,GCABJCKPBLL f){var n=new StatecraftPolicy.Needs();foreach(var _ in StateNeedsSteps(cities,f,n)){}return n;}
 static IEnumerable<bool> StateNeedsSteps(List<DPEPLODJFLG> cities,GCABJCKPBLL f,StatecraftPolicy.Needs n){
  int probes=0;n.Money=f.HEJGKKKAHMB<ResearchReserve?1:0;n.Growth=cities.Count>0;
  foreach(var c in cities){
   yield return false;if(!CurrentFaction(f))yield break;if(c?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)continue;
   n.Food|=FoodEmergency(c);n.Front|=StateBorder(c,f)||IncomingHostile(c,f);
   n.Security=Math.Max(n.Security,Math.Clamp((60-c.EMGMHODBFIA(f.GOFNAOOIJBI))/60d,0,1));
   n.Popular=Math.Max(n.Popular,Math.Clamp((60-c.OACPGDMDHGH())/60d,0,1));
   n.Troops+=c.AMPFPDCFKML.PBJLDMLAPFH?.Count??0;
   if(c.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&a.CMHBAAEHCPF>0&&a.CMHBAAEHCPF<LAOCCPECILG.ELJOEEEBFDI)n.Recovery=true;
   if(c.KMPECJMDLEB!=null)foreach(var h in c.KMPECJMDLEB.ToArray()){if(probes++%8==0){yield return false;if(!CurrentFaction(f))yield break;}if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&!h.NJGELJHBCOF){
    n.Officers++;n.Explore|=h.NDCPPOJGCEL&&h.HGJDKKPPEKO?.DEDODPGACMI==DOAHFMMBMJC.Explore;
    n.Diplomacy|=h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.Diplomacy||h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.StartDiplomacy;
   }
   }
   yield return false;if(!CurrentFaction(f))yield break;
   foreach(var x in ReadGoals(c).Needs){double deficit=Math.Min(1,x.Value.Missing/Math.Max(1,x.Value.Target));
    if(x.Key=="money"||x.Key=="commerce")n.Money=Math.Max(n.Money,deficit);
    if(x.Key=="security")n.Security=Math.Max(n.Security,deficit);
    if(x.Key=="popular")n.Popular=Math.Max(n.Popular,deficit);
   }
   if(c.EDENKMNBOCG!=null)foreach(var d in c.EDENKMNBOCG.ToArray())if(d?.FHEGCDAKJMK!=null)foreach(var b in d.FHEGCDAKJMK.ToArray()){if(probes++%8==0){yield return false;if(!CurrentFaction(f))yield break;}if(b!=null&&!Completed(b))n.Building=true;}
  }
  if(f.ICIPFONAGCC!=null)foreach(var r in f.ICIPFONAGCC)if((r.Value?.KMPECJMDLEB?.Count??0)>0)n.Research=true;
  n.NeedOfficers=n.Officers<cities.Count*8+n.Troops;
 }
 static bool StrategyDominates(BFDKMDIGFBB next,BFDKMDIGFBB old){
  if(next==null||old==null||next.GNBJMIDPNMF==old.GNBJMIDPNMF||next.ALHLHDEFDIM!=old.ALHLHDEFDIM||next.JEHKKIHCNPA!=0||old.JEHKKIHCNPA!=0||next.BMKFKOMIODP!=0||old.BMKFKOMIODP!=0||next.HHOMNPNALFD!=0||old.HHOMNPNALFD!=0||next.KJIEAGGCDEN==null||old.KJIEAGGCDEN==null)return false;
  var n=new Dictionary<string,long>();var o=new Dictionary<string,long>();
  bool Read(BFDKMDIGFBB s,Dictionary<string,long> values){foreach(var e in s.KJIEAGGCDEN){
   if(e==null||(int)e.DEDODPGACMI<0||(int)e.DEDODPGACMI>47||e.AMAACNLFFKJ<0||e.AMAACNLFFKJ>1||e.JENFJDPMOJM<0||e.JENFJDPMOJM>1||StatecraftPolicy.Effect((int)e.DEDODPGACMI,e.LCLIOIIPGBA,new())<0)return false;
   string key=(int)e.DEDODPGACMI+":"+e.AMAACNLFFKJ+":"+e.JENFJDPMOJM;int kind=(int)e.DEDODPGACMI;long amount=e.LCLIOIIPGBA;
   if(kind==13||kind==17||kind==18||kind==19||kind==22||kind==27||kind==47)amount= -amount;
   values.TryGetValue(key,out long prior);values[key]=prior+amount;
  }return values.Count>0;}
  return Read(next,n)&&Read(old,o)&&o.All(e=>n.TryGetValue(e.Key,out long value)&&value>=e.Value)&&n.Any(e=>!o.TryGetValue(e.Key,out long value)||e.Value>value);
 }
 static int StrategyReplacement(GCABJCKPBLL f,BFDKMDIGFBB s){
  int found=-1;for(int i=0;i<f.HKGEOLGAFPF.Count;i++){var a=f.HKGEOLGAFPF[i];if(a?.ABFNAABEOGI?.ALHLHDEFDIM!=s.ALHLHDEFDIM)continue;
   if(found>=0||!StrategyDominates(s,a.ABFNAABEOGI))return -1;found=i;
  }return found;
 }
 static string StrategyBlock(GCABJCKPBLL f,BFDKMDIGFBB s){
  if(f.DEADJJAOADM!=null&&f.DEADJJAOADM.TryGetValue(s.GNBJMIDPNMF,out int cd)&&cd>0)return "native-cooldown:"+cd;
  if(f.HKGEOLGAFPF!=null)foreach(var a in f.HKGEOLGAFPF)if(a?.ABFNAABEOGI!=null){
   if(a.ABFNAABEOGI.GNBJMIDPNMF==s.GNBJMIDPNMF)return "already-active";
   if(a.ABFNAABEOGI.ALHLHDEFDIM==s.ALHLHDEFDIM&&StrategyReplacement(f,s)<0)return "active-family:"+a.ABFNAABEOGI.GNBJMIDPNMF;
  }
  if(f.HKGEOLGAFPF!=null&&StrategyReplacement(f,s)>=0)return null;
  return !DayReady("strategy:"+f.GOFNAOOIJBI+":"+s.ALHLHDEFDIM,Math.Max(7,s.HHOMNPNALFD))?"family-retry-interval":null;
 }
 static bool ActiveStrategy(GCABJCKPBLL f,BFDKMDIGFBB s)=>StrategyBlock(f,s)!=null;
 static long StrategyUpkeep(GCABJCKPBLL f,BFDKMDIGFBB s,long upkeep){int old=StrategyReplacement(f,s);return old<0?upkeep:Math.Max(0,upkeep-Math.Max(0,f.HKGEOLGAFPF[old].ABFNAABEOGI.ONDLDJDFKLE));}
 static bool TryStateStrategy(GCABJCKPBLL f,List<DPEPLODJFLG> cities){bool done=false;foreach(bool step in StateStrategySteps(f,cities))done|=step;return done;}
 static string StrategyTarget(BFDKMDIGFBB s,GCABJCKPBLL f,List<DPEPLODJFLG> cities){
  bool targeted=false,friendly=false,hostile=false;
  foreach(var e in s.KJIEAGGCDEN)if(e!=null&&(int)e.DEDODPGACMI>=100){targeted=true;if((int)e.DEDODPGACMI==108)friendly=true;else hostile=true;}
  if(!targeted)return "";if(friendly&&hostile)return null;
  string best=null;double score=double.NegativeInfinity;
  foreach(var kv in f.LJLGEILIFKP){
   if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(kv.Key,out var other)||other==null||kv.Key==f.GOFNAOOIJBI)continue;
   if(friendly){if(kv.Value?.PAEABACMIMN!=EENMIPKGEJO.Ally)continue;}else if(!War(f,kv.Key)||!cities.Any(c=>Eligible(c,out _)&&AttackPermission(c,f,c.AMPFPDCFKML.LDLIJCDHLGO,kv.Key)))continue;
   double value=0;foreach(var c in cities)if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n?.AMPFPDCFKML?.FCCCAEMCIEL==kv.Key)value+=100;
   foreach(var t in AttackTeams())if(t&&t.m_belongPower==kv.Key&&cities.Any(c=>c.GNBJMIDPNMF==t.m_targetCity))value+=1000+Math.Max(0,t.GetSoldierNum(false))/1000d;
   if(value>score){best=kv.Key;score=value;}
  }return best;
 }
 static IEnumerable<bool> StateStrategySteps(GCABJCKPBLL f,List<DPEPLODJFLG> cities)=>StateStrategyBatchSteps(f,cities,false);
 static IEnumerable<bool> StateStrategyBatchSteps(GCABJCKPBLL f,List<DPEPLODJFLG> cities,bool batch){
  if(!autoStrategies.Value||!cities.Any(c=>StaffingDestination(c,f))||f.HKGEOLGAFPF==null||f.DEADJJAOADM==null)yield break;
  var needs=new StatecraftPolicy.Needs();foreach(var phase in StateNeedsSteps(cities,f,needs)){yield return phase;if(!CurrentFaction(f))yield break;}var options=TimedAI(f,"strategy-candidates",()=>f.BDBALJNGDMH(0));if(options==null)yield break;
  long upkeep=0;foreach(var a in f.HKGEOLGAFPF)if(a?.ABFNAABEOGI!=null)upkeep+=Math.Max(0,a.ABFNAABEOGI.ONDLDJDFKLE);
  int production=TimedAI(f,"strategy-production",()=>f.BIMEDMHINFP(false));BFDKMDIGFBB best=null;double value=0;string bestTarget="";var ranked=new List<(BFDKMDIGFBB Strategy,double Score,string Target)>();
  var rejected=new Dictionary<string,int>();var details=new List<string>();bool diagnostic=Gate("strategy-audit:"+f.GOFNAOOIJBI,30);int probes=0;
  var snapshot=new List<BFDKMDIGFBB>();foreach(var option in options)snapshot.Add(option);
  string candidate="none";
  void Reject(string why){rejected.TryGetValue(why,out int n);rejected[why]=n+1;if(diagnostic&&details.Count<80)details.Add(candidate+":"+why);}
  foreach(var s in snapshot){
   yield return false;if(!CurrentFaction(f))yield break;probes++;candidate=s==null?"null":s.GNBJMIDPNMF+"/"+s.DJCAONNAOAG?.JAKHMPMGKHB();
   if(s==null){Reject("null");continue;}
   if(s.DFAKOIJFDKN){Reject("native-ai-ban");continue;}
   string block=StrategyBlock(f,s);if(block!=null){Reject(block);continue;}
   if(s.KJIEAGGCDEN==null||s.KJIEAGGCDEN.Count==0){Reject("unsupported-effect");continue;}
   if(!StatecraftPolicy.Affordable(SpendableStrategy(f),s.AEMHJOAKNNJ,s.ONDLDJDFKLE,StrategyUpkeep(f,s,upkeep),production)){Reject("points-or-upkeep");continue;}
   double score=ScoreStrategy(s,needs,out string effectReason);
   if(score<=0){Reject(effectReason??"no-current-benefit");continue;}
   if(!StrategyCivicSafe(s,cities)){Reject("normal-city-growth-would-turn-negative");continue;}
   string target=StrategyTarget(s,f,cities);if(target==null){Reject("no-valid-strategy-target");continue;}
   score/=1+s.AEMHJOAKNNJ/100d+s.ONDLDJDFKLE/25d;
   ranked.Add((s,score,target));if(score>value){best=s;value=score;bestTarget=target;}
  }
  if(diagnostic)Note($"strategy-audit faction={f.GOFNAOOIJBI} points={f.LOJDPCMEOKM} upkeep={upkeep}/{production} candidates={options.Count} selected={best?.GNBJMIDPNMF??"none"} rejected=[{string.Join(";",details)}]");
  if(best==null){Note($"statecraft-no-strategy faction={f.GOFNAOOIJBI} points={f.LOJDPCMEOKM} candidates={options.Count} upkeep={upkeep}/{production} food={needs.Food} front={needs.Front} research={needs.Research} building={needs.Building} moneyNeed={needs.Money:F2} blocked=[{string.Join(",",rejected.Select(k=>k.Key+"="+k.Value))}]");yield break;}
  // Rank once; commit independently. A stale/failed best candidate must not
  // stop all other beneficial strategies. No effect/cost/cooldown is bypassed.
  ranked.Sort((a,b)=>b.Score.CompareTo(a.Score));int committed=0;
  foreach(var choice in ranked){
   best=choice.Strategy;value=choice.Score;bestTarget=choice.Target;
   yield return false;if(!CurrentFaction(f)||!autoStrategies.Value)yield break;
   string abort=null;
   var current=TimedAI(f,"strategy-revalidate",()=>f.BDBALJNGDMH(0));bool eligible=false;
   if(current!=null)foreach(var row in current)if(row?.Pointer==best.Pointer){eligible=true;break;}
   if(!eligible||best.DFAKOIJFDKN)abort="native-eligibility-changed";
   else abort=StrategyBlock(f,best);
   // Pure benefits have a positive baseline even without a current deficit.
   // Refresh costly census only for actual tradeoffs, not for every buff.
   var freshNeeds=needs;bool tradeoff=false;
   foreach(var effect in best.KJIEAGGCDEN)if(effect!=null&&(int)effect.DEDODPGACMI<100&&StatecraftPolicy.Effect((int)effect.DEDODPGACMI,effect.LCLIOIIPGBA,needs)<0)tradeoff=true;
   if(abort==null&&tradeoff){freshNeeds=new();foreach(var phase in StateNeedsSteps(cities,f,freshNeeds)){yield return phase;if(!CurrentFaction(f))yield break;}}
   if(abort==null&&tradeoff){
    if(!autoStrategies.Value)yield break;
    current=TimedAI(f,"strategy-revalidate",()=>f.BDBALJNGDMH(0));eligible=false;
    if(current!=null)foreach(var row in current)if(row?.Pointer==best.Pointer){eligible=true;break;}
    if(!eligible||best.DFAKOIJFDKN)abort="native-eligibility-changed";else abort=StrategyBlock(f,best);
   }
   if(abort==null&&ScoreStrategy(best,freshNeeds,out _)<=0)abort="benefit-changed";
   InvalidatePlanningReads();
   if(abort==null&&!StrategyCivicSafe(best,cities))abort="civic-safety-changed";
   if(abort==null&&StrategyTarget(best,f,cities)!=bestTarget)abort="target-changed";
   upkeep=0;foreach(var active in f.HKGEOLGAFPF)if(active?.ABFNAABEOGI!=null)upkeep+=Math.Max(0,active.ABFNAABEOGI.ONDLDJDFKLE);
   production=TimedAI(f,"strategy-production",()=>f.BIMEDMHINFP(false));
   if(abort==null&&!StatecraftPolicy.Affordable(SpendableStrategy(f),best.AEMHJOAKNNJ,best.ONDLDJDFKLE,StrategyUpkeep(f,best,upkeep),production))abort="budget-changed";
   if(abort!=null){if(diagnostic)Note($"strategy-commit-block faction={f.GOFNAOOIJBI} id={best.GNBJMIDPNMF} reason={abort}");continue;}
   if(!cities.Any(c=>StaffingDestination(c,f)))yield break;
   int before=f.LOJDPCMEOKM;KDJHEEIIEAM pending=null;
   if(best.JEHKKIHCNPA==0||best.BMKFKOMIODP>0)pending=KDJHEEIIEAM.ALDDOHJIKJL(best,false);
   if((best.JEHKKIHCNPA==0||best.BMKFKOMIODP>0)&&pending==null){Note($"strategy-commit-block faction={f.GOFNAOOIJBI} id={best.GNBJMIDPNMF} reason=native-pending-allocation");continue;}
   if(pending!=null){pending.BKLGMFLENJD=bestTarget;pending.OBCCEJPMFHE=f.GOFNAOOIJBI;}
   DayReady("strategy:"+f.GOFNAOOIJBI+":"+best.ALHLHDEFDIM,0,true);f.LOJDPCMEOKM-=best.AEMHJOAKNNJ;
   if(pending!=null){int replace=StrategyReplacement(f,best);string old=replace<0?null:f.HKGEOLGAFPF[replace].ABFNAABEOGI.GNBJMIDPNMF;
    f.HKGEOLGAFPF.Add(pending);if(replace>=0){f.CLFIAEMGKLO(replace);Note($"strategy-upgrade faction={f.GOFNAOOIJBI} old={old} new={best.GNBJMIDPNMF} nativeStop=true");}
   }else {best.KOHDBECLOIH(f.GOFNAOOIJBI,bestTarget,f.GOFNAOOIJBI);if(best.HHOMNPNALFD>0)f.DEADJJAOADM[best.GNBJMIDPNMF]=best.HHOMNPNALFD;}
   InvalidatePlanningReads();committed++;
   Report($"statecraft-strategy faction={f.GOFNAOOIJBI} id={best.GNBJMIDPNMF} points={before}->{f.LOJDPCMEOKM} upkeep={upkeep}+{best.ONDLDJDFKLE}/{production} score={value:F1} nativeEffect=true batch={batch}",()=>Record(f.GOFNAOOIJBI,"책략 실행",JClean(best.DJCAONNAOAG?.JAKHMPMGKHB(),"세력 책략")+" · "+before+" → "+f.LOJDPCMEOKM+"점"));yield return true;
   if(!batch||committed>=32)yield break;
  }
 }

 static bool MissionJob(CGDBHKICJEJ job)=>job==CGDBHKICJEJ.Diplomacy||job==CGDBHKICJEJ.StartDiplomacy||job==CGDBHKICJEJ.EndDiplomacy||job==CGDBHKICJEJ.Scheme||job==CGDBHKICJEJ.StartScheme||job==CGDBHKICJEJ.EndScheme;
 static List<COAEICEFHJA> ActiveMissions(GCABJCKPBLL f){
  var result=new List<COAEICEFHJA>();
  // Travelling officers can disappear from city rosters. Count the native
  // global registry, including after loading a save, not just local residents.
  if(OOAOLFDEOIM.DBFAOPOHEEP!=null)foreach(var kv in OOAOLFDEOIM.DBFAOPOHEEP){var h=kv.Value;
   if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&h.IPKIALENLGH!=null&&MissionJob(h.IPKIALENLGH.DEDODPGACMI))result.Add(h);
  }return result;
 }
 static bool SafeStateOfficer(DPEPLODJFLG c,COAEICEFHJA h)=>h?.AMPFPDCFKML!=null&&!ManualProtected(h)&&!h.NJGELJHBCOF&&(h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.None||h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.PrivateMilitary)
  &&h.GNBJMIDPNMF!=FDJBDOAONLG.NAOOFCELAOB&&h.GNBJMIDPNMF!=c.AMPFPDCFKML.FCCCAEMCIEL&&h.GNBJMIDPNMF!=c.AMPFPDCFKML.LDLIJCDHLGO&&h.GNBJMIDPNMF!=c.AMPFPDCFKML.BBDPNDGIEFN
  &&h.AMPFPDCFKML.GDOGLAMADHM==c.GNBJMIDPNMF&&h.AMPFPDCFKML.FCCCAEMCIEL==c.AMPFPDCFKML.FCCCAEMCIEL
  &&(h.HGJDKKPPEKO==null||h.HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.None||h.HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.Explore);
 static List<(DPEPLODJFLG City,COAEICEFHJA Hero)> StateOfficers(List<DPEPLODJFLG> cities,GCABJCKPBLL f){
  var result=new List<(DPEPLODJFLG City,COAEICEFHJA Hero)>();foreach(var step in StateOfficerSteps(cities,f,result,new())){}return result;
 }
 static IEnumerable<string> StateOfficerSteps(List<DPEPLODJFLG> cities,GCABJCKPBLL f,List<(DPEPLODJFLG City,COAEICEFHJA Hero)> result,List<COAEICEFHJA> missions){
  int probes=0;
  foreach(var h in OfficerRegistrySnapshot()){
   if(probes++%8==0)yield return "mission-registry";
   if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&h.IPKIALENLGH!=null&&MissionJob(h.IPKIALENLGH.DEDODPGACMI))missions.Add(h);
  }
  if(missions.Count>=2)yield break;
  foreach(var c in cities){yield return "mission-city";
   int home=0,away=missions.Count(h=>h.IPKIALENLGH.AMBCADBFLDK==c.GNBJMIDPNMF),researchers=0;
   if(c.KMPECJMDLEB!=null)foreach(var h in c.KMPECJMDLEB.ToArray()){yield return "mission-home";if(h?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||h.NJGELJHBCOF||h.IPKIALENLGH==null)continue;
    var job=h.IPKIALENLGH.DEDODPGACMI;if(MissionJob(job))continue;
    if(h.AMPFPDCFKML.GDOGLAMADHM!=c.GNBJMIDPNMF)continue;
    if(job==CGDBHKICJEJ.Technology)researchers++;if(job==CGDBHKICJEJ.None||job==CGDBHKICJEJ.Technology||job==CGDBHKICJEJ.PrivateMilitary)home++;
   }
   if(IncomingHostile(c,f)||FoodEmergency(c)||StatecraftPolicy.MissionSlots(home,researchers,away,StateBorder(c,f))==0)continue;
   var pool=c.OHMPACBIHCJ(1,false,true,false,false,false,false)?.ToArray();yield return "mission-pool-native";
   var candidates=(pool??Array.Empty<COAEICEFHJA>()).Concat(c.KMPECJMDLEB.ToArray().Where(h=>h?.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.PrivateMilitary)).GroupBy(h=>h.GNBJMIDPNMF).Select(g=>g.First());
   foreach(var h in candidates){yield return "mission-candidate";if(SafeStateOfficer(c,h))result.Add((c,h));}
  }
 }
 static DPEPLODJFLG AidSource(GCABJCKPBLL requester,GCABJCKPBLL ally){
  var all=ally.LHGKFIOICMM();if(all==null)return null;
  DPEPLODJFLG best=null;int strength=0;var ruler=OOAOLFDEOIM.LFADKEFAPMN(ally.GOFNAOOIJBI);
  foreach(var c in all){
   // Native AskForHelp identifies the ALLY'S source city, not the invaded
   // destination. Preserve its capital, frontier and ongoing defense.
   if(c?.AMPFPDCFKML==null||c.AMPFPDCFKML.FCCCAEMCIEL!=ally.GOFNAOOIJBI||c.GNBJMIDPNMF==ruler?.AMPFPDCFKML?.GDOGLAMADHM
    ||IncomingHostile(c,ally)||StateBorder(c,ally)||FoodEmergency(c)||(c.AMPFPDCFKML.PBJLDMLAPFH?.Count??0)<3
    ||!requester.ICFKADBHMMA(ally.GOFNAOOIJBI,c.GNBJMIDPNMF))continue;
   int power=Power(c);if(power>strength){best=c;strength=power;}
  }return best;
 }
 static bool TryStateDiplomacy(GCABJCKPBLL f,List<DPEPLODJFLG> cities,List<(DPEPLODJFLG City,COAEICEFHJA Hero)> pool)=>StateDiplomacyWithMissions(f,cities,pool,ActiveMissions(f));
 static bool StateDiplomacyWithMissions(GCABJCKPBLL f,List<DPEPLODJFLG> cities,List<(DPEPLODJFLG City,COAEICEFHJA Hero)> pool,List<COAEICEFHJA> missions){bool done=false;foreach(var phase in DiplomacySteps(f,cities,pool,missions))done|=phase=="diplomacy-commit";return done;}
 static IEnumerable<string> DiplomacySteps(GCABJCKPBLL f,List<DPEPLODJFLG> cities,List<(DPEPLODJFLG City,COAEICEFHJA Hero)> pool,List<COAEICEFHJA> missions){
  if(!autoDiplomacy.Value||pool.Count==0||f.HEJGKKKAHMB<ResearchReserve||f.LJLGEILIFKP==null)yield break;
  int wars=0;foreach(var rel in f.LJLGEILIFKP)if(rel.Value?.PAEABACMIMN==EENMIPKGEJO.War)wars++;
  double own=0;var allOwned=f.LHGKFIOICMM();if(allOwned!=null)foreach(var c in allOwned.ToArray()){yield return "diplomacy-own-power";if(c?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI)own+=Power(c);}
  bool attacked=cities.Any(c=>IncomingHostile(c,f));
  GCABJCKPBLL target=null;DPEPLODJFLG aid=null;IIDJKNAKBOM action=IIDJKNAKBOM.Wait;double score=0;
  var relations=new List<(string Key,JMNPJDHBFGC Value)>();foreach(var rel in f.LJLGEILIFKP)relations.Add((rel.Key,rel.Value));
  foreach(var rel in relations){yield return "diplomacy-relation";
   if(rel.Value==null||rel.Key==f.GOFNAOOIJBI||missions.Any(h=>h.IPKIALENLGH.CCGJKEPPCCN==rel.Key)||!DayReady("diplomacy:"+f.GOFNAOOIJBI+":"+rel.Key,5*DecisionDays(f.GOFNAOOIJBI))||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(rel.Key,out var other)||other==null)continue;
   var ruler=OOAOLFDEOIM.LFADKEFAPMN(other.GOFNAOOIJBI);if(ruler?.AMPFPDCFKML==null||ruler.NJGELJHBCOF)continue;
   bool shared=false;if(other.LJLGEILIFKP!=null)foreach(var enemy in f.LJLGEILIFKP)if(enemy.Value?.PAEABACMIMN==EENMIPKGEJO.War&&War(other,enemy.Key)){shared=true;break;}
   double enemyPower=0;var otherCities=other.LHGKFIOICMM();if(otherCities!=null)foreach(var c in otherCities.ToArray()){yield return "diplomacy-other-power";if(c?.AMPFPDCFKML?.FCCCAEMCIEL==other.GOFNAOOIJBI)enemyPower+=Power(c);}
   double v=StatecraftPolicy.Diplomacy((int)rel.Value.PAEABACMIMN,wars,shared,own,enemyPower,attacked);
   DPEPLODJFLG source=null;if(v>0&&rel.Value.PAEABACMIMN==EENMIPKGEJO.Ally){
    if(HomeFirst(other,AttackTeams()))continue;
    if(shared)v=325;
    var alliedCities=other.LHGKFIOICMM();int strength=0;
    if(alliedCities!=null)foreach(var c in alliedCities.ToArray()){
     yield return "diplomacy-aid-source";
     if(c?.AMPFPDCFKML?.FCCCAEMCIEL!=other.GOFNAOOIJBI||c.GNBJMIDPNMF==ruler.AMPFPDCFKML.GDOGLAMADHM||IncomingHostile(c,other)||StateBorder(c,other)||FoodEmergency(c)||(c.AMPFPDCFKML.PBJLDMLAPFH?.Count??0)<3||!f.ICFKADBHMMA(other.GOFNAOOIJBI,c.GNBJMIDPNMF))continue;
     int power=Power(c);if(power>strength){source=c;strength=power;}
    }
    if(source==null)continue;}
   if(v>score){score=v;target=other;aid=source;action=rel.Value.PAEABACMIMN==EENMIPKGEJO.War?IIDJKNAKBOM.StopWar:rel.Value.PAEABACMIMN==EENMIPKGEJO.Ally?IIDJKNAKBOM.AskForHelp:IIDJKNAKBOM.Ally1;}
  }
  if(target==null)yield break;
  var rulerCity=OOAOLFDEOIM.LFADKEFAPMN(target.GOFNAOOIJBI)?.AMPFPDCFKML?.GDOGLAMADHM;if(string.IsNullOrEmpty(rulerCity))yield break;
  (DPEPLODJFLG City,COAEICEFHJA Hero) envoy=default;double envoyScore=double.NegativeInfinity;
  foreach(var pair in pool){
   yield return "diplomacy-envoy";
   if(!SafeStateOfficer(pair.City,pair.Hero))continue;
   int travel=TimedAI(f,"diplomacy-native-route",()=>pair.Hero.MKJOFALBFLG(rulerCity,false));
   if(travel<=0||travel>90)continue;
   double value=pair.Hero.PKONJNOCFPN()/(1+travel/30d);if(value>envoyScore){envoy=pair;envoyScore=value;}
  }
  if(envoy.Hero==null)yield break;
  yield return "diplomacy-validate";
  if(!CurrentFaction(f)||f.HEJGKKKAHMB<ResearchReserve||!SafeStateOfficer(envoy.City,envoy.Hero)||!MissionCapacity(envoy.City,f)||!Eligible(envoy.City,out var owner)||owner.Pointer!=f.Pointer||IncomingHostile(envoy.City,f))yield break;
  if(!f.LJLGEILIFKP.TryGetValue(target.GOFNAOOIJBI,out var relation)||relation==null)yield break;
  var currentAction=relation.PAEABACMIMN==EENMIPKGEJO.War?IIDJKNAKBOM.StopWar:relation.PAEABACMIMN==EENMIPKGEJO.Ally?IIDJKNAKBOM.AskForHelp:IIDJKNAKBOM.Ally1;
  if(action!=currentAction||!DayReady("diplomacy:"+f.GOFNAOOIJBI+":"+target.GOFNAOOIJBI,5*DecisionDays(f.GOFNAOOIJBI)))yield break;
  if(aid!=null&&(HomeFirst(target,AttackTeams())||aid.AMPFPDCFKML?.FCCCAEMCIEL!=target.GOFNAOOIJBI||IncomingHostile(aid,target)||StateBorder(aid,target)||FoodEmergency(aid)||!f.ICFKADBHMMA(target.GOFNAOOIJBI,aid.GNBJMIDPNMF)))yield break;
  DayReady("diplomacy:"+f.GOFNAOOIJBI+":"+target.GOFNAOOIJBI,0,true);
  envoy.Hero.PGPOHNHKHLI(target.GOFNAOOIJBI,new DAMJCPDFIMD{DEDODPGACMI=action,HHDEKBPPBEO=aid?.GNBJMIDPNMF??""});
  Report($"statecraft-diplomacy faction={f.GOFNAOOIJBI} target={target.GOFNAOOIJBI} action={action} aidSource={aid?.GNBJMIDPNMF} envoy={envoy.Hero.GNBJMIDPNMF} job={envoy.Hero.IPKIALENLGH.DEDODPGACMI} started={MissionJob(envoy.Hero.IPKIALENLGH.DEDODPGACMI)} proposalOnly=true",()=>{if(MissionJob(envoy.Hero.IPKIALENLGH.DEDODPGACMI))Record(f.GOFNAOOIJBI,JDiplomacy(action.ToString())+" 제안",JHero(envoy.Hero.GNBJMIDPNMF)+" → "+JFaction(target.GOFNAOOIJBI));});yield return "diplomacy-commit";
 }
 static bool TryStateSpy(GCABJCKPBLL f,List<DPEPLODJFLG> cities,List<(DPEPLODJFLG City,COAEICEFHJA Hero)> pool)=>StateSpyWithMissions(f,cities,pool,ActiveMissions(f));
 static bool StateSpyWithMissions(GCABJCKPBLL f,List<DPEPLODJFLG> cities,List<(DPEPLODJFLG City,COAEICEFHJA Hero)> pool,List<COAEICEFHJA> missions){bool done=false;foreach(var phase in SpySteps(f,cities,pool,missions))done|=phase=="spy-commit";return done;}
 static IEnumerable<string> SpySteps(GCABJCKPBLL f,List<DPEPLODJFLG> cities,List<(DPEPLODJFLG City,COAEICEFHJA Hero)> pool,List<COAEICEFHJA> missions){
  if(!autoSchemes.Value||pool.Count==0)yield break;
  var targets=new Dictionary<string,DPEPLODJFLG>();foreach(var c in cities)if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)
   if(n?.AMPFPDCFKML!=null&&War(f,n.AMPFPDCFKML.FCCCAEMCIEL)&&!missions.Any(h=>h.IPKIALENLGH.ECGCOGKJHGL==n.GNBJMIDPNMF)&&DayReady("spy:"+f.GOFNAOOIJBI+":"+n.GNBJMIDPNMF,5*DecisionDays(f.GOFNAOOIJBI)))targets[n.GNBJMIDPNMF]=n;
  COAEICEFHJA actor=null;DPEPLODJFLG home=null,target=null;double best=0;
  foreach(var n in targets.Values)foreach(var pair in pool){yield return "spy-candidate";
   if(f.FCMJCOGCDFK.TryGetValue(pair.City.AMPFPDCFKML.LDLIJCDHLGO,out var governor)&&governor?.HJDLBLHKFGL==ALLNEMONIFJ.StopWar)continue;
   var h=pair.Hero;int travel=h.MKJOFALBFLG(n.GNBJMIDPNMF,false),ability=h.HCBEJENCMGL(MPIIMPCPOKJ.Spy);
   if(travel<=0||travel>90||ability<60)continue;double v=ability/(1+travel/10d);if(v>best){actor=h;home=pair.City;target=n;best=v;}
  }
  yield return "spy-validate";
  if(actor==null||!SafeStateOfficer(home,actor)||!MissionCapacity(home,f)||!Eligible(home,out var owner)||owner.Pointer!=f.Pointer||!War(f,target.AMPFPDCFKML.FCCCAEMCIEL)||IncomingHostile(home,f)||!DayReady("spy:"+f.GOFNAOOIJBI+":"+target.GNBJMIDPNMF,5*DecisionDays(f.GOFNAOOIJBI)))yield break;
  if(f.FCMJCOGCDFK.TryGetValue(home.AMPFPDCFKML.LDLIJCDHLGO,out var currentGovernor)&&currentGovernor?.HJDLBLHKFGL==ALLNEMONIFJ.StopWar)yield break;
  DayReady("spy:"+f.GOFNAOOIJBI+":"+target.GNBJMIDPNMF,0,true);
  actor.GFAAFMHINHF(target.GNBJMIDPNMF,"",MPIIMPCPOKJ.Spy,false);
  Report($"statecraft-spy faction={f.GOFNAOOIJBI} target={target.GNBJMIDPNMF} officer={actor.GNBJMIDPNMF} job={actor.IPKIALENLGH.DEDODPGACMI} started={MissionJob(actor.IPKIALENLGH.DEDODPGACMI)} nativeTravel=true",()=>{if(MissionJob(actor.IPKIALENLGH.DEDODPGACMI))Record(f.GOFNAOOIJBI,"첩보 파견",JHero(actor.GNBJMIDPNMF)+" → "+JCity(target.GNBJMIDPNMF));});yield return "spy-commit";
 }
 static IEnumerable<string> SafeMissionPhases(IEnumerable<string> phases){
  using(var it=phases.GetEnumerator())while(true){
   bool more=false,failed=false;try{more=it.MoveNext();}catch(Exception e){Error(e);failed=true;}
   if(failed){yield return "mission-error";yield break;}if(!more)yield break;yield return it.Current;
  }
 }
 static void TryStatecraft(MKDMPIHLAFE governor){
  if(governor!=null&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(governor.FCCCAEMCIEL,out var f)){if(schedulerOnline)ScheduleFaction(f);else TryFactionStatecraft(f);}
 }
 static void TryFactionStatecraft(GCABJCKPBLL f){foreach(var step in FactionStatecraftSteps(f)){} }
 static IEnumerable<string> FactionStatecraftSteps(GCABJCKPBLL f){
  if(statecraft?.Value!=true||!Ready()||f==null)yield break;
  if(!AIGate("statecraft:"+f.GOFNAOOIJBI,f.GOFNAOOIJBI,30)||!DayReady("statecraft:"+f.GOFNAOOIJBI,DecisionDays(f.GOFNAOOIJBI)))yield break;
  var cities=StateCities(f);var strategicCities=new List<DPEPLODJFLG>();var owned=f.LHGKFIOICMM();
  if(owned!=null)foreach(var c in owned)if(Eligible(c,out var owner)&&owner.Pointer==f.Pointer)strategicCities.Add(c);
  if(strategicCities.Count==0)yield break;
  var generation=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  DayReady("statecraft:"+f.GOFNAOOIJBI,0,true);TimedAI(f,"faction-census",()=>{AuditFaction(f,strategicCities);return true;});yield return "census";
  int started=0;
  for(int pass=0;pass<1;pass++){
   if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f))yield break;
   bool success=false;
   using(var scan=StateStrategyBatchSteps(f,strategicCities,true).GetEnumerator())while(true){
    bool more;try{more=scan.MoveNext();}catch(Exception e){Error(e);break;}if(!more)break;
    success|=scan.Current;if(scan.Current)started++;yield return scan.Current?"strategy-commit":"strategy-scan";
    if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f))yield break;
   }
   if(!success)break;
  }
  if(!CurrentFaction(f))yield break;
  ScheduleDiplomaticWork(f);
  Note($"statecraft-decision faction={f.GOFNAOOIJBI} eligibleCities={cities.Count} strategies={started} missions=independent-queue");
 }
 static void ScheduleDiplomaticWork(GCABJCKPBLL f){
  if(statecraft?.Value!=true||f==null)return;string key="diplomatic-work:"+f.GOFNAOOIJBI;
  if(DecisionDue(key,f.GOFNAOOIJBI,f.Pointer,"",false)&&work.Add(key,()=>DiplomaticWork(f).GetEnumerator()))DecisionDue(key,f.GOFNAOOIJBI,f.Pointer,"",true);
 }
 static IEnumerable<string> DiplomaticWork(GCABJCKPBLL f){
  if(!Ready()||!CurrentFaction(f)||statecraft?.Value!=true)yield break;
  var generation=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;var cities=StateCities(f);
  var pool=new List<(DPEPLODJFLG City,COAEICEFHJA Hero)>();var missions=new List<COAEICEFHJA>();
  foreach(var phase in StateOfficerSteps(cities,f,pool,missions)){
   yield return phase;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f))yield break;
  }
  if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f))yield break;
  int committed=0;int rotation=(int)Math.Floor((double)FDJBDOAONLG.PLOCBFJAEHB/Math.Max(1,DecisionDays(f.GOFNAOOIJBI)))%3;
  for(int stage=0;stage<5&&committed<3;stage++){
   int category=stage<2?stage:2+(stage-2+rotation)%3;
   pool.Clear();missions.Clear();foreach(var phase in StateOfficerSteps(cities,f,pool,missions)){yield return phase;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f))yield break;}
   IEnumerable<string> action=category==0?ActiveSchemeSteps(f,cities,pool,missions,true):category==1?CaptiveDiplomacySteps(f,pool,missions):category==2?DiplomacySteps(f,cities,pool,missions):category==3?ActiveSchemeSteps(f,cities,pool,missions,false):SpySteps(f,cities,pool,missions);
   foreach(var phase in SafeMissionPhases(action)){
    yield return phase;if(phase=="mission-error")yield break;
    if(phase=="diplomacy-commit"||phase=="scheme-commit"||phase=="spy-commit")committed++;
    if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f))yield break;
   }
  }
  Note($"diplomatic-assess faction={f.GOFNAOOIJBI} availableEnvoys={pool.Count} activeMissions={ActiveMissions(f).Count} committed={committed} categories=rescue,ransom,diplomacy,raid,spy");
 }
}
