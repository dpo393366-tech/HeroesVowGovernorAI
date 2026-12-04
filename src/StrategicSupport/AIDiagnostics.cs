using System;
using System.Collections.Generic;
using System.Diagnostics;
public sealed partial class StrategicSupport {
 // Legacy call sites keep their action semantics; profiling is removed.
 static T TimedAI<T>(GCABJCKPBLL f,string phase,Func<T> action)=>action();
 static double ScoreStrategy(BFDKMDIGFBB s,StatecraftPolicy.Needs needs,out string reason){
  reason=null;double benefit=0,loss=0;
  if(s.KJIEAGGCDEN==null||s.KJIEAGGCDEN.Count==0){reason="missing-effects";return 0;}
  foreach(var e in s.KJIEAGGCDEN){
   if(e==null){reason="null-effect";return 0;}int kind=(int)e.DEDODPGACMI,amount=e.LCLIOIIPGBA;
   // Parsed targeted effects use the native 100..113 enum range. They are
   // not production effects 0..13 even when JSON encodes the same low number.
   if(kind>=100&&kind<=113){
    bool useful=(kind==100||kind==101||kind==102||kind==105||kind==109||kind==110||kind==112||kind==113)?amount<0:(kind==103||kind==104||kind==108||kind==111)?amount>0:false;
    if(!useful){reason="target-effect-not-beneficial-"+kind;return 0;}benefit+=50+Math.Min(100,Math.Abs((double)amount));continue;
   }
   if(e.AMAACNLFFKJ<0||e.AMAACNLFFKJ>1){reason="target-selection-required-scope-"+e.AMAACNLFFKJ;return 0;}
   if(e.JENFJDPMOJM<0||e.JENFJDPMOJM>1){reason="unknown-effect-mode";return 0;}
   double score=StatecraftPolicy.Effect(kind,amount,needs);
   if(score>=0){benefit+=score;continue;}
   // Only quantified production/speed tradeoffs can be netted. Unknown effects
   // and negative healing/loyalty remain explicit rejections, never ignored.
   if(amount<0&&amount>int.MinValue&&kind>=0&&kind<=38&&kind!=25&&kind!=26){
    double cost=StatecraftPolicy.Effect(kind,-amount,needs);
    if(cost>=0){loss+=Math.Max(cost,Math.Min(100,-(double)amount));continue;}
   }
   reason=$"unsupported-effect-{kind}:{amount}";return 0;
  }
  double net=benefit-loss*1.5;
  if(net<=0)reason=loss>0?$"tradeoff-benefit-{benefit:F0}-loss-{loss:F0}":"no-current-benefit";
  return Math.Max(0,net);
 }
 static void AuditFaction(GCABJCKPBLL f,List<DPEPLODJFLG> cities){
  if(!Gate("faction-census:"+f.GOFNAOOIJBI,60))return;
  int wars=0,fronts=0,neutral=0,managed=0,hold=0,armies=0,battles=0;long cityCash=0;var border=new HashSet<string>();
  if(f.LJLGEILIFKP!=null)foreach(var rel in f.LJLGEILIFKP)if(rel.Value?.PAEABACMIMN==EENMIPKGEJO.War)wars++;
  foreach(var c in cities){cityCash+=c.AMPFPDCFKML.HEJGKKKAHMB;if(Eligible(c,out _))managed++;
   if(f.FCMJCOGCDFK.TryGetValue(c.AMPFPDCFKML.LDLIJCDHLGO??"",out var g)&&g?.HJDLBLHKFGL==ALLNEMONIFJ.StopWar)hold++;
   if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n?.AMPFPDCFKML!=null&&border.Add(n.GNBJMIDPNMF)){if(string.IsNullOrEmpty(n.AMPFPDCFKML.FCCCAEMCIEL))neutral++;else if(War(f,n.AMPFPDCFKML.FCCCAEMCIEL))fronts++;}
  }
  foreach(var t in AttackTeams())if(t.m_belongPower==f.GOFNAOOIJBI){armies++;if(t.m_warInfo!=null)battles++;}
  Note($"faction-census faction={f.GOFNAOOIJBI} playerFaction={f.GOFNAOOIJBI==FDJBDOAONLG.MLPIBOOODNN?.AMPFPDCFKML?.FCCCAEMCIEL} cities={cities.Count} managed={managed} stopWarCities={hold} warRelations={wars} hostileNeighbours={fronts} neutralNeighbours={neutral} treasury={f.HEJGKKKAHMB} cityCashTotal={cityCash} activeTeams={armies} battleTeams={battles}");
 }
}
