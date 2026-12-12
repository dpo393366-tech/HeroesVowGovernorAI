using System;using System.Collections.Generic;using System.Linq;using System.Text;using HarmonyLib;using UnityEngine;
public sealed partial class StrategicSupport {
 // Public food-only convoys save this mission in the native group string. The
 // ordinary destination stays a real friendly city for safe vanilla fallback.
 const string SupplyTag="HVSUP1:";
 sealed class CargoMission {public Wo_TransportTeamCtrl Convoy;public int Id,Target,ReturnCursor;public bool RoutingHome;public string Leader,War,Tag,Ally;public double CheckAt,InstantCheckAt,RecipientAt=-1;public Wo_DeployTeamCtrl Recipient;}
 static readonly Dictionary<IntPtr,CargoMission> supplyConvoys=new();
 static readonly List<CargoMission> movingSupplies=new();
 static bool LiveCargo(CargoMission m)=>m!=null&&m.Convoy&&m.Convoy.m_id==m.Id&&m.Convoy.m_belongGroup==m.Tag&&JCCFMNEPIHL.MAFOJGCMMMI!=null&&JCCFMNEPIHL.MAFOJGCMMMI.TryGetValue(m.Id,out var current)&&current&&current.Pointer==m.Convoy.Pointer;
 static string PackSupply(Wo_DeployTeamCtrl t,BKEDHFGELMK w)=>SupplyTag+t.m_id+":"+Convert.ToBase64String(Encoding.UTF8.GetBytes(t.m_listHero!=null&&t.m_listHero.Count>0?t.m_listHero[0].GNBJMIDPNMF:""))+":"+Convert.ToBase64String(Encoding.UTF8.GetBytes(w.DJCAONNAOAG??""));
 static CargoMission ReadSupplyConvoy(Wo_TransportTeamCtrl c){
  if(!c||c.m_isPrivate||c.m_listArmy==null||c.m_listArmy.Count!=0)return null;
  string tag=c.m_belongGroup;if(tag==null||!tag.StartsWith(SupplyTag,StringComparison.Ordinal))return null;
  if(supplyConvoys.TryGetValue(c.Pointer,out var cached)&&cached.Id==c.m_id&&cached.Tag==tag)return cached;
  try{var parts=tag.Substring(SupplyTag.Length).Split(':');if((parts.Length!=3&&parts.Length!=4)||!int.TryParse(parts[0],out int target))return null;
   var m=new CargoMission{Convoy=c,Id=c.m_id,Target=target,Ally=parts.Length==4?Encoding.UTF8.GetString(Convert.FromBase64String(parts[3])):null,Leader=Encoding.UTF8.GetString(Convert.FromBase64String(parts[1])),War=Encoding.UTF8.GetString(Convert.FromBase64String(parts[2])),Tag=tag};supplyConvoys[c.Pointer]=m;return m;
  }catch(FormatException){return null;}
 }
 static bool AllyCargoAllowed(string donor,Wo_DeployTeamCtrl t){
  if(!t||t.m_isPrivate||!Treaty(donor,t.m_belongPower))return false;
  int side=WarSide(t.m_warInfo,t.m_belongPower);if(side<0)return false;
  string foe=t.m_warInfo.MALCGFIEDGL[1-side];
  return !string.IsNullOrEmpty(foe)&&foe!=donor&&!InterceptProtectedFaction(donor,foe)&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(t.m_belongPower,out var ally)&&War(ally,foe);
 }
 static bool CargoOwner(CargoMission m,Wo_DeployTeamCtrl t)=>m.Ally==null?t.m_belongPower==m.Convoy.m_belongPower:t.m_belongPower==m.Ally&&AllyCargoAllowed(m.Convoy.m_belongPower,t);
 static Wo_DeployTeamCtrl SupplyRecipient(CargoMission m){
  if(!LiveCargo(m)||JCCFMNEPIHL.NHMPIFHGAEK==null||!JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(m.Target,out var t)||!t||t.m_id!=m.Target||!CargoOwner(m,t)||t.m_warInfo==null||t.m_warInfo.DJCAONNAOAG!=m.War||t.GetSoldierNum(false)<=0)return null;
  if(m.Leader.Length>0){bool found=false;if(t.m_listHero!=null)foreach(var h in t.m_listHero)if(h!=null&&h.GNBJMIDPNMF==m.Leader){found=true;break;}if(!found)return null;}
  bool participant=false;if(t.m_warInfo.CAEGJINKHHG!=null)foreach(var group in t.m_warInfo.CAEGJINKHHG)if(group!=null)foreach(var member in group)if(member&&member.Pointer==t.Pointer&&member.m_id==t.m_id){participant=true;break;}if(!participant)return null;
  return t;
 }
 static Wo_DeployTeamCtrl MovingSupplyRecipient(CargoMission m){
  if(!LiveCargo(m))return null;
  // Full roster validation is needed at delivery, not once per rendered frame.
  double now=Time.unscaledTime;var t=m.Recipient;
  if(m.RecipientAt<0||now<m.RecipientAt||now-m.RecipientAt>=1||!t||t.m_id!=m.Target||!CargoOwner(m,t)||t.m_warInfo==null||t.m_warInfo.DJCAONNAOAG!=m.War){m.Recipient=SupplyRecipient(m);m.RecipientAt=now;}
  return m.Recipient;
 }
 static List<CargoMission> PhysicalSupplies(){
  var list=new List<CargoMission>();if(JCCFMNEPIHL.MAFOJGCMMMI!=null)foreach(var p in JCCFMNEPIHL.MAFOJGCMMMI){var m=ReadSupplyConvoy(p.Value);if(m!=null)list.Add(m);}return list;
 }
 static double CargoEta(Wo_TransportTeamCtrl c,Vector3 target){
  double distance=0;var pos=c.GetPosition();if(c.m_listMovePos!=null)foreach(var p in c.m_listMovePos){distance+=Vector3.Distance(pos,p);pos=p;}
  if(Vector3.Distance(pos,target)>2)return double.PositiveInfinity;
  double speed=Wo_TransportTeamCtrl.GetMoveSpeed(c.m_belongPower);return speed>0?distance/speed:double.PositiveInfinity;
 }
 static void ObservePhysicalSupplies(FoodBattle b,double now){
  b.Orders.Clear();foreach(var m in PhysicalSupplies()){
   var t=SupplyRecipient(m);if(!t||!Same(t.m_warInfo,b.War)||!b.Watches.TryGetValue(t.Pointer,out var watch))continue;
   var c=m.Convoy;if(c.m_food<=0)continue;double eta=CargoEta(c,b.War.HBDCHNBAMFL);
   AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(c.m_fromCity??"",out var source);
   b.Orders.Add(new(){Watch=watch,City=source,CityId=c.m_fromCity,Faction=c.m_belongPower,Amount=c.m_food,Due=now+eta,RouteSeconds=eta,Convoy=c});
  }
 }
 static bool DispatchFoodConvoy(FoodBattle b,FoodOrder order){
  var source=order.City;var army=order.Watch.Team;
  bool allied=army.m_belongPower!=order.Faction;
  if(allied&&!AllyCargoAllowed(order.Faction,army))return false;
  if(!FoodMember(b,order.Watch)||order.Amount<=0||FoodSpare(source,order.Faction)<order.Amount||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(order.Faction,out var faction))return false;
  if(!ReliefPath(source.BKBGONADDJA,b.War.HBDCHNBAMFL,faction,BattleTransitRegion(b.War,faction),false,out var points,out _)||points==null||points.Count==0)return false;
  Wo_TransportTeamCtrl c=null;int before=source.AMPFPDCFKML.CJOMACINGIP;bool debited=false,done=false;
  try{
   c=Wo_TransportTeamCtrl.GetOne(false,false);if(!c)return false;
   c.m_belongPower=order.Faction;c.m_fromCity=source.GNBJMIDPNMF;c.m_toCity=source.GNBJMIDPNMF;c.m_belongGroup=PackSupply(army,b.War)+(allied?":"+Convert.ToBase64String(Encoding.UTF8.GetBytes(army.m_belongPower)):"");c.m_money=0;c.m_food=order.Amount;c.m_listArmy.Clear();
   c.SetPosition(source.BKBGONADDJA);c.SetDestination(b.War.HBDCHNBAMFL);
   // The complete validated route is already the active path. A second
   // copy in the coarse waypoint queue would replay the journey backwards.
   c.EFKKOGLBEDJ.Clear();c.m_listMovePos.Clear();foreach(var p in points){c.m_listMovePos.Add(p);}c.NBJKIDFNAGC=b.War.HBDCHNBAMFL;
   debited=true;c.RemoveFromCity();if(source.AMPFPDCFKML.CJOMACINGIP!=before-order.Amount||c.m_food!=order.Amount)throw new InvalidOperationException("Supply convoy departure debit mismatch");
   JCCFMNEPIHL.CJJENBPHGLC(c);if(!JCCFMNEPIHL.MAFOJGCMMMI.TryGetValue(c.m_id,out var registered)||registered.Pointer!=c.Pointer)throw new InvalidOperationException("Supply convoy registration failed");
   c.gameObject.SetActive(true);ReadSupplyConvoy(c);order.Convoy=c;done=true;
   Report($"supply-convoy-depart war={b.Name} team={army.m_id} convoy={c.m_id} source={source.GNBJMIDPNMF} food={c.m_food} physical=true debitAtDeparture=true",()=>Record(c.m_belongPower,c.m_belongPower==army.m_belongPower?"보급 출발":"동맹 보급 출발",JCity(source.GNBJMIDPNMF)+" → "+JTeam(army)+" · "+JNum(c.m_food)));return true;
  }catch(Exception e){Error(e);return false;}
  finally{if(!done&&c){if(debited)source.AMPFPDCFKML.CJOMACINGIP=before;RemoveSupplyConvoy(c);}}
 }
 static void RemoveSupplyConvoy(Wo_TransportTeamCtrl c){
  supplyConvoys.Remove(c.Pointer);if(JCCFMNEPIHL.MAFOJGCMMMI!=null&&JCCFMNEPIHL.MAFOJGCMMMI.TryGetValue(c.m_id,out var x)&&x.Pointer==c.Pointer)JCCFMNEPIHL.MAFOJGCMMMI.Remove(c.m_id);
  c.m_food=0;c.m_money=0;c.m_belongGroup="";c.m_listArmy.Clear();c.Recycle();
 }
 static bool ReturnSupplyConvoy(CargoMission m){
  if(!LiveCargo(m))return false;var c=m.Convoy;
  if(!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(c.m_belongPower,out var faction))return false;
  var available=new List<DPEPLODJFLG>();foreach(var kv in AKPDLMELHJO.GLCKKGJNMFO)if(kv.Value?.AMPFPDCFKML?.FCCCAEMCIEL==c.m_belongPower)available.Add(kv.Value);
  // A lost battlefield may now be hostile. Allow departure from the
  // current region only; intermediate regions still require passage.
  var start=c.GetPosition();var cities=available.OrderBy(x=>x.NPKOEOFGNCK()).ThenBy(x=>Vector3.Distance(start,x.BKBGONADDJA)).ThenBy(x=>x.GNBJMIDPNMF,StringComparer.Ordinal).ToList();
  if(m.ReturnCursor>=cities.Count)m.ReturnCursor=0;
  int end=Math.Min(cities.Count,m.ReturnCursor+2);string failure="no-friendly-endpoint";
  while(m.ReturnCursor<end){
   var city=cities[m.ReturnCursor++];string id=city.GNBJMIDPNMF;
   bool CanUnload()=>!city.NPKOEOFGNCK()||(enabled?.Value==true&&autoSupply?.Value==true&&DefenseWar(city,c.m_belongPower)!=null);
   if(!CanUnload()){failure="siege-unverified";continue;}
   if(!JCCFMNEPIHL.CCAGIJJGGCE.TryGetValue(id,out var ctrl)||!ctrl){failure="controller-missing";continue;}
   if(!ReliefPath(start,city.BKBGONADDJA,faction,null,true,out var points,out _)||points==null||points.Count==0){failure=reliefRouteFailure??"no-road";continue;}
   if(!LiveCargo(m)||city.AMPFPDCFKML?.FCCCAEMCIEL!=c.m_belongPower||!CanUnload())return false;
   // Do not let our own MoveToCity prefix release the tag until the
   // native command has accepted this destination.
   string previous=c.m_toCity;m.RoutingHome=true;
   try{c.MoveToCity(ctrl,true,false);}finally{m.RoutingHome=false;}
   if(!LiveCargo(m))return false;
   if(c.m_toCity!=id){c.m_toCity=previous;failure="native-order-rejected";continue;}
   c.EFKKOGLBEDJ.Clear();c.m_listMovePos.Clear();foreach(var p in points)c.m_listMovePos.Add(p);c.NBJKIDFNAGC=city.BKBGONADDJA;
   c.m_belongGroup="";supplyConvoys.Remove(c.Pointer);Report($"supply-convoy-return convoy={c.m_id} city={id} food={c.m_food} candidate={m.ReturnCursor}/{cities.Count} actualTravelRequired=true",()=>Record(c.m_belongPower,"수송대 회군",JCity(id)+" 방면 · 군량 "+JNum(c.m_food)));return true;
  }
  bool exhausted=m.ReturnCursor>=cities.Count;
  m.CheckAt=Time.unscaledTime+(exhausted?10:.25);c.m_listMovePos.Clear();c.EFKKOGLBEDJ.Clear();
  if(exhausted&&Gate("supply-stranded:"+c.m_id,30))Note($"supply-convoy-stranded convoy={c.m_id} food={c.m_food} cargoRetained=true checked={cities.Count} lastFailure={failure} position={start}");
  return false;
 }
 static bool FinishSupplyConvoy(Wo_TransportTeamCtrl __instance){
  var m=ReadSupplyConvoy(__instance);if(m==null)return true;
  try{
   if(!LiveCargo(m)||FDJBDOAONLG.MLPIBOOODNN==null||AKPDLMELHJO.GLCKKGJNMFO==null)return false;
   var c=__instance;var t=SupplyRecipient(m);
   var defense=t?DefenseSupplyCity(t.m_warInfo,t.m_belongPower):null;if(defense!=null&&m.Ally==null){ConvertDefenseCargo(m,defense,t.m_warInfo);return false;}
   if(!t||enabled?.Value!=true||autoSupply?.Value!=true){ReturnSupplyConvoy(m);return false;}
   if(Vector3.Distance(c.GetPosition(),t.m_warInfo.HBDCHNBAMFL)>2||(c.m_listMovePos?.Count??0)>0)return false;
   if(defense!=null&&m.Ally!=null){
    var row=defense.AMPFPDCFKML;int stock=row.CJOMACINGIP,load=c.m_food;
    int add=(int)Math.Clamp((long)int.MaxValue-stock,0L,Math.Max(0,load));row.CJOMACINGIP=stock+add;c.m_food=load-add;
    Note($"ally-siege-arrive convoy={c.m_id} donor={c.m_belongPower} ally={m.Ally} city={defense.GNBJMIDPNMF} food={add}");
    if(c.m_food==0)RemoveSupplyConvoy(c);else ReturnSupplyConvoy(m);return false;
   }
   int before=t.GetFood(),cargo=Math.Max(0,c.m_food),amount=(int)Math.Min(cargo,Math.Max(0L,(long)int.MaxValue-before));
   Exception error=null;try{if(amount>0)t.AddFood(amount);}catch(Exception e){error=e;}
   int credited=(int)Math.Clamp((long)t.GetFood()-before,0,amount);c.m_food=cargo-credited;
   if(credited>0){if(foodBattles.TryGetValue(t.m_warInfo.Pointer,out var b)&&b.Watches.TryGetValue(t.Pointer,out var watch))watch.Trend.Credit(credited);if(IsDirect(t.m_warInfo)&&Wa_Controller.m_battleUI!=null)Wa_Controller.RefreshFoodUI();}
   Report($"supply-convoy-arrive convoy={c.m_id} team={t.m_id} food={credited} remainingCargo={c.m_food} physical=true creditException={error!=null}",()=>{if(credited>0){Record(c.m_belongPower,"보급 도착",JTeam(t)+" · 군량 +"+JNum(credited));if(c.m_belongPower!=t.m_belongPower)Record(t.m_belongPower,"동맹 보급 수령",JTeam(t)+" · 군량 +"+JNum(credited));}});
   if(error!=null)Error(error);
   if(c.m_food==0)RemoveSupplyConvoy(c);else{m.CheckAt=Time.unscaledTime+5;ReturnSupplyConvoy(m);}return false;
  }catch(Exception e){Error(e);return false;}
 }
 struct SupplyUpdateState {public int Id;public string City;public bool Masked;}
 static bool InstantSupply(CargoMission m){
  if(m.Ally!=null)return false;if(Time.unscaledTime<m.InstantCheckAt)return false;m.InstantCheckAt=Time.unscaledTime+2;
  if(!LiveCargo(m)||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(m.Convoy.m_belongPower,out var f)||!f.FOEGLEKLBIB())return false;
  var t=SupplyRecipient(m);if(!t||enabled?.Value!=true||autoSupply?.Value!=true)return false;
  // The same vanilla faction predicate used by Transport.Update permits
  // immediate delivery. Preserve that effect, but deliver to the real battle.
  var c=m.Convoy;c.SetPosition(t.m_warInfo.HBDCHNBAMFL);c.m_listMovePos.Clear();c.EFKKOGLBEDJ.Clear();
  Note($"supply-native-instant convoy={c.m_id} team={t.m_id} destination=battlefield");FinishSupplyConvoy(c);return true;
 }
 static bool BeforeSupplyConvoyUpdate(Wo_TransportTeamCtrl __instance,ref SupplyUpdateState __state){
  __state=default;
  if(enabled?.Value==true&&autoSupply?.Value==true&&IsDirect(Wa_Controller.m_warInfo)&&DirectDefenseCargo(__instance,Wa_Controller.m_warInfo))return false;
  if(!supplyConvoys.TryGetValue(__instance.Pointer,out var m)||m.Id!=__instance.m_id)return true;
  try{
   if(!LiveCargo(m)){supplyConvoys.Remove(__instance.Pointer);return true;}
   if(FDJBDOAONLG.MLPIBOOODNN==null||AKPDLMELHJO.GLCKKGJNMFO==null)return false;
   var recipient=MovingSupplyRecipient(m);bool direct=recipient&&IsDirect(recipient.m_warInfo);
   // Direct battles advance cargo exactly once in DirectBattleTick. The world
   // hook must not advance it again, including during paused tactical menus.
   if(Time.timeScale<=0||OOAOLFDEOIM.BCGKLGIAKBM&&!direct)return false;
   if(Time.unscaledTime>=m.CheckAt){m.CheckAt=Time.unscaledTime+2;
    if(__instance.m_belongGroup!=m.Tag){supplyConvoys.Remove(__instance.Pointer);return true;}
    var t=SupplyRecipient(m);if(!t||!enabled.Value||!autoSupply.Value){return ReturnSupplyConvoy(m);}
    if((__instance.m_listMovePos?.Count??0)==0||Vector3.Distance(__instance.NBJKIDFNAGC,t.m_warInfo.HBDCHNBAMFL)>2){
     if(Vector3.Distance(__instance.GetPosition(),t.m_warInfo.HBDCHNBAMFL)<=2){FinishSupplyConvoy(__instance);return false;}
     if(FDJBDOAONLG.FNILOFPFKJE.TryGetValue(__instance.m_belongPower,out var f)&&ReliefPath(__instance.GetPosition(),t.m_warInfo.HBDCHNBAMFL,f,BattleTransitRegion(t.m_warInfo,f),false,out var points,out _)){
      __instance.SetDestination(t.m_warInfo.HBDCHNBAMFL);__instance.EFKKOGLBEDJ.Clear();__instance.m_listMovePos.Clear();foreach(var p in points){__instance.m_listMovePos.Add(p);}__instance.NBJKIDFNAGC=t.m_warInfo.HBDCHNBAMFL;
     }
    }
   }
   // An empty stranded route must never fall through to native Update:
   // it recycles after FinishMove even if the delivery prefix vetoes it.
   if(direct||!recipient&&(__instance.m_listMovePos?.Count??0)==0)return false;
   if(InstantSupply(m))return false;
   if((__instance.m_listMovePos?.Count??0)==0&&recipient&&Vector3.Distance(__instance.GetPosition(),recipient.m_warInfo.HBDCHNBAMFL)<=2){FinishSupplyConvoy(__instance);return false;}
   // Native Update recycles AFTER FinishMove even when a prefix rejects its
   // delivery. Hide only the fallback city during this synchronous Update;
   // keep native movement, animation and mouse/UI handling intact.
   __state=new(){Id=__instance.m_id,City=__instance.m_toCity,Masked=true};__instance.m_toCity="";return true;
  }catch(Exception e){Error(e);return false;}
 }
 static Exception AfterSupplyConvoyUpdate(Wo_TransportTeamCtrl __instance,SupplyUpdateState __state,Exception __exception){
  if(__state.Masked&&__instance&&__instance.m_id==__state.Id&&string.IsNullOrEmpty(__instance.m_toCity))__instance.m_toCity=__state.City;
  return __exception;
 }
 // Native OnEnable waits two frames, then BMFIGNBBINE redirects to m_toCity.
 // That city is only our safe fallback, not the battlefield. Also called by
 // ReadFromBinary, so block this route reset for tagged cargo before restoring
 // the native saved path. Explicit MoveToCity still relinquishes ownership.
 static bool BeforeSupplyNativeRoute(Wo_TransportTeamCtrl __instance){
  return ReadSupplyConvoy(__instance)==null;
 }
 static void RestoreSupplyConvoy(Wo_TransportTeamCtrl __instance){try{ReadSupplyConvoy(__instance);}catch(Exception e){Error(e);}}
 static void ForgetSupplyConvoy(Wo_TransportTeamCtrl __instance){supplyConvoys.Remove(__instance.Pointer);}
 static void RedirectSupplyConvoy(Wo_TransportTeamCtrl __instance){
  // An explicit native city/coordinate command takes ownership of the cargo.
  var owned=ReadSupplyConvoy(__instance);if(owned==null||owned.RoutingHome)return;
  __instance.m_belongGroup="";supplyConvoys.Remove(__instance.Pointer);
 }
 static void AdvanceSupplyConvoys(BKEDHFGELMK war,float speed){
  AdvanceDefenseConvoys(war,speed);
  movingSupplies.Clear();foreach(var m in supplyConvoys.Values)movingSupplies.Add(m);
  foreach(var m in movingSupplies){
   var t=MovingSupplyRecipient(m);if(!t||!Same(t.m_warInfo,war)||!m.Convoy||!m.Convoy.gameObject.activeSelf)continue;
   if(Time.deltaTime<=0)continue;if(InstantSupply(m))continue;var c=m.Convoy;float old=c.m_curSpeed;c.m_curSpeed=Wo_TransportTeamCtrl.GetMoveSpeed(c.m_belongPower)*speed*Time.unscaledDeltaTime/Time.deltaTime;
   try{c.UpdateMove();if((c.m_listMovePos?.Count??0)==0)FinishSupplyConvoy(c);}finally{if(c)c.m_curSpeed=old;}
  }
 }
 static bool SupplyConvoyInfo(Wo_TransportTeamCtrl __instance,ref string __result){var m=ReadSupplyConvoy(__instance);if(m==null)return true;__result="군량 보급 → "+m.War;return false;}
 static void HookPhysicalSupply(Harmony h){
  HarmonyMethod H(string n)=>new HarmonyMethod(typeof(StrategicSupport),n);
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"FinishMove"),prefix:H(nameof(FinishSupplyConvoy)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"BMFIGNBBINE"),prefix:H(nameof(BeforeSupplyNativeRoute)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"Update"),prefix:H(nameof(BeforeSupplyConvoyUpdate)),finalizer:H(nameof(AfterSupplyConvoyUpdate)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"ReadFromBinary"),postfix:H(nameof(RestoreSupplyConvoy)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"Recycle"),prefix:H(nameof(ForgetSupplyConvoy)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"GetCityInfo"),prefix:H(nameof(SupplyConvoyInfo)));
  h.Patch(AccessTools.Method(typeof(Wo_TransportTeamCtrl),"MoveToCity"),prefix:H(nameof(RedirectSupplyConvoy)));
 }
}
