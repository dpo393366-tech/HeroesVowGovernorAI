using System;using System.Collections.Generic;using System.Linq;
public sealed partial class StrategicSupport {
 sealed class FailedCombatProbe {public string Signature,Reason,TargetOwner,TargetCity,SourceOwner;public double Day;public int Actual,Required;public AttackProbeCapacity Capacity;}
 static readonly Dictionary<string,FailedCombatProbe> failedCombatProbes=new();
 // Raw unit power is ONLY a home-retention budget. It cannot be compared to
 // commander-adjusted enemy power. Admission needs some safe raw surplus;
 // the native assembled team's GetCombatVal is the authoritative fight test.
 static string CombatProbeSignature(DPEPLODJFLG c,int required,List<Wo_DeployTeamCtrl> teams){
  return ProbeRosterSignature(c,required,AttackReserved(teams),HomeOfficers(c,teams));
 }
 static string ProbeRosterSignature(DPEPLODJFLG c,int required,HashSet<IntPtr> reserved,HashSet<string> officers){
  var owner=c.AMPFPDCFKML.FCCCAEMCIEL;
  var units=new List<string>();var seen=new HashSet<IntPtr>();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&!reserved.Contains(a.Pointer)&&seen.Add(a.Pointer))units.Add(a.Pointer+":"+a.CMHBAAEHCPF+":"+a.KCDPGJMNHBD()+":"+(int)a.HBNILBFAPJA);
  units.Sort(StringComparer.Ordinal);
  return c.Pointer+"|"+owner+"|"+c.AMPFPDCFKML.LDLIJCDHLGO+"|"+required+"|"+string.Join(",",units)+"|"+string.Join(",",officers.OrderBy(x=>x));
 }
 static bool CombatProbeReady(DPEPLODJFLG c,string target,int required,List<Wo_DeployTeamCtrl> teams){
  string key=c.GNBJMIDPNMF+"/"+target;if(!failedCombatProbes.TryGetValue(key,out var old))return true;
  bool cityTarget=target.StartsWith("city:",StringComparison.Ordinal);
  double day=FDJBDOAONLG.PLOCBFJAEHB;
  // Enemy estimates fluctuate daily. A still-insufficient roster must not be
  // regenerated merely because the required power changed by a few points.
  bool nowStrongEnough=old.Reason=="insufficient-attack-power"&&old.Actual>=required;
  bool ownerChanged=cityTarget&&old.TargetCity!=null&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(old.TargetCity,out var destination)&&(destination.AMPFPDCFKML?.FCCCAEMCIEL??"")!=old.TargetOwner;
  if(cityTarget&&old.Reason=="insufficient-attack-power"&&old.Capacity!=null&&!nowStrongEnough&&!ownerChanged&&day>=old.Day&&old.SourceOwner==c.AMPFPDCFKML.FCCCAEMCIEL){
   var capacity=ReadAttackProbeCapacity(c,teams);double estimate=old.Actual*(old.Capacity.Raw>0?(double)capacity.Raw/old.Capacity.Raw:0);
   bool commanderImproved=capacity.Slots>old.Capacity.Slots||capacity.Quality>=old.Capacity.Quality+Math.Max(5,old.Capacity.Quality*.1);
   bool improved=capacity.Raw>0&&(old.Capacity.Raw<=0||commanderImproved||estimate>=required||old.Actual<=0&&capacity.Raw>old.Capacity.Raw*1.1);
   if(!improved){
    if(Gate("attack-power-wait:"+key,30))Note($"attack-power-wait city={c.GNBJMIDPNMF} target={old.TargetCity} lastActualAdjusted={old.Actual} requiredAdjusted={required} estimatedAdjusted={estimate:F0} commandSlots={capacity.Slots} usableRaw={capacity.Raw} reason=insufficient-capability-unchanged elapsedDays={day-old.Day:F1} noArmyCreated=true");
    return false;
   }
   failedCombatProbes.Remove(key);Note($"attack-power-recheck city={c.GNBJMIDPNMF} target={old.TargetCity} estimatedAdjusted={estimate:F0} requiredAdjusted={required} reason={(commanderImproved?"commander-improved":"usable-power-improved")} actualValidationRequired=true");return true;
  }
  string signature=CombatProbeSignature(c,cityTarget?0:required,teams);
  if(day<old.Day||day-old.Day>=3*DecisionDays(c.AMPFPDCFKML.FCCCAEMCIEL)||signature!=old.Signature||nowStrongEnough||ownerChanged){failedCombatProbes.Remove(key);return true;}
  if(Gate("combat-probe-wait:"+key,30))Note($"combat-probe-wait city={c.GNBJMIDPNMF} target={target} requiredAdjusted={required} reason=same-failed-roster retryDay={old.Day+3*DecisionDays(c.AMPFPDCFKML.FCCCAEMCIEL)}");return false;
 }
 static void FailedProbe(DPEPLODJFLG c,string target,int required){
  if(failedCombatProbes.Count>=1024)failedCombatProbes.Clear();
  failedCombatProbes[c.GNBJMIDPNMF+"/"+target]=new(){Signature=CombatProbeSignature(c,target.StartsWith("city:",StringComparison.Ordinal)?0:required,AttackTeams()),Day=FDJBDOAONLG.PLOCBFJAEHB,Required=required};
 }
 static void FailedAttackProbe(DPEPLODJFLG c,DPEPLODJFLG target,int required,int actual,string reason){
  string key="city:"+target.Pointer;
  // A power miss uses the capability model below. Avoid building a second,
  // unused full-roster signature and a second world team census on dismissal.
  if(reason=="insufficient-attack-power"){
   if(failedCombatProbes.Count>=1024)failedCombatProbes.Clear();
   failedCombatProbes[c.GNBJMIDPNMF+"/"+key]=new(){Day=FDJBDOAONLG.PLOCBFJAEHB,Required=required};
  }else FailedProbe(c,key,required);
  var failed=failedCombatProbes[c.GNBJMIDPNMF+"/"+key];failed.Actual=actual;failed.Reason=reason;failed.TargetOwner=target.AMPFPDCFKML?.FCCCAEMCIEL??"";failed.TargetCity=target.GNBJMIDPNMF;failed.SourceOwner=c.AMPFPDCFKML.FCCCAEMCIEL;
  if(reason=="insufficient-attack-power")failed.Capacity=ReadAttackProbeCapacity(c,AttackTeams());
  Note($"attack-dispatch-rejected source={c.GNBJMIDPNMF} target={target.GNBJMIDPNMF} reason={reason} actualAdjusted={actual} requiredAdjusted={required} retry={(failed.Capacity!=null?"capability-change":(failed.Day+3*DecisionDays(c.AMPFPDCFKML.FCCCAEMCIEL)).ToString())} scope=this-city-this-target");
 }
 // Track changes to the force that can actually contribute. Routine recruitment
 // changes every unit's headcount and must not invalidate a large shortfall.
 // Negative admission only. Never issue an order from an estimate. An
 // unknown donor or a changed formation always gets a live native review.
 static readonly Dictionary<(IntPtr City,bool Hunt),(string Shape,long Raw,long Power,double Day)> formationSamples=new();
 static void RecordFormation(DPEPLODJFLG c,bool hunt,(string Shape,long Raw) roster,long actual){
  if(roster.Shape==null||actual<=0||roster.Raw<=0)return;
  if(formationSamples.Count>=512)formationSamples.Clear();
  formationSamples[(c.Pointer,hunt)]=(roster.Shape,roster.Raw,actual,FDJBDOAONLG.PLOCBFJAEHB);
 }
 static double RecentFormation(IntPtr city,bool hunt,(string Shape,long Raw) roster){
  if(!formationSamples.TryGetValue((city,hunt),out var old)||old.Shape!=roster.Shape)return double.PositiveInfinity;
  double age=FDJBDOAONLG.PLOCBFJAEHB-old.Day;
  if(age<0||age>=10||roster.Raw>old.Raw*1.1||roster.Raw<old.Raw*.9)return double.PositiveInfinity;
  return old.Power*Math.Max(1,(double)roster.Raw/old.Raw);
 }
 static bool KnownShortfall(IEnumerable<double> powers,long required){
  double sum=0;foreach(var value in powers){if(!double.IsFinite(value))return false;sum+=value;}
  return sum>0&&sum*1.25<required;
 }
 sealed class HuntFailure {
  public double Day;public long Actual;public string Policy;
  public readonly Dictionary<IntPtr,(string Shape,long Raw)> Sources=new();
 }
 static readonly Dictionary<string,HuntFailure> huntFailures=new();
 static (string Shape,long Raw) HuntReadiness(DPEPLODJFLG c,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved){
  return FormationRoster(c,reserved,HomeOfficers(c,teams));
 }
 static (string Shape,long Raw) FormationRoster(DPEPLODJFLG c,HashSet<IntPtr> reserved,HashSet<string> officers){
  var row=c.AMPFPDCFKML;long raw=0;var ids=new HashSet<IntPtr>();
  foreach(var a in row.PBJLDMLAPFH)if(a!=null&&!reserved.Contains(a.Pointer)&&Available(a)&&ids.Add(a.Pointer))raw+=Math.Max(0,a.KCDPGJMNHBD());
  var shape=row.FCCCAEMCIEL+"/"+row.LDLIJCDHLGO+"/"+string.Join(",",ids.OrderBy(p=>p.ToInt64()))+"/"+string.Join(",",officers.OrderBy(x=>x,StringComparer.Ordinal));
  return (shape,raw);
 }
 static bool HuntRetryNeeded(string key,int required,HuntFailure now){
  if(!huntFailures.TryGetValue(key,out var old))return true;
  double age=FDJBDOAONLG.PLOCBFJAEHB-old.Day;
  if(old.Policy!=now.Policy||age<0||age>=30||old.Actual==0&&age>=3||old.Actual>=required||old.Sources.Count!=now.Sources.Count)return true;
  double factor=1;
  foreach(var pair in now.Sources){
   if(!old.Sources.TryGetValue(pair.Key,out var before)||before.Shape!=pair.Value.Shape)return true;
   if(before.Raw<=0&&pair.Value.Raw>0)return true;
   if(before.Raw>0)factor=Math.Max(factor,(double)pair.Value.Raw/before.Raw);
  }
  // Near misses retain the original short retry. Far below the margin, a
  // different command group, a weaker target or sufficient growth reopens it.
  if(old.Actual*factor>=required||old.Actual*factor>=.8*required&&age>=3)return true;
  if(Gate("hunt-capacity:"+key,15))Note($"hunt-capacity-wait key={key} lastActual={old.Actual} required={required} growth={factor:F3} donors={now.Sources.Count} noArmyCreated=true");
  return false;
 }
 static void RememberHuntFailure(string key,HuntFailure now,long actual){
  if(huntFailures.Count>=1024)huntFailures.Clear();
  now.Day=FDJBDOAONLG.PLOCBFJAEHB;now.Actual=actual;huntFailures[key]=now;
 }
 static string HuntProbeKey(Wo_DeployTeamCtrl t)=>"raider:"+t.Pointer+":"+t.m_id;
}
