using System;
using System.Collections.Generic;
using System.Linq;

public sealed partial class TreasuryAwards
{
 // Compatibility API for callers without a main-thread scheduler.
 public static string RunAutomatic(GCABJCKPBLL power){
  string result="skipped:not-ready";
  foreach(var phase in RunAutomaticSteps(power))if(phase.StartsWith("result:"))result=phase.Substring(7);
  return result;
 }
 static string AutomaticBlock(GCABJCKPBLL power){
  var player=FDJBDOAONLG.MLPIBOOODNN;
  if(busy||player?.AMPFPDCFKML==null||power==null||power.GOFNAOOIJBI!=player.AMPFPDCFKML.FCCCAEMCIEL)return "skipped:busy-or-owner";
  if(UI_RewardUI.m_UI&&UI_RewardUI.m_UI.gameObject.activeInHierarchy)return "skipped:manual-reward-screen";
  if(UI_RewardUI.m_isDragging)return "skipped:dragging";
  if(RecipientPercent==null||EONGLFEHIGF.EANNGHPLPOJ==null||power.BMFNBENJNCO==null)return "skipped:not-ready";
  return null;
 }
 // Each MoveNext owns the lock only while executing. Pausing the game or
 // opening the manual reward screen never leaves the manual button locked.
 public static IEnumerable<string> RunAutomaticSteps(GCABJCKPBLL power)=>RunScopedAutomaticSteps(power,null);
 public static string RunScopedAutomatic(GCABJCKPBLL power,Func<COAEICEFHJA,bool> eligible){
  string result="skipped:not-ready";foreach(var phase in RunScopedAutomaticSteps(power,eligible))if(phase.StartsWith("result:"))result=phase.Substring(7);return result;
 }
 public static IEnumerable<string> RunScopedAutomaticSteps(GCABJCKPBLL power,Func<COAEICEFHJA,bool> eligible){
  string blocked=AutomaticBlock(power);if(blocked!=null){yield return "result:"+blocked;yield break;}
  var player=FDJBDOAONLG.MLPIBOOODNN;var playerPointer=player.Pointer;int percent=RecipientPercent.Value;
  bool Valid()=>AutomaticBlock(power)==null&&FDJBDOAONLG.MLPIBOOODNN?.Pointer==playerPointer&&RecipientPercent.Value==percent;
  using(var it=AllocateAutomaticSteps(power,player,percent,eligible).GetEnumerator())while(true){
   if(!Valid()){yield return "result:interrupted:owner-option-or-manual-ui";yield break;}
   bool more=false;string error=null;
   busy=true;try{more=it.MoveNext();}catch(Exception e){plugin.Log.LogError("Automatic treasury allocation stopped: "+e);error=e.GetType().Name;}finally{busy=false;}
   if(error!=null){yield return "result:failed:"+error;yield break;}
   if(!more)yield break;yield return it.Current;
  }
 }
 static IEnumerable<string> AllocateAutomaticSteps(GCABJCKPBLL power,COAEICEFHJA player,int percent,Func<COAEICEFHJA,bool> eligible){
  var candidates=new Dictionary<string,COAEICEFHJA>(StringComparer.Ordinal);
  IEnumerable<string> Include(Il2CppSystem.Collections.Generic.List<COAEICEFHJA> list){
   if(list==null)yield break;
   foreach(var h in list.ToArray()){
    yield return "treasury-roster";
    if(h!=null&&h.Pointer!=player.Pointer&&h.AMPFPDCFKML?.FCCCAEMCIEL==power.GOFNAOOIJBI&&!string.IsNullOrEmpty(h.GNBJMIDPNMF)&&(eligible==null||eligible(h)))candidates.TryAdd(h.GNBJMIDPNMF,h);
   }
  }
  foreach(var phase in Include(UI_HeroListInfoUI.JMJLHEIKDOE))yield return phase;
  foreach(var phase in Include(UI_RewardUI.KMPECJMDLEB))yield return phase;
  var cities=power.LHGKFIOICMM();
  if(cities!=null)foreach(var city in cities.ToArray())if(city!=null){
   yield return "treasury-city";
   foreach(var phase in Include(city.OHMPACBIHCJ(0,true,true,false,false,false,false)))yield return phase;
  }
  var ranked=new List<(string Id,COAEICEFHJA Hero,long Score)>();
  foreach(var pair in candidates){yield return "treasury-score";ranked.Add((pair.Key,pair.Value,Score(pair.Value)));}
  var heroes=ranked.OrderByDescending(x=>x.Score).ThenBy(x=>x.Id,StringComparer.Ordinal).Take(AwardRules.RecipientCount(candidates.Count,percent)).Select(x=>x.Hero).Where(h=>!h.NJGELJHBCOF).ToArray();
  var sources=new Dictionary<IntPtr,Il2CppSystem.Collections.Generic.List<BLMMJJOKCIG>>();var stock=new List<Item>();
  foreach(var list in new[]{power.NIJKHODDONC,power.IEIDLMDKKDB,power.DMELBKPPPME,power.EGBIOLGCLOK,power.NKENLNNLNEN,power.AFDLNNJIONG,power.BCKBIDGPHGN,power.GCFDEFPNJLN,power.MGIKAKBHDMH,power.MMAJGHAFJCK,power.CHBKEKCCGGF}){
   if(list==null)continue;foreach(var row in list.ToArray()){
    yield return "treasury-price";
    if(row!=null&&sources.TryAdd(row.Pointer,list)&&list.Contains(row)){
     var single=new Il2CppSystem.Collections.Generic.List<BLMMJJOKCIG>();single.Add(row);stock.AddRange(Stock(single));
    }
   }
  }
  stock=stock.OrderByDescending(x=>x.Price).ThenByDescending(x=>x.Grade).ThenBy(x=>x.Id,StringComparer.Ordinal).ToList();
  if(stock.Count==0||heroes.Length==0){yield return $"result:percent={percent} recipients={heroes.Length} granted=0 empty=true";yield break;}
  var flags=EONGLFEHIGF.EANNGHPLPOJ;string prefix="local.heroesvow.treasuryawards/v1/"+power.GOFNAOOIJBI+"/";
  int Read(string key)=>flags.TryGetValue(prefix+key,out int v)?v:0;
  void Write(string key,int value)=>flags[prefix+key]=value;
  int cycle=Math.Max(1,Read("cycle"));var instant=new HashSet<string>();
  bool CycleValid()=>Math.Max(1,Read("cycle"))==cycle;
  IEnumerable<string> GiveOne(COAEICEFHJA hero,int pass,Action<bool> done){
   string id=hero.GNBJMIDPNMF;
   // Drop irrelevant growth categories using managed metadata before any
   // per-item native work; generic gifts otherwise cause N*M failed probes.
   int force=hero.EIPKAPIIAPA(),wise=hero.HHGJLBJJKJD();
   var choices=pass==0?stock.Where(item=>AwardRules.PreferredGrowth(item.GrowthRole,force,wise)).ToArray():stock.ToArray();
   foreach(var item in choices){
    yield return "treasury-match";
    if(!CycleValid()||hero.AMPFPDCFKML?.FCCCAEMCIEL!=power.GOFNAOOIJBI||hero.NJGELJHBCOF||(eligible!=null&&!eligible(hero)))yield break;
    // All mutable constraints are read after the yield, in the same step as
    // the debit/queue transaction. Manual actions cannot invalidate a saved
    // queue count, stock count or immediate-grant permission between them.
    power.BMFNBENJNCO.TryGetValue(id,out var queue);
    bool same=Read("epoch/"+id)==cycle;int count=same?Read("count/"+id):0,bits=same?Read("slots/"+id):0,occupied=bits;
    if(count>=20)yield break;
    if(queue!=null)foreach(var row in queue)if(row!=null)occupied|=EquipmentSlotBit(row.GNBJMIDPNMF);
    bool immediate=!hero.MNGCFDBKBBH&&!instant.Contains(id);
    if(!immediate&&(queue?.Count??0)>=3)yield break;
    if(pass==0&&!AwardRules.PreferredGrowth(item.GrowthRole,hero.EIPKAPIIAPA(),hero.HHGJLBJJKJD()))continue;
    var source=sources[item.Row.Pointer];if(!source.Contains(item.Row)||item.Row.CCEPLGKOGKF<=0){stock.Remove(item);continue;}
    if((occupied&item.SlotBit)!=0||!Improves(hero,item))continue;
     BLMMJJOKCIG queued=immediate?null:BLMMJJOKCIG.ALDDOHJIKJL(item.Id,1,false,false,0f);
     if(!immediate&&queued==null)continue;
     int before=item.Row.CCEPLGKOGKF;
     if(!immediate){
      if(queue==null){queue=new();power.BMFNBENJNCO[id]=queue;}
      queue.Add(queued);
      try{item.Row.CCEPLGKOGKF=before-1;}catch{queue.Remove(queued);queued.Recycle();throw;}
     }else item.Row.CCEPLGKOGKF=before-1;
     Write("slots/"+id,bits|item.SlotBit);Write("epoch/"+id,cycle);Write("count/"+id,count+1);
     if(item.Row.CCEPLGKOGKF==0){source.Remove(item.Row);stock.Remove(item);item.Row.Recycle();}
     if(immediate){instant.Add(id);hero.MIJIGPGEHJM(item.Id);}
    done(true);yield break;
   }
  }
  int granted=0;bool complete=false;
  int round=Read("rr-epoch")==cycle?Math.Max(1,Read("rr-round")):1;
  Write("rr-epoch",cycle);Write("rr-round",round);
  bool Done(COAEICEFHJA h)=>Read("seen/"+h.GNBJMIDPNMF)==cycle;
  for(int sweep=0;sweep<21&&stock.Count>0&&granted<32;sweep++){
   for(int pass=0;pass<2;pass++)foreach(var hero in heroes){
    yield return "treasury-turn";if(!CycleValid())yield break;
    string id=hero.GNBJMIDPNMF;
    if(Done(hero)||(Read("rr-epoch/"+id)==cycle&&Read("rr-turn/"+id)==round))continue;
    if(stock.Count==0||granted>=32)break;
    int before=Read("epoch/"+id)==cycle?Read("count/"+id):0;bool accepted=false;
    try{foreach(var phase in GiveOne(hero,pass,value=>accepted=value))yield return phase;}
    finally{
     if(accepted||(Read("epoch/"+id)==cycle&&Read("count/"+id)>before)){Write("rr-epoch/"+id,cycle);Write("rr-turn/"+id,round);}
    }
    if(accepted)granted++;else if(pass==1)Write("seen/"+id,cycle);
   }
   if(granted>=32||stock.Count==0)break;
   if(heroes.All(Done)){complete=true;if(cycle<int.MaxValue)Write("cycle",cycle+1);break;}
   if(round==int.MaxValue)break;round++;Write("rr-round",round);
  }
  yield return $"result:faction={power.GOFNAOOIJBI} percent={percent} recipients={heroes.Length} granted={granted} roundRobin=true continuation={!complete} nativeMonthlyQueue=true sliced=true";
 }
}
