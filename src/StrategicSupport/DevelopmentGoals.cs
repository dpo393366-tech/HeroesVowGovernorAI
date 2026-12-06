using System;
using System.Collections.Generic;

public sealed partial class StrategicSupport
{
    sealed class GoalPlan
    {
        public Dictionary<string,int> Buildings=new();
        public Dictionary<string,DevelopmentPolicy.Need> Needs=new();
    }
    static bool UpgradePreservesRequiredCount(DPEPLODJFLG c,HLPPHMOHLGP old,HLPPHMOHLGP replacement=null){
        if(c.PBEIPCKOKGL==null)return true;
        foreach(var goal in c.PBEIPCKOKGL)if(goal?.EIMKHBHMAAJ!=null)foreach(var q in goal.EIMKHBHMAAJ){
            if(q==null||string.IsNullOrEmpty(q.KAHEPPKCPJB)||(q.KAHEPPKCPJB!=old.GNBJMIDPNMF&&q.KAHEPPKCPJB!=old.MLPFGCCJPMJ))continue;int required=q.IBGKPCKJFOG;
            int count=c.NNJENCFINMD(q.KAHEPPKCPJB,false,true)?.Count??0;
            if(q.DEDODPGACMI==NBEOAEMKHIF.BuildingMax){int scale=(int)c.BBDGOHFAAJH(true);var definition=old;if(q.KAHEPPKCPJB!=old.GNBJMIDPNMF&&!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(q.KAHEPPKCPJB,out definition))return false;if(definition.OMOFNKIGJHG==null||scale<0||scale>=definition.OMOFNKIGJHG.Length)return false;required=definition.OMOFNKIGJHG[scale];}
            else if(q.DEDODPGACMI!=NBEOAEMKHIF.BuildingNum)continue;
            // Native goal checks call NNJENCFINMD(id,false,true): a completed
            // direct upgrade counts toward its base definition's requirement.
            // Do not mistake this in-place upgrade for demolition of the base.
            bool stillCounts=replacement!=null&&(replacement.GNBJMIDPNMF==q.KAHEPPKCPJB||replacement.MLPFGCCJPMJ==q.KAHEPPKCPJB);
            if(required>0&&count<=required&&!stillCounts)return false;
        }return true;
    }
    static void AddNeed(GoalPlan plan,string key,double target,double current)
    {
        double missing=Math.Max(0,target-current);if(missing<=0)return;
        if(!plan.Needs.TryGetValue(key,out var prior)||missing>prior.Missing)
            plan.Needs[key]=new(){Missing=missing,Target=Math.Max(1,target)};
    }
    static GoalPlan ReadGoals(DPEPLODJFLG c)
    {
        var plan=new GoalPlan();if(c.PBEIPCKOKGL==null)return plan;
        int scale=(int)c.BBDGOHFAAJH(true);
        var pending=new List<AKDIJHLFNGB>();
        foreach(var goal in c.PBEIPCKOKGL)
            if(goal!=null&&!goal.JEEIEPDMEEH&&goal.DKLNNBIEKJD<=scale&&goal.EIMKHBHMAAJ!=null&&!goal.AEALBPBCFNL(c))pending.Add(goal);
        if(pending.Count==0)return plan;
        // Registered construction already consumes a place and is a committed
        // investment. Use it as a floor for planned output, not a second addition
        // to native totals (which may already include part of that output).
        double projectedCommerce=0,projectedAgriculture=0,projectedMoney=0,projectedFood=0,projectedSecurity=0,projectedPopular=0;
        var registered=new Dictionary<string,int>();
        if(c.EDENKMNBOCG!=null)foreach(var d in c.EDENKMNBOCG){
            if(d?.FHEGCDAKJMK==null)continue;
            foreach(var x in d.FHEGCDAKJMK){var b=x?.POOICJGIGFM;if(b==null)continue;
                registered.TryGetValue(b.GNBJMIDPNMF,out int n);registered[b.GNBJMIDPNMF]=n+1;
                if(!string.IsNullOrEmpty(b.MLPFGCCJPMJ)&&b.MLPFGCCJPMJ!=b.GNBJMIDPNMF){registered.TryGetValue(b.MLPFGCCJPMJ,out int baseN);registered[b.MLPFGCCJPMJ]=baseN+1;}
                projectedCommerce+=Math.Max(0,b.NEIBKFDGBHP);projectedAgriculture+=Math.Max(0,b.LKAFCIJDKIM);
                projectedMoney+=Math.Max(0,b.GIIPKLLADOL);projectedFood+=Math.Max(0,b.HEMDOBOJALD);
                projectedSecurity+=Math.Max(0,b.AFNPFKDFJGN);projectedPopular+=Math.Max(0,b.CPPMGBHOPKJ);
            }
        }
        // These native totals scan city data. A building-count goal must not
        // pay for all six unrelated income/flow calculations on every probe.
        var values=new Dictionary<NBEOAEMKHIF,double>();var counts=new Dictionary<string,int>();
        double Value(NBEOAEMKHIF kind){
            if(values.TryGetValue(kind,out double value))return value;
            switch(kind){
                case NBEOAEMKHIF.CityCommerce:value=Math.Max(c.IDELHPCACNK(),projectedCommerce);break;
                case NBEOAEMKHIF.CityAgriculture:value=Math.Max(c.AGEOGJAODDA(),projectedAgriculture);break;
                case NBEOAEMKHIF.CityMoneyIncome:value=Math.Max(c.ILNNDNOPGGK(),projectedMoney);break;
                case NBEOAEMKHIF.CityFoodIncome:value=Math.Max(c.KEPCMCNEJBC(false),projectedFood);break;
                case NBEOAEMKHIF.CitySecurity:value=Math.Max(c.EMGMHODBFIA(c.AMPFPDCFKML.FCCCAEMCIEL),projectedSecurity);break;
                case NBEOAEMKHIF.CityPopularFeel:value=Math.Max(c.OACPGDMDHGH(),projectedPopular);break;
            }
            values[kind]=value;return value;
        }
        foreach(var goal in pending){
            foreach(var condition in goal.EIMKHBHMAAJ){
                if(condition==null)continue;int target=condition.IBGKPCKJFOG;
                switch(condition.DEDODPGACMI){
                    case NBEOAEMKHIF.CityCommerce:AddNeed(plan,"commerce",target,Value(condition.DEDODPGACMI));break;
                    case NBEOAEMKHIF.CityAgriculture:AddNeed(plan,"agriculture",target,Value(condition.DEDODPGACMI));break;
                    case NBEOAEMKHIF.CityMoneyIncome:AddNeed(plan,"money",target,Value(condition.DEDODPGACMI));break;
                    case NBEOAEMKHIF.CityFoodIncome:AddNeed(plan,"food",target,Value(condition.DEDODPGACMI));break;
                    case NBEOAEMKHIF.CitySecurity:AddNeed(plan,"security",target,Value(condition.DEDODPGACMI));break;
                    case NBEOAEMKHIF.CityPopularFeel:AddNeed(plan,"popular",target,Value(condition.DEDODPGACMI));break;
                    case NBEOAEMKHIF.TwoBlockCommerce:AddDistrictNeeds(plan,c,true,target);break;
                    case NBEOAEMKHIF.TwoBlockAgriculture:AddDistrictNeeds(plan,c,false,target);break;
                }
                if(string.IsNullOrEmpty(condition.KAHEPPKCPJB))continue;
                int required=target;
                if(condition.DEDODPGACMI==NBEOAEMKHIF.BuildingMax){
                    if(!OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(condition.KAHEPPKCPJB,out var b)||b.OMOFNKIGJHG==null||scale<0||scale>=b.OMOFNKIGJHG.Length)continue;
                    required=b.OMOFNKIGJHG[scale];
                }else if(condition.DEDODPGACMI!=NBEOAEMKHIF.BuildingNum)continue;
                if(!counts.TryGetValue(condition.KAHEPPKCPJB,out int current))counts[condition.KAHEPPKCPJB]=current=c.NNJENCFINMD(condition.KAHEPPKCPJB,false,true)?.Count??0;
                registered.TryGetValue(condition.KAHEPPKCPJB,out int planned);current=Math.Max(current,planned);
                if(required>current){plan.Buildings.TryGetValue(condition.KAHEPPKCPJB,out int n);plan.Buildings[condition.KAHEPPKCPJB]=Math.Max(n,required-current);AddNeed(plan,"building:"+condition.KAHEPPKCPJB,required,current);}
            }
        }
        return plan;
    }
    static void AddDistrictNeeds(GoalPlan plan,DPEPLODJFLG city,bool commerce,int target)
    {
        if(city.EDENKMNBOCG==null||target<=0)return;
        var deficits=new List<(FNAFEMNNBKP District,double Current)>();int complete=0;
        foreach(var d in city.EDENKMNBOCG){
            if(d==null||d.MNDPBCDFIEL!=IPLHPBPEJGB.Public)continue;
            double planned=0;if(d.FHEGCDAKJMK!=null)foreach(var x in d.FHEGCDAKJMK)if(x?.POOICJGIGFM!=null)planned+=Math.Max(0,commerce?x.POOICJGIGFM.NEIBKFDGBHP:x.POOICJGIGFM.LKAFCIJDKIM);
            double current=Math.Max(commerce?d.FIOEKALDGAE():d.ONOELHPCIHK(),planned);
            if(current>=target){complete++;continue;}
            deficits.Add((d,current));
        }
        deficits.Sort((a,b)=>b.Current.CompareTo(a.Current));
        for(int i=0;i<Math.Min(Math.Max(0,2-complete),deficits.Count);i++)
            AddNeed(plan,(commerce?"block-commerce:":"block-agriculture:")+deficits[i].District.GNBJMIDPNMF,target,deficits[i].Current);
    }
    static Dictionary<string,double> GoalContributions(DistrictPlan d,HLPPHMOHLGP b)
        =>new(){["commerce"]=Math.Max(0,b.NEIBKFDGBHP),["agriculture"]=Math.Max(0,b.LKAFCIJDKIM),
            ["money"]=Math.Max(0,b.GIIPKLLADOL)+Math.Max(0,d.Money*b.MOLPEOHMOOH),["food"]=Math.Max(0,b.HEMDOBOJALD)+Math.Max(0,d.Food*b.MIDGFAILFON),
            ["security"]=Math.Max(0,b.AFNPFKDFJGN),["popular"]=Math.Max(0,b.CPPMGBHOPKJ),
            ["block-commerce:"+d.District.GNBJMIDPNMF]=Math.Max(0,b.NEIBKFDGBHP),["block-agriculture:"+d.District.GNBJMIDPNMF]=Math.Max(0,b.LKAFCIJDKIM),
            ["building:"+b.GNBJMIDPNMF]=1};
    static double GoalBenefit(GoalPlan g,DistrictPlan d,HLPPHMOHLGP b)
        =>DevelopmentPolicy.GoalGain(g.Needs,new DevelopmentPolicy.Action{Gains=GoalContributions(d,b)},Array.Empty<DevelopmentPolicy.Action>());
}
