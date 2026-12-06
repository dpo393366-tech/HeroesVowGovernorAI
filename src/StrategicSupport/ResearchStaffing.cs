using System;
using System.Collections.Generic;
using System.Linq;

public sealed partial class StrategicSupport
{
    [ThreadStatic] static HashSet<IntPtr> researchTeam;
    [ThreadStatic] static Dictionary<IntPtr,DPEPLODJFLG> researchHomes;
    static bool ResearchCity(DPEPLODJFLG c)=>researchOwner!=null&&researchGovernor!=null&&c!=null&&Eligible(c,out var f)&&f.Pointer==researchOwner.Pointer
        &&f.FCMJCOGCDFK.TryGetValue(c.AMPFPDCFKML.LDLIJCDHLGO,out var g)&&g?.Pointer==researchGovernor.Pointer&&!c.NPKOEOFGNCK()&&c.LFCDPHOEDCB(false);
    static bool HostileBorder(DPEPLODJFLG c){if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n?.AMPFPDCFKML!=null&&War(researchOwner,n.AMPFPDCFKML.FCCCAEMCIEL))return true;return false;}
    // Native EOM's third argument includes officers with a civil assignment.
    // The native routine still rejects prisoners, absentees and non-idle main jobs.
    static void IncludeResearchWorkers(DPEPLODJFLG __instance,int __0,ref bool __2)
    {try{if(__0==1&&ResearchCity(__instance))__2=true;}catch(Exception e){Error(e);}}
    static bool CivilResearchCandidate(DPEPLODJFLG c,COAEICEFHJA h)
        {bool? threatened=null;return CivilResearchCandidateCounted(c,h,null,ref threatened);}
    static bool CivilResearchCandidateCounted(DPEPLODJFLG c,COAEICEFHJA h,Dictionary<DOAHFMMBMJC,int> counts,ref bool? threatened)
    {
        if(h?.AMPFPDCFKML==null||ManualProtected(h)||h.GNBJMIDPNMF==FDJBDOAONLG.NAOOFCELAOB||h.GNBJMIDPNMF==c.AMPFPDCFKML.LDLIJCDHLGO||h.GNBJMIDPNMF==c.AMPFPDCFKML.BBDPNDGIEFN
            ||h.AMPFPDCFKML.FCCCAEMCIEL!=c.AMPFPDCFKML.FCCCAEMCIEL||h.AMPFPDCFKML.GDOGLAMADHM!=c.GNBJMIDPNMF||h.IPKIALENLGH?.DEDODPGACMI!=CGDBHKICJEJ.None)return false;
        if(h.HGJDKKPPEKO==null||h.HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.None)return true;
        var duty=h.HGJDKKPPEKO?.DEDODPGACMI;
        if(duty==DOAHFMMBMJC.Explore)return true;
        if(researchOwner==null||(threatened??=IncomingHostile(c,researchOwner)))return false;
        // A civil assignment alone is not an active primary mission. Native
        // research can borrow surplus workers; keep the actual local role staffed.
        int workers=counts==null?ResearchDutyCount(c,duty.Value):counts.TryGetValue(duty.Value,out int count)?count:0;
        if(duty==DOAHFMMBMJC.Manage)return !FoodEmergency(c)&&workers>1;
        if(duty==DOAHFMMBMJC.Security||duty==DOAHFMMBMJC.Patrol)return workers>1;
        if(duty==DOAHFMMBMJC.Military)return workers>ResearchMilitaryKeep(c);
        return false; // Wall repairs remain protected.
    }
    static int ResearchMilitaryKeep(DPEPLODJFLG c)=>Math.Max(2,((c.AMPFPDCFKML.PBJLDMLAPFH?.Count??0)+1)/2);
    static int ResearchDutyCount(DPEPLODJFLG c,DOAHFMMBMJC duty)=>c.KMPECJMDLEB?.ToArray().Count(h=>
        h?.AMPFPDCFKML?.FCCCAEMCIEL==c.AMPFPDCFKML.FCCCAEMCIEL&&h.AMPFPDCFKML.GDOGLAMADHM==c.GNBJMIDPNMF
        &&!h.NJGELJHBCOF&&h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.None&&h.HGJDKKPPEKO?.DEDODPGACMI==duty)??0;
    static Dictionary<DOAHFMMBMJC,int> ResearchDutyCounts(DPEPLODJFLG c){
        var counts=new Dictionary<DOAHFMMBMJC,int>();var roster=c.KMPECJMDLEB;
        if(roster!=null)foreach(var h in roster)if(h?.AMPFPDCFKML?.FCCCAEMCIEL==c.AMPFPDCFKML.FCCCAEMCIEL&&h.AMPFPDCFKML.GDOGLAMADHM==c.GNBJMIDPNMF&&!h.NJGELJHBCOF&&h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.None){
            var duty=h.HGJDKKPPEKO?.DEDODPGACMI??DOAHFMMBMJC.None;counts.TryGetValue(duty,out int n);counts[duty]=n+1;
        }return counts;
    }
    static bool ResearchDutyRoom(DPEPLODJFLG c,COAEICEFHJA h,IEnumerable<COAEICEFHJA> selected){
        var duty=h.HGJDKKPPEKO?.DEDODPGACMI??DOAHFMMBMJC.None;
        if(duty==DOAHFMMBMJC.None||duty==DOAHFMMBMJC.Explore)return true;
        int keep=duty==DOAHFMMBMJC.Military?ResearchMilitaryKeep(c):1;
        int used=selected.Count(x=>researchHomes.TryGetValue(x.Pointer,out var home)&&home.Pointer==c.Pointer&&x.HGJDKKPPEKO?.DEDODPGACMI==duty);
        return ResearchDutyCount(c,duty)>keep+used;
    }
    static void FilterResearchWorkers(DPEPLODJFLG c,ref Il2CppSystem.Collections.Generic.List<COAEICEFHJA> pool)
    {
        try{
        if(pool==null||!ResearchCity(c))return;
        // Scoped to this synchronous native callback; never retained across
        // assignment changes. Avoid one full roster scan for every candidate.
        var duties=ResearchDutyCounts(c);bool? threatened=null;
        var filtered=new Il2CppSystem.Collections.Generic.List<COAEICEFHJA>();
        foreach(var h in pool)if(h!=null&&(researchTeam==null||researchTeam.Contains(h.Pointer))&&CivilResearchCandidateCounted(c,h,duties,ref threatened))filtered.Add(h);
        pool=filtered;
        }catch(Exception e){pool=new();Error(e);}
    }
    static int ResearchCitySlots(DPEPLODJFLG c)
    {
        int home=0,workingResearch=0;if(c.KMPECJMDLEB!=null)foreach(var h in c.KMPECJMDLEB){
            if(h?.AMPFPDCFKML==null||h.AMPFPDCFKML.FCCCAEMCIEL!=c.AMPFPDCFKML.FCCCAEMCIEL||h.AMPFPDCFKML.GDOGLAMADHM!=c.GNBJMIDPNMF||h.NJGELJHBCOF)continue;
            var job=h.IPKIALENLGH?.DEDODPGACMI;if(job==CGDBHKICJEJ.None||job==CGDBHKICJEJ.Technology)home++;
            if(job==CGDBHKICJEJ.Technology)workingResearch++;
        }
        // Preserve an actual local reserve, not a fixed three-researcher ceiling.
        // CivilResearchCandidate still excludes rulers/governors/mayors, military
        // duties, absentees and every other active primary job.
        int reserve=Math.Max(HostileBorder(c)?6:4,(home+2)/3);
        return Math.Max(0,home-reserve-workingResearch);
    }
    static double ResearchOpportunity(COAEICEFHJA h)
    {
        if(!h.NDCPPOJGCEL)return 0;
        if(h.HGJDKKPPEKO?.DEDODPGACMI==DOAHFMMBMJC.Explore)return 1000+Math.Max(0,h.FDIHFMIKMHB(true));
        return 10000+Math.Max(0,h.ICJGKAFMGGF(true))+Math.Max(0,h.GDFDCMJLFKA(true));
    }
    static List<COAEICEFHJA> ResearchTeamFor(NHFJBJJBAKC def,int level,List<COAEICEFHJA> pool,int required)
    {
        return ChooseResearchTeam(def,level,new ResearchPool(pool),required);
    }
    sealed class ResearchPool {
        public readonly HashSet<string> Protected=new();
        public readonly Dictionary<IntPtr,int> Slots=new();
        public readonly Dictionary<IntPtr,Dictionary<DOAHFMMBMJC,int>> Duties=new();
        public readonly COAEICEFHJA[] Ordered;
        public ResearchPool(List<COAEICEFHJA> pool){
            if(researchHomes!=null)foreach(var city in researchHomes.Values.GroupBy(x=>x.Pointer).Select(g=>g.First())){
                Protected.UnionWith(ProtectedCivilOfficers(city));
                Duties[city.Pointer]=ResearchDutyCounts(city);
            }
            Ordered=pool.OrderBy(ResearchOpportunity).ThenByDescending(h=>h.HHGJLBJJKJD()).ToArray();
        }
    }
    static List<COAEICEFHJA> ChooseResearchTeam(NHFJBJJBAKC def,int level,ResearchPool pool,int required){
        var chosen=new List<COAEICEFHJA>();var counts=new Dictionary<IntPtr,int>();var slotCache=pool.Slots;var protectedIds=pool.Protected;
        foreach(var h in pool.Ordered){
            if(protectedIds.Contains(h.GNBJMIDPNMF)||!def.CCFLNDKPNCI(h,level)||researchHomes==null||!researchHomes.TryGetValue(h.Pointer,out var c))continue;
            var duty=h.HGJDKKPPEKO?.DEDODPGACMI??DOAHFMMBMJC.None;
            if(duty!=DOAHFMMBMJC.None&&duty!=DOAHFMMBMJC.Explore){
                int keep=duty==DOAHFMMBMJC.Military?ResearchMilitaryKeep(c):1;
                int usedDuty=chosen.Count(x=>researchHomes[x.Pointer].Pointer==c.Pointer&&x.HGJDKKPPEKO?.DEDODPGACMI==duty);
                if(!pool.Duties[c.Pointer].TryGetValue(duty,out int workers)||workers<=keep+usedDuty)continue;
            }
            if(!slotCache.TryGetValue(c.Pointer,out int slots))slotCache[c.Pointer]=slots=ResearchCitySlots(c);
            counts.TryGetValue(c.Pointer,out int used);if(used>=slots)continue;
            chosen.Add(h);counts[c.Pointer]=used+1;if(chosen.Count>=required)break;
        }
        return chosen;
    }
    static void ReserveResearchTeam(List<COAEICEFHJA> chosen,List<COAEICEFHJA> pool,ResearchPool snapshot,NHFJBJJBAKC def,int level)
    {
        researchTeam=new();foreach(var h in chosen)researchTeam.Add(h.Pointer);
        // Native OHBN ignores a city when its list has <=1 entries. Keep one
        // additional candidate for a single chosen researcher; the native
        // required-count limit still assigns exactly the requested number.
        foreach(var group in chosen.GroupBy(h=>researchHomes[h.Pointer].Pointer))if(group.Count()==1){
            var protectedIds=snapshot.Protected;
            var first=group.First();var firstDuty=first.HGJDKKPPEKO?.DEDODPGACMI??DOAHFMMBMJC.None;
            bool ExtraRoom(COAEICEFHJA h){
                if(snapshot.Slots[group.Key]<=1)return false;
                var duty=h.HGJDKKPPEKO?.DEDODPGACMI??DOAHFMMBMJC.None;
                if(duty==DOAHFMMBMJC.None||duty==DOAHFMMBMJC.Explore)return true;
                int keep=duty==DOAHFMMBMJC.Military?ResearchMilitaryKeep(researchHomes[h.Pointer]):1;
                return snapshot.Duties[group.Key].TryGetValue(duty,out int count)&&count>keep+(firstDuty==duty?1:0);
            }
            var extra=pool.Where(h=>researchHomes[h.Pointer].Pointer==group.Key&&!researchTeam.Contains(h.Pointer)&&!protectedIds.Contains(h.GNBJMIDPNMF)
                &&(!def.CCFLNDKPNCI(h,level)||ExtraRoom(h)))
                .OrderBy(h=>def.CCFLNDKPNCI(h,level)?1:0).ThenBy(ResearchOpportunity).FirstOrDefault();if(extra!=null)researchTeam.Add(extra.Pointer);
        }
    }
}
