using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport {
 static IEnumerable<string> CaptiveDiplomacySteps(GCABJCKPBLL f,List<(DPEPLODJFLG City,COAEICEFHJA Hero)> pool,List<COAEICEFHJA> missions){
  if(!autoDiplomacy.Value)yield break;
  if(pool.Count==0||f.HEJGKKKAHMB<ResearchReserve){if(Gate("ransom-block:"+f.GOFNAOOIJBI,30))Note($"ransom-blocked faction={f.GOFNAOOIJBI} reason={(pool.Count==0?"no-available-envoy":"treasury-reserve")} treasury={f.HEJGKKKAHMB} envoys={pool.Count}");yield break;}
  var captors=new List<GCABJCKPBLL>();foreach(var entry in FDJBDOAONLG.FNILOFPFKJE)if(entry.Value!=null&&entry.Key!=f.GOFNAOOIJBI)captors.Add(entry.Value);
  var candidates=new List<(GCABJCKPBLL Captor,COAEICEFHJA Captive,double Value)>();
  foreach(var other in captors){
   yield return "ransom-captor";if(!CurrentFaction(f))yield break;
   if(missions.Any(h=>h.IPKIALENLGH?.CCGJKEPPCCN==other.GOFNAOOIJBI)||!DayReady("ransom:"+f.GOFNAOOIJBI+":"+other.GOFNAOOIJBI,7))continue;
   var captured=other.DGHDHIGANGA(f.GOFNAOOIJBI);if(captured==null)continue;
   foreach(var h in captured.ToArray()){yield return "ransom-captive";if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&!CaptiveMissionPending(missions,h.GNBJMIDPNMF))candidates.Add((other,h,OfficerDeploymentPolicy.Talent(ReadOfficer(h),3)));}
  }
  foreach(var candidate in candidates.OrderByDescending(x=>x.Value)){
   string city=OOAOLFDEOIM.LFADKEFAPMN(candidate.Captor.GOFNAOOIJBI)?.AMPFPDCFKML?.GDOGLAMADHM;if(string.IsNullOrEmpty(city))continue;
   (DPEPLODJFLG City,COAEICEFHJA Hero) envoy=default;double score=double.NegativeInfinity;
   foreach(var p in pool){yield return "ransom-envoy";if(!CurrentFaction(f))yield break;if(!SafeStateOfficer(p.City,p.Hero))continue;
    int days=p.Hero.MKJOFALBFLG(city,false);if(days<=0||days>90)continue;double value=p.Hero.PKONJNOCFPN()/(1+days/10d);if(value>score){score=value;envoy=p;}
   }
   if(envoy.Hero==null)continue;
   var present=candidate.Captor.DGHDHIGANGA(f.GOFNAOOIJBI);
   if(!CurrentFaction(f)||f.HEJGKKKAHMB<ResearchReserve||present==null||!present.ToArray().Any(h=>h?.GNBJMIDPNMF==candidate.Captive.GNBJMIDPNMF)||!SafeStateOfficer(envoy.City,envoy.Hero)||!MissionCapacity(envoy.City,f)||CaptiveMissionPending(ActiveMissions(f),candidate.Captive.GNBJMIDPNMF))continue;
   DayReady("ransom:"+f.GOFNAOOIJBI+":"+candidate.Captor.GOFNAOOIJBI,0,true);
   envoy.Hero.PGPOHNHKHLI(candidate.Captor.GOFNAOOIJBI,new DAMJCPDFIMD{DEDODPGACMI=IIDJKNAKBOM.ReturnCaptive,HHDEKBPPBEO=candidate.Captive.GNBJMIDPNMF});
   Report($"ransom-request faction={f.GOFNAOOIJBI} captor={candidate.Captor.GOFNAOOIJBI} captive={candidate.Captive.GNBJMIDPNMF} envoy={envoy.Hero.GNBJMIDPNMF} job={envoy.Hero.IPKIALENLGH?.DEDODPGACMI} nativeProposal=true",()=>Record(f.GOFNAOOIJBI,"포로 반환 요청",JHero(candidate.Captive.GNBJMIDPNMF)+" · "+JFaction(candidate.Captor.GOFNAOOIJBI)));
   yield return "diplomacy-commit";yield break;
  }
 }
}
