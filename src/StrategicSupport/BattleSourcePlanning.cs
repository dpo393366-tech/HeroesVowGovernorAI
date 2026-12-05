using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
public sealed partial class StrategicSupport {
 // Topological rings only schedule cold work. Actual road ETA still ranks
 // each ring, and all permission/physical/corridor checks remain authoritative.
 static List<List<DPEPLODJFLG>> BattleRoadTiers(List<DPEPLODJFLG> sources,DPEPLODJFLG anchor){
  if(anchor==null)return new(){sources};
  var edges=new Dictionary<IntPtr,HashSet<IntPtr>>();
  void Link(IntPtr a,IntPtr b){if(!edges.TryGetValue(a,out var set))edges[a]=set=new();set.Add(b);}
  foreach(var pair in AKPDLMELHJO.GLCKKGJNMFO){var c=pair.Value;if(c?.PPDFGFECLKN==null)continue;foreach(var next in c.PPDFGFECLKN)if(next!=null){Link(c.Pointer,next.Pointer);Link(next.Pointer,c.Pointer);}}
  var depths=new Dictionary<IntPtr,int>{{anchor.Pointer,0}};var visit=new Queue<IntPtr>();visit.Enqueue(anchor.Pointer);
  while(visit.Count>0){var p=visit.Dequeue();if(!edges.TryGetValue(p,out var next))continue;foreach(var n in next)if(!depths.ContainsKey(n)){depths[n]=depths[p]+1;visit.Enqueue(n);}}
  return sources.GroupBy(c=>depths.TryGetValue(c.Pointer,out int d)?Math.Max(1,d):int.MaxValue).OrderBy(g=>g.Key).Select(g=>g.ToList()).ToList();
 }
 // One ordered pass survives frame boundaries. A rotating cursor must never
 // turn a farther city's completed quote into priority over a nearer source.
 static IEnumerable<string> BattleSourceSteps(BKEDHFGELMK w,BattleState state,int side,bool direct,GCABJCKPBLL f){
  var all=ProtectedCities(f);var anchor=w.OMPCBHNDCGN??JGPEBEJLCDM.OMNPCANJLCK(w.HBDCHNBAMFL);
  // A cold loaded battle must not wait for every distant route. Resolve ALL
  // direct road-neighbours first, sort by their validated road ETA, dispatch,
  // then evaluate the rest. This is an emergency tier, not a claim that an
  // unknown remote route is globally slower. Once warm, retain global ranking.
  string stamp=RoadPolicyStamp(f);bool cold=false;
  foreach(var city in all){string key=w.Pointer+":"+w.DJCAONNAOAG+":"+f.GOFNAOOIJBI+":"+city.GNBJMIDPNMF;if(!SavedBattleQuote(city,w,f,key,stamp,out _)){cold=true;break;}}
  var tiers=cold?BattleRoadTiers(all,anchor):new(){all};
  if(tiers.Count>1)Note($"battle-cold-local-first war={w.DJCAONNAOAG} faction={f.GOFNAOOIJBI} nearby={tiers[0].Count} remaining={all.Count-tiers[0].Count} tiers={tiers.Count} ranking=validated-road-eta-within-tier");
  foreach(var tier in tiers)foreach(var phase in BattleSourceBatch(w,state,side,direct,f,tier))yield return phase;
 }
 static IEnumerable<string> BattleSourceBatch(BKEDHFGELMK w,BattleState state,int side,bool direct,GCABJCKPBLL f,List<DPEPLODJFLG> sources){
  var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;var destination=w.HBDCHNBAMFL;string faction=f.GOFNAOOIJBI,foe=w.MALCGFIEDGL[1-side];
  bool Valid()=>Ready()&&CurrentFaction(f)&&AKPDLMELHJO.GLCKKGJNMFO?.Pointer==world&&battles.TryGetValue(w.Pointer,out var current)&&ReferenceEquals(current,state)&&w.DJCAONNAOAG==state.Name&&IsDirect(w)==direct&&w.MALCGFIEDGL!=null&&w.MALCGFIEDGL.Length==2&&w.MALCGFIEDGL[side]==faction&&w.MALCGFIEDGL[1-side]==foe&&BattleOpponent(f,w,side)&&Vector3.Distance(destination,w.HBDCHNBAMFL)<.01f&&Soldiers(w,0,direct)>0&&Soldiers(w,1,direct)>0;
  if(!Valid())yield break;
  RefreshBattleCorridors(AttackTeams());
  long routeStarted=Environment.TickCount64;int reused=0,computed=0;
  string roadStamp=RoadPolicyStamp(f);var routes=new Dictionary<string,double>();var skipped=new List<string>();
  // Finish the candidate batch before ranking. Pending is not unreachable.
  // Each native path/graph operation yields under the existing frame budget.
  foreach(var city in sources){
   yield return "source-route";if(!Valid())yield break;
   if(!DistributionCity(city,out var owner)||owner.Pointer!=f.Pointer)continue;
   string key=w.Pointer+":"+w.DJCAONNAOAG+":"+faction+":"+city.GNBJMIDPNMF;
   if(!SavedBattleQuote(city,w,f,key,roadStamp,out _)){computed++;
    foreach(var phase in BattleRouteQuote(city,w,f,key)){yield return phase;if(!Valid())yield break;}
   }
   else reused++;
   if(RoadPolicyStamp(f)!=roadStamp){state.Next=state.SideNext[side]=double.NegativeInfinity;Note($"battle-road-replan war={w.DJCAONNAOAG} faction={faction} reason=policy-changed-during-quotes");yield break;}
   if(battleRoutes.TryGetValue(key,out var quote)&&quote.Stamp==roadStamp&&double.IsFinite(quote.Eta))routes[city.GNBJMIDPNMF]=quote.Eta;
   else {skipped.Add(city.GNBJMIDPNMF+":unreachable-or-changed");RequestCorridorBreakthrough(city,w,f);}
  }
  Note($"battle-road-cache war={w.DJCAONNAOAG} faction={faction} reused={reused} calculated={computed} elapsedMs={Environment.TickCount64-routeStarted} next=rank-current-forces-by-road-eta");
  sources.RemoveAll(c=>!routes.ContainsKey(c.GNBJMIDPNMF));
  sources.Sort((a,b)=>{int n=routes[a.GNBJMIDPNMF].CompareTo(routes[b.GNBJMIDPNMF]);return n!=0?n:string.CompareOrdinal(a.GNBJMIDPNMF,b.GNBJMIDPNMF);});
  if(Gate("support-road-order:"+w.Pointer+":"+faction,10))Note($"battle-road-order war={w.DJCAONNAOAG} faction={faction} pending=0 ordered=[{string.Join(";",sources.Select(c=>c.GNBJMIDPNMF+":"+routes[c.GNBJMIDPNMF].ToString("F1")))}] excluded=[{string.Join(";",skipped)}] basis=validated-road-eta");
  skipped.Clear();int rank=0;
  foreach(var c in sources){
   yield return "source-decision";if(!Valid())yield break;
   if(RoadPolicyStamp(f)!=roadStamp){state.Next=state.SideNext[side]=double.NegativeInfinity;Note($"battle-road-replan war={w.DJCAONNAOAG} faction={faction} reason=ownership-or-passage-changed");yield break;}rank++;
   // No combat, troop, reservation or food snapshot is retained across yields.
   CleanMissions();var teams=AttackTeams();RefreshBattleCorridors(teams);var reserved=AttackReserved(teams);var loss=state.Loss[side];
   int own=Soldiers(w,side,direct),enemyCount=Soldiers(w,1-side,direct);double eta=routes[c.GNBJMIDPNMF];
   void Block(string why){skipped.Add(c.GNBJMIDPNMF+":"+why);if(Gate("battle-block:"+w.DJCAONNAOAG+":"+c.GNBJMIDPNMF+":"+why,30))Note($"battle-support-blocked war={w.DJCAONNAOAG} faction={faction} source={c.GNBJMIDPNMF} rank={rank} eta={eta:F1} reason={why}");}
   string sourceBlock=SupportSourceRules(c,teams,reserved,true);if(sourceBlock!=null){Block(sourceBlock);continue;}
   if(c.AMPFPDCFKML.FCCCAEMCIEL!=faction){Block("ownership-changed");continue;}
   if(eta>maxTravelSeconds.Value){Block("arrival-too-late");continue;}
   var friends=new List<ReinforcementTimeline.Wave>();var enemies=new List<ReinforcementTimeline.Wave>();
   foreach(var t in teams){
    if(t.m_warInfo!=null)continue;
    if(t.m_belongPower==faction&&Same(t.m_targetWarInfo,w)&&CorridorArrivalClear(t,w,f)){
     double at=Travel(t,w);if(at<=maxTravelSeconds.Value&&double.IsFinite(TeamArrival(t,w.HBDCHNBAMFL)))friends.Add(new(at,Math.Max(0,t.GetSoldierNum(false))));
    }else if(t.m_belongPower==foe&&(Same(t.m_targetWarInfo,w)||(w.OMPCBHNDCGN!=null&&t.m_targetCity==w.OMPCBHNDCGN.GNBJMIDPNMF))){
     double at=Travel(t,w);if(at<=maxTravelSeconds.Value&&double.IsFinite(TeamArrival(t,w.HBDCHNBAMFL)))enemies.Add(new(at,Math.Max(0,t.GetSoldierNum(false))));
    }
   }
   if(direct){friends.AddRange(TimedReserveWaves(w,side,maxTravelSeconds.Value));enemies.AddRange(TimedReserveWaves(w,1-side,maxTravelSeconds.Value));}
   double horizon=Math.Max(eta,Math.Min(eta+30,enemies.Count>0?enemies.Max(x=>x.At):eta));
   int need=ReinforcementTimeline.Need(own,enemyCount,loss.FriendlyLoss,loss.EnemyLoss,eta,horizon,friends,enemies,battleCoverage.Value,0,out string reason,out double hold);
   if(Gate("battle-relay:"+w.DJCAONNAOAG+":"+side+":"+c.GNBJMIDPNMF,15))Note($"battle-relay-forecast war={w.DJCAONNAOAG} faction={faction} source={c.GNBJMIDPNMF} eta={eta:F1} holdSeconds={hold:F1} need={need} friendlyWaves={friends.Count} enemyWaves={enemies.Count} reason={reason}");
   if(need<=0){Block(reason);continue;}
   double now=state.LastClock;state.Next=Math.Min(state.Next,now+BattleRetryDelay(assessSeconds.Value,JGPEBEJLCDM.LFNFDGLKAMD()));
   state.SideNext[side]=Math.Min(state.SideNext[side],now+DecisionInterval(faction,BattleRetryDelay(assessSeconds.Value,JGPEBEJLCDM.LFNFDGLKAMD())));
   var sent=DispatchBattle(c,w,side,need,eta,direct,teams,reserved,actual=>ReinforcementTimeline.Need(own,enemyCount,loss.FriendlyLoss,loss.EnemyLoss,actual,Math.Max(actual,horizon),friends,enemies,battleCoverage.Value,0,out _,out _)>0);
   if(!sent){Block("assembly-or-route-rejected");continue;}
   Note($"battle-support team={sent.m_id} sourceGovernor={c.AMPFPDCFKML.LDLIJCDHLGO} targetGovernor={w.OMPCBHNDCGN?.AMPFPDCFKML?.LDLIJCDHLGO} war={w.DJCAONNAOAG} faction={faction} source={c.GNBJMIDPNMF} own={own} enemy={enemyCount} lossPerSec={loss.FriendlyLoss:F1} enemyLossPerSec={loss.EnemyLoss:F1} etaEstimate={eta:F1} needSoldiers={need} sentSoldiers={sent.GetSoldierNum(false)} roadRank={rank} departureRequiresLeaveCity=true nearerResults=[{string.Join(";",skipped)}]");
   skipped.Add(c.GNBJMIDPNMF+":dispatched");
  }
 }
}
