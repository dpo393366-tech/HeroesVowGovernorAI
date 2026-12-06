using System;using System.Collections.Generic;using System.Linq;using UnityEngine;using UnityEngine.AI;
public sealed partial class StrategicSupport {
 // Sorting quotes are yielded; commands still revalidate their route after
 // intervening captures or roster changes. Never rank by straight-line distance.
 static IEnumerable<string> RankCityRoutes(IEnumerable<DPEPLODJFLG> candidates,DPEPLODJFLG fixedCity,GCABJCKPBLL f,bool inbound,List<(DPEPLODJFLG City,double Length)> ranked){
  var generation=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  foreach(var c in candidates.ToArray()){
   yield return "rank-route-city";if(!CurrentFaction(f)||generation!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer)yield break;
   if(c==null||c.Pointer==fixedCity.Pointer)continue;var route=new RoutePlan();
   foreach(var phase in ReliefPathSteps(inbound?c.BKBGONADDJA:fixedCity.BKBGONADDJA,inbound?fixedCity.BKBGONADDJA:c.BKBGONADDJA,f,null,false,route)){yield return phase;if(!CurrentFaction(f)||generation!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer)yield break;}
   if(route.Success)ranked.Add((c,route.Length));
  }
  ranked.Sort((a,b)=>a.Length.CompareTo(b.Length));
 }
 static double CompleteMapLeg(Vector3 from,Vector3 to){
  if((from-to).sqrMagnitude<.000001f)return 0;
  if(!NavMesh.SamplePosition(from,out var a,5,NavMesh.AllAreas)||!NavMesh.SamplePosition(to,out var b,5,NavMesh.AllAreas))return double.PositiveInfinity;
  var path=new NavMeshPath();if(!NavMesh.CalculatePath(a.position,b.position,NavMesh.AllAreas,path)||path.status!=NavMeshPathStatus.PathComplete)return double.PositiveInfinity;
  var corners=path.corners;if(corners==null||corners.Length==0||Vector3.Distance(corners[corners.Length-1],b.position)>1)return double.PositiveInfinity;
  double length=0;for(int i=1;i<corners.Length;i++)length+=Vector3.Distance(corners[i-1],corners[i]);return length;
 }
 static double ArmyRemainingRoad(Wo_DeployTeamCtrl t,Vector3 target){
  double length=0;var pos=t.GetPosition();var path=t.m_listMovePos;
  if(path!=null&&path.Count>0){
   // These are the actual remaining navigation corners, not guessed waypoints.
   foreach(var corner in path){length+=Vector3.Distance(pos,corner);pos=corner;}
   // A partial/stale route must not invent a straight shortcut to its endpoint.
   return length+CompleteMapLeg(pos,target);
  }
  if(FDJBDOAONLG.FNILOFPFKJE.TryGetValue(t.m_belongPower,out var f)&&f!=null){
   var city=JGPEBEJLCDM.OMNPCANJLCK(target);string allowed=city!=null&&War(f,city.AMPFPDCFKML?.FCCCAEMCIEL)?city.GNBJMIDPNMF:null;
   return ReliefPath(pos,target,f,allowed,true,out _,out double road)?road:double.PositiveInfinity;
  }
  return CompleteMapLeg(pos,target);
 }
 sealed class SupplyQuote {public long Until;public double Eta;public Vector3 Destination;}
 static readonly Dictionary<string,SupplyQuote> supplyQuotes=new();
 static string SupplyQuoteKey(DPEPLODJFLG c,BKEDHFGELMK war,string faction)=>c.Pointer+":"+war.Pointer+":"+war.DJCAONNAOAG+":"+faction;
 static void StoreSupplyQuote(string key,SupplyQuote quote){
  // Evict one oldest entry, never invalidate every other battle's ranking.
  if(supplyQuotes.Count>=1024&&!supplyQuotes.ContainsKey(key)){
   string oldest=null;long until=long.MaxValue;foreach(var pair in supplyQuotes)if(pair.Value.Until<until){oldest=pair.Key;until=pair.Value.Until;}
   if(oldest!=null)supplyQuotes.Remove(oldest);
  }
  supplyQuotes[key]=quote;
 }
 static void RememberSupplyRoute(DPEPLODJFLG c,BKEDHFGELMK war,string faction,double eta)
  =>StoreSupplyQuote(SupplyQuoteKey(c,war,faction),new(){Until=Environment.TickCount64+(double.IsFinite(eta)?15000:5000),Eta=eta,Destination=war.HBDCHNBAMFL});
 static IEnumerable<string> SupplyQuoteSteps(DPEPLODJFLG c,BKEDHFGELMK war,GCABJCKPBLL f,string key){
  var route=new RoutePlan();var end=war.HBDCHNBAMFL;var name=war.DJCAONNAOAG;
  foreach(var phase in ReliefPathSteps(c.BKBGONADDJA,end,f,BattleTransitRegion(war,f),false,route)){yield return phase;if(!CurrentFaction(f)||c.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||war.DJCAONNAOAG!=name||Vector3.Distance(end,war.HBDCHNBAMFL)>.01f)yield break;}
  double speed=Wo_TransportTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI);double eta=route.Success&&speed>0?10+route.Length/speed:double.PositiveInfinity;
  StoreSupplyQuote(key,new(){Until=Environment.TickCount64+(double.IsFinite(eta)?15000:5000),Eta=eta,Destination=end});
 }
 static double SupplyRank(DPEPLODJFLG c,BKEDHFGELMK war,string faction){
  if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(faction,out var f)||f==null||FoodSpare(c,faction)<=0)return double.PositiveInfinity;
  string key=SupplyQuoteKey(c,war,faction);long now=Environment.TickCount64;
  bool same=supplyQuotes.TryGetValue(key,out var q)&&Vector3.Distance(q.Destination,war.HBDCHNBAMFL)<.01f;
  if(same&&q.Until>now)return q.Eta;
  if(schedulerOnline){
   work.Add("supply-route:"+key,()=>SupplyQuoteSteps(c,war,f,key).GetEnumerator());
   // Ranking is only a hint; dispatch AND delivery still validate a fresh native path.
   // A 15s refresh must not make a known nearby city disappear behind distant cities
   // just because hundreds of unrelated city jobs are ahead of its refresh.
   return same&&now-q.Until<=300000&&double.IsFinite(q.Eta)?q.Eta:double.PositiveInfinity;
  }
  foreach(var phase in SupplyQuoteSteps(c,war,f,key)){}return supplyQuotes.TryGetValue(key,out q)?q.Eta:double.PositiveInfinity;
 }
}
