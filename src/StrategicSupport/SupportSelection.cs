using System;
using System.Collections.Generic;

public sealed partial class StrategicSupport
{
    static bool DirectDistrict(DPEPLODJFLG c)=>c?.AMPFPDCFKML!=null&&!string.IsNullOrEmpty(ManualFaction)&&c.AMPFPDCFKML.FCCCAEMCIEL==ManualFaction&&JurisdictionBlock(c,out _)!=null;
    static bool ViableSource(DPEPLODJFLG c,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved)=>SupportSourceBlock(c,teams,reserved)==null;
    static string SupportSourceBlock(DPEPLODJFLG c,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved)=>SupportSourceRules(c,teams,reserved,false);
    static string SupportSourceRules(DPEPLODJFLG c,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved,bool urgent){
        if(DirectDistrict(c))return "direct-source";if(!DistributionCity(c,out var f))return "no-faction-record";if(c.NPKOEOFGNCK())return "source-under-attack";
        foreach(var t in teams)if((t.m_targetCity==c.GNBJMIDPNMF&&War(f,t.m_belongPower))||t.m_warInfo?.OMPCBHNDCGN?.GNBJMIDPNMF==c.GNBJMIDPNMF)return "source-under-attack";
        var troops=c.AMPFPDCFKML.PBJLDMLAPFH;if(troops==null)return "no-troop-roster";
        long total=0;int home=0,ready=0;
        foreach(var a in troops)if(a!=null&&!reserved.Contains(a.Pointer)){total+=Math.Max(0,a.CMHBAAEHCPF);if(a.CMHBAAEHCPF>0)home++;if(Available(a))ready++;}
        if(ready==0)return "no-ready-units";if(home<=(urgent?1:HomeUnitFloor(c,f)))return "minimum-garrison";
        return c.AMPFPDCFKML.CJOMACINGIP>=total*5?null:"source-food-reserve";
    }
    [ThreadStatic] static HashSet<int> battleOriginalReserveExclusions;
    [ThreadStatic] static HashSet<string> generatingHomeOfficers;
    [ThreadStatic] static IntPtr generatingHomeCity;
    [ThreadStatic] static int generatingOfficerPoolLimit;
    [ThreadStatic] static int capacityTransferLimit;
    [ThreadStatic] static int supportDestinationSlots;
    [ThreadStatic] static long alliedMarchLimit;
    [ThreadStatic] static int capacityTransferFoodDays;
    [ThreadStatic] static long backfillSoldierGoal,backfillPowerGoal;
    static bool CountsAsSupportCommitment(Wo_DeployTeamCtrl t)=>offenseGenerating||battleOriginalReserveExclusions==null||!battleOriginalReserveExclusions.Contains(t.m_id);
    // A native generator consumes a temporary candidate view synchronously. The
    // authoritative city roster is restored BEFORE activation, dismissal or travel.
    // No troop status, ownership, money or soldier count is edited to make it legal.
    static Wo_DeployTeamCtrl GenerateSupport(DPEPLODJFLG city,int requested,
        List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved)
    {
        return AssembleMission(city,requested,teams,reserved,false);
    }
    [ThreadStatic] static bool noExportableGroup;
    static Wo_DeployTeamCtrl AssembleMission(DPEPLODJFLG city,int requested,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved,bool hunt){
        supportGenerationFailure=null;supportGenerationCreated=false;noExportableGroup=false;
        var previous=transactionWaves;transactionWaves=new();
        long start=System.Diagnostics.Stopwatch.GetTimestamp(),alloc=GC.GetAllocatedBytesForCurrentThread();int collections=GC.CollectionCount(0);
        try{return GenerateSupportCore(city,requested,teams,reserved,hunt);}
        finally{
            transactionWaves=previous;
            double elapsed=(System.Diagnostics.Stopwatch.GetTimestamp()-start)*1000d/System.Diagnostics.Stopwatch.Frequency;
            if(elapsed>=8)Note($"assembly-profile city={city?.GNBJMIDPNMF} attack={offenseGenerating} hunt={hunt} joint={capacityTransferFoodDays>0} created={supportGenerationCreated} ms={elapsed:F2} allocated={GC.GetAllocatedBytesForCurrentThread()-alloc} collections={GC.CollectionCount(0)-collections}");
        }
    }
    static Wo_DeployTeamCtrl GenerateSupportCore(DPEPLODJFLG city,int requested,
        List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved,bool hunt)
    {
        Wo_DeployTeamCtrl Fail(string reason){supportGenerationFailure=reason;if(Gate("assembly-block:"+city.GNBJMIDPNMF+":"+reason.Split(' ')[0],30))Note($"assembly-block city={city.GNBJMIDPNMF} faction={city.AMPFPDCFKML?.FCCCAEMCIEL} purpose={(capacityTransferLimit>0?"capacity-transfer":offenseGenerating?"attack":rebalancing?"officer-transfer":"support")} reason={reason}");return null;}
        if(DirectDistrict(city))return Fail("direct-source");GCABJCKPBLL faction;if(!(offenseGenerating?Eligible(city,out faction):DistributionCity(city,out faction)))return Fail("source-not-authorized");
        if(!hunt&&(offenseGenerating||rebalancing||capacityTransferLimit>0)&&CoverPlanning(faction.GOFNAOOIJBI))return Fail("regional-cover-planning");
        NormalizeTroopReferences(city);
        var row=city.AMPFPDCFKML;var original=row.PBJLDMLAPFH;
        string sourceFaction=row.FCCCAEMCIEL,sourceGovernor=row.LDLIJCDHLGO;
        if(original==null)return Fail("no-roster");
        bool urgent=EmergencyFor(city)&&!offenseGenerating&&!rebalancing&&capacityTransferLimit==0;
        int minimumUnits=urgent?1:HomeUnitFloor(city,faction);
        var officers=urgent?emergencyContext.Officers??HomeOfficers(city,teams):HomeOfficers(city,teams);
        if(urgent)emergencyContext.Officers=null;int keepOfficers=hunt?Math.Max(1,(officers.Count+2)/3):urgent?Math.Max(1,(officers.Count+3)/4):Math.Max(2,(officers.Count+2)/3);
        if(officers.Count<=keepOfficers)return Fail($"home-command home={officers.Count} keep={keepOfficers}");
        // EmergencyBaseline replaces the border estimate below. Keep the live
        // invasion veto without calculating discarded neighbour routes.
        long border=0;
        if(urgent){
            foreach(var t in teams)if(t&&(t.m_targetCity==city.GNBJMIDPNMF||t.m_warInfo?.OMPCBHNDCGN?.GNBJMIDPNMF==city.GNBJMIDPNMF)&&War(faction,t.m_belongPower))return Fail("incoming-attack");
        }else border=hunt?HuntDefenseFloor(city,faction,teams):offenseGenerating?AttackBorderWithRoster(city,faction,teams,reserved):BorderThreatWithRoster(city,faction,teams,reserved);
        if(border==long.MaxValue)return Fail("incoming-attack");
        var combat=new Dictionary<IntPtr,int>();long homeCombat=0,awayCombat=0;
        var candidates=new List<KABCPBBBEHB>();var home=new HashSet<IntPtr>();long total=0,away=0,rosterSoldiers=0;int homeUnits=0;
        foreach(var a in original){
            if(a==null)continue;if(!home.Add(a.Pointer))return Fail("duplicate-native-unit");
            // A troop already in a live team cannot also count as home protection.
            int men=Math.Max(0,a.CMHBAAEHCPF);rosterSoldiers+=men;
            if(reserved.Contains(a.Pointer))continue;
            total+=men;if(men>0)homeUnits++;
            int value=Math.Max(0,a.KCDPGJMNHBD());combat[a.Pointer]=value;homeCombat+=value;
            if(Available(a))candidates.Add(a);
        }
        foreach(var t in teams)if(t.m_belongPower==row.FCCCAEMCIEL&&t.m_assembleCity==city.GNBJMIDPNMF&&CountsAsSupportCommitment(t))
        {   away+=Math.Max(0,t.GetSoldierNum(false));
            if(t.m_dicDeployArmy!=null)foreach(var group in t.m_dicDeployArmy)if(group.Value!=null)foreach(var a in group.Value)if(a!=null)awayCombat+=Math.Max(0,a.KCDPGJMNHBD());
        }
        double retention=urgent?0:offenseGenerating?Retention(city,faction):SupportRetention(city,faction);
        long keep=capacityTransferLimit>0?0:(long)Math.Ceiling((total+away)*retention);
        long budget=Math.Max(0,total-keep);
        if(urgent){
            var baseline=EmergencyBaseline(city,emergencyContext.War,teams,total,homeCombat);emergencyContext.Budget=baseline;
            double fraction=EmergencyFraction(city,faction,teams,emergencyContext.Eta);
            // At a threatened friendly city, retain combat power and a physical
            // garrison without rejecting a whole unit solely for its headcount.
            double menFraction=emergencyContext.HomeDefense&&emergencyContext.War!=null&&fraction<.6?Math.Min(.2,fraction):fraction;
            keep=(long)Math.Ceiling(baseline.Soldiers*menFraction);budget=Math.Max(0,total-keep);
            border=(long)Math.Ceiling(baseline.Power*fraction);
            if(Gate("emergency-budget:"+city.GNBJMIDPNMF,5))Note($"emergency-support-budget city={city.GNBJMIDPNMF} battle={emergencyContext.War?.DJCAONNAOAG??"incoming-march"} homeSoldiers={total} baselineSoldiers={baseline.Soldiers} awaySoldiers={away} keepSoldiers={keep} fraction={fraction:F2} soldierFraction={menFraction:F2} homeDefense={emergencyContext.HomeDefense} homeRaw={homeCombat} baselineRaw={baseline.Power} keepRaw={border} minimumUnits={minimumUnits} keepOfficers={keepOfficers} mode=support-priority");
        }
        long originalBorder=border;long coverPower=0,coverSoldiers=0,coverBaseline=0,coverBaselineSoldiers=0;
        if(coverOrders.Count>0&&!offenseGenerating&&!rebalancing&&capacityTransferLimit==0)RegionalCoverCredit(city,faction,teams,out coverPower,out coverSoldiers,out coverBaseline,out coverBaselineSoldiers);
        if(coverPower>0){
            border=Math.Max(0,Math.Min(border,coverBaseline)-coverPower);
            if(urgent){border=Math.Max(border,(long)Math.Ceiling(emergencyContext.Budget.Power*.2));keep=Math.Max((long)Math.Ceiling(emergencyContext.Budget.Soldiers*.2),Math.Max(0,keep-coverSoldiers));}
            else keep=Math.Max(keep,Math.Max(0,coverBaselineSoldiers-coverSoldiers));budget=Math.Max(0,total-keep);
        }
        long keepCombat=urgent||capacityTransferLimit>0?border:Math.Max(border,(long)Math.Ceiling((homeCombat+awayCombat)*retention));
        long combatBudget=Math.Max(0,homeCombat-keepCombat);
        if(alliedMarchLimit>0)budget=Math.Min(budget,alliedMarchLimit);
        int slots=Math.Max(0,homeUnits-minimumUnits);
        if(rebalancing)slots=Math.Min(1,slots);
        if(capacityTransferLimit>0)slots=Math.Min(capacityTransferLimit,slots);
        if(supportDestinationSlots>0)slots=Math.Min(supportDestinationSlots,slots);
        noExportableGroup=slots==0||budget<100;
        if(slots==0||budget<100||capacityTransferLimit==0&&row.CJOMACINGIP<total*5)return Fail($"home-reserve slots={slots} soldierBudget={budget} cityFood={row.CJOMACINGIP} foodFloor={total*5}");
        candidates.Sort((a,b)=>b.CMHBAAEHCPF.CompareTo(a.CMHBAAEHCPF));
        var selected=new Il2CppSystem.Collections.Generic.List<KABCPBBBEHB>();
        long pickedSoldiers=0,pickedPower=0;
        foreach(var a in candidates){if(selected.Count>=slots||(backfillSoldierGoal>0&&backfillPowerGoal>0&&pickedSoldiers>=backfillSoldierGoal&&pickedPower>=backfillPowerGoal))break;if(a.CMHBAAEHCPF>budget||combat[a.Pointer]<=0||combat[a.Pointer]>combatBudget)continue;
            if(coverPower>0){
                long remaining=homeCombat-pickedPower-combat[a.Pointer];
                RegionalCoverCreditForHome(city,faction,teams,remaining,out long timely,out long timelyMen,out long baselineRaw,out long baselineMen);
                if(timely<=0||remaining+timely<baselineRaw||total-pickedSoldiers-a.CMHBAAEHCPF+timelyMen<baselineMen)continue;
            }
            selected.Add(a);budget-=a.CMHBAAEHCPF;combatBudget-=combat[a.Pointer];pickedSoldiers+=a.CMHBAAEHCPF;pickedPower+=combat[a.Pointer];}
        if(selected.Count==0)noExportableGroup=true;
        if(selected.Count==0)return Fail($"no-selectable-unit ready={candidates.Count} selected={selected.Count} homePower={homeCombat} border={border} keptPower={keepCombat} freePower={combatBudget}");
        // Native selection can only send a subset. Even a fully provisioned
        // army cannot cover a shortfall in the remaining garrison reserve.
        if(offenseGenerating&&!hunt){
            long floor=AttackReserveFood(city,faction,rosterSoldiers-pickedSoldiers);
            long available=(long)row.CJOMACINGIP-ReservedFood(city.GNBJMIDPNMF);
            if(available<floor){
                if(Gate("attack-food-preflight:"+city.GNBJMIDPNMF,10))Note($"attack-food-preflight city={city.GNBJMIDPNMF} available={available} minimumFloor={floor} selected={pickedSoldiers} joint={capacityTransferFoodDays>0}");
                return Fail("garrison-food-preflight");
            }
        }
        Wo_DeployTeamCtrl team=null;
        var observed=offenseGenerating&&requested==int.MaxValue?FormationRoster(city,reserved,officers):default;
        // Non-battle defense and backfill use the same native generator but
        // bypass the battle planner. Never allocate a team at a missing mesh.
        if(!SupportPlacementReady(city,null))return Fail("placement-unavailable");
        var previousOfficers=generatingHomeOfficers;var previousCity=generatingHomeCity;int previousLimit=generatingOfficerPoolLimit;
        try {
            generatingHomeOfficers=officers;generatingHomeCity=city.Pointer;
            // Native OAFNPOJFFJI(...,false,false) keeps its last eligible
            // officer home. Bound the pool before allocation, rather than
            // rejecting the whole assembled army for using too many officers.
            generatingOfficerPoolLimit=officers.Count-keepOfficers+1;
            row.PBJLDMLAPFH=selected;
            long nativeStart=System.Diagnostics.Stopwatch.GetTimestamp();
            team=TimedAI(faction,"support-native-generator",()=>city.OAFNPOJFFJI(0,Math.Max(1,requested),capacityTransferFoodDays>0?capacityTransferFoodDays:foodDays.Value,false,false));
            double nativeMs=(System.Diagnostics.Stopwatch.GetTimestamp()-nativeStart)*1000d/System.Diagnostics.Stopwatch.Frequency;
            if(nativeMs>=8)Note($"assembly-native-slow city={city.GNBJMIDPNMF} team={team?.m_id} ms={nativeMs:F2}");
        }finally {row.PBJLDMLAPFH=original;generatingHomeOfficers=previousOfficers;generatingHomeCity=previousCity;generatingOfficerPoolLimit=previousLimit;transactionWaves?.Clear();}
        if(!team)return Fail($"native-generator-empty selected={selected.Count} requested={requested} homeOfficers={officers.Count}");
        supportGenerationCreated=true;
        bool valid=!DirectDistrict(city)&&row.FCCCAEMCIEL==sourceFaction&&row.LDLIJCDHLGO==sourceGovernor&&team.m_belongPower==sourceFaction
            &&!team.IncludePlayer()&&!team.m_isPrivate&&team.m_listHero!=null&&team.m_listHero.Count>0&&team.m_dicDeployArmy!=null;
        var sentOfficers=new HashSet<string>();
        if(valid)foreach(var h in team.m_listHero)if(h==null||h.NJGELJHBCOF||h.AMPFPDCFKML?.GDOGLAMADHM!=city.GNBJMIDPNMF||!officers.Contains(h.GNBJMIDPNMF)||!sentOfficers.Add(h.GNBJMIDPNMF)||FDJBDOAONLG.MFIFIONMACH?.Contains(h.GNBJMIDPNMF)==true){valid=false;break;}
        if(officers.Count-sentOfficers.Count<keepOfficers)valid=false;
        var ids=new HashSet<IntPtr>();long sent=0;
        if(valid)foreach(var group in team.m_dicDeployArmy){if(group.Value==null){valid=false;break;}foreach(var a in group.Value){
            if(!Available(a)||reserved.Contains(a.Pointer)||!original.Contains(a)||!selected.Contains(a)||!ids.Add(a.Pointer)){valid=false;break;}
            sent+=a.CMHBAAEHCPF;
        }}
        long sentCombat=0;foreach(var id in ids)if(combat.TryGetValue(id,out int value))sentCombat+=value;
        if(ids.Count==0||homeUnits-ids.Count<minimumUnits||total-sent<keep||homeCombat-sentCombat<keepCombat)valid=false;
        if(valid&&coverPower>0){
            RegionalCoverCreditForHome(city,faction,teams,homeCombat-sentCombat,out long timely,out long timelyMen,out long baselineRaw,out long baselineMen);
            if(timely<=0||homeCombat-sentCombat+timely<baselineRaw||total-sent+timelyMen<baselineMen)valid=false;
        }
        if(!valid){DismissSupport(team);return Fail($"native-result-invalid sentUnits={ids.Count} sentOfficers={sentOfficers.Count} keptOfficers={officers.Count-sentOfficers.Count} sentPower={sentCombat} keptPower={homeCombat-sentCombat} requiredKeep={keepCombat}");}
        if(observed.Shape!=null)RecordFormation(city,hunt,observed,team.GetCombatVal());
        // GetOne reuses a recycled host without clearing m_startAssembleDay.
        // Only this freshly generated, validated nomination is safe to reset:
        // every selected unit is still available in its authoritative home roster.
        // Existing armies and native children never pass through this boundary.
        if(team.m_deployState==BCLMBKEEEMG.Assemble&&(team.m_listAssemblyCtrl?.Count??0)==0&&team.m_warInfo==null&&team.m_targetWarInfo==null)
            team.m_startAssembleDay=0;
        if(Gate("assembly-command:"+city.GNBJMIDPNMF,15))Note($"assembly-command city={city.GNBJMIDPNMF} team={team.m_id} purpose={(offenseGenerating?"attack":"support")} requestedPower={requested} actualAdjusted={team.GetCombatVal()} homeOfficers={officers.Count} keepOfficers={keepOfficers} selectedUnits={selected.Count} selectedSoldiers={pickedSoldiers} selectedRawPower={pickedPower} sentUnits={ids.Count} sentOfficers={sentOfficers.Count} sentSoldiers={sent} unselectedSoldiers={total-pickedSoldiers} unassignedSelectedSoldiers={pickedSoldiers-sent} nativeCommandCaps=true transportFallback=false");
        if(urgent){
            if(IncomingHostile(city,faction)||city.NPKOEOFGNCK()){DismissSupport(team);return Fail("emergency-source-invaded-during-assembly");}
            if(!DistributionCity(city,out var currentOwner)||currentOwner.Pointer!=faction.Pointer){DismissSupport(team);return Fail("emergency-ownership-changed-during-assembly");}
            emergencyContext.Budget.Sent.Add(team.m_id);
        }
        if(coverPower>0&&homeCombat-sentCombat<originalBorder)TrackReliefLoan(team,city,coverBaseline,coverBaselineSoldiers);
        return team;
    }
    static bool CanGate(string key)=>!next.TryGetValue(key,out long until)||Environment.TickCount64>=until;
    // No city-wide time lock: live troop/officer reservations and source reserves
    // govern consecutive orders, including emergency support after redistribution.
}
