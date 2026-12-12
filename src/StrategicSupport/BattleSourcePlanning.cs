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
  foreach(var phase in AlliedBattleSteps(w,state,side,direct,f))yield return phase;
 }
 // 원본 전투의 두 주력 세력은 그대로 둔다. 제3세력은 원본 도착 판정으로만 참전한다.
 static int AlliedSide(BKEDHFGELMK w,GCABJCKPBLL donor){
  if(w?.MALCGFIEDGL?.Length!=2||donor==null||WarSide(w,donor.GOFNAOOIJBI)>=0)return -1;
  for(int s=0;s<2;s++){
   string a=w.MALCGFIEDGL[s],e=w.MALCGFIEDGL[1-s];
   if(!string.IsNullOrEmpty(e)&&War(donor,e)&&Treaty(donor.GOFNAOOIJBI,a)&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(a,out var partner)&&War(partner,e))return s;
  }
  return -1;
 }
 static string ArmyBattleRegion(BKEDHFGELMK w,GCABJCKPBLL f){
  int s=AlliedSide(w,f);
  if(s<0)return BattleTransitRegion(w,f);
  var city=w.OMPCBHNDCGN??JGPEBEJLCDM.OMNPCANJLCK(w.HBDCHNBAMFL);
  return city?.AMPFPDCFKML?.FCCCAEMCIEL==w.MALCGFIEDGL[1-s]?city.GNBJMIDPNMF:null;
 }
 static bool AllyOrder(Wo_DeployTeamCtrl t)=>t&&!t.m_isPrivate&&!t.m_responseToPlayer&&!t.IsPlayerTeam()&&!t.IncludePlayer()&&!t.m_isEnterCity&&!ManualProtected(t)&&!OtherCampaignOrder(t)&&string.IsNullOrEmpty(t.m_targetCity);
 static bool AlliedTransit(Wo_DeployTeamCtrl t,BKEDHFGELMK w,int side=-1)=>missions.TryGetValue(t.Pointer,out var m)&&m.Partner!=null&&(side<0||side==m.Side)&&Same(w,m.War)&&ValidMission(m)&&AllyOrder(t)
   &&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(m.Faction,out var f)&&AlliedSide(w,f)==m.Side&&w.MALCGFIEDGL[m.Side]==m.Partner&&w.MALCGFIEDGL[1-m.Side]==m.Foe;
 static string AllyKey(Wo_DeployTeamCtrl t,BKEDHFGELMK w,int side)=>"local.heroesvow.governor/ally-battle/v1/"+string.Join("/",new[]{t.m_id.ToString(),t.m_belongPower,t.m_assembleCity,t.m_listHero?[0]?.GNBJMIDPNMF,w.DJCAONNAOAG,w.MALCGFIEDGL[side],w.MALCGFIEDGL[1-side]}.Select(x=>Uri.EscapeDataString(x??"")));
 static void EndAlly(Mission m){
  if(m?.Partner==null)return;
  if(m.Marker!=null)EONGLFEHIGF.EANNGHPLPOJ?.Remove(m.Marker);
  if(m.Team&&m.Team.m_id==m.Id&&Same(m.Team.m_warInfo,m.War))Report($"ally-battle-arrived team={m.Id} owner={m.Faction} ally={m.Partner} war={m.Name} side={m.Side}",()=>Military(m.Faction,"동맹전 합류",JTeam(m.Team)+" → "+JFaction(m.Partner)));
 }
 static void RestoreAlliedMarch(Wo_DeployTeamCtrl t,BKEDHFGELMK w){
  if(!t||t.m_warInfo!=null||!Same(t.m_targetWarInfo,w)||w?.MALCGFIEDGL?.Length!=2||WarSide(w,t.m_belongPower)>=0||missions.ContainsKey(t.Pointer)||!AllyOrder(t)||t.m_listHero==null||t.m_listHero.Count==0)return;
  for(int s=0;s<2;s++){
   string key=AllyKey(t,w,s);if(QueueRead(key)!=1)continue;
   missions[t.Pointer]=new(){Team=t,Id=t.m_id,Faction=t.m_belongPower,Source=t.m_assembleCity,Name=w.DJCAONNAOAG,War=w,Side=s,Partner=w.MALCGFIEDGL[s],Foe=w.MALCGFIEDGL[1-s],Marker=key,Direct=IsDirect(w),ReadyAt=battleClock};
   return;
  }
 }
 static bool WatchAlliedMarch(Mission m,bool force=false){
  if(m.Partner==null)return true;
  var t=m.Team;
  if(!ValidMission(m)||!AllyOrder(t)){EndAlly(m);missions.Remove(t.Pointer);return false;}
  if(!force&&!NativeOffenseDisabled()&&enabled.Value&&support.Value&&battleSupport.Value&&AlliedTransit(t,m.War)&&Soldiers(m.War,0,IsDirect(m.War))>0&&Soldiers(m.War,1,IsDirect(m.War))>0){
   double day=FDJBDOAONLG.PLOCBFJAEHB;
   if(day>=m.HomeCheck&&day-m.HomeCheck<.25&&Vector3.Distance(t.GetPosition(),m.War.HBDCHNBAMFL)>3)return true;
   m.HomeCheck=day;
   if(FDJBDOAONLG.FNILOFPFKJE.TryGetValue(m.Faction,out var f)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(m.Source,out var c)&&c?.AMPFPDCFKML!=null&&AttackPermission(c,f,c.AMPFPDCFKML.LDLIJCDHLGO,m.Foe)&&!HomeFirst(f,AttackTeams().Where(x=>x.Pointer!=t.Pointer).ToList()))return true;
  }
  EndAlly(m);missions.Remove(t.Pointer);Report($"ally-battle-recall team={m.Id} owner={m.Faction} ally={m.Partner} war={m.Name}",()=>Military(m.Faction,"동맹 지원 철수",JTeam(t)+" · "+JFaction(m.Partner)));
  if(t.m_deployState==BCLMBKEEEMG.Assemble){DismissSupport(t);return false;}
  t.ClearTarget(false);t.m_tmpTargetCity="";t.m_listMovePos?.Clear();t.EFKKOGLBEDJ?.Clear();
  var goal=new CampaignGoal{Id=m.Id,Faction=m.Faction,Goal=m.Source,Returning=true,CompletedOrder=true,ReliefHandoff=true};campaignGoals[t.Pointer]=goal;
  t.StartCamp();if(t&&t.m_id==m.Id)work.Add("campaign:"+m.Id,()=>SafePhases(RecoverCampaign(t,goal)).GetEnumerator());
  return false;
 }
 static IEnumerable<string> AlliedBattleSteps(BKEDHFGELMK w,BattleState state,int side,bool direct,GCABJCKPBLL partner){
  if(!support.Value||!battleSupport.Value||partner?.LJLGEILIFKP==null||w?.MALCGFIEDGL?.Length!=2||NativeOffenseDisabled())yield break;
  string ally=partner.GOFNAOOIJBI,foe=w.MALCGFIEDGL[1-side];var dest=w.HBDCHNBAMFL;var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  bool Live()=>Ready()&&enabled.Value&&support.Value&&battleSupport.Value&&CurrentFaction(partner)&&world==AKPDLMELHJO.GLCKKGJNMFO?.Pointer&&battles.TryGetValue(w.Pointer,out var cur)&&ReferenceEquals(cur,state)&&state.Name==w.DJCAONNAOAG&&IsDirect(w)==direct&&WarSide(w,ally)==side&&w.MALCGFIEDGL[1-side]==foe&&Vector3.Distance(dest,w.HBDCHNBAMFL)<.01f&&Soldiers(w,side,direct)>0&&Soldiers(w,1-side,direct)>0;
  if(!Live()||string.IsNullOrEmpty(foe))yield break;
  var donors=new List<GCABJCKPBLL>();
  foreach(var rel in partner.LJLGEILIFKP){
   if(rel.Value?.PAEABACMIMN!=EENMIPKGEJO.Ally||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(rel.Key,out var donor))continue;
   if(AlliedSide(w,donor)==side)donors.Add(donor);
   else if(Gate("ally-diplomacy:"+w.Pointer+":"+rel.Key+":"+side,30))Note($"ally-battle-hold owner={rel.Key} ally={ally} enemy={foe} war={state.Name} reason=side-or-treaty-or-common-enemy");
  }
  if(donors.Count==0&&Gate("ally-no-donor:"+w.Pointer+":"+side,30))Note($"ally-battle-review ally={ally} enemy={foe} war={state.Name} eligibleDonors=0");
  foreach(var f in donors){
   string id=f.GOFNAOOIJBI;
   bool Free()=>Live()&&CurrentFaction(f)&&AlliedSide(w,f)==side&&DayReady("ally-battle:"+id,5)&&!NativeOffenseDisabled();
   void Hold(string why){
    if(Gate("ally-hold:"+w.Pointer+":"+id+":"+why,30))Note($"ally-battle-hold owner={id} ally={ally} enemy={foe} war={state.Name} reason={why}");
   }
   if(!Free()){Hold("cooldown-or-context");continue;}
   var snapshot=AttackTeams();
   if(snapshot.Any(t=>t&&AlliedTransit(t,w,side)))yield break;
   if(HomeFirst(f,snapshot)){Hold("home-priority");continue;}
   string held="no-eligible-city";
   foreach(var c in ProtectedCities(f).OrderBy(x=>Vector3.Distance(dest,x.BKBGONADDJA)).Take(10)){
    yield return "ally-battle-source";if(!Free())break;
    if(!AidBase(c,f,foe))continue;
    held="route-or-source-changed";
    string stamp=RoadPolicyStamp(f);var route=new RoutePlan();
    foreach(var step in ReliefPathSteps(c.BKBGONADDJA,dest,f,ArmyBattleRegion(w,f),false,route)){yield return step;if(!Free())yield break;}
    if(!route.Success||stamp!=RoadPolicyStamp(f)||!AidBase(c,f,foe))continue;
    var teams=AttackTeams();RefreshBattleCorridors(teams);
    if(teams.Any(t=>t&&WarSide(w,t.m_belongPower)<0&&(Same(t.m_targetWarInfo,w)||Same(t.m_warInfo,w))&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(t.m_belongPower??"",out var x)&&AlliedSide(w,x)==side))yield break;
    if(HomeFirst(f,teams)){held="home-priority";break;}
    held="reserve-or-corridor";
    var reserved=AttackReserved(teams);if(!ViableSource(c,teams,reserved)||FirstCorridorBlock(route.Points,w,f)!=null)continue;
    long home=0;foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&!reserved.Contains(a.Pointer))home+=Math.Max(0,a.CMHBAAEHCPF);
    if(home<40000)continue;
    held="no-timely-need";
    var friends=new List<ReinforcementTimeline.Wave>();var enemies=new List<ReinforcementTimeline.Wave>();
    foreach(var u in teams){
     if(!u||u.m_warInfo!=null)continue;
     bool friend=u.m_belongPower==ally&&Same(u.m_targetWarInfo,w)&&CorridorArrivalClear(u,w,partner);
     if(!friend&&!(u.m_belongPower==foe&&(Same(u.m_targetWarInfo,w)||(w.OMPCBHNDCGN!=null&&u.m_targetCity==w.OMPCBHNDCGN.GNBJMIDPNMF))))continue;
     double at=Travel(u,w);if(at<=maxTravelSeconds.Value&&double.IsFinite(TeamArrival(u,dest)))(friend?friends:enemies).Add(new(at,Math.Max(0,u.GetSoldierNum(false))));
    }
    if(direct){friends.AddRange(TimedReserveWaves(w,side,maxTravelSeconds.Value));enemies.AddRange(TimedReserveWaves(w,1-side,maxTravelSeconds.Value));}
    var loss=state.Loss[side];
    int Need(double at)=>!double.IsFinite(at)||at>maxTravelSeconds.Value?0:ReinforcementTimeline.Need(Soldiers(w,side,direct),Soldiers(w,1-side,direct),loss.FriendlyLoss,loss.EnemyLoss,at,Math.Max(at,Math.Min(at+30,enemies.Count==0?at:enemies.Max(x=>x.At))),friends,enemies,battleCoverage.Value,0,out _,out _);
    int need=Need(route.Length/Math.Max(.01,Wo_DeployTeamCtrl.GetMoveSpeed(id,false))+mobilizeSeconds.Value);if(need<=0)continue;
    held="placement";if(!SupportPlacementReady(c,w))continue;
    held="assembly-or-final-check";
    long old=alliedMarchLimit;Wo_DeployTeamCtrl t;
    long limit=home/2;int request=Math.Max(1,(int)Math.Ceiling(Power(c)*Math.Min(.50,need/(double)home)));
    try{alliedMarchLimit=limit;t=GenerateSupport(c,request,teams,reserved);}finally{alliedMarchLimit=old;}
    if(!t)continue;
    int tid=t.m_id;
    try{
     if(t.m_belongPower!=id||!AllyOrder(t)||t.GetSoldierNum(false)<=0||t.GetSoldierNum(false)>limit||t.GetMorale()<40||t.GetMoveSpeed()<=0||!Free()||!AidBase(c,f,foe)||!ReliefPath(c.BKBGONADDJA,dest,f,ArmyBattleRegion(w,f),false,out var road,out var length)||FirstCorridorBlock(road,w,f)!=null){DismissSupport(t);continue;}
     double eta=length/t.GetMoveSpeed()+Math.Max(mobilizeSeconds.Value,Math.Max(0,t.GetLeftAssembleDay())*JGPEBEJLCDM.LFNFDGLKAMD());
     if(Need(eta)<=0||!RelayFoodSafe(t,c,eta)){DismissSupport(t);continue;}
     t.m_targetCity="";t.m_isEnterCity=false;t.m_targetWarInfo=w;
     var m=new Mission{Team=t,Id=tid,Faction=id,Partner=ally,Foe=foe,Source=c.GNBJMIDPNMF,War=w,Name=state.Name,Side=side,Direct=direct,ReadyAt=battleClock+mobilizeSeconds.Value,PlannedRoad=new(road)};
     missions[t.Pointer]=m;
     if(EONGLFEHIGF.EANNGHPLPOJ!=null&&t.m_listHero!=null&&t.m_listHero.Count>0){m.Marker=AllyKey(t,w,side);QueueWrite(m.Marker,1);}
     if(!t.gameObject.activeSelf)t.gameObject.SetActive(true);
     if(direct&&!t.gameObject.activeInHierarchy&&!t.m_isStarting&&t.m_deployState==BCLMBKEEEMG.Assemble)t.StartDeploy();
     if(!ValidMission(m)){EndAlly(m);if(missions.TryGetValue(t.Pointer,out var found)&&ReferenceEquals(found,m))missions.Remove(t.Pointer);yield break;}
     DayReady("ally-battle:"+id,0,true);
     Note($"ally-battle-dispatch owner={id} ally={ally} enemy={foe} war={state.Name} side={side} team={tid} source={m.Source} soldiers={t.GetSoldierNum(false)} homeBefore={home} limit={limit} need={need} requestedPower={request} eta={eta:F1} direct={direct}");
     yield break;
    }catch{if(t&&t.m_id==tid&&t.m_warInfo==null){if(missions.Remove(t.Pointer,out var failed))EndAlly(failed);DismissSupport(t);}throw;}
   }
   Hold(held);
  }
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
  int warmBatch=0;long batchStart=0;
  foreach(var city in sources){
   // Up to four cache hits in a single read-only slice. No policy snapshot
   // crosses a yield without another live comparison before use.
   if(warmBatch==0||warmBatch>=4||System.Diagnostics.Stopwatch.GetTimestamp()-batchStart>=System.Diagnostics.Stopwatch.Frequency/2000){
    yield return "source-route";if(!Valid())yield break;
    if(RoadPolicyStamp(f)!=roadStamp){state.Next=state.SideNext[side]=double.NegativeInfinity;Note($"battle-road-replan war={w.DJCAONNAOAG} faction={faction} reason=policy-changed-during-quotes");yield break;}
    warmBatch=0;batchStart=System.Diagnostics.Stopwatch.GetTimestamp();
   }
   warmBatch++;
   if(!DistributionCity(city,out var owner)||owner.Pointer!=f.Pointer)continue;
   string key=w.Pointer+":"+w.DJCAONNAOAG+":"+faction+":"+city.GNBJMIDPNMF;
   if(!SavedBattleQuote(city,w,f,key,roadStamp,out _)){computed++;
    foreach(var phase in BattleRouteQuote(city,w,f,key)){yield return phase;if(!Valid())yield break;}
    warmBatch=0;
    if(RoadPolicyStamp(f)!=roadStamp){state.Next=state.SideNext[side]=double.NegativeInfinity;Note($"battle-road-replan war={w.DJCAONNAOAG} faction={faction} reason=policy-changed-during-quotes");yield break;}
   }
   else reused++;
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
   rank++;
   // No combat, troop, reservation or food snapshot is retained across yields.
   double eta=routes[c.GNBJMIDPNMF];
   void Block(string why){skipped.Add(c.GNBJMIDPNMF+":"+why);if(Gate("battle-block:"+w.DJCAONNAOAG+":"+c.GNBJMIDPNMF+":"+why,30))Note($"battle-support-blocked war={w.DJCAONNAOAG} faction={faction} source={c.GNBJMIDPNMF} rank={rank} eta={eta:F1} reason={why}");}
   if(eta>maxTravelSeconds.Value){Block("arrival-too-late");continue;}
   if(c.AMPFPDCFKML?.FCCCAEMCIEL!=faction){state.Next=state.SideNext[side]=double.NegativeInfinity;Block("ownership-changed");yield break;}
   if(c.NPKOEOFGNCK()){Block("source-under-attack");continue;}
   CleanMissions();var teams=AttackTeams();
   RefreshBattleCorridors(teams);var loss=state.Loss[side];
   int own=Soldiers(w,side,direct),enemyCount=Soldiers(w,1-side,direct);
   var friends=new List<ReinforcementTimeline.Wave>();var enemies=new List<ReinforcementTimeline.Wave>();
   foreach(var t in teams){
    if(t.m_warInfo!=null)continue;
    if(Same(t.m_targetWarInfo,w)&&(t.m_belongPower==faction?CorridorArrivalClear(t,w,f):AlliedTransit(t,w,side)&&CorridorArrivalClear(t,w,FDJBDOAONLG.FNILOFPFKJE[t.m_belongPower]))){
     double at=Travel(t,w);if(at<=maxTravelSeconds.Value&&double.IsFinite(TeamArrival(t,w.HBDCHNBAMFL)))friends.Add(new(at,Math.Max(0,t.GetSoldierNum(false))));
    }else if((t.m_belongPower==foe&&(Same(t.m_targetWarInfo,w)||(w.OMPCBHNDCGN!=null&&t.m_targetCity==w.OMPCBHNDCGN.GNBJMIDPNMF)))||AlliedTransit(t,w,1-side)){
     double at=Travel(t,w);if(at<=maxTravelSeconds.Value&&double.IsFinite(TeamArrival(t,w.HBDCHNBAMFL)))enemies.Add(new(at,Math.Max(0,t.GetSoldierNum(false))));
    }
   }
   if(direct){friends.AddRange(TimedReserveWaves(w,side,maxTravelSeconds.Value));enemies.AddRange(TimedReserveWaves(w,1-side,maxTravelSeconds.Value));}
   double horizon=Math.Max(eta,Math.Min(eta+30,enemies.Count>0?enemies.Max(x=>x.At):eta));
   int need=ReinforcementTimeline.Need(own,enemyCount,loss.FriendlyLoss,loss.EnemyLoss,eta,horizon,friends,enemies,battleCoverage.Value,0,out string reason,out double hold);
   if(Gate("battle-relay:"+w.DJCAONNAOAG+":"+side+":"+c.GNBJMIDPNMF,15))Note($"battle-relay-forecast war={w.DJCAONNAOAG} faction={faction} source={c.GNBJMIDPNMF} eta={eta:F1} holdSeconds={hold:F1} need={need} friendlyWaves={friends.Count} enemyWaves={enemies.Count} reason={reason}");
   if(need<=0){Block(reason);continue;}
   if(RoadPolicyStamp(f)!=roadStamp){state.Next=state.SideNext[side]=double.NegativeInfinity;Note($"battle-road-replan war={w.DJCAONNAOAG} faction={faction} reason=ownership-or-passage-changed");yield break;}
   var reserved=AttackReserved(teams);
   string sourceBlock=SupportSourceRules(c,teams,reserved,true);if(sourceBlock!=null){Block(sourceBlock);continue;}
   double now=state.LastClock;state.Next=Math.Min(state.Next,now+BattleRetryDelay(assessSeconds.Value,JGPEBEJLCDM.LFNFDGLKAMD()));
   state.SideNext[side]=Math.Min(state.SideNext[side],now+DecisionInterval(faction,BattleRetryDelay(assessSeconds.Value,JGPEBEJLCDM.LFNFDGLKAMD())));
   var availableCommand=HomeOfficers(c,teams);
   if(availableCommand.Count<2){
    // Preserve cover requests even when no commander can leave this source.
    if(w.OMPCBHNDCGN!=null)QueueRegionalCover(c,w.OMPCBHNDCGN,teams,reserved);
    Block("home-command");continue;
   }
   var sent=DispatchChecked(c,w,side,need,eta,direct,teams,reserved,actual=>ReinforcementTimeline.Need(own,enemyCount,loss.FriendlyLoss,loss.EnemyLoss,actual,Math.Max(actual,horizon),friends,enemies,battleCoverage.Value,0,out _,out _)>0,roadStamp,availableCommand);
   if(!sent){Block("assembly-or-route-rejected");yield return "battle-assembly-rejected";continue;}
   Note($"battle-support team={sent.m_id} sourceGovernor={c.AMPFPDCFKML.LDLIJCDHLGO} targetGovernor={w.OMPCBHNDCGN?.AMPFPDCFKML?.LDLIJCDHLGO} war={w.DJCAONNAOAG} faction={faction} source={c.GNBJMIDPNMF} own={own} enemy={enemyCount} lossPerSec={loss.FriendlyLoss:F1} enemyLossPerSec={loss.EnemyLoss:F1} etaEstimate={eta:F1} needSoldiers={need} sentSoldiers={sent.GetSoldierNum(false)} roadRank={rank} departureRequiresLeaveCity=true nearerResults=[{string.Join(";",skipped)}]");
   skipped.Add(c.GNBJMIDPNMF+":dispatched");yield return "battle-assembly";
  }
 }
}
