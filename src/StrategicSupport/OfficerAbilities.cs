using System;
using System.Collections.Generic;
using HarmonyLib;
public sealed partial class StrategicSupport
{
    const int OfficerAbilityDimensions=14;
    [ThreadStatic] static string selectedOfficer;
    [ThreadStatic] static IntPtr selectedOfficerCity;
    static void HookOfficerSelection(Harmony h)=>h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"OHMPACBIHCJ"),prefix:new HarmonyMethod(typeof(StrategicSupport),nameof(IncludeResearchWorkers)),postfix:new HarmonyMethod(typeof(StrategicSupport),nameof(FilterBalanceOfficer)));
    // Filter the native eligible list only during our synchronous generation.
    // Do not replace the city's roster, change hero jobs, or force eligibility.
    static void FilterBalanceOfficer(DPEPLODJFLG __instance,ref Il2CppSystem.Collections.Generic.List<COAEICEFHJA> __result)
    {
        FilterResearchWorkers(__instance,ref __result);
        if(!ManualInput&&ManualAIGeneration&&enabled?.Value==true&&__result!=null){
            var available=new Il2CppSystem.Collections.Generic.List<COAEICEFHJA>();
            foreach(var h in __result)if(!ManualProtected(h))available.Add(h);__result=available;
        }
        if(generatingHomeOfficers!=null&&__instance.Pointer==generatingHomeCity&&__result!=null){
            var allowed=new Il2CppSystem.Collections.Generic.List<COAEICEFHJA>();
            foreach(var h in __result)if(h!=null&&generatingHomeOfficers.Contains(h.GNBJMIDPNMF)&&(!rebalancing||!FamilyRelocationProtected(h)))allowed.Add(h);
            if(generatingOfficerPoolLimit>0&&allowed.Count>generatingOfficerPoolLimit){
                // Prefer native command capacity; never raise it or alter rank.
                // These are native stat queries. Evaluate once per officer, never in the comparison loop.
                var ranked=new List<(COAEICEFHJA Hero,int Slots,string Id)>(allowed.Count);
                foreach(var h in allowed)ranked.Add((h,h.IMIEPOFHOMI(true),h.GNBJMIDPNMF));
                ranked.Sort(static (a,b)=>{int n=b.Slots.CompareTo(a.Slots);return n!=0?n:string.CompareOrdinal(a.Id,b.Id);});
                allowed.Clear();for(int i=0;i<generatingOfficerPoolLimit;i++)allowed.Add(ranked[i].Hero);
            }
            __result=allowed;
        }
        if(selectedOfficer==null||__instance.Pointer!=selectedOfficerCity||__result==null)return;
        var filtered=new Il2CppSystem.Collections.Generic.List<COAEICEFHJA>();
        foreach(var h in __result)if(h!=null&&h.GNBJMIDPNMF==selectedOfficer)filtered.Add(h);
        __result=filtered;
    }
    static OfficerBalancePolicy.Officer ReadOfficer(COAEICEFHJA h)
    {
        // Native getters verified against CCGHJKKFOFE effect indices 18,19,25,
        // 26,21,22,23,24: commerce/agriculture/conscript/train/security/patrol/explore/wall.
        // These include the character's attributes, profession and native bonuses.
        return new OfficerBalancePolicy.Officer(h.GNBJMIDPNMF,
            Math.Max(0,h.ICJGKAFMGGF(true)),Math.Max(0,h.GDFDCMJLFKA(true)),
            Math.Max(0,h.HPCMNOCDPJN(true,true)),Math.Max(0,h.IFLLGHIKLCI(true,true)),
            Math.Max(0,h.LENBPJEACGJ(true,false)),Math.Max(0,h.CCJJEAPCIJC(true)),
            Math.Max(0,h.FDIHFMIKMHB(true)),Math.Max(0,h.MPMDPIDHDFA(true)),
            // Native attribute array indices 0..5: rule/force/wise/politics/charm/will.
            Math.Max(0,h.OELHLPGOJDB()),Math.Max(0,h.EIPKAPIIAPA()),Math.Max(0,h.HHGJLBJJKJD()),
            Math.Max(0,h.FEELPLMDOPP()),Math.Max(0,h.DPBOMEKBFCD()),Math.Max(0,h.GIPOLOGDFCP()));
    }
    static List<OfficerBalancePolicy.Officer> OfficerRoster(DPEPLODJFLG city,List<Wo_DeployTeamCtrl> teams,bool includeArrivals,
        Dictionary<string,OfficerBalancePolicy.Officer> cache)
    {
        var result=new List<OfficerBalancePolicy.Officer>();var ids=HomeOfficers(city,teams);var added=new HashSet<string>();
        void Add(COAEICEFHJA h){if(h==null||string.IsNullOrEmpty(h.GNBJMIDPNMF)||!added.Add(h.GNBJMIDPNMF))return;
            if(!cache.TryGetValue(h.GNBJMIDPNMF,out var value))cache[h.GNBJMIDPNMF]=value=ReadOfficer(h);result.Add(value);}
        if(city.KMPECJMDLEB!=null)foreach(var h in city.KMPECJMDLEB)if(h!=null&&ids.Contains(h.GNBJMIDPNMF))Add(h);
        if(includeArrivals)foreach(var t in teams)if(t.m_belongPower==city.AMPFPDCFKML.FCCCAEMCIEL&&t.m_targetCity==city.GNBJMIDPNMF&&t.m_listHero!=null)foreach(var h in t.m_listHero)Add(h);
        return result;
    }
}
