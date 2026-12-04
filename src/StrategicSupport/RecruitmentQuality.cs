using System;
using HarmonyLib;
using BepInEx.Configuration;

public sealed partial class StrategicSupport
{
    static ConfigEntry<bool> preferVeterans;
    void ConfigureRecruitmentQuality(){preferVeterans=Config.Bind("Recruitment","PreferEliteWithinRole",true,"Prefer the strongest affordable unlocked troop in the native-selected role. Preserve faction limits, role composition, recruitment costs and upkeep.");}
    void HookRecruitmentQuality(Harmony h)=>h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"KPHPPLICHAD"),postfix:new HarmonyMethod(typeof(StrategicSupport),nameof(ChooseRecruitQuality)));
    static void ChooseRecruitQuality(DPEPLODJFLG __instance,ref PKFFMIMDFAH __result)
    {
        try{
            if(!Ready()||!budget.Value||!preferVeterans.Value||__result==null||!float.IsFinite(__result.APKKCGCMNKH)||!Eligible(__instance,out _)||FoodEmergency(__instance))return;
            var available=__instance.DEKNPBJPJNL(true);if(available==null)return;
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
