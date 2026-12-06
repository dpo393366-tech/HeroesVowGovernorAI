using System;
using System.Collections.Generic;
using System.Diagnostics;
using HarmonyLib;
using BepInEx.Configuration;

public sealed partial class StrategicSupport
{
    static ConfigEntry<bool> preferVeterans;
    void ConfigureRecruitmentQuality(){preferVeterans=Config.Bind("Recruitment","PreferEliteWithinRole",true,"Prefer the strongest affordable unlocked troop in the native-selected role. Preserve faction limits, role composition, recruitment costs and upkeep.");}
    sealed class RecruitRead {
        public IntPtr City;public string Owner;public long Started;
        public List<PKFFMIMDFAH> Candidates;
        public readonly Dictionary<(IntPtr,IntPtr),int> Limits=new();
        public Il2CppSystem.Collections.Generic.List<DPEPLODJFLG> Cities;
        public readonly Dictionary<(IntPtr,int,bool,bool,bool,bool,bool,bool),Il2CppSystem.Collections.Generic.List<COAEICEFHJA>> Officers=new();
    }
    [ThreadStatic] static RecruitRead recruitRead;
    [ThreadStatic] static int recruitLimitDepth;
    static long recruitReuse,recruitLimitReuse,recruitRosterReuse,recruitSelections;static double recruitSelectionMs;
    void HookRecruitmentQuality(Harmony h){
        h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"KPHPPLICHAD"),prefix:new HarmonyMethod(typeof(StrategicSupport),nameof(BeginRecruitRead)),postfix:new HarmonyMethod(typeof(StrategicSupport),nameof(ChooseRecruitQuality)),finalizer:new HarmonyMethod(typeof(StrategicSupport),nameof(EndRecruitRead)));
        h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"DEKNPBJPJNL"),postfix:new HarmonyMethod(typeof(StrategicSupport),nameof(CaptureRecruitCandidates)));
        h.Patch(AccessTools.Method(typeof(GCABJCKPBLL),"MPNDABAIDLE"),prefix:new HarmonyMethod(typeof(StrategicSupport),nameof(ReuseRecruitLimit)),postfix:new HarmonyMethod(typeof(StrategicSupport),nameof(RememberRecruitLimit)),finalizer:new HarmonyMethod(typeof(StrategicSupport),nameof(EndRecruitLimit)));
        h.Patch(AccessTools.Method(typeof(GCABJCKPBLL),"LHGKFIOICMM"),prefix:new HarmonyMethod(typeof(StrategicSupport),nameof(ReuseRecruitCities)),postfix:new HarmonyMethod(typeof(StrategicSupport),nameof(RememberRecruitCities)));
        h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"OHMPACBIHCJ"),prefix:new HarmonyMethod(typeof(StrategicSupport),nameof(ReuseRecruitOfficers)),postfix:new HarmonyMethod(typeof(StrategicSupport),nameof(RememberRecruitOfficers)));
    }
    // This scope encloses ONE synchronous, read-only native troop selection.
    // Never retain a result across frames, recruitments, captures or load/save.
    static void BeginRecruitRead(DPEPLODJFLG __instance,out RecruitRead __state){
        __state=recruitRead;recruitRead=null;
        if(enabled?.Value==true&&budget?.Value==true&&preferVeterans?.Value==true&&__instance!=null)
            recruitRead=new(){City=__instance.Pointer,Owner=__instance.AMPFPDCFKML?.FCCCAEMCIEL,Started=Stopwatch.GetTimestamp()};
    }
    static void EndRecruitRead(RecruitRead __state){
        var finished=recruitRead;recruitRead=__state;
        if(finished==null)return;
        recruitSelections++;recruitSelectionMs+=(Stopwatch.GetTimestamp()-finished.Started)*1000d/Stopwatch.Frequency;
        if(Gate("recruit-read-summary",30)){Note($"recruit-read-summary selections={recruitSelections} candidateReuses={recruitReuse} limitReuses={recruitLimitReuse} rosterReuses={recruitRosterReuse} totalCpuMs={recruitSelectionMs:F2} lifetime=one-native-selection");recruitSelections=recruitReuse=recruitLimitReuse=recruitRosterReuse=0;recruitSelectionMs=0;}
    }
    static void CaptureRecruitCandidates(DPEPLODJFLG __instance,bool __0,Il2CppSystem.Collections.Generic.List<PKFFMIMDFAH> __result){
        var scope=recruitRead;if(scope==null||!__0||__result==null||__instance?.Pointer!=scope.City||__instance.AMPFPDCFKML?.FCCCAEMCIEL!=scope.Owner)return;
        // Native selection may filter its own list afterwards. Keep its exact
        // original eligible set, without sharing a mutable collection.
        var copy=new List<PKFFMIMDFAH>(__result.Count);foreach(var c in __result)copy.Add(c);scope.Candidates=copy;
    }
    static bool ReuseRecruitLimit(GCABJCKPBLL __instance,PKFFMIMDFAH __0,ref int __result,out int __state){
        __state=recruitLimitDepth;
        var scope=recruitRead;if(scope==null||__instance==null||__0==null||__instance.GOFNAOOIJBI!=scope.Owner)return true;
        recruitLimitDepth++;
        if(!scope.Limits.TryGetValue((__instance.Pointer,__0.Pointer),out int value))return true;
        __result=value;recruitLimitReuse++;return false;
    }
    static void RememberRecruitLimit(GCABJCKPBLL __instance,PKFFMIMDFAH __0,int __result){
        var scope=recruitRead;if(scope!=null&&__instance!=null&&__0!=null&&__instance.GOFNAOOIJBI==scope.Owner)scope.Limits[(__instance.Pointer,__0.Pointer)]=__result;
    }
    static void EndRecruitLimit(int __state){recruitLimitDepth=__state;}
    // Native MPNDABAIDLE only enumerates these lists to calculate troop caps.
    // Do not intercept staffing, research or any other mutable roster consumer.
    static bool ReuseRecruitCities(GCABJCKPBLL __instance,ref Il2CppSystem.Collections.Generic.List<DPEPLODJFLG> __result){
        if(recruitLimitDepth<=0||recruitRead?.Cities==null||__instance?.GOFNAOOIJBI!=recruitRead.Owner)return true;
        __result=recruitRead.Cities;recruitRosterReuse++;return false;
    }
    static void RememberRecruitCities(GCABJCKPBLL __instance,Il2CppSystem.Collections.Generic.List<DPEPLODJFLG> __result){
        if(recruitLimitDepth>0&&recruitRead!=null&&__instance?.GOFNAOOIJBI==recruitRead.Owner&&__result!=null)recruitRead.Cities=__result;
    }
    static bool ReuseRecruitOfficers(DPEPLODJFLG __instance,int __0,bool __1,bool __2,bool __3,bool __4,bool __5,bool __6,ref Il2CppSystem.Collections.Generic.List<COAEICEFHJA> __result){
        if(recruitLimitDepth<=0||recruitRead==null||__instance==null)return true;
        if(!recruitRead.Officers.TryGetValue((__instance.Pointer,__0,__1,__2,__3,__4,__5,__6),out var list))return true;
        __result=list;recruitRosterReuse++;return false;
    }
    static void RememberRecruitOfficers(DPEPLODJFLG __instance,int __0,bool __1,bool __2,bool __3,bool __4,bool __5,bool __6,Il2CppSystem.Collections.Generic.List<COAEICEFHJA> __result){
        if(recruitLimitDepth>0&&recruitRead!=null&&__instance!=null&&__result!=null)recruitRead.Officers.TryAdd((__instance.Pointer,__0,__1,__2,__3,__4,__5,__6),__result);
    }
    static void ChooseRecruitQuality(DPEPLODJFLG __instance,ref PKFFMIMDFAH __result)
    {
        try{
            if(!Ready()||!budget.Value||!preferVeterans.Value||__result==null||!float.IsFinite(__result.APKKCGCMNKH)||!Eligible(__instance,out _)||FoodEmergency(__instance))return;
            List<PKFFMIMDFAH> available=null;
            if(recruitRead?.City==__instance.Pointer&&recruitRead.Owner==__instance.AMPFPDCFKML.FCCCAEMCIEL&&recruitRead.Candidates!=null){available=recruitRead.Candidates;recruitReuse++;}
            else {var fresh=__instance.DEKNPBJPJNL(true);if(fresh==null)return;available=new(fresh.Count);foreach(var c in fresh)available.Add(c);}
            var best=__result;
            long reserve=Math.Max(cityCashReserve.Value,Math.Max(0L,__instance.DPEMKCJJGIM(false))*3);
            foreach(var candidate in available){
                if(candidate==null||candidate.IMHLPCCPBIP!=__result.IMHLPCCPBIP||!float.IsFinite(candidate.APKKCGCMNKH)
                    ||candidate.APKKCGCMNKH<=best.APKKCGCMNKH||candidate.CICCNAGHHAH<0||candidate.CKEBJPNDEAM<0)continue;
                // The native candidate list already enforces unlocks and the
                // faction's per-type cap. Keep three extra upkeep payments.
                if((long)__instance.AMPFPDCFKML.HEJGKKKAHMB-candidate.CICCNAGHHAH-3L*candidate.CKEBJPNDEAM<reserve)continue;
                if(!float.IsFinite(candidate.PECIKPJPCCL)||candidate.PECIKPJPCCL>Math.Max(1,__result.PECIKPJPCCL))continue;
                best=candidate;
            }
            if(best.Pointer!=__result.Pointer){Note($"recruit-quality city={__instance.GNBJMIDPNMF} from={__result.GNBJMIDPNMF} to={best.GNBJMIDPNMF} role={best.IMHLPCCPBIP} elite={best.APKKCGCMNKH}");__result=best;}
        }catch(Exception e){Error(e);}
    }
}
