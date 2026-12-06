using System;
using System.Linq;
using HarmonyLib;

public sealed partial class StrategicSupport
{
    sealed class TeamRefreshScope
    {
        public GCABJCKPBLL Faction;
        public Il2CppSystem.Collections.Generic.List<Wo_DeployTeamCtrl> Original,Filtered,Responses,FilteredResponses;
    }
    // Native FCNNKGDJPKG assigns m_responseTeam independently of
    // m_responseToPlayer. StartDeploy can camp before its next native decision.
    // That gap is still owned by native defense, not an orphan to redistribute.
    static bool NativeDefensePending(Wo_DeployTeamCtrl t){
        if(!t||t.m_isPrivate||t.IncludePlayer()||ManualProtected(t)||t.m_warInfo!=null||t.m_targetWarInfo!=null
            ||t.m_isEnterCity||!string.IsNullOrEmpty(t.m_targetCity)||OtherCampaignOrder(t)
            ||defenseOrders.ContainsKey(t.Pointer)||coverOrders.ContainsKey(t.Pointer)||missions.ContainsKey(t.Pointer)||fieldReliefOrders.ContainsKey(t.Pointer))return false;
        var enemy=t.m_responseTeam;
        return enemy&&enemy.Pointer!=t.Pointer&&JCCFMNEPIHL.NHMPIFHGAEK!=null
            &&JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(enemy.m_id,out var live)&&live&&live.Pointer==enemy.Pointer
            &&InterceptRelevant(t,enemy,out _);
    }
    static string TrackedReliefPurpose(Wo_DeployTeamCtrl t){
        bool OwnCity(string id)=>!string.IsNullOrEmpty(id)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(id,out var c)&&c?.AMPFPDCFKML?.FCCCAEMCIEL==t.m_belongPower;
        if(defenseOrders.TryGetValue(t.Pointer,out var d)&&SameDefense(d)&&OwnCity(d.Target)
            &&!OtherCampaignOrder(t)&&(string.IsNullOrEmpty(t.m_targetCity)||t.m_targetCity==d.Target))return "city-defense";
        if(coverOrders.TryGetValue(t.Pointer,out var c)&&ValidCover(c)&&OwnCity(c.Target))return "regional-cover";
        return null;
    }
    static bool HasDirectedMovement(Wo_DeployTeamCtrl t)
    {
        if(JointOperationOwned(t)||t.m_isEnterCity||t.m_targetWarInfo!=null||OtherCampaignOrder(t))return true;
        if(missions.TryGetValue(t.Pointer,out var mission)&&ValidMission(mission))return true;
        if(TrackedReliefPurpose(t)!=null||NativeDefensePending(t))return true;
        if(capacityOrders.TryGetValue(t.Pointer,out var capacity)&&capacity.Id==t.m_id&&capacity.Faction==t.m_belongPower&&capacity.Target==t.m_targetCity)return true;
        return campaignGoals.TryGetValue(t.Pointer,out var campaign)&&campaign.Id==t.m_id&&campaign.Faction==t.m_belongPower
            &&((campaign.ReliefHandoff&&SameCamp(t,campaign))||(campaign.Ordered
            &&(campaign.OrderTarget==t.m_targetCity||(campaign.Staging&&string.IsNullOrEmpty(t.m_targetCity)))));
    }
    static void BeforeNativeTeamRefresh(GCABJCKPBLL __instance,out TeamRefreshScope __state)
    {
        __state=null;if(!Ready()||__instance?.JNOICMKBPII==null)return;
        var original=__instance.JNOICMKBPII;
        var filtered=new Il2CppSystem.Collections.Generic.List<Wo_DeployTeamCtrl>();
        foreach(var t in original.ToArray()){
            if(!t||ManualProtected(t)||JointOperationOwned(t))continue;
            if(t.m_deployState!=BCLMBKEEEMG.Expedition){filtered.Add(t);continue;}
            bool valid=!string.IsNullOrEmpty(t.m_targetCity)&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_targetCity,out var city)&&city!=null;
            bool directed=HasDirectedMovement(t);
            if(valid&&!directed){filtered.Add(t);continue;}
            if(Gate("native-team-order:"+t.m_id,30))Note($"native-team-order-preserved team={t.m_id} faction={t.m_belongPower} city={t.m_targetCity} entry={t.m_isEnterCity} targetWar={t.m_targetWarInfo!=null} path={t.m_listMovePos?.Count} reason={(directed?"explicit-order":"empty-or-invalid-city")} nativeRetargetSkipped=true");
            // Coordinate-only movement remains valid. Only truly orphaned teams
            // enter the normal daily recovery queue; never invent a city key.
            if(!valid&&!directed&&CampIdle(t))AfterCampaignDay(t);
        }
        // GMHBKALIEDM's first loop assumes every marching team has a city key and
        // calls MoveToDes(pos,true,true). ClearTarget(true) preserves the key but
        // clears m_isEnterCity and all war/army orders. Filter only that loop;
        // Its SECOND loop also calls SetAttackTarget, clearing entry/war orders,
        // and sets responseToPlayer=true when responseTeam is null. A cancelled
        // pursuit must not be resurrected merely because it remains in that list.
        __state=new(){Faction=__instance,Original=original,Filtered=filtered};
        __instance.JNOICMKBPII=filtered;
        if(__instance.LOKCAJFAAAI!=null){
            __state.Responses=__instance.LOKCAJFAAAI;
            __state.FilteredResponses=new();
            foreach(var t in __state.Responses.ToArray())if(NativeResponseRefreshAllowed(t))__state.FilteredResponses.Add(t);
            __instance.LOKCAJFAAAI=__state.FilteredResponses;
        }
    }
    static void AfterNativeTeamRefresh(TeamRefreshScope __state)
    {
        if(__state?.Faction!=null&&__state.Faction.JNOICMKBPII?.Pointer==__state.Filtered?.Pointer)
            __state.Faction.JNOICMKBPII=__state.Original;
        if(__state?.Faction!=null&&__state.FilteredResponses!=null&&__state.Faction.LOKCAJFAAAI?.Pointer==__state.FilteredResponses.Pointer)
            __state.Faction.LOKCAJFAAAI=__state.Responses;
    }

    static bool NativeResponseRefreshAllowed(Wo_DeployTeamCtrl t){
        if(!t||ManualProtected(t)||JointOperationOwned(t))return false;
        if(t.m_isPrivate||t.IncludePlayer())return true;
        RepairOrphanResponse(t);
        if(!t.m_responseToPlayer)return false;
        if(t.m_responseTeam&&!InterceptRelevant(t,t.m_responseTeam,out _))return false;
        if(t.m_warInfo!=null||t.m_targetWarInfo!=null||t.m_isEnterCity||!string.IsNullOrEmpty(t.m_targetCity)||!string.IsNullOrEmpty(t.m_targetCamp)||t.m_mergeTarget||t.m_targetVillage!=null||t.m_targetPass!=null||defenseOrders.ContainsKey(t.Pointer)||coverOrders.ContainsKey(t.Pointer)||missions.ContainsKey(t.Pointer)||fieldReliefOrders.ContainsKey(t.Pointer))return false;
        // A valid moving interception already has this target. Reissuing it is
        // not progress and can clear unrelated state established after dispatch.
        if(t.m_attackTarget&&t.m_responseTeam&&t.m_attackTarget.Pointer==t.m_responseTeam.Pointer&&t.m_deployState==BCLMBKEEEMG.Expedition&&((t.m_listMovePos?.Count??0)+(t.EFKKOGLBEDJ?.Count??0)>0))return false;
        return true;
    }

    // Native CAPLIFBELEB is the once-per-day orphan sweep (called by
    // LEICLJFMNMO.MoveNext). Its old predicate only recognizes targetCity and
    // responseTeam, so ordinary MoveToWarInfo / MoveToPass orders look orphaned.
    // Correct the candidate selection here, not Dismiss itself or team flags.
    static bool NativeOrphanCandidate(Wo_DeployTeamCtrl t)=>t&&!t.IsPlayerTeam()&&t.m_id>=100
        &&!t.m_responseToPlayer&&t.m_warInfo==null&&t.m_bma==null&&t.m_targetCity==""
        &&(!t.m_responseTeam||t.m_responseTeam.m_warInfo!=null||(t.m_responseTeam.m_listHero?.Count??0)==0);
    static string NonCityOrderPurpose(Wo_DeployTeamCtrl t,System.Collections.Generic.HashSet<IntPtr> liveWars){
        if(!InterceptorHasSoldiers(t))return null;
        var relief=TrackedReliefPurpose(t);if(relief!=null)return relief;
        if(NativeDefensePending(t))return "native-defense";
        var war=t.m_targetWarInfo;
        if(war!=null&&liveWars.Contains(war.Pointer)&&(WarSide(war,t.m_belongPower)>=0||AlliedTransit(t,war))
            &&Soldiers(war,0,IsDirect(war))>0&&Soldiers(war,1,IsDirect(war))>0)return "battle-support";
        if(t.m_targetPass!=null)return "pass-order";
        if(t.m_targetVillage?.m_village!=null)return "village-order";
        if(LiveTeam(t.m_attackTarget)&&t.m_attackTarget.Pointer!=t.Pointer)return "army-attack";
        if(LiveTeam(t.m_mergeTarget)&&t.m_mergeTarget.Pointer!=t.Pointer)return "army-merge";
        if(!string.IsNullOrEmpty(t.m_targetCamp))return "camp-order";
        if(JointOperationOwned(t))return "joint-hunt";
        if(campaignGoals.TryGetValue(t.Pointer,out var goal)&&goal.Id==t.m_id&&goal.Faction==t.m_belongPower
            &&(goal.CaptureHandoff||goal.ReliefHandoff||goal.InterceptHandoff)&&SameCamp(t,goal))return goal.InterceptHandoff?"intercept-end-handoff":goal.ReliefHandoff?"battle-end-handoff":"capture-handoff";
        // Adopt only targetless ordinary movement; a bounded progress watcher,
        // not the orphan sweep, decides whether its leftover waypoints stalled.
        if(!ManualProtected(t)&&!JointOperationOwned(t)&&!missions.ContainsKey(t.Pointer)&&!capacityOrders.ContainsKey(t.Pointer)
          &&!defenseOrders.ContainsKey(t.Pointer)&&!coverOrders.ContainsKey(t.Pointer)&&!fieldReliefOrders.ContainsKey(t.Pointer)&&!huntOrders.ContainsKey(t.Pointer)){
            if(goal!=null&&goal.Id==t.m_id&&goal.Faction==t.m_belongPower&&goal.InterceptHandoff)RememberCampaign(t);
            if(campaignGoals.TryGetValue(t.Pointer,out var march)&&march.Id==t.m_id&&march.Faction==t.m_belongPower&&march.OrphanMarch
              &&CampaignControlled(t,out _)&&(t.m_deployState==BCLMBKEEEMG.Expedition||t.m_deployState==BCLMBKEEEMG.Camp)&&string.IsNullOrEmpty(t.m_targetCity)&&string.IsNullOrEmpty(t.m_tmpTargetCity))return "orphan-march-progress-watch";
        }
        if(ManualProtected(t)&&((t.m_listMovePos?.Count??0)+(t.EFKKOGLBEDJ?.Count??0)>0))return "manual-movement";
        return null;
    }
    static bool BeforeNativeOrphanCleanup(){
        if(!Ready()||JCCFMNEPIHL.NHMPIFHGAEK==null)return true;
        RestoreJointAttacks();
        Wo_DeployTeamCtrl orphan=null;
        try {
            var teams=AttackTeams();var liveWars=new System.Collections.Generic.HashSet<IntPtr>();
            foreach(var t in teams)if(t.m_warInfo!=null)liveWars.Add(t.m_warInfo.Pointer);
            if(!Wa_Controller.m_isQuiting&&Wa_Controller.m_warInfo!=null)liveWars.Add(Wa_Controller.m_warInfo.Pointer);
            foreach(var t in teams){
                if(!NativeOrphanCandidate(t))continue;
                string purpose=NonCityOrderPurpose(t,liveWars);
                if(purpose!=null){
                    if(Gate("native-orphan-purpose:"+t.m_belongPower+":"+t.m_assembleCity+":"+purpose,30))
                        Note($"native-orphan-order-valid team={t.m_id} source={t.m_assembleCity} purpose={purpose} targetWar={t.m_targetWarInfo?.DJCAONNAOAG} state={t.m_deployState} selector=JCCFMNEPIHL.CAPLIFBELEB");
                    continue;
                }
                orphan=t;break; // Native sweep dismisses at most one per call.
            }
        }catch(Exception e){Error(e);return true;}
        if(orphan){
            Note($"native-orphan-dismiss team={orphan.m_id} source={orphan.m_assembleCity} state={orphan.m_deployState} reason=no-current-order");
            orphan.Dismiss(true,false);
        }
        return false;
    }

}
