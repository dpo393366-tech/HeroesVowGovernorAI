using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport {
 [ThreadStatic] static bool checkingGoalSite;
 static readonly Dictionary<IntPtr,Dictionary<IntPtr,string>> nativeGoalSites=new();
 // Rebuild this agenda from actual goals on every decision/load. The research
 // selector consumes those same goals; a locked goal must retain a legal site.
 static Dictionary<IntPtr,string> FutureGoalSites(DPEPLODJFLG c,GCABJCKPBLL f,GoalPlan goals,bool lockedOnly=false){
  var reserved=new Dictionary<IntPtr,string>();var barracks=BarracksMissing(c,f);
  var targets=goals.Buildings.Count>0?goals.Buildings:barracks;
  if(targets.Count==0)return reserved;
  foreach(var goal in targets.OrderBy(x=>x.Key,StringComparer.Ordinal)){
   if(!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(goal.Key,out var def)||def==null||def.ABOLIJHDGIF||def.FNDHJLOHABN==GHDPIEAINGP.Private)continue;
   if(!def.LGLHAIIKHEA(f.BJAIOOIOMDF))continue;
   int missing=goal.Value;
   foreach(var d in c.EDENKMNBOCG){if(d?.MNDPBCDFIEL!=IPLHPBPEJGB.Public||d.APOMOHHDBMM==null)continue;
    foreach(var p in d.APOMOHHDBMM){if(missing<=0)break;if(p?.EDGHNCJEOKF==null||p.EDGHNCJEOKF.Length==0||!p.CDCOIGLLMGL(def)||!CurrentPlot(c,d,p,Footprint(p)))continue;
     bool overlap=false;foreach(var cell in PlotCells(p))if(cell==null||reserved.ContainsKey(cell.Pointer)){overlap=true;break;}if(overlap)continue;
     foreach(var cell in PlotCells(p))reserved[cell.Pointer]=goal.Key;missing--;
    }
   }
  }return reserved;
 }
 static bool ConsumesFutureSite(KCAOHCMKIMB p,HLPPHMOHLGP b,Dictionary<IntPtr,string> sites){if(p?.EDGHNCJEOKF!=null)foreach(var cell in PlotCells(p))if(cell!=null&&sites.TryGetValue(cell.Pointer,out var goal)&&goal!=b.GNBJMIDPNMF)return true;return false;}
 static void ProtectNativeGoalSite(KCAOHCMKIMB p,HLPPHMOHLGP b,ref bool valid){
  if(!valid||checkingGoalSite||p?.CKACGEEMJAH?.JAPMDGNEFOE==null)return;var c=p.CKACGEEMJAH.JAPMDGNEFOE;if(!Eligible(c,out var f))return;
  var cached=NativePlanState(c,f);var flow=cached.Flow;if(flow.Popular<=0&&b.CPPMGBHOPKJ>0||flow.Security<=0&&b.AFNPFKDFJGN>0)return;
  checkingGoalSite=true;try{if(!nativeGoalSites.TryGetValue(c.Pointer,out var sites))nativeGoalSites[c.Pointer]=sites=FutureGoalSites(c,f,cached.Goals);valid=!ConsumesFutureSite(p,b,sites);}finally{checkingGoalSite=false;}
 }
 static void AuditDevelopmentAgenda(DPEPLODJFLG c,GCABJCKPBLL f){
  if(!Gate("agenda:"+c.GNBJMIDPNMF,30))return;var goals=ReadGoals(c);var stages=new List<string>();
  foreach(var goal in goals.Buildings){if(!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(goal.Key,out var b))continue;
   string stage=!b.LGLHAIIKHEA(f.BJAIOOIOMDF)?"research":!HasMaterials(f,b)?"materials":!CanBuild(c,f,b,LocalReserve(c))?"prerequisite-or-budget":"build-or-rebuild";stages.Add(goal.Key+":"+stage+":"+goal.Value);
  }
  int pending=0,complete=0;if(c.PBEIPCKOKGL!=null)foreach(var goal in c.PBEIPCKOKGL)if(goal!=null&&!goal.JEEIEPDMEEH){if(goal.AEALBPBCFNL(c))complete++;else pending++;}
  Note($"development-agenda city={c.GNBJMIDPNMF} completed={complete} unfinished={pending} stages=[{string.Join(",",stages)}] treasuryFloor={SharedReserve(f)}");
 }
}
