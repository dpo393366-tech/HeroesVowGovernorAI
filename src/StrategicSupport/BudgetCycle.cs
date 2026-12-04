using System;
using System.Collections.Generic;

public sealed partial class StrategicSupport
{
    sealed class BudgetWindow{public long Until;public int RecruitmentCap,ConstructionCap,ConstructionSpent;}
    static readonly Dictionary<string,BudgetWindow> budgets=new();
    static BudgetWindow Budget(GCABJCKPBLL f){
        if(!budgets.TryGetValue(f.GOFNAOOIJBI,out var b)||Environment.TickCount64>=b.Until){
            long spare=Math.Max(0L,(long)f.HEJGKKKAHMB-reserveCash.Value);
            budgets[f.GOFNAOOIJBI]=b=new(){Until=Environment.TickCount64+10000,
                RecruitmentCap=(int)Math.Min(cityLimit.Value,spare*budgetShare.Value),
                ConstructionCap=(int)Math.Min(int.MaxValue,Math.Max(0L,(long)f.HEJGKKKAHMB-investmentTreasuryReserve.Value))};
        }
        return b;
    }
    static int InvestmentReserve(GCABJCKPBLL f){var b=Budget(f);return Math.Max(SharedReserve(f),f.HEJGKKKAHMB-Math.Max(0,b.ConstructionCap-b.ConstructionSpent));}
    static bool FoodEmergency(DPEPLODJFLG c){
        long soldiers=0;if(c.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null)soldiers+=Math.Max(0,a.CMHBAAEHCPF);
        return c.AMPFPDCFKML.CJOMACINGIP<Math.Max(1,soldiers*5);
    }
}
