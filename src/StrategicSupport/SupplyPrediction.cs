using System;using System.Collections.Generic;using UnityEngine;
public sealed partial class StrategicSupport {
 sealed class IncomingFoodDemand {public string Faction;public double At,Burn;public IntPtr Team,MergeTarget;public int Id;}
 static List<IncomingFoodDemand> IncomingFood(BKEDHFGELMK war,bool direct){
  var result=new List<IncomingFoodDemand>();if(JCCFMNEPIHL.NHMPIFHGAEK==null)return result;
  var seen=new HashSet<IntPtr>();double day=Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD());
  foreach(var pair in JCCFMNEPIHL.NHMPIFHGAEK){var t=pair.Value;
   if(!t||t.m_warInfo!=null||!seen.Add(t.Pointer)||!TargetsSupportBattle(t,war)||t.GetSoldierNum(false)<=0)continue;
   if(t.m_belongPower!=war.MALCGFIEDGL[0]&&t.m_belongPower!=war.MALCGFIEDGL[1])continue;
   // Read committed route corners; never launch another synchronous path search.
   double at=0,length=0;var pos=t.GetPosition();var path=t.m_listMovePos;
   if(t.m_deployState==BCLMBKEEEMG.Camp&&Vector3.Distance(pos,war.HBDCHNBAMFL)>2.2f)continue;
   bool owned=missions.TryGetValue(t.Pointer,out var m)&&ValidMission(m)&&Same(m.War,war);
   if(path!=null&&path.Count>0){foreach(var corner in path){length+=Vector3.Distance(pos,corner);pos=corner;}
    if(Vector3.Distance(pos,war.HBDCHNBAMFL)>2.2f)continue;
    double speed=t.GetMoveSpeed();if(!double.IsFinite(speed)||speed<=0)continue;at=length/speed+Math.Max(0,t.GetLeftAssembleDay())*day;
    if(direct&&owned)at+=Math.Max(0,m.ReadyAt-battleClock);
   }else if(owned&&!m.Departed&&double.IsFinite(m.ProbeEta)&&m.ProbeEta>0)at=m.ProbeEta+Math.Max(0,t.GetLeftAssembleDay())*day;
   else if(Vector3.Distance(pos,war.HBDCHNBAMFL)>2.2f)continue;
   double horizon=2*supplyMaxTravel.Value+supplyCover.Value+supplyBuffer.Value+20;
   if(at>horizon)continue;
   result.Add(new(){Team=t.Pointer,Id=t.m_id,Faction=t.m_belongPower,At=at,Burn=Math.Max(0,t.GetOneDayFood())/day,MergeTarget=t.m_mergeTarget?.Pointer??IntPtr.Zero});
  }
  return result;
 }
 static long IncomingFoodStamp(List<IncomingFoodDemand> incoming,string faction){
  long stamp=0;unchecked{foreach(var a in incoming)if(a.Faction==faction)stamp+=((a.Team.ToInt64()*397)^a.Id)*31+BitConverter.DoubleToInt64Bits(a.Burn);}
  return stamp;
 }
 static SupplyForecast FoodForecast(FoodBattle b,FoodWatch watch,double now,List<IncomingFoodDemand> incoming,FoodOrder except=null,double? burn=null,int? food=null){
  var forecast=new SupplyForecast{Food=food??watch.Trend.Food,Burn=burn??watch.Trend.Burn};
  // Food is pooled by the native map battle. For multiple friendly armies,
  // apportion unassigned joins once by current soldiers; explicit merges use their target.
  long total=0;foreach(var other in b.Watches.Values)if(other.Team&&other.Team.m_belongPower==watch.Team.m_belongPower&&other.Team.m_id==other.Id&&Same(other.Team.m_warInfo,b.War))total+=Math.Max(0,other.Trend.Soldiers);
  double share=total>0?Math.Clamp(watch.Trend.Soldiers/(double)total,0,1):1;
  foreach(var add in incoming)if(add.Faction==watch.Team.m_belongPower){
   double weight=add.MergeTarget!=IntPtr.Zero?(add.MergeTarget==watch.Team.Pointer?1:0):share;
   if(weight>0)forecast.Add(add.At,add.Burn*weight);
  }
  foreach(var o in b.Orders)if(!ReferenceEquals(o,except)&&ReferenceEquals(o.Watch,watch)){
   int usable=Math.Min(o.Amount,FoodSpare(o.City,o.Faction,o));if(usable>0)forecast.Add(Math.Max(0,o.Due-now)+5+Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()),0,usable);
  }
  forecast.Sort();return forecast;
 }
}
