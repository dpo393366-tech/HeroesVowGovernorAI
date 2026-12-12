using System;
using System.Collections.Generic;
using System.Diagnostics;

public sealed partial class StrategicSupport
{
    // Recompute from saved buildings and goals, so research completion, a load,
    // or a governor change never depends on a stale in-memory demolition order.
    static bool DefensiveBuilding(HLPPHMOHLGP b)=>b!=null&&b.DEDODPGACMI==BCOOOJIGDJK.Wall;
    static int DefenseShortfall(DPEPLODJFLG c,GCABJCKPBLL f,HLPPHMOHLGP b){
        if(!DefensiveBuilding(b))return 0;
        int fronts=0;if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)
            if(n?.AMPFPDCFKML!=null&&War(f,n.AMPFPDCFKML.FCCCAEMCIEL))fronts++;
        // Threat raises urgency; it is never a quota that forbids filling an
        // otherwise legal wall site, including in rear cities.
        return 1+Math.Min(2,fronts);
    }
    static bool RenewalVictim(DPEPLODJFLG c,FNAFEMNNBKP d,BKBIKJFPJJC x,HLPPHMOHLGP b)=>
        x?.POOICJGIGFM!=null&&x.POOICJGIGFM.NPELFPKLIKE==b.NPELFPKLIKE&&x.POOICJGIGFM.GPLBPOGEPLO==b.GPLBPOGEPLO
        &&(!RequiresStreet(b)||x.POOICJGIGFM.DHNKAJEHIBA)&&RenewalProtected(c,d,x,b)&&ReplacementGoalsSafe(c,d,new(){x},b);
    static bool RenewalProtected(DPEPLODJFLG c,FNAFEMNNBKP d,BKBIKJFPJJC x,HLPPHMOHLGP b){
        var a=x?.POOICJGIGFM;
        if(a==null||!PublicBuilding(c,d,x)||!Completed(x)||OccupiedBuilding(x)||!a.FJIIHICBLAL||a.ABOLIJHDGIF||EconomicKind(a)==0
            ||a.GNBJMIDPNMF==b.GNBJMIDPNMF||b.DEDODPGACMI==BCOOOJIGDJK.Wall)return false;
        // Non-economic effects and capacity are never silently traded away.
        // Even an equally large replacement contributes zero capacity during
        // reconstruction unless it is a native direct upgrade. Keep capacity
        // buildings out of demolition/rebuild; CanUpgrade handles safe upgrades.
        if(a.IODOLFOFCNO!=0||a.LLCGDDNJKBC!=0||a.OKEJELMFEKC!=0||a.OFKLBMCENIE!=0||a.EIEKEKEAIEL!=0
            ||a.MILFBNOMBDM!=0||a.LOJDPCMEOKM!=0||a.MMACBOMJFCD!=0||a.EMPHMALIFNJ!=0||a.EKGPDGMCDPP!=0||a.FNILJPJCDFK!=0||a.LGOPGCEHEMA!=0)return false;
        if(!CivicReplacement(c,new[]{x},b))return false;
        // A food emergency must not lose either production or its multipliers.
        if(FoodEmergency(c)&&(a.HEMDOBOJALD>b.HEMDOBOJALD||a.MIDGFAILFON>b.MIDGFAILFON||a.PMMKDHBCOPO>b.PMMKDHBCOPO))return false;
        // Losing an effect building can reduce every neighbour: allow only a
        // monotone replacement of district/adjacency multipliers.
        if(a.MOLPEOHMOOH>b.MOLPEOHMOOH||a.MIDGFAILFON>b.MIDGFAILFON||a.LPMNEFJMLDE>b.LPMNEFJMLDE||a.PMMKDHBCOPO>b.PMMKDHBCOPO)return false;
        if(c.PBEIPCKOKGL!=null)foreach(var goal in c.PBEIPCKOKGL){if(goal?.EIMKHBHMAAJ==null)continue;foreach(var q in goal.EIMKHBHMAAJ){
            if(q==null)continue;int target=q.IBGKPCKJFOG;
            if(q.KAHEPPKCPJB==a.GNBJMIDPNMF){
                if(q.DEDODPGACMI==NBEOAEMKHIF.BuildingMax){int scale=(int)c.BBDGOHFAAJH(true);if(a.OMOFNKIGJHG==null||scale<0||scale>=a.OMOFNKIGJHG.Length)return false;target=a.OMOFNKIGJHG[scale];}
                if((c.NNJENCFINMD(a.GNBJMIDPNMF,false,true)?.Count??0)<=target)return false;
            }
            bool Loses(double current,double before,double after)=>after<before&&current-before+after<Math.Min(current,target);
            switch(q.DEDODPGACMI){
                case NBEOAEMKHIF.CityCommerce:if(Loses(c.IDELHPCACNK(),a.NEIBKFDGBHP,b.NEIBKFDGBHP))return false;break;
                case NBEOAEMKHIF.CityAgriculture:if(Loses(c.AGEOGJAODDA(),a.LKAFCIJDKIM,b.LKAFCIJDKIM))return false;break;
                case NBEOAEMKHIF.TwoBlockCommerce:if(Loses(d.FIOEKALDGAE(),a.NEIBKFDGBHP,b.NEIBKFDGBHP))return false;break;
                case NBEOAEMKHIF.TwoBlockAgriculture:if(Loses(d.ONOELHPCIHK(),a.LKAFCIJDKIM,b.LKAFCIJDKIM))return false;break;
                // Native income can include unknown multipliers. Don't pretend
                // raw building income proves a completed income goal survives.
                case NBEOAEMKHIF.CityMoneyIncome:if(!IncomeHeadroom(c,d,new[]{x},b,false,target))return false;break;
                case NBEOAEMKHIF.CityFoodIncome:if(!IncomeHeadroom(c,d,new[]{x},b,true,target))return false;break;
            }
        }}
        foreach(var pair in OOAOLFDEOIM.NFDNLJELMEC)
            if(!string.IsNullOrEmpty(pair.Value?.EJKGJDFEGKE)&&pair.Value.EJKGJDFEGKE.Contains(a.GNBJMIDPNMF,StringComparison.Ordinal)
                &&(c.NNJENCFINMD(a.GNBJMIDPNMF,false,true)?.Count??0)<=1)return false;
        return true;
    }
    static IEnumerable<bool> RenewalSteps(DPEPLODJFLG c,GCABJCKPBLL f){
        if(!maintenance.Value||!demolishBuildings.Value||!construction.Value||!Eligible(c,out var own)||own.Pointer!=f.Pointer||c.NPKOEOFGNCK()
            ||!AIGate("renewal-scan:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,20))yield break;
        string governor=c.AMPFPDCFKML.LDLIJCDHLGO;var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
        var goals=ReadGoals(c);var actualTargets=new System.Collections.Generic.HashSet<string>(goals.Buildings.Keys);AddCapacityGoal(c,f,goals);var barracksMissing=BarracksMissing(c,f);var defs=new List<HLPPHMOHLGP>();foreach(var p in OOAOLFDEOIM.NFDNLJELMEC)defs.Add(p.Value);
        // A native district/parcel enumerator cannot survive a scheduler yield.
        // Stamp each list once. Version also catches replacement at unchanged count.
        var districts=c.EDENKMNBOCG;if(districts==null)yield break;
        int revision=districts._version;
        var layout=new List<(FNAFEMNNBKP District,IntPtr Plots,int Version)>();
        var rows=new List<(FNAFEMNNBKP d,BKBIKJFPJJC x)>();
        foreach(var d in districts){
            if(d?.MNDPBCDFIEL!=IPLHPBPEJGB.Public)continue;
            var plots=d.APOMOHHDBMM;
            layout.Add((d,plots?.Pointer??IntPtr.Zero,plots?._version??0));
            if(d.FHEGCDAKJMK!=null)foreach(var x in d.FHEGCDAKJMK)if(PublicBuilding(c,d,x))rows.Add((d,x));
        }
        bool Active()=>AKPDLMELHJO.GLCKKGJNMFO?.Pointer==world&&CurrentCity(c,f,governor)
            &&maintenance.Value&&demolishBuildings.Value&&construction.Value
            &&c.EDENKMNBOCG?.Pointer==districts.Pointer&&districts._version==revision;
        bool SamePlots(FNAFEMNNBKP d,IntPtr pointer,int version){
            var plots=d.APOMOHHDBMM;
            return d.MNDPBCDFIEL==IPLHPBPEJGB.Public&&(plots?.Pointer??IntPtr.Zero)==pointer&&(plots?._version??0)==version;
        }
        BKBIKJFPJJC victim=null;HLPPHMOHLGP target=null;double best=0;var clock=Stopwatch.StartNew();int probes=0;
        foreach(var b in defs){
            // Even rejected definitions call native eligibility/city counters.
            // Yield before each definition, including the no-legal-plot case.
            yield return false;if(!Active())yield break;
            if(barracksMissing.Count>0&&(b==null||!barracksMissing.ContainsKey(b.GNBJMIDPNMF)&&!actualTargets.Contains(b.GNBJMIDPNMF)))continue;
            if(!CanBuild(c,f,b,LocalReserve(c)))continue;
            bool required=goals.Buildings.ContainsKey(b.GNBJMIDPNMF),empty=false;
            if(!required&&goals.Buildings.Count>0)continue;
            // Always prefer an existing legal empty plot to losing a building.
            foreach(var (d,pointer,version) in layout){
                if(!SamePlots(d,pointer,version))yield break;
                var plots=d.APOMOHHDBMM;if(plots==null)continue;
                int count=plots.Count;
                for(int i=0;i<count;i++){
                    if(++probes>=24||clock.Elapsed.TotalMilliseconds>=1){
                        yield return false;probes=0;clock.Restart();
                        if(!Active()||!SamePlots(d,pointer,version))yield break;
                    }
                    var p=plots[i];
                    if(p!=null&&p.CDCOIGLLMGL(b)){empty=true;break;}
                }if(empty)break;
            }if(empty)continue;
            foreach(var (d,x) in rows){
                if(++probes>=24||clock.Elapsed.TotalMilliseconds>=1){yield return false;probes=0;clock.Restart();}
                if(!Active())yield break;
                if(!RenewalVictim(c,d,x,b))continue;
                double before=LocationValue(d,x.POOICJGIGFM,x),after=LocationValue(d,b,x);
                if(!required&&!MaintenancePolicy.WorthMoving(before,after,b.EILLIPCJFLD))continue;
                // Goal construction may trade some income, but must have ample
                // runway and must not remove the city's last economic facility.
                if(required&&after<before&&(rows.Count<2||RenewalCash(c,f)<b.EILLIPCJFLD+30000L))continue;
                double score=(actualTargets.Contains(b.GNBJMIDPNMF)?300000:b.OKEJELMFEKC>0&&CapacityShortfall(c)>0?200000:required?100000:0)+(after-before)/Math.Max(1,b.EILLIPCJFLD)-before*.001;
                if(score>best){best=score;victim=x;target=b;}
            }
        }
        // A previously scanned district may have gained a free site while
        // another district was being scored. Never spend against that plan.
        if(!Active())yield break;
        foreach(var (d,pointer,version) in layout)if(!SamePlots(d,pointer,version))yield break;
        if(victim==null){foreach(bool step in RebuildSteps(c,f,goals))yield return step;yield break;}
        if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor)||!Present(victim.CKACGEEMJAH,victim)
            ||!CanBuild(c,f,target,LocalReserve(c))||!RenewalVictim(c,victim.CKACGEEMJAH,victim,target)||!AIGate("renewal-commit:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,120))yield break;
        var old=victim.POOICJGIGFM;int id=victim.GNBJMIDPNMF;
        var completedGoals=new List<AKDIJHLFNGB>();if(c.PBEIPCKOKGL!=null)foreach(var g in c.PBEIPCKOKGL)if(g!=null&&g.AEALBPBCFNL(c))completedGoals.Add(g);
        float oldProgress=victim.PNOHAKFCNCM;int oldHealth=victim.LKIDHIAAKLF;
        void Convert(){
            Exception error=null;try{victim.IIKDACALCJI(target.GNBJMIDPNMF,false);}catch(Exception e){error=e;}
            bool invalid=false;foreach(var g in completedGoals)if(!g.AEALBPBCFNL(c)){invalid=true;break;}
            if(invalid&&victim.POOICJGIGFM?.GNBJMIDPNMF!=old.GNBJMIDPNMF){
                try{victim.IIKDACALCJI(old.GNBJMIDPNMF,true);}finally{victim.PNOHAKFCNCM=oldProgress;victim.LKIDHIAAKLF=oldHealth;}
                throw new InvalidOperationException($"Renewal invalidated completed goal; restored original city={c.GNBJMIDPNMF} instance={id} old={old.GNBJMIDPNMF} replacement={target.GNBJMIDPNMF}");
            }
            if(error!=null)throw error;
        }
        // Native IIKDACALCJI updates city definition counts, construction progress,
        // district caches AND the loaded scene's Ci_BuildingCtrl. Identical shape
        // and stricter street rule retain the old legal parcel. There is no empty
        // demolition interval, guessed tile mutation, free completion or refund.
        bool done=SpendBuilding(c,f,target,
            Convert,()=>victim.POOICJGIGFM?.GNBJMIDPNMF!=old.GNBJMIDPNMF);
        if(done){nativeZones.Remove(victim.CKACGEEMJAH.Pointer);BookChange($"renewal-replace city={c.GNBJMIDPNMF} instance={id} old={old.GNBJMIDPNMF} new={target.GNBJMIDPNMF} cost={target.EILLIPCJFLD} nativeConstruction=true",c);yield return true;}
    }
}
