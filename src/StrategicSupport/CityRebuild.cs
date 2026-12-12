using System;
using System.Collections.Generic;
using System.Linq;

public sealed partial class StrategicSupport {
 static bool RebuildAllowed(DPEPLODJFLG c,GCABJCKPBLL f,HLPPHMOHLGP b){
  if(string.IsNullOrEmpty(b.MLPFGCCJPMJ))return CanBuild(c,f,b,LocalReserve(c));
  if(NativeUpgradePointsBanned(f,b))return false;
  return !b.ABOLIJHDGIF&&b.FNDHJLOHABN!=GHDPIEAINGP.Private&&b.EILLIPCJFLD>=0&&b.DMOLOMJCFJH>=0&&b.GJHNPFMIBAC>=0&&b.NPELFPKLIKE>0&&b.GPLBPOGEPLO>0
   &&(c.NNJENCFINMD(b.MLPFGCCJPMJ,false,true)?.Count??0)>0&&b.LGLHAIIKHEA(f.BJAIOOIOMDF)&&b.OFNLBNBKCGD(c,false)&&!b.GMELNFHINBM(c,false)&&HasMaterials(f,b)
   &&f.MILFBNOMBDM>=b.DMOLOMJCFJH&&(b.GJHNPFMIBAC==0||SpendableStrategy(f)>=b.GJHNPFMIBAC)&&InvestmentPolicy.CanPurchase(f.HEJGKKKAHMB,c.AMPFPDCFKML.HEJGKKKAHMB,b.EILLIPCJFLD,InvestmentReserve(f),LocalReserve(c));
 }
 static long RenewalCash(DPEPLODJFLG c,GCABJCKPBLL f)=>Math.Max(0L,(long)c.AMPFPDCFKML.HEJGKKKAHMB-LocalReserve(c))+Math.Max(0L,(long)f.HEJGKKKAHMB-ResearchFundsReserve(f));
 static bool IncomeHeadroom(DPEPLODJFLG c,FNAFEMNNBKP d,IEnumerable<BKBIKJFPJJC> removed,HLPPHMOHLGP b,bool food,int target,bool replacementReady=true){
  double old=0,total=0;
  foreach(var district in c.EDENKMNBOCG)if(district?.FHEGCDAKJMK!=null)foreach(var x in district.FHEGCDAKJMK)if(x?.POOICJGIGFM!=null)total+=Math.Max(0,food?x.POOICJGIGFM.HEMDOBOJALD:x.POOICJGIGFM.GIIPKLLADOL);
  foreach(var x in removed)old+=Math.Max(0,food?x.POOICJGIGFM.HEMDOBOJALD:x.POOICJGIGFM.GIIPKLLADOL);
  double loss=Math.Max(0,old-(replacementReady?Math.Max(0,food?b.HEMDOBOJALD:b.GIIPKLLADOL):0));if(loss==0)return true;
  double current=food?c.KEPCMCNEJBC(false):c.ILNNDNOPGGK();
  // Use native total income and a conservative proportional multiplier. The
  // post-registration native goal check below is authoritative, not this estimate.
  double estimate=loss*Math.Max(1,Math.Abs(current)/Math.Max(1,total))*2;
  return current-estimate>=Math.Min(current,target);
 }
 sealed class RebuildPlan {internal FNAFEMNNBKP District;internal KCAOHCMKIMB Place;internal HLPPHMOHLGP Building;internal List<BKBIKJFPJJC> Removed;internal Dictionary<IntPtr,int> Occupancy;internal double Loss;internal int Priority;}
 static bool ProductiveRebuild(RebuildPlan p){
  var before=BuildingEffectsPolicy.Evaluate(DistrictEffects(p.District));var after=DistrictEffects(p.District,p.Removed);
  after.Add(BuildingProfile(p.Building,p.District.GNBJMIDPNMF,PlotCells(p.Place)));
  return MaintenancePolicy.WorthMoving(before.Value,BuildingEffectsPolicy.Evaluate(after).Value,p.Building.EILLIPCJFLD);
 }

 static bool RebuildParcelCurrent(RebuildPlan p){foreach(var q in PlotCells(p.Place))if(q==null||!p.Occupancy.TryGetValue(q.Pointer,out int id)||q.OMILGEBJBJK!=id)return false;return true;}
 static bool RebuildGroupSafe(DPEPLODJFLG c,FNAFEMNNBKP d,List<BKBIKJFPJJC> removed,HLPPHMOHLGP b){
  if(removed.Count==0||removed.Count>4)return false;
  if(!string.IsNullOrEmpty(b.MLPFGCCJPMJ)&&!removed.Any(x=>x.POOICJGIGFM.GNBJMIDPNMF==b.MLPFGCCJPMJ))return false;
  foreach(var x in removed)if(!RenewalProtected(c,d,x,b))return false;
  if(!CivicReplacement(c,removed,b))return false;
  int remaining=0;foreach(var district in c.EDENKMNBOCG)if(district?.FHEGCDAKJMK!=null)foreach(var x in district.FHEGCDAKJMK)
   if(x?.POOICJGIGFM!=null&&EconomicKind(x.POOICJGIGFM)!=0&&!removed.Any(v=>v.Pointer==x.Pointer))remaining++;
  if(remaining==0&&EconomicKind(b)==0)return false;
  return ReplacementGoalsSafe(c,d,removed,b);
 }
 // Same-size renewal and joined-parcel rebuilding must use the SAME native
 // completed-goal rules, including zero output while replacement is building.
 static bool ReplacementGoalsSafe(DPEPLODJFLG c,FNAFEMNNBKP d,List<BKBIKJFPJJC> removed,HLPPHMOHLGP b){
  if(c.PBEIPCKOKGL!=null)foreach(var goal in c.PBEIPCKOKGL){if(goal?.EIMKHBHMAAJ==null)continue;bool preserveNow=goal.AEALBPBCFNL(c);foreach(var q in goal.EIMKHBHMAAJ){if(q==null)continue;
   double loss=0,current=0;bool aggregate=true;
   switch(q.DEDODPGACMI){
    case NBEOAEMKHIF.CityCommerce:loss=removed.Sum(v=>v.POOICJGIGFM.NEIBKFDGBHP)-(preserveNow?0:b.NEIBKFDGBHP);current=c.IDELHPCACNK();break;
    case NBEOAEMKHIF.CityAgriculture:loss=removed.Sum(v=>v.POOICJGIGFM.LKAFCIJDKIM)-(preserveNow?0:b.LKAFCIJDKIM);current=c.AGEOGJAODDA();break;
    case NBEOAEMKHIF.TwoBlockCommerce:loss=removed.Sum(v=>v.POOICJGIGFM.NEIBKFDGBHP)-(preserveNow?0:b.NEIBKFDGBHP);current=d.FIOEKALDGAE();break;
    case NBEOAEMKHIF.TwoBlockAgriculture:loss=removed.Sum(v=>v.POOICJGIGFM.LKAFCIJDKIM)-(preserveNow?0:b.LKAFCIJDKIM);current=d.ONOELHPCIHK();break;
    default:aggregate=false;break;
   }
   if(aggregate&&loss>0&&current-loss<Math.Min(current,q.IBGKPCKJFOG))return false;
   if(q.DEDODPGACMI==NBEOAEMKHIF.CityMoneyIncome&&!IncomeHeadroom(c,d,removed,b,false,q.IBGKPCKJFOG,!preserveNow))return false;
   if(q.DEDODPGACMI==NBEOAEMKHIF.CityFoodIncome&&!IncomeHeadroom(c,d,removed,b,true,q.IBGKPCKJFOG,!preserveNow))return false;
   if(preserveNow&&!string.IsNullOrEmpty(q.KAHEPPKCPJB)&&(q.DEDODPGACMI==NBEOAEMKHIF.BuildingNum||q.DEDODPGACMI==NBEOAEMKHIF.BuildingMax)){
    var counted=c.NNJENCFINMD(q.KAHEPPKCPJB,false,true);int lossCount=0;
    if(counted!=null)foreach(var existing in counted)if(removed.Any(x=>x.Pointer==existing.Pointer))lossCount++;
    int required=q.IBGKPCKJFOG;
    if(q.DEDODPGACMI==NBEOAEMKHIF.BuildingMax){int scale=(int)c.BBDGOHFAAJH(true);if(!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(q.KAHEPPKCPJB,out var def)||def.OMOFNKIGJHG==null||scale<0||scale>=def.OMOFNKIGJHG.Length)return false;required=def.OMOFNKIGJHG[scale];}
    // A newly registered replacement is still under construction and is not
    // allowed to stand in for a completed native goal's existing building.
    if((counted?.Count??0)-lossCount<required)return false;
   }
   if(!string.IsNullOrEmpty(q.KAHEPPKCPJB)&&removed.Any(v=>v.POOICJGIGFM.GNBJMIDPNMF==q.KAHEPPKCPJB)){
    int before=c.NNJENCFINMD(q.KAHEPPKCPJB,false,true)?.Count??0,after=before-removed.Count(v=>v.POOICJGIGFM.GNBJMIDPNMF==q.KAHEPPKCPJB)+(b.GNBJMIDPNMF==q.KAHEPPKCPJB?1:0),needed=q.IBGKPCKJFOG;
    if(q.DEDODPGACMI==NBEOAEMKHIF.BuildingMax){var def=removed.First(v=>v.POOICJGIGFM.GNBJMIDPNMF==q.KAHEPPKCPJB).POOICJGIGFM;int scale=(int)c.BBDGOHFAAJH(true);if(def.OMOFNKIGJHG==null||scale<0||scale>=def.OMOFNKIGJHG.Length)return false;needed=def.OMOFNKIGJHG[scale];}
    if(after<Math.Min(before,needed))return false;
   }
  }}return true;
 }
 // Ask the native layout generator on a detached copy. No live tile is made
 // vacant just to search; copied tiles have no scene controllers or UI handles.
 static IEnumerable<RebuildPlan> RebuildPlans(DPEPLODJFLG c,FNAFEMNNBKP d,HLPPHMOHLGP b,bool emptyOnly=false){
  if(d.EDGHNCJEOKF==null||d.EDGHNCJEOKF.Count==0)yield break;
  if(d.CGNMGLNJLLF){
   // BLGPFKKEFOP returns immediately for wall districts. Their 1x1 sites
   // are independent sockets, not adjacent rectangles in the ground grid.
   if(!emptyOnly||!DefensiveBuilding(b)||b.NPELFPKLIKE!=1||b.GPLBPOGEPLO!=1)yield break;
   foreach(var row in d.EDGHNCJEOKF){if(row==null)continue;foreach(var q in row){
    yield return null;
    if(q==null||(int)q.DEDODPGACMI!=1||q.OMILGEBJBJK!=-9999||q.CKACGEEMJAH?.Pointer!=d.Pointer)continue;
    int direction=WallSocketDirection(q.PIKAHOMBDJG);if(direction<0)continue;
    var place=new KCAOHCMKIMB{CKACGEEMJAH=d,INDGOCKMIOA=1,IELKFKHMMAH=1,KCIFHKMONIB=q.LJHBEIMGELF,
     EJHDGPAHNPB=(GLILHGHKEDA)direction,EDGHNCJEOKF=ParcelStorage(new[]{q})};
    if(!place.CDCOIGLLMGL(b))continue;
    yield return new(){District=d,Place=place,Building=b,Removed=new(),Occupancy=new(){{q.Pointer,-9999}}};
   }}yield break;
  }
  var owners=new Dictionary<IntPtr,BKBIKJFPJJC>();var allowed=new HashSet<IntPtr>();
  foreach(var x in d.FHEGCDAKJMK){if(x==null)continue;bool safe=!emptyOnly&&RenewalProtected(c,d,x,b);var cells=x.FBLLGNLGAND();if(cells==null)continue;foreach(var q in cells)if(q!=null){owners[q.Pointer]=x;if(safe&&!emptyOnly)allowed.Add(q.Pointer);}}
  if(emptyOnly)foreach(var row in d.EDGHNCJEOKF)if(row!=null)foreach(var q in row)if(q!=null&&q.OMILGEBJBJK==-9999)allowed.Add(q.Pointer);
  if(allowed.Count==0)yield break;
  var copy=new FNAFEMNNBKP{GNBJMIDPNMF=d.GNBJMIDPNMF,JAPMDGNEFOE=d.JAPMDGNEFOE,MNDPBCDFIEL=d.MNDPBCDFIEL,
   CGNMGLNJLLF=d.CGNMGLNJLLF,EJFKFDKAGAI=d.EJFKFDKAGAI,IOHPHCBJBDM=d.IOHPHCBJBDM,NEGGIIOKJCE=d.NEGGIIOKJCE,JCFOLLDODEG=d.JCFOLLDODEG,
   FHEGCDAKJMK=new(),APOMOHHDBMM=new(),EDGHNCJEOKF=new()};
  var originals=new Dictionary<IntPtr,GMLKPHPKKOK>();int cellCount=0;
  foreach(var row in d.EDGHNCJEOKF){if(row==null)yield break;var cloned=new Il2CppSystem.Collections.Generic.List<GMLKPHPKKOK>();
   foreach(var q in row){if(q==null||++cellCount>4096)yield break;
    var n=new GMLKPHPKKOK{EJFKFDKAGAI=q.EJFKFDKAGAI,CKACGEEMJAH=copy,DEDODPGACMI=q.DEDODPGACMI,LJHBEIMGELF=q.LJHBEIMGELF,
     PLFPDKHCMPL=q.PLFPDKHCMPL,AEEKFKFIIMF=q.AEEKFKFIIMF,OMILGEBJBJK=allowed.Contains(q.Pointer)?-9999:q.OMILGEBJBJK,
     PIKAHOMBDJG=q.PIKAHOMBDJG,CGFFMJCGHHA=q.CGFFMJCGHHA,OFIFKMFNFCD=q.OFIFKMFNFCD};
    cloned.Add(n);originals[n.Pointer]=q;
   }copy.EDGHNCJEOKF.Add(cloned);
  }
  // BBJB is the actual native parcel generator. BCJ only refreshes existing
  // building/scene effects and cannot generate an empty copy's parcels.
  // Restrict each probe to the requested rectangle: native greedy 2x2 packing
  // must not swallow every legal 2x1 site needed by a relief building.
  foreach(var shape in new[]{(b.NPELFPKLIKE,b.GPLBPOGEPLO),(b.GPLBPOGEPLO,b.NPELFPKLIKE)}.Distinct()){
   int width=shape.Item1,height=shape.Item2;if(width<=0||height<=0)continue;
   for(int y=0;y+height<=copy.EDGHNCJEOKF.Count;y++)for(int x=0;x+width<=copy.EDGHNCJEOKF[y].Count;x++){
    yield return null;bool usable=true;var mask=new HashSet<IntPtr>();
    for(int yy=y;yy<y+height;yy++){if(copy.EDGHNCJEOKF[yy].Count<x+width){usable=false;break;}for(int xx=x;xx<x+width;xx++){
     var cell=copy.EDGHNCJEOKF[yy][xx];var orig=originals[cell.Pointer];
     if(orig.OMILGEBJBJK!=-9999&&!allowed.Contains(orig.Pointer)){usable=false;break;}mask.Add(cell.Pointer);
    }}if(!usable)continue;
    foreach(var row in copy.EDGHNCJEOKF)foreach(var cell in row)cell.OMILGEBJBJK=mask.Contains(cell.Pointer)?-9999:0;
    copy.BLGPFKKEFOP(false);
  foreach(var p in copy.APOMOHHDBMM){if(p==null||!p.CDCOIGLLMGL(b)||p.EDGHNCJEOKF==null)continue;
   var tiles=new List<GMLKPHPKKOK>();var victims=new List<BKBIKJFPJJC>();bool valid=true;
   foreach(var q in PlotCells(p)){if(q==null||!originals.TryGetValue(q.Pointer,out var orig)){valid=false;break;}tiles.Add(orig);
    if(owners.TryGetValue(orig.Pointer,out var owner)){if(!allowed.Contains(orig.Pointer)){valid=false;break;}if(!victims.Any(v=>v.Pointer==owner.Pointer))victims.Add(owner);}
    else if(orig.OMILGEBJBJK!=-9999){valid=false;break;}
   }
   if(!valid||(emptyOnly?victims.Count!=0:!RebuildGroupSafe(c,d,victims,b)))continue;
   var place=new KCAOHCMKIMB{CKACGEEMJAH=d,INDGOCKMIOA=p.INDGOCKMIOA,IELKFKHMMAH=p.IELKFKHMMAH,KCIFHKMONIB=p.KCIFHKMONIB,EJHDGPAHNPB=p.EJHDGPAHNPB,EDGHNCJEOKF=ParcelStorage(tiles)};
   yield return new(){District=d,Place=place,Building=b,Removed=victims,Occupancy=tiles.ToDictionary(q=>q.Pointer,q=>q.OMILGEBJBJK),Loss=victims.Sum(v=>LocationValue(d,v.POOICJGIGFM,v))};
  }}}
 }
 // Wall map socket sides: east/south/west/north. Native building rotations
 // are Up/Down/Left/Right, so the two encodings must not be cast directly.
 static int WallSocketDirection(int side)=>side switch{1=>3,2=>1,3=>2,4=>0,_=>-1};
 static IEnumerable<bool> RebuildSteps(DPEPLODJFLG c,GCABJCKPBLL f,GoalPlan goals){
  string governor=c.AMPFPDCFKML.LDLIJCDHLGO;var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  int capacityDeficit=CapacityShortfall(c);RebuildPlan best=null;var reasons=new List<string>();
   var barracksMissing=BarracksMissing(c,f);
   var actualTargets=ReadGoals(c).Buildings;var targets=new Dictionary<string,int>();var priorities=new Dictionary<string,int>();var civic=ReadCivicFlow(c);
   // Locked goals cannot block compensating services, capacity or unlocked replacements.
   foreach(var kv in OOAOLFDEOIM.NFDNLJELMEC){var def=kv.Value;if(def==null||!def.LGLHAIIKHEA(f.BJAIOOIOMDF))continue;
    int priority=actualTargets.ContainsKey(kv.Key)?10:(civic.Popular<=0&&def.CPPMGBHOPKJ>0||civic.Security<=0&&def.AFNPFKDFJGN>0)?9:barracksMissing.ContainsKey(kv.Key)?8:EconomicKind(def)>0?1:0;
    if(priority>0){targets[kv.Key]=1;priorities[kv.Key]=priority;}
   }
  foreach(var goal in targets){
   if(!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(goal.Key,out var b)||b==null)continue;
   if(!DayReady("rebuild-rejected:"+c.GNBJMIDPNMF+":"+b.GNBJMIDPNMF,3)){reasons.Add(goal.Key+":native-goal-retry");continue;}
   if(!RebuildAllowed(c,f,b)){reasons.Add(goal.Key+":"+(BuildBlock(c,f,b,LocalReserve(c))??"upgrade-prerequisite"));continue;}
   if(RenewalCash(c,f)<b.EILLIPCJFLD+30000L){reasons.Add(goal.Key+":cash-runway");continue;}
   foreach(var d in DistrictSnapshot(c)){
    yield return false;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor))yield break;
    if(d?.MNDPBCDFIEL!=IPLHPBPEJGB.Public)continue;
    using(var plans=RebuildPlans(c,d,b).GetEnumerator())while(true){
     bool more;try{more=plans.MoveNext();}catch(Exception e){reasons.Add(goal.Key+":layout-error-"+e.GetType().Name);Error(e);break;}if(!more)break;
     var p=plans.Current;if(p!=null){p.Priority=priorities[goal.Key];if(p.Priority==1&&!ProductiveRebuild(p))p=null;}
     if(p!=null&&(best==null||p.Priority>best.Priority||p.Priority==best.Priority&&p.Loss<best.Loss))best=p;
     yield return false;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor))yield break;
    }
   }reasons.Add(goal.Key+":no-legal-safe-parcel");
  }
  if(best==null){InvestmentAudit(c,"renewal-blocked details=["+string.Join(";",reasons)+"]");yield break;}
  if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor)||(best.Priority==10&&!ReadGoals(c).Buildings.ContainsKey(best.Building.GNBJMIDPNMF))
   ||!RebuildAllowed(c,f,best.Building)||(best.Priority==1&&!ProductiveRebuild(best))||!RebuildGroupSafe(c,best.District,best.Removed,best.Building)
   ||best.Removed.Any(x=>!Present(best.District,x))||!RebuildParcelCurrent(best)||!AIGate("renewal-commit:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,1))yield break;
  bool changed=false,goalRejected=false;var oldIds=new HashSet<IntPtr>();foreach(var x in best.District.FHEGCDAKJMK)if(x!=null)oldIds.Add(x.Pointer);
  var completedGoals=new List<AKDIJHLFNGB>();if(c.PBEIPCKOKGL!=null)foreach(var g in c.PBEIPCKOKGL)if(g!=null&&g.AEALBPBCFNL(c))completedGoals.Add(g);
  List<BKBIKJFPJJC> CreatedRows(){var rows=new List<BKBIKJFPJJC>();foreach(var x in best.District.FHEGCDAKJMK)if(x!=null&&!oldIds.Contains(x.Pointer))rows.Add(x);return rows;}
  bool Created()=>CreatedRows().Any(x=>x.POOICJGIGFM?.GNBJMIDPNMF==best.Building.GNBJMIDPNMF);
  void Replace(){
   try{
    foreach(var x in best.Removed){best.District.HPGIBKCLPBH(x);if(AKPDLMELHJO.OMIILBPGIPB!=null&&AKPDLMELHJO.OMIILBPGIPB.TryGetValue(x.GNBJMIDPNMF,out var ctrl)&&ctrl)ctrl.RemoveBuilding(false);}
    if(!best.Place.CDCOIGLLMGL(best.Building))throw new InvalidOperationException("Rebuild parcel changed");
    best.District.LLBMGBBFGBK(best.Building,best.Place);changed=Created();
    if(!changed)throw new InvalidOperationException("Rebuild was not registered");
    if(completedGoals!=null&&completedGoals.Any(g=>!g.AEALBPBCFNL(c))){goalRejected=true;throw new InvalidOperationException("Rebuild invalidated a completed goal");}
   }catch{
    // A native renderer can throw after successful registration. Keep a valid
    // committed building and its payment. Otherwise restore saved originals.
    changed=Created();
    if(changed&&(completedGoals==null||completedGoals.All(g=>g.AEALBPBCFNL(c))))return;
    foreach(var x in CreatedRows()){
     best.District.HPGIBKCLPBH(x);if(AKPDLMELHJO.OMIILBPGIPB!=null&&AKPDLMELHJO.OMIILBPGIPB.TryGetValue(x.GNBJMIDPNMF,out var ctrl)&&ctrl)ctrl.RemoveBuilding(false);
    }
    foreach(var x in best.Removed)if(!Present(best.District,x)){best.District.FCHFMLKOBJB(x,false);if(FDJBDOAONLG.LFKFFHMDMCI?.Pointer==c.Pointer)Ci_BuildingCtrl.GetOne(x);}
    best.District.ILHJJHJILDA();best.District.BLGPFKKEFOP(false);changed=false;
    if(goalRejected){
     if(completedGoals.Any(g=>!g.AEALBPBCFNL(c)))throw new InvalidOperationException("Rebuild rollback did not restore completed goals");
     DayReady("rebuild-rejected:"+c.GNBJMIDPNMF+":"+best.Building.GNBJMIDPNMF,0,true);
     Note($"renewal-rollback city={c.GNBJMIDPNMF} target={best.Building.GNBJMIDPNMF} reason=completed-goal-during-construction originalsRestored=true fundsRefunded=true retryDays=3");return;
    }throw;
   }
  }
  bool done=SpendBuilding(c,f,best.Building,Replace,()=>changed);
  if(done){nativeZones.Remove(best.District.Pointer);BookChange($"renewal-rebuild city={c.GNBJMIDPNMF} removed=[{string.Join(",",best.Removed.Select(x=>x.POOICJGIGFM.GNBJMIDPNMF))}] target={best.Building.GNBJMIDPNMF} nativeConstruction=true",c);yield return true;}
 }
}
