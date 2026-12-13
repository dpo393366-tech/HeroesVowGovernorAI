using System;using System.Collections.Generic;using System.Linq;using HarmonyLib;
public sealed partial class StrategicSupport {
 // Observational only: never redirect, dismiss, credit or debit native cargo.
 // FinishMove credits m_toCity; Dismiss credits m_fromCity in the installed game.
 sealed class CargoCitySnapshot {
  public DPEPLODJFLG City;public int Food,Money;public HashSet<IntPtr> Units=new();
 }
 sealed class CargoSnapshot {
  public int Id,Food,Money;public IntPtr Pointer;public string From,To,Faction,Operation;public bool Private;
  public DefenseUnloadState Defense;public long Soldiers;public IntPtr[] Units;public CargoCitySnapshot Source,Destination;
 }
 static readonly Dictionary<IntPtr,(int Id,string Outcome)> cargoOutcomes=new();
 static CargoCitySnapshot CargoCity(string id){
  if(string.IsNullOrEmpty(id)||AKPDLMELHJO.GLCKKGJNMFO==null||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(id,out var c)||c?.AMPFPDCFKML==null)return null;
  var s=new CargoCitySnapshot{City=c,Food=c.AMPFPDCFKML.CJOMACINGIP,Money=c.AMPFPDCFKML.HEJGKKKAHMB};
  if(c.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var u in c.AMPFPDCFKML.PBJLDMLAPFH)if(u!=null)s.Units.Add(u.Pointer);return s;
 }
 static CargoSnapshot CaptureCargo(Wo_TransportTeamCtrl t,string operation){
  if(t==null)return null;
  var units=t.m_listArmy?.ToArray().Where(u=>u!=null).ToArray()??Array.Empty<KABCPBBBEHB>();
  return new(){Id=t.m_id,Pointer=t.Pointer,From=t.m_fromCity,To=t.m_toCity,Faction=t.m_belongPower,Private=t.m_isPrivate,Food=t.m_food,Money=t.m_money,Units=units.Select(u=>u.Pointer).Distinct().ToArray(),Soldiers=units.Sum(u=>(long)Math.Max(0,u.CMHBAAEHCPF)),Source=CargoCity(t.m_fromCity),Destination=CargoCity(t.m_toCity),Operation=operation};
 }
 static string CargoDelta(CargoCitySnapshot before,CargoSnapshot cargo,out bool credited){
  credited=false;if(before==null)return "missing-city";
  var after=CargoCity(before.City.GNBJMIDPNMF);if(after==null||after.City.Pointer!=before.City.Pointer)return "city-replaced";
  long food=(long)after.Food-before.Food,money=(long)after.Money-before.Money;
  int added=cargo.Units.Count(p=>!before.Units.Contains(p)&&after.Units.Contains(p));
  bool nonempty=cargo.Food>0||cargo.Money>0||cargo.Units.Length>0;
  credited=nonempty&&food==cargo.Food&&money==cargo.Money&&(!cargo.Private&&added==cargo.Units.Length||cargo.Units.Length==0);
  return $"foodDelta:{food},moneyDelta:{money},publicUnitsAdded:{added}/{cargo.Units.Length},fullCreditVerified:{credited}";
 }
 static void FinishCargoAudit(CargoSnapshot s,Exception error){
  if(s==null)return;
  if(s.Operation!="departure")try{ReceiveOverflow(s);}catch(Exception e){Error(e);}
  string source=CargoDelta(s.Source,s,out bool returned),destination=CargoDelta(s.Destination,s,out bool delivered);
  string outcome=error!=null?"native-error":s.Operation=="departure"?"departed":delivered?"destination-credited":returned?"source-refunded":"credit-not-verified";
  if(cargoOutcomes.Count>2048)cargoOutcomes.Clear();
  cargoOutcomes[s.Pointer]=(s.Id,outcome);
  Note($"convoy-audit operation={s.Operation} convoy={s.Id} faction={s.Faction} source={s.From} destination={s.To} private={s.Private} soldiers={s.Soldiers} food={s.Food} money={s.Money} outcome={outcome} sourceDelta=[{source}] destinationDelta=[{destination}] error={error?.GetType().Name??"none"}");
 }
 static void HookConvoyAudit(Harmony h){
  HarmonyMethod H(string n)=>new HarmonyMethod(typeof(StrategicSupport),n);
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"RemoveFromCity"),prefix:H(nameof(BeginCargoDeparture)),finalizer:H(nameof(EndCargoDeparture)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"FinishMove"),prefix:H(nameof(BeginCargoArrival)),finalizer:H(nameof(EndCargoArrival)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"Dismiss"),prefix:H(nameof(BeginCargoDismissal)),finalizer:H(nameof(EndCargoDismissal)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"GetOne"),postfix:H(nameof(CargoReused)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"Recycle"),prefix:H(nameof(RecycleCargoAudit)),postfix:H(nameof(AfterCargoRecycle)));
 }
 // The HUD lives under a separate canvas. A pooled controller can be
 // inactive even when the canvas becomes visible again after a map switch.
 static int cargoSweepIndex;static long nextCargoSweep;
 static bool HideRetiredCargoHud(Wo_TransportTeamCtrl t){
  if(!t||t.m_isPrivate||t.gameObject.activeSelf)return false;
  var hud=t.m_hud;
  if(!hud||!hud.gameObject.activeSelf||hud.m_teamCtrl?.Pointer!=t.Pointer)return false;
  var registry=JCCFMNEPIHL.MAFOJGCMMMI;
  if(registry==null||registry.TryGetValue(t.m_id,out var live)&&live?.Pointer==t.Pointer)return false;
  hud.gameObject.SetActive(false);
  Note($"convoy-hud-retired convoy={t.m_id} registryLive=false cargoUntouched=true");return true;
 }
 // Popups can restore activeSelf on BOTH objects after Recycle. A positive
 // recycle receipt, invalidated on GetOne, is stronger than visibility.
 static readonly Dictionary<IntPtr,(Wo_TransportTeamCtrl Team,int Id,HUD_TransportTeam Hud)> retiredCargo=new();
 static readonly List<IntPtr> expiredCargo=new();
 static void CargoReused(Wo_TransportTeamCtrl __result){
  if(__result!=null)retiredCargo.Remove(__result.Pointer);
 }
 static void AfterCargoRecycle(Wo_TransportTeamCtrl __instance){
  try{
   var t=__instance;if(enabled?.Value!=true||!t||t.m_isPrivate||!t.m_hud)return;
   retiredCargo[t.Pointer]=(t,t.m_id,t.m_hud);HideRetiredCargoHud(t);
  }catch(Exception e){Error(e);}
 }
 static void RestoreCargoVisibility(){
  var registry=JCCFMNEPIHL.MAFOJGCMMMI;if(registry==null||retiredCargo.Count==0)return;
  expiredCargo.Clear();
  foreach(var pair in retiredCargo){
   var (t,id,hud)=pair.Value;
   if(!t||!hud||t.m_id!=id||t.m_isPrivate||t.m_hud?.Pointer!=hud.Pointer||
      hud.m_teamCtrl?.Pointer!=pair.Key||registry.TryGetValue(id,out var live)&&live?.Pointer==pair.Key){
    expiredCargo.Add(pair.Key);continue;
   }
   // Only an observed retired object still in the native pool may have
   // its 3D model hidden as well. GetOne removes the receipt before reuse.
   if(t.gameObject.activeSelf&&Wo_TransportTeamCtrl.m_listTransportTeamPool?.Contains(t)==true)t.gameObject.SetActive(false);
   if(!hud.gameObject.activeSelf)continue;
   hud.gameObject.SetActive(false);
   Note($"convoy-hud-retired convoy={id} reason=reactivated-after-recycle cargoUntouched=true");
  }
  foreach(var key in expiredCargo)retiredCargo.Remove(key);
 }
 static void SweepCargoHud(){
  if(Environment.TickCount64<nextCargoSweep||enabled?.Value!=true)return;
  nextCargoSweep=Environment.TickCount64+250;
  RestoreCargoVisibility();
  var pool=Wo_TransportTeamCtrl.m_listTransportTeamPool;if(pool==null)return;
  int count=pool.Count;
  for(int i=0;i<Math.Min(12,count);i++){if(cargoSweepIndex>=count)cargoSweepIndex=0;HideRetiredCargoHud(pool[cargoSweepIndex++]);}
 }
 static void RecycleCargoAudit(Wo_TransportTeamCtrl __instance){try{
  var t=__instance;if(t==null)return;
  string outcome=cargoOutcomes.TryGetValue(t.Pointer,out var old)&&old.Id==t.m_id?old.Outcome:"no-prior-event";
  Note($"convoy-recycle convoy={t.m_id} source={t.m_fromCity} destination={t.m_toCity} lastOutcome={outcome} food={t.m_food} units={t.m_listArmy?.Count??0}");
  cargoOutcomes.Remove(t.Pointer);
 }catch(Exception e){Error(e);}}
 static void BeginCargoDeparture(Wo_TransportTeamCtrl __instance,out CargoSnapshot __state){__state=null;try{__state=CaptureCargo(__instance,"departure");}catch(Exception e){Error(e);}}
 static void EndCargoDeparture(CargoSnapshot __state,Exception __exception){try{FinishCargoAudit(__state,__exception);}catch(Exception e){Error(e);}}
 static void BeginCargoArrival(Wo_TransportTeamCtrl __instance,out CargoSnapshot __state){__state=null;try{__state=CaptureCargo(__instance,"arrival");}catch(Exception e){Error(e);}if(__state!=null)try{BeforeDefenseUnload(__instance,ref __state.Defense);}catch(Exception e){Error(e);}}
 static void EndCargoArrival(CargoSnapshot __state,Exception __exception){try{FinishCargoAudit(__state,__exception);}catch(Exception e){Error(e);}finally{if(__state!=null)AfterDefenseUnload(__state.Defense,__exception);}}
 static void BeginCargoDismissal(Wo_TransportTeamCtrl __instance,out CargoSnapshot __state){__state=null;try{__state=CaptureCargo(__instance,"dismiss");Note($"convoy-dismiss-observed convoy={__instance.m_id} source={__instance.m_fromCity} destination={__instance.m_toCity} managedCaller={Environment.StackTrace.Replace('\r',' ').Replace('\n',' ')}");}catch(Exception e){Error(e);}}
 static void EndCargoDismissal(CargoSnapshot __state,Exception __exception){try{FinishCargoAudit(__state,__exception);}catch(Exception e){Error(e);}}
}
