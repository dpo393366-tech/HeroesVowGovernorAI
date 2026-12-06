using System;using System.Collections.Generic;using System.Linq;
public sealed partial class StrategicSupport {
 sealed class EmergencyBudget {public IntPtr City;public string Faction;public long Soldiers,Power;public readonly Dictionary<IntPtr,string> Wars=new();public readonly HashSet<int> Sent=new();}
 sealed class EmergencyContext {public DPEPLODJFLG City;public BKEDHFGELMK War;public double Eta;public bool HomeDefense;public EmergencyBudget Budget;public HashSet<string> Officers;}
 static readonly Dictionary<string,EmergencyBudget> emergencyBudgets=new();
 [ThreadStatic] static EmergencyContext emergencyContext;
 static bool EmergencyFor(DPEPLODJFLG c)=>emergencyContext!=null&&emergencyContext.City?.Pointer==c?.Pointer;
 static EmergencyBudget EmergencyBaseline(DPEPLODJFLG c,BKEDHFGELMK w,List<Wo_DeployTeamCtrl> teams,long men,long power){
  string key=c.GNBJMIDPNMF;string owner=c.AMPFPDCFKML.FCCCAEMCIEL;
  if(!emergencyBudgets.TryGetValue(key,out var b)||b.City!=c.Pointer||b.Faction!=owner||
    (!b.Wars.Any(p=>battles.TryGetValue(p.Key,out var s)&&s.Name==p.Value)&&!teams.Any(t=>t&&b.Sent.Contains(t.m_id)&&t.m_belongPower==owner)))
   emergencyBudgets[key]=b=new(){City=c.Pointer,Faction=owner};
  b.Soldiers=Math.Max(b.Soldiers,men);b.Power=Math.Max(b.Power,power);if(w!=null)b.Wars[w.Pointer]=w.DJCAONNAOAG;return b;
 }
 static bool DefendingOwnCity(BKEDHFGELMK w,string faction)=>w?.OMPCBHNDCGN?.AMPFPDCFKML?.FCCCAEMCIEL==faction
  &&w.MALCGFIEDGL?.Length==2&&w.MALCGFIEDGL[1]==faction;
 static double EmergencyFraction(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,double eta){
  // Potential border armies raise retention, but do not impose an impossible
  // sum-of-all-neighbours veto. Actual incoming attacks still prohibit lending.
  if(SafeInterior(c,f))return .10;
  var waves=CounterattackWaves(c,f,teams,out _);double first=waves.Count>0?waves.Min(w=>w.At):double.PositiveInfinity;
  double day=Math.Max(1,JGPEBEJLCDM.LFNFDGLKAMD());
  if(first<=2*day)return .6;
  // Only a confirmed threat to our own city may draw the larger reserve.
  // Keep a shared high-water mark across every wave and every besieged city.
  if(EmergencyFor(c)&&emergencyContext.HomeDefense){
   if(emergencyContext.War==null)return .35; // before contact, keep the physical backfill reserve
   return first<=eta?.30:.25;
  }
  return first<=eta?.5:.35;
 }
 static Wo_DeployTeamCtrl GenerateMarchRelief(DPEPLODJFLG source,DPEPLODJFLG target,GCABJCKPBLL f,int requested,double eta,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved){
  if(!SupportCity(source,f)||!SupportCity(target,f)||!DefenseThreat(target,f,teams)||SupportSourceRules(source,teams,reserved,true)!=null)return null;
  var previous=emergencyContext;
  try{emergencyContext=new(){City=source,Eta=eta,HomeDefense=true};return GenerateRelief(source,requested,target,teams,reserved);}finally{emergencyContext=previous;}
 }
 static Wo_DeployTeamCtrl GenerateEmergencyRelief(DPEPLODJFLG c,BKEDHFGELMK w,int requested,double eta,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved){
  return GenerateBattleRoster(c,w,requested,eta,teams,reserved,null);
 }
 static Wo_DeployTeamCtrl GenerateBattleRoster(DPEPLODJFLG c,BKEDHFGELMK w,int requested,double eta,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved,HashSet<string> officers){
  if(w==null||SupportSourceRules(c,teams,reserved,true)!=null)return null;
  var previous=emergencyContext;
  try {emergencyContext=new(){City=c,War=w,Eta=eta,Officers=officers,HomeDefense=DefendingOwnCity(w,c.AMPFPDCFKML.FCCCAEMCIEL)};return GenerateRelief(c,requested,w.OMPCBHNDCGN,teams,reserved);}
  finally{emergencyContext=previous;}
 }
}
