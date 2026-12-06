using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class StrategicSupport {
 sealed class CoverOrder {
  public Wo_DeployTeamCtrl Team;public int Id;public string Faction,Source,Target,Front;
  public long BaselinePower,BaselineSoldiers;public double Day,Length;public bool Routed;
 }
 static readonly Dictionary<IntPtr,CoverOrder> coverOrders=new();
 static readonly Dictionary<string,string> coverPlanning=new();
 static readonly Dictionary<string,double> coverPlannedDay=new();
 static bool CoverPlanning(string faction)=>coverPlanning.Values.Contains(faction);
 static IEnumerable<string> CoverPlanningSteps(string key,DPEPLODJFLG c,DPEPLODJFLG front,GCABJCKPBLL f){
  bool finished=false;try{foreach(var phase in RegionalCoverSteps(c,front,new HashSet<string>()))yield return phase;finished=true;}
  finally{coverPlanning.Remove(key);if(finished&&CurrentFaction(f)){ScheduleDefense(f);foreach(var state in battles.Values)state.Next=double.NegativeInfinity;}}
 }
 sealed class ReliefLoan {public Wo_DeployTeamCtrl Team;public int Id;public string City,Faction;public long Power,Soldiers;}
 static readonly Dictionary<IntPtr,ReliefLoan> reliefLoans=new();
 static void TrackReliefLoan(Wo_DeployTeamCtrl team,DPEPLODJFLG city,long power,long soldiers){
  reliefLoans[team.Pointer]=new(){Team=team,Id=team.m_id,City=city.GNBJMIDPNMF,Faction=city.AMPFPDCFKML.FCCCAEMCIEL,Power=power,Soldiers=soldiers};
 }
 static bool CheckReliefLoan(ReliefLoan loan){
  if(loan==null)return false;
  // A queued snapshot may outlive a pooled army or a replacement loan. Only
  // the record that still owns this ledger entry may cancel or reroute it.
  if(ReferenceEquals(loan.Team,null)){foreach(var entry in reliefLoans.ToArray())if(ReferenceEquals(entry.Value,loan))reliefLoans.Remove(entry.Key);return false;}
  if(!reliefLoans.TryGetValue(loan.Team.Pointer,out var activeLoan)||!ReferenceEquals(activeLoan,loan))return false;
  var t=loan.Team;if(!t||ManualProtected(t)||t.m_id!=loan.Id||t.m_belongPower!=loan.Faction||t.m_isPrivate||t.m_responseToPlayer||t.IncludePlayer()){reliefLoans.Remove(t.Pointer);return false;}
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(loan.City,out var home)||home.AMPFPDCFKML?.FCCCAEMCIEL!=loan.Faction||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(loan.Faction,out var f)){reliefLoans.Remove(t.Pointer);return false;}
  var teams=AttackTeams();long raw=ReserveCityPower(home,teams),men=HomeSoldiers(home,teams);
  if(raw>=loan.Power&&men>=loan.Soldiers){reliefLoans.Remove(t.Pointer);return false;}
  RegionalCoverCredit(home,f,teams,out long credit,out long soldiers,out _,out _);
  if(raw+credit>=loan.Power&&men+soldiers>=loan.Soldiers)return false;
  Note($"regional-loan-reassess team={t.m_id} home={loan.City} raw={raw} credited={credit} required={loan.Power} soldiers={men} incoming={soldiers} requiredSoldiers={loan.Soldiers} inBattle={t.m_warInfo!=null} reason=backfill-no-longer-timely");
  reliefLoans.Remove(t.Pointer);ScheduleDefense(f);
  if(t.m_warInfo!=null)return false; // no forced withdrawal or teleport from combat
  if(coverOrders.TryGetValue(t.Pointer,out var cover)&&ValidCover(cover)){ReleaseCover(cover,"upstream-cover-lost");return true;}
  if(defenseOrders.TryGetValue(t.Pointer,out var order)&&SameDefense(order)){ReleaseDefense(order,"upstream-cover-lost",true);return true;}
  if(missions.TryGetValue(t.Pointer,out var mission)&&ValidMission(mission)){
   missions.Remove(t.Pointer);if(t.m_deployState==BCLMBKEEEMG.Assemble){DismissSupport(t);return true;}
   t.StartCamp();t.m_targetCity="";t.m_targetWarInfo=null;
   var goal=new CampaignGoal{Id=t.m_id,Faction=loan.Faction,Goal=loan.City,Returning=true};campaignGoals[t.Pointer]=goal;work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,goal).GetEnumerator());return true;
  }
  return false; // unowned/manual replacement orders remain untouched
 }
 static IEnumerable<string> RegionalLoanSteps(){
  // Repeat only when an actual cancellation invalidated a downstream promise.
  // Each cancellation removes a loan, so the graph cannot spin indefinitely.
  var admitted=new HashSet<string>();foreach(var owner in reliefLoans.Values.Select(x=>x.Faction).Distinct())if(AIGate("loan-watch:"+owner,owner,2))admitted.Add(owner);
  int bound=reliefLoans.Count;for(int pass=0;pass<bound;pass++){
   bool changed=false;foreach(var loan in reliefLoans.Values.ToArray()){yield return "regional-loan-recheck";if(admitted.Contains(loan.Faction))changed|=CheckReliefLoan(loan);}if(!changed)yield break;
  }
 }
 static bool ValidCover(CoverOrder o)=>o.Team&&!ManualProtected(o.Team)&&o.Team.m_id==o.Id&&o.Team.m_belongPower==o.Faction&&!o.Team.m_isPrivate&&!o.Team.m_responseToPlayer&&!o.Team.IncludePlayer()&&o.Team.m_warInfo==null&&!OtherCampaignOrder(o.Team)&&(string.IsNullOrEmpty(o.Team.m_targetCity)||o.Team.m_targetCity==o.Target);
 static long RawArmy(Wo_DeployTeamCtrl t){long value=0;var seen=new HashSet<IntPtr>();if(t?.m_dicDeployArmy!=null)foreach(var g in t.m_dicDeployArmy)if(g.Value!=null)foreach(var a in g.Value)if(a!=null&&seen.Add(a.Pointer))value+=Math.Max(0,a.KCDPGJMNHBD());return value;}
 static long HomeSoldiers(DPEPLODJFLG c,List<Wo_DeployTeamCtrl> teams){var used=AttackReserved(teams);long count=0;var seen=new HashSet<IntPtr>();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&!used.Contains(a.Pointer)&&seen.Add(a.Pointer))count+=Math.Max(0,a.CMHBAAEHCPF);return count;}
 // Observed intent is distinct from a possible redirection. An army already
 // attacking Wan is counted at Wan, not simultaneously as an immediate attack
 // against every lending city. A changed order triggers the existing threat poll.
 static bool IsCounterattackCandidate(Wo_DeployTeamCtrl t,DPEPLODJFLG city){
  if(!t||t.m_warInfo!=null)return false;
  if(t.m_targetWarInfo!=null)return t.m_targetWarInfo.OMPCBHNDCGN?.GNBJMIDPNMF==city.GNBJMIDPNMF;
  if(!string.IsNullOrEmpty(t.m_targetCity)&&t.m_targetCity!=city.GNBJMIDPNMF&&AKPDLMELHJO.GLCKKGJNMFO.ContainsKey(t.m_targetCity))return false;
  if(t.m_attackTarget||t.m_mergeTarget||!string.IsNullOrEmpty(t.m_targetCamp)||t.m_targetVillage!=null||t.m_targetPass!=null)return false;
  return true;
 }
 static long UncommittedCityPower(DPEPLODJFLG c,HashSet<IntPtr> reserved){
  long raw=0;var seen=new HashSet<IntPtr>();if(c?.AMPFPDCFKML?.PBJLDMLAPFH!=null)foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&a.CMHBAAEHCPF>0&&!reserved.Contains(a.Pointer)&&seen.Add(a.Pointer))raw+=Math.Max(0,a.KCDPGJMNHBD());return raw;
 }
 [ThreadStatic] static Dictionary<IntPtr,(List<TimedBorderDefense.Wave> Waves,string Detail)> transactionWaves;
 static List<TimedBorderDefense.Wave> CounterattackWaves(DPEPLODJFLG city,GCABJCKPBLL faction,List<Wo_DeployTeamCtrl> teams,out string detail){
  if(transactionWaves!=null&&transactionWaves.TryGetValue(city.Pointer,out var cached)){detail=cached.Detail;return cached.Waves;}
  var result=ComputeCounterattackWaves(city,faction,teams,out detail);
  if(transactionWaves!=null)transactionWaves[city.Pointer]=(result,detail);
  return result;
 }
 static List<TimedBorderDefense.Wave> ComputeCounterattackWaves(DPEPLODJFLG city,GCABJCKPBLL faction,List<Wo_DeployTeamCtrl> teams,out string detail){
  var waves=new List<TimedBorderDefense.Wave>();var parts=EmergencyFor(city)&&coverOrders.Count==0?null:new List<string>();var seen=new HashSet<string>();var reserved=AttackReserved(teams);var speeds=new Dictionary<string,float>();
  float Speed(string owner){if(!speeds.TryGetValue(owner,out float speed)){speed=Wo_DeployTeamCtrl.GetMoveSpeed(owner,false);foreach(var t in teams)if(t&&t.m_belongPower==owner)speed=Math.Max(speed,t.GetMoveSpeed());speeds[owner]=speed;}return speed;}
  if(city.PPDFGFECLKN!=null)foreach(var neighbour in city.PPDFGFECLKN){
   string owner=neighbour?.AMPFPDCFKML?.FCCCAEMCIEL;if(string.IsNullOrEmpty(owner)||!seen.Add(neighbour.GNBJMIDPNMF)||!War(faction,owner))continue;
   long power=UncommittedCityPower(neighbour,reserved);if(power<=0)continue;
   if(!ThreatRoadLength(neighbour,city,owner,neighbour.BKBGONADDJA,out double length,out string why)){parts?.Add($"city:{neighbour.GNBJMIDPNMF}/{why}");continue;}
   float speed=Speed(owner);if(speed<=0)continue;double at=length/speed;
   waves.Add(new(at,power));parts?.Add($"city:{neighbour.GNBJMIDPNMF}@{at:F1}/raw={power}");
  }
  foreach(var t in teams){if(!t||!War(faction,t.m_belongPower)||t.m_warInfo!=null)continue;
   if(!IsCounterattackCandidate(t,city)){parts?.Add($"team:{t.m_id}/committed={t.m_targetWarInfo?.OMPCBHNDCGN?.GNBJMIDPNMF??t.m_targetCity}/not-local");continue;}
   long power=RawArmy(t);if(power<=0)continue;var origin=JGPEBEJLCDM.OMNPCANJLCK(t.GetPosition());
   if(origin==null&&!string.IsNullOrEmpty(t.m_assembleCity))AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity,out origin);
   if(!ThreatRoadLength(origin,city,t.m_belongPower,t.GetPosition(),out double length,out string why)){parts?.Add($"team:{t.m_id}/{why}");continue;}
   float speed=t.GetMoveSpeed();if(speed<=0)continue;double at=length/speed;
   waves.Add(new(at,power));parts?.Add($"team:{t.m_id}@{at:F1}/raw={power}");
  }
  detail=parts==null?"":string.Join(";",parts);return waves;
 }
 static double CounterattackEarliest(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams){
  if(c.NPKOEOFGNCK()||IncomingHostile(c,f))return 0;
  var waves=CounterattackWaves(c,f,teams,out _);return waves.Count>0?waves.Min(w=>w.At):double.PositiveInfinity;
 }
 static double CoverDeadline(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams)=>CoverDeadlineWithHome(c,f,teams,ReserveCityPower(c,teams));
 static double CoverDeadlineWithHome(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,double remaining){
  if(c.NPKOEOFGNCK()||IncomingHostile(c,f))return 0;
  var waves=CounterattackWaves(c,f,teams,out string detail);
  double day=Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()),home=ReserveCityPower(c,teams);
  double deadline=TimedBorderDefense.Collapse(Math.Max(0,remaining),waves,Math.Max(60,20*day));
  if(Gate("cover-threat-detail:"+c.GNBJMIDPNMF,15))Note($"regional-cover-threat city={c.GNBJMIDPNMF} homeRaw={home:F0} plannedDepartureRaw={Math.Max(0,home-remaining):F0} retainedRaw={remaining:F0} latestBackfill={deadline:F1} waves=[{detail}] lossBasis=actual-remaining-timed-precontact");
  return deadline;
 }
 static double CoverArrival(CoverOrder o,DPEPLODJFLG c,GCABJCKPBLL f){
  var t=o.Team;if(!ValidCover(o)||t.GetMorale()<30||t.GetFood()<Math.Max(1,t.GetOneDayFood())*5L)return double.PositiveInfinity;
  if(Vector3.Distance(t.GetPosition(),c.BKBGONADDJA)<2.2f)return 0;
  if(t.m_deployState==BCLMBKEEEMG.Camp)return double.PositiveInfinity;
  if(t.GetMoveSpeed()<=0)return double.PositiveInfinity;
  if(t.m_deployState==BCLMBKEEEMG.Assemble)return o.Length/t.GetMoveSpeed()+Math.Max(mobilizeSeconds.Value,Math.Max(0,t.GetLeftAssembleDay())*JGPEBEJLCDM.LFNFDGLKAMD());
  if(!o.Routed)return double.PositiveInfinity;
  return TeamArrival(t,c.BKBGONADDJA);
 }
 static void RegionalCoverCredit(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,out long power,out long soldiers,out long baseline,out long baselineSoldiers){
  if(coverOrders.Count==0){power=soldiers=baseline=baselineSoldiers=0;return;}
  RegionalCoverCreditForHome(c,f,teams,ReserveCityPower(c,teams),out power,out soldiers,out baseline,out baselineSoldiers);
 }
 static void RegionalCoverCreditForHome(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,long remaining,out long power,out long soldiers,out long baseline,out long baselineSoldiers){
  power=soldiers=baseline=baselineSoldiers=0;if(coverOrders.Count==0)return;
  double deadline=CoverDeadlineWithHome(c,f,teams,remaining),margin=Math.Max(1,JGPEBEJLCDM.LFNFDGLKAMD());
  foreach(var o in coverOrders.Values){if(o.Target!=c.GNBJMIDPNMF||o.Faction!=f.GOFNAOOIJBI||!ValidCover(o))continue;
   double eta=CoverArrival(o,c,f);if(!double.IsFinite(eta)||(eta>0&&eta+margin>=deadline))continue;
   power+=RawArmy(o.Team);soldiers+=Math.Max(0,o.Team.GetSoldierNum(false));baseline=Math.Max(baseline,o.BaselinePower);baselineSoldiers=Math.Max(baselineSoldiers,o.BaselineSoldiers);
  }
  if(power>0&&Gate("cover-credit:"+c.GNBJMIDPNMF,10))Note($"regional-cover-credit city={c.GNBJMIDPNMF} incomingRaw={power} incomingSoldiers={soldiers} restoreRaw={baseline} restoreSoldiers={baselineSoldiers} counterattackContact={CounterattackEarliest(c,f,teams):F1} latestBackfill={deadline:F1} holdBasis=timed-precontact-assumption actualCommittedOnly=true");
 }
 static Wo_DeployTeamCtrl GenerateRelief(DPEPLODJFLG c,int requested,DPEPLODJFLG front,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved){
  if(!EmergencyFor(c)&&CoverPlanning(c.AMPFPDCFKML.FCCCAEMCIEL))return null; // wait for decision work, not a timed city cooldown
  var t=GenerateSupport(c,requested,teams,reserved);if(t||front==null||c.Pointer==front.Pointer||supportGenerationFailure=="placement-unavailable")return t;
  QueueRegionalCover(c,front,teams,reserved);return null;
 }
 static void QueueRegionalCover(DPEPLODJFLG c,DPEPLODJFLG front,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved){
  if(front==null||c.Pointer==front.Pointer)return;
  string key="defense-cover:"+c.GNBJMIDPNMF+":"+front.GNBJMIDPNMF;double day=Math.Floor((double)FDJBDOAONLG.PLOCBFJAEHB);
  if(DistributionCity(c,out var f)&&SupportSourceBlock(c,teams,reserved)==null&&BorderThreat(c,f,teams)!=long.MaxValue&&(!coverPlannedDay.TryGetValue(key,out double planned)||day<planned||day-planned>=DecisionDays(f.GOFNAOOIJBI))){
   if(work.Add(key,()=>CoverPlanningSteps(key,c,front,f).GetEnumerator())){coverPlanning[key]=f.GOFNAOOIJBI;coverPlannedDay[key]=day;}
  }
 }
 static void BackfillAfterCommit(DPEPLODJFLG c,DPEPLODJFLG front,GCABJCKPBLL f){
  if(front==null)return;
  var teams=AttackTeams();var used=AttackReserved(teams);long required=BorderThreatWithRoster(c,f,teams,used),remaining=ReservePowerWithRoster(c,used);
  if(required!=long.MaxValue&&remaining<required){QueueRegionalCover(c,front,teams,used);Note($"regional-cover-after-relief city={c.GNBJMIDPNMF} front={front.GNBJMIDPNMF} remainingRaw={remaining} potentialThreatRaw={required} planningActive={CoverPlanning(f.GOFNAOOIJBI)}");}
 }
 static bool CoverCycle(string from,string to){
  var pending=new Queue<string>();var seen=new HashSet<string>();pending.Enqueue(to);
  while(pending.Count>0){var at=pending.Dequeue();if(at==from)return true;if(!seen.Add(at))continue;foreach(var o in coverOrders.Values)if(ValidCover(o)&&o.Source==at)pending.Enqueue(o.Target);}return false;
 }
 static KABCPBBBEHB CoverUnit(DPEPLODJFLG c,List<Wo_DeployTeamCtrl> teams){
  var reserved=AttackReserved(teams);long raw=ReserveCityPower(c,teams),soldiers=HomeSoldiers(c,teams);int count=0;
  foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&!reserved.Contains(a.Pointer)&&a.CMHBAAEHCPF>0)count++;
  if(count<=minUnits.Value)return null;
  // Loan only within the existing physical retention limit. Incoming cover
  // never authorizes sending the last local troops or their commanders.
  KABCPBBBEHB best=null;foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(Available(a)&&!reserved.Contains(a.Pointer)&&a.KCDPGJMNHBD()>0&&a.CMHBAAEHCPF<=soldiers*(1-Math.Round(retain.Value,3))&&a.KCDPGJMNHBD()<=raw*(1-Math.Round(retain.Value,3))&&(best==null||a.CMHBAAEHCPF<best.CMHBAAEHCPF))best=a;return best;
 }
 static Wo_DeployTeamCtrl GenerateBackfill(DPEPLODJFLG c,int requested,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved,long soldiers,long power){
  long oldSoldiers=backfillSoldierGoal,oldPower=backfillPowerGoal;
  try{backfillSoldierGoal=Math.Max(1,soldiers);backfillPowerGoal=Math.Max(1,power);return GenerateSupport(c,requested,teams,reserved);}
  finally{backfillSoldierGoal=oldSoldiers;backfillPowerGoal=oldPower;}
 }
 static IEnumerable<string> RegionalCoverSteps(DPEPLODJFLG receiver,DPEPLODJFLG front,HashSet<string> expanded){
  yield return "cover-network-node";
  if(!Ready()||!DistributionCity(receiver,out var f)||!CurrentFaction(f)||front?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||!expanded.Add(receiver.GNBJMIDPNMF))yield break;
  var teams=AttackTeams();if(!DefenseThreat(front,f,teams)&&!front.NPKOEOFGNCK())yield break;
  var officers=HomeOfficers(receiver,teams);if(officers.Count<=Math.Max(2,(officers.Count+2)/3))yield break;
  var wanted=CoverUnit(receiver,teams);if(wanted==null||SupportSourceBlock(receiver,teams,AttackReserved(teams))!=null)yield break;
  long neededRaw=Math.Max(1,wanted.KCDPGJMNHBD()),neededSoldiers=wanted.CMHBAAEHCPF;
  // Traverse the actual friendly adjacency graph. A terminal donor must have
  // independent surplus. Deeper nodes may lend only after real backfill orders
  // have been committed behind them; circular promises never create credit.
  var neighbours=receiver.PPDFGFECLKN?.ToArray();if(neighbours==null)yield break;
  var candidates=neighbours.Where(c=>c?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&c.Pointer!=front.Pointer&&!expanded.Contains(c.GNBJMIDPNMF)).ToArray();
  var ranked=new List<(DPEPLODJFLG City,double Length)>();foreach(var phase in RankCityRoutes(candidates,receiver,f,true,ranked))yield return phase;
  foreach(var candidate in ranked){var donor=candidate.City;
   yield return "cover-network-edge";if(!CurrentFaction(f)||receiver.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||donor.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)yield break;
   teams=AttackTeams();if(!DefenseThreat(front,f,teams)&&!front.NPKOEOFGNCK())yield break;
   RegionalCoverCredit(receiver,f,teams,out long credited,out long creditedSoldiers,out _,out _);if(credited>=neededRaw&&creditedSoldiers>=neededSoldiers)yield break;
   var reserved=AttackReserved(teams);if(SupportSourceBlock(donor,teams,reserved)!=null||CoverCycle(donor.GNBJMIDPNMF,receiver.GNBJMIDPNMF))continue;
   var route=new RoutePlan();foreach(var phase in ReliefPathSteps(donor.BKBGONADDJA,receiver.BKBGONADDJA,f,null,false,route)){
    yield return phase;if(!CurrentFaction(f)||receiver.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||donor.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)yield break;
   }
   if(!route.Success)continue;double length=route.Length;
   double speed=Wo_DeployTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI,false),deadline=CoverDeadlineWithHome(receiver,f,teams,Math.Max(0,ReserveCityPower(receiver,teams)-neededRaw)),margin=Math.Max(1,JGPEBEJLCDM.LFNFDGLKAMD());
   if(speed<=0||length/speed+mobilizeSeconds.Value+margin>=deadline){Note($"regional-cover-block source={donor.GNBJMIDPNMF} target={receiver.GNBJMIDPNMF} reason=counterattack-before-backfill eta={length/Math.Max(.1,speed)+mobilizeSeconds.Value:F1} safetyMargin={margin:F1} plannedDepartureRaw={neededRaw} deadline={deadline:F1}");continue;}
   int Request()=> (int)Math.Clamp(Math.Ceiling(Math.Max((neededRaw-credited)/(double)Math.Max(1,ReserveCityPower(donor,teams)),(neededSoldiers-creditedSoldiers)/(double)Math.Max(1,HomeSoldiers(donor,teams)))*Math.Max(1,Power(donor))),1,int.MaxValue);
   var team=GenerateBackfill(donor,Request(),teams,reserved,neededSoldiers-creditedSoldiers,neededRaw-credited);
   if(!team){foreach(var phase in RegionalCoverSteps(donor,front,expanded))yield return phase;
    teams=AttackTeams();reserved=AttackReserved(teams);if(SupportSourceBlock(donor,teams,reserved)!=null)continue;team=GenerateBackfill(donor,Request(),teams,reserved,neededSoldiers-creditedSoldiers,neededRaw-credited);
   }
   if(!team)continue;bool committed=false;
   try{
    teams=AttackTeams();deadline=CoverDeadlineWithHome(receiver,f,teams,Math.Max(0,ReserveCityPower(receiver,teams)-neededRaw));
    double eta=length/Math.Max(.001,team.GetMoveSpeed())+Math.Max(mobilizeSeconds.Value,Math.Max(0,team.GetLeftAssembleDay())*JGPEBEJLCDM.LFNFDGLKAMD());
    if(!CurrentFaction(f)||front.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||receiver.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||eta+margin>=deadline||!RelayFoodSafe(team,donor,eta)||IncomingHostile(donor,f)){DismissSupport(team);continue;}
    var order=new CoverOrder{Team=team,Id=team.m_id,Faction=f.GOFNAOOIJBI,Source=donor.GNBJMIDPNMF,Target=receiver.GNBJMIDPNMF,Front=front.GNBJMIDPNMF,BaselinePower=ReserveCityPower(receiver,teams),BaselineSoldiers=HomeSoldiers(receiver,teams),Day=FDJBDOAONLG.PLOCBFJAEHB,Length=length};
    // Preserve the original defense baseline across multiple partial donors.
    foreach(var old in coverOrders.Values)if(old.Target==order.Target&&old.Faction==order.Faction&&ValidCover(old)){order.BaselinePower=Math.Max(order.BaselinePower,old.BaselinePower);order.BaselineSoldiers=Math.Max(order.BaselineSoldiers,old.BaselineSoldiers);}
    team.m_targetCity=order.Target;team.m_isEnterCity=true;coverOrders[team.Pointer]=order;committed=true;
    if(!team.gameObject.activeSelf)team.gameObject.SetActive(true);
    Note($"regional-cover-ordered team={team.m_id} source={order.Source} target={order.Target} front={order.Front} soldiers={team.GetSoldierNum(false)} raw={RawArmy(team)} eta={eta:F1} deadline={deadline:F1} depthVisited={expanded.Count} actualDeparturePending=true");ScheduleDefense(f);
   }catch{if(!committed&&team)DismissSupport(team);throw;}
  }
 }
 static bool GuardCoverEntry(Wo_DeployTeamCtrl t,DPEPLODJFLG c){
  if(!t||!coverOrders.TryGetValue(t.Pointer,out var o)||!ValidCover(o)||c?.GNBJMIDPNMF!=o.Target)return true;
  if(c.AMPFPDCFKML?.FCCCAEMCIEL==o.Faction&&!c.NPKOEOFGNCK()&&CanAdmitReturn(c,t)&&DestinationFoodSafe(c,AttackTeams(),t)){
   coverOrders.Remove(t.Pointer);Note($"regional-cover-entry team={o.Id} target={o.Target} soldiers={t.GetSoldierNum(false)} capacityChecked=true");return true;
  }
  t.StartCamp();t.m_targetCity="";t.m_isEnterCity=false;return false;
 }
 static void CheckRegionalCover(CoverOrder o){
  if(o==null)return;
  if(ReferenceEquals(o.Team,null)){foreach(var entry in coverOrders.ToArray())if(ReferenceEquals(entry.Value,o))coverOrders.Remove(entry.Key);return;}
  if(!coverOrders.TryGetValue(o.Team.Pointer,out var activeCover)||!ReferenceEquals(activeCover,o))return;
  if(!ValidCover(o)){coverOrders.Remove(o.Team.Pointer);Note($"regional-cover-invalid team={o.Id} target={o.Target} creditRevoked=true");return;}
  var t=o.Team;if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(o.Faction,out var f)||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Target,out var target)||target.AMPFPDCFKML?.FCCCAEMCIEL!=o.Faction){ReleaseCover(o,"destination-lost");return;}
  if(t.m_deployState==BCLMBKEEEMG.Assemble)return;
  var teams=AttackTeams();var war=teams.Select(x=>x.m_warInfo).FirstOrDefault(w=>w?.OMPCBHNDCGN?.GNBJMIDPNMF==o.Target&&w.MALCGFIEDGL?.Contains(o.Faction)==true);
  if(war!=null){if(!Same(t.m_targetWarInfo,war)&&!MoveRelief(t,target,war,false,f))ReleaseCover(o,"route-lost");return;}
  bool frontActive=AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Front,out var front)&&front.AMPFPDCFKML?.FCCCAEMCIEL==o.Faction&&(DefenseThreat(front,f,teams)||front.NPKOEOFGNCK());
  bool localThreat=DefenseThreat(target,f,teams);
  bool arrived=Vector3.Distance(t.GetPosition(),target.BKBGONADDJA)<2.2f;
  bool room=(arrived?CanAdmitReturn(target,t):CapacityRoom(target,teams,t)>=TeamTroops(t).Count)&&!target.NPKOEOFGNCK()&&DestinationFoodSafe(target,teams,t);
  if(Gate("cover-decision:"+o.Id,15))Note($"regional-cover-decision team={o.Id} source={o.Source} target={o.Target} front={o.Front} frontActive={frontActive} localThreat={localThreat} room={room} homeRaw={ReserveCityPower(target,teams)} historicalRaw={o.BaselinePower} homeSoldiers={HomeSoldiers(target,teams)} historicalSoldiers={o.BaselineSoldiers} ageDays={FDJBDOAONLG.PLOCBFJAEHB-o.Day:F1}");
  // A real garrison replaces the promised backfill; historical strength is
  // not a reason to keep it outside forever. Entry rechecks capacity above.
  if(room&&Vector3.Distance(t.GetPosition(),target.BKBGONADDJA)<2.2f&&JCCFMNEPIHL.CCAGIJJGGCE.TryGetValue(o.Target,out var ctrl)){
   t.MoveToCity(ctrl,true,true);return;
  }
  if(!frontActive&&!localThreat){ReleaseCover(o,"current-threat-ended");return;}
  if(!localThreat&&ReserveCityPower(target,teams)>=o.BaselinePower&&HomeSoldiers(target,teams)>=o.BaselineSoldiers){ReleaseCover(o,"home-defense-restored");return;}
  if(t.GetFood()<Math.Max(1,t.GetOneDayFood())*5L||t.GetMorale()<30){ReleaseCover(o,"food-or-morale");return;}
  if(Vector3.Distance(t.GetPosition(),target.BKBGONADDJA)<2.2f){if(t.m_deployState!=BCLMBKEEEMG.Camp)t.StartCamp();t.m_targetCity="";t.m_isEnterCity=false;return;}
  if(!o.Routed||t.m_deployState==BCLMBKEEEMG.Camp){o.Routed=MoveRelief(t,target,null,false,f);if(!o.Routed)ReleaseCover(o,"route-lost");}
 }
 static void ReleaseCover(CoverOrder o,string why){
  var t=o.Team;if(t.m_deployState==BCLMBKEEEMG.Assemble){coverOrders.Remove(t.Pointer);reliefLoans.Remove(t.Pointer);DismissSupport(t);Note($"regional-cover-release team={o.Id} target={o.Target} reason={why} unstarted=true");return;}
  t.StartCamp();t.m_targetCity="";t.m_targetWarInfo=null;coverOrders.Remove(t.Pointer);
  var goal=new CampaignGoal{Id=t.m_id,Faction=o.Faction,Goal=why=="home-defense-restored"?o.Front:o.Source,Returning=why!="home-defense-restored"};campaignGoals[t.Pointer]=goal;work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,goal).GetEnumerator());
  Note($"regional-cover-release team={o.Id} target={o.Target} reason={why}");
 }
}
