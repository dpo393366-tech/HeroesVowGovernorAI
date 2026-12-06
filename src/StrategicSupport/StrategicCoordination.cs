using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport {
 [ThreadStatic] static bool offenseGenerating;
 static long AttackBorderThreat(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams)=>AttackBorderWithRoster(c,f,teams,null);
 // Stationary neighbours cannot all export their entire garrison. Model the
 // strongest full garrison plus secondary pressure. A real march vetoes.
 static long AttackBorderWithRoster(DPEPLODJFLG c,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> reserved){long sum=0,max=0;var seen=new HashSet<string>();foreach(var t in teams)if(t&&War(f,t.m_belongPower)&&(t.m_targetCity==c.GNBJMIDPNMF||t.m_warInfo?.OMPCBHNDCGN?.GNBJMIDPNMF==c.GNBJMIDPNMF))return long.MaxValue;if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n?.AMPFPDCFKML!=null&&War(f,n.AMPFPDCFKML.FCCCAEMCIEL)&&seen.Add(n.GNBJMIDPNMF)){if(!ThreatRoadLength(n,c,n.AMPFPDCFKML.FCCCAEMCIEL,n.BKBGONADDJA,out _,out _))continue;long power=ReservePowerWithRoster(n,reserved??=AttackReserved(teams));max=Math.Max(max,power);sum+=power;}return (long)Math.Ceiling((max+(sum-max)*.15)*Math.Round(coverage.Value,3));}
 // All extra consumers respect the same emergency and active mobilization floor.
 // Unspent recruitment quotas are not permanently locked away from research.
 static int SharedReserve(GCABJCKPBLL f)=>Math.Max(ResearchReserve,Math.Max(investmentTreasuryReserve.Value,OffenseCashReserve(f)));
 static bool ActiveFront(DPEPLODJFLG c,GCABJCKPBLL f){if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n?.AMPFPDCFKML!=null&&War(f,n.AMPFPDCFKML.FCCCAEMCIEL))return true;return false;}
 static bool SafeInterior(DPEPLODJFLG c,GCABJCKPBLL f){
  if(c?.AMPFPDCFKML==null||f==null||c.PPDFGFECLKN==null||c.PPDFGFECLKN.Count==0||c.NPKOEOFGNCK()
    ||OccupationVulnerable(c)||IncomingHostile(c,f))return false;
  string player=FDJBDOAONLG.NAOOFCELAOB;
  if(!string.IsNullOrEmpty(player)&&(c.AMPFPDCFKML.LDLIJCDHLGO==player||c.AMPFPDCFKML.BBDPNDGIEFN==player))return false;
  foreach(var n in c.PPDFGFECLKN){
   string owner=n?.AMPFPDCFKML?.FCCCAEMCIEL;
   if(string.IsNullOrEmpty(owner))return false;
   if(owner!=f.GOFNAOOIJBI&&(f.LJLGEILIFKP==null||!f.LJLGEILIFKP.TryGetValue(owner,out var relation)||relation?.PAEABACMIMN!=EENMIPKGEJO.Ally))return false;
  }
  return true;
 }
 static int HomeUnitFloor(DPEPLODJFLG c,GCABJCKPBLL f)=>SafeInterior(c,f)?1:minUnits.Value;
 static double SupportRetention(DPEPLODJFLG c,GCABJCKPBLL f)=>SafeInterior(c,f)?.10:Math.Round(retain.Value,3);
 static double Retention(DPEPLODJFLG c,GCABJCKPBLL f)=>OffensiveRetention(c,f);
 static double OffensiveRetention(DPEPLODJFLG c,GCABJCKPBLL f){
  // No path search here: cheap conservative risk classification used by both selection and validation.
  double baseline=Math.Round(retain.Value,3);if(IncomingHostile(c,f))return baseline;
  if(SafeInterior(c,f))return .10;
  long home=0,threat=0;var seen=new HashSet<string>();
  if(c.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null)home+=Math.Max(0,a.KCDPGJMNHBD());
  if(c.PPDFGFECLKN!=null)foreach(var n in c.PPDFGFECLKN)if(n?.AMPFPDCFKML!=null&&War(f,n.AMPFPDCFKML.FCCCAEMCIEL)&&seen.Add(n.GNBJMIDPNMF)){
   if(n.AMPFPDCFKML.PBJLDMLAPFH!=null)foreach(var a in n.AMPFPDCFKML.PBJLDMLAPFH)if(a!=null)threat+=Math.Max(0,a.KCDPGJMNHBD());
  }
  double risk=home<=0?1:Math.Clamp(threat/(double)home,0,1);
  return Math.Round(Math.Min(baseline,.35+Math.Max(0,baseline-.35)*Math.Clamp(risk/.4,0,1)),3);
 }
 static int ExpeditionLimit(GCABJCKPBLL f){int readyCities=0;foreach(var kv in AKPDLMELHJO.GLCKKGJNMFO)if(kv.Value?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&Eligible(kv.Value,out _)&&!kv.Value.NPKOEOFGNCK())readyCities++;return Math.Clamp(1+readyCities/3,2,6);}
 static int MobilizationCost(DPEPLODJFLG c)=>Math.Max(3000,Math.Min(attackTreasury.Value,(int)Math.Min(int.MaxValue,Math.Max(3000L,c.DPEMKCJJGIM(false)*3L))));
 static HashSet<string> ProtectedCivilOfficers(DPEPLODJFLG c){
  var keep=new HashSet<string>();if(c?.KMPECJMDLEB==null)return keep;
  var idle=new List<COAEICEFHJA>();foreach(var h in c.KMPECJMDLEB)if(h?.AMPFPDCFKML!=null&&!h.NJGELJHBCOF&&h.AMPFPDCFKML.GDOGLAMADHM==c.GNBJMIDPNMF&&h.AMPFPDCFKML.FCCCAEMCIEL==c.AMPFPDCFKML.FCCCAEMCIEL&&h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.None)idle.Add(h);
  if(idle.Count==0)return keep;
  // Reserve complementary specialists, not the first arbitrary N names.
  foreach(var h in idle.OrderByDescending(h=>h.OELHLPGOJDB()+h.EIPKAPIIAPA()).Take(Math.Min(2,Math.Max(1,idle.Count/4))))keep.Add(h.GNBJMIDPNMF);
  var civil=idle.OrderByDescending(h=>h.ICJGKAFMGGF(true)+h.GDFDCMJLFKA(true)).FirstOrDefault();if(civil!=null)keep.Add(civil.GNBJMIDPNMF);
  return keep;
 }
}
