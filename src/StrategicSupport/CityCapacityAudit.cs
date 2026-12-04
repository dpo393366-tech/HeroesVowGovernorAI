using System;
using System.Collections.Generic;
public sealed partial class StrategicSupport {
 sealed class CapacityObservation {
  internal DPEPLODJFLG City;internal string Faction,Building,Target;
  internal int Capacity,Units,Cash,Food,BuildingCapacity;internal long Soldiers;
 }
 static CapacityObservation ObserveCapacity(DPEPLODJFLG c){
  try {
   if(c?.AMPFPDCFKML==null)return null;
   var state=new CapacityObservation{City=c,Faction=c.AMPFPDCFKML.FCCCAEMCIEL,Capacity=c.PADAAGAGELK(),Cash=c.AMPFPDCFKML.HEJGKKKAHMB,Food=c.AMPFPDCFKML.CJOMACINGIP};
   var seen=new HashSet<IntPtr>();if(c.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null&&seen.Add(a.Pointer)){state.Units++;state.Soldiers+=Math.Max(0,a.CMHBAAEHCPF);}
   return state;
  }catch{return null;}
 }
 static void CapacityChange(CapacityObservation before,string cause){
  try {
   if(before==null)return;var after=ObserveCapacity(before.City);if(after==null)return;
   bool player=after.Faction==FDJBDOAONLG.MLPIBOOODNN?.AMPFPDCFKML?.FCCCAEMCIEL;
   bool changed=before.Capacity!=after.Capacity||before.Units!=after.Units||before.Soldiers!=after.Soldiers;
   if(!changed&&before.BuildingCapacity==0)return;
   // Keep losses and capacity/slot changes immediately; coalesce ordinary growth.
   if(before.Capacity==after.Capacity&&before.Units==after.Units&&after.Soldiers>=before.Soldiers&&before.BuildingCapacity==0&&!Gate("capacity-growth:"+before.City.GNBJMIDPNMF,30))return;
   Note($"capacity-change city={before.City.GNBJMIDPNMF} faction={after.Faction} cause={cause} oldBuilding={before.Building} newBuilding={before.Target} capacity={before.Capacity}->{after.Capacity} units={before.Units}->{after.Units} soldiers={before.Soldiers}->{after.Soldiers} excess={Math.Max(0,after.Units-after.Capacity)} food={before.Food}->{after.Food} cash={before.Cash}->{after.Cash} aiScope={pumping||nativeBuildScope>0}");
  }catch{}
 }
 static void AuditCapacity(DPEPLODJFLG c,string phase){
  try {
   var s=ObserveCapacity(c);if(s==null||!Gate("capacity-audit:"+c.GNBJMIDPNMF+":"+phase,30))return;
   var buildings=new List<string>();if(c.EDENKMNBOCG!=null)foreach(var d in c.EDENKMNBOCG)if(d?.MNDPBCDFIEL==IPLHPBPEJGB.Public&&d.FHEGCDAKJMK!=null)foreach(var b in d.FHEGCDAKJMK)if(b?.POOICJGIGFM?.OKEJELMFEKC>0)buildings.Add($"{b.POOICJGIGFM.GNBJMIDPNMF}:cap={b.POOICJGIGFM.OKEJELMFEKC},completed={Completed(b)}");
   Note($"capacity-audit city={c.GNBJMIDPNMF} faction={s.Faction} phase={phase} capacity={s.Capacity} units={s.Units} soldiers={s.Soldiers} excess={Math.Max(0,s.Units-s.Capacity)} food={s.Food} cityCash={s.Cash} buildings=[{string.Join(";",buildings)}]");
  }catch{}
 }
 // The existing timing patch already owns this declaring type's Harmony
 // __state on NCDCKAFIKBL. A nested-call stack avoids a conflicting state type.
 [ThreadStatic] static Stack<CapacityObservation> capacityTicks;
 static void BeforeCapacityTick(DPEPLODJFLG __instance){var state=ObserveCapacity(__instance);(capacityTicks??=new()).Push(state);
  if(state!=null&&state.Units>state.Capacity&&schedulerOnline&&Ready()&&Eligible(__instance,out var f)){
   var city=__instance;work.Add("capacity-emergency:"+city.GNBJMIDPNMF,()=>SafePhases(CapacityTransferSteps(city,f)).GetEnumerator());
  }
 }
 static void AfterCapacityTick(){if(capacityTicks?.Count>0)CapacityChange(capacityTicks.Pop(),"native-recruit-tick");}
 static void BeforeBuildingChange(BKBIKJFPJJC __instance,string __0,out CapacityObservation __state){
  __state=null;try{__state=ObserveCapacity(__instance?.CKACGEEMJAH?.JAPMDGNEFOE);if(__state!=null){__state.Building=__instance.POOICJGIGFM?.GNBJMIDPNMF;__state.BuildingCapacity=__instance.POOICJGIGFM?.OKEJELMFEKC??0;__state.Target=__0;}}catch{}
 }
 static void AfterBuildingChange(CapacityObservation __state){InvalidatePlanningReads();CapacityChange(__state,"building-change");}
 static void BeforeBuildingRemoval(FNAFEMNNBKP __instance,BKBIKJFPJJC __0,out CapacityObservation __state){
  __state=null;try{__state=ObserveCapacity(__instance?.JAPMDGNEFOE);if(__state!=null){__state.Building=__0?.POOICJGIGFM?.GNBJMIDPNMF;__state.BuildingCapacity=__0?.POOICJGIGFM?.OKEJELMFEKC??0;__state.Target="removed";}}catch{}
 }
 static void AfterBuildingRemoval(CapacityObservation __state){InvalidatePlanningReads();CapacityChange(__state,"building-removal");}
}
