using System;using System.Collections.Generic;using System.Linq;using HarmonyLib;using UnityEngine;
public sealed partial class StrategicSupport {
 // City defenders consume the city's stock. Their native food convoy must not
 // compete with the tagged army convoy used by attackers and field battles.
 static DPEPLODJFLG DefenseSupplyCity(BKEDHFGELMK w,string faction){
  var c=w?.OMPCBHNDCGN;
  return w!=null&&w.DEDODPGACMI==1&&c?.AMPFPDCFKML?.FCCCAEMCIEL==faction&&w.MALCGFIEDGL?.Length==2&&w.MALCGFIEDGL[1]==faction
   &&AKPDLMELHJO.GLCKKGJNMFO!=null&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(c.GNBJMIDPNMF,out var live)&&live.Pointer==c.Pointer&&c.NPKOEOFGNCK()?c:null;
 }
 static BKEDHFGELMK DefenseWar(DPEPLODJFLG city,string faction){
  if(city==null||JCCFMNEPIHL.NHMPIFHGAEK==null)return null;
  foreach(var kv in JCCFMNEPIHL.NHMPIFHGAEK){var t=kv.Value;if(t&&t.m_belongPower==faction&&t.m_warInfo?.OMPCBHNDCGN?.Pointer==city.Pointer&&DefenseSupplyCity(t.m_warInfo,faction)!=null)return t.m_warInfo;}return null;
 }
 static bool NativeDefenseCargo(Wo_TransportTeamCtrl c,out DPEPLODJFLG city,out BKEDHFGELMK war){
  city=null;war=null;
  if(!c||c.m_isPrivate||c.m_food<=0||c.m_money!=0||c.m_listArmy==null||c.m_listArmy.Count!=0||string.IsNullOrEmpty(c.m_toCity)
   ||c.m_belongGroup?.StartsWith(SupplyTag,StringComparison.Ordinal)==true||AKPDLMELHJO.GLCKKGJNMFO==null
   ||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(c.m_toCity,out city)||city?.AMPFPDCFKML?.FCCCAEMCIEL!=c.m_belongPower)return false;
  war=DefenseWar(city,c.m_belongPower);return war!=null;
 }
 static bool LiveNativeConvoy(Wo_TransportTeamCtrl c)=>c&&JCCFMNEPIHL.MAFOJGCMMMI!=null&&JCCFMNEPIHL.MAFOJGCMMMI.TryGetValue(c.m_id,out var live)&&live.Pointer==c.Pointer;
 static bool NativeInstantConvoy(Wo_TransportTeamCtrl c)=>FDJBDOAONLG.FNILOFPFKJE.TryGetValue(c.m_belongPower,out var f)&&f.FOEGLEKLBIB();
 static bool DirectDefenseCargo(Wo_TransportTeamCtrl c,BKEDHFGELMK w){
  var city=w?.OMPCBHNDCGN;
  return w!=null&&w.DEDODPGACMI==1&&city!=null&&city.NPKOEOFGNCK()&&w.MALCGFIEDGL?.Length==2&&city.AMPFPDCFKML?.FCCCAEMCIEL==w.MALCGFIEDGL[1]
   &&c.m_belongPower==w.MALCGFIEDGL[1]&&c.m_toCity==city.GNBJMIDPNMF&&!c.m_isPrivate&&c.m_food>0&&c.m_money==0&&c.m_listArmy?.Count==0
   &&c.m_belongGroup?.StartsWith(SupplyTag,StringComparison.Ordinal)!=true;
 }
 static void WakeCityDefenders(BKEDHFGELMK war,DPEPLODJFLG city){
  if(war?.CAEGJINKHHG==null||war.CAEGJINKHHG.Length<2||war.CAEGJINKHHG[1]==null)return;
  var seen=new HashSet<IntPtr>();
  foreach(var t in war.CAEGJINKHHG[1]){
   if(!t||!seen.Add(t.Pointer)||!Same(t.m_warInfo,war)||t.m_belongPower!=city.AMPFPDCFKML.FCCCAEMCIEL||t.GetSoldierNum(false)<=0||t.GetFood()>0||city.AMPFPDCFKML.CJOMACINGIP<=0)continue;
   // Native daily siege logic reads city food only if personal food is nonzero.
   // Transfer one real ration; never create or double-credit the shipment.
   int before=t.GetFood();Exception error=null;try{t.AddFood(1);}catch(Exception e){error=e;}
   int credited=Math.Clamp(t.GetFood()-before,0,1);city.AMPFPDCFKML.CJOMACINGIP-=credited;if(error!=null)Error(error);
  }
 }
 static bool ConvertDefenseCargo(CargoMission m,DPEPLODJFLG city,BKEDHFGELMK war){
  var c=m.Convoy;if(!LiveCargo(m)||!JCCFMNEPIHL.CCAGIJJGGCE.TryGetValue(city.GNBJMIDPNMF,out var ctrl)||!ctrl||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(c.m_belongPower,out var f))return false;
  if(!ReliefPath(c.GetPosition(),city.BKBGONADDJA,f,BattleTransitRegion(war,f),false,out var path,out _))return false;
  string oldCity=c.m_toCity;var oldTarget=c.NBJKIDFNAGC;var oldPath=c.m_listMovePos.ToArray();var oldWay=c.EFKKOGLBEDJ.ToArray();
  try{c.MoveToCity(ctrl,true,false);if(c.m_toCity!=city.GNBJMIDPNMF)throw new InvalidOperationException("Native defense conversion rejected");}
  catch(Exception e){c.m_toCity=oldCity;c.m_belongGroup=m.Tag;c.NBJKIDFNAGC=oldTarget;c.m_listMovePos.Clear();foreach(var pt in oldPath)c.m_listMovePos.Add(pt);c.EFKKOGLBEDJ.Clear();foreach(var pt in oldWay)c.EFKKOGLBEDJ.Add(pt);supplyConvoys[c.Pointer]=m;Error(e);return false;}
  c.m_toCity=city.GNBJMIDPNMF;c.m_belongGroup="";supplyConvoys.Remove(c.Pointer);
  c.EFKKOGLBEDJ.Clear();c.m_listMovePos.Clear();foreach(var pt in path)c.m_listMovePos.Add(pt);c.NBJKIDFNAGC=city.BKBGONADDJA;
  Note($"supply-defense-converted convoy={c.m_id} city={city.GNBJMIDPNMF} food={c.m_food} debitAgain=false nativeDestination=true");return true;
 }
 static SupplyForecast DefenseForecast(FoodBattle b,DPEPLODJFLG city,List<IncomingFoodDemand> incoming){
  var f=new SupplyForecast{Food=Math.Max(0,city.AMPFPDCFKML.CJOMACINGIP)};string faction=city.AMPFPDCFKML.FCCCAEMCIEL;
  foreach(var watch in b.Watches.Values)if(watch.Team.m_belongPower==faction&&FoodMember(b,watch)){
   f.Food+=Math.Max(0,watch.Team.GetFood());f.Burn+=Math.Max(watch.NativeBurn,watch.Trend.Burn);
  }
  b.DefenseTrend.Sample(b.Last,(int)Math.Min(int.MaxValue,f.Food),0,100,f.Burn);f.Burn=Math.Max(f.Burn,b.DefenseTrend.Burn);
  foreach(var add in incoming)if(add.Faction==faction)f.Add(add.At,add.Burn);
  var seen=new HashSet<IntPtr>();foreach(var c in CityConvoys())if(c.m_belongPower==faction&&c.m_toCity==city.GNBJMIDPNMF&&c.m_food>0&&c.m_money==0&&c.m_listArmy.Count==0&&seen.Add(c.Pointer)){
   double eta=NativeInstantConvoy(c)?0:CargoEta(c,city.BKBGONADDJA);f.Add(eta+5+Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()),0,c.m_food);
  }
  // If a legacy battle convoy cannot yet be rerouted, retain/count its real
  // cargo; never dispatch another merely because the destination conversion failed.
  foreach(var o in b.Orders)if(o.Convoy&&(o.Faction==faction||o.Watch?.Team?.m_belongPower==faction)&&seen.Add(o.Convoy.Pointer))f.Add(Math.Max(0,o.Due-b.Last)+5,0,o.Convoy.m_food);
  f.Sort();return f;
 }
 static bool DispatchDefenseConvoy(DPEPLODJFLG source,DPEPLODJFLG city,BKEDHFGELMK war,int amount){
  string faction=city.AMPFPDCFKML.FCCCAEMCIEL;
  if(amount<=0||DefenseSupplyCity(war,faction)?.Pointer!=city.Pointer||FoodSpare(source,faction)<amount
   ||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(faction,out var f)||!JCCFMNEPIHL.CCAGIJJGGCE.TryGetValue(city.GNBJMIDPNMF,out var ctrl)||!ctrl)return false;
  if(!ReliefPath(source.BKBGONADDJA,city.BKBGONADDJA,f,BattleTransitRegion(war,f),false,out var points,out _)||points==null||points.Count==0)return false;
  int before=source.AMPFPDCFKML.CJOMACINGIP;Wo_TransportTeamCtrl c=null;bool debited=false,done=false;
  try{
   c=Wo_TransportTeamCtrl.GetOne(false,false);if(!c)return false;
   c.m_belongPower=faction;c.m_fromCity=source.GNBJMIDPNMF;c.m_toCity=city.GNBJMIDPNMF;c.m_belongGroup="";c.m_money=0;c.m_food=amount;c.m_listArmy.Clear();
   c.SetPosition(source.BKBGONADDJA);c.MoveToCity(ctrl,true,false);if(c.m_toCity!=city.GNBJMIDPNMF)throw new InvalidOperationException("Native defender convoy destination rejected");
   c.EFKKOGLBEDJ.Clear();c.m_listMovePos.Clear();foreach(var pt in points)c.m_listMovePos.Add(pt);c.NBJKIDFNAGC=city.BKBGONADDJA;
   debited=true;c.RemoveFromCity();if(source.AMPFPDCFKML.CJOMACINGIP!=before-amount||c.m_food!=amount)throw new InvalidOperationException("Native defender cargo debit mismatch");
   JCCFMNEPIHL.CJJENBPHGLC(c);if(!LiveNativeConvoy(c))throw new InvalidOperationException("Native defender convoy registration failed");
   c.gameObject.SetActive(true);done=true;Report($"supply-defense-depart convoy={c.m_id} source={source.GNBJMIDPNMF} city={city.GNBJMIDPNMF} food={amount} method=native-city-convoy",()=>Record(source.AMPFPDCFKML.FCCCAEMCIEL,"수성 보급 출발",JMove(source.GNBJMIDPNMF,city.GNBJMIDPNMF)+" · 군량 "+JNum(amount)));return true;
  }catch(Exception e){Error(e);return false;}finally{if(!done&&c){if(debited)source.AMPFPDCFKML.CJOMACINGIP=before;RemoveSupplyConvoy(c);}}
 }
 static void DefenseSupplyTick(FoodBattle b,DPEPLODJFLG city,List<IncomingFoodDemand> incoming){
  WakeCityDefenders(b.War,city);
  foreach(var m in PhysicalSupplies()){var t=SupplyRecipient(m);if(m.Ally==null&&t&&Same(t.m_warInfo,b.War)&&t.m_belongPower==city.AMPFPDCFKML.FCCCAEMCIEL)ConvertDefenseCargo(m,city,b.War);}
  string faction=city.AMPFPDCFKML.FCCCAEMCIEL;var forecast=DefenseForecast(b,city,incoming);double safety=supplyBuffer.Value+DecisionInterval(faction,5)+Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD());
  double emptyAt=forecast.EmptyAt(supplyMaxTravel.Value+safety);
  bool audit=Gate("supply-defense-watch:"+city.GNBJMIDPNMF,30);
  if(audit)Note($"supply-defense-watch war={b.Name} city={city.GNBJMIDPNMF} faction={faction} cityFood={city.AMPFPDCFKML.CJOMACINGIP} totalUsableFood={forecast.Food:F0} burn={forecast.Burn:F2} projectedEmptySeconds={emptyAt:F1} pendingChanges={forecast.Changes.Count} horizon={supplyMaxTravel.Value+safety:F1}");
  if(emptyAt>supplyMaxTravel.Value+safety){if(audit)Note($"supply-defense-result city={city.GNBJMIDPNMF} reason=stock-or-pending-cargo-covers-horizon");return;}
  var sources=new List<DPEPLODJFLG>();foreach(var e in AKPDLMELHJO.GLCKKGJNMFO)if(e.Value?.AMPFPDCFKML?.FCCCAEMCIEL==faction&&e.Value.Pointer!=city.Pointer)sources.Add(e.Value);
  int probes=0,noSpare=0,noRoute=0,notDue=0,failed=0;bool sent=false;foreach(var source in sources.OrderBy(c=>SupplyRank(c,b.War,faction))){
   int spare=FoodSpare(source,faction);if(spare<=0){noSpare++;continue;}if(probes>=3)break;probes++;
   if(!SupplyRoute(source,b.War,faction,out double eta)){noRoute++;continue;}
   int amount=forecast.Shipment(eta+5+Math.Max(.1,JGPEBEJLCDM.LFNFDGLKAMD()),supplyCover.Value,safety,spare);
   if(amount<=0){notDue++;continue;}
   if(DispatchDefenseConvoy(source,city,b.War,amount)){sent=true;break;}failed++;
  }
  if(!sent){
   var defender=b.Watches.Values.FirstOrDefault(v=>v.Team&&v.Team.m_belongPower==faction&&FoodMember(b,v));
   if(defender!=null)sent=TryAllyCargo(b,defender,forecast,safety);
  }
  if(audit&&!sent)Note($"supply-defense-result city={city.GNBJMIDPNMF} sources={sources.Count} inspected={probes} noSpare={noSpare} noRoute={noRoute} pendingOrNotDue={notDue} dispatchFailed={failed}");
 }
 [ThreadStatic] static IntPtr defenseUnloadCity;
 struct DefenseUnloadState {public IntPtr Previous;public DPEPLODJFLG City;public BKEDHFGELMK War;public int Before,Convoy;}
 static void BeforeDefenseUnload(Wo_TransportTeamCtrl __instance,ref DefenseUnloadState __state){
  __state=new(){Previous=defenseUnloadCity};
  if(enabled?.Value!=true||autoSupply?.Value!=true||!LiveNativeConvoy(__instance)||!NativeDefenseCargo(__instance,out var city,out var war))return;
  if(!NativeInstantConvoy(__instance)&&((__instance.m_listMovePos?.Count??0)>0||Vector3.Distance(__instance.GetPosition(),city.BKBGONADDJA)>2))return;
  __state.City=city;__state.War=war;__state.Before=city.AMPFPDCFKML.CJOMACINGIP;__state.Convoy=__instance.m_id;defenseUnloadCity=city.Pointer;
 }
 static bool DefenseUnloadSiege(DPEPLODJFLG __instance,ref bool __result){
  if(defenseUnloadCity==IntPtr.Zero||__instance.Pointer!=defenseUnloadCity)return true;__result=false;return false;
 }
 static Exception AfterDefenseUnload(DefenseUnloadState __state,Exception __exception){
  defenseUnloadCity=__state.Previous;
  try{if(__state.City!=null&&__state.City.AMPFPDCFKML.CJOMACINGIP>__state.Before){int gain=__state.City.AMPFPDCFKML.CJOMACINGIP-__state.Before;
   WakeCityDefenders(__state.War,__state.City);Report($"supply-defense-arrive convoy={__state.Convoy} city={__state.City.GNBJMIDPNMF} cityFoodAdded={gain} nativeCredit=true",()=>Civil(__state.City,"수성 보급 도착","군량 +"+JNum(gain)));
   if(IsDirect(__state.War)&&Wa_Controller.m_battleUI!=null)Wa_Controller.RefreshFoodUI();
  }}catch(Exception e){Error(e);}return __exception;
 }
 // Native world movement pauses during a direct battle. Cache only that
 // battle's public city convoys once a second; advance each once, like attackers.
 static readonly List<Wo_TransportTeamCtrl> directDefenseCargo=new();static IntPtr directDefenseWar;static double defenseScanAt=-1;
 static void AdvanceDefenseConvoys(BKEDHFGELMK war,float speed){
  if(Time.deltaTime<=0||Time.timeScale<=0||enabled?.Value!=true||autoSupply?.Value!=true)return;
  if(directDefenseWar!=war.Pointer||Time.unscaledTime<defenseScanAt||Time.unscaledTime-defenseScanAt>=1){
   directDefenseWar=war.Pointer;defenseScanAt=Time.unscaledTime;directDefenseCargo.Clear();
   foreach(var c in CityConvoys())if(DirectDefenseCargo(c,war))directDefenseCargo.Add(c);
  }
  foreach(var c in directDefenseCargo){if(!LiveNativeConvoy(c)||!c.gameObject.activeSelf||!DirectDefenseCargo(c,war))continue;var city=war.OMPCBHNDCGN;
   float old=c.m_curSpeed;try{if(NativeInstantConvoy(c)){c.FinishMove(0);RemoveSupplyConvoy(c);continue;}
    c.m_curSpeed=Wo_TransportTeamCtrl.GetMoveSpeed(c.m_belongPower)*speed*Time.unscaledDeltaTime/Time.deltaTime;c.UpdateMove();
    if((c.m_listMovePos?.Count??0)==0&&Vector3.Distance(c.GetPosition(),city.BKBGONADDJA)<=2){c.FinishMove(0);RemoveSupplyConvoy(c);}
   }finally{if(c)c.m_curSpeed=old;}
  }
 }
 static void HookDefenseSupply(Harmony h){
  HarmonyMethod H(string n)=>new HarmonyMethod(typeof(StrategicSupport),n);
  h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"NPKOEOFGNCK"),prefix:H(nameof(DefenseUnloadSiege)));
 }
}
