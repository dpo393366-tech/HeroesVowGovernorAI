using System;
using System.Collections.Generic;
public sealed partial class StrategicSupport {
 sealed class CivicFlow {public double Popular,Security,Population;}
 static long civicSlice=-1;static readonly Dictionary<IntPtr,CivicFlow> sliceCivic=new();
 static CivicFlow ReadCivicFlow(DPEPLODJFLG c){
  if(!WorkQueue.InStep)return ReadCivicFlowFresh(c);
  if(civicSlice!=WorkQueue.StepToken){sliceCivic.Clear();civicSlice=WorkQueue.StepToken;}
  if(!sliceCivic.TryGetValue(c.Pointer,out var flow))sliceCivic[c.Pointer]=flow=ReadCivicFlowFresh(c);return flow;
 }
 static void InvalidatePlanningReads(){sliceCivic.Clear();slicePopulation.Clear();}
 static CivicFlow ReadCivicFlowFresh(DPEPLODJFLG c){
  int a=0,b=0,d=0,e=0,g=0;
  // Same monthly flow calculations as the city UI. Current stock (even 1000)
  // is deliberately not evidence of sustainable normal growth.
  int popular=c.CIFHLCIMNPK(out a,out b,out d,out e,out g);
  popular-=Math.Min(0,c.MGPMFPAANDA((IJDNELDJAKH)5,""));
  a=b=d=e=0;int security=c.KDIGHBKAADF(out a,out b,out d,out e);
  security-=Math.Min(0,c.MGPMFPAANDA((IJDNELDJAKH)4,""));
  // DJE subtracts plague deaths; KCF is the native pre-disaster growth.
  int population=c.FAHDGOOFPII();
  return new(){Popular=popular,Security=security,Population=population};
 }
 static bool CivicReplacement(DPEPLODJFLG c,IEnumerable<BKBIKJFPJJC> removed,HLPPHMOHLGP b){
  var flow=ReadCivicFlow(c);double popular=0,security=0,economy=0,population=0;
  foreach(var x in removed){if(x?.POOICJGIGFM==null)continue;popular+=x.POOICJGIGFM.CPPMGBHOPKJ*30;security+=x.POOICJGIGFM.AFNPFKDFJGN*30;economy+=x.POOICJGIGFM.NEIBKFDGBHP+x.POOICJGIGFM.LKAFCIJDKIM;population+=x.POOICJGIGFM.LLCGDDNJKBC;}
  // New goal buildings may be planned first, but a negative-flow transaction
  // waits for its compensating infrastructure to actually finish.
  return flow.Popular-popular+b.CPPMGBHOPKJ*30>=Math.Min(1,flow.Popular)
   &&flow.Security-security+b.AFNPFKDFJGN*30>=Math.Min(1,flow.Security)
   &&(flow.Population+PopulationGain(c,b.NEIBKFDGBHP+b.LKAFCIJDKIM-economy,b.LLCGDDNJKBC-population)>=Math.Min(0,flow.Population));
 }
 static string CivicBuildBlock(DPEPLODJFLG c,HLPPHMOHLGP b){InvalidatePlanningReads();return CivicBuildBlockFromFlow(c,b,ReadCivicFlow(c));}
 static string CivicBuildBlockFromFlow(DPEPLODJFLG c,HLPPHMOHLGP b,CivicFlow flow){string reason=CivicBlock(flow,b);if(reason!=null)return reason;
  return flow.Population+PopulationGain(c,b.NEIBKFDGBHP+b.LKAFCIJDKIM,b.LLCGDDNJKBC)<Math.Min(0,flow.Population)?"population-net-decrease":null;
 }
 static string CivicBlock(CivicFlow flow,HLPPHMOHLGP b){
  if(flow.Popular+b.CPPMGBHOPKJ*30<Math.Min(1,flow.Popular))return "popular-net-decrease";
  if(flow.Security+b.AFNPFKDFJGN*30<Math.Min(1,flow.Security))return "security-net-decrease";
  return null;
 }
 static bool StrategyCivicSafe(BFDKMDIGFBB strategy,List<DPEPLODJFLG> cities){
  double popular=0,security=0,population=0;bool populationPercent=false;
  foreach(var effect in strategy.KJIEAGGCDEN){
   if(effect==null||effect.AMAACNLFFKJ>1)continue;
   int kind=(int)effect.DEDODPGACMI,amount=effect.LCLIOIIPGBA;
   if(kind==29)popular+=amount*(effect.JENFJDPMOJM==0?30:1);
   if(kind==31)security+=amount*(effect.JENFJDPMOJM==0?30:1);
   if(kind==30)population+=amount;
   if(kind==14&&amount<0)populationPercent=true;
  }
  if(popular>=0&&security>=0&&population>=0&&!populationPercent)return true;
  foreach(var c in cities){var flow=ReadCivicFlow(c);
   if(popular<0&&flow.Popular+popular<1||security<0&&flow.Security+security<1||population<0&&flow.Population+population<1||populationPercent&&flow.Population<=0)return false;
  }return true;
 }
}
