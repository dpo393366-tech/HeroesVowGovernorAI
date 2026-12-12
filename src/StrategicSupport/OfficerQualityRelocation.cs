using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport {
 static IEnumerable<string> OfficerQualitySteps(GCABJCKPBLL f){
  if(!rebalanceGarrisons.Value)yield break;
  var cities=ProtectedCities(f).Where(c=>StaffingDestination(c,f)).ToList();var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  if(cities.Count<2)yield break;
  bool Valid()=>CurrentFaction(f)&&AKPDLMELHJO.GLCKKGJNMFO?.Pointer==world;
  var registry=new List<COAEICEFHJA>();var moving=new HashSet<string>();int scanned=0;
  foreach(var h in OfficerRegistrySnapshot()){if(++scanned%16==0){yield return "officer-quality-roster";if(!Valid())yield break;}if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI)registry.Add(h);}
  foreach(var h in registry)if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.CityMove){moving.Add(h.IPKIALENLGH.AMBCADBFLDK??"");moving.Add(h.IPKIALENLGH.ECGCOGKJHGL??"");}
  foreach(var a in cities){
   yield return "officer-quality-source";if(!Valid())yield break;
   if(!StaffingDestination(a,f)||IncomingHostile(a,f)||moving.Contains(a.GNBJMIDPNMF))continue;
   var ah=registry.Where(h=>RelocationHome(h,a)).ToList();if(ah.Count<=Math.Max(3,OfficerDemand(a,f,a.AMPFPDCFKML.PBJLDMLAPFH?.Count??0)))continue;
   var ar=new List<OfficerBalancePolicy.Officer>();
   foreach(var h in ah){yield return "officer-quality-ability";if(!Valid())yield break;ar.Add(ReadOfficer(h));}
   var profileA=new OfficerBalancePolicy.Profile(ar,ar[0].Ability.Length);int at=BorderTier(a,f);
   foreach(var b in cities){
    yield return "officer-quality-target";if(!Valid())yield break;
    if(!StaffingDestination(b,f)||a.Pointer==b.Pointer||moving.Contains(b.GNBJMIDPNMF)||IncomingHostile(b,f))continue;
    int bt=BorderTier(b,f);if(bt<at)continue;
    var bh=registry.Where(h=>RelocationHome(h,b)).ToList();if(bh.Count<=Math.Max(3,OfficerDemand(b,f,b.AMPFPDCFKML.PBJLDMLAPFH?.Count??0)))continue;
    var br=new List<OfficerBalancePolicy.Officer>();
    foreach(var h in bh){yield return "officer-quality-ability";if(!Valid())yield break;br.Add(ReadOfficer(h));}
    var profileB=new OfficerBalancePolicy.Profile(br,br[0].Ability.Length);COAEICEFHJA give=null,take=null;double best=.025;
    var ac=new bool[ah.Count];var bc=new bool[bh.Count];
    for(int i=0;i<ah.Count;i++){yield return "officer-quality-eligibility";if(!Valid())yield break;ac[i]=AdministrativeCandidateIndexed(ah[i],a,cities,ah)&&CanGate("officer-balance:"+ah[i].GNBJMIDPNMF);}
    for(int i=0;i<bh.Count;i++){yield return "officer-quality-eligibility";if(!Valid())yield break;bc[i]=AdministrativeCandidateIndexed(bh[i],b,cities,bh)&&CanGate("officer-balance:"+bh[i].GNBJMIDPNMF);}int pairs=0;
    for(int i=0;i<ah.Count;i++)for(int j=0;j<bh.Count;j++){
     if(++pairs%8==0){yield return "officer-quality-pair";if(!Valid())yield break;}
     if(!ac[i]||!bc[j])continue;
     double gain=OfficerBalancePolicy.ExchangeGain(profileA,profileB,ar[i],br[j]);if(!double.IsFinite(gain))continue;
     double quality=OfficerDeploymentPolicy.Talent(ar[i],bt)-OfficerDeploymentPolicy.Talent(br[j],bt);
     // Higher tiers receive stronger commanders; equal tiers reduce imbalance.
     if(bt>at){if(quality<5)continue;gain=quality*(bt-at)/100d;}
     if(gain>best){best=gain;give=ah[i];take=bh[j];}
    }
    if(give==null)continue;
    var connected=new List<DPEPLODJFLG>();foreach(var phase in CapacityDestinationSteps(a,f,connected)){yield return phase;if(!Valid())yield break;}
    if(!connected.Any(c=>c.Pointer==b.Pointer))continue;
    if(give.MKJOFALBFLG(b.GNBJMIDPNMF,false)<=0||take.MKJOFALBFLG(a.GNBJMIDPNMF,false)<=0)continue;
    // Do not replace ah while ar still describes the original indexed roster.
    // A failed commit then continues to another target with the same ar.
    var freshA=new List<COAEICEFHJA>();var freshB=new List<COAEICEFHJA>();int freshCount=0;
    foreach(var h in OfficerRegistrySnapshot()){
     if(++freshCount%16==0){yield return "officer-quality-revalidate-roster";if(!Valid())yield break;}
     if(RelocationHome(h,a))freshA.Add(h);if(RelocationHome(h,b))freshB.Add(h);
    }
    if(!Valid()||freshA.Count<=Math.Max(3,OfficerDemand(a,f,a.AMPFPDCFKML.PBJLDMLAPFH?.Count??0))||freshB.Count<=Math.Max(3,OfficerDemand(b,f,b.AMPFPDCFKML.PBJLDMLAPFH?.Count??0))||IncomingHostile(a,f)||IncomingHostile(b,f)||!AdministrativeCandidateIndexed(give,a,cities,freshA)||!AdministrativeCandidateIndexed(take,b,cities,freshB))continue;
    if(!StaffingDestination(a,f)||!StaffingDestination(b,f))continue;
    bool first=false,second=false;
    try {
     give.HBEFCIIHEGK(b.GNBJMIDPNMF,0,false);first=give.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.CityMove&&give.IPKIALENLGH.ECGCOGKJHGL==b.GNBJMIDPNMF;
     if(first){take.HBEFCIIHEGK(a.GNBJMIDPNMF,0,false);second=take.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.CityMove&&take.IPKIALENLGH.ECGCOGKJHGL==a.GNBJMIDPNMF;}
    }finally{
     if(first||second){moving.Add(a.GNBJMIDPNMF);moving.Add(b.GNBJMIDPNMF);next["officer-balance:"+give.GNBJMIDPNMF]=next["officer-balance:"+take.GNBJMIDPNMF]=Environment.TickCount64+300000;}
     Report($"officer-quality-exchange a={a.GNBJMIDPNMF} tierA={at} b={b.GNBJMIDPNMF} tierB={bt} give={give.GNBJMIDPNMF} take={take.GNBJMIDPNMF} first={first} second={second} score={best:F3} independentOfTroops=true",()=>Civil(a,"교환 배치",JHero(give.GNBJMIDPNMF)+" ↔ "+JCity(b.GNBJMIDPNMF)+" "+JHero(take.GNBJMIDPNMF)));
    }
    if(first)break;
   }
  }
 }
}
