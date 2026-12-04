using System;
using System.Collections.Generic;
public sealed partial class StrategicSupport {
 static int CapacityShortfall(DPEPLODJFLG c){
  var state=ObserveCapacity(c);if(state==null)return 0;
  int shortage=Math.Max(0,state.Units-state.Capacity);if(shortage==0)return 0;
  // Effective capacity can have faction multipliers. Wait for a committed
  // expansion instead of guessing that multiplier and overbuilding on each tick.
  if(c.EDENKMNBOCG!=null)foreach(var d in c.EDENKMNBOCG)if(d?.MNDPBCDFIEL==IPLHPBPEJGB.Public&&d.FHEGCDAKJMK!=null)foreach(var x in d.FHEGCDAKJMK){
   var b=x?.POOICJGIGFM;if(b==null||Completed(x)||b.OKEJELMFEKC<=0)continue;
   int old=0;if(!string.IsNullOrEmpty(b.MLPFGCCJPMJ)&&OOAOLFDEOIM.NFDNLJELMEC.TryGetValue(b.MLPFGCCJPMJ,out var basis))old=Math.Max(0,basis.OKEJELMFEKC);
   if(b.OKEJELMFEKC>old)return 0;
  }return shortage;
 }
 static GoalPlan ReadRenewalGoals(DPEPLODJFLG c,GCABJCKPBLL f){var goals=ReadGoals(c);AddCapacityGoal(c,f,goals);return goals;}
 static void AddCapacityGoal(DPEPLODJFLG c,GCABJCKPBLL f,GoalPlan goals){
  AddBarracksGoals(c,f,goals);
  int shortage=CapacityShortfall(c);if(shortage<=0)return;
  HLPPHMOHLGP best=null;double value=0;var rejected=new List<string>();
  foreach(var kv in OOAOLFDEOIM.NFDNLJELMEC){var b=kv.Value;if(b==null||b.OKEJELMFEKC<=0||!string.IsNullOrEmpty(b.MLPFGCCJPMJ))continue;
   string reason=BuildBlock(c,f,b,LocalReserve(c));if(reason!=null){if(rejected.Count<20)rejected.Add(b.GNBJMIDPNMF+":"+reason);continue;}
   double score=(double)Math.Min(shortage,b.OKEJELMFEKC)/Math.Max(1,b.EILLIPCJFLD);
   if(score>value){value=score;best=b;}
  }
  // This is an internal emergency target; native city goals are never edited.
  if(best!=null){goals.Buildings.TryGetValue(best.GNBJMIDPNMF,out int existing);goals.Buildings[best.GNBJMIDPNMF]=Math.Max(1,existing);AddNeed(goals,"building:"+best.GNBJMIDPNMF,1,0);}
  if(Gate("capacity-plan:"+c.GNBJMIDPNMF,30))Note($"capacity-plan city={c.GNBJMIDPNMF} shortage={shortage} target={best?.GNBJMIDPNMF} blocked=[{string.Join(";",rejected)}]");
 }
}
