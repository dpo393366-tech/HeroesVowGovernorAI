using System;
using System.Collections.Generic;
using System.Diagnostics;
using BepInEx.Configuration;

public sealed partial class StrategicSupport
{
    static ConfigEntry<bool> maintenance,repairBuildings,upgradeBuildings,relocateBuildings,demolishBuildings;
    sealed class RemodelJob {public BKBIKJFPJJC Old,Replacement;public FNAFEMNNBKP Source,Target;public string Faction,Governor,Definition;}
    static readonly Dictionary<string,RemodelJob> remodelJobs=new();
    void ConfigureMaintenance()
    {
        maintenance=Config.Bind("Maintenance","Enabled",true,"Repair/upgrade public buildings in AI-managed cities outside sieges; destructive remodeling is deferred in the currently loaded city.");
        repairBuildings=Config.Bind("Maintenance","Repair",true,"Pay for extra durability repair, up to 25 percent per management visit; passive native repair continues.");
        upgradeBuildings=Config.Bind("Maintenance","Upgrade",true,"Buy affordable native upgrades without bypassing research, prerequisites, costs or construction time.");
        relocateBuildings=Config.Bind("Maintenance","Relocate",true,"Build a replacement in a more productive district; retire the old building only after its replacement is complete. Requires Demolish.");
        demolishBuildings=Config.Bind("Maintenance","Demolish",true,"Retire misplaced duplicate economic buildings only when a completed replacement exists and city requirements remain protected.");
    }
    static bool Completed(BKBIKJFPJJC x)=>x!=null&&!x.FGJGKGCCBOE()&&float.IsFinite(x.PNOHAKFCNCM)&&float.IsFinite(x.HBEBOCNGAFE);
    static bool PublicBuilding(DPEPLODJFLG c,FNAFEMNNBKP d,BKBIKJFPJJC x)
        =>d!=null&&d.MNDPBCDFIEL==IPLHPBPEJGB.Public&&d.JAPMDGNEFOE?.Pointer==c.Pointer
        &&x!=null&&x.CKACGEEMJAH?.Pointer==d.Pointer&&x.POOICJGIGFM!=null&&!x.NDCPPOJGCEL;
    static bool Present(FNAFEMNNBKP d,BKBIKJFPJJC x)
    {
        if(d?.FHEGCDAKJMK==null||x==null)return false;
        foreach(var a in d.FHEGCDAKJMK)if(a?.Pointer==x.Pointer)return true;return false;
    }
    static bool OccupiedBuilding(BKBIKJFPJJC x)=>x.NPPGECGIAKF!=0||!string.IsNullOrEmpty(x.MNCLJJEGBJB)
        ||(x.BJKBMIBJOOD?.Count??0)>0||(x.LNMEBMEGGHG?.Count??0)>0;
    static bool SpendMaintenance(DPEPLODJFLG c,GCABJCKPBLL f,int cost,int tech,int strategy,Action execute,Func<bool> changed)
    {
        int local=LocalReserve(c);
        if(cost<0||tech<0||strategy<0||f.MILFBNOMBDM<tech||strategy>0&&SpendableStrategy(f)<strategy
            ||!InvestmentPolicy.CanPurchase(f.HEJGKKKAHMB,c.AMPFPDCFKML.HEJGKKKAHMB,cost,InvestmentReserve(f),local))return false;
        int transfer=InvestmentPolicy.TransferForPurchase(f.HEJGKKKAHMB,c.AMPFPDCFKML.HEJGKKKAHMB,cost,InvestmentReserve(f),local);
        var row=c.AMPFPDCFKML;int cash=row.HEJGKKKAHMB,treasury=f.HEJGKKKAHMB,t=f.MILFBNOMBDM,s=f.LOJDPCMEOKM;
        bool paid=false;
        try{
            f.HEJGKKKAHMB=treasury-transfer;row.HEJGKKKAHMB=cash+transfer-cost;
            f.MILFBNOMBDM=t-tech;f.LOJDPCMEOKM=s-strategy;paid=true;
            var nativeClock=Stopwatch.StartNew();
            try{execute();return changed();}finally{if(nativeClock.Elapsed.TotalMilliseconds>=8)Note($"maintenance-native city={c.GNBJMIDPNMF} elapsedMs={nativeClock.Elapsed.TotalMilliseconds:F2} cost={cost}");}
        }finally{
            // A native scene/cache refresh can throw after changing saved data.
            // Retain the payment whenever the data changed, including partial changes.
            if(paid&&changed()){var cycle=Budget(f);cycle.ConstructionSpent=(int)Math.Min(int.MaxValue,(long)cycle.ConstructionSpent+transfer);}
            else {f.HEJGKKKAHMB=treasury;row.HEJGKKKAHMB=cash;f.MILFBNOMBDM=t;f.LOJDPCMEOKM=s;}
        }
    }
    static double LocationValue(FNAFEMNNBKP d,HLPPHMOHLGP b,BKBIKJFPJJC omit=null,KCAOHCMKIMB p=null)
    {
        var baseline=DistrictEffects(d,omit==null?null:new[]{omit});var before=BuildingEffectsPolicy.Evaluate(baseline);
        var added=BuildingProfile(b,d.GNBJMIDPNMF,p!=null?PlotCells(p):BuildingCells(omit));
        baseline.Add(added);return BuildingEffectsPolicy.Evaluate(baseline).Value-before.Value;
    }

    static bool PreservesOutputs(HLPPHMOHLGP a,HLPPHMOHLGP b)=>b.GIIPKLLADOL>=a.GIIPKLLADOL&&b.HEMDOBOJALD>=a.HEMDOBOJALD
        &&b.NEIBKFDGBHP>=a.NEIBKFDGBHP&&b.LKAFCIJDKIM>=a.LKAFCIJDKIM&&b.AFNPFKDFJGN>=a.AFNPFKDFJGN&&b.CPPMGBHOPKJ>=a.CPPMGBHOPKJ
        &&b.MOLPEOHMOOH>=a.MOLPEOHMOOH&&b.MIDGFAILFON>=a.MIDGFAILFON&&b.LPMNEFJMLDE>=a.LPMNEFJMLDE&&b.PMMKDHBCOPO>=a.PMMKDHBCOPO
        &&b.OKEJELMFEKC>=a.OKEJELMFEKC&&b.LKIDHIAAKLF>=a.LKIDHIAAKLF&&BuildingEffectsPolicy.PreservesUtility(BuildingProfile(a,""),BuildingProfile(b,""));
    static bool CanUpgrade(DPEPLODJFLG c,GCABJCKPBLL f,BKBIKJFPJJC x,HLPPHMOHLGP b)=>UpgradeBlock(c,f,x,b)==null;
    static string UpgradeBlock(DPEPLODJFLG c,GCABJCKPBLL f,BKBIKJFPJJC x,HLPPHMOHLGP b){
        var a=x?.POOICJGIGFM;
        if(a==null||b==null||b.GNBJMIDPNMF==a.GNBJMIDPNMF||b.MLPFGCCJPMJ!=a.GNBJMIDPNMF)return "not-direct-upgrade";
        if(b.FNDHJLOHABN==GHDPIEAINGP.Private||b.ABOLIJHDGIF||b.EILLIPCJFLD<0||b.DMOLOMJCFJH<0||b.GJHNPFMIBAC<0)return "invalid-or-private";
        if(b.NPELFPKLIKE!=a.NPELFPKLIKE||b.GPLBPOGEPLO!=a.GPLBPOGEPLO)return "different-footprint";
        if(NativeUpgradePointsBanned(f,b))return "native-upgrade-points-disabled";
        if(!HasMaterials(f,b))return "materials";
        if(!PreservesOutputs(a,b))return "output-loss";
        if(!CivicReplacement(c,new[]{x},b))return "civic-or-population-loss";
        if(!UpgradePreservesRequiredCount(c,a,b))return "goal-count";
        var seen=new HashSet<string>{b.GNBJMIDPNMF};var node=a;
        for(int depth=0;node!=null;depth++){
            if(depth>=32||!seen.Add(node.GNBJMIDPNMF))return "cyclic-chain";
            if(string.IsNullOrEmpty(node.MLPFGCCJPMJ))break;
            if(!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(node.MLPFGCCJPMJ,out node))return "missing-base-definition";
        }
        if(!b.LGLHAIIKHEA(f.BJAIOOIOMDF))return "technology";
        if(!b.OFNLBNBKCGD(c,false))return "prerequisite";
        if(b.GMELNFHINBM(c,false))return "native-limit";
        if(f.MILFBNOMBDM<b.DMOLOMJCFJH||b.GJHNPFMIBAC>0&&SpendableStrategy(f)<b.GJHNPFMIBAC)return "points";
        return InvestmentPolicy.CanPurchase(f.HEJGKKKAHMB,c.AMPFPDCFKML.HEJGKKKAHMB,b.EILLIPCJFLD,InvestmentReserve(f),LocalReserve(c))?null:"cash-reserve";
    }
    static bool Retirable(DPEPLODJFLG c,FNAFEMNNBKP d,BKBIKJFPJJC x)
    {
        var b=x.POOICJGIGFM;
        if(!Completed(x)||OccupiedBuilding(x)||!b.FJIIHICBLAL||b.ABOLIJHDGIF||EconomicKind(b)==0
            ||!string.IsNullOrEmpty(b.MLPFGCCJPMJ)||(int)b.IODOLFOFCNO!=0||b.LLCGDDNJKBC!=0
            ||b.OKEJELMFEKC!=0||b.OFKLBMCENIE!=0||b.EIEKEKEAIEL!=0||b.AFNPFKDFJGN!=0||b.CPPMGBHOPKJ!=0
            ||b.MILFBNOMBDM!=0||b.LOJDPCMEOKM!=0||b.MMACBOMJFCD!=0||b.EMPHMALIFNJ!=0||b.EKGPDGMCDPP!=0||b.FNILJPJCDFK!=0||b.LGOPGCEHEMA!=0||FoodEmergency(c))return false;
        // Preserve every explicit city goal (including already achieved goals),
        // and buildings referenced as a prerequisite by any registered definition.
        if(c.PBEIPCKOKGL!=null)foreach(var goal in c.PBEIPCKOKGL){if(goal?.EIMKHBHMAAJ==null)continue;foreach(var condition in goal.EIMKHBHMAAJ){
            if(condition==null)continue;
            if(condition.KAHEPPKCPJB==b.GNBJMIDPNMF)return false;
            if(condition.DEDODPGACMI==NBEOAEMKHIF.TwoBlockCommerce&&b.NEIBKFDGBHP>0&&d.FIOEKALDGAE()>=condition.IBGKPCKJFOG&&d.FIOEKALDGAE()-b.NEIBKFDGBHP<condition.IBGKPCKJFOG)return false;
            if(condition.DEDODPGACMI==NBEOAEMKHIF.TwoBlockAgriculture&&b.LKAFCIJDKIM>0&&d.ONOELHPCIHK()>=condition.IBGKPCKJFOG&&d.ONOELHPCIHK()-b.LKAFCIJDKIM<condition.IBGKPCKJFOG)return false;
            if(condition.DEDODPGACMI==NBEOAEMKHIF.CityCommerce&&c.IDELHPCACNK()>=condition.IBGKPCKJFOG&&c.IDELHPCACNK()-b.NEIBKFDGBHP<condition.IBGKPCKJFOG)return false;
            if(condition.DEDODPGACMI==NBEOAEMKHIF.CityAgriculture&&c.AGEOGJAODDA()>=condition.IBGKPCKJFOG&&c.AGEOGJAODDA()-b.LKAFCIJDKIM<condition.IBGKPCKJFOG)return false;
            // Income can include faction/mod multipliers; retain completed income
            // milestones rather than assuming an unverified marginal tax formula.
            if(goal.AEALBPBCFNL(c)&&(condition.DEDODPGACMI==NBEOAEMKHIF.CityMoneyIncome||condition.DEDODPGACMI==NBEOAEMKHIF.CityFoodIncome))return false;
        }}
        foreach(var kv in OOAOLFDEOIM.NFDNLJELMEC)if(!string.IsNullOrEmpty(kv.Value?.EJKGJDFEGKE)&&kv.Value.EJKGJDFEGKE.Contains(b.GNBJMIDPNMF,StringComparison.Ordinal))return false;
        return true;
    }
    static List<FNAFEMNNBKP> DistrictSnapshot(DPEPLODJFLG c){var a=new List<FNAFEMNNBKP>();foreach(var d in c.EDENKMNBOCG)a.Add(d);return a;}
    static List<KCAOHCMKIMB> PlotSnapshot(FNAFEMNNBKP d){var a=new List<KCAOHCMKIMB>();foreach(var p in d.APOMOHHDBMM)a.Add(p);return a;}
    static bool MaintainCity(DPEPLODJFLG c,GCABJCKPBLL f){bool changed=false;foreach(bool step in MaintenanceSteps(c,f))changed|=step;return changed;}
    static IEnumerable<bool> MaintenanceSteps(DPEPLODJFLG c,GCABJCKPBLL f)
    {
        if(!maintenance.Value||!Eligible(c,out var owner)||owner.Pointer!=f.Pointer||c.NPKOEOFGNCK()
            ||!AIGate("maintain:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,10)||c.EDENKMNBOCG==null)yield break;
        foreach(var step in RepairWallRegistrations(c,f))yield return step;
        string governor=c.AMPFPDCFKML.LDLIJCDHLGO;var world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;var definitions=new List<HLPPHMOHLGP>();foreach(var kv in OOAOLFDEOIM.NFDNLJELMEC)definitions.Add(kv.Value);var rows=new List<(FNAFEMNNBKP d,BKBIKJFPJJC x)>();
        foreach(var d in c.EDENKMNBOCG){if(d?.FHEGCDAKJMK==null)continue;foreach(var x in d.FHEGCDAKJMK)if(PublicBuilding(c,d,x))rows.Add((d,x));}
        // Most damaged facilities first, so enumeration order cannot starve repair.
        rows.Sort((a,b)=>((double)a.x.LKIDHIAAKLF/Math.Max(1,a.x.POOICJGIGFM.LKIDHIAAKLF)).CompareTo((double)b.x.LKIDHIAAKLF/Math.Max(1,b.x.POOICJGIGFM.LKIDHIAAKLF)));
        if(repairBuildings.Value)foreach(var (d,x) in rows){yield return false;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor))yield break;if(!Present(d,x)||!PublicBuilding(c,d,x))continue;var b=x.POOICJGIGFM;if(!Completed(x)||b.ABOLIJHDGIF||b.LKIDHIAAKLF<=0||x.LKIDHIAAKLF>=b.LKIDHIAAKLF)continue;
            int before=x.LKIDHIAAKLF,amount=MaintenancePolicy.RepairAmount(before,b.LKIDHIAAKLF),cost=MaintenancePolicy.RepairCost(b.EILLIPCJFLD,amount,b.LKIDHIAAKLF);
            if(SpendMaintenance(c,f,cost,0,0,()=>x.FGBJMMPDHIA(amount),()=>x.LKIDHIAAKLF!=before)){
                Note($"maintain repair city={c.GNBJMIDPNMF} building={b.GNBJMIDPNMF} hp={before}->{x.LKIDHIAAKLF} cost={cost}");yield return true;break;
            }
        }

        // A missing barracks slot takes precedence over discretionary upgrades
        // and relocation; repairs above preserve facilities already in use.
        if(construction.Value&&BarracksMissing(c,f).Count>0)yield break;
        if(upgradeBuildings.Value){
            var upgradeIndex=new Dictionary<string,List<HLPPHMOHLGP>>();
            foreach(var b in definitions)if(b!=null&&!string.IsNullOrEmpty(b.MLPFGCCJPMJ)){if(!upgradeIndex.TryGetValue(b.MLPFGCCJPMJ,out var list))upgradeIndex[b.MLPFGCCJPMJ]=list=new();list.Add(b);}
            var upgraded=new HashSet<IntPtr>();
            for(int pass=0;pass<8;pass++){
            // Each purchase resumes on a later queue slice and reevaluates the
            // remaining candidates against current costs, limits and city state.
            if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor)||!upgradeBuildings.Value)yield break;
            if(construction.Value&&BarracksMissing(c,f).Count>0)yield break;
            int capacityDeficit=CapacityShortfall(c);
            BKBIKJFPJJC selected=null;HLPPHMOHLGP target=null;double score=0;
            var upgradeBlocks=new List<string>();int upgradeCandidates=0;
            foreach(var (d,x) in rows){yield return false;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor))yield break;if(upgraded.Contains(x.Pointer)||!Present(d,x)||!PublicBuilding(c,d,x))continue;if(!Completed(x)||OccupiedBuilding(x))continue;var a=x.POOICJGIGFM;
                if(!upgradeIndex.TryGetValue(a.GNBJMIDPNMF,out var upgrades))continue;
                foreach(var b in upgrades){yield return false;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor))yield break;if(!Present(d,x)||!PublicBuilding(c,d,x)||!Completed(x)||OccupiedBuilding(x))break;
                    upgradeCandidates++;string blocked=b.OKEJELMFEKC>a.OKEJELMFEKC&&capacityDeficit==0&&(c.AMPFPDCFKML.PBJLDMLAPFH?.Count??0)>c.PADAAGAGELK()?"capacity-expansion-pending":UpgradeBlock(c,f,x,b);if(blocked!=null){if(upgradeBlocks.Count<40)upgradeBlocks.Add(a.GNBJMIDPNMF+"->"+b.GNBJMIDPNMF+":"+blocked);continue;}
                    double gain=LocationValue(d,b,x)-LocationValue(d,a,x)+(b.NEIBKFDGBHP-a.NEIBKFDGBHP+b.LKAFCIJDKIM-a.LKAFCIJDKIM)*20+(b.OKEJELMFEKC-a.OKEJELMFEKC)*100+(b.AFNPFKDFJGN-a.AFNPFKDFJGN+b.CPPMGBHOPKJ-a.CPPMGBHOPKJ)*100;
                    if(gain<=0)continue;double value=gain/Math.Max(1,b.EILLIPCJFLD);if(capacityDeficit>0&&b.OKEJELMFEKC>a.OKEJELMFEKC)value+=1000000;if(value>score){score=value;selected=x;target=b;}
                }

            }
            if(Gate("upgrade-audit:"+c.GNBJMIDPNMF,30))Note($"upgrade-audit city={c.GNBJMIDPNMF} candidates={upgradeCandidates} selected={target?.GNBJMIDPNMF} blocked=[{string.Join(";",upgradeBlocks)}]");
            if(selected!=null&&Present(selected.CKACGEEMJAH,selected)&&Completed(selected)&&!OccupiedBuilding(selected)&&CanUpgrade(c,f,selected,target)){var old=selected.POOICJGIGFM;var oldProgress=selected.PNOHAKFCNCM;
                if(SpendBuilding(c,f,target,()=>selected.IIKDACALCJI(target.GNBJMIDPNMF,false),()=>selected.POOICJGIGFM?.Pointer!=old.Pointer||selected.PNOHAKFCNCM!=oldProgress)){
                    upgraded.Add(selected.Pointer);
                    BookChange($"maintain upgrade city={c.GNBJMIDPNMF} building={old.GNBJMIDPNMF}->{target.GNBJMIDPNMF} batch={upgraded.Count}/8",c);yield return true;continue;
                }
            }
            break;
            }
            // Do not mix demolition/relocation into a visit that just changed
            // building definitions. The next visit obtains a fresh snapshot.
            if(upgraded.Count>0)yield break;
        }
        if(FDJBDOAONLG.LFKFFHMDMCI?.Pointer==c.Pointer||!demolishBuildings.Value)yield break;
        if(remodelJobs.TryGetValue(c.GNBJMIDPNMF,out var job)){
            if(job.Faction!=f.GOFNAOOIJBI||job.Governor!=c.AMPFPDCFKML.LDLIJCDHLGO||!Present(job.Source,job.Old)||!Present(job.Target,job.Replacement)
                ||!PublicBuilding(c,job.Source,job.Old)||!PublicBuilding(c,job.Target,job.Replacement)||job.Old.POOICJGIGFM.GNBJMIDPNMF!=job.Definition
                ||job.Replacement.POOICJGIGFM.GNBJMIDPNMF!=job.Definition){remodelJobs.Remove(c.GNBJMIDPNMF);yield break;}
            var b=job.Old.POOICJGIGFM;
            if(!Completed(job.Replacement)||job.Replacement.LKIDHIAAKLF<b.LKIDHIAAKLF||!Retirable(c,job.Source,job.Old))yield break;
            if(!MaintenancePolicy.WorthMoving(LocationValue(job.Source,b,job.Old),LocationValue(job.Target,b,job.Replacement),b.EILLIPCJFLD)){remodelJobs.Remove(c.GNBJMIDPNMF);yield break;}
            if(!AIGate("remodel:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,120))yield break;
            job.Source.HPGIBKCLPBH(job.Old);
            if(!Present(job.Source,job.Old)){remodelJobs.Remove(c.GNBJMIDPNMF);BookChange($"maintain demolish city={c.GNBJMIDPNMF} building={b.GNBJMIDPNMF} replacement={job.Replacement.GNBJMIDPNMF}",c);yield return true;yield break;}
            yield break;
        }
        foreach(var (d,x) in rows){yield return false;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor))yield break;if(!Present(d,x)||!PublicBuilding(c,d,x))continue;var b=x.POOICJGIGFM;int kind=EconomicKind(b),zone=DistrictZone(d);
            if(zone==0||kind==0||zone==kind||!Retirable(c,d,x))continue;
            double oldValue=LocationValue(d,b,x);bool replacementExists=false;
            foreach(var (other,y) in rows){if(other.Pointer==d.Pointer||y.POOICJGIGFM.GNBJMIDPNMF!=b.GNBJMIDPNMF||DistrictZone(other)!=kind)continue;
                replacementExists=true;
            }
            if(replacementExists||!relocateBuildings.Value||!CanBuild(c,f,b,LocalReserve(c)))continue;
            foreach(var other in DistrictSnapshot(c)){if(other==null||other.Pointer==d.Pointer||other.MNDPBCDFIEL!=IPLHPBPEJGB.Public||other.JAPMDGNEFOE?.Pointer!=c.Pointer||other.APOMOHHDBMM==null||DistrictZone(other)!=kind)continue;
                foreach(var p in PlotSnapshot(other)){yield return false;if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=world||!CurrentCity(c,f,governor))yield break;if(!Present(d,x)||!Retirable(c,d,x))break;if(p==null||p.CKACGEEMJAH?.Pointer!=other.Pointer||!p.CDCOIGLLMGL(b)||!MaintenancePolicy.WorthMoving(oldValue,LocationValue(other,b,null,p),b.EILLIPCJFLD))continue;
                    if(!AIGate("remodel:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,120))yield break;
                    int count=other.FHEGCDAKJMK.Count;var before=new HashSet<IntPtr>();foreach(var item in other.FHEGCDAKJMK)before.Add(item.Pointer);
                    void CreateReplacement(){try{other.LLBMGBBFGBK(b,p);}finally{
                        foreach(var created in other.FHEGCDAKJMK)if(!before.Contains(created.Pointer)&&created.POOICJGIGFM?.GNBJMIDPNMF==b.GNBJMIDPNMF){
                            remodelJobs[c.GNBJMIDPNMF]=new RemodelJob{Old=x,Replacement=created,Source=d,Target=other,Faction=f.GOFNAOOIJBI,Governor=c.AMPFPDCFKML.LDLIJCDHLGO,Definition=b.GNBJMIDPNMF};break;
                        }
                    }}
                    if(SpendBuilding(c,f,b,CreateReplacement,()=>other.FHEGCDAKJMK.Count>count)){
                        BookChange($"maintain relocate-build city={c.GNBJMIDPNMF} building={b.GNBJMIDPNMF} from={d.GNBJMIDPNMF} to={other.GNBJMIDPNMF}; original retained until completion",c);yield return true;yield break;
                    }
                }
            }

        }
        yield break;
    }
}
