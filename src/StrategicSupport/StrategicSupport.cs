using System;
using System.Collections.Generic;
using System.Diagnostics;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using UnityEngine;

[BepInPlugin("local.heroesvow.strategicsupport","Strategic Support","1.5.53")]
public sealed partial class StrategicSupport:BasePlugin
{
    static ManualLogSource log;
    static ConfigEntry<bool> enabled,support,budget;
    static ConfigEntry<int> reserveCash,cityLimit,foodDays,minUnits;
    static ConfigEntry<float> budgetShare,retain,coverage;
    static bool busy;
    static IntPtr world;
    static readonly Dictionary<string,long> next=new();
    static long nextError;
    [ThreadStatic] static int governorStaffing;
    public override void Load()
    {
        log=Log; ConfigurePerformance(); ConfigureArrivalReports(); ConfigureFamilyProtection();
        enabled=Config.Bind("General","Enabled",true,"Enable strategic support and recruitment funding.");
        support=Config.Bind("Defense","Enabled",true,"Reinforce threatened friendly cities using available regular garrisons.");
        budget=Config.Bind("Recruitment","Enabled",true,"Transfer real treasury funds to eligible AI-managed cities before native recruitment/staffing.");
        reserveCash=Config.Bind("Recruitment","TreasuryReserve",100000,new ConfigDescription("Minimum treasury reserve.",new AcceptableValueRange<int>(0,100000000)));
        budgetShare=Config.Bind("Recruitment","SpareBudgetShare",0.20f,new ConfigDescription("Maximum share of treasury above reserve per transfer.",new AcceptableValueRange<float>(0,0.5f)));
        cityLimit=Config.Bind("Recruitment","TransferLimit",100000,new ConfigDescription("Maximum single city transfer.",new AcceptableValueRange<int>(0,10000000)));
        retain=Config.Bind("Defense","RetainFraction",0.6f,new ConfigDescription("Retain this fraction of source soldiers, including previous support commitments.",new AcceptableValueRange<float>(0.5f,0.9f)));
        minUnits=Config.Bind("Defense","MinimumGarrisonUnits",2,new ConfigDescription("Never send the last garrison units.",new AcceptableValueRange<int>(1,20)));
        coverage=Config.Bind("Defense","ThreatCoverage",1.2f,new ConfigDescription("Target defensive combat power relative to incoming hostile armies.",new AcceptableValueRange<float>(1,2)));
        foodDays=Config.Bind("Defense","FoodDays",60,new ConfigDescription("Native supply target for a support army.",new AcceptableValueRange<int>(30,150)));
        ConfigureOffense(); ConfigureAdministration(); ConfigureStatecraft(); ConfigureBattle(); ConfigureSupply(); ConfigureInvestment(); ConfigureRecruitmentQuality(); ConfigureGarrisonBalance();
        var h=new Harmony("local.heroesvow.strategicsupport");
        HarmonyMethod H(string n)=>new HarmonyMethod(typeof(StrategicSupport),n);
        try {
            CityTriggerScope.Hook(h); DailyFoodScope.Hook(h); ArmyTransferScope.Hook(h); HookNativeMarchLifecycle(h); HookConvoyAudit(h); HookPhysicalSupply(h); HookDefenseSupply(h); HookArrivalReports(h); HookManualOrders(h); HookFamilyProtection(h); HookParcelPool(h); HookOffense(h); HookAdministration(h); HookBattle(h); HookFoodAudit(h); HookInvestment(h);
            h.Patch(AccessTools.Method(typeof(MKDMPIHLAFE),"NKJNCKCGDIA"),postfix:H(nameof(AfterPlan)));
            h.Patch(AccessTools.Method(typeof(MKDMPIHLAFE),"KOHFPFADOEF"),prefix:H(nameof(BeginStaff)),finalizer:H(nameof(EndStaff)));
            h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"KOHFPFADOEF"),prefix:H(nameof(BeforeStaff)));
            h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"NCDCKAFIKBL"),prefix:H(nameof(BeforeRecruit)));
            h.Patch(AccessTools.Method(typeof(GCABJCKPBLL),"JNDBAMKPNIC"),prefix:H(nameof(BeforeRelationChange)));
            HookRecruitmentQuality(h); HookOfficerSelection(h); StartWorkScheduler();
        } catch(Exception e) {Note("STARTUP FAILED "+e);h.UnpatchSelf();throw;}
        Note("Strategic Support 1.5.53 loaded; build=compat27134488-r197; player strategy reserve and session action journal; responsive home defense and provisioned attacks; revision-checked renewal scans; indexed recruitment missions, bounded warm route checks and shared construction reads; garrison food preflight and bounded layout comparison; reuse observed native support march; live support placement check, governor research slices, allied decision audit; scoped battle admission, stable hunt staging, local provisioning and incremental construction; third-party city order handoff, return recovery, split departure protection and shared planning; local raider defense budget, shared donor review and bounded layout completion; split preflight, single recruitment census, incremental layout scoring and joint source screening; power-based resumption and committed relief; allied regular battle relief; six-city muster up to 40 days; allied interception and surplus cargo; fresh pooled assembly dates reset before approval; provisioned reinforcement transit and city-trigger retirement scoped to native callback; changed-diplomacy arrival transfers to support or physical return; native startup-safe joint approval; event-only reinforcement resource handoff and defender supply reasons; native child-based joint assembly and siege city convoy separation with bounded forecast, arrival-only native deposit and no duplicate cargo; native deferred transport bootstrap preserves tagged battlefield destination; starvation casualty forecasts never veto living-army food replenishment; native food convoys debit on departure and deliver only at physical arrival, saved cargo survives reload, interrupted missions return physically; malformed zero-date targetless assembly recovers at origin after two simulation days with manual and normal orders protected; food demand integrates committed reinforcement arrival and pending cargo; request deadline includes route, cadence and safety buffer; actual remaining convoy route defines transit ETA; recruitment reads scoped to one synchronous native selection; city agenda metrics lazy; supply routes retain advisory rank during bounded priority refresh with fresh commit validation; supply pending and resource observations logged; interception end owns recovery before cleanup; targetless stalled waypoints monitored; safe interior reserves 10 percent and one unit; native placement ordered before agent activation; retiring battle transfers travelling reinforcements before native target clearing; original front retained across corridor breakthrough; valid native post-assembly defense remains native; coordinate relief ownership shared with daily orphan sweep; departing soldiers excluded from home food reserve; target rejection diagnostics separated; existing expedition no longer monopolizes source city; reserved troops, officers, home defense and supply checks retained; native departure waits for cooperative group approval; bounded three-city physical offensive rendezvous with saved intent, risk-based home reserves and combat-power admission; direct confirmation captures newly registered regular armies before delayed departure; observed relief forecasts stop both casualty rates at the shared confidence limit; depleted or insufficient return provisions use native field dismissal; native daily orphan selection recognizes active non-city orders; captured-objective handoff retained; appointed NPC districts only for civic AI/officer transfers/automatic awards; cross-governor same-faction staffing enabled; player mayor/governor cities excluded; direct cities receive aid without automatic troop exports; mixed survivors disband after 3 days or up to 6 for local defense; attacked city owner distinguishes invading relief from defending relief; strict own/allied attack purpose before native interception, scoped field dismissal recovery; native-order whole-group return capacity planning; event-driven defense handoff, local defender retention and allied interception purpose; native wall socket registration and legacy zero-progress recovery; ready construction has a separate bounded execution share; corridor-aware support and bounded breakthrough planning; editor compatibility r125 retained; independent cached construction, background layout, research, maintenance and goal redevelopment; family protection, native construction time, costs, goal placement and civic safety retained.");
    }
    static void Error(Exception e){if(Environment.TickCount64<nextError)return;nextError=Environment.TickCount64+30000;Note("ERROR "+e);log.LogWarning(e.ToString());}
    static bool Ready()
    {
        if(!enabled.Value || FDJBDOAONLG.MLPIBOOODNN==null || AKPDLMELHJO.GLCKKGJNMFO==null)return false;
        var p=AKPDLMELHJO.GLCKKGJNMFO.Pointer;
        if(world!=p){world=p;ClearActivity();abandonedAssemblies.Clear();ResetManualOrders();ResetWork();ResetDefense();occupations.Clear();huntOrders.Clear();standoffs.Clear();failedIntercepts.Clear();campaignGoals.Clear();capacityOrders.Clear();ResetOffense();cargoOutcomes.Clear();retiredCargo.Clear();expiredCargo.Clear();ResetCoordination();next.Clear();budgets.Clear();remodelJobs.Clear();economyCursors.Clear();layoutIntents.Clear();statecraftDays.Clear();ResetBattleState();}
        return true;
    }
    static bool Eligible(DPEPLODJFLG c,out GCABJCKPBLL f)
        =>Eligibility(c,out f)==null;
    static string Eligibility(DPEPLODJFLG c,out GCABJCKPBLL f)
    {
        var blocked=JurisdictionBlock(c,out f);if(blocked!=null)return blocked;
        return c.LFCDPHOEDCB(true)?null:"native-city-management-disabled";
    }

    static bool Gate(string key,int seconds)
    {
        long now=Environment.TickCount64;
        if(next.TryGetValue(key,out long until)&&now<until)return false;
        next[key]=now+seconds*1000L;return true;
    }
    static void BeginStaff(out int __state){__state=governorStaffing;governorStaffing++;}
    static void EndStaff(int __state){governorStaffing=__state;}
    static void BeforeStaff(DPEPLODJFLG __instance){if(governorStaffing>0)Fund(__instance,true);}
    static void BeforeRecruit(DPEPLODJFLG __instance,bool __0){if(!__0)Fund(__instance,false);}
    static void Fund(DPEPLODJFLG c,bool staffing)
    {
        if(busy)return;
        try {
            if(!Ready() || !budget.Value || !Eligible(c,out var f))return;
            var row=c.AMPFPDCFKML; var armies=row.PBJLDMLAPFH;if(armies==null || row.DNNLCFGBLNI<=0)return;
            // Already-funded cities need no global reserve or order traversal.
            long cost=Math.Max(0,c.DPEMKCJJGIM(false));
            long desired=staffing ? Math.Max(50001, cost*3) : cost*3;
            if(row.HEJGKKKAHMB>=desired)return;
            bool need=staffing && armies.Count<c.PADAAGAGELK();
            if(!need)foreach(var a in armies)if(a!=null && a.NDCPPOJGCEL && a.DHBNHNDIDNB && a.CMHBAAEHCPF<LAOCCPECILG.ELJOEEEBFDI){need=true;break;}
            if(!need)return;
            int amount=StrategyPolicy.Transfer(f.HEJGKKKAHMB,row.HEJGKKKAHMB,desired,Math.Max(reserveCash.Value,SharedReserve(f)),1,Budget(f).RecruitmentCap);
            if(amount<=0 || !AIGate("fund:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,10))return;
            int treasury=f.HEJGKKKAHMB, cash=row.HEJGKKKAHMB;
            // Data setters prevent the income-multiplier mod treating a transfer as new income.
            // Both balances are committed on the game thread before native spending resumes.
            f.HEJGKKKAHMB=treasury-amount;
            try {row.HEJGKKKAHMB=cash+amount;} catch {f.HEJGKKKAHMB=treasury;throw;}
            Report($"fund city={c.GNBJMIDPNMF} faction={f.GOFNAOOIJBI} amount={amount} treasury={treasury}->{f.HEJGKKKAHMB} cityCash={cash}->{row.HEJGKKKAHMB}",()=>Civil(c,"국고 지원","모병 자금 +"+JNum(amount)));
        } catch(Exception e){Error(e);}
    }
    // Native relation deltas are between distinct factions. There is no self entry.
    static bool BeforeRelationChange(GCABJCKPBLL __instance,string __0)
        =>enabled?.Value!=true || string.IsNullOrEmpty(__0) || __instance==null || __instance.GOFNAOOIJBI!=__0;
    static bool War(GCABJCKPBLL faction,string other)=>!string.IsNullOrEmpty(other) && faction!=null && faction.GOFNAOOIJBI!=other && faction.LJLGEILIFKP!=null
        && faction.LJLGEILIFKP.TryGetValue(other,out var rel)&&rel!=null&&rel.PAEABACMIMN==EENMIPKGEJO.War;
    static int Power(DPEPLODJFLG city){return Math.Max(0,city.KCDPGJMNHBD(0,false,1f,out int count));}
    // OAFNPOJFFJI's native roster filter checks headcount, not NDCPPOJGCEL.
    // Keep explicit busy-state and live-team reservation guards at our callers.
    static bool Available(KABCPBBBEHB a)=>a!=null&&!ManualProtected(a)&&a.CMHBAAEHCPF>=100&&a.CMHBAAEHCPF>LAOCCPECILG.ELJOEEEBFDI*.4
        &&(a.HBNILBFAPJA==LGEJGPLIEHN.None||a.HBNILBFAPJA==LGEJGPLIEHN.Supplement||a.HBNILBFAPJA==LGEJGPLIEHN.Train);
    static List<DPEPLODJFLG> Neighbours(DPEPLODJFLG target,string faction)
    {
        var result=new List<DPEPLODJFLG>();var seen=new HashSet<string>{target.GNBJMIDPNMF};
        var frontier=new List<DPEPLODJFLG>{target};
        for(int hop=0;hop<2;hop++){
            var following=new List<DPEPLODJFLG>();
            foreach(var c in frontier){if(c.PPDFGFECLKN==null)continue;foreach(var n in c.PPDFGFECLKN)
                if(n?.AMPFPDCFKML?.FCCCAEMCIEL==faction&&seen.Add(n.GNBJMIDPNMF)){result.Add(n);following.Add(n);}}
            frontier=following;
        }
        return result;
    }
    static void AfterPlan(MKDMPIHLAFE __instance)
    {
        AfterGovernorEconomy(__instance);
        try { if(Ready()&&__instance!=null&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(__instance.FCCCAEMCIEL,out var f)) {
            if(schedulerOnline)ScheduleRegularDefense(f);
            else if(AIGate("defense-evaluation:"+f.GOFNAOOIJBI,f.GOFNAOOIJBI,2))foreach(var phase in DefenseSteps(f)){}
        }} catch(Exception e){Error(e);}
    }
}
