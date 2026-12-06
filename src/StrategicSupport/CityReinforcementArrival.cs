using System;using HarmonyLib;using UnityEngine;
public sealed partial class StrategicSupport {
 [ThreadStatic]static Wo_DeployTeamCtrl cityTriggerTeam;
 [ThreadStatic]static int cityTriggerId;
 [ThreadStatic]static DPEPLODJFLG cityTriggerCity;
 struct CityTriggerSnapshot {public Wo_DeployTeamCtrl Team;public int Id;public DPEPLODJFLG City;}
 static bool BeforeSplitReadmission(BKEDHFGELMK __instance,Wo_DeployTeamCtrl __0){
  try{
   if(!LeavingSplitFront(__0,__instance))return true;
   if(Gate("split-admission:"+__0.m_id,5))Note($"front-entry-deferred team={__0.m_id} war={__instance.DJCAONNAOAG} reason=leaving-origin-front");
   return false;
  }catch(Exception e){Error(e);return true;}
 }
 static bool LeavingSplitFront(Wo_DeployTeamCtrl t,BKEDHFGELMK w){
  if(!t||w==null||!campaignGoals.TryGetValue(t.Pointer,out var g)||g.ExitWar==null||!Same(g.ExitWar,w)||
     g.ExitName!=w.DJCAONNAOAG||g.Id!=t.m_id||g.Faction!=t.m_belongPower)return false;
  // The native admission callback can run after ClearTarget, or after the
  // parent has already been selected as a merge target. Neither is a new
  // order. Keep ownership until the outgoing column clears the contact area.
  if(Vector3.Distance(g.ExitPosition,t.GetPosition())>5||FDJBDOAONLG.PLOCBFJAEHB<g.OrderedDay){g.ExitWar=null;return false;}
  if(!enabled.Value||!g.Returning||!g.Ordered||string.IsNullOrEmpty(g.OrderTarget)||g.OrderTarget!=g.Goal||
     // IsPlayerTeam includes player-affiliated regular armies. This guard
     // already requires our exact automatic detachment and original war.
     t.m_isPrivate||t.IncludePlayer()||ManualProtected(t)||t.m_responseToPlayer||
     t.m_targetWarInfo!=null||t.m_warInfo!=null&&!Same(t.m_warInfo,w)||t.m_mergeTarget&&t.m_mergeTarget.m_id!=g.ExitParent||t.m_targetVillage!=null||t.m_targetPass!=null||
     !string.IsNullOrEmpty(t.m_targetCamp)||(!string.IsNullOrEmpty(t.m_targetCity)&&g.OrderTarget!=t.m_targetCity)||
     missions.ContainsKey(t.Pointer)||fieldReliefOrders.ContainsKey(t.Pointer)||defenseOrders.ContainsKey(t.Pointer)||coverOrders.ContainsKey(t.Pointer)||
     !AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(g.OrderTarget,out var home)||home?.AMPFPDCFKML?.FCCCAEMCIEL!=g.Faction)return false;
  if(t.m_attackTarget&&!Same(t.m_attackTarget.m_warInfo,w))return false;
  // Empty city/entry flags are transient during native battle admission.
  return true;
 }
 static class CityTriggerScope {
  public static void Hook(Harmony h){
   HarmonyMethod H(string n)=>new HarmonyMethod(typeof(CityTriggerScope),n);
   h.Patch(AccessTools.Method(typeof(Ci_CityCtrl),"OnTriggerEnter"),prefix:H(nameof(BeginCityTrigger)),finalizer:H(nameof(EndCityTrigger)));
  }
  static bool BeginCityTrigger(Ci_CityCtrl __instance,Collider __0,out CityTriggerSnapshot __state){
   __state=new(){Team=cityTriggerTeam,Id=cityTriggerId,City=cityTriggerCity};
   cityTriggerTeam=null;cityTriggerId=0;cityTriggerCity=null;
   if(!enabled.Value||!battleSupport.Value||!__instance||!__0)return true;
   var t=__0.GetComponent<Wo_DeployTeamCtrl>();if(!t)return true;
   cityTriggerTeam=t;cityTriggerId=t.m_id;cityTriggerCity=__instance.m_cityObject;
   try{
    if(campaignGoals.TryGetValue(t.Pointer,out var g)&&g.ExitWar!=null&&g.ExitWar.OMPCBHNDCGN?.Pointer==cityTriggerCity?.Pointer&&LeavingSplitFront(t,g.ExitWar))return false;
    if(cityTriggerCity!=null&&t.m_targetCity==cityTriggerCity.GNBJMIDPNMF&&YieldForeignSiege(t))return false;
   }catch(Exception e){Error(e);}
   return true;
  }
  static void EndCityTrigger(CityTriggerSnapshot __state){cityTriggerTeam=__state.Team;cityTriggerId=__state.Id;cityTriggerCity=__state.City;}
 }
 static bool KeepCityBattleReinforcement(Wo_DeployTeamCtrl t,bool returnArmy,bool removeArmy){
  // Preserve the native trigger and its unrelated interactions. Only its
  // isolated-army retirement may not delete a committed, living reinforcement.
  if(!returnArmy||removeArmy||!t||!cityTriggerTeam||cityTriggerTeam.Pointer!=t.Pointer||cityTriggerId!=t.m_id||cityTriggerCity==null
    ||!Ready()||!battleSupport.Value||t.m_isPrivate||t.IncludePlayer()||t.IsPlayerTeam()||ManualProtected(t)||t.m_isStarting||t.m_responseToPlayer
    ||t.m_isEnterCity||t.m_warInfo!=null||t.m_deployState!=BCLMBKEEEMG.Expedition||OtherCampaignOrder(t)
    ||!string.IsNullOrEmpty(t.m_targetCity)||t.GetFood()<=0||t.GetMorale()<=0||!InterceptorHasSoldiers(t))return false;
  var war=t.m_targetWarInfo;
  if(war==null||war.OMPCBHNDCGN?.Pointer!=cityTriggerCity.Pointer||(WarSide(war,t.m_belongPower)<0&&!AlliedTransit(t,war))
    ||Soldiers(war,0,IsDirect(war))<=0||Soldiers(war,1,IsDirect(war))<=0
    ||!missions.TryGetValue(t.Pointer,out var m)||!ValidMission(m))return false;
  if(Gate("city-support-retirement:"+t.m_id,30))Note($"city-reinforcement-retained team={t.m_id} city={cityTriggerCity.GNBJMIDPNMF} war={war.DJCAONNAOAG} reason=committed-reinforcement-not-solo-raid nativeJoinPreserved=true");
  return true;
 }
}
