using System;using System.Linq;using System.Collections.Generic;using System.Reflection;
public static class Jurisdiction147Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;static List<AFAGFHJONFJ> cities;static MKMOJNAJKJE faction;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Jurisdiction147: "+why);}
 static void Setup(params int[] counts){
  NEINKOOBJIH.OPIKIHPNCIP="player";
  typeof(City80Tests).GetMethod("Setup",F).Invoke(null,new object[]{counts});
  cities=(List<AFAGFHJONFJ>)typeof(City80Tests).GetField("cities",F).GetValue(null);faction=NEINKOOBJIH.COCMABJFOFH["F"];
  NEINKOOBJIH.POMNMBGDDIN=new(){OJPECMNINNA="player",LMPMNLLGOEC=new(){LMMNKIOAGLC="F"}};
  faction.ANMMMOIKLEG["gov2"]=new(){LMMNKIOAGLC="F"};Call("ResetWork");Call("Ready");
 }
 static bool Allowed(AFAGFHJONFJ c)=>(bool)Call("StaffingDestination",c,faction);
 static void Change(AFAGFHJONFJ c,string mode){
  switch(mode){case "unassigned":c.LMPMNLLGOEC.IPJHOOJBCKI="";break;case "personal":c.LMPMNLLGOEC.IPJHOOJBCKI=NEINKOOBJIH.OPIKIHPNCIP;break;
   case "mayor":c.LMPMNLLGOEC.BKENJPNKMGI=NEINKOOBJIH.OPIKIHPNCIP;break;case "missing":c.LMPMNLLGOEC.IPJHOOJBCKI="missing";break;
   case "foreign":c.LMPMNLLGOEC.LMMNKIOAGLC="enemy";break;case "stale":faction.ANMMMOIKLEG["gov"].LMMNKIOAGLC="enemy";break;}
 }
 static void Staffing(){foreach(var step in (IEnumerable<string>)Call("AdministrativeStaffingSteps",faction)){} }
 static bool Moved()=>AEHAGJAKNEK.IEOHLJLICOA.Values.Any(h=>h.MoveCalls>0);
 public static void Run(){
  foreach(string mode in new[]{"unassigned","personal","mayor","missing","foreign","stale"})foreach(bool toggle in new[]{false,true}){
   Setup(24,0);var c=cities[0];c.OPNKGGKHAGJ=toggle;Change(c,mode);
   Check(!Allowed(c),mode+" denied irrespective of personal automation="+toggle);
   object[] eligible={c,null};Check(!(bool)Call("Eligible",eligible),mode+" no civic AI");
   object[] native={c,true};Call("HonorDelegation",native);Check(!(bool)native[1],mode+" native automation cannot bypass jurisdiction");
   Check(!StrategicSupport.AutomaticAwardEligible(c.Roster[0]),mode+" no automatic treasury recipient");
   Staffing();Check(!Moved(),mode+" no outgoing independent officer transfer");
  }
  foreach(string mode in new[]{"unassigned","personal","mayor","missing","foreign"}){
   Setup(24,0);Change(cities[1],mode);Staffing();Check(!Moved(),mode+" no incoming independent officer transfer");
  }
  Setup(24,0,0);cities[1].LMPMNLLGOEC.IPJHOOJBCKI="gov2";Change(cities[2],"unassigned");Staffing();
  Check(Moved()&&cities[0].Roster.Any(h=>h.OGPEJIEHDAN.NHKNHHIBOGK==cities[1].OJPECMNINNA),"actual transfers cross two distinct appointed governors");
  Check(!cities[0].Roster.Any(h=>h.OGPEJIEHDAN.NHKNHHIBOGK==cities[2].OJPECMNINNA),"unassigned city not included in eligible quota pool");
  Setup(24,0);NEINKOOBJIH.OPIKIHPNCIP="F";NEINKOOBJIH.POMNMBGDDIN.OJPECMNINNA="F";faction.ANMMMOIKLEG["F"]=new(){LMMNKIOAGLC="F"};
  foreach(var c in cities)c.LMPMNLLGOEC.IPJHOOJBCKI="F";Staffing();Check(!Moved()&&((List<AFAGFHJONFJ>)Call("StateCities",faction)).Count==0,"player ruler without NPC delegation has no automatic civic jurisdiction");
  cities[0].LMPMNLLGOEC.IPJHOOJBCKI="gov";cities[1].LMPMNLLGOEC.IPJHOOJBCKI="gov2";Staffing();Check(Moved(),"appointing NPC governors immediately enables cross-district staffing for player ruler");
  Setup(24,0);faction.ANMMMOIKLEG["F"]=new(){LMMNKIOAGLC="F"};cities[0].LMPMNLLGOEC.IPJHOOJBCKI="F";Staffing();Check(Moved(),"NPC ruler jurisdiction accepts ordinary officer distribution");
  foreach(int side in new[]{0,1})foreach(string mode in new[]{"unassigned","mayor","foreign","stale"}){
   Setup(24,0);bool changed=false;
   foreach(var step in (IEnumerable<string>)Call("AdministrativeStaffingSteps",faction))if(!changed&&step=="relocation-validation"){Change(cities[side],mode);changed=true;}
   Check(changed&&!Moved(),"revoke "+mode+" side="+side+" after planning before native movement");
  }
  Setup(24,0);var h=cities[0].Roster[1];var target=cities[1].OJPECMNINNA;Change(cities[1],"unassigned");
  Check(!(bool)Call("GuardFamilyRelocation",h,target),"ordinary native transfer blocked even outside custom planner");
  object[] scope={0};Call("BeginManualInput",scope);try{Check((bool)Call("GuardFamilyRelocation",h,target),"direct manual transfer remains available");}finally{Call("EndManualInput",scope[0]);}
  foreach(var job in new[]{GCPCLLMKIMM.CityMove,GCPCLLMKIMM.EndDiplomacy,GCPCLLMKIMM.EndScheme}){h.OGPEJIEHDAN.HFBAJIGHOAF=job;Check((bool)Call("GuardFamilyRelocation",h,target),"existing travel or mission return preserved: "+job);}
  h.OGPEJIEHDAN.HFBAJIGHOAF=GCPCLLMKIMM.None;cities[1].LMPMNLLGOEC.LMMNKIOAGLC="enemy";Check((bool)Call("GuardFamilyRelocation",h,target),"capture/faction transfer keeps native behavior");
  Setup(24,0);var enabled=(BepInEx.Configuration.ConfigEntry<bool>)typeof(StrategicSupport).GetField("enabled",F).GetValue(null);enabled.Value=false;Change(cities[1],"unassigned");Check((bool)Call("GuardFamilyRelocation",cities[0].Roster[1],cities[1].OJPECMNINNA),"disabled mod restores native transfer");enabled.Value=true;
  // Native state-strategy coroutine must not spend resources after delegation is revoked.
  typeof(StatecraftTests).GetMethod("Setup",F).Invoke(null,null);var sf=(MKMOJNAJKJE)typeof(StatecraftTests).GetField("f",F).GetValue(null);var sc=(AFAGFHJONFJ)typeof(StatecraftTests).GetField("c",F).GetValue(null);
  var strategy=(JFLCKHMFGPJ)typeof(StatecraftTests).GetMethod("Strategy",F).Invoke(null,new object[]{"r147-cash",32,5000,1});int points=sf.PEGLDBENJMF;bool revoked=false;
  foreach(var phase in (IEnumerable<bool>)Call("StateStrategySteps",sf,new List<AFAGFHJONFJ>{sc})){if(!revoked){sc.LMPMNLLGOEC.IPJHOOJBCKI="";revoked=true;}}
  Check(revoked&&strategy.Executed==0&&sf.PEGLDBENJMF==points,"queued national strategy cancelled without spending when last jurisdiction removed");
  // Titles must recheck after the last yielded conflict scan, not just ranking.
  Setup(24,0);AEHAGJAKNEK.NHBPCOGKDML=new(){new(),new(),new()};bool titleRevoked=false;
  foreach(var step in (IEnumerable<string>)Call("TitleSteps",faction))if(step=="title-revalidate"&&!titleRevoked){foreach(var c in cities)c.LMPMNLLGOEC.IPJHOOJBCKI="";titleRevoked=true;}
  Check(titleRevoked&&cities[0].Roster.All(x=>x.LMPMNLLGOEC.JAAMIHKIMKP<0),"title candidate outside jurisdiction cannot be committed after yielded validation");
  Setup(1,0);Change(cities[0],"personal");Change(cities[1],"unassigned");Check(((List<AFAGFHJONFJ>)Call("ProtectedCities",faction)).Count==2,"military planning still sees personal and unassigned cities");
  Check((bool)Call("SupportCity",cities[0],faction)&&(bool)Call("SupportCity",cities[1],faction),"both military endpoints permitted across entire faction");
  Call("ResetWork");Console.WriteLine("PASS Jurisdiction147 "+checks+" appointment matrix, actual cross-district commands, revocation races, native/manual guards, treasury predicate and military scope; native calls mocked.");
 }
}
