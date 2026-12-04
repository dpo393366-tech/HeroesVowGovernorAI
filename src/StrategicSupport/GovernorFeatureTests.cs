using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
public static class GovernorFeatureTests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int checks;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Governor feature: "+why);}
 static GCABJCKPBLL faction;static DPEPLODJFLG city;
 static void Setup(){typeof(StatecraftTests).GetMethod("Setup",F).Invoke(null,null);faction=(GCABJCKPBLL)typeof(StatecraftTests).GetField("f",F).GetValue(null);city=(DPEPLODJFLG)typeof(StatecraftTests).GetField("c",F).GetValue(null);EONGLFEHIGF.EANNGHPLPOJ=new();UI_NotifyUI.Calls=0;FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL=faction.GOFNAOOIJBI;}
 static string Key=>"local.heroesvow.governor/recruit/v1/"+faction.GOFNAOOIJBI+"/";
 static int Q(string key)=>EONGLFEHIGF.EANNGHPLPOJ.TryGetValue(Key+key,out int v)?v:0;
 static void Recruit(){foreach(var phase in (IEnumerable<string>)Call("RecruitmentQueueSteps",faction)){} }
 static COAEICEFHJA Candidate(string id,JDIMJKHCJGI sex,int talent,bool captive=false){var h=new COAEICEFHJA{GNBJMIDPNMF=id,IEPIBONNOID=sex,NJGELJHBCOF=captive,AMPFPDCFKML=new(){FCCCAEMCIEL=captive?"enemy":"",GDOGLAMADHM=city.GNBJMIDPNMF},Ability=Enumerable.Repeat((double)talent,14).ToArray()};OOAOLFDEOIM.DBFAOPOHEEP[id]=h;if(captive)city.MGPAICLDMPP.Add(h);return h;}
 static void Join(COAEICEFHJA h){h.AMPFPDCFKML.FCCCAEMCIEL=faction.GOFNAOOIJBI;h.NJGELJHBCOF=false;foreach(var a in city.Roster)if(a.IPKIALENLGH.CCGJKEPPCCN==h.GNBJMIDPNMF)a.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.None;}
 static List<int> Solve(List<DevelopmentPolicy.Action> actions,Dictionary<string,DevelopmentPolicy.Need> needs,double p=1,double s=1){List<int> result=null;foreach(var step in CityLayoutOptimizer.Solve(actions,needs,x=>result=x,p,s)){}return result;}
 public static void Run(){
  var cities=new List<OfficerDeploymentPolicy.City>{new(){Id="front",Tier=3,Minimum=4},new(){Id="middle",Tier=2,Minimum=3},new(){Id="rear",Tier=1,Minimum=2}};
  for(int total=0;total<300;total++){var quota=OfficerDeploymentPolicy.Quotas(cities,total);Check(quota.Values.Sum()==total,"officer quota conserves every officer under scarcity and abundance");if(total>=30)Check(quota["front"]>=quota["middle"]&&quota["middle"]>=quota["rear"],"border/middle/rear demand weighting");}
  Setup();var male=Candidate("male",JDIMJKHCJGI.Male,99);var female=Candidate("female",JDIMJKHCJGI.Female,70);var prisoner=Candidate("captive/with/slash",JDIMJKHCJGI.Female,90,true);
  Check((bool)Call("RecruitEligible",faction,prisoner),"own prisoner bypasses native free-officer-only eligibility");
  StrategicSupport.StartRecruitmentQueue(1,2);Recruit();Check(Q("pending")==1&&Q("done")==0,"one pending mission reserves one slot, no premature success");
  Check(city.Roster.Any(h=>h.IPKIALENLGH.CCGJKEPPCCN==prisoner.GNBJMIDPNMF)&&!city.Roster.Any(h=>h.IPKIALENLGH.CCGJKEPPCCN==male.GNBJMIDPNMF),"talented female prisoner ranked ahead of weaker free woman; male excluded");
  Recruit();Check(Q("pending")==1,"repeat scan cannot overshoot target");Join(prisoner);Recruit();Check(Q("done")==1&&Q("pending")==0&&Q("enabled")==0&&UI_NotifyUI.Calls==1,"actual joining completes queue and shows one native notification");Recruit();Check(Q("done")==1&&UI_NotifyUI.Calls==1,"completed queue never recounts or repeats notification");
  Setup();var free=Candidate("free",JDIMJKHCJGI.Male,80);StrategicSupport.StartRecruitmentQueue(2,1);Recruit();Check(Q("pending")==1,"free officer native mission scheduled");foreach(var h in city.Roster)h.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.None;Recruit();Check(Q("done")==0&&Q("pending")==0&&Q("retry/free")>FDJBDOAONLG.PLOCBFJAEHB,"failed mission does not count and has finite retry delay");
  FDJBDOAONLG.PLOCBFJAEHB+=8;StrategicSupport.PauseRecruitmentQueue(true);Recruit();Check(Q("pending")==0,"paused queue does not launch new missions");StrategicSupport.PauseRecruitmentQueue(false);Recruit();Check(Q("pending")==1,"resume launches eligible retry");
  var saved=EONGLFEHIGF.EANNGHPLPOJ;Call("ResetWork");Recruit();Check(Q("pending")==1,"pending work reconstructed from saved flags and native mission");EONGLFEHIGF.EANNGHPLPOJ=new();Recruit();Check(Q("pending")==0&&Q("goal")==0,"another save does not inherit queue");EONGLFEHIGF.EANNGHPLPOJ=saved;
  Setup();Check(StrategicSupport.StartRecruitmentQueue(0,0).Contains("1~1000")&&Q("goal")==0,"invalid requested count rejected without modifying save");
  var needs=new Dictionary<string,DevelopmentPolicy.Need>{{"casino",new(){Missing=2,Target=2}}};var actions=new List<DevelopmentPolicy.Action>();
  for(int tile=0;tile<4;tile++){
   actions.Add(new(){Id="casino",Key="c"+tile,District="D",Tiles=new[]{(long)tile},Limit=2,Priority=10,SecurityFlow=-30,Gains=new(){{"casino",1}}});
   actions.Add(new(){Id="police",Key="p"+tile,District="D",Tiles=new[]{(long)tile},Limit=1,Priority=9,SecurityFlow=60});
   actions.Add(new(){Id="farm",Key="f"+tile,District="D",Tiles=new[]{(long)tile},Limit=5,Priority=1,Agriculture=10,Food=100});
  }
  var plan=Solve(actions,needs);Check(plan.Count==4&&plan.Count(i=>actions[i].Id=="casino")==2&&plan.SelectMany(i=>actions[i].Tiles).Distinct().Count()==4,"two casino goal plus compensation fills all legal cells");double sec=1;foreach(int i in plan){sec+=actions[i].SecurityFlow;Check(sec>=1,"compensation is built before harmful goal, every committed prefix remains sustainable");}
  var remaining=actions.Where(a=>a.Id!="casino").ToList();Check(Solve(remaining,needs).Count==4,"locked building never leaves all usable land vacant");
  Setup();city.PopularFlow90=20;var tax=new BFDKMDIGFBB();tax.KJIEAGGCDEN.Add(new(){DEDODPGACMI=(JEMJDOIFIDC)29,LCLIOIIPGBA=-1});Check(!(bool)Call("StrategyCivicSafe",tax,new List<DPEPLODJFLG>{city}),"negative normal monthly popular flow rejects harmful tax package");city.PopularFlow90=100;Check((bool)Call("StrategyCivicSafe",tax,new List<DPEPLODJFLG>{city}),"same package allowed when infrastructure absorbs cost");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK.Clear();var army=new Wo_DeployTeamCtrl{m_id=900,m_belongPower=faction.GOFNAOOIJBI,Food=123457,Combat=6000};for(int i=0;i<3;i++){var h=city.Roster[i];army.m_listHero.Add(h);army.m_dicDeployArmy[h.GNBJMIDPNMF]=new(){new KABCPBBBEHB{CMHBAAEHCPF=2000}};}JCCFMNEPIHL.NHMPIFHGAEK[army.m_id]=army;
  var refs=(HashSet<IntPtr>)Call("TeamTroops",army);var child=(Wo_DeployTeamCtrl)Call("SplitFieldArmy",army,2500L);Check(child!=null&&army.GetSoldierNum(false)+child.GetSoldierNum(false)==6000&&army.GetFood()+child.GetFood()==123457,"native split preserves soldiers and provisions");var union=(HashSet<IntPtr>)Call("TeamTroops",army);union.UnionWith((HashSet<IntPtr>)Call("TeamTroops",child));Check(union.SetEquals(refs)&&army.m_listHero.Count+child.m_listHero.Count==3,"split preserves troop identities and officers");child.MergeToTeam(army);Check(army.GetSoldierNum(false)==6000&&army.GetFood()==123457&&army.m_listHero.Count==3,"cancelled route can merge child without losses");army.m_warInfo=new();Check(Call("SplitFieldArmy",army,2500L)==null,"active battle cannot be mutated through ordinary aftermath split");
  Call("ResetBattleState");Call("ResetWork");UnityEngine.AI.NavMesh.Blocked=false;JGPEBEJLCDM.RegionAt=null;JGPEBEJLCDM.Region=null;Wa_Controller.m_warInfo=null;
  army.m_assembleCity=city.GNBJMIDPNMF;army.m_deployState=BCLMBKEEEMG.Camp;army.Position=new(0);army.Combat=6000;
  var origin=new BKEDHFGELMK{DJCAONNAOAG="winning-front",MALCGFIEDGL=new[]{faction.GOFNAOOIJBI,"enemy"},CMHBAAEHCPF=new[]{6000,1000},NNHNNPFJPMO=new[]{6000,1000}};
  var destination=new BKEDHFGELMK{DJCAONNAOAG="losing-front",MALCGFIEDGL=new[]{faction.GOFNAOOIJBI,"enemy"},CMHBAAEHCPF=new[]{1000,6000},HBDCHNBAMFL=new(20)};army.m_warInfo=origin;
  faction.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};
  foreach(var list in army.m_dicDeployArmy.Values)origin.PBJLDMLAPFH[0].AddRange(list);
  JCCFMNEPIHL.NHMPIFHGAEK[901]=new(){m_id=901,m_belongPower="enemy",m_warInfo=origin,Combat=1000};
  JCCFMNEPIHL.NHMPIFHGAEK[902]=new(){m_id=902,m_belongPower=faction.GOFNAOOIJBI,m_warInfo=destination,Combat=1000};
  foreach(var phase in (IEnumerable<string>)Call("CrossFrontSteps",destination,faction.GOFNAOOIJBI)){}
  var reinforcements=JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>t.m_targetWarInfo==destination&&t.m_warInfo==null).ToList();
  Check(reinforcements.Count==1,"winning world battle dispatches one partial detachment to losing battle");
  Check(army.GetSoldierNum(false)+reinforcements.Sum(t=>t.GetSoldierNum(false))==6000&&army.GetFood()+reinforcements.Sum(t=>t.GetFood())==123457,"cross-front transaction conserves soldiers and food");
  Check(origin.CMHBAAEHCPF[0]>=origin.CMHBAAEHCPF[1]*1.15&&origin.PBJLDMLAPFH[0].Sum(t=>t.CMHBAAEHCPF)==army.GetSoldierNum(false),"donor retains advantage and removes detached units from battle reserves");
  Check(origin.NNHNNPFJPMO[0]==origin.CMHBAAEHCPF[0],"withdrawal is not reported as casualty");
  double surplus=(double)Call("FrontSurplus",origin,0,100d);Check(surplus>=0&&surplus<=origin.CMHBAAEHCPF[0]-origin.CMHBAAEHCPF[1]*1.15+1,"repeated reassessment cannot spend the original surplus twice");
  var enemyWave=new Wo_DeployTeamCtrl{m_id=909,m_belongPower="enemy",m_targetWarInfo=origin,m_deployState=BCLMBKEEEMG.Expedition,Position=new(5)};enemyWave.m_dicDeployArmy["wave"]=new(){new(){CMHBAAEHCPF=5000}};enemyWave.m_listMovePos.Add(origin.HBDCHNBAMFL);JCCFMNEPIHL.NHMPIFHGAEK[909]=enemyWave;
  Check((double)Call("FrontSurplus",origin,0,100d)==0,"incoming enemy reinforcement prevents stripping a currently winning front");
  typeof(City79Tests).GetMethod("Setup",F).Invoke(null,null);var source=(DPEPLODJFLG)typeof(City79Tests).GetField("c",F).GetValue(null);typeof(StrategicSupport).GetField("supportDestinationSlots",F).SetValue(null,1);
  try{var limited=(Wo_DeployTeamCtrl)Call("GenerateSupport",source,100000,new List<Wo_DeployTeamCtrl>(),new HashSet<IntPtr>());Check(limited!=null&&((HashSet<IntPtr>)Call("TeamTroops",limited)).Count==1,"one-slot occupation destination receives one unit without disabling source reserves");}finally{typeof(StrategicSupport).GetField("supportDestinationSlots",F).SetValue(null,0);}
  Console.WriteLine($"PASS Governor features {checks} checks: recruitment, officer tiers, layout, civic and split conservation; native calls mocked, not gameplay.");
 }
}
