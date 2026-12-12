using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AI;

public sealed partial class StrategicSupport
{
 static ConfigEntry<bool> offensive;
 static ConfigEntry<int> attackTreasury,attackMaxDays;
 static ConfigEntry<float> attackAdvantage;
 sealed class AttackOrder {public Wo_DeployTeamCtrl Team;public int Id;public string City,Target,Faction,Governor,Enemy,JournalKey;public double Day;public bool Committed;}
 static readonly Dictionary<IntPtr,AttackOrder> attackOrders=new();
 static readonly Dictionary<string,int> attackPlanning=new();
 static readonly Dictionary<string,(string Faction,int Cost)> attackPlanningCosts=new();
 void ConfigureOffense(){
  offensive=Config.Bind("Offensive","Enabled",true,"Extra attacks based on available expedition power after home defense reserves. Empty city capacity does not block attacks. Never overrides StopWar or declares war.");
  attackTreasury=Config.Bind("Offensive","MinimumTreasury",100000,new ConfigDescription("Upper baseline for adaptive mobilization funds. Actual floor uses three upkeep periods, minimum 3000; independent of the research reserve.",new AcceptableValueRange<int>(30000,10000000)));
  // Old CapacityFill/TroopStrength settings are no longer read. They measured
  // the whole city's empty capacity rather than the army we can safely send.
  attackAdvantage=Config.Bind("Offensive","PowerAdvantage",1.35f,new ConfigDescription("Required expedition combat power relative to target and nearby relief estimate.",new AcceptableValueRange<float>(1.1f,2f)));
  attackMaxDays=Config.Bind("Offensive","MaximumTravelDays",45,new ConfigDescription("Actual army road travel cap; reserve an additional 30 days of expedition food.",new AcceptableValueRange<int>(10,90)));
 }
 void HookOffense(Harmony h){
  HarmonyMethod H(string n)=>new HarmonyMethod(typeof(StrategicSupport),n);
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"UpdateOneDay"),prefix:H(nameof(BeforeCampaignDay)),postfix:H(nameof(AfterCampaignDay)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"EnterCity"),prefix:H(nameof(GuardCampaignEntry)));
  h.Patch(AccessTools.Method(typeof(JCCFMNEPIHL),"CAPLIFBELEB"),prefix:H(nameof(BeforeNativeOrphanCleanup)));
  h.Patch(AccessTools.Method(typeof(GCABJCKPBLL),"GMHBKALIEDM"),prefix:H(nameof(BeforeNativeTeamRefresh)),finalizer:H(nameof(AfterNativeTeamRefresh)));
  h.Patch(AccessTools.Method(typeof(GCABJCKPBLL),"FCNNKGDJPKG"),prefix:H(nameof(BeforeNativeInterception)),finalizer:H(nameof(AfterNativeInterception)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"UpdateSuppressProgress"),prefix:H(nameof(BeforeCaptureProgress)),postfix:H(nameof(AfterCaptureProgress)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"StartCamp"),postfix:H(nameof(AfterCampaignCamp)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"StartDeploy"),prefix:H(nameof(GuardAttackStart)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"StartDeploy"),postfix:H(nameof(RecordDeployResult)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"Dismiss"),prefix:H(nameof(RecordDismissalNative)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"LeaveCity"),postfix:H(nameof(RecordAttackDeparture)));
  h.Patch(AccessTools.Method(typeof(Wa_ArmyCtrl),"DrawNavigationPath"),prefix:H(nameof(BeforeArmyNavigationDrawing)));
 }
 static void ResetOffense(){huntFailures.Clear();formationSamples.Clear();splitFailures.Clear();shortPools.Clear();huntWaits.Clear();jointAttacks.Clear();jointAttackTeams.Clear();jointAttackRetries.Clear();jointRestoreWorld=IntPtr.Zero;jointHuntRestoreWorld=IntPtr.Zero;failedCombatProbes.Clear();attackOrders.Clear();attackPlanning.Clear();attackPlanningCosts.Clear();huntMusters.Clear();huntPowerSamples.Clear();jointHunts.Clear();}
 static bool SameAttack(AttackOrder o)=>o.Team&&o.Team.m_id==o.Id&&o.Team.m_belongPower==o.Faction&&o.Team.m_assembleCity==o.City&&o.Team.m_targetCity==o.Target&&!o.Team.m_isEnterCity;
 static int OffenseCashReserve(GCABJCKPBLL f){
  if(f==null||offensive?.Value!=true)return 0;
  int floor=0;foreach(var p in attackPlanningCosts.Values)if(p.Faction==f.GOFNAOOIJBI)floor=Math.Max(floor,p.Cost);
  foreach(var o in attackOrders.Values)if(o.Faction==f.GOFNAOOIJBI&&SameAttack(o)&&o.Team.m_deployState==BCLMBKEEEMG.Assemble&&FDJBDOAONLG.PLOCBFJAEHB-o.Day<60&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.City,out var city))floor=Math.Max(floor,MobilizationCost(city));
  foreach(var g in jointAttacks.Values)if(!g.Ending&&g.Faction==f.GOFNAOOIJBI){long pending=0;foreach(var o in g.Members)if(JointMemberSafe(o)&&o.Team.m_deployState==BCLMBKEEEMG.Assemble&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.City,out var source))pending+=MobilizationCost(source);floor=Math.Max(floor,(int)Math.Min(int.MaxValue,pending));}
  return floor;
 }
 static int ResearchFundsReserve(GCABJCKPBLL f)=>SharedReserve(f);
 static bool AttackPermission(DPEPLODJFLG c,GCABJCKPBLL f,string governor,string enemy=null){
  if(offensive?.Value!=true||!CurrentCity(c,f,governor)||!f.FCMJCOGCDFK.TryGetValue(governor,out var g)||g==null||g.HJDLBLHKFGL==ALLNEMONIFJ.StopWar)return false;
  return enemy==null||g.HJDLBLHKFGL!=ALLNEMONIFJ.AttackPower||g.HNKGEINDHNC==enemy;
 }
 static List<Wo_DeployTeamCtrl> AttackTeams(){var a=new List<Wo_DeployTeamCtrl>();if(JCCFMNEPIHL.NHMPIFHGAEK!=null)foreach(var kv in JCCFMNEPIHL.NHMPIFHGAEK)if(kv.Value)a.Add(kv.Value);return a;}
 static HashSet<IntPtr> AttackReserved(List<Wo_DeployTeamCtrl> teams){var r=new HashSet<IntPtr>();foreach(var t in teams)Reserve(t,r);return r;}
 static bool AttackableOwner(GCABJCKPBLL f,string owner)=>string.IsNullOrEmpty(owner)||War(f,owner);
 // An owned corridor can lead to an unoccupied frontier beyond the capital's
 // immediate neighbours. Never use an enemy/neutral city as a transit frontier.
 static List<DPEPLODJFLG> FrontierTargets(DPEPLODJFLG source,GCABJCKPBLL f){
  var result=new List<DPEPLODJFLG>();var queue=new Queue<DPEPLODJFLG>();var seen=new HashSet<string>{source.GNBJMIDPNMF};queue.Enqueue(source);
  while(queue.Count>0&&seen.Count<=256){var city=queue.Dequeue();if(city.PPDFGFECLKN==null)continue;
   foreach(var n in city.PPDFGFECLKN){if(n?.AMPFPDCFKML==null||!seen.Add(n.GNBJMIDPNMF))continue;
    if(n.AMPFPDCFKML.FCCCAEMCIEL==f.GOFNAOOIJBI)queue.Enqueue(n);else result.Add(n);
   }
  }return result;
 }
 static string AttackReadiness(DPEPLODJFLG c,GCABJCKPBLL f,string governor,List<Wo_DeployTeamCtrl> teams,out long budget)=>AttackReadinessWithRoster(c,f,governor,teams,out budget,null);
 static string AttackReadinessWithRoster(DPEPLODJFLG c,GCABJCKPBLL f,string governor,List<Wo_DeployTeamCtrl> teams,out long budget,HashSet<IntPtr> reserved){
  budget=0;
  if(NativeOffenseDisabled())return "native-no-war-option";
  if(!AttackPermission(c,f,governor))return "governor-or-control";
  if(JointSourceHeld(c.GNBJMIDPNMF))return "joint-offense-committed";
  if(IncomingHostile(c,f))return "source-under-attack";
  var stock=MissionStock(c,f,teams,false,reserved);budget=stock.Budget;
  string reason=OffensivePolicy.Readiness(stock.Home,stock.Ready,HomeUnitFloor(c,f),f.HEJGKKKAHMB,MobilizationCost(c),Math.Max(0,c.DPEMKCJJGIM(false)));
  if(reason!=null)return reason;
  if(!DayReady("attack-source:"+c.GNBJMIDPNMF,7))return "offensive-planning-interval";
  int active=jointAttacks.Values.Count(g=>g.Approved&&!g.Ending&&g.Faction==f.GOFNAOOIJBI);foreach(var t in teams)if(t.m_belongPower==f.GOFNAOOIJBI&&!t.m_isPrivate){
   // An existing expedition does not monopolize its source city. The stock,
   // native candidate selection and departure checks exclude its troops and
   // officers and retain the remaining garrison and provisions.
   if(t.m_warInfo!=null||(!t.m_isEnterCity&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity??"",out var target)&&target.AMPFPDCFKML!=null&&AttackableOwner(f,target.AMPFPDCFKML.FCCCAEMCIEL)))active++;
  }
  return active>=ExpeditionLimit(f)?"faction-expedition-limit":null;
 }
 static (int Home,int Ready,long Power,long Budget) AttackStock(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams)=>MissionStock(c,f,teams,false);
 static (int Home,int Ready,long Power,long Budget) HuntStock(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams)=>MissionStock(c,f,teams,true);
 static (int Home,int Ready,long Power,long Budget) MissionStock(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,bool hunt,HashSet<IntPtr> reserved=null){
  reserved??=AttackReserved(teams);var seen=new HashSet<IntPtr>();int home=0,ready=0;long power=0,availablePower=0;
  if(c.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH){
   if(a==null||reserved.Contains(a.Pointer)||!seen.Add(a.Pointer)||a.CMHBAAEHCPF<=0)continue;
   home++;long p=Math.Max(0,a.KCDPGJMNHBD());power+=p;
   if(Available(a)){ready++;availablePower+=p;}
  }
  return (home,ready,power,OffensivePolicy.PowerBudget(power,availablePower,hunt?HuntDefenseFloor(c,f,teams):AttackBorderWithRoster(c,f,teams,reserved),Retention(c,f)));
 }
 static void AttackSkip(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,string reason,DPEPLODJFLG target=null){
  // Logging a rejection must not re-run border routes or target defense.
  Note($"offense-skip city={c.GNBJMIDPNMF} faction={f.GOFNAOOIJBI} target={target?.GNBJMIDPNMF} reason={reason} roster={c.AMPFPDCFKML.PBJLDMLAPFH?.Count} treasury={f.HEJGKKKAHMB} cityCash={c.AMPFPDCFKML.HEJGKKKAHMB} food={c.AMPFPDCFKML.CJOMACINGIP}");
  if(reason=="no-ready-troops"&&c.AMPFPDCFKML.PBJLDMLAPFH!=null){var rows=new List<string>();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH){if(a!=null&&rows.Count<16)rows.Add($"{a.GNBJMIDPNMF}:soldiers={a.CMHBAAEHCPF},flag={a.NDCPPOJGCEL},state={a.HBNILBFAPJA}");}Note($"offense-troops city={c.GNBJMIDPNMF} nativeSizeThreshold={LAOCCPECILG.ELJOEEEBFDI*.4} [{string.Join(";",rows)}]");}
 }
 static bool EnemyTarget(DPEPLODJFLG c,DPEPLODJFLG target,GCABJCKPBLL f,string governor,List<Wo_DeployTeamCtrl> teams){
  return EnemyTargetChecked(c,target,f,governor,teams,false);
 }
 static bool EnemyTargetChecked(DPEPLODJFLG c,DPEPLODJFLG target,GCABJCKPBLL f,string governor,List<Wo_DeployTeamCtrl> teams,bool knownFrontier){
  return AttackTargetBlock(c,target,f,governor,teams,knownFrontier)==null;
 }
 static string AttackTargetBlock(DPEPLODJFLG c,DPEPLODJFLG target,GCABJCKPBLL f,string governor,List<Wo_DeployTeamCtrl> teams,bool knownFrontier){
  if(NativeOffenseDisabled())return "target-native-no-war-option";
  if(target!=null&&jointAttacks.TryGetValue(JointAttackKey(f.GOFNAOOIJBI,target.GNBJMIDPNMF),out var joint)&&(joint.Approved||joint.Members.Count>0))return joint.Approved?"target-joint-committed":"target-joint-preparing";
  if(target?.AMPFPDCFKML==null)return "target-missing";
  if(!AttackableOwner(f,target.AMPFPDCFKML.FCCCAEMCIEL))return "target-owner-not-hostile";
  if(!AttackPermission(c,f,governor,target.AMPFPDCFKML.FCCCAEMCIEL??""))return "target-governor-policy";
  if(target.NPKOEOFGNCK())return "target-in-battle";
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(target.GNBJMIDPNMF,out var actual)||actual?.Pointer!=target.Pointer)return "target-identity-changed";
  if(!knownFrontier&&!FrontierTargets(c,f).Any(n=>n.Pointer==target.Pointer))return "target-frontier-changed";
  foreach(var t in teams)if(t.m_belongPower==f.GOFNAOOIJBI&&(t.m_targetCity==target.GNBJMIDPNMF||t.m_warInfo?.OMPCBHNDCGN?.Pointer==target.Pointer))return "target-already-assigned";
  return null;
 }
 static int AttackDefense(DPEPLODJFLG target,List<Wo_DeployTeamCtrl> teams)=>AttackStrength(target,teams).Required;
 static (int Required,long Soldiers) AttackStrength(DPEPLODJFLG target,List<Wo_DeployTeamCtrl> teams){
  var reserved=AttackReserved(teams);
  (long Power,long Men) Home(DPEPLODJFLG c){long n=0,raw=0;var used=new HashSet<IntPtr>();if(c.AMPFPDCFKML?.PBJLDMLAPFH!=null)foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&!reserved.Contains(a.Pointer)&&used.Add(a.Pointer)){n+=Math.Max(0,a.CMHBAAEHCPF);raw+=Math.Max(0,a.KCDPGJMNHBD());}return (Math.Max(Power(c),raw),n);}
  var garrison=Home(target);long soldiers=garrison.Men,defense=garrison.Power;var seen=new HashSet<string>{target.GNBJMIDPNMF};
  string owner=target.AMPFPDCFKML.FCCCAEMCIEL;
  if(!string.IsNullOrEmpty(owner)){
   if(target.PPDFGFECLKN!=null)foreach(var n in target.PPDFGFECLKN)if(n?.AMPFPDCFKML?.FCCCAEMCIEL==owner&&seen.Add(n.GNBJMIDPNMF)){var near=Home(n);defense+=near.Power/3;soldiers+=near.Men/3;}
   var fieldSeen=new HashSet<IntPtr>();
   foreach(var t in teams){
    if(!t||!fieldSeen.Add(t.Pointer)||(t.m_belongPower!=owner&&!InterceptProtectedFaction(owner,t.m_belongPower))||t.m_deployState==BCLMBKEEEMG.Assemble||t.GetSoldierNum(false)<=0)continue;
    // Native city power falls to zero after defenders leave the city. Their
    // camp/response orders normally have no targetCity, but remain defenders.
    var region=JGPEBEJLCDM.OMNPCANJLCK(t.GetPosition());
    bool local=region?.GNBJMIDPNMF==target.GNBJMIDPNMF;
    bool incoming=t.m_targetCity==target.GNBJMIDPNMF||t.m_targetWarInfo?.OMPCBHNDCGN?.GNBJMIDPNMF==target.GNBJMIDPNMF||t.m_warInfo?.OMPCBHNDCGN?.GNBJMIDPNMF==target.GNBJMIDPNMF;
    long power=Math.Max(0,t.GetCombatVal());
    if(local||incoming){defense+=power;soldiers+=t.GetSoldierNum(false);}
    else if(t.m_belongPower==owner&&region!=null&&seen.Contains(region.GNBJMIDPNMF)){defense+=power/3;soldiers+=t.GetSoldierNum(false)/3;}
   }
  }
  int required=OffensivePolicy.RequiredPower(defense,Math.Round(attackAdvantage.Value,3)+NativeWarFrequencyMargin());
  if(Gate("offense-defense:"+target.GNBJMIDPNMF,15))Note($"offense-defense target={target.GNBJMIDPNMF} owner={owner} defendersAdjusted={defense} defendersSoldiers={soldiers} requiredAdjusted={required} includesFieldDefenders=true");
  return (required,soldiers);
 }
 // UI WarFrequency -> static +0x34. Native governor offense adds .8 in
 // mode 0 vs .4 otherwise to its variable strength margin. Preserve that
 // .4 difference in our deterministic extra-attack threshold as well.
 // Defense/support/return timing is deliberately unaffected.
 static double DefenderPower(int required)=>Math.Floor(required/(Math.Round(attackAdvantage.Value,3)+NativeWarFrequencyMargin())+1e-7);
 static double NativeWarFrequencyMargin()=>KOGPOGOOCEH.HJNPHCKEEID==0?.4:0;
 // Native GCABJCKPBLL.NKJNCKCGDIA skips governor attack planning for mode 2.
 // Do not put this in AttackPermission: that also serves defensive bandit
 // interception and hostile schemes, which are not city invasions.
 static bool NativeOffenseDisabled()=>KOGPOGOOCEH.HJNPHCKEEID==2;
 static bool AttackRoute(DPEPLODJFLG c,DPEPLODJFLG target,GCABJCKPBLL f,out double length){
  var result=new RoutePlan();foreach(var phase in AttackRouteSteps(c,target,f,result)){}length=result.Length;return result.Success;
 }
 static IEnumerable<string> AttackRouteSteps(DPEPLODJFLG c,DPEPLODJFLG target,GCABJCKPBLL f,RoutePlan result){
  foreach(var phase in ReliefPathCoreSteps(c.BKBGONADDJA,target.BKBGONADDJA,f,target.GNBJMIDPNMF,false,null,result))yield return phase;

 }
 static IEnumerable<string> OffensiveSteps(DPEPLODJFLG c,GCABJCKPBLL f,string governor){
  RestoreJointAttacks();
  if(offensive?.Value!=true||!AIGate("attack-check:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,10))yield break;
  // Dropped/recycled/redirected teams must not retain resources indefinitely.
  foreach(var pair in attackOrders.ToArray()){
   var o=pair.Value;
   if(!SameAttack(o)||o.Team.m_deployState!=BCLMBKEEEMG.Assemble){attackOrders.Remove(pair.Key);continue;}
   if(FDJBDOAONLG.PLOCBFJAEHB-o.Day>=60){attackOrders.Remove(pair.Key);o.Team.Dismiss(true,false);Report($"offense-cancel team={o.Id} reason=assembly-timeout",()=>Military(o.Faction,"공격 취소",JMove(o.City,o.Target)));}
  }
  var teams=AttackTeams();string reason=AttackReadiness(c,f,governor,teams,out long powerBudget);
  if(reason==null&&HomeOfficers(c,teams).Count<=2)reason="home-command";
  if(reason==null&&HuntMusterCity(c))reason="raider-muster-incoming";
  if(reason!=null){AttackSkip(c,f,teams,reason);yield break;}
  attackPlanning.TryGetValue(f.GOFNAOOIJBI,out int holders);attackPlanning[f.GOFNAOOIJBI]=holders+1;
  attackPlanningCosts[c.GNBJMIDPNMF]=(f.GOFNAOOIJBI,MobilizationCost(c));
  try{
   var targets=FrontierTargets(c,f);
   var candidates=new List<(DPEPLODJFLG City,double Score)>();

   // A zero budget already prevents every candidate. Do not repeat the
   // whole source census and native target power query for each enemy city.
   if(powerBudget<=0){AttackSkip(c,f,teams,"no-safe-raw-surplus");Note($"offense-scan-blocked city={c.GNBJMIDPNMF} targets=[{string.Join(",",targets.Select(t=>t.GNBJMIDPNMF))}] reason=no-safe-raw-surplus scope=single-source allTargetPathsScanned=false");yield break;}
   // 인접 전선은 먼 도시의 경로 계산을 기다리지 않는다. 편성 직전 기존 승인 조건을 재검사한다.
   var close=new HashSet<IntPtr>();
   if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n!=null)close.Add(n.Pointer);
   var local=targets.Where(n=>close.Contains(n.Pointer)&&EnemyTargetChecked(c,n,f,governor,teams,true)).OrderBy(n=>AttackDefense(n,teams)).ToList();
   foreach(var near in local.Take(2)){
    yield return "offense-neighbor";
    if(!CurrentCity(c,f,governor))yield break;
    if(TryAttack(c,near,f,governor))yield break;
    teams=AttackTeams();
   }
   foreach(var target in targets){
    if(!AttackPermission(c,f,governor))yield break;
    // Reuse this scan's frontier walk; dispatch rechecks current ownership
    // and the frontier from scratch after all cooperative yields.
    if(EnemyTargetChecked(c,target,f,governor,teams,true)){
     int required=AttackDefense(target,teams);
     if(!CombatProbeReady(c,"city:"+target.Pointer,required,teams)){
      var review=new JointCapacity();
      foreach(var step in JointCapacitySteps(c,target,f,required,review)){
       yield return step;
       if(!CurrentCity(c,f,governor))yield break;
      }
      if(!review.Ready)continue;
     }
     {
      var plannedRoute=new RoutePlan();foreach(var phase in AttackRouteSteps(c,target,f,plannedRoute)){yield return phase;if(!CurrentCity(c,f,governor))yield break;}
      bool route=plannedRoute.Success;double distance=plannedRoute.Length;
      if(!route)AttackSkip(c,f,teams,"route-blocked",target);
      else {double score=1d/(required*(1+distance/100));candidates.Add((target,score));if(Gate("offense-rank:"+c.GNBJMIDPNMF+":"+target.GNBJMIDPNMF,120))Note($"offense-target-rank source={c.GNBJMIDPNMF} target={target.GNBJMIDPNMF} requiredAdjusted={required} roadLength={distance:F2} score={score:R} basis=defense-times-road-cost");}
     }
    }
    yield return "offense-target";
   }
   if(candidates.Count==0){AttackSkip(c,f,teams,"no-feasible-frontier-target");yield break;}
   // If native assembly cannot supply the first target, try the next feasible
   // one, yielding between attempts. Keep work bounded in crowded mod maps.
   var unavailableDonors=new HashSet<string>();
   foreach(var candidate in candidates.OrderByDescending(x=>x.Score).Take(4)){
    if(!AttackPermission(c,f,governor))yield break;
    bool sent=!local.Take(2).Any(n=>n.Pointer==candidate.City.Pointer)&&TryAttack(c,candidate.City,f,governor);yield return "offense-dispatch";
    if(sent)yield break;
    foreach(var phase in PlanJointAttack(c,candidate.City,f,unavailableDonors))yield return phase;
    if(jointAttacks.ContainsKey(JointAttackKey(f.GOFNAOOIJBI,candidate.City.GNBJMIDPNMF)))yield break;
   }
  }finally{attackPlanningCosts.Remove(c.GNBJMIDPNMF);if(attackPlanning.TryGetValue(f.GOFNAOOIJBI,out int n)){if(n<=1)attackPlanning.Remove(f.GOFNAOOIJBI);else attackPlanning[f.GOFNAOOIJBI]=n-1;}}
 }
 static bool TryAttack(DPEPLODJFLG c,DPEPLODJFLG target,GCABJCKPBLL f,string governor){
  var teams=AttackTeams();var reserved=AttackReserved(teams);string reason=AttackReadinessWithRoster(c,f,governor,teams,out long powerBudget,reserved);
  if(reason==null&&powerBudget<=0)reason="no-safe-raw-surplus";
  if(reason==null&&HomeOfficers(c,teams).Count<=2)reason="home-command";
  if(reason==null)reason=AttackTargetBlock(c,target,f,governor,teams,false);
  if(reason==null&&!AttackRoute(c,target,f,out _))reason="route-blocked";
  // This snapshot only spans synchronous preflight. ValidateAttack reads live forces again after assembly.
  var strength=reason==null?AttackStrength(target,teams):default;
  if(reason==null&&strength.Soldiers>0&&formationSamples.ContainsKey((c.Pointer,false))&&RecentFormation(c.Pointer,false,HuntReadiness(c,teams,reserved))*1.25<strength.Required)reason="measured-shortfall";
  if(reason==null&&!CombatProbeReady(c,"city:"+target.Pointer,strength.Required,teams))reason="unchanged-failed-assembly";
  if(reason!=null){AttackSkip(c,f,teams,reason,target);return false;}
  if(SupportSourceBlock(c,teams,reserved) is string blockedSource){AttackSkip(c,f,teams,blockedSource,target);return false;}
  Wo_DeployTeamCtrl team=null;
  try{
   int required=strength.Required;
   offenseGenerating=true;try{team=GenerateSupport(c,strength.Soldiers>0?int.MaxValue:required,teams,reserved);}finally{offenseGenerating=false;}if(!team){if(supportGenerationFailure!="garrison-food-preflight")FailedProbe(c,"city:"+target.Pointer,required);AttackSkip(c,f,teams,supportGenerationFailure??"native-assembly-or-garrison-reserve",target);return false;}
   // The same native generator and assembly/food lifecycle used by support.
   // Only the destination is hostile; no forced StartDeploy or teleport.
   team.m_targetCity=target.GNBJMIDPNMF;team.m_isEnterCity=false;
   team.m_targetFoodDay=Math.Max(foodDays.Value,attackMaxDays.Value+30);
   var order=new AttackOrder{Team=team,Id=team.m_id,City=c.GNBJMIDPNMF,Target=target.GNBJMIDPNMF,Faction=f.GOFNAOOIJBI,Enemy=target.AMPFPDCFKML.FCCCAEMCIEL,Governor=governor,Day=FDJBDOAONLG.PLOCBFJAEHB};
   // A below-threshold result cannot launch. Recheck live resistance before
   // rejecting it, without repeating the frontier walk and route for a miss.
   reason=team.GetCombatVal()<required&&team.GetCombatVal()<AttackStrength(target,AttackTeams().Where(x=>x.Pointer!=team.Pointer).ToList()).Required
    ?"insufficient-attack-power":ValidateAttack(order,c,target,f);
   if(reason!=null){int actual=team.GetCombatVal();Note($"offense-power-probe city={c.GNBJMIDPNMF} target={target.GNBJMIDPNMF} team={team.m_id} actualAdjusted={actual} requiredAdjusted={required} soldiers={team.GetSoldierNum(false)} rejected={reason} phase=before-dismiss");DismissSupport(team);FailedAttackProbe(c,target,required,actual,reason);return false;}
   if(jointAttacks.TryGetValue(JointAttackKey(f.GOFNAOOIJBI,target.GNBJMIDPNMF),out var pending)){
    if(pending.Approved||pending.Members.Count>0){DismissSupport(team);return false;}
    ReleaseJointAttack(pending);Note($"offense-solo-priority source={c.GNBJMIDPNMF} target={target.GNBJMIDPNMF} team={team.m_id} supersededStage={pending.Stage?.GNBJMIDPNMF}");
   }
   order.Committed=true;attackOrders[team.Pointer]=order;DayReady("attack-source:"+c.GNBJMIDPNMF,0,true);
   if(!team.gameObject.activeSelf)team.gameObject.SetActive(true);
   Note($"offense-ordered faction={f.GOFNAOOIJBI} source={c.GNBJMIDPNMF} target={target.GNBJMIDPNMF} governor={governor} team={team.m_id} power={team.GetCombatVal()} required={required} soldiers={team.GetSoldierNum(false)} treasury={f.HEJGKKKAHMB} assembly=true");return true;
  }catch{if(team){attackOrders.Remove(team.Pointer);try{DismissSupport(team);}catch{}}throw;}
 }
 static string ValidateAttack(AttackOrder o,DPEPLODJFLG c,DPEPLODJFLG target,GCABJCKPBLL f){
  if(NativeOffenseDisabled())return "native-no-war-option";
  var t=o.Team;
  if(FDJBDOAONLG.PLOCBFJAEHB-o.Day>=60)return "assembly-timeout";
  if(!SameAttack(o)||!AttackPermission(c,f,o.Governor,o.Enemy??""))return "policy-or-ownership-changed";
  if(target?.AMPFPDCFKML==null||(target.AMPFPDCFKML.FCCCAEMCIEL??"")!=(o.Enemy??"")||!AttackableOwner(f,o.Enemy)||target.NPKOEOFGNCK())return "target-or-war-changed";
  if(f.HEJGKKKAHMB<MobilizationCost(c))return "treasury-changed";
  if(!AttackRoute(c,target,f,out double attackLength))return "route-blocked";
  var teams=AttackTeams();var others=teams.Where(x=>x.Pointer!=t.Pointer).ToList();
  if(!EnemyTarget(c,target,f,o.Governor,others))return "duplicate-or-invalid-target";
  var resistance=AttackStrength(target,others);int required=resistance.Required;
  if(o.Committed)required=(int)Math.Ceiling(DefenderPower(required)*.5);
  if(t.GetCombatVal()<required)return "insufficient-attack-power";
  // Commander-adjusted combat power already reflects this army; do not veto elite armies by raw headcount.
  if(t.GetSoldierNum(false)<=0)return "empty-attack-army";
  var sent=new HashSet<IntPtr>();long sentPower=0,sentSoldiers=0;
  if(t.m_dicDeployArmy!=null)foreach(var group in t.m_dicDeployArmy)if(group.Value!=null)foreach(var a in group.Value){if(a==null||!sent.Add(a.Pointer))return "invalid-army";sentPower+=Math.Max(0,a.KCDPGJMNHBD());sentSoldiers+=Math.Max(0,a.CMHBAAEHCPF);}
  var reserved=AttackReserved(others);long homePower=0,homeSoldiers=0;int homeUnits=0;var present=new HashSet<IntPtr>();
  if(c.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&!reserved.Contains(a.Pointer)&&a.CMHBAAEHCPF>0&&present.Add(a.Pointer)){homePower+=Math.Max(0,a.KCDPGJMNHBD());homeSoldiers+=a.CMHBAAEHCPF;homeUnits++;}
  long keepPower=Math.Max(AttackBorderThreat(c,f,others),(long)Math.Ceiling(homePower*Retention(c,f)));
  long keepSoldiers=(long)Math.Ceiling(homeSoldiers*Retention(c,f));
  if(sent.Count==0||!sent.IsSubsetOf(present)||homeUnits-sent.Count<HomeUnitFloor(c,f)||homePower-sentPower<keepPower||homeSoldiers-sentSoldiers<keepSoldiers){
   Note($"attack-reserve-block team={o.Id} faction={o.Faction} source={o.City} target={o.Target} homeUnits={homeUnits} sentUnits={sent.Count} sentInRoster={sent.Count(p=>present.Contains(p))} keptUnits={homeUnits-sent.Count} minUnits={HomeUnitFloor(c,f)} homePower={homePower} sentPower={sentPower} keepPower={keepPower} homeSoldiers={homeSoldiers} sentSoldiers={sentSoldiers} keepSoldiers={keepSoldiers}");
   return "defense-reserve-changed";
  }
  int days=0;if(t.m_listHero==null||t.m_listHero.Count==0)return "no-officer";
  var assigned=new HashSet<string>();foreach(var h in t.m_listHero)if(h!=null)assigned.Add(h.GNBJMIDPNMF);
  int availableHome=0;var homeIds=HomeOfficers(c,others);if(c.KMPECJMDLEB!=null)foreach(var h in c.KMPECJMDLEB)if(h!=null&&homeIds.Contains(h.GNBJMIDPNMF)&&(h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.None||assigned.Contains(h.GNBJMIDPNMF)))availableHome++;
  if(!assigned.IsSubsetOf(homeIds)||availableHome-assigned.Count<2)return "home-command-reserve";
  foreach(var h in t.m_listHero)if(h==null)return "invalid-officer";
  days=CapacityJourneyDays(attackLength,t.GetMoveSpeed(),JGPEBEJLCDM.LFNFDGLKAMD());if(days<=0||days>attackMaxDays.Value)return "travel-too-long";
  int foodDaysNeeded=Math.Max(days+30,t.m_targetFoodDay);
  if(!AttackFoodSafe(c,f,t,foodDaysNeeded))return "food-reserve";
  if(t.GetMorale()<AttackLaunchMorale)return "low-morale";
  return null;
 }
 // Native assembly still references selected troops in the city's roster.
 // Rations are not one unit per soldier per day. Keep the existing five
 // per soldier readiness reserve, doubled on a hostile frontier.
 static long AttackReserveFood(DPEPLODJFLG city,GCABJCKPBLL faction,long remaining)=>
  Math.Max(10000L,remaining*(ActiveFront(city,faction)?10L:5L));
 const int AttackLaunchMorale=50;
 // Expedition rations are charged separately by FoodSafe.
 static long AttackHomeFoodFloor(DPEPLODJFLG city,GCABJCKPBLL faction,Wo_DeployTeamCtrl departing){
  var leaving=TeamTroops(departing);var seen=new HashSet<IntPtr>();long soldiers=0;
  if(city.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in city.AMPFPDCFKML.PBJLDMLAPFH)
   if(a!=null&&!leaving.Contains(a.Pointer)&&seen.Add(a.Pointer))soldiers+=Math.Max(0,a.CMHBAAEHCPF);
  return AttackReserveFood(city,faction,soldiers);
 }
 static bool AttackFoodSafe(DPEPLODJFLG city,GCABJCKPBLL faction,Wo_DeployTeamCtrl army,int days){
  long floor=AttackHomeFoodFloor(city,faction,army),reserved=ReservedFood(city.GNBJMIDPNMF);int daily=army.GetOneDayFood(),loaded=army.GetFood();
  bool safe=OffensivePolicy.FoodSafe(city.AMPFPDCFKML.CJOMACINGIP,reserved,floor,daily,days,loaded);
  if(!safe&&Gate("attack-food:"+army.m_id,15))Note($"attack-food-block source={city.GNBJMIDPNMF} team={army.m_id} stock={city.AMPFPDCFKML.CJOMACINGIP} reserved={reserved} remainingGarrisonFloor={floor} expeditionDaily={daily} expeditionDays={days} loaded={loaded} departingSoldiers={army.GetSoldierNum(false)}");
  return safe;
 }
 static bool GuardAttackStart(Wo_DeployTeamCtrl __instance){
  if(__instance==null)return true;
  // A synchronous player override must clear stale AI intent before any
  // automatic cancellation guard, not in the StartDeploy postfix afterward.
  AfterManualTeamCommand(__instance);
  if(ManualProtected(__instance))return true;
  RestoreJointAttacks();if(JointAttackOwned(__instance))return GuardJointAttack(__instance);
  if(missions.ContainsKey(__instance.Pointer)&&__instance.m_deployState==BCLMBKEEEMG.Assemble&&(__instance.m_listAssemblyCtrl?.Count??0)>0)return false;
  if(!GuardFailedIntercept(__instance))return false;
  if(!GuardHuntStart(__instance))return false;
  if(!GuardCapacityTransfer(__instance)||YieldForeignSiege(__instance))return false;
  if(missions.TryGetValue(__instance.Pointer,out var dispatch)&&ValidMission(dispatch)&&dispatch.PlannedRoad!=null)
   {dispatch.PendingRoutine=IntPtr.Zero;dispatch.QueuedAtDeploy=false;dispatch.MarchAtDeploy=marchGeneration;}
  if(Gate("deploy-observe:"+__instance.m_id,30))Note($"native-deploy-attempt faction={__instance.m_belongPower} source={__instance.m_assembleCity} target={__instance.m_targetCity} team={__instance.m_id} state={__instance.m_deployState} private={__instance.m_isPrivate} enterCity={__instance.m_isEnterCity} tracked={attackOrders.ContainsKey(__instance.Pointer)}");
  if(!attackOrders.TryGetValue(__instance.Pointer,out var o)){
   // Native plans (including assemblies restored from a save) were never
   // approved by our extra-offense planner. Do not retroactively adopt them
   // and apply our cash floor, retention ratio, target competition or NavMesh
   // heuristic. StartDeploy can start assembly; it is not proof of departure.
   // Preserve explicit governor policy, then let native lifecycle checks run.
   try {
   if(!Ready()||ManualProtected(__instance)||offensive?.Value!=true||__instance.m_isPrivate||__instance.IncludePlayer()||__instance.m_responseToPlayer||__instance.m_isEnterCity||__instance.m_deployState!=BCLMBKEEEMG.Assemble)return true;
   if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(__instance.m_assembleCity??"",out var source)||!Eligible(source,out var owner)||owner.GOFNAOOIJBI!=__instance.m_belongPower
    ||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(__instance.m_targetCity??"",out var destination)||destination?.AMPFPDCFKML==null||!AttackableOwner(owner,destination.AMPFPDCFKML.FCCCAEMCIEL))return true;
   string blocked=NativeOffenseDisabled()&&__instance.m_targetWarInfo==null&&__instance.m_warInfo==null?"native-no-war-option":null;
   if(owner.FCMJCOGCDFK.TryGetValue(source.AMPFPDCFKML.LDLIJCDHLGO??"",out var governor)&&governor!=null){
    if(governor.HJDLBLHKFGL==ALLNEMONIFJ.StopWar)blocked="native-governor-StopWar";
    else if(governor.HJDLBLHKFGL==ALLNEMONIFJ.AttackPower&&governor.HNKGEINDHNC!=(destination.AMPFPDCFKML.FCCCAEMCIEL??""))blocked="native-designated-enemy";
   }
   if(blocked!=null){__instance.Dismiss(true,false);Report($"offense-cancel team={__instance.m_id} faction={owner.GOFNAOOIJBI} source={source.GNBJMIDPNMF} target={destination.GNBJMIDPNMF} origin=native reason={blocked}",()=>Military(owner.GOFNAOOIJBI,"공격 취소",JMove(source.GNBJMIDPNMF,destination.GNBJMIDPNMF)));return false;}
   if(Gate("native-policy-pass:"+__instance.m_id,30))Note($"native-deploy-policy-pass team={__instance.m_id} faction={owner.GOFNAOOIJBI} source={source.GNBJMIDPNMF} target={destination.GNBJMIDPNMF} treasury={owner.HEJGKKKAHMB} cityCash={source.AMPFPDCFKML.HEJGKKKAHMB} extraOffenseRules=false nativeLifecycle=true");
   return true;
   } catch(Exception e){Error(e);Note($"native-deploy-observation-error team={__instance.m_id} nativeLifecycle=true");return true;}
  }
  if(!SameAttack(o)||__instance.m_deployState!=BCLMBKEEEMG.Assemble){attackOrders.Remove(__instance.Pointer);return true;}
  string reason="world-or-record-changed";
  try{
   if(Ready()&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.City,out var c)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Target,out var target)&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(o.Faction,out var f))reason=ValidateAttack(o,c,target,f);
   if(reason==null)return true;
  }catch(Exception e){reason="validation-error";Error(e);}
  int actualPower=__instance.GetCombatVal();
  Report($"offense-cancel team={o.Id} faction={o.Faction} source={o.City} target={o.Target} reason={reason} phase=before-dismiss",()=>Military(o.Faction,"공격 취소",JMove(o.City,o.Target)));
  attackOrders.Remove(__instance.Pointer);DismissSupport(__instance);
  if(AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.City,out var failedSource)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Target,out var failedTarget)&&failedSource.AMPFPDCFKML?.FCCCAEMCIEL==o.Faction)
   FailedAttackProbe(failedSource,failedTarget,AttackDefense(failedTarget,AttackTeams()),actualPower,reason);
  return false;
 }
 static void RecordDeployResult(Wo_DeployTeamCtrl __instance){
  try {
   try{RouteNewRelief(__instance);}finally{
    if(__instance&&missions.TryGetValue(__instance.Pointer,out var dispatch))dispatch.MarchAtDeploy=null;
   }
   AfterInterceptDeploy(__instance);NotifyDefense(__instance);if(__instance!=null&&Gate("deploy-result:"+__instance.m_id,30))Note($"native-deploy-result team={__instance.m_id} faction={__instance.m_belongPower} source={__instance.m_assembleCity} target={__instance.m_targetCity} state={__instance.m_deployState} active={__instance.gameObject.activeSelf} tracked={attackOrders.ContainsKey(__instance.Pointer)} departureRequiresLeaveCity=true");}catch(Exception e){Error(e);}
 }
 static bool RecordDismissalNative(Wo_DeployTeamCtrl __instance,bool __0,bool __1){
  if(KeepProvisionedSupport(__instance,__0,__1)||KeepCityBattleReinforcement(__instance,__0,__1))return false;
  return RecordDismissal(__instance);
 }
 static bool RecordDismissal(Wo_DeployTeamCtrl __instance){
  if(PreserveDeployedInterception(__instance))return false;
  try{ObserveBattleDispatchDismissal(__instance);}catch(Exception e){Error(e);}
  try{LogDismissCallsite(__instance);}catch(Exception e){Error(e);}
  if(__instance!=null){fieldReliefOrders.Remove(__instance.Pointer);journalFront.Remove(__instance.Pointer);}
  if(__instance!=null){reliefLoans.Remove(__instance.Pointer);coverOrders.Remove(__instance.Pointer);defenseOrders.Remove(__instance.Pointer);NotifyDefense(__instance);capacityOrders.Remove(__instance.Pointer);campaignGoals.Remove(__instance.Pointer);}
  try {if(__instance!=null&&Gate("dismiss-observe:"+__instance.m_id,30))Note($"army-dismiss-observed team={__instance.m_id} faction={__instance.m_belongPower} source={__instance.m_assembleCity} target={__instance.m_targetCity} state={__instance.m_deployState} tracked={attackOrders.ContainsKey(__instance.Pointer)} private={__instance.m_isPrivate} enterCity={__instance.m_isEnterCity}");}catch(Exception e){Error(e);}
  return true;
 }
 static void RecordAttackDeparture(Wo_DeployTeamCtrl __instance,DPEPLODJFLG __0){
  try{
   if(__instance==null||__0==null)return;
   if(missions.TryGetValue(__instance.Pointer,out var mission)&&mission.Id==__instance.m_id&&mission.Faction==__instance.m_belongPower&&!mission.Departed){mission.Departed=true;mission.DepartureTick=Environment.TickCount64;mission.DepartureDay=FDJBDOAONLG.PLOCBFJAEHB;mission.DeparturePosition=__instance.GetPosition();}
   JournalDeparture(__instance,__0);
   NotifyDefense(__instance);
   RememberCampaign(__instance);
   if(capacityOrders.TryGetValue(__instance.Pointer,out var transfer)&&transfer.Id==__instance.m_id){capacityOrders.Remove(__instance.Pointer);Report($"capacity-transfer-departed team={transfer.Id} source={transfer.Source} target={transfer.Target} nativeLeaveCity=true",()=>Military(__instance.m_belongPower,"병력 재배치",JMove(transfer.Source,transfer.Target)));}
   if(attackOrders.TryGetValue(__instance.Pointer,out var o)&&SameAttack(o)&&__0.GNBJMIDPNMF==o.City){
    attackOrders.Remove(__instance.Pointer);Note($"offense-departed faction={o.Faction} source={o.City} target={o.Target} team={o.Id} nativeLeaveCity=true food={__instance.GetFood()}");
   }else Note($"native-departed faction={__instance.m_belongPower} source={__0.GNBJMIDPNMF} target={__instance.m_targetCity} team={__instance.m_id} enterCity={__instance.m_isEnterCity} private={__instance.m_isPrivate} power={__instance.GetCombatVal()}");
  }catch(Exception e){Error(e);}
 }
}
