using System;using HarmonyLib;using UnityEngine;
public sealed partial class StrategicSupport {
 // Native UpdateOneDay retires non-controlled marching/camped armies below
 // 20 remaining days (10 for interceptors). Keep that reserve in the manifest,
 // in addition to the existing 15-day post-arrival/round-trip allowance.
 const int TransitArrivalReserveDays=35;
 [ThreadStatic]static Wo_DeployTeamCtrl dailyFoodTeam;
 [ThreadStatic]static int dailyFoodId;
 struct DailyFoodSnapshot {public Wo_DeployTeamCtrl Team;public int Id;}
 static class DailyFoodScope {
  public static void Hook(Harmony h){
   HarmonyMethod H(string n)=>new HarmonyMethod(typeof(DailyFoodScope),n);
   h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"UpdateOneDay"),prefix:H(nameof(Begin)),finalizer:H(nameof(End)));
  }
  static void Begin(Wo_DeployTeamCtrl __instance,out DailyFoodSnapshot __state){__state=new(){Team=dailyFoodTeam,Id=dailyFoodId};dailyFoodTeam=__instance;dailyFoodId=__instance?__instance.m_id:0;}
  static void End(DailyFoodSnapshot __state){dailyFoodTeam=__state.Team;dailyFoodId=__state.Id;}
 }
 static bool KeepProvisionedSupport(Wo_DeployTeamCtrl t,bool returnArmy,bool removeArmy){
  // Only the native day's false/false low-reserve dismissal is eligible.
  // Zero food, zero morale, death, manual dismissal and city/battle cleanup
  // keep their original paths. Never add food or transfer troops here.
  if(returnArmy||removeArmy||!t||!dailyFoodTeam||dailyFoodTeam.Pointer!=t.Pointer||dailyFoodId!=t.m_id
    ||!Ready()||!battleSupport.Value||t.m_isPrivate||t.IncludePlayer()||ManualProtected(t)||t.m_isStarting
    ||t.m_warInfo!=null||t.m_isEnterCity||t.m_deployState!=BCLMBKEEEMG.Expedition||OtherCampaignOrder(t)
    ||!string.IsNullOrEmpty(t.m_targetCity)||t.GetMorale()<=0)return false;
  var war=t.m_targetWarInfo;
  if(war==null||(WarSide(war,t.m_belongPower)<0&&!AlliedTransit(t,war))||Soldiers(war,0,IsDirect(war))<=0||Soldiers(war,1,IsDirect(war))<=0
    ||!missions.TryGetValue(t.Pointer,out var mission)||!ValidMission(mission))return false;
  int food=t.GetFood(),daily=t.GetOneDayFood();int cutoff=t.m_responseToPlayer?10:20;
  if(food<=0||daily<=0||food/(long)daily>=cutoff)return false;
  var road=t.m_listMovePos;float speed=t.GetMoveSpeed();double day=JGPEBEJLCDM.LFNFDGLKAMD();
  if(road==null||road.Count==0||road.Count>1024||speed<=0||!double.IsFinite(day)||day<=0
    ||Vector3.Distance(road[road.Count-1],war.HBDCHNBAMFL)>3)return false;
  double length=0;var at=t.GetPosition();foreach(var point in road){length+=Vector3.Distance(at,point);at=point;}
  double needed=Math.Ceiling(length/speed/day)+2;
  if(!double.IsFinite(needed)||food/(double)daily<needed)return false;
  if(Gate("support-food-retirement:"+t.m_id,30))Note($"support-food-retirement-deferred team={t.m_id} war={war.DJCAONNAOAG} remainingDays={food/(double)daily:F2} arrivalDays={needed-2:F2} nativeCutoff={cutoff} foodUnchanged=true routeSearch=false");
  return true;
 }
}
