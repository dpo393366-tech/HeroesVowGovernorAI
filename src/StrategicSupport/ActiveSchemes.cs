using System;using System.Collections.Generic;using System.Linq;
public sealed partial class StrategicSupport {
 static bool MissionCapacity(DPEPLODJFLG city,GCABJCKPBLL f){
  if(!CurrentFaction(f)||!Eligible(city,out var owner)||owner.Pointer!=f.Pointer||IncomingHostile(city,f)||FoodEmergency(city))return false;
  int home=0,research=0;foreach(var h in city.KMPECJMDLEB.ToArray())if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&h.AMPFPDCFKML.GDOGLAMADHM==city.GNBJMIDPNMF&&!h.NJGELJHBCOF){
   var job=h.IPKIALENLGH?.DEDODPGACMI;if(job==CGDBHKICJEJ.None||job==CGDBHKICJEJ.Technology||job==CGDBHKICJEJ.PrivateMilitary)home++;if(job==CGDBHKICJEJ.Technology)research++;
  }
  int away=ActiveMissions(f).Count(h=>h.IPKIALENLGH.AMBCADBFLDK==city.GNBJMIDPNMF);
  return StatecraftPolicy.MissionSlots(home,research,away,StateBorder(city,f))>0;
 }
 static bool CaptiveMissionPending(List<COAEICEFHJA> missions,string captive){
  foreach(var h in missions){var job=h.IPKIALENLGH;if(job==null)continue;
   if(job.CCGJKEPPCCN==captive)return true;
   if(job.IAFEGBIAMID!=null)foreach(var p in job.IAFEGBIAMID)if(p?.DEDODPGACMI==IIDJKNAKBOM.ReturnCaptive&&p.HHDEKBPPBEO==captive)return true;
  }return false;
 }
 static bool SchemeTargetPresent(DPEPLODJFLG city,COAEICEFHJA target,GCABJCKPBLL f,MPIIMPCPOKJ kind){
  if(target?.AMPFPDCFKML==null||city?.AMPFPDCFKML==null||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(city.GNBJMIDPNMF,out var live)||live.Pointer!=city.Pointer)return false;
  if(kind==MPIIMPCPOKJ.Rescue)return city.AMPFPDCFKML.FCCCAEMCIEL!=f.GOFNAOOIJBI&&target.AMPFPDCFKML.FCCCAEMCIEL==f.GOFNAOOIJBI&&city.MGPAICLDMPP?.ToArray().Any(h=>h?.Pointer==target.Pointer)==true;
  return War(f,city.AMPFPDCFKML.FCCCAEMCIEL)&&target.AMPFPDCFKML.FCCCAEMCIEL==city.AMPFPDCFKML.FCCCAEMCIEL&&target.AMPFPDCFKML.GDOGLAMADHM==city.GNBJMIDPNMF&&!target.NJGELJHBCOF&&
   (target.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.None||target.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.Technology||target.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.PrivateMilitary)&&city.KMPECJMDLEB.ToArray().Any(h=>h?.Pointer==target.Pointer);
 }
 static IEnumerable<string> ActiveSchemeSteps(GCABJCKPBLL f,List<DPEPLODJFLG> cities,List<(DPEPLODJFLG City,COAEICEFHJA Hero)> pool,List<COAEICEFHJA> missions,bool rescue){
  if(!autoSchemes.Value||pool.Count==0)yield break;var kind=rescue?MPIIMPCPOKJ.Rescue:MPIIMPCPOKJ.Murder;
  var candidates=new List<(DPEPLODJFLG City,COAEICEFHJA Hero)>();
  var nearby=new HashSet<string>();foreach(var c in cities)if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n!=null)nearby.Add(n.GNBJMIDPNMF);
  var targets=new List<DPEPLODJFLG>();foreach(var entry in AKPDLMELHJO.GLCKKGJNMFO)if(entry.Value?.AMPFPDCFKML!=null)targets.Add(entry.Value);
  foreach(var city in targets){yield return "active-scheme-target-city";if(!CurrentFaction(f))yield break;
   if(city.AMPFPDCFKML.FCCCAEMCIEL==f.GOFNAOOIJBI||!rescue&&(!nearby.Contains(city.GNBJMIDPNMF)||!War(f,city.AMPFPDCFKML.FCCCAEMCIEL)))continue;
   var list=rescue?city.MGPAICLDMPP:city.KMPECJMDLEB;if(list==null)continue;
   foreach(var h in list.ToArray())if(SchemeTargetPresent(city,h,f,kind)&&!CaptiveMissionPending(missions,h.GNBJMIDPNMF)&&DayReady("active-scheme:"+f.GOFNAOOIJBI+":"+h.GNBJMIDPNMF,(rescue?2:5)*DecisionDays(f.GOFNAOOIJBI)))candidates.Add((city,h));
  }
  (DPEPLODJFLG City,COAEICEFHJA Hero) actor=default,victim=default;double best=double.NegativeInfinity;int eta=0;
  foreach(var target in candidates)foreach(var p in pool){
   yield return "active-scheme-candidate";if(!CurrentFaction(f))yield break;if(!SafeStateOfficer(p.City,p.Hero))continue;
   if(!rescue&&!AttackPermission(p.City,f,p.City.AMPFPDCFKML.LDLIJCDHLGO,target.City.AMPFPDCFKML.FCCCAEMCIEL))continue;
   int ability=p.Hero.HCBEJENCMGL(kind),days=p.Hero.MKJOFALBFLG(target.City.GNBJMIDPNMF,false);if(ability<60||days<=0||days>90)continue;
   // Prefer peaceful return requests when a rescue is relatively weak and
   // diplomacy is affordable. War, poverty or a skilled rescuer favors rescue.
   if(rescue&&autoDiplomacy.Value&&!War(f,target.City.AMPFPDCFKML.FCCCAEMCIEL)&&f.HEJGKKKAHMB>=ResearchReserve&&ability<75)continue;
   double value=(ability+OfficerDeploymentPolicy.Talent(ReadOfficer(target.Hero),3)*.3)/(1+days/15d);
   if(value>best){best=value;actor=p;victim=target;eta=days;}
  }
  yield return "active-scheme-validate";
  if(actor.Hero==null||!CurrentFaction(f)||!SafeStateOfficer(actor.City,actor.Hero)||!MissionCapacity(actor.City,f)||!SchemeTargetPresent(victim.City,victim.Hero,f,kind)||CaptiveMissionPending(ActiveMissions(f),victim.Hero.GNBJMIDPNMF))yield break;
  if(!rescue&&!AttackPermission(actor.City,f,actor.City.AMPFPDCFKML.LDLIJCDHLGO,victim.City.AMPFPDCFKML.FCCCAEMCIEL))yield break;
  string key="active-scheme:"+f.GOFNAOOIJBI+":"+victim.Hero.GNBJMIDPNMF;if(!DayReady(key,(rescue?2:5)*DecisionDays(f.GOFNAOOIJBI)))yield break;
  DayReady(key,0,true);actor.Hero.GFAAFMHINHF(victim.City.GNBJMIDPNMF,victim.Hero.GNBJMIDPNMF,kind,false);
  bool started=MissionJob(actor.Hero.IPKIALENLGH?.DEDODPGACMI??CGDBHKICJEJ.None);
  Report($"statecraft-active-scheme faction={f.GOFNAOOIJBI} kind={kind} city={victim.City.GNBJMIDPNMF} target={victim.Hero.GNBJMIDPNMF} officer={actor.Hero.GNBJMIDPNMF} etaDays={eta} started={started} nativeOutcome=true",()=>{if(started)Record(f.GOFNAOOIJBI,kind==MPIIMPCPOKJ.Rescue?"구출 시도":"암살 시도",JHero(actor.Hero.GNBJMIDPNMF)+" → "+JHero(victim.Hero.GNBJMIDPNMF));});
  if(started)yield return "scheme-commit";
 }
}
