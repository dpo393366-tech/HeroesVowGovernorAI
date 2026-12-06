using System;
using System.Collections.Generic;
using System.Linq;

public sealed partial class StrategicSupport
{
    sealed class LayoutChoice
    {
        public HLPPHMOHLGP Building;public KCAOHCMKIMB Place;public FNAFEMNNBKP District;
        public DevelopmentPolicy.Action Action;public double ImmediateScore;
    }
    sealed class LayoutIntent {public string Faction,Governor,CivicMode;public IntPtr City;public long Until;public List<string> Keys=new();public Dictionary<string,LayoutChoice> Choices=new();public LayoutRevision Revision;}
    static string LayoutCivicMode(DPEPLODJFLG c){var flow=ReadCivicFlow(c);return $"{flow.Popular<=0}/{flow.Security<=0}/{flow.Population<0}/{FoodEmergency(c)}";}
    static LayoutIntent EmptyLayout(DPEPLODJFLG c,GCABJCKPBLL f,LayoutRevision revision)=>new(){Faction=f.GOFNAOOIJBI,Governor=c.AMPFPDCFKML.LDLIJCDHLGO,City=c.Pointer,Revision=revision,CivicMode=LayoutCivicMode(c)};
    static readonly Dictionary<string,LayoutIntent> layoutIntents=new();
    static IEnumerable<GMLKPHPKKOK> PlotCells(KCAOHCMKIMB p){
        if(p?.EDGHNCJEOKF==null)yield break;long area=(long)p.INDGOCKMIOA*p.IELKFKHMMAH;
        if(p.INDGOCKMIOA<=0||p.IELKFKHMMAH<=0||area>p.EDGHNCJEOKF.Length)yield break;
        // Native CDCOIGLLMGL iterates width*height, not pooled array capacity.
        for(int i=0;i<area;i++)yield return p.EDGHNCJEOKF[i];
    }
    static long[] Footprint(KCAOHCMKIMB p){var tiles=new List<long>();foreach(var q in PlotCells(p))if(q!=null)tiles.Add(q.Pointer.ToInt64());tiles.Sort();return tiles.ToArray();}
    // All parcels of one building in one district share these immutable
    // planning inputs. A fresh scan/refresh gets a fresh table.
    sealed class ParcelTerms {
        public int Limit;public Dictionary<string,double> Gains;
    }
    static ParcelTerms ReadParcelTerms(DPEPLODJFLG city,DistrictPlan d,HLPPHMOHLGP b){
        int limit=int.MaxValue;int scale=(int)city.BBDGOHFAAJH(true);
        if(b.OMOFNKIGJHG!=null&&scale>=0&&scale<b.OMOFNKIGJHG.Length&&b.OMOFNKIGJHG[scale]>=0)
            limit=Math.Max(0,b.OMOFNKIGJHG[scale]-(city.NNJENCFINMD(b.GNBJMIDPNMF,true,true)?.Count??0));
        return new(){Limit=limit,Gains=GoalContributions(d,b)};
    }
    static LayoutChoice MakeLayoutChoice(DPEPLODJFLG city,DistrictPlan d,HLPPHMOHLGP b,KCAOHCMKIMB p,int priority,double value,double score,long[] tiles,BuildingEffectsPolicy.Building effect,ParcelTerms terms)
    {
        string key=d.District.GNBJMIDPNMF+":"+b.GNBJMIDPNMF+":"+(tiles.Length>0?string.Join(",",tiles):p.Pointer.ToString());
        return new(){Building=b,Place=p,District=d.District,ImmediateScore=score,Action=new(){
            Id=b.GNBJMIDPNMF,District=d.District.GNBJMIDPNMF,Key=key,Tiles=tiles,Priority=priority,Cost=b.EILLIPCJFLD,
            Tech=Math.Max(0,b.DMOLOMJCFJH),Strategy=Math.Max(0,b.GJHNPFMIBAC),Zone=0,Limit=terms.Limit,
            PopularFlow=b.CPPMGBHOPKJ*30,SecurityFlow=b.AFNPFKDFJGN*30,Commerce=b.NEIBKFDGBHP,Agriculture=b.LKAFCIJDKIM,BaseValue=value,Money=b.GIIPKLLADOL,Food=b.HEMDOBOJALD,
            Effects=effect,PopulationAdd=b.LLCGDDNJKBC,MoneyBonus=b.MOLPEOHMOOH,FoodBonus=b.MIDGFAILFON,Gains=terms.Gains}};
    }
    static LayoutChoice ChooseLayout(DPEPLODJFLG city,GCABJCKPBLL faction,GoalPlan goals,List<LayoutChoice> all,out LayoutIntent intent){LayoutChoice result=null;LayoutIntent plan=null;foreach(var step in ChooseLayoutSteps(city,faction,goals,all,(x,y)=>{result=x;plan=y;})){}intent=plan;return result;}
    static IEnumerable<bool> ChooseLayoutSteps(DPEPLODJFLG city,GCABJCKPBLL faction,GoalPlan goals,List<LayoutChoice> all,Action<LayoutChoice,LayoutIntent> complete,bool background=false,Action<string> interrupted=null,LayoutRevision scanned=null)
    {
        LayoutIntent intent;var revision=scanned??ReadLayoutRevision(city,faction);
        // Unlocked catalogue owns the current plan; newly unlocked goals trigger replanning and replacement.
        intent=null;if(all.Count==0){layoutIntents.Remove(city.GNBJMIDPNMF);complete(null,null);yield break;}

        if(layoutIntents.TryGetValue(city.GNBJMIDPNMF,out var pending)){
            string changed=pending.Revision?.Change(revision)??(pending.Revision==null?"missing-state":null);
            if(changed==null&&pending.Faction==faction.GOFNAOOIJBI&&pending.Governor==city.AMPFPDCFKML.LDLIJCDHLGO&&pending.Keys.Count>0){
                var follow=all.FirstOrDefault(x=>x.Action.Key==pending.Keys[0]);
                if(follow!=null&&CivicBuildBlock(city,follow.Building)==null){intent=pending;complete(follow,intent);yield break;}
            }
            Note($"layout-replan city={city.GNBJMIDPNMF} reason={changed??"owner-budget-priority-or-expired"} remaining={pending.Keys.Count} scale={pending.Revision?.Scale}->{revision.Scale} publicDistricts={pending.Revision?.Districts.Count}->{revision.Districts.Count}");
            nativeGoalSites.Remove(city.Pointer);
            if(!background)layoutIntents.Remove(city.GNBJMIDPNMF);
        }
        var shortlist=new List<LayoutChoice>();var actions=new List<DevelopmentPolicy.Action>();var unique=new HashSet<string>();
        int examined=0;
        foreach(var x in all){
            if(unique.Add(x.Action.Key)){shortlist.Add(x);actions.Add(x.Action);}
            if(++examined%128==0)yield return false;
        }
        long cash=Math.Max(0L,(long)city.AMPFPDCFKML.HEJGKKKAHMB-LocalReserve(city))+Math.Max(0L,(long)faction.HEJGKKKAHMB-InvestmentReserve(faction));
        var normal=ReadCivicFlow(city);var actualGoals=ReadGoals(city);
        long planStarted=Environment.TickCount64;int scanSteps=0;
        var populationModel=PopulationSnapshot(city);List<int> steps=new();foreach(bool step in CityLayoutOptimizer.Solve(actions,actualGoals.Needs,result=>steps=result,normal.Popular,normal.Security,city.IDELHPCACNK(),city.AGEOGJAODDA(),normal.Population,CityEffects(city),populationModel.Gain)){
            if(++scanSteps%2048==0&&Gate("layout-working:"+city.GNBJMIDPNMF,30))Note($"layout-working city={city.GNBJMIDPNMF} legalChoices={shortlist.Count} scanSteps={scanSteps} elapsedIncludingQueueMs={Environment.TickCount64-planStarted}");
            yield return false;
        }
        if(steps.Count==0){
            if(Gate("layout-empty:"+city.GNBJMIDPNMF,30))Note($"layout-empty city={city.GNBJMIDPNMF} legalChoices={shortlist.Count} zeroLimitChoices={shortlist.Count(x=>x.Action.Limit<=0)} popular={normal.Popular} security={normal.Security} population={normal.Population} populationRaw={populationModel.Raw} populationFull={populationModel.Full} nativeBuildScope={nativeBuildScope} buildings=[{string.Join(";",shortlist.GroupBy(x=>x.Action.Id).Select(g=>$"{g.Key}:sites={g.Count()}:limit={g.First().Action.Limit}:priority={g.First().Action.Priority}:popular={g.First().Action.PopularFlow}:security={g.First().Action.SecurityFlow}:population={g.First().Action.PopulationAdd}"))}]");
            complete(null,null);yield break;
        }
        var currentRevision=ReadLayoutRevision(city,faction);
        if(revision.StructureChange(currentRevision) is string invalidated){Note($"layout-plan-discard city={city.GNBJMIDPNMF} reason={invalidated} legalChoices={shortlist.Count} elapsedIncludingQueueMs={Environment.TickCount64-planStarted}");interrupted?.Invoke(invalidated);complete(null,null);yield break;}
        // Completion of existing work or a changing goal counter does not
        // invalidate vacant geometry. The first purchase still rechecks native
        // caps, money, materials, occupancy and actual civic flows. Replan the
        // remainder instead of repeatedly abandoning every construction action.
        bool progressed=revision.Progress!=currentRevision.Progress;
        if(progressed)Note($"layout-progress-revalidate city={city.GNBJMIDPNMF} first={shortlist[steps[0]].Action.Id} remainingGeometryRetained=true");
        intent=new(){Faction=faction.GOFNAOOIJBI,Governor=city.AMPFPDCFKML.LDLIJCDHLGO,City=city.Pointer,Until=Environment.TickCount64+600000,Revision=currentRevision,CivicMode=LayoutCivicMode(city)};
        foreach(int step in steps){var entry=shortlist[step];intent.Keys.Add(entry.Action.Key);intent.Choices[entry.Action.Key]=entry;}
        if(steps.Count>1&&Gate("layout-log:"+city.GNBJMIDPNMF,10))Note($"layout-plan city={city.GNBJMIDPNMF} depth={steps.Count} sequence={string.Join(" -> ",steps.Select(i=>shortlist[i].Action.Id+"@"+shortlist[i].Action.District))} cashBudget={cash}");
        complete(shortlist[steps[0]],intent);yield return true;
    }
    static void CommitLayout(DPEPLODJFLG city,LayoutIntent intent,FNAFEMNNBKP block,LayoutRevision paid)
    {
        if(intent==null)return;if(intent.Keys.Count>0)intent.Keys.RemoveAt(0);
        // Registration changes occupied cells. Retain the pre-payment catalog
        // so even a synchronous technology change invalidates the next purchase.
        if(intent.Keys.Count>0)intent.Revision=paid.AfterPurchase(block);
        if(intent.Keys.Count>0)layoutIntents[city.GNBJMIDPNMF]=intent;else layoutIntents.Remove(city.GNBJMIDPNMF);
    }
    // 1 = purchased, 2 = valid plan awaiting resources, 0 = needs planning.
    // Never hold money/material reservations across a queue yield: the shared
    // transaction validates and pays atomically on Unity's main thread.
    static int ExecuteSavedLayout(DPEPLODJFLG c,GCABJCKPBLL f,out bool refresh){
        refresh=true;
        if(!layoutIntents.TryGetValue(c.GNBJMIDPNMF,out var plan)||plan.Revision==null||plan.City!=c.Pointer||plan.Faction!=f.GOFNAOOIJBI||plan.Governor!=c.AMPFPDCFKML.LDLIJCDHLGO)return 0;
        var buffer=comparisonBuffer??new LayoutRevision{Scratch=new LayoutScratch()};
        comparisonBuffer=null;
        try{
            FillLayoutRevision(c,f,buffer,plan.Keys.Count==0);
            return ApplyCheckedLayout(c,f,plan,buffer,out refresh);
        }finally{
            RecycleLayoutComparison(buffer);
        }
    }
    static void RecycleLayoutComparison(LayoutRevision buffer){
            foreach(var d in buffer.Districts.Values){
                d.Cells.Clear();d.Buildings.Clear();buffer.Scratch.Free.Push(d);
            }
            buffer.Scratch.Ranked.Clear();buffer.Scratch.Barracks.Clear();
            buffer.Districts.Clear();buffer.Catalog.Clear();buffer.Goals=buffer.Progress=null;
            comparisonBuffer=buffer;
    }
    // Empty plans cannot spend money. Slice their read-only change detection,
    // keeping purchase validation atomic for every non-empty plan.
    static IEnumerable<string> CheckEmptyLayout(DPEPLODJFLG c,GCABJCKPBLL f,string governor,LayoutIntent plan){
        var buffer=comparisonBuffer??new LayoutRevision{Scratch=new LayoutScratch()};comparisonBuffer=null;
        bool Current()=>Ready()&&investment.Value&&construction.Value&&CurrentCity(c,f,governor)&&layoutIntents.TryGetValue(c.GNBJMIDPNMF,out var active)&&ReferenceEquals(active,plan)&&plan.Keys.Count==0;
        try{
            var progress=new List<string>();buffer.Scale=(int)c.BBDGOHFAAJH(true);buffer.Relax=relaxBuildingAdjacency?.Value==true;
            var districts=c.EDENKMNBOCG?.ToArray();
            if(districts!=null)foreach(var d in districts){
                if(d==null||d.MNDPBCDFIEL!=IPLHPBPEJGB.Public)continue;
                buffer.Districts[d.GNBJMIDPNMF]=ReadDistrictState(d,progress,buffer.Scratch);
                yield return "construction-district";if(!Current())yield break;
            }
            FinishLayoutRevision(c,f,buffer,progress,new List<string>());
            if(Current()&&(plan.Revision.StructureChange(buffer)!=null||plan.Revision.Progress!=buffer.Progress||plan.CivicMode!=LayoutCivicMode(c)))ScheduleLayout(c,f,governor);
        }finally{RecycleLayoutComparison(buffer);}
    }
    static int ApplyCheckedLayout(DPEPLODJFLG c,GCABJCKPBLL f,LayoutIntent plan,LayoutRevision revision,out bool refresh){
        refresh=true;
        string change=plan.Revision.StructureChange(revision);
        if(change!=null&&change!="buildings-changed")return 0;
        if(plan.Keys.Count==0){refresh=change!=null||plan.Revision.Progress!=revision.Progress||plan.CivicMode!=LayoutCivicMode(c);return refresh?0:2;}
        refresh=change!=null;
        var goals=ReadGoals(c);var barracks=revision.Scratch.Barracks;var civic=ReadCivicFlow(c);
        // Completed/registered buildings already satisfy projected counts in
        // ReadGoals. Reorder the retained geometry, not the entire city search.
        int Priority(LayoutChoice x)=>goals.Buildings.ContainsKey(x.Building.GNBJMIDPNMF)?10:
            (civic.Popular<=0&&x.Building.CPPMGBHOPKJ>0||civic.Security<=0&&x.Building.AFNPFKDFJGN>0)?9:
            barracks.ContainsKey(x.Building.GNBJMIDPNMF)?8:1;
        var choices=revision.Scratch.Ranked;
        foreach(var key in plan.Keys)if(plan.Choices.TryGetValue(key,out var item))choices.Add((Priority(item),choices.Count,item));
        choices.Sort(static (a,b)=>a.Priority==b.Priority?a.Order.CompareTo(b.Order):b.Priority.CompareTo(a.Priority));
        if(choices.Count==0){refresh=true;return 0;}
        int localReserve=LocalReserve(c);
        foreach(var (priority,_,choice) in choices){
            string district=choice.District.GNBJMIDPNMF;
            if(change!=null&&(!plan.Revision.Districts.TryGetValue(district,out var old)||!revision.Districts.TryGetValue(district,out var now)||!old.Buildings.SequenceEqual(now.Buildings)))continue;
            if(!CurrentPlot(c,choice.District,choice.Place,choice.Action.Tiles)||!choice.Place.CDCOIGLLMGL(choice.Building)){refresh=true;continue;}
            string blocked=BuildBlock(c,f,choice.Building,localReserve);
            if(blocked=="cash"||blocked=="research-or-strategy-points"||blocked=="upgrade-or-item-cost")return 2;
            if(blocked!=null||CivicBuildBlockFromFlow(c,choice.Building,civic)!=null){refresh=true;continue;}
            // A newly missing mandatory building needs a new plan before any
            // optional square is spent. Redevelopment continues independently.
            bool buildableGoal=priority<8&&barracks.Count==0&&goals.Buildings.Keys.Any(id=>OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(id,out var b)&&BuildBlock(c,f,b,localReserve,true)==null);
            if(priority<8&&(buildableGoal||barracks.Count>0)){refresh=true;return 0;}
            plan.Keys.Remove(choice.Action.Key);plan.Keys.Insert(0,choice.Action.Key);
            // Preserve unaffected districts while a background plan refreshes
            // changes elsewhere. Do not bless stale geometry after committing.
            var previous=plan.Revision;
            // Only the immutable plan snapshot may escape into the next purchase.
            bool bought=PurchaseLayout(c,f,choice,plan,previous,true);
            if(refresh&&bought)plan.Revision=previous;
            if(!bought)refresh=true;
            return bought?1:0;
        }
        refresh=true;return 0;
    }
}
