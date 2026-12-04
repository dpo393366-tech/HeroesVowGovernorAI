using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
public sealed partial class StrategicSupport {
 static long TimelyCargoFood(DPEPLODJFLG target,int deadlineDays){
  long total=0;double speed=Wo_TransportTeamCtrl.GetMoveSpeed(target.AMPFPDCFKML.FCCCAEMCIEL);float seconds=JGPEBEJLCDM.LFNFDGLKAMD();
  var seen=new HashSet<IntPtr>();
  foreach(var t in CityConvoys()){
   if(t.m_toCity!=target.GNBJMIDPNMF||t.m_belongPower!=target.AMPFPDCFKML.FCCCAEMCIEL||t.m_food<=0||!seen.Add(t.Pointer)||t.m_listMovePos==null||t.m_listMovePos.Count==0)continue;
   var position=t.GetPosition();double length=0;foreach(var corner in t.m_listMovePos){length+=Vector3.Distance(position,corner);position=corner;}
   length+=CompleteMapLeg(position,target.BKBGONADDJA);
   int days=CapacityJourneyDays(length,speed,seconds);if(days>=1&&days<=deadlineDays)total+=t.m_food;
  }return total;
 }
 static IEnumerable<string> CapacityFoodBackfillSteps(DPEPLODJFLG evacuating,DPEPLODJFLG target,GCABJCKPBLL f,long targetFoodGoal,int arrivalDays){
  var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;double arrival=FDJBDOAONLG.PLOCBFJAEHB+arrivalDays;
  bool Valid()=>Ready()&&CurrentFaction(f)&&AKPDLMELHJO.GLCKKGJNMFO?.Pointer==world&&autoSupply?.Value==true&&SafeLogisticsEndpoint(evacuating,f)&&SafeLogisticsEndpoint(target,f)&&CapacityRoom(target,AttackTeams())>0;
  if(!Valid())yield break;
  var ranked=new List<(DPEPLODJFLG City,double Length)>();
  foreach(var phase in RankCityRoutes(ProtectedCities(f),target,f,true,ranked)){yield return "evacuation-food-"+phase;if(!Valid())yield break;}
  foreach(var candidate in ranked){
   yield return "evacuation-food-donor";if(!Valid())yield break;
   int deadline=Math.Max(0,(int)Math.Floor(arrival-FDJBDOAONLG.PLOCBFJAEHB));if(deadline<=0)yield break;
   long need=Math.Max(0,targetFoodGoal-target.AMPFPDCFKML.CJOMACINGIP-TimelyCargoFood(target,deadline));if(need<=0)yield break;
   var donor=candidate.City;if(donor.Pointer==target.Pointer||donor.Pointer==evacuating.Pointer||!SafeLogisticsEndpoint(donor,f))continue;
   int days=CapacityJourneyDays(candidate.Length,Wo_TransportTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI),JGPEBEJLCDM.LFNFDGLKAMD());if(days<1||days>deadline)continue;
   // Emergency evacuation retains five days inland, fifteen on a border,
   // rather than demanding a normal 30-day surplus while soldiers are lost.
   long reserve=Math.Max(10000,ResidentFoodNeed(donor)*(ActiveFront(donor,f)?15L:5L));
   long spare=Math.Max(0,(long)donor.AMPFPDCFKML.CJOMACINGIP-ReservedFood(donor.GNBJMIDPNMF)-reserve);
   int amount=(int)Math.Min(int.MaxValue,Math.Min(need,spare));if(amount<=0)continue;
   var route=new RoutePlan();
   if(DispatchCityConvoy(donor,target,f,new List<KABCPBBBEHB>(),amount,route,days,"capacity-food-backfill"))
    Note($"capacity-food-funded evacuating={evacuating.GNBJMIDPNMF} donor={donor.GNBJMIDPNMF} target={target.GNBJMIDPNMF} food={amount} etaDays={days} troopDeadlineDays={deadline} nativeCargoOnly=true");
  }
 }
}
