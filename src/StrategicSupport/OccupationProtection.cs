using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport {
 // Resource coordination is faction-wide. Construction, appointments and
 // conquest retain their separate governor permissions.
 static bool DistributionCity(AFAGFHJONFJ c,out MKMOJNAJKJE f){
  f=null;var id=c?.LMPMNLLGOEC?.LMMNKIOAGLC;
  return !string.IsNullOrEmpty(id)&&NEINKOOBJIH.COCMABJFOFH.TryGetValue(id,out f)&&f!=null;
 }
 // Military aid keeps the whole faction scope, independently of delegation.
 static bool SupportCity(AFAGFHJONFJ c,MKMOJNAJKJE f)=>f!=null&&!string.IsNullOrEmpty(f.IBGCLCAIBOL)&&c?.LMPMNLLGOEC?.LMMNKIOAGLC==f.IBGCLCAIBOL;
 // No personal-toggle bypass: a player mayor or governor always stays manual.
 static string JurisdictionBlock(AFAGFHJONFJ c,out MKMOJNAJKJE f){
  f=null;var r=c?.LMPMNLLGOEC;
  if(r==null||string.IsNullOrEmpty(r.LMMNKIOAGLC)||string.IsNullOrEmpty(r.IPJHOOJBCKI))return "no-faction-or-governor";
  if(NEINKOOBJIH.COCMABJFOFH==null||!NEINKOOBJIH.COCMABJFOFH.TryGetValue(r.LMMNKIOAGLC,out f)||f?.ANMMMOIKLEG==null)return "no-faction-record";
  if(r.IPJHOOJBCKI==NEINKOOBJIH.OPIKIHPNCIP)return "player-personal-governor";
  if(r.BKENJPNKMGI==NEINKOOBJIH.OPIKIHPNCIP)return "player-personal-mayor";
  if(!f.ANMMMOIKLEG.TryGetValue(r.IPJHOOJBCKI,out var g)||g==null)return "no-governor-record";
  return g.LMMNKIOAGLC==r.LMMNKIOAGLC?null:"governor-faction-mismatch";
 }
 static bool StaffingDestination(AFAGFHJONFJ c,MKMOJNAJKJE f)=>f!=null&&JurisdictionBlock(c,out var owner)==null&&owner.Pointer==f.Pointer;
 static bool ManagedOfficer(CLAGKDECFID h,MKMOJNAJKJE f)=>h?.LMPMNLLGOEC?.LMMNKIOAGLC==f?.IBGCLCAIBOL&&f!=null
  &&MICGPAMNDKM.IJPKEMPIFIH!=null&&MICGPAMNDKM.IJPKEMPIFIH.TryGetValue(h.LMPMNLLGOEC.CNOMNBCPJDI??"",out var c)&&StaffingDestination(c,f);
 // Public, side-effect-free compatibility predicate for scoped auto awards.
 public static bool AutomaticAwardEligible(CLAGKDECFID h)=>h?.LMPMNLLGOEC!=null
  &&NEINKOOBJIH.COCMABJFOFH!=null&&NEINKOOBJIH.COCMABJFOFH.TryGetValue(h.LMPMNLLGOEC.LMMNKIOAGLC??"",out var f)&&ManagedOfficer(h,f);
 static List<AFAGFHJONFJ> ProtectedCities(MKMOJNAJKJE f){var result=new List<AFAGFHJONFJ>();var native=f.PJMLPLDPEIM();if(native!=null)foreach(var c in native)if(SupportCity(c,f))result.Add(c);return result;}
 sealed class Occupation {public string Owner;public double Since;}
 static readonly Dictionary<string,Occupation> occupations=new();
 static int BorderTier(AFAGFHJONFJ c,MKMOJNAJKJE f){
  if(StateBorder(c,f)||IncomingHostile(c,f))return 3;
  if(c.FKMKGNPFLFP!=null)foreach(var n in c.FKMKGNPFLFP)if(n?.LMPMNLLGOEC?.LMMNKIOAGLC==f.IBGCLCAIBOL&&StateBorder(n,f))return 2;
  return 1;
 }
 static void ObserveOccupation(AFAGFHJONFJ c){
  double day=NEINKOOBJIH.MIPFHCKDJOK;string owner=c.LMPMNLLGOEC?.LMMNKIOAGLC??"";
  if(!occupations.TryGetValue(c.OJPECMNINNA,out var o))occupations[c.OJPECMNINNA]=new(){Owner=owner,Since=double.NegativeInfinity};
  else if(o.Owner!=owner){o.Owner=owner;o.Since=day;}
 }
 static bool OccupationVulnerable(AFAGFHJONFJ c){
  double day=NEINKOOBJIH.MIPFHCKDJOK;string owner=c.LMPMNLLGOEC?.LMMNKIOAGLC??"";
  if(!occupations.TryGetValue(c.OJPECMNINNA,out var o))occupations[c.OJPECMNINNA]=o=new(){Owner=owner,Since=double.NegativeInfinity};
  else if(o.Owner!=owner){o.Owner=owner;o.Since=day;}
  // Reconstruct vulnerability after loading, when capture history is absent.
  int locals=0;if(c.ABJNKABKKJM!=null)foreach(var h in c.ABJNKABKKJM)if(RelocationHome(h,c))locals++;
  return day>=o.Since&&day-o.Since<30||locals<=2&&string.IsNullOrEmpty(c.LMPMNLLGOEC.BKENJPNKMGI);
 }
}
