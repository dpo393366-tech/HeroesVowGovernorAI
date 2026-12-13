using System;
using System.Collections.Generic;
using System.Linq;
using Troop=KABCPBBBEHB;
using City=DPEPLODJFLG;
using Roster=Il2CppSystem.Collections.Generic.List<KABCPBBBEHB>;

public sealed partial class StrategicSupport {
 // Only actual survivors newly credited by a watched dismissal qualify.
 // Retain native objects, not numeric troop types (which are not unique).
 sealed class ReturnBatch {
  public string Owner,Key,From,To;
  public IntPtr Pointer;
  public readonly Dictionary<IntPtr,Troop> Troops=new();
 }
 const string OverflowPrefix="local.heroesvow.governor/return/v1/";
 static readonly Dictionary<string,ReturnBatch> overflowCities=new();
 static readonly Dictionary<int,ReturnBatch> overflowCargo=new();
 static readonly Queue<(string City,ReturnBatch Batch)> overflowPoll=new();
 static bool overflowLoaded;
 static readonly HashSet<IntPtr> processingOverflow=new();
 static void ResetOverflow(){processingOverflow.Clear();overflowCities.Clear();overflowCargo.Clear();overflowPoll.Clear();overflowLoaded=false;}
 static void ForgetOverflow(ReturnBatch b){
  if(b.Key!=null)EONGLFEHIGF.EANNGHPLPOJ?.Remove(b.Key);
  b.Key=null;
 }
 // Fail closed on a different roster after loading. A native pointer is
 // valid within one world only. Check the whole ordered roster and indices.
 static int RosterStamp(Roster list){
  unchecked{
   int stamp=17;
   foreach(var u in list){stamp=stamp*31+(u?.GNBJMIDPNMF??-1);stamp=stamp*31+(u?.CMHBAAEHCPF??-1);}
   return stamp;
  }
 }
 static void PersistOverflow(ReturnBatch b,string where,Roster list){
  if(EONGLFEHIGF.EANNGHPLPOJ==null)return;
  var slots=new List<int>();
  for(int i=0;i<list.Count;i++)if(list[i]!=null&&b.Troops.ContainsKey(list[i].Pointer))slots.Add(i);
  string key=OverflowPrefix+MixEsc(b.Owner)+"/"+where+"/"+list.Count+"/"+RosterStamp(list)+"/"+string.Join(",",slots);
  if(b.Key!=key){QueueWrite(key,1);ForgetOverflow(b);b.Key=key;}
 }
 static string CargoLocation(int id,ReturnBatch b)=>"T"+id+":"+MixEsc(b.From)+":"+MixEsc(b.To);
 static void RestoreOverflow(){
  var flags=EONGLFEHIGF.EANNGHPLPOJ;
  if(overflowLoaded||flags==null||string.IsNullOrEmpty(ManualFaction)||AKPDLMELHJO.GLCKKGJNMFO==null)return;
  var keys=new List<string>();
  foreach(var pair in flags)if(pair.Key.StartsWith(OverflowPrefix,StringComparison.Ordinal))keys.Add(pair.Key);
  overflowLoaded=true;
  foreach(var key in keys){
   bool valid=false;
   try{
    var tokens=key.Substring(OverflowPrefix.Length).Split('/');
    if(tokens.Length!=5||Uri.UnescapeDataString(tokens[0])!=ManualFaction)continue;
    var b=new ReturnBatch{Owner=ManualFaction,Key=key};string city=null;int id=0;Roster list;
    if(tokens[1].StartsWith("C",StringComparison.Ordinal)){
     city=Uri.UnescapeDataString(tokens[1].Substring(1));
     if(overflowCities.ContainsKey(city)||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(city,out var c)||c?.AMPFPDCFKML?.FCCCAEMCIEL!=b.Owner)continue;
     list=c.AMPFPDCFKML.PBJLDMLAPFH;b.Pointer=c.Pointer;
    }else{
     var parts=tokens[1].Substring(1).Split(':');
     if(parts.Length!=3||!int.TryParse(parts[0],out id)||overflowCargo.ContainsKey(id)||JCCFMNEPIHL.MAFOJGCMMMI==null||
       !JCCFMNEPIHL.MAFOJGCMMMI.TryGetValue(id,out var t)||!t||t.m_isPrivate||t.m_belongPower!=b.Owner)continue;
     b.From=t.m_fromCity;b.To=t.m_toCity;if(tokens[1]!=CargoLocation(id,b))continue;
     list=t.m_listArmy;b.Pointer=t.Pointer;
    }
    if(list==null||tokens[2]!=list.Count.ToString()||tokens[3]!=RosterStamp(list).ToString()){
     Note($"mixed-overflow-restore skipped={tokens[1]} reason=roster-changed");continue;
    }
    var slots=tokens[4].Split(',');
    foreach(string slot in slots)if(int.TryParse(slot,out int i)&&i>=0&&i<list.Count&&list[i]!=null&&list[i].FCCCAEMCIEL==b.Owner)b.Troops[list[i].Pointer]=list[i];
    if(b.Troops.Count!=slots.Length)continue;
    if(city!=null){overflowCities.Add(city,b);overflowPoll.Enqueue((city,b));}
    else overflowCargo.Add(id,b);
    valid=true;
   }catch(Exception e){Error(e);}
   finally{if(!valid)flags.Remove(key);}
  }
 }
 static void RegisterReturned(string owner,Dictionary<IntPtr,string> arrived){
  if(owner!=ManualFaction||arrived.Count==0)return;
  RestoreOverflow();
  foreach(var name in arrived.Values.Where(s=>!string.IsNullOrEmpty(s)).Distinct()){
   if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(name,out var city)||city?.AMPFPDCFKML?.FCCCAEMCIEL!=owner)continue;
   var list=city.AMPFPDCFKML.PBJLDMLAPFH;
   if(list==null)continue;
   RefreshExcess(city);
   if(!overflowCities.TryGetValue(name,out var b)){
    b=new ReturnBatch{Owner=owner,Pointer=city.Pointer};overflowCities[name]=b;overflowPoll.Enqueue((name,b));
   }
   foreach(var u in list)if(u!=null&&arrived.TryGetValue(u.Pointer,out var home)&&home==name&&u.FCCCAEMCIEL==owner&&u.DGPFCIEJEGE==name&&u.CMHBAAEHCPF>0)
    b.Troops[u.Pointer]=u;
   RefreshExcess(city);
  }
 }
 static HashSet<IntPtr> RefreshExcess(City c){
  if(overflowCities.Count==0||c==null||processingOverflow.Contains(c.Pointer)||!overflowCities.TryGetValue(c.GNBJMIDPNMF,out var b))return null;
  string name=c.GNBJMIDPNMF;var list=c.AMPFPDCFKML?.PBJLDMLAPFH;
  if(c.Pointer==b.Pointer&&list!=null&&b.Owner==ManualFaction&&c.AMPFPDCFKML.FCCCAEMCIEL==b.Owner){
   var residents=new HashSet<IntPtr>();var candidates=new List<Troop>();bool duplicate=false;
   foreach(var u in list)if(u!=null){
    if(!residents.Add(u.Pointer)){duplicate=true;continue;}
    if(b.Troops.ContainsKey(u.Pointer)&&u.CMHBAAEHCPF>0&&u.FCCCAEMCIEL==b.Owner&&u.DGPFCIEJEGE==name)candidates.Add(u);
   }
   if(duplicate)return null;
   // Keep pending identity only while an inbound trip still reserves the
   // slot. Never export or exempt a stack based on a forecast alone.
   int cap=Math.Max(0,c.PADAAGAGELK()),actual=Math.Max(0,residents.Count-cap);
   if(actual<candidates.Count)AddIncomingUnits(c,residents,AttackTeams());
   int n=Math.Min(candidates.Count,residents.Count-cap);
   if(n>0){
    b.Troops.Clear();
    foreach(var u in candidates.Skip(candidates.Count-n))b.Troops.Add(u.Pointer,u);
    PersistOverflow(b,"C"+MixEsc(name),list);
    if(actual==0)return null;
    return candidates.Skip(Math.Max(0,candidates.Count-actual)).Select(u=>u.Pointer).ToHashSet();
   }
  }
  ForgetOverflow(b);overflowCities.Remove(name);return null;
 }
 static bool MixedExportAllowed(City source,List<Troop> selected,string reason){
  if(reason!="capacity-overflow"||enabled?.Value!=true||support?.Value!=true||rebalanceGarrisons?.Value!=true)return false;
  var ids=RefreshExcess(source);
  if(ids==null||selected.Count==0||selected.Count>ids.Count)return false;
  foreach(var u in selected)if(u==null||!ids.Remove(u.Pointer))return false;
  return true;
 }
 static void TrackOverflowCargo(City source,Wo_TransportTeamCtrl t,List<Troop> selected){
  if(!overflowCities.TryGetValue(source.GNBJMIDPNMF,out var b))return;
  var cargo=new ReturnBatch{Owner=b.Owner,Pointer=t.Pointer,From=t.m_fromCity,To=t.m_toCity};
  foreach(var u in selected)if(b.Troops.ContainsKey(u.Pointer))cargo.Troops[u.Pointer]=u;
  if(cargo.Troops.Count>0){
   if(overflowCargo.TryGetValue(t.m_id,out var old))ForgetOverflow(old);
   overflowCargo[t.m_id]=cargo;PersistOverflow(cargo,CargoLocation(t.m_id,cargo),t.m_listArmy);
  }
  RefreshExcess(source);
 }
 static void ReceiveOverflow(CargoSnapshot s){
  if(!overflowCargo.TryGetValue(s.Id,out var b)||b.Pointer!=s.Pointer||b.Owner!=s.Faction)return;
  var arrived=new Dictionary<IntPtr,string>();
  foreach(var snap in new[]{s.Destination,s.Source}){
   if(snap?.City?.AMPFPDCFKML?.PBJLDMLAPFH==null)continue;
   foreach(var u in snap.City.AMPFPDCFKML.PBJLDMLAPFH)if(u!=null&&b.Troops.ContainsKey(u.Pointer)&&!snap.Units.Contains(u.Pointer))arrived[u.Pointer]=snap.City.GNBJMIDPNMF;
  }
  if(arrived.Count==0)return;
  RegisterReturned(b.Owner,arrived);ForgetOverflow(b);overflowCargo.Remove(s.Id);
 }
 static void PollOverflow(){
  if(overflowCargo.Count!=0&&Gate("mixed-cargo-cleanup",3)&&JCCFMNEPIHL.MAFOJGCMMMI!=null){
   foreach(var p in overflowCargo.ToArray())
    if(!JCCFMNEPIHL.MAFOJGCMMMI.TryGetValue(p.Key,out var t)||!t||t.Pointer!=p.Value.Pointer){ForgetOverflow(p.Value);overflowCargo.Remove(p.Key);}
  }
  if(overflowPoll.Count==0)return;
  var entry=overflowPoll.Dequeue();
  if(!overflowCities.TryGetValue(entry.City,out var b)||entry.Batch!=b)return;
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(entry.City,out var city)||city==null){ForgetOverflow(b);overflowCities.Remove(entry.City);return;}
  overflowPoll.Enqueue(entry);
  if(!Gate("mixed-retry:"+entry.City,2)||RefreshExcess(city)==null||!DistributionCity(city,out var f))return;
  work.Add("capacity-emergency:"+entry.City,()=>SafePhases(CapacityTransferSteps(city,f)).GetEnumerator());
 }
 // Scope the exemption to the native over-capacity pass. Leave the private
 // army path and all pre-existing excess in the original native routine.
 sealed class OverflowDay {
  public Roster List;
  public City Source;
  public readonly List<(int Index,Troop Unit)> Held=new();
 }
 static void BeginOverflowDay(City __instance,out OverflowDay __state){
  __state=null;
  try{
   if(enabled?.Value!=true||__instance?.AMPFPDCFKML==null||__instance.AMPFPDCFKML.FCCCAEMCIEL!=ManualFaction||!Ready())return;
   RestoreOverflow();
   var ids=RefreshExcess(__instance);if(ids==null)return;
   var list=__instance.AMPFPDCFKML.PBJLDMLAPFH;
   __state=new OverflowDay{List=list,Source=__instance};
   processingOverflow.Add(__instance.Pointer);
   for(int i=list.Count-1;i>=0;i--){
    var u=list[i];if(u==null||!ids.Contains(u.Pointer))continue;
    __state.Held.Add((i,u));list.RemoveAt(i);
   }
  }catch(Exception e){EndOverflowDay(__state);__state=null;Error(e);}
 }
 static void EndOverflowDay(OverflowDay __state){
  if(__state==null)return;
  try{
   var list=__state.List;
   var present=new HashSet<IntPtr>();
   foreach(var u in list)if(u!=null)present.Add(u.Pointer);
   for(int i=__state.Held.Count-1;i>=0;i--){
    var p=__state.Held[i];if(present.Add(p.Unit.Pointer))list.Insert(Math.Min(p.Index,list.Count),p.Unit);
   }
   __state.Held.Clear();
  }catch(Exception e){Error(e);}
  finally{processingOverflow.Remove(__state.Source.Pointer);}
  try{RefreshExcess(__state.Source);}catch(Exception e){Error(e);}
 }
}
