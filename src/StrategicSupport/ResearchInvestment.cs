using System;
using System.Collections.Generic;
using BepInEx.Configuration;

public sealed partial class StrategicSupport
{
    static ConfigEntry<int> researchReserve;
    [ThreadStatic] static MKDMPIHLAFE researchGovernor;
    [ThreadStatic] static int researchNativeCandidates,researchAffordable,researchStaffable;
    [ThreadStatic] static string researchSelected;
    static int ResearchReserve=>researchReserve?.Value??30000;
    // UI BanGroupTech -> KOGPOGOOCEH static +0x72. Native faction entry
    // checks this only when the faction leader is the player (NAOOFCELAOB).
    static bool NativeResearchBanned(GCABJCKPBLL f)=>f!=null&&f.GOFNAOOIJBI==FDJBDOAONLG.NAOOFCELAOB&&KOGPOGOOCEH.ILGMHCGEGPK;
    void ConfigureResearchInvestment()=>researchReserve=Config.Bind("Research","TreasuryReserve",30000,new ConfigDescription("Minimum faction treasury retained AFTER research spending. City cash is not faction treasury.",new AcceptableValueRange<int>(0,10000000)));
    sealed class ResearchScope {public GCABJCKPBLL Owner;public MKDMPIHLAFE Governor;public HashSet<IntPtr> Team;public Dictionary<IntPtr,DPEPLODJFLG> Homes;}
    static void BeginResearch(MKDMPIHLAFE __instance,out ResearchScope __state)
    {
        __state=new(){Owner=researchOwner,Governor=researchGovernor,Team=researchTeam,Homes=researchHomes};
        researchOwner=null;researchGovernor=null;researchTeam=null;researchHomes=null;
        try{
            if(!Ready()||!investment.Value||!research.Value||__instance==null)return;
            var cities=__instance.LHGKFIOICMM();if(cities==null)return;
            foreach(var c in cities)if(Eligible(c,out var f)&&f.FCMJCOGCDFK[c.AMPFPDCFKML.LDLIJCDHLGO]?.Pointer==__instance.Pointer){researchOwner=f;researchGovernor=__instance;break;}
        }catch(Exception e){Error(e);}
    }
    static void EndResearch(ResearchScope __state){researchOwner=__state?.Owner;researchGovernor=__state?.Governor;researchTeam=__state?.Team;researchHomes=__state?.Homes;}
    static void TryResearch(DPEPLODJFLG city,GCABJCKPBLL faction)
    {
        if(NativeResearchBanned(faction)){if(Gate("native-research-ban:"+faction.GOFNAOOIJBI,30))Note($"research-blocked faction={faction.GOFNAOOIJBI} reason=vanilla-governor-research-ban");return;}
        if(!research.Value||!AIGate("research-invest:"+faction.GOFNAOOIJBI+":"+city.AMPFPDCFKML.LDLIJCDHLGO,faction.GOFNAOOIJBI,10))return;
        if(faction.HEJGKKKAHMB<=ResearchFundsReserve(faction)){InvestmentAudit(city,$"research-blocked treasury={faction.HEJGKKKAHMB} reserve={ResearchFundsReserve(faction)} researchFloor={ResearchReserve} cityCash={city.AMPFPDCFKML.HEJGKKKAHMB} reason=treasury-reserve");return;}
        var governor=faction.FCMJCOGCDFK[city.AMPFPDCFKML.LDLIJCDHLGO];
        int before=faction.HEJGKKKAHMB,points=faction.MILFBNOMBDM;
        researchNativeCandidates=researchAffordable=researchStaffable=0;researchSelected=null;
        researchOwner=faction;researchGovernor=governor;
        long start=System.Diagnostics.Stopwatch.GetTimestamp(),allocated=GC.GetAllocatedBytesForCurrentThread();
        try{governor.NFFNJFDHNIA();}catch(Exception e){Error(e);}finally{researchOwner=null;researchGovernor=null;}
        double ms=(System.Diagnostics.Stopwatch.GetTimestamp()-start)*1000d/System.Diagnostics.Stopwatch.Frequency;
        if(ms>=8)Note($"research-native-slow faction={faction.GOFNAOOIJBI} tech={researchSelected} candidates={researchNativeCandidates} staffable={researchStaffable} elapsedMs={ms:F2} allocated={GC.GetAllocatedBytesForCurrentThread()-allocated}");
        if(before!=faction.HEJGKKKAHMB)Report($"research-invest faction={faction.GOFNAOOIJBI} governor={city.AMPFPDCFKML.LDLIJCDHLGO} selected={researchSelected} spent={before-faction.HEJGKKKAHMB} treasury={faction.HEJGKKKAHMB} reserve={ResearchReserve}",()=>Record(faction.GOFNAOOIJBI,"기술 연구",JCity(city.GNBJMIDPNMF)+" · 투자 "+JNum(before-faction.HEJGKKKAHMB)));
        if(!Gate("research-detail:"+faction.GOFNAOOIJBI+":"+governor.Pointer,30))return;
        bool explain=before==faction.HEJGKKKAHMB&&researchNativeCandidates==0;
        var running=new List<string>();var pending=new List<(int Cost,string Detail)>();int finished=0,remaining=0;
        if(faction.ICIPFONAGCC!=null)foreach(var kv in faction.ICIPFONAGCC){var t=kv.Value;if(t==null)continue;
            if((t.KMPECJMDLEB?.Count??0)>0)running.Add(kv.Key+":"+t.KMPECJMDLEB.Count);
            if(OOAOLFDEOIM.HJMOGPOMJDN!=null&&OOAOLFDEOIM.HJMOGPOMJDN.TryGetValue(kv.Key,out var def)&&def?.JAMBOLFOCOB!=null){
                if(t.FDEOIMBOCNN>=0&&t.FDEOIMBOCNN<def.JAMBOLFOCOB.Length&&t.BOHHODIGJPA<def.JAMBOLFOCOB[t.FDEOIMBOCNN]){
                    remaining++;
                    if(explain&&(t.KMPECJMDLEB?.Count??0)==0){int cost=t.HPABPGOEIDD();int requiredPoints=def.EOJLFKDNIMG!=null&&t.FDEOIMBOCNN<def.EOJLFKDNIMG.Length?def.EOJLFKDNIMG[t.FDEOIMBOCNN]:-1;
                        pending.Add((cost,$"{kv.Key}:cost={cost}/points={t.ABOGMOONNGM}+{faction.MILFBNOMBDM}/{requiredPoints}"));}
                }else finished++;
            }
        }
        string stage=before!=faction.HEJGKKKAHMB?"started":researchNativeCandidates==0?"native-prerequisites-or-officer-eligibility":researchAffordable==0?"reserve-or-cost":researchStaffable==0?"idle-qualified-researchers":"native-start-did-not-spend";
        InvestmentAudit(city,$"research-state treasury={faction.HEJGKKKAHMB} reserve={ResearchReserve} cityCash={city.AMPFPDCFKML.HEJGKKKAHMB} points={points}->{faction.MILFBNOMBDM} candidates={researchNativeCandidates} affordable={researchAffordable} staffed={researchStaffable} selected={researchSelected??"none"} running=[{string.Join(",",running)}] remaining={remaining} finished={finished} stage={stage}");
        if(before==faction.HEJGKKKAHMB&&researchNativeCandidates==0){pending.Sort((a,b)=>a.Cost.CompareTo(b.Cost));var details=new List<string>();for(int i=0;i<Math.Min(8,pending.Count);i++)details.Add(pending[i].Detail);InvestmentAudit(city,$"research-pending [{string.Join(";",details)}] native eligibility still required");}
    }
    sealed class ResearchNeeds {public bool Food,Front;public double MoneyGoal,FoodGoal,SecurityGoal,PopularGoal,MoneyBase,FoodBase;public int DefenseConstruction;public double[] Troops=new double[5];public HashSet<string> UnlockGoals=new();}
    static string BuildingUnlockTechnology(string id)=>id switch {"JZ10006"=>"34","JZ10007"=>"35","JZ20005"=>"36","JZ50015"=>"37","JZ30004"=>"38",_=>null};
    [ThreadStatic] static ResearchNeeds scheduledNeeds;
    [ThreadStatic] static IntPtr scheduledGovernor;
    static ResearchNeeds ReadResearchNeeds(MKDMPIHLAFE governor,GCABJCKPBLL faction)
    {
        var result=new ResearchNeeds();var cities=governor?.LHGKFIOICMM();if(cities==null)return result;
        foreach(var c in cities)AccumulateResearchNeeds(result,c,faction);
        return result;
    }
    static void AccumulateResearchNeeds(ResearchNeeds result,DPEPLODJFLG c,GCABJCKPBLL faction){
            if(c==null||!Eligible(c,out var current)||current.Pointer!=faction.Pointer)return;
            result.Food|=FoodEmergency(c);
            if(c.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var army in c.AMPFPDCFKML.PBJLDMLAPFH){var kind=army?.NPJKMAFKCFK;if(kind==null)continue;int role=(int)kind.IMHLPCCPBIP;if(role>=0&&role<5)result.Troops[role]+=Math.Max(0,army.CMHBAAEHCPF);}
            if(c.PPDFGFECLKN!=null)foreach(var other in c.PPDFGFECLKN)if(other?.AMPFPDCFKML!=null&&War(faction,other.AMPFPDCFKML.FCCCAEMCIEL))result.Front=true;
            var goals=ReadGoals(c);
            foreach(var goal in goals.Buildings){
                if(!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(goal.Key,out var b)||b==null||b.LGLHAIIKHEA(faction.BJAIOOIOMDF))continue;
                var visited=new HashSet<string>();
                while(b!=null&&visited.Count<32&&visited.Add(b.GNBJMIDPNMF)){
                    string unlock=BuildingUnlockTechnology(b.GNBJMIDPNMF);if(unlock!=null){result.UnlockGoals.Add(unlock);break;}
                    if(string.IsNullOrEmpty(b.MLPFGCCJPMJ)||!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(b.MLPFGCCJPMJ,out b))break;
                }
            }
            foreach(var pair in goals.Needs){double deficit=Math.Min(1,pair.Value.Missing/Math.Max(1,pair.Value.Target));
                if(pair.Key=="money"||pair.Key=="commerce"||pair.Key.StartsWith("block-commerce:"))result.MoneyGoal=Math.Max(result.MoneyGoal,deficit);
                if(pair.Key=="food"||pair.Key=="agriculture"||pair.Key.StartsWith("block-agriculture:"))result.FoodGoal=Math.Max(result.FoodGoal,deficit);
                if(pair.Key=="security")result.SecurityGoal+=deficit;
                if(pair.Key=="popular")result.PopularGoal+=deficit;
            }
            if(c.EDENKMNBOCG!=null)foreach(var d in c.EDENKMNBOCG)if(d?.FHEGCDAKJMK!=null)foreach(var x in d.FHEGCDAKJMK){
                if(x?.POOICJGIGFM==null)continue;result.MoneyBase+=Math.Max(0,x.POOICJGIGFM.GIIPKLLADOL);result.FoodBase+=Math.Max(0,x.POOICJGIGFM.HEMDOBOJALD);
                if(!Completed(x)&&x.POOICJGIGFM.DEDODPGACMI==BCOOOJIGDJK.Wall)result.DefenseConstruction++;
            }
    }
    // IDs and meanings verified against installed Technology.json. Unknown mod
    // technologies retain a neutral score; native eligibility is never invented.
    static double ResearchUrgency(string id,ResearchNeeds n)
    {
        if(!int.TryParse(id,out int key))return 100;
        if(n.UnlockGoals.Contains(id))return n.Food&&(key==36||key==37)?4900:3500;
        if(key==20||key==21||key==22||key==23||key==36||key==37){
            bool direct=key==21||key==23||key==37;
            return (n.Food?(direct&&n.FoodBase>0?5000:3900):n.FoodGoal>0?3000:300)+Math.Min(400,n.FoodBase/1000)+n.FoodGoal*100;
        }
        if(key==16||key==17||key==18||key==19||key==34||key==35)
            return (n.MoneyGoal>0?3000:400)+Math.Min(400,n.MoneyBase/1000)+n.MoneyGoal*100;
        if(key>=24&&key<=26)return n.DefenseConstruction>0?3100+Math.Min(200,n.DefenseConstruction*20):n.Front?2700:120;
        // Granary remodeling is siege morale recovery, NOT food production.
        // Patrol/security and population are also distinct native effects.
        if(key==27||key==28||key==29)return n.Front?2800:120;
        if(key==32)return n.SecurityGoal>0?3200+Math.Min(200,n.SecurityGoal*100):180;
        if(key==31||key==38)return n.PopularGoal>0?3100+Math.Min(200,n.PopularGoal*100):180;
        if(key==33)return n.PopularGoal>0||n.SecurityGoal>0?3000:180;
        if(key==30)return 200;
        if((key>=1&&key<=15)||(key>=40&&key<=62)){
            int role=key<=12?(key-1)/3:key==41||key==42||key==43||key==44||key==62?0:key==40||key==45||key==46||key==47||key==48||key==49||key==52?1:key==50||key==51||key==53||key==54?2:key==55||key==56||key==57||key==61?3:-1;
            double soldiers=role<0?0:n.Troops[role]+(role==2||role==3?n.Troops[4]*.5:0);
            return (n.Front?2400:150)+(soldiers>0?Math.Min(400,100+soldiers/100):0);
        }
        return 100;
    }
    static double ResearchWithPrerequisites(string id,ResearchNeeds needs,GCABJCKPBLL faction)
    {
        var scores=PrerequisiteScores(needs,faction);
        return Math.Max(ResearchUrgency(id,needs),scores.TryGetValue(id,out var inherited)?inherited:0);
    }
    // One reverse traversal per unfinished descendant, shared by all candidates
    // in this native choice. The shortest path has the largest attenuation factor.
    static Dictionary<string,double> PrerequisiteScores(ResearchNeeds needs,GCABJCKPBLL faction){
        var scores=new Dictionary<string,double>();
        var tech=OOAOLFDEOIM.HJMOGPOMJDN;if(tech==null||faction.ICIPFONAGCC==null)return scores;
        var queue=new Queue<(string Id,int Depth)>();var seen=new HashSet<string>();
        foreach(var kv in tech){
            if(!faction.ICIPFONAGCC.TryGetValue(kv.Key,out var record)||record==null||kv.Value?.JAMBOLFOCOB==null)continue;
            int level=record.FDEOIMBOCNN;
            if(level<0||level>=kv.Value.JAMBOLFOCOB.Length||record.BOHHODIGJPA>=kv.Value.JAMBOLFOCOB[level]||(record.KMPECJMDLEB?.Count??0)>0)continue;
            double urgency=ResearchUrgency(kv.Key,needs);
            seen.Clear();seen.Add(kv.Key);queue.Enqueue((kv.Key,0));
            while(queue.Count>0){
                var (key,depth)=queue.Dequeue();
                if(!tech.TryGetValue(key,out var def)||def?.GJDCMMGEPDI==null)continue;
                double score=urgency*Math.Pow(.85,depth+1);
                foreach(var pre in def.GJDCMMGEPDI){
                    if(string.IsNullOrEmpty(pre)||!seen.Add(pre))continue;
                    if(!scores.TryGetValue(pre,out var prior)||score>prior)scores[pre]=score;
                    if(depth+1<8)queue.Enqueue((pre,depth+1));
                }
            }
        }
        return scores;
    }
    static bool SelectResearch(GCABJCKPBLL faction,ref Il2CppSystem.Collections.Generic.List<LDJBMBCGPAO> candidates,ref LDJBMBCGPAO selected)
    {
        if(researchOwner==null||faction.Pointer!=researchOwner.Pointer||candidates==null)return true;
        researchNativeCandidates=candidates.Count;
        var affordable=new Il2CppSystem.Collections.Generic.List<LDJBMBCGPAO>();
        int floor=ResearchFundsReserve(faction);foreach(var t in candidates){if(t==null)continue;int cost=t.HPABPGOEIDD();if(cost>=0&&(long)faction.HEJGKKKAHMB-cost>=floor)affordable.Add(t);}
        researchAffordable=affordable.Count;candidates=affordable;
        if(affordable.Count==0){selected=null;return false;}
        // Retain filtering-only behavior when there is no automatic governor
        // context (also useful for direct budget contract tests).
        if(researchGovernor==null)return true;
        researchTeam=null;researchHomes=new();
        var idle=new List<COAEICEFHJA>();var seen=new HashSet<IntPtr>();var cities=researchGovernor.LHGKFIOICMM();
        if(cities!=null)foreach(var c in cities){if(c==null||!Eligible(c,out _)||!c.LFCDPHOEDCB(false)||c.NPKOEOFGNCK())continue;
            var local=c.OHMPACBIHCJ(1,false,false,false,false,false,false);if(local==null||local.Count<=1)continue;
            foreach(var h in local)if(h!=null&&seen.Add(h.Pointer)){idle.Add(h);researchHomes[h.Pointer]=c;}
        }
        Dictionary<string,double> inherited=null;var pool=new ResearchPool(idle);ResearchNeeds needs=null;double best=double.NegativeInfinity,bestUrgency=0;selected=null;int selectedQualified=0,selectedRequired=0;var staffBlocks=new List<string>();List<COAEICEFHJA> bestTeam=null;
        foreach(var t in affordable){
            if(OOAOLFDEOIM.HJMOGPOMJDN==null||!OOAOLFDEOIM.HJMOGPOMJDN.TryGetValue(t.LEKEIDCCIDP,out var def)||def==null)continue;
            int level=t.FDEOIMBOCNN;if(level<0||def.MJNMACCGIIH==null||level>=def.MJNMACCGIIH.Length||def.JAMBOLFOCOB==null||level>=def.JAMBOLFOCOB.Length)continue;
            if(t.BOHHODIGJPA>=def.JAMBOLFOCOB[level]||(t.KMPECJMDLEB?.Count??0)>0)continue;
            int required=Math.Max(1,def.MJNMACCGIIH[level]);var team=ChooseResearchTeam(def,level,pool,required);int qualified=team.Count;
            if(qualified<required){if(staffBlocks.Count<8)staffBlocks.Add(t.LEKEIDCCIDP+":"+qualified+"/"+required);continue;}
            researchStaffable++;
            needs??=scheduledGovernor==researchGovernor.Pointer&&scheduledNeeds!=null?scheduledNeeds:ReadResearchNeeds(researchGovernor,faction);
            inherited??=PrerequisiteScores(needs,faction);
            double urgency=Math.Max(ResearchUrgency(t.LEKEIDCCIDP,needs),inherited.TryGetValue(t.LEKEIDCCIDP,out var bonus)?bonus:0);
            double remaining=Math.Max(1,def.JAMBOLFOCOB[level]-t.BOHHODIGJPA);
            // Cost, work and occupied officers can change decisions within the
            // same need tier; they cannot overwhelm an immediate food crisis.
            double score=urgency+150/(1+t.HPABPGOEIDD()/10000d+remaining/10000d+required);
            if(score>best){best=score;selected=t;bestUrgency=urgency;selectedQualified=qualified;selectedRequired=required;bestTeam=team;}
        }
        researchSelected=selected?.LEKEIDCCIDP;
        if(bestTeam!=null)ReserveResearchTeam(bestTeam,idle,pool,OOAOLFDEOIM.HJMOGPOMJDN[selected.LEKEIDCCIDP],selected.FDEOIMBOCNN);
        if(selected==null&&Gate("research-staff:"+faction.GOFNAOOIJBI+":"+researchGovernor.Pointer,10))Note($"research-staff-block faction={faction.GOFNAOOIJBI} idle={idle.Count} qualified/required=[{string.Join(",",staffBlocks)}]");
        if(selected!=null&&Gate("research-choice:"+faction.GOFNAOOIJBI+":"+researchGovernor.Pointer,10))Note($"research-choice faction={faction.GOFNAOOIJBI} tech={researchSelected} level={selected.FDEOIMBOCNN} cost={selected.HPABPGOEIDD()} after={faction.HEJGKKKAHMB-selected.HPABPGOEIDD()} urgency={bestUrgency:F1} qualified={selectedQualified}/{selectedRequired} foodEmergency={needs.Food} foodGoal={needs.FoodGoal:F2} moneyGoal={needs.MoneyGoal:F2} securityGoal={needs.SecurityGoal:F2} popularGoal={needs.PopularGoal:F2} front={needs.Front}");
        // The original governor routine still assigns qualified heroes, pays
        // normal costs and advances normal research time after this selection.
        return false;
    }
}
