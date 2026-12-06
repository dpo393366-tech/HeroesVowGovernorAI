using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
public sealed partial class StrategicSupport {
 // Explicit vanilla BigMapArmy definitions: exclude private/event armies and
 // groups which have already become diplomatic factions.
 static readonly HashSet<string> raiderDefinitions=new(){"BMA100108","BMA100209","BMA100109","BMA100309","BMA100409","BMA100509","BMA100609","BMA100709"};
 sealed class HuntOrder {public Wo_DeployTeamCtrl Team,Target;public int Id,TargetId;public string Faction,Source,Governor,RallyCity,JournalKey;public double Started,Checked=-1,ProgressDay;public Vector3 Position;public JointHunt Joint;public bool JointRouted,Departed,NativeMuster;}
 static readonly Dictionary<IntPtr,HuntOrder> huntOrders=new();
 static bool LiveTeam(Wo_DeployTeamCtrl t)=>t&&JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(t.m_id,out var live)&&live?.Pointer==t.Pointer;
 static bool Raider(Wo_DeployTeamCtrl t)=>LiveTeam(t)&&string.IsNullOrEmpty(t.m_belongPower)&&t.m_bma!=null&&raiderDefinitions.Contains(t.m_bma.GNBJMIDPNMF)&&!t.m_isPrivate&&!t.IncludePlayer()&&!t.m_isInstantTeam&&t.GetSoldierNum(false)>0;
 static void ScheduleBanditHunt(GCABJCKPBLL f){
  string key="hunt:"+f.GOFNAOOIJBI;
  if(offensive?.Value!=true||!DecisionDue(key,f.GOFNAOOIJBI,f.Pointer,"",false))return;
  if(work.Add(key,()=>HuntSteps(f).GetEnumerator()))DecisionDue(key,f.GOFNAOOIJBI,f.Pointer,"",true);
 }
 // Stationary neighbouring garrisons already affect Retention. A short local
 // hunt must not also reserve their entire combined strength like a siege.
 // Real hostile orders and defensive battles still take precedence.
 static bool HuntDefensePending(DPEPLODJFLG city,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,bool includePlanning=true){
  bool Local(DPEPLODJFLG x)=>x!=null&&NearHuntRegion(city,f,x);
  if(city.NPKOEOFGNCK())return true;
  if(includePlanning)foreach(var plan in coverPlanning)if(plan.Value==f.GOFNAOOIJBI){
   foreach(var id in plan.Key.Split(':').Skip(1))if(AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(id,out var c)&&Local(c))return true;
  }
  foreach(var t in teams){
   if(!t)continue;
   if(Local(t.m_warInfo?.OMPCBHNDCGN))return true;
   if(!War(f,t.m_belongPower))continue;
   if(t.m_attackTarget&&t.m_attackTarget.m_belongPower==f.GOFNAOOIJBI&&Local(JGPEBEJLCDM.OMNPCANJLCK(t.m_attackTarget.GetPosition())))return true;
   if(!string.IsNullOrEmpty(t.m_targetCity)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity,out var target)&&Local(target))return true;
  }
  return false;
 }
 static long HuntDefenseFloor(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams)
  =>HuntDefensePending(c,f,teams)?long.MaxValue:0;
 static bool RaiderNear(DPEPLODJFLG source,GCABJCKPBLL f,Wo_DeployTeamCtrl enemy){
  var region=JGPEBEJLCDM.OMNPCANJLCK(enemy.GetPosition());
  return NearHuntRegion(source,f,region);
 }
 static bool NearHuntRegion(DPEPLODJFLG source,GCABJCKPBLL f,DPEPLODJFLG region){
  if(region?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)return false;
  if(region.Pointer==source.Pointer)return true;
  if(source.PPDFGFECLKN!=null)foreach(var c in source.PPDFGFECLKN)if(c?.Pointer==region.Pointer)return true;
  return false;
 }
 static bool HuntRoute(DPEPLODJFLG city,GCABJCKPBLL f,Wo_DeployTeamCtrl target,out int days){
  days=0;float speed=Wo_DeployTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI,false),seconds=JGPEBEJLCDM.LFNFDGLKAMD();
  if(speed<=0||seconds<=0||!ReliefPath(city.BKBGONADDJA,target.GetPosition(),f,null,false,out _,out double length))return false;
  days=Math.Max(1,(int)Math.Ceiling(length/speed/seconds));return days<=20;
 }
 static int HuntPower(Wo_DeployTeamCtrl target)=>(int)Math.Min(int.MaxValue,Math.Ceiling(Math.Max(1,target.GetCombatVal())*1.35));
 // Departure needs an advantage; a committed march only withdraws for a
 // major deficit, matching ordinary city attacks. Never reuse the 1.35 launch
 // margin as an every-day retreat threshold when marching lowers morale.
 static string HuntStrengthBlock(long power,Wo_DeployTeamCtrl target,bool committed){
  long minimum=committed?(long)Math.Ceiling(Math.Max(1,target.GetCombatVal())*.5):HuntPower(target);
  if(power<minimum)return committed?"major-power-deficit":"departure-power-insufficient";
  return null;
 }
 // A local hunt has a bounded round trip and no siege garrison.
 // Count unique retained units only. Incoming threats veto the hunt separately.
 static long HuntHomeFloor(DPEPLODJFLG c,GCABJCKPBLL f,Wo_DeployTeamCtrl leaving){
  if(IncomingHostile(c,f))return AttackHomeFoodFloor(c,f,leaving);
  var away=TeamTroops(leaving);long retained=0;
  if(c.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var u in c.AMPFPDCFKML.PBJLDMLAPFH)
   if(u!=null&&away.Add(u.Pointer))retained+=Math.Max(0,u.CMHBAAEHCPF);
  return Math.Max(10000,retained*30L);
 }
 sealed class HuntWait {
  public double Day;public long MinimumStock;public int Units,Officers;public string Owner;
  public HashSet<IntPtr> Roster;
 }
 static readonly Dictionary<string,HuntWait> huntWaits=new();
 static string HuntWaitKey(DPEPLODJFLG c,Wo_DeployTeamCtrl enemy)=>c.Pointer+"/"+HuntProbeKey(enemy);
 static void WaitForHuntFood(DPEPLODJFLG c,GCABJCKPBLL f,Wo_DeployTeamCtrl enemy,Wo_DeployTeamCtrl team){
  if(huntWaits.Count>=512)huntWaits.Clear();
  var row=c.AMPFPDCFKML;var roster=new HashSet<IntPtr>();
  if(row.PBJLDMLAPFH!=null)foreach(var u in row.PBJLDMLAPFH)if(u!=null)roster.Add(u.Pointer);
  roster.UnionWith(TeamTroops(team));
  long floor=HuntHomeFloor(c,f,team),trip=Math.Max(0L,(long)team.GetOneDayFood()*team.m_targetFoodDay-team.GetFood());
  huntWaits[HuntWaitKey(c,enemy)]=new(){Owner=f.GOFNAOOIJBI,Day=FDJBDOAONLG.PLOCBFJAEHB,MinimumStock=floor+trip,Units=roster.Count,Roster=roster,Officers=c.KMPECJMDLEB?.Count??0};
 }
 static bool WaitingForHuntFood(DPEPLODJFLG c,Wo_DeployTeamCtrl enemy){
  if(huntWaits.Count==0)return false;
  string key=HuntWaitKey(c,enemy);if(!huntWaits.TryGetValue(key,out var wait))return false;
  var row=c.AMPFPDCFKML;double age=FDJBDOAONLG.PLOCBFJAEHB-wait.Day;
  if(age>=0&&age<7&&row.FCCCAEMCIEL==wait.Owner&&row.CJOMACINGIP-ReservedFood(c.GNBJMIDPNMF)<wait.MinimumStock&&
     (c.KMPECJMDLEB?.Count??0)==wait.Officers&&row.PBJLDMLAPFH?.Count==wait.Units){
   bool unchanged=true;foreach(var u in row.PBJLDMLAPFH)if(u==null||!wait.Roster.Contains(u.Pointer)){unchanged=false;break;}
   if(unchanged)return true;
  }
  huntWaits.Remove(key);failedCombatProbes.Remove(c.GNBJMIDPNMF+"/"+HuntProbeKey(enemy));return false;
 }
 static bool HuntFoodSafe(DPEPLODJFLG c,GCABJCKPBLL f,Wo_DeployTeamCtrl army)=>
  OffensivePolicy.FoodSafe(c.AMPFPDCFKML.CJOMACINGIP,ReservedFood(c.GNBJMIDPNMF),HuntHomeFloor(c,f,army),army.GetOneDayFood(),army.m_targetFoodDay,army.GetFood());
 static IEnumerable<string> HuntSteps(GCABJCKPBLL f){
  if(!Ready()||!CurrentFaction(f))yield break;
  var initial=AttackTeams();var targets=initial.Where(Raider).ToArray();
  if(Gate("hunt-census:"+f.GOFNAOOIJBI,30))Note($"hunt-census faction={f.GOFNAOOIJBI} recognized={targets.Length} targets=[{string.Join(";",targets.Select(t=>t.m_id+":"+t.GetSoldierNum(false)+":"+t.m_bma.GNBJMIDPNMF))}]");
  if(targets.Length==0)yield break;
  foreach(var enemy in targets){
   if(!Raider(enemy)||enemy.m_warInfo!=null)continue;
   if(jointHunts.ContainsKey(MusterKey(f.GOFNAOOIJBI,enemy)))continue;
   var candidates=new List<(DPEPLODJFLG City,int Days)>();
   var region=JGPEBEJLCDM.OMNPCANJLCK(enemy.GetPosition());
   if(region?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)continue;
   var owned=f.LHGKFIOICMM();if(owned==null)yield break;
   // Materialize before yielding: a destroyed/moved target is checked again
   // below, never dereferenced by a deferred LINQ predicate on the next frame.
   foreach(var city in owned.ToArray().Where(c=>c?.AMPFPDCFKML!=null&&NearHuntRegion(c,f,region)).ToArray()){
    yield return "hunt-source";if(!CurrentFaction(f)||!Raider(enemy))break;
    if(city?.AMPFPDCFKML==null)continue;
    bool near=RaiderNear(city,f,enemy),permission=AttackPermission(city,f,city.AMPFPDCFKML.LDLIJCDHLGO),danger=IncomingHostile(city,f);
    var teams=AttackTeams();
    bool localDefense=HuntDefensePending(city,f,teams);
    if(Gate("hunt-source:"+enemy.m_id+":"+city.GNBJMIDPNMF,15)){var stock=HuntStock(city,f,teams);Note($"hunt-source target={enemy.m_id} definition={enemy.m_bma.GNBJMIDPNMF} city={city.GNBJMIDPNMF} localDefense={localDefense} near={near} policyAllowed={permission} incomingHostile={danger} homeUnits={stock.Home} readyUnits={stock.Ready} homeRaw={stock.Power} rawSurplus={stock.Budget} retention={Retention(city,f):F2} requiredAdjusted={HuntPower(enemy)} comparison=native-assembled-team cash={f.HEJGKKKAHMB} mobilization={MobilizationCost(city)}");}
    if(!near||!permission||danger||localDefense)continue;
    if(teams.Any(t=>t.m_belongPower==f.GOFNAOOIJBI&&(t.m_assembleCity==city.GNBJMIDPNMF&&t.m_deployState==BCLMBKEEEMG.Assemble||t.m_attackTarget?.Pointer==enemy.Pointer)))continue;
    if(huntOrders.Values.Any(o=>o.Faction==f.GOFNAOOIJBI&&o.TargetId==enemy.m_id&&LiveTeam(o.Team)))continue;
    // A safe rendezvous does not need to export its own garrison.
    // Donor eligibility is checked separately before every real assembly.
    if(HuntRoute(city,f,enemy,out int days))candidates.Add((city,days));else if(Gate("hunt-route:"+enemy.m_id+":"+city.GNBJMIDPNMF,15))Note($"hunt-block target={enemy.m_id} city={city.GNBJMIDPNMF} reason={(days>0?"travel-limit":"route-unavailable")} travelDays={days} limitDays=20");
   }
   var unavailable=new HashSet<IntPtr>();
   foreach(var choice in candidates.OrderBy(x=>x.Days)){
    yield return "hunt-dispatch";if(!CurrentFaction(f)||!Raider(enemy)||enemy.m_warInfo!=null)break;
    var c=choice.City;var gov=c.AMPFPDCFKML.LDLIJCDHLGO;
    if(!AttackPermission(c,f,gov)||IncomingHostile(c,f)||!RaiderNear(c,f,enemy))continue;
    var teams=AttackTeams();
    if(teams.Any(t=>t.m_belongPower==f.GOFNAOOIJBI&&(t.m_assembleCity==c.GNBJMIDPNMF&&t.m_deployState==BCLMBKEEEMG.Assemble||t.m_attackTarget?.Pointer==enemy.Pointer)))continue;
    var reserved=AttackReserved(teams);
    if(!ViableSource(c,teams,reserved)||MissionStock(c,f,teams,true,reserved).Budget<=0||f.HEJGKKKAHMB<MobilizationCost(c))continue;
    if(WaitingForHuntFood(c,enemy)){unavailable.Add(c.Pointer);continue;}
    if(!CombatProbeReady(c,HuntProbeKey(enemy),HuntPower(enemy),teams))continue;
    string failureKey=HuntWaitKey(c,enemy);
    var capacity=new HuntFailure();capacity.Sources[c.Pointer]=HuntReadiness(c,teams,reserved);
    if(!HuntRetryNeeded(failureKey,HuntPower(enemy),capacity))continue;
    if(!HuntRoute(c,f,enemy,out int days))continue;
    huntFailures.Remove(failureKey);
    Wo_DeployTeamCtrl team=null;
    try{
     // Native requested power can stop commander allocation before the final
     // adjusted army reaches HuntPower. Request the safe available pool;
     // GenerateSupport still enforces home troops/officers/food reserves.
     offenseGenerating=true;try{team=AssembleMission(c,int.MaxValue,teams,reserved,true);}finally{offenseGenerating=false;}
     if(!team){if(noExportableGroup)unavailable.Add(c.Pointer);FailedProbe(c,HuntProbeKey(enemy),HuntPower(enemy));Note($"hunt-block city={c.GNBJMIDPNMF} target={enemy.m_id} reason=native-assembly-empty-or-home-reserve detail={supportGenerationFailure}");continue;}
     team.m_targetFoodDay=Math.Max(foodDays.Value,days*2+15);
     int actual=team.GetCombatVal(),required=HuntPower(enemy);
     RememberHuntPower(c,enemy,team);
     Note($"hunt-power-probe city={c.GNBJMIDPNMF} target={enemy.m_id} rawSelected={RawArmy(team)} actualAdjusted={actual} requiredAdjusted={required} soldiers={team.GetSoldierNum(false)} sameScale=true");
     if(actual<required){DismissSupport(team);RememberHuntFailure(failureKey,capacity,actual);Note($"hunt-block city={c.GNBJMIDPNMF} target={enemy.m_id} reason=assembled-power-insufficient actualAdjusted={actual} requiredAdjusted={required}");continue;}
     string finalBlock=!Raider(enemy)||enemy.m_warInfo!=null?"target-ended":HuntDefensePending(c,f,AttackTeams())||IncomingHostile(c,f)?"source-invaded":!AttackPermission(c,f,gov)?"governor-policy":team.GetMorale()<60?"low-morale":!HuntFoodSafe(c,f,team)?"source-food-reserve":null;
     if(finalBlock!=null){
      if(finalBlock=="source-food-reserve"){unavailable.Add(c.Pointer);WaitForHuntFood(c,f,enemy,team);}
      Note($"hunt-block city={c.GNBJMIDPNMF} target={enemy.m_id} team={team.m_id} reason={finalBlock} actualAdjusted={actual} requiredAdjusted={required} morale={team.GetMorale()} cityFood={c.AMPFPDCFKML.CJOMACINGIP} reservedFood={ReservedFood(c.GNBJMIDPNMF)} homeFoodFloor={HuntHomeFloor(c,f,team)} loadedFood={team.GetFood()} dailyFood={team.GetOneDayFood()} plannedFoodDays={team.m_targetFoodDay}");
      DismissSupport(team);FailedProbe(c,HuntProbeKey(enemy),required);continue;
     }
     team.m_targetCity="";team.m_isEnterCity=false;team.m_attackTarget=enemy;
     huntOrders[team.Pointer]=new(){Team=team,Target=enemy,Id=team.m_id,TargetId=enemy.m_id,Faction=f.GOFNAOOIJBI,Source=c.GNBJMIDPNMF,Governor=gov,Started=FDJBDOAONLG.PLOCBFJAEHB,ProgressDay=FDJBDOAONLG.PLOCBFJAEHB,Position=team.GetPosition()};
     if(!team.gameObject.activeSelf)team.gameObject.SetActive(true);
     Note($"hunt-ordered team={team.m_id} target={enemy.m_id} definition={enemy.m_bma.GNBJMIDPNMF} source={c.GNBJMIDPNMF} faction={f.GOFNAOOIJBI} power={team.GetCombatVal()} required={HuntPower(enemy)} travelDays={days} nativeAssembly=true");break;
    }catch{if(team){huntOrders.Remove(team.Pointer);if(team.m_deployState==BCLMBKEEEMG.Assemble)DismissSupport(team);}throw;}
   }
   if(huntOrders.Values.Any(o=>o.Faction==f.GOFNAOOIJBI&&o.TargetId==enemy.m_id&&LiveTeam(o.Team)))continue;
   foreach(var phase in JointHuntSteps(f,enemy,candidates,unavailable))yield return phase;
   if(jointHunts.ContainsKey(MusterKey(f.GOFNAOOIJBI,enemy)))continue;
   foreach(var phase in HuntMusterSteps(f,enemy))yield return phase;
  }
 }
 static void EndHunt(HuntOrder o,string reason){
  var t=o.Team;DeleteJointHuntSave(o);huntOrders.Remove(t.Pointer);
  Note($"hunt-ended team={o.Id} target={o.TargetId} reason={reason} state={t.m_deployState} ownAdjusted={t.GetCombatVal()} ownSoldiers={t.GetSoldierNum(false)} morale={t.GetMorale()} food={t.GetFood()} enemyAdjusted={(LiveTeam(o.Target)&&o.Target.m_id==o.TargetId?o.Target.GetCombatVal():-1)} enemySoldiers={(LiveTeam(o.Target)&&o.Target.m_id==o.TargetId?o.Target.GetSoldierNum(false):-1)} committedMinimumRatio=0.50");
  if(t.m_warInfo!=null){campaignGoals[t.Pointer]=new(){Id=t.m_id,Faction=t.m_belongPower,Goal=o.Source,Returning=true};return;}
  if(t.m_deployState==BCLMBKEEEMG.Assemble){if(o.NativeMuster)CancelPendingMuster(t,o.Source);DismissSupport(t);return;}
  t.ClearTarget(false);t.StartCamp();
  var goal=new CampaignGoal{Id=t.m_id,Faction=t.m_belongPower,Goal=o.Source,Returning=true};campaignGoals[t.Pointer]=goal;
  work.Add("campaign:"+t.m_id,()=>RecoverCampaign(t,goal).GetEnumerator());
 }
 static string HuntBlock(HuntOrder o){
  if(!Raider(o.Target)||o.Target.m_id!=o.TargetId)return "target-ended";
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.Source,out var c)||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(o.Faction,out var f)||!AttackPermission(c,f,o.Governor))return "source-policy-changed";
  var anchor=c;
  if(!string.IsNullOrEmpty(o.RallyCity)&&(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(o.RallyCity,out anchor)||anchor.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI))return "rendezvous-owner-changed";
  if(IncomingHostile(c,f)||o.Team.m_deployState==BCLMBKEEEMG.Assemble&&HuntDefensePending(c,f,AttackTeams())||!RaiderNear(anchor,f,o.Target))return "defense-priority-or-target-left";
  if(o.Team.m_deployState==BCLMBKEEEMG.Assemble&&o.Team.m_targetFoodDay>0&&!HuntFoodSafe(c,f,o.Team))return "source-food-reserve";
  string strength=HuntStrengthBlock(o.Team.GetCombatVal(),o.Target,o.Team.m_deployState!=BCLMBKEEEMG.Assemble);
  if(strength!=null)return strength;
  if(o.Team.GetMorale()<40)return "low-morale";
  if(!HuntRoute(anchor,f,o.Target,out int days))return "route-unavailable";
  if(o.Team.m_deployState!=BCLMBKEEEMG.Assemble&&o.Team.GetFood()<(long)Math.Max(1,o.Team.GetOneDayFood())*(days+5))return "return-food-reserve";
  return null;
 }
 static bool GuardHuntStart(Wo_DeployTeamCtrl t){
  if(!t||!huntOrders.TryGetValue(t.Pointer,out var o)||o.Id!=t.m_id)return true;
  if(o.Joint!=null){if(!o.Joint.Approved||o.Joint.NativeMuster&&(t.m_listAssemblyCtrl?.Count??0)>0)return false;if(HandoffJointBattle(o.Joint))return true;string reason=JointHuntBlock(o.Joint);if(reason==null)return true;AbortJointHunt(o.Joint,reason);return false;}
  string block=HuntBlock(o);if(block==null)return true;EndHunt(o,block);return false;
 }
 static void RestoreSavedHunt(Wo_DeployTeamCtrl t){
  RestoreJointHunts();
  // Native saves preserve the existing attack target, not this mod's progress
  // dictionary. Reattach monitoring to that SAME raider order after loading.
  if(!t||huntOrders.ContainsKey(t.Pointer)||!Raider(t.m_attackTarget)||!CampaignControlled(t,out _)
   ||t.m_warInfo!=null||t.m_targetWarInfo!=null||t.m_mergeTarget||!string.IsNullOrEmpty(t.m_targetCity)
   ||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity??"",out var source)||source?.AMPFPDCFKML?.FCCCAEMCIEL!=t.m_belongPower)return;
  double day=FDJBDOAONLG.PLOCBFJAEHB;
  // Native saves retain the attack order, but a merged rear-city leader keeps
  // its original home. Restore the target-area anchor without rewriting home.
  var rally=JGPEBEJLCDM.OMNPCANJLCK(t.m_attackTarget.GetPosition());
  string rallyId=!RaiderNear(source,FDJBDOAONLG.FNILOFPFKJE[t.m_belongPower],t.m_attackTarget)&&rally?.AMPFPDCFKML?.FCCCAEMCIEL==t.m_belongPower?rally.GNBJMIDPNMF:null;
  huntOrders[t.Pointer]=new(){Team=t,Target=t.m_attackTarget,Id=t.m_id,TargetId=t.m_attackTarget.m_id,Faction=t.m_belongPower,Source=t.m_assembleCity,RallyCity=rallyId,Governor=source.AMPFPDCFKML.LDLIJCDHLGO,Started=day,ProgressDay=day,Position=t.GetPosition(),Departed=t.m_deployState!=BCLMBKEEEMG.Assemble};
  Note($"hunt-order-restored team={t.m_id} target={t.m_attackTarget.m_id} source={t.m_assembleCity} existingNativeOrder=true");
 }
 static void CheckHunt(HuntOrder o){
  if(o.Joint!=null){CheckJointHunt(o.Joint);return;}
  var t=o.Team;
  if(!LiveTeam(t)||t.m_id!=o.Id||t.m_belongPower!=o.Faction){huntOrders.Remove(t.Pointer);return;}
  if(ManualProtected(t)||t.m_isPrivate||t.IncludePlayer()||t.m_responseToPlayer){huntOrders.Remove(t.Pointer);return;}
  if(t.m_warInfo!=null){EndHunt(o,"joined-battle");return;}
  if(t.m_attackTarget?.Pointer!=o.Target.Pointer){huntOrders.Remove(t.Pointer);return;}
  if(Wo_DeployTeamCtrl.NDFIABLMDEC)return; // transient native city obstacles are not a failed hunt route
  double day=FDJBDOAONLG.PLOCBFJAEHB;
  if(!DecisionDue("hunt-progress:"+t.m_id,o.Faction,t.Pointer,"",true))return;o.Checked=Math.Floor(day);
  string block=HuntBlock(o);if(block!=null){EndHunt(o,block);return;}
  if(t.m_deployState==BCLMBKEEEMG.Assemble){o.Departed=false;o.ProgressDay=day;o.Position=t.GetPosition();if(day-o.Started>30)EndHunt(o,"assembly-timeout");return;}
  if(t.m_deployState==BCLMBKEEEMG.Camp)t.SetAttackTarget(o.Target,false);
  if(!o.Departed){o.Departed=true;o.ProgressDay=day;o.Position=t.GetPosition();}
  if(Vector3.Distance(t.GetPosition(),o.Position)>.5f){o.Position=t.GetPosition();o.ProgressDay=day;}
  else if(day-o.ProgressDay>=3){
   if(RetryNativeMarch(t,o.Target.GetPosition(),"stationary-hunt-order"))o.ProgressDay=day;
   return;
  }
 }
}
