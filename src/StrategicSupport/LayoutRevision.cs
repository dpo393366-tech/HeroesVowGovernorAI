using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport {
    // Compare actual values. Formatting the entire catalogue and every cell
    // as strings during each synchronous purchase caused short-lived garbage.
    readonly record struct CellState(float X,float Y,float Z,int I,int J,int Kind,bool Flag);
    readonly record struct CatalogState(bool Allowed,int Limit,string Upgrade,int Kind,int Money,int Food,int Commerce,int Agriculture,int Security,int Popular,
      float BlockMoney,float BlockFood,float AdjMoney,float AdjFood,bool StackMoney,bool StackFood,int Tech,int Strategy,int Explore,int Recruit,int Coming,int Scheme,int Population,int Special);
    sealed class DistrictState {
        public IntPtr Pointer;public int Kind;
        public readonly Dictionary<IntPtr,CellState> Cells=new();
        public readonly List<(string Id,string Def)> Buildings=new();
        public bool SameGeometry(DistrictState b){
            if(Pointer!=b.Pointer||Kind!=b.Kind||Cells.Count!=b.Cells.Count)return false;
            foreach(var x in Cells)if(!b.Cells.TryGetValue(x.Key,out var v)||v!=x.Value)return false;
            return true;
        }
    }
    sealed class LayoutRevision {
        public LayoutScratch Scratch;public string Goals,Progress;public int Scale;public bool Relax;
        public Dictionary<string,CatalogState> Catalog=new();
        public Dictionary<string,DistrictState> Districts=new();
        public string Change(LayoutRevision next)=>StructureChange(next)??(Progress!=next.Progress?"construction-or-goal-progress":null);
        public string StructureChange(LayoutRevision next){
            if(next==null)return "missing-state";
            if(Scale!=next.Scale||Relax!=next.Relax||Districts.Count!=next.Districts.Count)return "city-expansion-or-plots";
            bool changed=false;
            foreach(var d in Districts){
                if(!next.Districts.TryGetValue(d.Key,out var cur)||!d.Value.SameGeometry(cur))return "city-expansion-or-plots";
                changed|=!d.Value.Buildings.SequenceEqual(cur.Buildings);
            }
            if(Catalog.Count!=next.Catalog.Count)return "research-or-building-caps";
            foreach(var b in Catalog)if(!next.Catalog.TryGetValue(b.Key,out var value)||value!=b.Value)return "research-or-building-caps";
            return Goals!=next.Goals?"city-goals":changed?"buildings-changed":null;
        }
        public LayoutRevision AfterPurchase(FNAFEMNNBKP block){
            var result=(LayoutRevision)MemberwiseClone();
            result.Districts=new(Districts);
            result.Districts[block.GNBJMIDPNMF]=ReadDistrictState(block,null);
            return result;
        }
    }
    // Comparison storage belongs to one synchronous validation only.
    // No game objects, plan references or cached decisions are retained.
    [ThreadStatic] static LayoutRevision comparisonBuffer;
    sealed class LayoutScratch {
        public readonly Stack<DistrictState> Free=new();
        public readonly List<(int Priority,int Order,LayoutChoice Choice)> Ranked=new();
        public readonly Dictionary<string,int> Barracks=new();
    }
    static DistrictState ReadDistrictState(FNAFEMNNBKP d,List<string> progress,LayoutScratch scratch=null){
        var state=scratch!=null&&scratch.Free.Count>0?scratch.Free.Pop():new DistrictState();
        state.Pointer=d.Pointer;state.Kind=(int)d.DEDODPGACMI;
        void Add(GMLKPHPKKOK q){
            if(q==null||state.Cells.ContainsKey(q.Pointer))return;
            var v=q.EJFKFDKAGAI;
            state.Cells.Add(q.Pointer,new(v.x,v.y,v.z,q.PLFPDKHCMPL,q.AEEKFKFIIMF,(int)q.DEDODPGACMI,q.LJHBEIMGELF));
        }
        if(d.EDGHNCJEOKF!=null)foreach(var row in d.EDGHNCJEOKF)if(row!=null)foreach(var q in row)Add(q);
        var plots=d.APOMOHHDBMM;
        if(plots!=null)foreach(var p in plots){
            var cells=p?.EDGHNCJEOKF;if(cells==null)continue;
            int width=p.INDGOCKMIOA,height=p.IELKFKHMMAH;long area=(long)width*height;
            if(width<=0||height<=0||area>cells.Length)continue;
            for(int i=0;i<area;i++)Add(cells[i]);
        }
        if(d.FHEGCDAKJMK!=null)foreach(var x in d.FHEGCDAKJMK)if(x?.POOICJGIGFM!=null){
            state.Buildings.Add((x.GNBJMIDPNMF.ToString(),x.POOICJGIGFM.GNBJMIDPNMF));
            progress?.Add($"building={x.GNBJMIDPNMF}/{Completed(x)}");
        }
        state.Buildings.Sort((a,b)=>{int k=string.CompareOrdinal(a.Id,b.Id);return k!=0?k:string.CompareOrdinal(a.Def,b.Def);});
        return state;
    }
    static LayoutRevision ReadLayoutRevision(DPEPLODJFLG c,GCABJCKPBLL f)=>FillLayoutRevision(c,f,new LayoutRevision(),true);
    static LayoutRevision FillLayoutRevision(DPEPLODJFLG c,GCABJCKPBLL f,LayoutRevision result,bool includeProgress){
        int scale=(int)c.BBDGOHFAAJH(true);
        result.Scale=scale;result.Relax=relaxBuildingAdjacency?.Value==true;
        var goals=new List<string>();var progress=includeProgress?new List<string>():null;
        if(c.EDENKMNBOCG!=null)foreach(var d in c.EDENKMNBOCG)if(d!=null&&d.MNDPBCDFIEL==IPLHPBPEJGB.Public)
            result.Districts[d.GNBJMIDPNMF]=ReadDistrictState(d,progress,result.Scratch);
        return FinishLayoutRevision(c,f,result,progress,goals);
    }
    static LayoutRevision FinishLayoutRevision(DPEPLODJFLG c,GCABJCKPBLL f,LayoutRevision result,List<string> progress,List<string> goals){
        foreach(var _ in CatalogSlices(c,f,result,progress,goals,false)){}
        return result;
    }
    static IEnumerable<bool> LayoutSnapshotSteps(DPEPLODJFLG c,GCABJCKPBLL f,LayoutRevision result){
        result.Scale=(int)c.BBDGOHFAAJH(true);result.Relax=relaxBuildingAdjacency?.Value==true;
        var progress=new List<string>();var goals=new List<string>();
        var districts=new List<FNAFEMNNBKP>();
        if(c.EDENKMNBOCG!=null)foreach(var d in c.EDENKMNBOCG)if(d!=null&&d.MNDPBCDFIEL==IPLHPBPEJGB.Public)districts.Add(d);
        foreach(var d in districts){
            result.Districts[d.GNBJMIDPNMF]=ReadDistrictState(d,progress,result.Scratch);
            yield return false;
        }
        foreach(var step in CatalogSlices(c,f,result,progress,goals,true))yield return step;
    }
    static IEnumerable<bool> CatalogSlices(DPEPLODJFLG c,GCABJCKPBLL f,LayoutRevision result,List<string> progress,List<string> goals,bool sliced){
        int count=0;
        bool includeProgress=progress!=null;int scale=result.Scale;
        var technology=f.BJAIOOIOMDF;
        if(OOAOLFDEOIM.NFDNLJELMEC!=null)foreach(var kv in OOAOLFDEOIM.NFDNLJELMEC){
            if(sliced&&++count%8==0)yield return false;
            var b=kv.Value;if(b==null||b.ABOLIJHDGIF||b.FNDHJLOHABN==GHDPIEAINGP.Private)continue;
            var limits=b.OMOFNKIGJHG;int limit=limits!=null&&scale>=0&&scale<limits.Length?limits[scale]:-1;
            bool allowed=b.LGLHAIIKHEA(technology);
            if(!includeProgress&&result.Scratch!=null&&allowed&&limit>0&&b.OKEJELMFEKC>0&&string.IsNullOrEmpty(b.MLPFGCCJPMJ)&&b.OFNLBNBKCGD(c,false)){
                int missing=limit-(c.NNJENCFINMD(b.GNBJMIDPNMF,true,true)?.Count??0);
                if(missing>0)result.Scratch.Barracks[b.GNBJMIDPNMF]=missing;
            }
            result.Catalog[b.GNBJMIDPNMF??kv.Key]=new(allowed,limit,b.MLPFGCCJPMJ,(int)b.CCOHAIABLLP,b.GIIPKLLADOL,b.HEMDOBOJALD,b.NEIBKFDGBHP,b.LKAFCIJDKIM,b.AFNPFKDFJGN,b.CPPMGBHOPKJ,
             b.MOLPEOHMOOH,b.MIDGFAILFON,b.LPMNEFJMLDE,b.PMMKDHBCOPO,b.NNHLKBAIGIC,b.FDFMIJBBFHL,b.MILFBNOMBDM,b.LOJDPCMEOKM,b.EMPHMALIFNJ,b.EKGPDGMCDPP,b.FNILJPJCDFK,b.LGOPGCEHEMA,b.LLCGDDNJKBC,(int)b.IODOLFOFCNO);
        }
        if(c.PBEIPCKOKGL!=null)foreach(var g in c.PBEIPCKOKGL){if(g==null)continue;
            var conditions=new List<string>();if(g.EIMKHBHMAAJ!=null)foreach(var q in g.EIMKHBHMAAJ)if(q!=null)conditions.Add($"{q.DEDODPGACMI}/{q.KAHEPPKCPJB}/{q.IBGKPCKJFOG}");
            conditions.Sort(StringComparer.Ordinal);goals.Add($"{g.JEEIEPDMEEH}/{g.DKLNNBIEKJD}/"+string.Join(";",conditions));
            progress?.Add($"goal={g.JEEIEPDMEEH}/{g.AEALBPBCFNL(c)}");
        }
        goals.Sort(StringComparer.Ordinal);progress?.Sort(StringComparer.Ordinal);
        result.Goals=string.Join("|",goals);result.Progress=progress==null?null:string.Join("|",progress);
    }
}
