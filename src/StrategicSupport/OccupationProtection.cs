using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport {
 // Resource coordination is faction-wide. Construction, appointments and
 // conquest retain their separate governor permissions.
 static bool DistributionCity(DPEPLODJFLG c,out GCABJCKPBLL f){
  f=null;var id=c?.AMPFPDCFKML?.FCCCAEMCIEL;
  return !string.IsNullOrEmpty(id)&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(id,out f)&&f!=null;
 }
 // All owned cities can receive assistance. Outbound troops require delegation.
 static bool SupportCity(DPEPLODJFLG c,GCABJCKPBLL f)=>f!=null&&!string.IsNullOrEmpty(f.GOFNAOOIJBI)&&c?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI;
 // No personal-toggle bypass: a player mayor or governor always stays manual.
 static string JurisdictionBlock(DPEPLODJFLG c,out GCABJCKPBLL f){
  f=null;var r=c?.AMPFPDCFKML;
  if(r==null||string.IsNullOrEmpty(r.FCCCAEMCIEL)||string.IsNullOrEmpty(r.LDLIJCDHLGO))return "no-faction-or-governor";
  if(FDJBDOAONLG.FNILOFPFKJE==null||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(r.FCCCAEMCIEL,out f)||f?.FCMJCOGCDFK==null)return "no-faction-record";
  if(r.LDLIJCDHLGO==FDJBDOAONLG.NAOOFCELAOB)return "player-personal-governor";
  if(r.BBDPNDGIEFN==FDJBDOAONLG.NAOOFCELAOB)return "player-personal-mayor";
  if(!f.FCMJCOGCDFK.TryGetValue(r.LDLIJCDHLGO,out var g)||g==null)return "no-governor-record";
  return g.FCCCAEMCIEL==r.FCCCAEMCIEL?null:"governor-faction-mismatch";
 }
 static bool StaffingDestination(DPEPLODJFLG c,GCABJCKPBLL f)=>f!=null&&JurisdictionBlock(c,out var owner)==null&&owner.Pointer==f.Pointer;
 static bool ManagedOfficer(COAEICEFHJA h,GCABJCKPBLL f)=>h?.AMPFPDCFKML?.FCCCAEMCIEL==f?.GOFNAOOIJBI&&f!=null
  &&AKPDLMELHJO.GLCKKGJNMFO!=null&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(h.AMPFPDCFKML.GDOGLAMADHM??"",out var c)&&StaffingDestination(c,f);
 // Public, side-effect-free compatibility predicate for scoped auto awards.
 public static bool AutomaticAwardEligible(COAEICEFHJA h)=>h?.AMPFPDCFKML!=null
  &&FDJBDOAONLG.FNILOFPFKJE!=null&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(h.AMPFPDCFKML.FCCCAEMCIEL??"",out var f)&&ManagedOfficer(h,f);
 static List<DPEPLODJFLG> ProtectedCities(GCABJCKPBLL f){var result=new List<DPEPLODJFLG>();var native=f.LHGKFIOICMM();if(native!=null)foreach(var c in native)if(SupportCity(c,f))result.Add(c);return result;}
 sealed class Occupation {public string Owner;public double Since;}
 static readonly Dictionary<string,Occupation> occupations=new();
 static int BorderTier(DPEPLODJFLG c,GCABJCKPBLL f){
  if(StateBorder(c,f)||IncomingHostile(c,f))return 3;
  if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&StateBorder(n,f))return 2;
  return 1;
 }
 static void ObserveOccupation(DPEPLODJFLG c){
  double day=FDJBDOAONLG.PLOCBFJAEHB;string owner=c.AMPFPDCFKML?.FCCCAEMCIEL??"";
  if(!occupations.TryGetValue(c.GNBJMIDPNMF,out var o))occupations[c.GNBJMIDPNMF]=new(){Owner=owner,Since=double.NegativeInfinity};
  else if(o.Owner!=owner){o.Owner=owner;o.Since=day;}
 }
 static bool OccupationVulnerable(DPEPLODJFLG c){
  double day=FDJBDOAONLG.PLOCBFJAEHB;string owner=c.AMPFPDCFKML?.FCCCAEMCIEL??"";
  if(!occupations.TryGetValue(c.GNBJMIDPNMF,out var o))occupations[c.GNBJMIDPNMF]=o=new(){Owner=owner,Since=double.NegativeInfinity};
  else if(o.Owner!=owner){o.Owner=owner;o.Since=day;}
  // Reconstruct vulnerability after loading, when capture history is absent.
  int locals=0;if(c.KMPECJMDLEB!=null)foreach(var h in c.KMPECJMDLEB)if(RelocationHome(h,c))locals++;
  return day>=o.Since&&day-o.Since<30||locals<=2&&string.IsNullOrEmpty(c.AMPFPDCFKML.BBDPNDGIEFN);
 }
}
