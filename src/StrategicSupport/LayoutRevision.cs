using System;
using System.Collections.Generic;
using System.Linq;

public sealed partial class StrategicSupport
{
    sealed class LayoutRevision
    {
        public string Goals,Buildings,Progress;public List<string> Geometry,Catalog;
        public Dictionary<string,string> Districts=new();
        public string Change(LayoutRevision next)=>StructureChange(next)??(Progress!=next.Progress?"construction-or-goal-progress":null);
        public string StructureChange(LayoutRevision next)=>next==null?"missing-state":!Geometry.SequenceEqual(next.Geometry)?"city-expansion-or-plots":
            !Catalog.SequenceEqual(next.Catalog)?"research-or-building-caps":Goals!=next.Goals?"city-goals":Buildings!=next.Buildings?"buildings-changed":null;
    }
    static LayoutRevision ReadLayoutRevision(DPEPLODJFLG c,GCABJCKPBLL f)=>CaptureLayoutInputs(c,f,null);
    static LayoutRevision CaptureLayoutInputs(DPEPLODJFLG c,GCABJCKPBLL f,LayoutRevision paid)
    {
        // Compare the inputs, not wall time. A regenerated parcel object alone
        // is not a map expansion; use the underlying cells and their geometry.
        int scale=(int)c.BBDGOHFAAJH(true);
        var geometry=new List<string>{"scale="+scale,"relax-adjacency="+(relaxBuildingAdjacency?.Value==true)};
        var buildings=new List<string>();var catalog=paid?.Catalog??new List<string>();var goals=new List<string>();var progress=new List<string>();var districtStates=new Dictionary<string,string>();
        if(c.EDENKMNBOCG!=null)foreach(var d in c.EDENKMNBOCG){
            if(d==null||d.MNDPBCDFIEL!=IPLHPBPEJGB.Public)continue;
            int geometryStart=geometry.Count,buildingStart=buildings.Count;
            geometry.Add($"district={d.GNBJMIDPNMF}/{d.Pointer}/{d.DEDODPGACMI}");
            var cells=new Dictionary<long,GMLKPHPKKOK>();
            if(d.EDGHNCJEOKF!=null)foreach(var row in d.EDGHNCJEOKF)if(row!=null)foreach(var q in row)if(q!=null)cells[q.Pointer.ToInt64()]=q;
            if(d.APOMOHHDBMM!=null)foreach(var p in d.APOMOHHDBMM)foreach(var q in PlotCells(p))if(q!=null)cells[q.Pointer.ToInt64()]=q;
            foreach(var pair in cells){var q=pair.Value;geometry.Add($"cell={d.GNBJMIDPNMF}/{pair.Key}/{q.EJFKFDKAGAI}/{q.PLFPDKHCMPL}/{q.AEEKFKFIIMF}/{q.DEDODPGACMI}/{q.LJHBEIMGELF}");}
            if(d.FHEGCDAKJMK!=null)foreach(var x in d.FHEGCDAKJMK)if(x?.POOICJGIGFM!=null)
            {
                buildings.Add($"{d.GNBJMIDPNMF}/{x.GNBJMIDPNMF}/{x.POOICJGIGFM.GNBJMIDPNMF}");
                progress.Add($"building={x.GNBJMIDPNMF}/{Completed(x)}");
            }
            var local=new List<string>(geometry.Count-geometryStart+buildings.Count-buildingStart);
            for(int i=geometryStart;i<geometry.Count;i++)local.Add(geometry[i]);
            for(int i=buildingStart;i<buildings.Count;i++)local.Add(buildings[i]);
            districtStates[d.GNBJMIDPNMF]=Join(local);
        }
        if(paid==null&&OOAOLFDEOIM.NFDNLJELMEC!=null)foreach(var kv in OOAOLFDEOIM.NFDNLJELMEC){var b=kv.Value;
            if(b==null||b.ABOLIJHDGIF||b.FNDHJLOHABN==GHDPIEAINGP.Private)continue;
            int limit=b.OMOFNKIGJHG!=null&&scale>=0&&scale<b.OMOFNKIGJHG.Length?b.OMOFNKIGJHG[scale]:-1;
            catalog.Add($"{b.GNBJMIDPNMF}/{b.LGLHAIIKHEA(f.BJAIOOIOMDF)}/{limit}/{b.MLPFGCCJPMJ}/{EffectSignature(b)}");
        }
        if(c.PBEIPCKOKGL!=null)foreach(var g in c.PBEIPCKOKGL){if(g==null)continue;
            var conditions=new List<string>();if(g.EIMKHBHMAAJ!=null)foreach(var q in g.EIMKHBHMAAJ)if(q!=null)conditions.Add($"{q.DEDODPGACMI}/{q.KAHEPPKCPJB}/{q.IBGKPCKJFOG}");
            conditions.Sort(StringComparer.Ordinal);goals.Add($"{g.JEEIEPDMEEH}/{g.DKLNNBIEKJD}/"+string.Join(";",conditions));
            progress.Add($"goal={g.JEEIEPDMEEH}/{g.AEALBPBCFNL(c)}");
        }
        string Join(List<string> x){x.Sort(StringComparer.Ordinal);return string.Join("|",x);}
        geometry.Sort(StringComparer.Ordinal);if(paid==null)catalog.Sort(StringComparer.Ordinal);
        return new(){Geometry=geometry,Catalog=catalog,Goals=Join(goals),Buildings=Join(buildings),Progress=Join(progress),Districts=districtStates};
    }
}
