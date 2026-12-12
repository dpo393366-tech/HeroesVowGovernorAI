using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
public enum MPIIMPCPOKJ{Spy,Rescue,Murder}
public enum IIDJKNAKBOM{Improve=0,ArmyPass=10,Ally1=11,Ally2=12,ReturnCaptive=13,AskForHelp=14,StopWar=15,Trade=16,BreakContract=17,Wait=18}
public class DAMJCPDFIMD{public IIDJKNAKBOM DEDODPGACMI;public string HHDEKBPPBEO;}
public class ONBMJADNEDP{public JEMJDOIFIDC DEDODPGACMI;public int LCLIOIIPGBA,AMAACNLFFKJ,JENFJDPMOJM;}
public class BFDKMDIGFBB:Native{
 public Localized90 DJCAONNAOAG;
 public string GNBJMIDPNMF;public bool DFAKOIJFDKN,ThrowEffect;public int ALHLHDEFDIM,JEHKKIHCNPA=1,BMKFKOMIODP,AEMHJOAKNNJ=100,ONDLDJDFKLE,HHOMNPNALFD=30,Executed;
 public Il2CppSystem.Collections.Generic.List<ONBMJADNEDP> KJIEAGGCDEN=new();public List<int> IKDEJFGOLLA=new();
 public void KOHDBECLOIH(string faction,string target,string actor){Executed++;if(ThrowEffect)throw new Exception("native effect failed after partial execution");}
}
public class KDJHEEIIEAM{public string BKLGMFLENJD,OBCCEJPMFHE;public BFDKMDIGFBB ABFNAABEOGI;public static KDJHEEIIEAM ALDDOHJIKJL(BFDKMDIGFBB s,bool b)=>new(){ABFNAABEOGI=s};}
public partial class GCABJCKPBLL{
 public bool AidAllowed=true;public bool ICFKADBHMMA(string ally,string city)=>AidAllowed&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(city,out var c)&&c.AMPFPDCFKML.FCCCAEMCIEL==ally;
 public Dictionary<string,int> DEADJJAOADM=new();public List<KDJHEEIIEAM> HKGEOLGAFPF=new();public Il2CppSystem.Collections.Generic.List<BFDKMDIGFBB> Strategies=new();
 public int Production=100;public int BIMEDMHINFP(bool x)=>Production;public Il2CppSystem.Collections.Generic.List<BFDKMDIGFBB> BDBALJNGDMH(int mode)=>Strategies;
 public Il2CppSystem.Collections.Generic.List<DPEPLODJFLG> LHGKFIOICMM(){var list=new Il2CppSystem.Collections.Generic.List<DPEPLODJFLG>();list.AddRange(AKPDLMELHJO.GLCKKGJNMFO.Values.Where(c=>c.AMPFPDCFKML.FCCCAEMCIEL==GOFNAOOIJBI));return list;}
}
public partial class COAEICEFHJA{
 public int Travel=10,Skill=75,MissionCalls;public string Target,AidCity;public IIDJKNAKBOM Proposal;
 public int PKONJNOCFPN()=>Skill;public static int TravelQueries;public int MKJOFALBFLG(string target,bool b){TravelQueries++;return Travel;}public int HCBEJENCMGL(MPIIMPCPOKJ action)=>Skill;
 public void PGPOHNHKHLI(string target,DAMJCPDFIMD proposal){MissionCalls++;Target=target;Proposal=proposal.DEDODPGACMI;AidCity=proposal.HHDEKBPPBEO;IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.StartDiplomacy;IPKIALENLGH.AMBCADBFLDK=AMPFPDCFKML.GDOGLAMADHM;IPKIALENLGH.CCGJKEPPCCN=target;IPKIALENLGH.IAFEGBIAMID.Add(proposal);}
 public void GFAAFMHINHF(string target,string hero,MPIIMPCPOKJ action,bool b){MissionCalls++;Target=target;IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.StartScheme;IPKIALENLGH.AMBCADBFLDK=AMPFPDCFKML.GDOGLAMADHM;IPKIALENLGH.ECGCOGKJHGL=target;IPKIALENLGH.CCGJKEPPCCN=hero;IPKIALENLGH.ECILMAJEDLI=action;}
}
public partial class JHMOMCAOPBG{public string AMBCADBFLDK,CCGJKEPPCCN,ECGCOGKJHGL;}
public static partial class OOAOLFDEOIM{public static Dictionary<string,COAEICEFHJA> DBFAOPOHEEP=new();public static COAEICEFHJA LFADKEFAPMN(string id)=>new(){GNBJMIDPNMF=id,AMPFPDCFKML=new(){FCCCAEMCIEL=id,GDOGLAMADHM="capital"}};}
public partial class COAEICEFHJA{public Localized90 DJCAONNAOAG;}
public partial class DPEPLODJFLG{public Localized90 DJCAONNAOAG;}
public static partial class OOAOLFDEOIM{public static Dictionary<string,BFDKMDIGFBB> IPHDFPMDCMD=new();}
public static class StatecraftTests{
 const BindingFlags Flags=BindingFlags.Static|BindingFlags.NonPublic;static int tests;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,Flags).Invoke(null,args);
 static void Set(string name,object x)=>typeof(StrategicSupport).GetField(name,Flags).SetValue(null,x);
 static void Check(bool b,string message){tests++;if(!b)throw new Exception("Statecraft: "+message);}
 static DPEPLODJFLG c;static GCABJCKPBLL f;static List<DPEPLODJFLG> cities;
 static void Setup(){
  typeof(CityIntegrationTests).GetMethod("Setup",Flags).Invoke(null,null);c=(DPEPLODJFLG)typeof(CityIntegrationTests).GetField("c",Flags).GetValue(null);f=(GCABJCKPBLL)typeof(CityIntegrationTests).GetField("f",Flags).GetValue(null);
  Call("Ready");((Dictionary<string,double>)typeof(StrategicSupport).GetField("statecraftDays",Flags).GetValue(null)).Clear();
  FDJBDOAONLG.PLOCBFJAEHB=100;Set("researchOwner",null);Set("researchGovernor",null);Set("researchTeam",null);cities=new(){c};
  c.Roster=Enumerable.Range(0,24).Select(i=>new COAEICEFHJA{GNBJMIDPNMF="s"+i,AMPFPDCFKML=new(){FCCCAEMCIEL=f.GOFNAOOIJBI,GDOGLAMADHM=c.GNBJMIDPNMF},NDCPPOJGCEL=true,HGJDKKPPEKO=new(){DEDODPGACMI=DOAHFMMBMJC.Explore}}).ToList();
  OOAOLFDEOIM.DBFAOPOHEEP.Clear();foreach(var h in c.Roster)OOAOLFDEOIM.DBFAOPOHEEP[h.GNBJMIDPNMF]=h;
  f.HEJGKKKAHMB=100000;c.Power=100;f.LOJDPCMEOKM=2000;
 }
 static BFDKMDIGFBB Strategy(string id,int effect,int amount=20,int instant=1){var s=new BFDKMDIGFBB{GNBJMIDPNMF=id,ALHLHDEFDIM=f.Strategies.Count+1,JEHKKIHCNPA=instant};s.KJIEAGGCDEN.Add(new(){DEDODPGACMI=(JEMJDOIFIDC)effect,LCLIOIIPGBA=amount});f.Strategies.Add(s);return s;}
 static object Pool()=>Call("StateOfficers",cities,f);
 static GCABJCKPBLL Enemy(string id,EENMIPKGEJO relation){var other=new GCABJCKPBLL{GOFNAOOIJBI=id};FDJBDOAONLG.FNILOFPFKJE[id]=other;f.LJLGEILIFKP[id]=new(){PAEABACMIMN=relation};return other;}
 static void CheckActivity(){
  Setup();var player=FDJBDOAONLG.MLPIBOOODNN;var previous=player.AMPFPDCFKML.FCCCAEMCIEL;
  try{
   player.AMPFPDCFKML.FCCCAEMCIEL="F";StrategicSupport.ClearActivity();
   Check(StrategicSupport.HasStrategyFaction()&&StrategicSupport.PlayerStrategyReserve.Value==100&&!StrategicSupport.UnlimitedPlayerStrategy.Value,"default reserve");
   f.LOJDPCMEOKM=199;f.HEJGKKKAHMB=0;var s=Strategy("cash",32,5000);s.DJCAONNAOAG=new(){Text="국고 확충"};
   Check(!(bool)Call("TryStateStrategy",f,cities)&&s.Executed==0&&StrategicSupport.ActivityRows(0).Length==0,"blocked spend is silent");
   f.LOJDPCMEOKM=200;
   Check((bool)Call("TryStateStrategy",f,cities)&&f.LOJDPCMEOKM==100,"exact threshold permitted");
   Check(StrategicSupport.ActivityRows(1).Single().Contains("국고 확충")&&StrategicSupport.ActivityRows(2).Length==0,"localized successful strategy");
   StrategicSupport.PlayerStrategyReserve.Value=222;
   Check((int)Call("SpendableStrategy",f)==0,"custom floor above balance");
   StrategicSupport.UnlimitedPlayerStrategy.Value=true;
   Check((int)Call("SpendableStrategy",f)==100,"unlimited");
   StrategicSupport.UnlimitedPlayerStrategy.Value=false;
   player.AMPFPDCFKML.FCCCAEMCIEL="";
   Check(!StrategicSupport.HasStrategyFaction()&&(int)Call("SpendableStrategy",f)==100,"resigned");
   player.AMPFPDCFKML.FCCCAEMCIEL="old";
   Check(!StrategicSupport.HasStrategyFaction()&&(int)Call("SpendableStrategy",f)==100,"missing faction");
   var enemy=Enemy("E",EENMIPKGEJO.War);enemy.LOJDPCMEOKM=500;
   player.AMPFPDCFKML.FCCCAEMCIEL="E";
   Check((int)Call("SpendableStrategy",enemy)==278&&(int)Call("SpendableStrategy",f)==100,"transferred service");
   player.AMPFPDCFKML.FCCCAEMCIEL="F";OOAOLFDEOIM.DBFAOPOHEEP["E"]=new(){DJCAONNAOAG=new(){Text="조조"}};
   Call("Military","E","요격","전선",12345L);Call("Record","E","내정","숨김",false);
   Check(StrategicSupport.ActivityRows(2).Single().Contains("조조군")&&StrategicSupport.ActivityRows(0)[0].Contains("12,345명"),"foreign military only, newest first");
   var d=c.EDENKMNBOCG[0];var a=new HLPPHMOHLGP{GNBJMIDPNMF="b",DJCAONNAOAG=new(){Text="시장"}};
   var b=new HLPPHMOHLGP{GNBJMIDPNMF="b2",DJCAONNAOAG=new(){Text="대시장"}};
   OOAOLFDEOIM.NFDNLJELMEC["b"]=a;OOAOLFDEOIM.NFDNLJELMEC["b2"]=b;
   string[] Book()=>StrategicSupport.CityJournalRows("city");
   Check(Book().Length==0,"first scan establishes baseline");
   d.FHEGCDAKJMK.Add(new(){GNBJMIDPNMF=11,POOICJGIGFM=a});
   Check(Book().Single().Contains("건설")&&Book().Length==1,"build once");
   d.FHEGCDAKJMK[0].POOICJGIGFM=b;Check(Book()[0].Contains("시장 → 대시장"),"upgrade");
   d.FHEGCDAKJMK.Clear();Check(Book()[0].Contains("철거"),"demolition");
   c.Scale++;Check(Book()[0].Contains("도시 확장"),"scale change");
   Check(StrategicSupport.CityJournalRows("other").Length==0&&StrategicSupport.ActivityRows(0).Length==2,"city isolation and no building in L");
   Check(StrategicSupport.ActivityView(2,1).Single()[2]=="red"&&StrategicSupport.ActivityView(1,2).Single()[0].Contains("책략 실행"),"independent faction and topic filters");
   Call("Military","F","증원 출발","병력",1L);Call("Record","F","기술 연구","연구",false);
   Check(StrategicSupport.ActivityView(1,1).Single()[2]=="normal"&&StrategicSupport.ActivityView(1,3).Single()[1]=="연구"&&StrategicSupport.ActivityView(2,3).Length==0,"reinforcement stays normal and research filtered");
   var force=new Wo_DeployTeamCtrl{m_belongPower="E",m_id=120,m_deployState=BCLMBKEEEMG.Assemble,m_responseToPlayer=true};
   var foe=new Wo_DeployTeamCtrl{m_belongPower="F",m_id=121};force.m_responseTeam=foe;
   int before=StrategicSupport.ActivityRows(2).Length;
   Call("ObserveIntercept",force);
   Check(StrategicSupport.ActivityRows(2).Length==before,"preflight does not announce an order");
   force.m_deployState=BCLMBKEEEMG.Expedition;Call("JournalDeparture",force,c);Call("ObserveIntercept",force);
   Check(StrategicSupport.ActivityRows(2).Length==before+1&&StrategicSupport.ActivityView(2,1)[0][0].Contains("요격 출발"),"intercept result recorded exactly once");
   StrategicSupport.SetActivityPageSize(14);
   for(int i=0;i<2100;i++)Call("Record","F","수송",i.ToString(),false);
   Check(StrategicSupport.ActivityRows(0).Length==700&&StrategicSupport.ActivityRows(0)[0].EndsWith("2099")&&StrategicSupport.ActivityView(0,0)[699][1]=="1400"&&StrategicSupport.ActivityView(0,0)[0][2]=="gold","50 pages, oldest purged, yellow logistics");
   StrategicSupport.SetActivityPageSize(9);StrategicSupport.SetActivityPageSize(20);
   Check(StrategicSupport.ActivityRows(0).Length==450,"resizing never restores purged rows");
   StrategicSupport.ClearActivity();Check(Book().Length==0&&StrategicSupport.ActivityRows(0).Length==0,"clear all journals");
   Console.WriteLine("PASS reserve, live affiliation, action filters and separate city history");
  }finally{player.AMPFPDCFKML.FCCCAEMCIEL=previous;StrategicSupport.PlayerStrategyReserve.Value=100;StrategicSupport.UnlimitedPlayerStrategy.Value=false;}
 }
 public static void Run(){
  CheckActivity();
  Setup();f.HEJGKKKAHMB=0;var money=Strategy("cash",32,5000);Check((bool)Call("TryStateStrategy",f,cities)&&money.Executed==1&&f.LOJDPCMEOKM==1900,"native instant effect paid once");Check(!(bool)Call("TryStateStrategy",f,cities)&&money.Executed==1,"native cooldown prevents duplicate");
  Setup();c.AMPFPDCFKML.CJOMACINGIP=0;var food=Strategy("food",16,20,0);food.ONDLDJDFKLE=40;var existing=new KDJHEEIIEAM{ABFNAABEOGI=new(){GNBJMIDPNMF="manual",ALHLHDEFDIM=99,ONDLDJDFKLE=30}};f.HKGEOLGAFPF.Add(existing);
  Check((bool)Call("TryStateStrategy",f,cities)&&f.HKGEOLGAFPF.Count==2&&f.HKGEOLGAFPF.Contains(existing),"ongoing benefit preserves existing manual strategy");Check(!(bool)Call("TryStateStrategy",f,cities)&&f.HKGEOLGAFPF.Count==2,"active type does not stack");
  Setup();c.AMPFPDCFKML.CJOMACINGIP=0;food=Strategy("food",16,20,0);food.ONDLDJDFKLE=101;Check(!(bool)Call("TryStateStrategy",f,cities)&&f.LOJDPCMEOKM==2000,"upkeep cannot exceed production");
  food.ONDLDJDFKLE=100;f.LOJDPCMEOKM=299;Check(!(bool)Call("TryStateStrategy",f,cities),"two upkeep periods remain after start cost");
  Setup();c.AMPFPDCFKML.CJOMACINGIP=0;food=Strategy("mixed",16);food.KJIEAGGCDEN.Add(new(){DEDODPGACMI=(JEMJDOIFIDC)999,LCLIOIIPGBA=-20});Check(!(bool)Call("TryStateStrategy",f,cities),"unmodeled tradeoff is not silently ignored");
  Setup();f.HEJGKKKAHMB=0;money=Strategy("fault",32);money.ThrowEffect=true;try{Call("TryStateStrategy",f,cities);}catch(TargetInvocationException){}Check(f.LOJDPCMEOKM==1900&&money.Executed==1&&!(bool)Call("TryStateStrategy",f,cities),"partial native exception does not refund into repeated free effects");
  Setup();var pool=(List<(DPEPLODJFLG City,COAEICEFHJA Hero)>)Pool();Check(pool.Count==24,"occupied exploration officers available without stopping their duties");c.Roster[0].HGJDKKPPEKO.DEDODPGACMI=DOAHFMMBMJC.Military;c.Roster[1].IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.Technology;
  pool=(List<(DPEPLODJFLG City,COAEICEFHJA Hero)>)Pool();Check(pool.Count==22&&!pool.Any(p=>p.Hero==c.Roster[0]||p.Hero==c.Roster[1]),"military and research protected");c.Roster[2].IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.Technology;Check(((List<(DPEPLODJFLG,COAEICEFHJA)>)Pool()).Count==21,"researchers remain protected without blocking every idle envoy");
  Setup();var other=Enemy("enemy",EENMIPKGEJO.War);var ec=new DPEPLODJFLG{GNBJMIDPNMF="enemyCity",Power=500};ec.AMPFPDCFKML.FCCCAEMCIEL="enemy";AKPDLMELHJO.GLCKKGJNMFO[ec.GNBJMIDPNMF]=ec;c.PPDFGFECLKN.Add(ec);
  pool=(List<(DPEPLODJFLG City,COAEICEFHJA Hero)>)Pool();Check((bool)Call("TryStateDiplomacy",f,cities,pool)&&c.Roster.Any(h=>h.Proposal==IIDJKNAKBOM.StopWar&&h.MissionCalls==1),"overmatched faction sends native ceasefire proposal");Check(!(bool)Call("TryStateDiplomacy",f,cities,pool),"target diplomacy cooldown");
  Setup();other=Enemy("enemy",EENMIPKGEJO.War);ec=new(){GNBJMIDPNMF="enemyCity",Power=50};ec.AMPFPDCFKML.FCCCAEMCIEL="enemy";c.PPDFGFECLKN.Add(ec);pool=(List<(DPEPLODJFLG City,COAEICEFHJA Hero)>)Pool();Check(!(bool)Call("TryStateDiplomacy",f,cities,pool),"healthy front does not automatically surrender initiative");Check((bool)Call("TryStateSpy",f,cities,pool)&&c.Roster.Count(h=>h.MissionCalls==1)==1,"hostile adjacent city receives one native spy");Check(!(bool)Call("TryStateSpy",f,cities,pool),"spy target cooldown");
  Setup();c.Siege=true;Check(((List<(DPEPLODJFLG,COAEICEFHJA)>)Pool()).Count==0,"siege never exports envoy or spy");
  Setup();var traveler=c.Roster[0];traveler.GFAAFMHINHF("farCity","",MPIIMPCPOKJ.Spy,false);c.Roster.Remove(traveler);var envoy=c.Roster[0];envoy.PGPOHNHKHLI("farFaction",new(){DEDODPGACMI=IIDJKNAKBOM.Ally1});c.Roster.Remove(envoy);
  Check(((List<(DPEPLODJFLG,COAEICEFHJA)>)Pool()).Count==0,"travellers missing from city roster still count toward faction cap after load");
  Setup();other=Enemy("ally",EENMIPKGEJO.Ally);var aidCity=new DPEPLODJFLG{GNBJMIDPNMF="allyRear",Power=500};aidCity.AMPFPDCFKML.FCCCAEMCIEL="ally";for(int i=0;i<3;i++)aidCity.AMPFPDCFKML.PBJLDMLAPFH.Add(new());AKPDLMELHJO.GLCKKGJNMFO[aidCity.GNBJMIDPNMF]=aidCity;
  Check(Call("AidSource",f,other)==aidCity,"native aid names ally source city");aidCity.Siege=true;Check(Call("AidSource",f,other)==null,"ally under siege cannot donate troops");aidCity.Siege=false;f.AidAllowed=false;Check(Call("AidSource",f,other)==null,"native aid eligibility remains required");
  f.AidAllowed=true;Enemy("enemy",EENMIPKGEJO.War);JCCFMNEPIHL.NHMPIFHGAEK[999]=new(){m_belongPower="enemy",m_targetCity=c.GNBJMIDPNMF};pool=(List<(DPEPLODJFLG City,COAEICEFHJA Hero)>)Pool();
  Check(pool.Count==0,"incoming invasion protects home officers before battle arrives");
  // Use a separate rear delegation for an envoy; threatened cities keep staff.
  var rear=new DPEPLODJFLG{GNBJMIDPNMF="rear",Roster=c.Roster};rear.AMPFPDCFKML.FCCCAEMCIEL=f.GOFNAOOIJBI;rear.AMPFPDCFKML.LDLIJCDHLGO=c.AMPFPDCFKML.LDLIJCDHLGO;foreach(var h in rear.Roster)h.AMPFPDCFKML.GDOGLAMADHM=rear.GNBJMIDPNMF;c.Roster=new();cities.Add(rear);AKPDLMELHJO.GLCKKGJNMFO[rear.GNBJMIDPNMF]=rear;
  pool=(List<(DPEPLODJFLG City,COAEICEFHJA Hero)>)Pool();Check((bool)Call("TryStateDiplomacy",f,cities,pool)&&rear.Roster.Any(h=>h.Proposal==IIDJKNAKBOM.StopWar||h.AidCity==aidCity.GNBJMIDPNMF),"rear envoy responds to invaded city without taking its staff");
  // The enemy is on cooldown after the ceasefire envoy: explicitly exercise
  // the allied aid branch and its source-city payload, not just the rank.
  pool=(List<(DPEPLODJFLG City,COAEICEFHJA Hero)>)Pool();Check((bool)Call("TryStateDiplomacy",f,cities,pool)&&rear.Roster.Any(h=>h.Proposal==IIDJKNAKBOM.AskForHelp&&h.AidCity==aidCity.GNBJMIDPNMF),"ally request carries validated rear source city");
  Setup();c.AMPFPDCFKML.CJOMACINGIP=0;food=Strategy("banned",16);food.DFAKOIJFDKN=true;Check(!(bool)Call("TryStateStrategy",f,cities),"mod AI ban remains effective");food.DFAKOIJFDKN=false;food.BMKFKOMIODP=10;Check((bool)Call("TryStateStrategy",f,cities)&&food.Executed==0&&f.HKGEOLGAFPF.Count==1&&f.LOJDPCMEOKM==1900,"delayed benefit queues native execution and pays only once");Check(!(bool)Call("TryStateStrategy",f,cities)&&f.LOJDPCMEOKM==1900,"pending delayed strategy does not duplicate");
  Setup();Check((bool)Call("DayReady","clock",1d,true)&&!(bool)Call("DayReady","clock",1d,false),"paused time cannot repeat planning");FDJBDOAONLG.PLOCBFJAEHB+=1;Check((bool)Call("DayReady","clock",1d,false),"next game day can reconsider");
  Check(StatecraftPolicy.Diplomacy(3,1,false,100,100,true)==250,"ally aid when invaded");Check(StatecraftPolicy.Diplomacy(0,1,true,100,100,false)==150,"alliance needs shared hostile faction");Check(StatecraftPolicy.Diplomacy(0,0,false,100,100,false)==0,"peaceful no-purpose diplomacy suppressed");
  Setup();c.AMPFPDCFKML.LDLIJCDHLGO=FDJBDOAONLG.NAOOFCELAOB;c.AMPFPDCFKML.BBDPNDGIEFN=FDJBDOAONLG.NAOOFCELAOB;c.HOIIMEELNCK=false;
  f.HEJGKKKAHMB=0;money=Strategy("independent-national-cash",32,5000);
  Check(((List<DPEPLODJFLG>)Call("StateCities",f)).Count==0,"fixture has NO delegated cities");
  Call("TryFactionStatecraft",f);Check(money.Executed==0&&f.LOJDPCMEOKM==2000,"no automatic national strategy without delegated cities");
  Check(c.Roster.All(h=>h.MissionCalls==0),"manual city exports no envoy or spy");
  Call("TryFactionStatecraft",f);Check(money.Executed==0,"repeated callbacks do not bypass jurisdiction");
  var random=new Random(156);for(int i=0;i<500;i++){int points=random.Next(5000),start=random.Next(6000),upkeep=random.Next(300),active=random.Next(500),production=random.Next(500);if(StatecraftPolicy.Affordable(points,start,upkeep,active,production))Check(points>=start&&(upkeep==0||(active+upkeep<=production&&points-start>=2*(active+upkeep))),"random strategy resource conservation");}
  Setup();var saving=Strategy("food-cost-saving",19,-30,0);Check((bool)Call("TryStateStrategy",f,cities)&&f.HKGEOLGAFPF.Any(x=>x.ABFNAABEOGI==saving),"negative food expense is beneficial");
  Setup();saving=Strategy("salary-saving",27,-30,0);Check((bool)Call("TryStateStrategy",f,cities),"salary reduction with officers supported");
  Setup();saving=Strategy("bad-cost-increase",19,30,0);Check(!(bool)Call("TryStateStrategy",f,cities),"positive expense increase still rejected");
  Setup();for(int i=0;i<7;i++)f.HKGEOLGAFPF.Add(new(){ABFNAABEOGI=new(){GNBJMIDPNMF="existing"+i,ALHLHDEFDIM=100+i}});
  var mixed=Strategy("fgo-mixed-benefits",12,100,0);mixed.KJIEAGGCDEN.Add(new(){DEDODPGACMI=(JEMJDOIFIDC)19,LCLIOIIPGBA=-50});mixed.KJIEAGGCDEN.Add(new(){DEDODPGACMI=(JEMJDOIFIDC)27,LCLIOIIPGBA=-50});
  Check((bool)Call("TryStateStrategy",f,cities)&&f.HKGEOLGAFPF.Count==8,"eighth mixed national strategy permitted");
  Check(!(bool)Call("TryStateStrategy",f,cities)&&f.HKGEOLGAFPF.Count==8,"new supported active type still deduplicated");
  Setup();var explore=Strategy("exploration",8,30,0);Check((bool)Call("TryStateStrategy",f,cities),"actual exploration workers enable strategy");
  Setup();var unknown=Strategy("private",45,100,0);Check((bool)Call("TryStateStrategy",f,cities),"recognized beneficial private interaction modifier is not rejected as unknown");
  Console.WriteLine($"PASS Statecraft {tests} assertions (native calls mocked; not gameplay).");
 }
}
