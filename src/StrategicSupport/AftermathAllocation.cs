using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public sealed partial class StrategicSupport {
 static readonly Dictionary<string,(double Day,long Food,Vector3 Position)> splitFailures=new();
 static string SplitDecision(Wo_DeployTeamCtrl t,string destination,List<KABCPBBBEHB> proposed)=>
  $"{t.Pointer}/{t.m_id}/{t.m_warInfo?.Pointer}/{t.m_warInfo?.DJCAONNAOAG}/{destination}/"+string.Join(",",proposed.Select(x=>x.Pointer.ToInt64()).OrderBy(x=>x));
 static bool SplitReady(Wo_DeployTeamCtrl t,string key){
  if(!splitFailures.TryGetValue(key,out var last))return true;
  double age=FDJBDOAONLG.PLOCBFJAEHB-last.Day;
  return age<0||age>=3||t.GetFood()>last.Food||Vector3.Distance(t.GetPosition(),last.Position)>1;
 }
 static void UndoSplit(Wo_DeployTeamCtrl parent,Wo_DeployTeamCtrl child,string key,string reason){
  int id=child.m_id;child.MergeToTeam(parent);
  if(key!=null){
   if(splitFailures.Count>=512)splitFailures.Clear();
   splitFailures[key]=(FDJBDOAONLG.PLOCBFJAEHB,parent.GetFood(),parent.GetPosition());
  }
  Note($"split-rollback parent={parent.m_id} child={id} reason={reason}");
 }
 // Native GenDivideTeam's argument is combat power, NOT soldier count. Its
 // internal 1.1 multiplier is bounded here; whole officer/troop groups move.
 static Wo_DeployTeamCtrl SplitFieldArmy(Wo_DeployTeamCtrl source,long maximumPower)=>SplitArmyCore(source,maximumPower,false);
 static Wo_DeployTeamCtrl SplitArmyCore(Wo_DeployTeamCtrl source,long maximumPower,bool worldBattle){
  if(!source||ManualProtected(source)||source.m_warInfo!=null&&(!worldBattle||IsDirect(source.m_warInfo))||source.m_isStarting||source.m_isPrivate||source.IncludePlayer()||source.m_listHero==null||source.m_listHero.Count<2||maximumPower<2)return null;
  var before=TeamTroops(source);long soldiers=source.GetSoldierNum(false),food=source.GetFood();
  int budget=(int)Math.Min(int.MaxValue,Math.Floor(maximumPower/1.100001));if(budget<1)return null;
  var child=source.GenDivideTeam(budget);if(!child)return null;
  var left=TeamTroops(source);var moved=TeamTroops(child);bool intact=left.Count>0&&moved.Count>0&&!left.Overlaps(moved);
  left.UnionWith(moved);intact&=left.SetEquals(before)&&source.GetSoldierNum(false)+(long)child.GetSoldierNum(false)==soldiers&&source.GetFood()+(long)child.GetFood()==food;
  if(!intact||child.GetCombatVal()>maximumPower){child.MergeToTeam(source);Note($"army-split-reverted source={source.m_id} reason={(intact?"native-budget":"conservation-check")}");return null;}
  // GetOne reuses native objects: GenDivideTeam copies ownership/troops but
  // does not clear old attack/merge/temporary orders. StartCamp also skips its
  // state change while the new child's visual model has not been created.
  // Normalize only this freshly split object, before any routing/eligibility.
  missions.Remove(child.Pointer);campaignGoals.Remove(child.Pointer);defenseOrders.Remove(child.Pointer);coverOrders.Remove(child.Pointer);capacityOrders.Remove(child.Pointer);reliefLoans.Remove(child.Pointer);fieldReliefOrders.Remove(child.Pointer);
  child.ClearTarget(false);child.m_attackTarget=null;child.m_mergeTarget=null;child.m_responseTeam=null;child.m_responseTeamAI=null;child.m_responseToPlayer=false;
  child.m_warInfo=null;child.m_targetWarInfo=null;child.m_targetCity="";child.m_tmpTargetCity="";child.m_targetCamp="";child.m_isEnterCity=false;child.m_isStarting=false;
  child.m_listMovePos?.Clear();child.EFKKOGLBEDJ?.Clear();child.SetDeployState(BCLMBKEEEMG.Camp);
  if(!child.gameObject.activeSelf)child.gameObject.SetActive(true);
  Note($"army-split source={source.m_id} child={child.m_id} retained={source.GetSoldierNum(false)} detached={child.GetSoldierNum(false)} unitsConserved=true foodConserved=true");return child;
 }
 static long HomeProtectionNeed(DPEPLODJFLG city,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams){
  long danger=0;int units=0;var reserved=AttackReserved(teams);var counted=new HashSet<IntPtr>();
  foreach(var a in city.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&!reserved.Contains(a.Pointer)&&a.CMHBAAEHCPF>0&&counted.Add(a.Pointer))units++;
  if(city.PPDFGFECLKN!=null)foreach(var n in city.PPDFGFECLKN)if(n?.AMPFPDCFKML!=null&&War(f,n.AMPFPDCFKML.FCCCAEMCIEL))danger+=ReservePowerWithRoster(n,reserved);
  double deadline=3*Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD());
  foreach(var t in teams)if(t&&(t.m_targetCity==city.GNBJMIDPNMF||t.m_warInfo?.OMPCBHNDCGN?.GNBJMIDPNMF==city.GNBJMIDPNMF)&&War(f,t.m_belongPower)){danger+=RawArmy(t);deadline=Math.Min(deadline,t.m_warInfo!=null?0:TeamArrival(t,city.BKBGONADDJA));}
  long home=ReservePowerWithRoster(city,reserved);int minimum=OccupationVulnerable(city)?Math.Max(2,minUnits.Value):minUnits.Value;
  // Credit only committed, timely arrivals, never hypothetical donor capacity.
  foreach(var t in teams)if(t&&t.m_belongPower==f.GOFNAOOIJBI&&t.m_warInfo==null&&t.m_isEnterCity&&t.m_targetCity==city.GNBJMIDPNMF&&t.m_deployState==BCLMBKEEEMG.Expedition&&!t.m_isStarting&&TeamArrival(t,city.BKBGONADDJA)<=deadline){
   var arriving=TeamTroops(t);arriving.ExceptWith(counted);if(arriving.Count==0)continue;home+=RawArmy(t);units+=arriving.Count;counted.UnionWith(arriving);
  }
  home+=TimelyConvoyDefense(city,f,deadline,counted,out int cargoUnits);units+=cargoUnits;
  long deficit=Math.Max(0,(long)Math.Ceiling(danger*Math.Round(coverage.Value,3))-home);
  return Math.Max(deficit,Math.Max(0,minimum-units)*(long)Math.Max(1000,LAOCCPECILG.ELJOEEEBFDI));
 }
 static IEnumerable<string> AftermathHomeSteps(Wo_DeployTeamCtrl t,CampaignGoal goal,GCABJCKPBLL f){
  if(goal.Returning)yield break;
  var ids=new HashSet<string>();if(!string.IsNullOrEmpty(t.m_assembleCity))ids.Add(t.m_assembleCity);
  if(t.m_listHero!=null)foreach(var h in t.m_listHero)if(!string.IsNullOrEmpty(h?.AMPFPDCFKML?.GDOGLAMADHM))ids.Add(h.AMPFPDCFKML.GDOGLAMADHM);
  var local=JGPEBEJLCDM.OMNPCANJLCK(t.GetPosition());if(local?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&OccupationVulnerable(local))ids.Add(local.GNBJMIDPNMF);
  if(goal.CompletedOrder&&!string.IsNullOrEmpty(goal.Goal))ids.Add(goal.Goal);
  var needs=new List<(DPEPLODJFLG City,long Power)>();
  foreach(var id in ids){
   yield return "aftermath-home-audit";if(!SameCamp(t,goal))yield break;
   if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(id,out var c)||c.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)continue;
   var teams=AttackTeams();long need=HomeProtectionNeed(c,f,teams);if(need>0)needs.Add((c,need));
  }
  int dispatched=0;foreach(var item in needs.OrderByDescending(n=>n.Power)){
   yield return "aftermath-home-allocation";if(!SameCamp(t,goal))yield break;
   var c=item.City;var teams=AttackTeams();long need=HomeProtectionNeed(c,f,teams);if(need<=0)continue;
   int room=CapacityRoom(c,teams,t);if(room<=0||c.NPKOEOFGNCK()||!CampaignRoute(t,c,f,out int days)){goal.Returning=true;continue;}
   // Reserving home defense takes precedence over optional new conquest. If
   // a single commander cannot be divided, send that army home as a whole.
   int totalPower=t.GetCombatVal();long raw=Math.Max(1,RawArmy(t));long desired=Math.Min(totalPower,Math.Max(1,(long)Math.Ceiling(totalPower*Math.Min(1d,need/(double)raw))));
   if(!ReturnEndpointSafe(t,c,f,teams,false))continue;
   var prefix=new List<KABCPBBBEHB>();
   long planned=HomeSplitPlan(t,c,teams,room,desired,prefix);
   string key=planned>1?SplitDecision(t,"garrison/"+c.Pointer,prefix):null;
   var child=key!=null&&SplitReady(t,key)?SplitFieldArmy(t,planned):null;
   if(child){
    var fresh=AttackTeams();
    if(!ReturnEndpointSafe(child,c,f,fresh,true)||!DestinationFoodSafe(c,fresh,child)||!CampaignRoute(child,c,f,out days)||child.GetFood()<child.GetOneDayFood()*(long)(days+5)){
     UndoSplit(t,child,key,"garrison-postcheck");child=null;
    }
   }
   if(child){
    var order=new CampaignGoal{Id=child.m_id,Faction=f.GOFNAOOIJBI,Goal=c.GNBJMIDPNMF,Returning=true,CompletedOrder=goal.CompletedOrder};campaignGoals[child.Pointer]=order;
    if(CampaignMove(child,order,c,true,"restore-contributing-city-defense",days)){dispatched++;Report($"aftermath-allocation original={t.m_id} detachment={child.m_id} city={c.GNBJMIDPNMF} role={(local?.Pointer==c.Pointer?"occupation-garrison":"home-return")} soldiers={child.GetSoldierNum(false)}",()=>Military(child.m_belongPower,"전후 병력 배치",JTeam(child)+" → "+JCity(c.GNBJMIDPNMF),child.GetSoldierNum(false)));}
    else {campaignGoals.Remove(child.Pointer);UndoSplit(t,child,key,"garrison-order");goal.Returning=true;}
   }else if(TeamTroops(t).Count<=room&&DestinationFoodSafe(c,teams,t)){
    goal.Returning=true;CampaignMove(t,goal,c,true,"home-defense-requires-undivided-army",days);yield break;
   }else goal.Returning=true;
   if(dispatched>=4){goal.Returning=true;break;}
  }
  // A small detachment may be all the destination can receive. Do not let
  // the main army invade again while any contributing home remains exposed.
  if(!goal.Returning&&SameCamp(t,goal))foreach(var item in needs){yield return "aftermath-residual-defense";if(!SameCamp(t,goal))yield break;
   if(item.City.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&HomeProtectionNeed(item.City,f,AttackTeams())>0){goal.Returning=true;Note($"aftermath-hold-offense team={t.m_id} city={item.City.GNBJMIDPNMF} reason=residual-home-defense");break;}
  }
 }
 // Predict the native split's WHOLE officer groups before creating a child.
 // GenDivideTeam sorts a copy with FNBBFKOOCLE, walks it backwards and sums
 // KCDPGJMNHBD(hero, firstUnit). Total combat-power / total-slot averages are
 // not a capacity bound; halving that average can jump over every valid split.
 static long ReturnSplitPower(Wo_DeployTeamCtrl t,int room)=>SplitPrefix(t,room,long.MaxValue,null);
 static long SplitPrefix(Wo_DeployTeamCtrl t,int room,long cap,List<KABCPBBBEHB> selected)=>PlanPrefix(t,room,cap,selected,null,long.MaxValue);
 // For post-battle moves, constrain the native command prefix by exact
 // five-day destination stock and available slots BEFORE GenDivideTeam.
 static long HomeSplitPlan(Wo_DeployTeamCtrl t,DPEPLODJFLG city,List<Wo_DeployTeamCtrl> teams,int room,long cap,List<KABCPBBBEHB> selected){
  long food=FoodHeadroom(city,teams,null,null,out var existing);
  if(food<0||room<=0||cap<2)return 0;
  return PlanPrefix(t,room,cap,selected,existing,food);
 }
 static long PlanPrefix(Wo_DeployTeamCtrl t,int room,long cap,List<KABCPBBBEHB> selected,Dictionary<IntPtr,int> existing,long food){
  int limit=(int)Math.Min(int.MaxValue,Math.Floor(cap/1.100001));
  if(!t||room<=0||t.m_listHero==null||t.m_listHero.Count<2||t.m_dicDeployArmy==null)return 0;
  var sorted=new Il2CppSystem.Collections.Generic.List<COAEICEFHJA>();
  foreach(var h in t.m_listHero){if(h==null||!t.m_dicDeployArmy.ContainsKey(h.GNBJMIDPNMF))return 0;sorted.Add(h);}
  JGPEBEJLCDM.FNBBFKOOCLE(ref sorted,0,sorted.Count-1);
  var seen=new HashSet<IntPtr>();long power=0;int picked=0;
  for(int i=sorted.Count-1;i>=0;i--){
   var h=sorted[i];var list=t.m_dicDeployArmy[h.GNBJMIDPNMF];if(list==null)return 0;
   var group=new HashSet<IntPtr>();long groupPower=0;
   for(int j=0;j<list.Count;j++){var unit=list[j];if(unit==null||!group.Add(unit.Pointer)||seen.Contains(unit.Pointer))return 0;groupPower+=Math.Max(0,unit.KCDPGJMNHBD(h,j==0));}
   if(existing!=null){
    if(power+groupPower>=limit*1.1f||picked+1==sorted.Count||seen.Count+group.Count>room)break;
    long cost=0;foreach(var unit in list)if(!existing.ContainsKey(unit.Pointer))cost+=5L*Math.Max(0,unit.CMHBAAEHCPF);
    if(cost>food)break;
    food-=cost;foreach(var unit in list)selected.Add(unit);
   }else if(selected!=null){
    if(power+groupPower>=limit*1.1f)break;
    if(picked+1==sorted.Count||seen.Count+group.Count>room)return 0;
    foreach(var unit in list)selected.Add(unit);
   }else if(seen.Count+group.Count>room||picked+1==sorted.Count)break;
   seen.UnionWith(group);power+=groupPower;picked++;
  }
  if(picked==0||seen.Count==0||power<=0||power>int.MaxValue-4096L)return 0;
  // Native comparison is strict and uses float budget*1.1. Include the exact
  // prefix even near float rounding boundaries; post-split guards remain.
  int nativeBudget=(int)Math.Floor(power/1.1)+1;
  while((float)nativeBudget*1.1f<=(float)power)nativeBudget++;
  long result=(long)Math.Ceiling(nativeBudget*1.100001);
  return existing!=null&&result>cap?0:result;
 }
 static IEnumerable<string> ReturnPartitionSteps(Wo_DeployTeamCtrl t,CampaignGoal goal,GCABJCKPBLL f){
  foreach(var phase in ReturnProvisionSteps(t,goal,f))yield return phase;
  if(!SameCamp(t,goal))yield break;
  var roads=new NearestReturnRoads(t.GetPosition(),f);
  bool Eligible(DPEPLODJFLG c)=>c.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&ReturnGroupFits(t,CapacityRoom(c,AttackTeams(),t))&&!c.NPKOEOFGNCK()&&!IncomingHostile(c,f);
  while(SameCamp(t,goal)){
   if(RetainThreatenedLocalDefense(t,goal,f))yield break;
   foreach(var phase in roads.Next(()=>SameCamp(t,goal),Eligible))yield return "return-partition-"+phase;
   if(roads.City==null)yield break;
   yield return "return-partition-order";if(!SameCamp(t,goal))yield break;
   if(RetainThreatenedLocalDefense(t,goal,f))yield break;
   var city=roads.City;var teams=AttackTeams();int room=CapacityRoom(city,teams,t),count=TeamTroops(t).Count;
   if(room<=0||!CampaignRoute(t,city,f,out int days)||!ReturnEndpointSafe(t,city,f,teams,false))continue;
   if(count<=room){if(DestinationFoodSafe(city,teams,t)&&CampaignMove(t,goal,city,true,"distributed-return-remainder",days)){Note($"return-search team={t.m_id} routesChecked={roads.RoutesChecked} deferredFarCities={roads.Pruned} basis=validated-native-road");yield break;}continue;}
   var prefix=new List<KABCPBBBEHB>();
   long limit=HomeSplitPlan(t,city,teams,room,long.MaxValue,prefix);if(limit<2)continue;
   var key=SplitDecision(t,"partition/"+city.Pointer,prefix);if(!SplitReady(t,key))continue;
   var child=SplitFieldArmy(t,limit);if(!child)continue;
   var fresh=AttackTeams();
   string failure=!ReturnEndpointSafe(child,city,f,fresh,true)?"destination-changed":!DestinationFoodSafe(city,fresh,child)?"destination-food":!CampaignRoute(child,city,f,out days)?"child-route:"+reliefRouteFailure:null;
   if(failure!=null){UndoSplit(t,child,key,failure);continue;}
   var order=new CampaignGoal{Id=child.m_id,Faction=f.GOFNAOOIJBI,Goal=city.GNBJMIDPNMF,Returning=true,CompletedOrder=goal.CompletedOrder,ExitWar=goal.ExitWar,ExitName=goal.ExitName,ExitParent=goal.ExitParent,ExitPosition=goal.ExitPosition};campaignGoals[child.Pointer]=order;
   if(CampaignMove(child,order,city,true,"distributed-return-capacity-and-officers",days))Note($"return-partition original={t.m_id} child={child.m_id} city={city.GNBJMIDPNMF} units={TeamTroops(child).Count} officers={child.m_listHero?.Count} soldiers={child.GetSoldierNum(false)} tier={BorderTier(city,f)} reservedRoom={room}");
   else {Note($"return-split-rejected original={t.m_id} child={child.m_id} city={city.GNBJMIDPNMF} reason=commit-state-or-native-order state={child.m_deployState} camp={CampIdle(child)} controlled={CampaignControlled(child,out _)}");campaignGoals.Remove(child.Pointer);UndoSplit(t,child,key,"partition-order");}
  }
 }

}
