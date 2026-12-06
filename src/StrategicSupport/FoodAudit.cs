using System;
using System.Collections.Generic;
using HarmonyLib;

public sealed partial class StrategicSupport {
 sealed class FoodDayAudit {public FoodDayAudit Previous;public IntPtr Team;public int Id,Before,NativeDaily=-1;}
 sealed class FoodLedger {public int Id,LastFood,Days;public bool Seen;public long DailySpent,OtherDailyDelta,BetweenDaysDelta;}
 [ThreadStatic] static FoodDayAudit foodDayAudit;
 static readonly Dictionary<IntPtr,FoodLedger> foodLedger=new();
 static void HookFoodAudit(Harmony h){
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"UpdateOneDay"),prefix:new HarmonyMethod(typeof(StrategicSupport),nameof(BeforeFoodDay)),finalizer:new HarmonyMethod(typeof(StrategicSupport),nameof(AfterFoodDay)));
  h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"GetOneDayFood"),postfix:new HarmonyMethod(typeof(StrategicSupport),nameof(ObserveNativeDailyFood)));
 }
 static void BeforeFoodDay(Wo_DeployTeamCtrl __instance,out FoodDayAudit __state){
  __state=null;if(enabled?.Value!=true||autoSupply?.Value!=true||!__instance||__instance.m_warInfo==null)return;
  try{__state=new(){Previous=foodDayAudit,Team=__instance.Pointer,Id=__instance.m_id,Before=__instance.GetFood()};foodDayAudit=__state;}catch(Exception e){Error(e);}
 }
 static void ObserveNativeDailyFood(Wo_DeployTeamCtrl __instance,int __result){
  var a=foodDayAudit;if(a!=null&&__instance?.Pointer==a.Team&&__instance.m_id==a.Id)a.NativeDaily=Math.Max(0,__result);
 }
 static void AfterFoodDay(Wo_DeployTeamCtrl __instance,FoodDayAudit __state){
  if(__state==null)return;foodDayAudit=__state.Previous;
  try{
   if(!__instance||__instance.Pointer!=__state.Team||__instance.m_id!=__state.Id)return;
   if(!foodLedger.TryGetValue(__state.Team,out var entry)||entry.Id!=__state.Id){
    if(foodLedger.Count>=512)foodLedger.Clear();foodLedger[__state.Team]=entry=new(){Id=__state.Id};
   }
   int after=__instance.GetFood();long delta=(long)after-__state.Before;
   if(entry.Seen)entry.BetweenDaysDelta+=(long)__state.Before-entry.LastFood;
   long expected=__state.NativeDaily>=0?Math.Min(Math.Max(0,__state.Before),__state.NativeDaily):0;
   // Observe the native value already calculated by UpdateOneDay: no extra
   // troop enumeration, no changed food, no inference that an unknown loss is a strategy.
   if(delta==-expected)entry.DailySpent+=expected;else entry.OtherDailyDelta+=delta;
   entry.Seen=true;entry.LastFood=after;entry.Days++;
   if(Gate("supply-food-ledger:"+entry.Id,30)){
    Note($"supply-food-ledger team={entry.Id} war={__instance.m_warInfo?.DJCAONNAOAG} days={entry.Days} before={__state.Before} after={after} nativeDailyFood={__state.NativeDaily} matchedDailyConsumption={entry.DailySpent} otherDailyNet={entry.OtherDailyDelta} betweenDaysNet={entry.BetweenDaysDelta} unknownChangesAreNotAttributedToStrategies=true");
    entry.Days=0;entry.DailySpent=entry.OtherDailyDelta=entry.BetweenDaysDelta=0;
   }
  }catch(Exception e){Error(e);}
 }
}
