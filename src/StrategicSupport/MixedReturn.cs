using System;
using System.Collections.Generic;
using System.Linq;

// Only a completed, same-faction MergeToTeam can create a watch. Sharing a
// battlefield or being near a city does not convey authority over another team.
public sealed partial class StrategicSupport {
 static bool GuardDistrictGenerator(DPEPLODJFLG __instance) =>
  enabled?.Value!=true || ManualInput || (manualGovernorDepth==0 && interceptionScope==null) || !DirectDistrict(__instance);

 sealed class MixedArmy {
  public Wo_DeployTeamCtrl Team;
  public int Id,End; // -1 = battle witnessed, 0 = waiting for battle, positive = end time in thousandths of a day
  public string Owner,Key;
  public readonly Dictionary<string,string> Home=new();
  public readonly HashSet<string> Direct=new();
  public readonly List<(int Type,string Leader)> Units=new();
  public readonly HashSet<IntPtr> People=new(),Troops=new();
  public bool Closing;
  public int Created,RetryAt;
 }
 sealed class MixedJoin {public MixedArmy Record; public int Donor; public IntPtr Pointer; public bool Combat;}
 const string MixedPrefix="local.heroesvow.governor/mixed/v1/";
 static readonly Dictionary<int,MixedArmy> mixed=new();
 static readonly Dictionary<IntPtr,MixedArmy> mixedHeroes=new(),mixedTroops=new();
 static readonly Queue<MixedArmy> mixedQueue=new();
 static void ResetMixed(){ResetOverflow();mixed.Clear();mixedQueue.Clear();mixedHeroes.Clear();mixedTroops.Clear();}
 static bool CurrentMixed(MixedArmy a)=>mixed.TryGetValue(a.Id,out var owner)&&owner==a;
 static bool MixedProtected(Wo_DeployTeamCtrl t)=>mixed.Count!=0&&mixed.TryGetValue(t.m_id,out var a)&&a.Team&&a.Team.Pointer==t.Pointer&&a.Owner==t.m_belongPower;
 static bool RegularMixed(Wo_DeployTeamCtrl t)=>t&&!t.m_isPrivate&&!t.IncludePlayer()&&!string.IsNullOrEmpty(t.m_belongPower)
  &&t.m_belongPower==ManualFaction&&t.m_listHero!=null&&t.m_listHero.Count>0&&t.m_dicDeployArmy!=null;
 static bool ReadMixedPart(MixedArmy a,Wo_DeployTeamCtrl t){
  mixed.TryGetValue(t.m_id,out var prior);
  if(prior!=null&&!MixedProtected(t))return false;
  bool manual=ManualProtected(t);
  foreach(var h in t.m_listHero){
   if(h?.AMPFPDCFKML==null||h.GNBJMIDPNMF==FDJBDOAONLG.NAOOFCELAOB||h.AMPFPDCFKML.FCCCAEMCIEL!=a.Owner)return false;
   string id=h.GNBJMIDPNMF,city=h.AMPFPDCFKML.GDOGLAMADHM;
   if(string.IsNullOrEmpty(id)||string.IsNullOrEmpty(city)||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(city,out var c)
    ||c?.AMPFPDCFKML?.FCCCAEMCIEL!=a.Owner||!a.Home.TryAdd(id,city))return false;
   bool direct=DirectDistrict(c);
   if(prior!=null){
    if(!prior.Home.TryGetValue(id,out var original)||original!=city||prior.Direct.Contains(id)!=direct)return false;
   }else{
    // No automatic authority over two manually dispatched contingents.
    if(direct!=manual||direct&&QueueRead(ManualKey(a.Owner,"hero",id)+"/army")==0)return false;
   }
   if(direct)a.Direct.Add(id);
  }
  foreach(var group in t.m_dicDeployArmy){
   if(!a.Home.ContainsKey(group.Key)||group.Value==null)return false;
   foreach(var unit in group.Value){
    if(unit==null||unit.FCCCAEMCIEL!=a.Owner||!a.Troops.Add(unit.Pointer))return false;
    a.Units.Add((unit.GNBJMIDPNMF,group.Key));
   }
  }
  return true;
 }
 static MixedJoin PrepareMixed(Wo_DeployTeamCtrl from,Wo_DeployTeamCtrl to){
  if(enabled?.Value!=true||EONGLFEHIGF.EANNGHPLPOJ==null||!RegularMixed(from)||!RegularMixed(to)||from.m_id==to.m_id||
     !LiveTeam(to)||(!ManualProtected(from)&&!ManualProtected(to)))return null;
  var a=new MixedArmy{Team=to,Owner=to.m_belongPower,Id=to.m_id,Created=ManualNow};
  if(!ReadMixedPart(a,from)||!ReadMixedPart(a,to)||a.Direct.Count==0||a.Direct.Count==a.Home.Count||a.Units.Count<2)return null;
  return new(){Record=a,Donor=from.m_id,Pointer=from.Pointer,Combat=from.m_warInfo!=null||to.m_warInfo!=null};
 }
 static void FinishMixed(MixedJoin join){
  var a=join.Record;var t=a.Team;
  if(!LiveTeam(t)||t.m_id!=a.Id||!RegularMixed(t)||t.m_listHero.Count!=a.Home.Count||
     t.m_listHero.ToArray().Any(h=>h==null||!a.Home.ContainsKey(h.GNBJMIDPNMF))||!a.Troops.SetEquals(ArmyUnitIds(t)))return;
  if(mixed.TryGetValue(join.Donor,out var other)&&other.Team.Pointer==join.Pointer)DropMixed(other);
  CancelMixed(t);
  if(!JCCFMNEPIHL.NHMPIFHGAEK.ContainsKey(join.Donor))QueueWrite(ManualKey(a.Owner,"team",join.Donor.ToString()),0);
  if(join.Combat||t.m_warInfo!=null)a.End=-1;
  QueueWrite(ManualKey(a.Owner,"team",a.Id.ToString()),-1);TrackManual(t);
  AddMixed(a);
 }
 // Saved records contain native IDs only. Never persist a Unity pointer.
 static string MixEsc(string s)=>Uri.EscapeDataString(s);
 static string MixKey(MixedArmy a){
  var parts=new List<string>{MixEsc(a.Owner),a.Id.ToString(),a.Created.ToString()};
  foreach(var p in a.Home)parts.Add((a.Direct.Contains(p.Key)?"P":"A")+MixEsc(p.Key)+":"+MixEsc(p.Value));
  foreach(var p in a.Units)parts.Add("U"+p.Type+":"+MixEsc(p.Leader));
  return MixedPrefix+string.Join("/",parts);
 }
 static void AddMixed(MixedArmy a){
  a.Key??=MixKey(a);mixed[a.Id]=a;mixedQueue.Enqueue(a);
  foreach(var h in a.Team.m_listHero)if(h!=null&&a.Home.ContainsKey(h.GNBJMIDPNMF)){mixedHeroes[h.Pointer]=a;a.People.Add(h.Pointer);}
  foreach(var unit in ArmyUnitIds(a.Team)){mixedTroops[unit]=a;a.Troops.Add(unit);}
  QueueWrite(a.Key,a.End);
 }
 static void RestoreMixed(){
  if(EONGLFEHIGF.EANNGHPLPOJ==null||JCCFMNEPIHL.NHMPIFHGAEK==null)return;
  RestoreOverflow();
  var rows=new List<(string Key,int End)>();
  foreach(var p in EONGLFEHIGF.EANNGHPLPOJ)if(p.Key.StartsWith(MixedPrefix,StringComparison.Ordinal))rows.Add((p.Key,p.Value));
  foreach(var row in rows){
   try{
    var b=row.Key.Substring(MixedPrefix.Length).Split('/');
    if(b.Length<7||!int.TryParse(b[1],out var id)||!int.TryParse(b[2],out var created)||created>ManualNow+2||
     !JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(id,out var t)||!RegularMixed(t)||t.m_belongPower!=Uri.UnescapeDataString(b[0])){EONGLFEHIGF.EANNGHPLPOJ.Remove(row.Key);continue;}
    if(mixed.ContainsKey(id))continue;
    var a=new MixedArmy{Team=t,Id=id,Owner=t.m_belongPower,End=row.End,Key=row.Key,Created=created};
    foreach(var part in b.Skip(3)){
     var pair=part.Substring(1).Split(':');var k=Uri.UnescapeDataString(pair[0]);var v=Uri.UnescapeDataString(pair[1]);
     if(part[0]=='U')a.Units.Add((int.Parse(k),v));
     else{a.Home.Add(k,v);if(part[0]=='P')a.Direct.Add(k);}
    }
    if(!MixedRoster(a,false)){EONGLFEHIGF.EANNGHPLPOJ.Remove(row.Key);continue;}
    AddMixed(a);
   }catch(Exception e){Error(e);}
  }
 }
 static void DropMixed(MixedArmy a){
  if(!CurrentMixed(a))return;
  mixed.Remove(a.Id);
  foreach(var p in a.People)if(mixedHeroes.TryGetValue(p,out var old)&&old==a)mixedHeroes.Remove(p);
  foreach(var p in a.Troops)if(mixedTroops.TryGetValue(p,out var old)&&old==a)mixedTroops.Remove(p);
  EONGLFEHIGF.EANNGHPLPOJ?.Remove(a.Key);
 }
 static void CancelMixed(Wo_DeployTeamCtrl t){if(MixedProtected(t))DropMixed(mixed[t.m_id]);}
 static void MixedBattleEnded(BKEDHFGELMK war){
  if(mixed.Count==0||war==null||enabled?.Value!=true)return;
  try{
   // Observe actual membership even for a battle shorter than a world tick.
   if(war.CAEGJINKHHG==null)return;
   foreach(var side in war.CAEGJINKHHG)if(side!=null)foreach(var t in side){
    if(!t||!MixedProtected(t))continue;
    var a=mixed[t.m_id];if(a.Closing)continue;
    if(t.m_warInfo!=null&&!Same(war,t.m_warInfo))continue;
    a.RetryAt=0;a.End=ManualNow;QueueWrite(a.Key,a.End);
   }
  }catch(Exception e){Error(e);}
 }
 // A commander can lead stacks from more than one directly managed city.
 // Keep a valid direct stack origin in preference to the commander's city.
 static string MixedHome(MixedArmy a,string leader,KABCPBBBEHB u){
  string home=a.Home[leader],city=u.DGPFCIEJEGE;
  if(!string.IsNullOrEmpty(city)&&city!=home&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(city,out var c)
   &&c?.AMPFPDCFKML?.FCCCAEMCIEL==a.Owner&&DirectDistrict(c))return city;
  return home;
 }
 static bool MixedRoster(MixedArmy a,bool admission,bool allowOverflow=false){
  var t=a.Team;var ids=new HashSet<IntPtr>();
  // Separate native stacks can have the same numeric ID. Persist their
  // multiplicities per commander, then check actual pointers within one load.
  var remaining=new Dictionary<(int,string),int>();
  foreach(var k in a.Units){remaining.TryGetValue(k,out var count);remaining[k]=count+1;}
  var homes=new Dictionary<string,int>();var leaders=new HashSet<string>();
  bool direct=false,delegated=false;
  foreach(var h in t.m_listHero){
   if(h?.AMPFPDCFKML==null||h.NJGELJHBCOF||h.AMPFPDCFKML.FCCCAEMCIEL!=a.Owner||h.GNBJMIDPNMF==FDJBDOAONLG.NAOOFCELAOB||
    !a.Home.TryGetValue(h.GNBJMIDPNMF,out var home)||h.AMPFPDCFKML.GDOGLAMADHM!=home||!leaders.Add(h.GNBJMIDPNMF))return false;
   if(!homes.ContainsKey(home))homes[home]=0;
  }
  foreach(var group in t.m_dicDeployArmy){
   if(!leaders.Contains(group.Key)||group.Value==null)return false;
   foreach(var u in group.Value){
    if(u==null||u.FCCCAEMCIEL!=a.Owner||!ids.Add(u.Pointer)||(admission&&!a.Troops.Contains(u.Pointer)))return false;
    var k=(u.GNBJMIDPNMF,group.Key);
    if(!remaining.TryGetValue(k,out int count)||count<=0)return false;
    remaining[k]=count-1;
    if(u.CMHBAAEHCPF<=0)continue;
    string destination=MixedHome(a,group.Key,u);
    homes.TryGetValue(destination,out int slots);homes[destination]=slots+1;
    if(a.Direct.Contains(group.Key))direct=true;else delegated=true;
   }
  }
  if(!direct||!delegated)return false;
  if(!admission)return true;
  var teams=AttackTeams();
  foreach(var p in homes){
   if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(p.Key,out var c)||c?.AMPFPDCFKML?.FCCCAEMCIEL!=a.Owner||c.NPKOEOFGNCK()
      ||(!allowOverflow&&CapacityRoom(c,teams,t)<p.Value)||c.AMPFPDCFKML.PBJLDMLAPFH==null)return false;
   foreach(var g in c.AMPFPDCFKML.PBJLDMLAPFH)if(g!=null&&ids.Contains(g.Pointer))return false;
  }
  // Dismiss must not credit a stack that is already in another roster.
  foreach(var pair in AKPDLMELHJO.GLCKKGJNMFO){
   if(homes.ContainsKey(pair.Key)||pair.Value?.AMPFPDCFKML?.PBJLDMLAPFH==null)continue;
   foreach(var g in pair.Value.AMPFPDCFKML.PBJLDMLAPFH)if(g!=null&&ids.Contains(g.Pointer))return false;
  }
  if(JCCFMNEPIHL.MAFOJGCMMMI!=null)foreach(var pair in JCCFMNEPIHL.MAFOJGCMMMI){
   var convoy=pair.Value;if(convoy&&convoy.m_listArmy!=null)foreach(var g in convoy.m_listArmy)if(g!=null&&ids.Contains(g.Pointer))return false;
  }
  foreach(var other in teams)if(other&&other.Pointer!=t.Pointer&&other.m_dicDeployArmy!=null)
   foreach(var group in other.m_dicDeployArmy)if(group.Value!=null)foreach(var u in group.Value)if(u!=null&&ids.Contains(u.Pointer))return false;
  return true;
 }
}
public sealed partial class StrategicSupport {
 static void PollMixed(){
  int count=Math.Min(mixedQueue.Count,8);
  for(int i=0;i<count;i++){
   var a=mixedQueue.Dequeue();
   if(!CurrentMixed(a))continue;
   try{CheckMixed(a);}
   catch(Exception e){if(!LiveTeam(a.Team))DropMixed(a);else a.RetryAt=ManualNow+500;Error(e);}
   if(CurrentMixed(a))mixedQueue.Enqueue(a);
  }
 }
 static bool MixedIdle(Wo_DeployTeamCtrl t)=>CampIdle(t)&&!t.m_isEnterCity&&!t.m_responseToPlayer&&!t.m_responseTeam&&!t.m_responseTeamAI
  &&string.IsNullOrEmpty(t.m_targetCity)&&string.IsNullOrEmpty(t.m_tmpTargetCity)&&(t.EFKKOGLBEDJ?.Count??0)==0;
 // Dismiss(true,false) routes each stack by its own city field. Never use
 // the merged team's assembly city for direct contingents, or clone troops.
 static void DismissMixed(MixedArmy a){
  var t=a.Team;
  var returning=new Dictionary<IntPtr,string>();
  foreach(var group in t.m_dicDeployArmy)foreach(var u in group.Value)if(u.CMHBAAEHCPF>0)
   returning[u.Pointer]=a.Direct.Contains(group.Key)?MixedHome(a,group.Key,u):u.DGPFCIEJEGE;
  var direct=new List<(KABCPBBBEHB Unit,string Before,string Home)>();
  var officers=new List<(COAEICEFHJA Hero,string Home)>();
  foreach(var h in t.m_listHero)if(a.Direct.Contains(h.GNBJMIDPNMF))
   officers.Add((h,a.Home[h.GNBJMIDPNMF]));
  foreach(var group in t.m_dicDeployArmy)if(a.Direct.Contains(group.Key))
   foreach(var u in group.Value)if(u.CMHBAAEHCPF>0)
    direct.Add((u,u.DGPFCIEJEGE,MixedHome(a,group.Key,u)));
  try{
   foreach(var p in direct)if(p.Before!=p.Home)p.Unit.DGPFCIEJEGE=p.Home;
   DismissSupport(t);
  }finally{
   if(LiveTeam(t)&&t.m_id==a.Id&&t.m_belongPower==a.Owner){
    var retained=ArmyUnitIds(t);
    foreach(var p in direct)if(p.Before!=p.Home&&retained.Contains(p.Unit.Pointer)&&p.Unit.DGPFCIEJEGE==p.Home)
     p.Unit.DGPFCIEJEGE=p.Before;
   }else RegisterReturned(a.Owner,returning);
  }
  if(LiveTeam(t)&&t.m_id==a.Id)return;
  int returned=0,officerCount=0;
  foreach(var p in officers)if(p.Hero.AMPFPDCFKML?.GDOGLAMADHM==p.Home)officerCount++;
  foreach(var p in direct)if(p.Unit.DGPFCIEJEGE==p.Home&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(p.Home,out var c)
   &&c.AMPFPDCFKML.PBJLDMLAPFH.Contains(p.Unit))returned++;
  Note($"mixed-direct-home team={a.Id} officers={officerCount}/{officers.Count} units={returned}/{direct.Count}");
  if(returned!=direct.Count||officerCount!=officers.Count)
   Military(a.Owner,"혼성군 귀환 확인 필요",$"직할 장수 {officerCount}/{officers.Count} · 부대 {returned}/{direct.Count}");
 }
 static void CheckMixed(MixedArmy a){
  var t=a.Team;
  if(a.Closing||!CurrentMixed(a))return;
  if(!LiveTeam(t)||t.m_id!=a.Id||!RegularMixed(t)||t.m_belongPower!=a.Owner||ManualNow<a.Created-2){DropMixed(a);return;}
  if(t.m_warInfo!=null){
   if(a.End!=-1){a.RetryAt=0;a.End=-1;QueueWrite(a.Key,-1);}
   return;
  }
  int now=ManualNow;
  if(a.End==0){if(now-a.Created>=5000&&MixedIdle(t))DropMixed(a);return;}
  if(a.End<0){
   // First confirmed non-combat tick. All subsequent combat invalidates the clock.
   a.End=now;QueueWrite(a.Key,now);
   ObserveManualTeam(t);
  }
  int age=now-a.End;
  if(age<3000||now<a.RetryAt)return;
  bool idle=MixedIdle(t);
  if(idle&&age<6000&&t.GetFood()>=5L*Math.Max(1,t.GetOneDayFood())&&t.GetMorale()>=30&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(a.Owner,out var f)){
   var c=JGPEBEJLCDM.OMNPCANJLCK(t.GetPosition());
   if(c?.AMPFPDCFKML?.FCCCAEMCIEL==a.Owner&&DefenseThreat(c,f,AttackTeams().Where(x=>x&&x.m_belongPower!=a.Owner&&InterceptorHasSoldiers(x)).ToList()))return;
  }
  // Only confirmed post-battle mixed survivors can waive the free-slot check.
  // Ownership, siege, live orders, troop identity and duplicate checks still apply.
  bool deadline=age>=6000;
  if(!idle||!MixedRoster(a,true,deadline)){
   if(!deadline)a.RetryAt=Math.Min(a.End+6000,now+100);
   if(deadline){
    // A live target supersedes the watch. A moving animation, a siege or
    // an incomplete city entry can clear on the following map tick.
    bool wait=MixedRoster(a,false)&&t.m_targetWarInfo==null&&string.IsNullOrEmpty(t.m_targetCity)
     &&string.IsNullOrEmpty(t.m_tmpTargetCity)&&!t.m_responseTeam&&!t.m_responseTeamAI&&!t.m_responseToPlayer
     &&a.Home.Values.All(id=>AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(id,out var city)&&city?.AMPFPDCFKML?.FCCCAEMCIEL==a.Owner);
    if(a.RetryAt==0)Note($"mixed-hold team={a.Id} retry={wait} age={age} idle={idle}");
    if(wait)a.RetryAt=now+250;else DropMixed(a);
   }
   return;
  }
  if(!CurrentMixed(a)||!LiveTeam(t)||!MixedIdle(t)||!RegularMixed(t))return;
  // One native dismissal. Never directly change a city roster or split a team.
  string label=JTeam(t);long men=t.GetSoldierNum(false);
  a.Closing=true;
  try{DismissMixed(a);}
  finally{
   a.Closing=false;
   if(!LiveTeam(t)||t.m_id!=a.Id||t.m_belongPower!=a.Owner)DropMixed(a);
   else a.RetryAt=now+500;
  }
  bool released=!LiveTeam(t)||t.m_id!=a.Id;
  Note($"mixed-return team={a.Id} age={age} soldiers={men} released={released}");
  Military(a.Owner,released?"혼성군 해산":"혼성군 해산 보류",label,men);
 }
}
