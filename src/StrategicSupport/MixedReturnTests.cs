using System;
using System.Linq;
using System.Reflection;
using T=Wo_DeployTeamCtrl;
using C=DPEPLODJFLG;
using W=BKEDHFGELMK;

public static class MixedReturnTests {
 public static void Run()=>StrategicSupport.TestMixedReturn();
}
public sealed partial class StrategicSupport {
 static int mixedChecks;
 static void ExpectMixed(bool ok,string why){mixedChecks++;if(!ok)throw new Exception("MixedReturn "+why);}
 static void SetupMixed(){
  typeof(Manual98Tests).GetMethod("Setup",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
  typeof(IntegrationTests).GetMethod("Prepare",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);
  FDJBDOAONLG.NAOOFCELAOB="player";Ready();ResetWork();ResetDefense();ResetBattleState();
  AKPDLMELHJO.GLCKKGJNMFO.Clear();JCCFMNEPIHL.NHMPIFHGAEK.Clear();JCCFMNEPIHL.MAFOJGCMMMI.Clear();
  foreach(var name in new[]{"personal","mayor","unassigned","delegated","front"}){
   var c=new C{GNBJMIDPNMF=name,Capacity=500};
   c.AMPFPDCFKML.FCCCAEMCIEL="F";c.AMPFPDCFKML.LDLIJCDHLGO=name=="personal"?"player":name=="unassigned"?"":"gov";
   if(name=="mayor")c.AMPFPDCFKML.BBDPNDGIEFN="player";
   AKPDLMELHJO.GLCKKGJNMFO[name]=c;
  }
  JGPEBEJLCDM.RegionAt=null;JGPEBEJLCDM.Region=AKPDLMELHJO.GLCKKGJNMFO["front"];FDJBDOAONLG.PLOCBFJAEHB=100;
 }
 static T MixedUnit(int id,string city,int men){
  var h=new COAEICEFHJA{GNBJMIDPNMF="h"+id,AMPFPDCFKML=new(){GDOGLAMADHM=city,FCCCAEMCIEL="F"}};
  var t=new T{m_id=id,m_belongPower="F",m_assembleCity=city,m_deployState=BCLMBKEEEMG.Camp,
   Food=2000,DailyFood=100,Morale=90,m_listHero=new(){h},m_dicDeployArmy=new(){{h.GNBJMIDPNMF,new(){new(){GNBJMIDPNMF=id,FCCCAEMCIEL="F",DGPFCIEJEGE=city,CMHBAAEHCPF=men}}}}};
  JCCFMNEPIHL.NHMPIFHGAEK[id]=t;return t;
 }
 static void MixedCommand(T t){
  BeginManualInput(out var previous);try{AfterManualTeamCommand(t);}finally{EndManualInput(previous);}
 }
 static T Mix(int id,bool reversed=false,bool bothManual=false,bool battle=true){
  var p=MixedUnit(id,"personal",36000);var d=MixedUnit(id+1,"delegated",58000);MixedCommand(p);
  if(bothManual)MixedCommand(d);
  var from=reversed?d:p;var to=reversed?p:d;
  if(battle)to.m_warInfo=new();
  var join=PrepareMixed(from,to);from.MergeToTeam(to);if(join!=null)FinishMixed(join);
  to.m_warInfo=null;ObserveManualTeam(to);PollMixed();
  return to;
 }
 static T MixedEnemy(){
  var e=MixedUnit(7200,"front",50000);e.m_belongPower="enemy";e.m_targetCity="front";return e;
 }
 static void TestMixedCapacity(){
  foreach(bool rev in new[]{false,true})foreach(bool reload in new[]{false,true})
  foreach(int full in new[]{1,2,3})foreach(bool threat in new[]{false,true}){
   SetupMixed();var t=Mix(8000,rev);
   var cities=AKPDLMELHJO.GLCKKGJNMFO;var p=cities["personal"];var d=cities["delegated"];
   p.Capacity=(full&1)==0?10:1;d.Capacity=(full&2)==0?10:1;
   foreach(var c in new[]{p,d})c.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){GNBJMIDPNMF=8000,CMHBAAEHCPF=1200});
   if(threat)MixedEnemy();
   var pu=t.m_dicDeployArmy["h8000"][0];var du=t.m_dicDeployArmy["h8001"][0];
   pu.DGPFCIEJEGE="delegated"; // merged stack routed to the wrong city
   int calls=0;
   t.DismissProbe=(instant,other)=>{
    calls++;ExpectMixed(instant&&!other,"instant native return");
    foreach(var u in t.m_dicDeployArmy.Values.SelectMany(x=>x))cities[u.DGPFCIEJEGE].AMPFPDCFKML.PBJLDMLAPFH.Add(u);
   };
   FDJBDOAONLG.PLOCBFJAEHB=103;PollMixed();
   if(reload){ResetManualOrders();RestoreMixed();}
   FDJBDOAONLG.PLOCBFJAEHB=105.999;PollMixed();
   ExpectMixed(!t.Dismissed&&calls==0&&mixed.Count==1&&pu.DGPFCIEJEGE=="delegated","no early overflow");
   FDJBDOAONLG.PLOCBFJAEHB=106;PollMixed();PollMixed();
   ExpectMixed(t.Dismissed&&calls==1&&mixed.Count==0,"exactly once at six days");
   ExpectMixed(p.AMPFPDCFKML.PBJLDMLAPFH.Count==2&&p.AMPFPDCFKML.PBJLDMLAPFH.Contains(pu)
    &&d.AMPFPDCFKML.PBJLDMLAPFH.Count==2&&d.AMPFPDCFKML.PBJLDMLAPFH.Contains(du),"distinct home arrivals");
   ExpectMixed(pu.CMHBAAEHCPF+du.CMHBAAEHCPF==94000&&t.m_listHero.Single(h=>h.GNBJMIDPNMF=="h8000").AMPFPDCFKML.GDOGLAMADHM=="personal","survivors conserved");
   ExpectMixed(CapacityRoom((full&1)!=0?p:d,AttackTeams())==0,"shared capacity still enforced");
   var plain=MixedUnit(8300,"delegated",900);FDJBDOAONLG.PLOCBFJAEHB=120;PollMixed();
   ExpectMixed(!plain.Dismissed,"unmixed unit untouched");
  }
  SetupMixed();var multi=Mix(8350);var own=multi.m_dicDeployArmy["h8350"][0];own.DGPFCIEJEGE="mayor";
  AKPDLMELHJO.GLCKKGJNMFO["mayor"].Capacity=0;
  FDJBDOAONLG.PLOCBFJAEHB=103;PollMixed();ExpectMixed(!multi.Dismissed,"full independent direct troop origin");
  FDJBDOAONLG.PLOCBFJAEHB=106;PollMixed();ExpectMixed(multi.Dismissed&&own.DGPFCIEJEGE=="mayor","preserve independent direct origin");
  SetupMixed();var prisoner=Mix(8380);prisoner.m_listHero[0].NJGELJHBCOF=true;
  FDJBDOAONLG.PLOCBFJAEHB=106;PollMixed();ExpectMixed(!prisoner.Dismissed,"no capture override at six days");
  SetupMixed();var t2=Mix(8400);var c2=AKPDLMELHJO.GLCKKGJNMFO["personal"];c2.Capacity=0;
  FDJBDOAONLG.PLOCBFJAEHB=103;PollMixed();c2.Capacity=10;
  FDJBDOAONLG.PLOCBFJAEHB=104;PollMixed();ExpectMixed(t2.Dismissed,"space freed before deadline");
  SetupMixed();var fail=Mix(8500);var unit=fail.m_dicDeployArmy["h8500"][0];unit.DGPFCIEJEGE="front";
  fail.DismissProbe=(instant,b)=>throw new InvalidOperationException("native failure");
  try{DismissMixed(mixed[fail.m_id]);}catch(InvalidOperationException){}
  ExpectMixed(LiveTeam(fail)&&unit.DGPFCIEJEGE=="front","failed dismissal restored previous destination");
 }
 internal static void TestMixedReturn(){
  SetupMixed();
  foreach(var type in new[]{"personal","mayor","unassigned","delegated"}){
   var c=AKPDLMELHJO.GLCKKGJNMFO[type];var donor=type=="delegated";
   ExpectMixed(DirectDistrict(c)!=donor&&SupportCity(c,FDJBDOAONLG.FNILOFPFKJE["F"]),type+" receive");
   BeginManualGovernor();try{ExpectMixed(GuardDistrictGenerator(c)==donor,"AI generator "+type);}finally{EndManualGovernor();}
   BeginManualInput(out int prev);try{ExpectMixed(GuardDistrictGenerator(c),"manual generator "+type);}finally{EndManualInput(prev);}
   c.AMPFPDCFKML.FCCCAEMCIEL="enemy";ExpectMixed(!DirectDistrict(c),"foreign donor");c.AMPFPDCFKML.FCCCAEMCIEL="F";
  }
  foreach(bool rev in new[]{false,true})foreach(var day in new[]{2.999,3,4.999,5,5.999,6,6.45,10})
  foreach(int food in new[]{0,499,500,800})foreach(int morale in new[]{29,30,100})foreach(int threat in new[]{0,1,2,3}){
   ResetManualOrders();EONGLFEHIGF.EANNGHPLPOJ.Clear();JCCFMNEPIHL.NHMPIFHGAEK.Clear();FDJBDOAONLG.PLOCBFJAEHB=100;
   var t=Mix(6050,rev);t.Food=food;t.Morale=morale;
   ExpectMixed(mixed.Count==1,"real merge "+rev);
   var e=MixedEnemy();if(threat!=1)e.m_targetCity="";
   if(threat==2)e.m_warInfo=new(){OMPCBHNDCGN=JGPEBEJLCDM.Region};
   if(threat==3){e.m_targetCity="front";e.m_dicDeployArmy.Clear();}
   FDJBDOAONLG.PLOCBFJAEHB+=day;
   var expect=day>=6||day>=3&&((threat!=1&&threat!=2)||food<500||morale<30);
   PollMixed();PollMixed();
   ExpectMixed(t.Dismissed==expect&&LiveTeam(t)!=expect,"day="+day+" threat="+threat+" food="+food+" morale="+morale);
   ExpectMixed((mixed.Count==0)==expect,"timer cleanup");
   if(!expect)ExpectMixed(ManualProtected(t)&&t.m_listHero.All(h=>ManualProtected(h))&&t.m_dicDeployArmy.Values.All(g=>g.All(u=>ManualProtected(u))),"hold members");
  }
  foreach(var op in new[]{"reissue","battle","restore","lost","occupied","full","moving","owner","player","private","newid","stale","reinforcement","changed","between","redirect","arrival","nested","ordinary","manualpair","separate","early","depleted","dupe"}){
   SetupMixed();var t=Mix(6070,false,op=="manualpair",op!="ordinary");var enemy=MixedEnemy();var city=AKPDLMELHJO.GLCKKGJNMFO["personal"];
   FDJBDOAONLG.PLOCBFJAEHB=106;
   switch(op){
    case "reissue":MixedCommand(t);break;
    case "battle":t.m_warInfo=new();PollMixed();t.m_warInfo=null;break;
    case "restore":ResetManualOrders();RestoreMixed();break;
    case "lost":city.AMPFPDCFKML.FCCCAEMCIEL="enemy";break;
    case "occupied":city.Siege=true;break;
    case "full":city.Capacity=0;break;
    case "moving":t.m_listMovePos.Add(new(50));break;
    case "owner":t.m_belongPower="enemy";break;
    case "player":t.m_listHero[0].GNBJMIDPNMF="player";break;
    case "private":t.m_isPrivate=true;break;
    case "newid":t.m_id++;break;
    case "stale":MixedUnit(t.m_id,"delegated",10);break;
    case "reinforcement":t.m_targetWarInfo=new();break;
    case "changed":t.m_listHero.Last().AMPFPDCFKML.GDOGLAMADHM="front";break;
    case "between":var w=new W();w.CAEGJINKHHG[0].Add(t);MixedBattleEnded(w);break;
    case "redirect":enemy.m_targetCity="else";FDJBDOAONLG.PLOCBFJAEHB=104;break;
    case "arrival":t.m_isEnterCity=true;break;
    case "nested":var x=MixedUnit(6700,"delegated",600);t.m_warInfo=new();var join=PrepareMixed(x,t);x.MergeToTeam(t);FinishMixed(join);t.m_warInfo=null;break;
    case "separate":ResetMixed();break;
    case "early":FDJBDOAONLG.PLOCBFJAEHB=102;break;
    case "depleted":t.m_dicDeployArmy.Values.Last()[0].CMHBAAEHCPF=0;break;
    case "dupe":city.AMPFPDCFKML.PBJLDMLAPFH.Add(t.m_dicDeployArmy.Values.First()[0]);break;
   }
   PollMixed();ExpectMixed(t.Dismissed==(op=="restore"||op=="redirect"||op=="full"),op);
   if(op is "battle" or "between" or "nested"){
    enemy.m_targetCity="";FDJBDOAONLG.PLOCBFJAEHB=108.999;PollMixed();ExpectMixed(!t.Dismissed,"renewed "+op);
    FDJBDOAONLG.PLOCBFJAEHB=109;PollMixed();ExpectMixed(t.Dismissed,"after new battle "+op);
   }
   if(op is "moving" or "arrival" or "occupied" or "dupe")ExpectMixed(mixed.Count==1,"retry "+op);
   else if(op!="early")ExpectMixed(mixed.Count==0,"unbounded "+op);
  }
  TestMixedCapacity();
  SetupMixed();var groupA=MixedUnit(6800,"personal",22000);var groupB=MixedUnit(6801,"delegated",40000);
  var u=groupA.m_dicDeployArmy.Values.First()[0];groupB.m_dicDeployArmy.Values.First()[0].GNBJMIDPNMF=u.GNBJMIDPNMF;
  groupA.m_dicDeployArmy.Values.First().Add(new(){GNBJMIDPNMF=u.GNBJMIDPNMF,FCCCAEMCIEL="F",CMHBAAEHCPF=2500});
  MixedCommand(groupA);groupB.m_warInfo=new();var shared=PrepareMixed(groupA,groupB);
  groupA.MergeToTeam(groupB);FinishMixed(shared);groupB.m_warInfo=null;PollMixed();ResetManualOrders();RestoreMixed();
  ExpectMixed(mixed.Count==1&&mixed[groupB.m_id].Troops.Count==3,"same type, distinct stacks after reload");
  FDJBDOAONLG.PLOCBFJAEHB=103;PollMixed();ExpectMixed(groupB.Dismissed,"same-type survivors");
  SetupMixed();var delayed=Mix(6900);var last=new W();last.CAEGJINKHHG[0].Add(delayed);
  FDJBDOAONLG.PLOCBFJAEHB=102;MixedBattleEnded(last);
  FDJBDOAONLG.PLOCBFJAEHB=105;PollMixed();ExpectMixed(delayed.Dismissed,"battle-end timestamp despite delayed poll");
  SetupMixed();var armies=Enumerable.Range(0,128).Select(i=>Mix(10000+i*2,i%2==0)).ToArray();MixedEnemy();for(int round=0;round<16;round++)PollMixed();
  FDJBDOAONLG.PLOCBFJAEHB=105.5;
  for(int i=0;i<128;i++){if(i%4==0)MixedCommand(armies[i]);if(i%4==1)armies[i].m_warInfo=new();}
  FDJBDOAONLG.PLOCBFJAEHB=106;for(int i=0;i<64;i++)PollMixed();
  for(int i=0;i<128;i++)ExpectMixed(armies[i].Dismissed==(i%4>=2),"parallel "+i);
  ExpectMixed(mixed.Count==32,"only fighting remain");
  TestReturnOverflow();
  ResetManualOrders();Console.WriteLine("PASS MixedReturn "+mixedChecks+" checks, 768 combinations, 24 transitions, 128 simultaneous mixed teams. Native callbacks mocked.");
 }

 static void TestReturnOverflow(){
  foreach(string city in new[]{"personal","mayor","unassigned","delegated"})
  foreach(int cap in new[]{0,1,30})
  foreach(int previous in new[]{0,2})
  foreach(int returned in new[]{1,8})
  foreach(bool reload in new[]{true,false}){
   SetupMixed();ResetManualOrders();support.Value=true;rebalanceGarrisons.Value=true;
   var c=AKPDLMELHJO.GLCKKGJNMFO[city];c.Capacity=cap;var list=c.AMPFPDCFKML.PBJLDMLAPFH;
   KABCPBBBEHB Make(int count)=>new(){DGPFCIEJEGE=city,FCCCAEMCIEL="F",GNBJMIDPNMF=7,CMHBAAEHCPF=count,IPJNFPNIHDF=80};
   for(int i=0;i<cap+previous;i++)list.Add(Make(3000));
   var old=list.ToArray();var extra=Enumerable.Range(0,returned).Select(i=>Make(2000+i)).ToArray();
   foreach(var u in extra)list.Add(u);
   RegisterReturned("F",extra.ToDictionary(u=>u.Pointer,u=>city));
   if(reload){
    ResetManualOrders();
    for(int i=0;i<list.Count;i++)list[i]=Make(list[i].CMHBAAEHCPF);
    RestoreMixed();old=list.Take(cap+previous).ToArray();extra=list.Skip(cap+previous).ToArray();
   }
   var all=list.ToArray();
   BeginOverflowDay(c,out var state);
   try{
    ExpectMixed(state!=null&&list.SequenceEqual(old),"ordinary excess and residents untouched");
    BeginOverflowDay(c,out var nested);
    ExpectMixed(nested==null,"no double exemption in a nested daily pass");
    throw new OperationCanceledException();
   }catch(OperationCanceledException){}finally{EndOverflowDay(state);}
   ExpectMixed(all.SequenceEqual(list),"native exception restored order");
   ExpectMixed(MixedExportAllowed(c,extra.ToList(),"capacity-overflow"),"exact excess");
   ExpectMixed(!MixedExportAllowed(c,new(){extra[0],extra[0]},"capacity-overflow"),"duplicate");
   if(old.Length!=0)ExpectMixed(!MixedExportAllowed(c,new(){old[0]},"capacity-overflow"),"old resident");
   ExpectMixed(!MixedExportAllowed(c,new(){extra[0]},"hunt-muster"),"no draft");
   c.Capacity=list.Count-1;
   ExpectMixed(RefreshExcess(c).SetEquals(new[]{extra.Last().Pointer}),"only remaining excess");
   c.Capacity=list.Count;
   ExpectMixed(RefreshExcess(c)==null,"free slot");
   c.Capacity=0;
   BeginOverflowDay(c,out var ordinary);
   ExpectMixed(ordinary==null&&list.SequenceEqual(all),"new unrelated excess never inherits exemption");
   ExpectMixed(!EONGLFEHIGF.EANNGHPLPOJ.Keys.Any(k=>k.StartsWith(OverflowPrefix)),"retired flags");
  }
 }
}
