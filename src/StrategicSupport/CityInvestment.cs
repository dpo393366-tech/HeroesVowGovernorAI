using System;
using System.Collections.Generic;
using System.Diagnostics;
using BepInEx.Configuration;
using HarmonyLib;

public sealed partial class StrategicSupport
{
    static ConfigEntry<bool> investment,construction,research,zoning,relaxBuildingAdjacency;
    static ConfigEntry<int> buildsPerCity,cityCashReserve,investmentTreasuryReserve;
    static bool investing;
    [ThreadStatic] static int nativeBuildScope;
    [ThreadStatic] static GCABJCKPBLL researchOwner;
    static readonly Dictionary<IntPtr,int> nativeZones=new();
    sealed class NativeCityPlanState {public CivicFlow Flow;public PopulationModel Population;public Dictionary<string,int> Barracks;public GoalPlan Goals;}
    static readonly Dictionary<IntPtr,NativeCityPlanState> nativeCityPlanStates=new();
    static NativeCityPlanState NativePlanState(DPEPLODJFLG c,GCABJCKPBLL f){
        if(nativeBuildScope<=0)return new(){Flow=ReadCivicFlow(c),Population=PopulationSnapshot(c),Barracks=BarracksMissing(c,f),Goals=ReadGoals(c)};
        if(!nativeCityPlanStates.TryGetValue(c.Pointer,out var s))nativeCityPlanStates[c.Pointer]=s=new(){Flow=ReadCivicFlow(c),Population=PopulationSnapshot(c),Barracks=BarracksMissing(c,f),Goals=ReadGoals(c)};
        return s;
    }

    void ConfigureInvestment()
    {
        ConfigureMaintenance(); ConfigureResearchInvestment();
        investment=Config.Bind("Investment","Enabled",true,"Actively invest surplus cash in AI-managed allied and enemy cities. Personally managed cities are excluded.");
        construction=Config.Bind("Investment","Construction",true,"Meet city goals with sustainable civic flows, maximize barracks, then balanced expansion and adjacency output. Uses native placement and costs.");
        research=Config.Bind("Investment","Research",true,"Reconsider native research when an AI city updates; retain prerequisites, research points and idle researcher requirements.");
        zoning=Config.Bind("Investment","SpecializeDistricts",true,"Prefer district synergies while allowing mixed commerce/agriculture for goals, civic balance and higher city output.");
        relaxBuildingAdjacency=Config.Bind("Investment","RelaxBuildingAdjacency",true,"Allow building sites without required road adjacency. Preserve footprint, terrain/walls, research, resource costs, private/public ownership and building caps.");
        buildsPerCity=Config.Bind("Investment","BuildingsPerCityUpdate",8,new ConfigDescription("Maximum extra buildings per managed city visit. Purchases yield separately within the shared frame budget; native construction time, costs and placement rules remain intact.",new AcceptableValueRange<int>(1,8)));
        cityCashReserve=Config.Bind("Investment","CityCashReserve",10000,new ConfigDescription("Minimum local cash retained in addition to current recruitment needs.",new AcceptableValueRange<int>(0,10000000)));
        investmentTreasuryReserve=Config.Bind("Investment","TreasuryReserve",10000,new ConfigDescription("Treasury emergency cash retained for investment/research. Recruitment has its own reserve; all surplus above this is available for productive investment.",new AcceptableValueRange<int>(0,10000000)));
    }
    void HookInvestment(Harmony h)
    {
        HarmonyMethod H(string n)=>new HarmonyMethod(typeof(StrategicSupport),n);
        h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"NCDCKAFIKBL"),postfix:H(nameof(AfterRecruitInvestment)));
        h.Patch(AccessTools.Method(typeof(GCABJCKPBLL),"NEMGAOHMJKE"),prefix:H(nameof(BeginBuildingPlan)),finalizer:H(nameof(EndBuildingPlan)));
        h.Patch(AccessTools.Method(typeof(KCAOHCMKIMB),"CDCOIGLLMGL"),prefix:H(nameof(BeginPlacementAdjacency)),postfix:H(nameof(FilterNativeZone)),finalizer:H(nameof(EndPlacementAdjacency)));
        h.Patch(AccessTools.Method(typeof(FNAFEMNNBKP),"LLBMGBBFGBK"),postfix:H(nameof(RefreshDistrictZone)));
        h.Patch(AccessTools.Method(typeof(GCABJCKPBLL),"DHLNEAMDJIB"),prefix:H(nameof(FilterResearchBudget)));
        h.Patch(AccessTools.Method(typeof(MKDMPIHLAFE),"NFFNJFDHNIA"),prefix:H(nameof(BeginResearch)),finalizer:H(nameof(EndResearch)));
        h.Patch(AccessTools.Method(typeof(MKDMPIHLAFE),"KOHFPFADOEF"),postfix:H(nameof(AfterGovernorEconomy)));
        h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"NCDCKAFIKBL"),prefix:H(nameof(BeforeCapacityTick)),finalizer:H(nameof(AfterCapacityTick)));
        h.Patch(AccessTools.Method(typeof(BKBIKJFPJJC),"IIKDACALCJI"),prefix:H(nameof(BeforeBuildingChange)),finalizer:H(nameof(AfterBuildingChange)));
        h.Patch(AccessTools.Method(typeof(FNAFEMNNBKP),"HPGIBKCLPBH"),prefix:H(nameof(BeforeBuildingRemoval)),finalizer:H(nameof(AfterBuildingRemoval)));
    }
    static bool RequiresStreet(HLPPHMOHLGP b)=>b!=null&&b.DHNKAJEHIBA&&!(enabled?.Value==true&&relaxBuildingAdjacency?.Value==true);
    // Only native needStreet is relaxed during the original parcel check.
    // Its footprint and terrain/wall checks still run. Restore on exception.
    static void BeginPlacementAdjacency(HLPPHMOHLGP __0,out bool __state){__state=__0?.DHNKAJEHIBA??false;if(__0!=null&&!RequiresStreet(__0))__0.DHNKAJEHIBA=false;}
    static void EndPlacementAdjacency(HLPPHMOHLGP __0,bool __state){if(__0!=null)__0.DHNKAJEHIBA=__state;}
    static void BeginBuildingPlan(out int __state)
    {
        __state=nativeBuildScope;
        if(enabled.Value&&investment.Value&&construction.Value){nativeBuildScope++;nativeZones.Clear();nativeGoalSites.Clear();nativeCityPlanStates.Clear();}
    }
    static void EndBuildingPlan(int __state){nativeBuildScope=__state;if(__state==0)nativeZones.Clear();nativeGoalSites.Clear();nativeCityPlanStates.Clear();}
    static void RefreshDistrictZone(FNAFEMNNBKP __instance){InvalidatePlanningReads();if(__instance!=null){nativeZones.Remove(__instance.Pointer);if(__instance.JAPMDGNEFOE!=null){nativeGoalSites.Remove(__instance.JAPMDGNEFOE.Pointer);nativeCityPlanStates.Remove(__instance.JAPMDGNEFOE.Pointer);}}}
    static int EconomicKind(HLPPHMOHLGP b){
        for(int depth=0;b!=null&&depth<32;depth++){
            if(b.DEDODPGACMI==BCOOOJIGDJK.Commerce)return 1;if(b.DEDODPGACMI==BCOOOJIGDJK.Agriculture)return 2;
            if(string.IsNullOrEmpty(b.MLPFGCCJPMJ)||OOAOLFDEOIM.NFDNLJELMEC==null||!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(b.MLPFGCCJPMJ,out b))break;
        }return 0;
    }
    static int DistrictZone(FNAFEMNNBKP district)
    {
        int commerce=0,agriculture=0;
        if(district.FHEGCDAKJMK!=null)foreach(var instance in district.FHEGCDAKJMK){
            var b=instance?.POOICJGIGFM;int kind=EconomicKind(b);
            if(kind==1)commerce+=Math.Max(1,b.NPELFPKLIKE*b.GPLBPOGEPLO);
            if(kind==2)agriculture+=Math.Max(1,b.NPELFPKLIKE*b.GPLBPOGEPLO);
        }
        if(commerce>agriculture)return 1;if(agriculture>commerce)return 2;
        return district.DEDODPGACMI==KDHNDPNBIEG.Commerce?1:district.DEDODPGACMI==KDHNDPNBIEG.Agriculture?2:0;
    }
    static void FilterNativeZone(KCAOHCMKIMB __instance,HLPPHMOHLGP __0,ref bool __result)
    {
        if(!__result||nativeBuildScope<=0)return;
        try{
            var d=__instance?.CKACGEEMJAH;
            if(d==null||d.MNDPBCDFIEL!=IPLHPBPEJGB.Public||!Eligible(d.JAPMDGNEFOE,out var owner))return;
            if(__0.FNDHJLOHABN==GHDPIEAINGP.Private){__result=false;return;}
            var cached=NativePlanState(d.JAPMDGNEFOE,owner);var missing=cached.Barracks;
            double populationGain=cached.Population.Gain(__0.NEIBKFDGBHP+__0.LKAFCIJDKIM,__0.LLCGDDNJKBC);
            bool civicRepair=cached.Flow.Popular<=0&&__0.CPPMGBHOPKJ>0||cached.Flow.Security<=0&&__0.AFNPFKDFJGN>0||cached.Flow.Population<0&&populationGain>0;
            if(missing.Count>0&&!missing.ContainsKey(__0.GNBJMIDPNMF)&&!cached.Goals.Buildings.ContainsKey(__0.GNBJMIDPNMF)&&!civicRepair){__result=false;return;}
            if(!nativeZones.TryGetValue(d.Pointer,out int zone)){zone=DistrictZone(d);nativeZones[d.Pointer]=zone;}
            if(CivicBlock(cached.Flow,__0)!=null||cached.Flow.Population+populationGain<Math.Min(0,cached.Flow.Population)){__result=false;return;}
            ProtectNativeGoalSite(__instance,__0,ref __result);
        }catch(Exception e){Error(e);}
    }
    static bool FilterResearchBudget(GCABJCKPBLL __instance,ref Il2CppSystem.Collections.Generic.List<LDJBMBCGPAO> __0,ref LDJBMBCGPAO __result)
    {
        try{return SelectResearch(__instance,ref __0,ref __result);}catch(Exception e){__result=null;Error(e);return false;}
    }
    static void AfterRecruitInvestment(DPEPLODJFLG __instance,bool __0)
    {
        if(__0||investing)return;
        if(schedulerOnline){ScheduleCity(__instance);return;}
        try{
            if(!Ready()||!investment.Value)return;
            string eligibility=Eligibility(__instance,out var f);
            if(eligibility!=null){InvestmentAudit(__instance,"excluded:"+eligibility);return;}
            if(!__instance.LFCDPHOEDCB(true)){InvestmentAudit(__instance,"native-city-management-disabled");return;}
            if(__instance.NPKOEOFGNCK()){InvestmentAudit(__instance,"siege");return;}
            if(!AIGate("invest:"+__instance.GNBJMIDPNMF,f.GOFNAOOIJBI,2))return;
            investing=true;var timer=Stopwatch.StartNew();int built=0;
            AuditCityIncome(__instance,f);
            var row=__instance.AMPFPDCFKML;
            // Recruitment consumes actual money through the native staffing routine.
            // Do not refill troop HP or repeat the day's recruitment/supplement tick.
            if(budget.Value&&row.PBJLDMLAPFH!=null&&row.PBJLDMLAPFH.Count<__instance.PADAAGAGELK()&&row.DNNLCFGBLNI>0){
                Fund(__instance,true);
                if(row.HEJGKKKAHMB>=50001&&AIGate("staff-invest:"+__instance.GNBJMIDPNMF,f.GOFNAOOIJBI,10))__instance.KOHFPFADOEF();
            }
            TryResearch(__instance,f);
            if(maintenance.Value)try{MaintainCity(__instance,f);}catch(Exception e){Error(e);}
            if(construction.Value)for(int i=0;i<buildsPerCity.Value;i++){
                if(i>0&&timer.ElapsedMilliseconds>=12)break;
                if(!BuildBest(__instance,f))break;built++;
            }
            if(built>0||timer.ElapsedMilliseconds>20)Note($"investment city={__instance.GNBJMIDPNMF} built={built} elapsedMs={timer.ElapsedMilliseconds}");
            InvestmentAudit(__instance,$"evaluated built={built} treasury={f.HEJGKKKAHMB} cityCash={row.HEJGKKKAHMB} treasuryReserve={investmentTreasuryReserve.Value} localReserve={LocalReserve(__instance)} tech={f.MILFBNOMBDM} strategy={f.LOJDPCMEOKM}");
            if(timer.ElapsedMilliseconds<20)BalanceGarrison(__instance);
        }catch(Exception e){Error(e);}finally{investing=false;researchOwner=null; if(!__0)AfterCityAdministration(__instance);}
    }
    sealed class DistrictPlan
    {
        public FNAFEMNNBKP District;public int Zone;public double Money,Food,MoneyBonus,FoodBonus;
        public int Commerce,Agriculture;
        public List<KCAOHCMKIMB> Places=new();public List<BuildingEffectsPolicy.Building> Effects;public BuildingEffectsPolicy.DistrictProjection Projection;
    }
    static int LocalReserve(DPEPLODJFLG c)
    {
        long reserve=Math.Max(cityCashReserve.Value,Math.Max(0L,c.DPEMKCJJGIM(false))*3);
        // Staffing's 50,001 entry threshold is not a construction reserve.
        // Keep real running costs, without locking every empty city behind that threshold.
        return (int)Math.Min(int.MaxValue,reserve);
    }
    static bool CanBuild(DPEPLODJFLG c,GCABJCKPBLL f,HLPPHMOHLGP b,int localReserve)
        =>BuildBlock(c,f,b,localReserve)==null;
    static bool CurrentPlot(DPEPLODJFLG c,FNAFEMNNBKP d,KCAOHCMKIMB p,long[] expected){
        if(d?.JAPMDGNEFOE?.Pointer!=c.Pointer||p?.CKACGEEMJAH?.Pointer!=d.Pointer||p.EDGHNCJEOKF==null||expected==null||expected.Length==0||expected.Length!=(long)p.INDGOCKMIOA*p.IELKFKHMMAH||p.EDGHNCJEOKF.Length<expected.Length)return false;
        var cells=p.EDGHNCJEOKF;
        // Footprint stores sorted pointers. Avoid a hash table and an iterator
        // for each parcel while retaining exact order-independent membership.
        if(expected.Length<=64){
            ulong mask=0;
            for(int i=0;i<expected.Length;i++){
                var q=cells[i];if(q==null||q.OMILGEBJBJK!=-9999)return false;
                int k=Array.BinarySearch(expected,q.Pointer.ToInt64());
                if(k<0||(mask&(1UL<<k))!=0)return false;mask|=1UL<<k;
            }
            return true;
        }
        var remaining=new HashSet<long>(expected);foreach(var q in PlotCells(p))if(q==null||q.OMILGEBJBJK!=-9999||!remaining.Remove(q.Pointer.ToInt64()))return false;
        return remaining.Count==0;
    }
    static string BuildBlock(DPEPLODJFLG c,GCABJCKPBLL f,HLPPHMOHLGP b,int localReserve,bool planning=false)
    {
        if(b==null||b.ABOLIJHDGIF||b.EILLIPCJFLD<0||b.NPELFPKLIKE<=0||b.GPLBPOGEPLO<=0)return "definition-or-ai-ban";
        if(b.FNDHJLOHABN==GHDPIEAINGP.Private)return "private-estate-only";
        // Upgrades and consumable-item constructions keep their native execution path.
        if(!string.IsNullOrEmpty(b.MLPFGCCJPMJ)||!planning&&!HasMaterials(f,b))return "upgrade-or-item-cost";
        if(b.DEDODPGACMI==BCOOOJIGDJK.None||b.DEDODPGACMI==BCOOOJIGDJK.Wall&&!DefensiveBuilding(b)||b.DEDODPGACMI==BCOOOJIGDJK.Resources)return "other-category";
        if(!planning&&(f.MILFBNOMBDM<Math.Max(0,b.DMOLOMJCFJH)||b.GJHNPFMIBAC>0&&SpendableStrategy(f)<b.GJHNPFMIBAC))return "research-or-strategy-points";
        if(!planning&&!InvestmentPolicy.CanPurchase(f.HEJGKKKAHMB,c.AMPFPDCFKML.HEJGKKKAHMB,b.EILLIPCJFLD,InvestmentReserve(f),localReserve))return "cash";
        if(!b.LGLHAIIKHEA(f.BJAIOOIOMDF))return "technology";
        if(!b.OFNLBNBKCGD(c,false))return "prerequisites";
        if(b.GMELNFHINBM(c,false))return "building-cap";
        return null;
    }
    static bool BuildBest(DPEPLODJFLG c,GCABJCKPBLL f){
        bool result=false;foreach(bool committed in BuildSteps(c,f))result|=committed;return result;
    }
    static IEnumerable<bool> BuildSteps(DPEPLODJFLG c,GCABJCKPBLL f)=>BuildScanSteps(c,f,false);
    static IEnumerable<bool> BuildScanSteps(DPEPLODJFLG c,GCABJCKPBLL f,bool planningOnly)
    {
        string owner=c.AMPFPDCFKML.FCCCAEMCIEL,governor=c.AMPFPDCFKML.LDLIJCDHLGO;
        var worldAtStart=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
        if(c.EDENKMNBOCG==null||OOAOLFDEOIM.NFDNLJELMEC==null)yield break;
        // Pin structure and technology before yielding. Progress is not
        // compared here and need not evaluate every goal or format strings.
        var initialRevision=FillLayoutRevision(c,f,new LayoutRevision(),false);
        yield return false;if(!CurrentCity(c,f,governor)||AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart)yield break;
        int reserve=LocalReserve(c);bool hungry=FoodEmergency(c);var goals=ReadGoals(c);var actualGoalBuildings=new HashSet<string>(goals.Buildings.Keys);var civic=ReadCivicFlow(c);AddBarracksGoals(c,f,goals);var barracksMissing=BarracksMissing(c,f);var needs=goals.Buildings;var districts=new List<DistrictPlan>();
        foreach(var d in c.EDENKMNBOCG){
            if(d==null||d.MNDPBCDFIEL!=IPLHPBPEJGB.Public||d.JAPMDGNEFOE?.Pointer!=c.Pointer||d.APOMOHHDBMM==null)continue;
            if(d.CGNMGLNJLLF&&Gate("wall-site-audit:"+d.GNBJMIDPNMF,120)){
                int free=0,unknown=0;if(d.EDGHNCJEOKF!=null)foreach(var wallRow in d.EDGHNCJEOKF)if(wallRow!=null)foreach(var q in wallRow)if(q!=null&&(int)q.DEDODPGACMI==1&&q.OMILGEBJBJK==-9999){free++;if(WallSocketDirection(q.PIKAHOMBDJG)<0)unknown++;}
                Note($"wall-site-audit city={c.GNBJMIDPNMF} district={d.GNBJMIDPNMF} emptyWallSockets={free} unknownDirections={unknown} nativeParcels={d.APOMOHHDBMM.Count} existingBuildings={d.FHEGCDAKJMK?.Count??0} artificialQuota=false");
            }
            yield return false;if(!CurrentCity(c,f,governor)||AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart)yield break;
            var effects=DistrictEffects(d);var plan=new DistrictPlan{Effects=effects,Projection=new(effects),District=d,Zone=zoning.Value?DistrictZone(d):0,Commerce=d.FIOEKALDGAE(),Agriculture=d.ONOELHPCIHK()};
            foreach(var p in d.APOMOHHDBMM)if(p!=null&&p.CKACGEEMJAH?.Pointer==d.Pointer)plan.Places.Add(p);
            if(d.FHEGCDAKJMK!=null)foreach(var instance in d.FHEGCDAKJMK){var b=instance?.POOICJGIGFM;if(b==null)continue;
                plan.Money+=Math.Max(0,b.GIIPKLLADOL);plan.Food+=Math.Max(0,b.HEMDOBOJALD);plan.MoneyBonus+=b.MOLPEOHMOOH;plan.FoodBonus+=b.MIDGFAILFON;
            }
            if(plan.Places.Count>0||d.EDGHNCJEOKF?.Count>0)districts.Add(plan);
        }
        HLPPHMOHLGP best=null;KCAOHCMKIMB spot=null;FNAFEMNNBKP block=null;int priorityBest=0;
        var choices=new List<LayoutChoice>();
        var vacantGeometry=new Dictionary<string,List<KCAOHCMKIMB>>();
        var blocked=new Dictionary<string,int>();int candidates=0,parcelProbes=0,sizeRejected=0,nativeRejected=0;
        var definitions=new List<HLPPHMOHLGP>();foreach(var kv in OOAOLFDEOIM.NFDNLJELMEC)definitions.Add(kv.Value);
        var slice=Stopwatch.StartNew();int probes=0;
        foreach(var b in definitions){
            if(++probes>=12||slice.Elapsed.TotalMilliseconds>=.4){yield return false;probes=0;slice.Restart();}
            if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart||c.AMPFPDCFKML.FCCCAEMCIEL!=owner||c.AMPFPDCFKML.LDLIJCDHLGO!=governor)yield break;
            var reason=BuildBlock(c,f,b,reserve,true);if(reason!=null){blocked.TryGetValue(reason,out int n);blocked[reason]=n+1;continue;}candidates++;
            int defense=DefenseShortfall(c,f,b);
            int kind=EconomicKind(b);bool barracks=b.OKEJELMFEKC>0;
            // Do not spend the barracks budget on cheaper alternatives merely
            // because the required barracks is not currently affordable.
            // Include the complete future layout; commit still enforces barracks first.
            bool required=needs.ContainsKey(b.GNBJMIDPNMF);
            foreach(var d in districts){
                // Mixed districts are evaluated by output, not forbidden.
                double goal=GoalBenefit(goals,d,b);
                bool feeds=b.HEMDOBOJALD>0||b.MIDGFAILFON>0;
                int priority=actualGoalBuildings.Contains(b.GNBJMIDPNMF)?10:((civic.Security<=0&&b.AFNPFKDFJGN>0)||(civic.Popular<=0&&b.CPPMGBHOPKJ>0))?9:barracksMissing.ContainsKey(b.GNBJMIDPNMF)?8:hungry&&feeds?7:required?3:defense>0?3:goal>0?2:1;
                // Do not drop technology, strategy, recruiting, special or road
                // facilities merely because they have no direct cash income.
                double benefit=defense*500+goal*20+Math.Max(0,b.OKEJELMFEKC)*10;

                // Native greedy parcels can hide legal 1x1/1x2 holes. Generate
                // every rectangle on a detached grid; live tiles stay intact.
                string geometryKey=d.District.Pointer+":"+Math.Min(b.NPELFPKLIKE,b.GPLBPOGEPLO)+"x"+Math.Max(b.NPELFPKLIKE,b.GPLBPOGEPLO)+":"+RequiresStreet(b)+":"+(b.DEDODPGACMI==BCOOOJIGDJK.Wall);
                if(!vacantGeometry.TryGetValue(geometryKey,out var geometry)){
                    geometry=new();vacantGeometry[geometryKey]=geometry;
                    foreach(var vacant in RebuildPlans(c,d.District,b,true)){
                        yield return false;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart||!CurrentCity(c,f,governor))yield break;
                        if(vacant!=null)geometry.Add(vacant.Place);
                    }
                }
                ParcelTerms terms=null;
                for(int i=0;i<d.Places.Count+geometry.Count;i++){
                    var p=i<d.Places.Count?d.Places[i]:geometry[i-d.Places.Count];
                    if(++probes>=12||slice.Elapsed.TotalMilliseconds>=.4){yield return false;probes=0;slice.Restart();}
                    if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart||c.AMPFPDCFKML.FCCCAEMCIEL!=owner||c.AMPFPDCFKML.LDLIJCDHLGO!=governor)yield break;
                    parcelProbes++;
                    if((long)p.INDGOCKMIOA*p.IELKFKHMMAH!=(long)b.NPELFPKLIKE*b.GPLBPOGEPLO){sizeRejected++;continue;}
                    if(!p.CDCOIGLLMGL(b)){nativeRejected++;continue;}
                    var tiles=Footprint(p);if(!CurrentPlot(c,d.District,p,tiles)){blocked.TryGetValue("occupied-or-stale-parcel",out int staleCount);blocked["occupied-or-stale-parcel"]=staleCount+1;continue;}
                    var effect=BuildingProfile(b,d.District.GNBJMIDPNMF,PlotCells(p));
                    double structural=d.Projection.With(effect).Value-d.Projection.Baseline.Value;
                    double score=InvestmentPolicy.Score(priority,benefit+structural,b.EILLIPCJFLD,b.NPELFPKLIKE*b.GPLBPOGEPLO);
                    if(double.IsFinite(score)&&double.IsFinite(structural))choices.Add(MakeLayoutChoice(c,d,b,p,priority,benefit-goal*20,score,tiles,effect,terms??=ReadParcelTerms(c,d,b)));
                }
            }
        }
        LayoutChoice choice=null;LayoutIntent intent=null;string interrupted=null;
        var scannedRevision=planningOnly?new LayoutRevision():ReadLayoutRevision(c,f);
        if(planningOnly)foreach(var snapshotStep in LayoutSnapshotSteps(c,f,scannedRevision)){yield return false;if(!CurrentCity(c,f,governor)||AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart)yield break;}
        if(initialRevision.StructureChange(scannedRevision) is string changed){
            if(!planningOnly||changed!="buildings-changed"){Note($"layout-scan-discard city={c.GNBJMIDPNMF} reason={changed}");yield break;}
            // Upgrading an existing building does not require enumerating every
            // empty rectangle again. Retain footprints, rebuild current effects,
            // limits and goal priorities, and reject parcels occupied meanwhile.
            var refreshed=new List<LayoutChoice>();
            foreach(var step in RefreshScannedChoices(c,f,choices,refreshed)){yield return false;if(!CurrentCity(c,f,governor))yield break;}
            var refreshedRevision=new LayoutRevision();
        foreach(var snapshotStep in LayoutSnapshotSteps(c,f,refreshedRevision)){yield return false;if(!CurrentCity(c,f,governor)||AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart)yield break;}
            if(scannedRevision.StructureChange(refreshedRevision) is string again){Note($"layout-scan-discard city={c.GNBJMIDPNMF} reason=refresh-"+again);yield break;}
            Note($"layout-scan-refreshed city={c.GNBJMIDPNMF} reason=buildings-changed before={choices.Count} after={refreshed.Count} geometryReused=true");
            choices=refreshed;initialRevision=scannedRevision=refreshedRevision;goals=ReadGoals(c);AddBarracksGoals(c,f,goals);
        }
        // The scan and optimizer share a snapshot only until the next yield.
        // Empty plots used to trigger four full revision reads in one MoveNext.
        bool suspended=false;
        foreach(bool step in ChooseLayoutSteps(c,f,goals,choices,(x,y)=>{choice=x;intent=y;},planningOnly,reason=>interrupted=reason,scannedRevision)){suspended=true;yield return false;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart||!CurrentCity(c,f,governor))yield break;}
        if(interrupted!=null){InvestmentAudit(c,$"layout-wait reason={interrupted} candidates={choices.Count} retryRequired=true");yield break;}
        if(choice!=null){best=choice.Building;spot=choice.Place;block=choice.District;priorityBest=choice.Action.Priority;}
        if(best==null||spot==null){
            if(planningOnly){
                var latest=scannedRevision;
                if(suspended){latest=new LayoutRevision();foreach(var step in LayoutSnapshotSteps(c,f,latest)){yield return false;if(!CurrentCity(c,f,governor)||AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart)yield break;}}
                if(initialRevision.StructureChange(latest)==null)layoutIntents[c.GNBJMIDPNMF]=EmptyLayout(c,f,latest);
            }
            var reasons=new List<string>();foreach(var pair in blocked)reasons.Add(pair.Key+"="+pair.Value);InvestmentAudit(c,$"no-build-candidate allowed={candidates} publicDistricts={districts.Count} legalChoices={choices.Count} parcelProbes={parcelProbes} sizeRejected={sizeRejected} nativeRejected={nativeRejected} nativeBuildScope={nativeBuildScope} blocked=[{string.Join(",",reasons)}]");yield break;
        }
        if(planningOnly){layoutIntents[c.GNBJMIDPNMF]=intent;yield break;}
        if(PurchaseLayout(c,f,choice,intent,initialRevision))yield return true;
    }
    static IEnumerable<bool> RefreshScannedChoices(DPEPLODJFLG c,GCABJCKPBLL f,List<LayoutChoice> previous,List<LayoutChoice> output){
        var goals=ReadGoals(c);var actual=new HashSet<string>(goals.Buildings.Keys);AddBarracksGoals(c,f,goals);
        var missing=BarracksMissing(c,f);var civic=ReadCivicFlow(c);bool hungry=FoodEmergency(c);
        var districts=new Dictionary<IntPtr,DistrictPlan>();
        var byDistrict=new Dictionary<(IntPtr,IntPtr),ParcelTerms>();
        foreach(var x in previous){
            yield return false;var d=x.District;var b=x.Building;var p=x.Place;
            if(!CurrentPlot(c,d,p,x.Action.Tiles)||BuildBlock(c,f,b,LocalReserve(c),true)!=null||!p.CDCOIGLLMGL(b))continue;
            if(!districts.TryGetValue(d.Pointer,out var plan)){
                var effects=DistrictEffects(d);
                plan=new(){District=d,Zone=zoning.Value?DistrictZone(d):0,Commerce=d.FIOEKALDGAE(),Agriculture=d.ONOELHPCIHK(),Effects=effects,Projection=new(effects)};
                if(d.FHEGCDAKJMK!=null)foreach(var instance in d.FHEGCDAKJMK){var def=instance?.POOICJGIGFM;if(def==null)continue;
                    plan.Money+=Math.Max(0,def.GIIPKLLADOL);plan.Food+=Math.Max(0,def.HEMDOBOJALD);plan.MoneyBonus+=def.MOLPEOHMOOH;plan.FoodBonus+=def.MIDGFAILFON;
                }districts[d.Pointer]=plan;
            }
            double goal=GoalBenefit(goals,plan,b);int defense=DefenseShortfall(c,f,b);
            bool feeds=b.HEMDOBOJALD>0||b.MIDGFAILFON>0,required=goals.Buildings.ContainsKey(b.GNBJMIDPNMF);
            int priority=actual.Contains(b.GNBJMIDPNMF)?10:((civic.Security<=0&&b.AFNPFKDFJGN>0)||(civic.Popular<=0&&b.CPPMGBHOPKJ>0))?9:missing.ContainsKey(b.GNBJMIDPNMF)?8:hungry&&feeds?7:required?3:defense>0?3:goal>0?2:1;
            double benefit=defense*500+goal*20+Math.Max(0,b.OKEJELMFEKC)*10;
            var effect=BuildingProfile(b,d.GNBJMIDPNMF,PlotCells(p));var tiles=x.Action.Tiles;
            double structural=plan.Projection.With(effect).Value-plan.Projection.Baseline.Value;
            double score=InvestmentPolicy.Score(priority,benefit+structural,b.EILLIPCJFLD,b.NPELFPKLIKE*b.GPLBPOGEPLO);
            if(double.IsFinite(score)&&double.IsFinite(structural)){
                if(!byDistrict.TryGetValue((d.Pointer,b.Pointer),out var terms))byDistrict[(d.Pointer,b.Pointer)]=terms=ReadParcelTerms(c,plan,b);
                output.Add(MakeLayoutChoice(c,plan,b,p,priority,benefit-goal*20,score,tiles,effect,terms));
            }
        }
    }
    static bool PurchaseLayout(DPEPLODJFLG c,GCABJCKPBLL f,LayoutChoice choice,LayoutIntent intent,LayoutRevision initialRevision,bool checkedInSameCall=false){
        if(choice==null||!CurrentCity(c,f,c.AMPFPDCFKML.LDLIJCDHLGO))return false;
        string owner=f.GOFNAOOIJBI,governor=c.AMPFPDCFKML.LDLIJCDHLGO;var worldAtStart=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
        var best=choice.Building;var spot=choice.Place;var block=choice.District;int priorityBest=choice.Action.Priority,reserve;
        if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=worldAtStart||c.AMPFPDCFKML.FCCCAEMCIEL!=owner||c.AMPFPDCFKML.LDLIJCDHLGO!=governor)return false;
        reserve=LocalReserve(c);
        // ExecuteSavedLayout already checked these synchronously. Keep the final
        // live tile and native acceptance checks directly before payment.
        string commitBlock=checkedInSameCall?null:BuildBlock(c,f,best,reserve);
        if(!checkedInSameCall&&commitBlock==null&&initialRevision.StructureChange(ReadLayoutRevision(c,f)) is string revisionChange)commitBlock="plan-inputs-changed:"+revisionChange;
        if(!checkedInSameCall&&commitBlock==null)commitBlock=CivicBuildBlock(c,best);
        if(commitBlock==null&&!CurrentPlot(c,block,spot,choice.Action.Tiles))commitBlock="parcel-changed-or-occupied";
        if(commitBlock==null&&!spot.CDCOIGLLMGL(best))commitBlock="native-parcel-rejected";
        if(commitBlock!=null){layoutIntents.Remove(c.GNBJMIDPNMF);InvestmentAudit(c,$"build-commit-blocked building={best.GNBJMIDPNMF} district={block.GNBJMIDPNMF} reason={commitBlock} cost={best.EILLIPCJFLD} treasury={f.HEJGKKKAHMB} cityCash={c.AMPFPDCFKML.HEJGKKKAHMB} reserve={reserve}");return false;}
        if(best.GJHNPFMIBAC>0&&SpendableStrategy(f)<best.GJHNPFMIBAC)return false;
        int transfer=InvestmentPolicy.TransferForPurchase(f.HEJGKKKAHMB,c.AMPFPDCFKML.HEJGKKKAHMB,best.EILLIPCJFLD,InvestmentReserve(f),reserve);
        var row=c.AMPFPDCFKML;int treasury=f.HEJGKKKAHMB,cash=row.HEJGKKKAHMB,tech=f.MILFBNOMBDM,strategy=f.LOJDPCMEOKM;
        int count=block.FHEGCDAKJMK?.Count??0;string id=best.GNBJMIDPNMF,blockId=block.GNBJMIDPNMF;
        using var materials=PayMaterials(f,best);if(materials==null)return false;
        bool committed=false;
        try{
            f.HEJGKKKAHMB=treasury-transfer;row.HEJGKKKAHMB=cash+transfer-best.EILLIPCJFLD;
            f.MILFBNOMBDM=tech-Math.Max(0,best.DMOLOMJCFJH);f.LOJDPCMEOKM=strategy-Math.Max(0,best.GJHNPFMIBAC);
            var commandAt=Stopwatch.GetTimestamp();
            RegisterConstruction(c,block,best,spot);
            double nativeMs=(Stopwatch.GetTimestamp()-commandAt)*1000d/Stopwatch.Frequency;
            if(nativeMs>=5)Note($"construction-native city={c.GNBJMIDPNMF} building={id} nativeMs={nativeMs:F2}");
            committed=(block.FHEGCDAKJMK?.Count??0)>count;
            if(!committed)throw new InvalidOperationException("Native construction did not register a building: "+id);
        }finally{
            // Once native registration succeeded, its cost must stay paid even if scene refresh failed.
            if(committed||(block.FHEGCDAKJMK?.Count??0)>count){materials.Committed=true;var cycle=Budget(f);cycle.ConstructionSpent=(int)Math.Min(int.MaxValue,(long)cycle.ConstructionSpent+transfer);}
            if(!committed&&(block.FHEGCDAKJMK?.Count??0)<=count){f.HEJGKKKAHMB=treasury;row.HEJGKKKAHMB=cash;f.MILFBNOMBDM=tech;f.LOJDPCMEOKM=strategy;}
        }
        CommitLayout(c,intent,block,initialRevision);
        BookChange($"build-invest city={c.GNBJMIDPNMF} district={blockId} building={id} priority={priorityBest} cost={best.EILLIPCJFLD} transfer={transfer} cityCash={row.HEJGKKKAHMB}",c);
        return true;
    }

}
