using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using BepInEx.Configuration;
using UnityEngine;
using UnityEngine.AI;
public static class OffensiveTests
{
 static int tests;static DPEPLODJFLG c,target;static GCABJCKPBLL f;static MKDMPIHLAFE g;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,a);
 static void Set<T>(string n,T v)=>((ConfigEntry<T>)typeof(StrategicSupport).GetField(n,BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Value=v;
 static void Check(bool b,string why){tests++;if(!b)throw new Exception("offense: "+why);}
 static void Setup(){
  typeof(CityIntegrationTests).GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
  c=(DPEPLODJFLG)typeof(CityIntegrationTests).GetField("c",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
  f=FDJBDOAONLG.FNILOFPFKJE["F"];g=f.FCMJCOGCDFK["gov"];
  JCCFMNEPIHL.NHMPIFHGAEK.Clear();FDJBDOAONLG.PLOCBFJAEHB=100;Wa_Controller.m_warInfo=null;
  NavMesh.Blocked=false;NavMesh.Detour=0;JGPEBEJLCDM.Region=null;Time.timeScale=1;GameObject.WorldVisible=true;
  foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.CMHBAAEHCPF=LAOCCPECILG.ELJOEEEBFDI;
  c.Roster=Enumerable.Range(0,8).Select(i=>new COAEICEFHJA{GNBJMIDPNMF="h"+i,AMPFPDCFKML=new HeroRow{GDOGLAMADHM=c.GNBJMIDPNMF,FCCCAEMCIEL="F"}}).ToList();
  f.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};
  target=new(){GNBJMIDPNMF="enemy-city",Power=1000,BKBGONADDJA=new(20)};target.AMPFPDCFKML.FCCCAEMCIEL="enemy";
  AKPDLMELHJO.GLCKKGJNMFO[target.GNBJMIDPNMF]=target;c.PPDFGFECLKN.Add(target);target.PPDFGFECLKN.Add(c);
  c.Generated=()=>c.Last.Combat=c.Last.m_dicDeployArmy.Values.SelectMany(x=>x).Sum(a=>a.KCDPGJMNHBD());
 }
 static void RunPlan(){foreach(var step in (IEnumerable<string>)Call("OffensiveSteps",c,f,"gov")){} }
 static bool Start()=> (bool)Call("GuardAttackStart",c.Last);
 static void Rejected(string why){RunPlan();Check(c.Last==null||c.Last.Dismissed,why);}
 public static void Run(){
  Setup();c.AMPFPDCFKML.CJOMACINGIP=c.AMPFPDCFKML.PBJLDMLAPFH.Sum(a=>a.CMHBAAEHCPF)*5;
  RunPlan();Check(c.Calls==1,"five per soldier may reach formation when remaining reserve fits");
  Setup();c.AMPFPDCFKML.CJOMACINGIP=c.AMPFPDCFKML.PBJLDMLAPFH.Sum(a=>a.CMHBAAEHCPF)*5;
  target.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=8000});c.Generated=()=>c.Last.Combat=30000;
  RunPlan();Check(c.Calls==0,"impossible remaining garrison food blocks before native assembly");
  c.AMPFPDCFKML.CJOMACINGIP=10000000;
  Check((bool)Call("TryAttack",c,target,f,"gov")&&c.Calls==1,"restocking reopens without failed-power cooldown");
  Setup();int beforeFoodSoldiers=c.AMPFPDCFKML.PBJLDMLAPFH.Sum(a=>a.CMHBAAEHCPF);c.Generated=()=>{var t=c.Last;t.Combat=t.m_dicDeployArmy.Values.SelectMany(x=>x).Sum(a=>a.KCDPGJMNHBD());t.Food=0;t.DailyFood=100;c.AMPFPDCFKML.CJOMACINGIP=(beforeFoodSoldiers-t.GetSoldierNum(false))*10+7500;};
  RunPlan();Check(c.Last!=null&&!c.Last.Dismissed&&Start(),"exact remaining-garrison plus expedition food is sufficient without charging departing soldiers twice");
  Check((long)Call("CityFoodFloor",c,"F")>c.AMPFPDCFKML.CJOMACINGIP,"ordinary city supply floor is unchanged outside offensive departure");
  c.AMPFPDCFKML.CJOMACINGIP--;Check(!Start()&&c.Last.Dismissed,"even one missing ration still blocks departure");
  foreach(bool playerFaction in new[]{true,false}){
   Setup();FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL=playerFaction?"F":"unrelated-player";
   var away=new Wo_DeployTeamCtrl{m_id=91230,m_belongPower="F",m_assembleCity=c.GNBJMIDPNMF,m_deployState=BCLMBKEEEMG.Expedition,m_targetWarInfo=new(){DJCAONNAOAG="other-front"}};
   away.m_dicDeployArmy["away"]=c.AMPFPDCFKML.PBJLDMLAPFH.Take(2).ToList();away.m_listHero.Add(c.Roster[0]);JCCFMNEPIHL.NHMPIFHGAEK[away.m_id]=away;
   RunPlan();Check(c.Calls==1&&c.Last!=null&&!c.Last.Dismissed&&Start(),"existing relief army permits another safe attack from its source; player faction="+playerFaction);
   var sent=c.Last.m_dicDeployArmy.Values.SelectMany(x=>x).ToList();
   Check(!sent.Intersect(away.m_dicDeployArmy["away"]).Any()&&!c.Last.m_listHero.Any(h=>h.GNBJMIDPNMF==away.m_listHero[0].GNBJMIDPNMF),"second departure never reuses deployed troops or officers");
   Check(!away.Dismissed&&away.m_targetWarInfo?.DJCAONNAOAG=="other-front","existing army order is preserved");
   int generated=c.Calls;RunPlan();Check(c.Calls==generated,"repeated planning cannot duplicate the newly assigned attack");
  }
  Setup();target.AMPFPDCFKML.FCCCAEMCIEL="";foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.NDCPPOJGCEL=false;RunPlan();Check(c.Calls==1&&Start(),"neutral occupation and native-eligible troops are not excluded by unrelated flag");
  target.AMPFPDCFKML.FCCCAEMCIEL="other";Check(!Start()&&c.Last.Dismissed,"neutral occupied by another faction before departure cancels");
  Setup();target.AMPFPDCFKML.FCCCAEMCIEL="";g.HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Rejected("StopWar also forbids neutral occupation");
  Setup();target.AMPFPDCFKML.FCCCAEMCIEL="";g.HJDLBLHKFGL=ALLNEMONIFJ.AttackPower;g.HNKGEINDHNC="enemy";Rejected("designated enemy policy does not authorize neutral occupation");
  Setup();var corridor=new DPEPLODJFLG{GNBJMIDPNMF="corridor"};corridor.AMPFPDCFKML.FCCCAEMCIEL="F";AKPDLMELHJO.GLCKKGJNMFO[corridor.GNBJMIDPNMF]=corridor;c.PPDFGFECLKN.Clear();c.PPDFGFECLKN.Add(corridor);corridor.PPDFGFECLKN.Add(target);target.AMPFPDCFKML.FCCCAEMCIEL="";RunPlan();Check(c.Calls==1&&Start(),"frontier neutral reachable through own city corridor");
  Setup();corridor=new DPEPLODJFLG{GNBJMIDPNMF="blocked-corridor"};corridor.AMPFPDCFKML.FCCCAEMCIEL="third-party";c.PPDFGFECLKN.Clear();c.PPDFGFECLKN.Add(corridor);corridor.PPDFGFECLKN.Add(target);Check(!((List<DPEPLODJFLG>)Call("FrontierTargets",c,f)).Contains(target),"search cannot cross another faction corridor");
  Setup();RunPlan();Check(c.Calls==1&&c.Last.gameObject.activeSelf&&!c.Last.m_isEnterCity&&c.Last.m_targetCity==target.GNBJMIDPNMF,"full wealthy city orders native attack");
  Check(c.Last.GetSoldierNum(false)<=13000,"low-risk source retains at least 35 percent soldiers");
  Check((int)Call("OffenseCashReserve",f)==3000&&(int)Call("InvestmentReserve",f)>=30000,"assembly funds protected from investment");
  Check((int)Call("ResearchFundsReserve",f)>=30000,"assembly funds protected from research");
  Check(Start(),"valid assembly allowed");Call("RecordAttackDeparture",c.Last,c);Check((int)Call("OffenseCashReserve",f)==0,"departure releases money hold");
  RunPlan();Check(c.Calls==1,"no repeated orders");
  Setup();g.HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Rejected("StopWar blocks initial decision");Check(c.Calls==0,"StopWar never calls native generator");
  Setup();using(var it=((IEnumerable<string>)Call("OffensiveSteps",c,f,"gov")).GetEnumerator()){
   Check(it.MoveNext(),"target search yields");g.HJDLBLHKFGL=ALLNEMONIFJ.StopWar;while(it.MoveNext()){}
  }Check(c.Calls==0&&(int)Call("OffenseCashReserve",f)==0,"policy changed between frames aborts and releases hold");
  Setup();c.Generated=()=>g.HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Rejected("policy changed inside native generation cancels");
  Setup();RunPlan();g.HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Check(!Start()&&c.Last.Dismissed,"StopWar during assembly cancels departure");
  Check((int)Call("OffenseCashReserve",f)==0,"cancel releases treasury hold");
  Setup();g.HJDLBLHKFGL=ALLNEMONIFJ.AttackPower;g.HNKGEINDHNC="different-enemy";Rejected("specific target policy respected");
  Setup();g.HJDLBLHKFGL=ALLNEMONIFJ.AttackPower;g.HNKGEINDHNC="enemy";RunPlan();Check(c.Calls==1,"designated enemy allowed");
  Setup();f.LJLGEILIFKP["enemy"].PAEABACMIMN=EENMIPKGEJO.Ally;Rejected("no war declaration against ally");
  Setup();RunPlan();f.LJLGEILIFKP["enemy"].PAEABACMIMN=EENMIPKGEJO.StopWar;Check(!Start()&&c.Last.Dismissed,"peace before departure cancels attack");
  Setup();RunPlan();target.AMPFPDCFKML.FCCCAEMCIEL="F";Check(!Start(),"captured target cancels departure");
  Setup();c.AMPFPDCFKML.LDLIJCDHLGO="player";Rejected("personal player district protected");
  Setup();c.AMPFPDCFKML.PBJLDMLAPFH.RemoveRange(0,2);RunPlan();Check(c.Calls==1&&Start(),"80 percent occupied city can safely attack weaker target");
  foreach(int capacity in new[]{10,30,1000}){Setup();c.Capacity=capacity;RunPlan();Check(c.Calls==1&&Start()&&c.Last.GetSoldierNum(false)==12000,"capacity expansion does not alter safe expedition");}
  Setup();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.CMHBAAEHCPF=1000;RunPlan();Check(c.Calls==1&&Start(),"half filled but sufficient actual force can attack");
  Setup();for(int i=0;i<6;i++)c.AMPFPDCFKML.PBJLDMLAPFH[i].CMHBAAEHCPF=100;RunPlan();Check(c.Calls==1&&Start(),"unfinished recruits do not veto ready units");
  Setup();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.HBNILBFAPJA=LGEJGPLIEHN.Transport;Rejected("busy troops cannot serve as available attack force");
  Setup();c.AMPFPDCFKML.PBJLDMLAPFH.RemoveRange(0,8);Rejected("last two garrison units never depart");
  Setup();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.CombatValue=100;Rejected("full soldier headcount with weak combat power cannot attack");
  Setup();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.CombatValue=5000;target.Power=10000;RunPlan();Check(c.Calls==1&&Start(),"elite combat power can support stronger target while keeping reserves");
  Setup();RunPlan();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH.Where(a=>!c.Last.m_dicDeployArmy.Values.SelectMany(x=>x).Contains(a)))a.CombatValue=1;Check(!Start(),"home combat deterioration cancels departure");
  Setup();RunPlan();Check((bool)Call("GuardAttackStart",new Wo_DeployTeamCtrl()),"untracked native army is never gated");
  Setup();target.Power=10000;var weak=new DPEPLODJFLG{GNBJMIDPNMF="weak",Power=500,BKBGONADDJA=new(25)};weak.AMPFPDCFKML.FCCCAEMCIEL="enemy";AKPDLMELHJO.GLCKKGJNMFO[weak.GNBJMIDPNMF]=weak;c.PPDFGFECLKN.Add(weak);
  // The stronger frontier remains a reserve constraint, so supply enough home strength.
  foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.CombatValue=4000;
  RunPlan();Check(c.Calls==1&&c.Last.m_targetCity=="weak"&&Start(),"weaker feasible neighbour preferred while retaining other frontier");
  Setup();foreach(var a in c.AMPFPDCFKML.PBJLDMLAPFH)a.CMHBAAEHCPF=200;Rejected("depleted units do not count as ready");
  Setup();f.HEJGKKKAHMB=2999;Rejected("insufficient actual mobilization reserve");
  Setup();NavMesh.Blocked=true;Rejected("impassable route");
  Setup();JGPEBEJLCDM.Region=new(){GNBJMIDPNMF="third-party"};JGPEBEJLCDM.Region.AMPFPDCFKML.FCCCAEMCIEL="neutral";Rejected("no neutral trespass");
  Setup();target.Power=40000;Rejected("strong defenders and border reserve prevent suicide");
  Setup();var border=new DPEPLODJFLG{GNBJMIDPNMF="other-front",Power=20000};border.AMPFPDCFKML.FCCCAEMCIEL="enemy";border.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=border.Power});c.PPDFGFECLKN.Add(border);Rejected("another frontier is not emptied");
  Setup();c.AMPFPDCFKML.CJOMACINGIP=50000;Rejected("food stock must cover home and army");
  Setup();c.Generated=()=>{c.Last.Morale=50;c.Last.Combat=100000;};RunPlan();Check(c.Last!=null&&!c.Last.Dismissed&&Start(),"morale 50 can launch after power, home and ration checks");
  Setup();c.Generated=()=>{c.Last.Morale=49;};Rejected("morale below 50 blocked");
  Setup();c.Generated=()=>{c.Last.Morale=20;};Rejected("low morale blocked");
  Setup();c.OwnershipChangesDuringGeneration=true;Rejected("source owner change rolls back generated team");
  Setup();RunPlan();c.AMPFPDCFKML.LDLIJCDHLGO="replacement";Check(!Start(),"governor replaced before departure");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK[123]=new(){m_id=123,m_belongPower="F",m_targetCity=target.GNBJMIDPNMF};Rejected("native expedition already targets city");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK[123]=new(){m_id=123,m_belongPower="enemy",m_targetCity=c.GNBJMIDPNMF};Rejected("incoming attack keeps garrison home");
  Setup();for(int i=0;i<2;i++)JCCFMNEPIHL.NHMPIFHGAEK[200+i]=new(){m_id=200+i,m_belongPower="F",m_warInfo=new()};Rejected("two ongoing battles prevent additional expedition");
  Setup();RunPlan();FDJBDOAONLG.PLOCBFJAEHB+=61;Check(!Start()&&c.Last.Dismissed,"stale assembly cancelled, never sent without recheck");
  Setup();FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="unrelated-player";RunPlan();Check(c.Calls==1,"same offensive policy applies to non-player faction");
  Setup();f.HEJGKKKAHMB=80000;Set("attackTreasury",70000);RunPlan();Check(c.Calls==1,"current configurable treasury threshold used");
  Setup();RunPlan();c.Last.m_isEnterCity=true;g.HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Check(Start()&&!c.Last.Dismissed,"redirected friendly movement not cancelled as old attack");
  Setup();RunPlan();int original=c.Last.m_id;c.Last.m_id++;g.HJDLBLHKFGL=ALLNEMONIFJ.StopWar;Check(Start()&&!c.Last.Dismissed,"recycled unrelated team never cancelled");
  Setup();using(var it=((IEnumerable<string>)Call("OffensiveSteps",c,f,"gov")).GetEnumerator()){it.MoveNext();Check((int)Call("InvestmentReserve",f)>=30000,"scan holds funds before yielding");}
  Check((int)Call("OffenseCashReserve",f)==0,"aborted queue releases hold");
  var rng=new Random(62);
  for(int i=0;i<5000;i++){
   int units=rng.Next(0,40),ready=rng.Next(0,units+1),cash=rng.Next(0,1000000);
   var reason=OffensivePolicy.Readiness(units,ready,2,cash,100000,1000);
   if(reason==null)Check(units>2&&ready>0&&cash>=100000,"random readiness invariants");
   long home=rng.Next(0,1000000),available=rng.Next(0,1000000),borderPower=rng.Next(0,1000000);
   long powerBudget=OffensivePolicy.PowerBudget(home,available,borderPower,.6);
   Check(powerBudget>=0&&powerBudget<=available&&(powerBudget==0||home-powerBudget>=Math.Max(borderPower,Math.Ceiling(home*.6))),"random combat budget preserves every frontier and home fraction");
   int defense=rng.Next(0,int.MaxValue);Check(OffensivePolicy.RequiredPower(defense,1.35)>=defense,"no power overflow");
   long stock=rng.Next(0,10000000),reserved=rng.Next(0,1000000),floor=rng.Next(0,1000000);int daily=rng.Next(1,10000),days=rng.Next(1,120);
   Check(!OffensivePolicy.FoodSafe(stock,reserved,floor,daily,days)||stock-reserved-floor>=(long)daily*days,"random food conservation");
  }
  Set("offensive",false);Call("ResetOffense");
  Console.WriteLine("PASS offensive readiness, StopWar/target restrictions, assembly cancellation, border/food/cash safety checks="+tests+"; native calls mocked, not gameplay");
 }
}
