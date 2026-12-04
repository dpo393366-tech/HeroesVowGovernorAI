using System;
using System.Collections.Generic;

public sealed partial class StrategicSupport
{
    // A construction target, not a recruitment target: even an empty city must
    // build its unlocked, finite barracks allowance. Count registered work too.
    static Dictionary<string,int> BarracksMissing(DPEPLODJFLG c,GCABJCKPBLL f)
    {
        var result=new Dictionary<string,int>();
        if(c?.EDENKMNBOCG==null||f==null||OOAOLFDEOIM.NFDNLJELMEC==null)return result;
        int scale=(int)c.BBDGOHFAAJH(true);
        foreach(var kv in OOAOLFDEOIM.NFDNLJELMEC){var b=kv.Value;
            if(b==null||b.OKEJELMFEKC<=0||b.ABOLIJHDGIF||b.FNDHJLOHABN==GHDPIEAINGP.Private
                ||!string.IsNullOrEmpty(b.MLPFGCCJPMJ)||b.OMOFNKIGJHG==null||scale<0||scale>=b.OMOFNKIGJHG.Length
                ||b.OMOFNKIGJHG[scale]<=0||!b.LGLHAIIKHEA(f.BJAIOOIOMDF)||!b.OFNLBNBKCGD(c,false))continue;
            // true includes unfinished construction, and the second true counts
            // native upgrades as their base building. Never duplicate a worksite.
            int count=c.NNJENCFINMD(b.GNBJMIDPNMF,true,true)?.Count??0;
            int missing=Math.Max(0,b.OMOFNKIGJHG[scale]-count);
            if(missing>0)result[b.GNBJMIDPNMF]=missing;
        }
        return result;
    }
    static void AddBarracksGoals(DPEPLODJFLG c,GCABJCKPBLL f,GoalPlan goals)
    {
        foreach(var p in BarracksMissing(c,f)){
            goals.Buildings.TryGetValue(p.Key,out int prior);goals.Buildings[p.Key]=Math.Max(prior,p.Value);
            AddNeed(goals,"building:"+p.Key,p.Value,0);
        }
    }
}
