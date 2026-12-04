using System;using System.Linq;using System.Collections.Generic;using System.Reflection;
public static class Jurisdiction147Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;static List<DPEPLODJFLG> cities;static GCABJCKPBLL faction;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Jurisdiction147: "+why);}
 static void Setup(params int[] counts){
  FDJBDOAONLG.NAOOFCELAOB="player";
  typeof(City80Tests).GetMethod("Setup",F).Invoke(null,new object[]{counts});
  cities=(List<DPEPLODJFLG>)typeof(City80Tests).GetField("cities",F).GetValue(null);faction=FDJBDOAONLG.FNILOFPFKJE["F"];
  FDJBDOAONLG.MLPIBOOODNN=new(){GNBJMIDPNMF="player",AMPFPDCFKML=new(){FCCCAEMCIEL="F"}};
  faction.FCMJCOGCDFK["gov2"]=new(){FCCCAEMCIEL="F"};Call("ResetWork");Call("Ready");
 }
 static bool Allowed(DPEPLODJFLG c)=>(bool)Call("StaffingDestination",c,faction);
 static void Change(DPEPLODJFLG c,string mode){
  switch(mode){case "unassigned":c.AMPFPDCFKML.LDLIJCDHLGO="";break;case "personal":c.AMPFPDCFKML.LDLIJCDHLGO=FDJBDOAONLG.NAOOFCELAOB;break;
   case "mayor":c.AMPFPDCFKML.BBDPNDGIEFN=FDJBDOAONLG.NAOOFCELAOB;break;case "missing":c.AMPFPDCFKML.LDLIJCDHLGO="missing";break;
   case "foreign":c.AMPFPDCFKML.FCCCAEMCIEL="enemy";break;case "stale":faction.FCMJCOGCDFK["gov"].FCCCAEMCIEL="enemy";break;}
 }
 static void Staffing(){foreach(var step in (IEnumerable<string>)Call("AdministrativeStaffingSteps",faction)){} }
 static bool Moved()=>OOAOLFDEOIM.DBFAOPOHEEP.Values.Any(h=>h.MoveCalls>0);
 public static void Run(){
  foreach(string mode in new[]{"unassigned","personal","mayor","missing","foreign","stale"})foreach(bool toggle in new[]{false,true}){
   Setup(24,0);var c=cities[0];c.HOIIMEELNCK=toggle;Change(c,mode);
   Check(!Allowed(c),mode+" denied irrespective of personal automation="+toggle);
   object[] eligible={c,null};Check(!(bool)Call("Eligible",eligible),mode+" no civic AI");
   object[] native={c,true};Call("HonorDelegation",native);Check(!(bool)native[1],mode+" native automation cannot bypass jurisdiction");
   Check(!StrategicSupport.AutomaticAwardEligible(c.Roster[0]),mode+" no automatic treasury recipient");
   Staffing();Check(!Moved(),mode+" no outgoing independent officer transfer");
  }
  foreach(string mode in new[]{"unassigned","personal","mayor","missing","foreign"}){
   Setup(24,0);Change(cities[1],mode);Staffing();Check(!Moved(),mode+" no incoming independent officer transfer");
  }
  Setup(24,0,0);cities[1].AMPFPDCFKML.LDLIJCDHLGO="gov2";Change(cities[2],"unassigned");Staffing();
  Check(Moved()&&cities[0].Roster.Any(h=>h.IPKIALENLGH.ECGCOGKJHGL==cities[1].GNBJMIDPNMF),"actual transfers cross two distinct appointed governors");
  Check(!cities[0].Roster.Any(h=>h.IPKIALENLGH.ECGCOGKJHGL==cities[2].GNBJMIDPNMF),"unassigned city not included in eligible quota pool");
  Setup(24,0);FDJBDOAONLG.NAOOFCELAOB="F";FDJBDOAONLG.MLPIBOOODNN.GNBJMIDPNMF="F";faction.FCMJCOGCDFK["F"]=new(){FCCCAEMCIEL="F"};
  foreach(var c in cities)c.AMPFPDCFKML.LDLIJCDHLGO="F";Staffing();Check(!Moved()&&((List<DPEPLODJFLG>)Call("StateCities",faction)).Count==0,"player ruler without NPC delegation has no automatic civic jurisdiction");
  cities[0].AMPFPDCFKML.LDLIJCDHLGO="gov";cities[1].AMPFPDCFKML.LDLIJCDHLGO="gov2";Staffing();Check(Moved(),"appointing NPC governors immediately enables cross-district staffing for player ruler");
  Setup(24,0);faction.FCMJCOGCDFK["F"]=new(){FCCCAEMCIEL="F"};cities[0].AMPFPDCFKML.LDLIJCDHLGO="F";Staffing();Check(Moved(),"NPC ruler jurisdiction accepts ordinary officer distribution");
  foreach(int side in new[]{0,1})foreach(string mode in new[]{"unassigned","mayor","foreign","stale"}){
   Setup(24,0);bool changed=false;
   foreach(var step in (IEnumerable<string>)Call("AdministrativeStaffingSteps",faction))if(!changed&&step=="relocation-validation"){Change(cities[side],mode);changed=true;}
   Check(changed&&!Moved(),"revoke "+mode+" side="+side+" after planning before native movement");
  }
  Setup(24,0);var h=cities[0].Roster[1];var target=cities[1].GNBJMIDPNMF;Change(cities[1],"unassigned");
  Check(!(bool)Call("GuardFamilyRelocation",h,target),"ordinary native transfer blocked even outside custom planner");
  object[] scope={0};Call("BeginManualInput",scope);try{Check((bool)Call("GuardFamilyRelocation",h,target),"direct manual transfer remains available");}finally{Call("EndManualInput",scope[0]);}
  foreach(var job in new[]{CGDBHKICJEJ.CityMove,CGDBHKICJEJ.EndDiplomacy,CGDBHKICJEJ.EndScheme}){h.IPKIALENLGH.DEDODPGACMI=job;Check((bool)Call("GuardFamilyRelocation",h,target),"existing travel or mission return preserved: "+job);}
  h.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.None;cities[1].AMPFPDCFKML.FCCCAEMCIEL="enemy";Check((bool)Call("GuardFamilyRelocation",h,target),"capture/faction transfer keeps native behavior");
  Setup(24,0);var enabled=(BepInEx.Configuration.ConfigEntry<bool>)typeof(StrategicSupport).GetField("enabled",F).GetValue(null);enabled.Value=false;Change(cities[1],"unassigned");Check((bool)Call("GuardFamilyRelocation",cities[0].Roster[1],cities[1].GNBJMIDPNMF),"disabled mod restores native transfer");enabled.Value=true;
  // Native state-strategy coroutine must not spend resources after delegation is revoked.
  typeof(StatecraftTests).GetMethod("Setup",F).Invoke(null,null);var sf=(GCABJCKPBLL)typeof(StatecraftTests).GetField("f",F).GetValue(null);var sc=(DPEPLODJFLG)typeof(StatecraftTests).GetField("c",F).GetValue(null);
  var strategy=(BFDKMDIGFBB)typeof(StatecraftTests).GetMethod("Strategy",F).Invoke(null,new object[]{"r147-cash",32,5000,1});int points=sf.LOJDPCMEOKM;bool revoked=false;
  foreach(var phase in (IEnumerable<bool>)Call("StateStrategySteps",sf,new List<DPEPLODJFLG>{sc})){if(!revoked){sc.AMPFPDCFKML.LDLIJCDHLGO="";revoked=true;}}
  Check(revoked&&strategy.Executed==0&&sf.LOJDPCMEOKM==points,"queued national strategy cancelled without spending when last jurisdiction removed");
  // Titles must recheck after the last yielded conflict scan, not just ranking.
  Setup(24,0);OOAOLFDEOIM.LDFIPOMBFEI=new(){new(),new(),new()};bool titleRevoked=false;
  foreach(var step in (IEnumerable<string>)Call("TitleSteps",faction))if(step=="title-revalidate"&&!titleRevoked){foreach(var c in cities)c.AMPFPDCFKML.LDLIJCDHLGO="";titleRevoked=true;}
  Check(titleRevoked&&cities[0].Roster.All(x=>x.AMPFPDCFKML.AOPKMMLKGKP<0),"title candidate outside jurisdiction cannot be committed after yielded validation");
  Setup(1,0);Change(cities[0],"personal");Change(cities[1],"unassigned");Check(((List<DPEPLODJFLG>)Call("ProtectedCities",faction)).Count==2,"military planning still sees personal and unassigned cities");
  Check((bool)Call("SupportCity",cities[0],faction)&&(bool)Call("SupportCity",cities[1],faction),"both military endpoints permitted across entire faction");
  Call("ResetWork");Console.WriteLine("PASS Jurisdiction147 "+checks+" appointment matrix, actual cross-district commands, revocation races, native/manual guards, treasury predicate and military scope; native calls mocked.");
 }
}
