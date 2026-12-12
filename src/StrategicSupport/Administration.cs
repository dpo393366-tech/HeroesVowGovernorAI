using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Configuration;
using HarmonyLib;

public sealed partial class StrategicSupport
{
 static ConfigEntry<bool> domestic,titles,awards,delegatedMayor;
 void ConfigureAdministration(){
  domestic=Config.Bind("Administration","Domestic",true,"Assign idle/exploring officers to needed civil duties in delegated cities; preserve research and defense assignments.");
  titles=Config.Bind("Administration","Titles",true,"Fill vacant official titles and promote eligible officers without demoting existing holders.");
  awards=Config.Bind("Administration","TreasuryAwards",true,"Automatically distribute treasury items through Treasury Awards, reading its current F12 rules each run.");
  delegatedMayor=Config.Bind("Administration","HonorGovernorDelegation",true,"Legacy setting retained for config compatibility. Player mayor/governor cities always remain manual.");
 }
 // Kept as an inert legacy contract; the old option must never override
 // explicit player mayor/governor control after jurisdiction-r147.
 static bool ExplicitDelegation(DPEPLODJFLG c)=>false;
 static void HonorDelegation(DPEPLODJFLG __instance,ref bool __result){
  try{if(enabled?.Value==true&&JurisdictionBlock(__instance,out _)!=null)__result=false;}catch(Exception e){Error(e);}
 }
 void HookAdministration(Harmony h){
  HarmonyMethod H(string n)=>new HarmonyMethod(typeof(StrategicSupport),n);
  h.Patch(AccessTools.Method(typeof(DPEPLODJFLG),"LFCDPHOEDCB"),postfix:H(nameof(HonorDelegation)));
 }
 static void AfterCityAdministration(DPEPLODJFLG c){
  try{
   if(!Ready()||c?.AMPFPDCFKML==null||!FDJBDOAONLG.FNILOFPFKJE.TryGetValue(c.AMPFPDCFKML.FCCCAEMCIEL,out var f)||f==null)return;
   TryFactionStatecraft(f);
   if(domestic.Value&&Eligible(c,out _)&&!c.NPKOEOFGNCK()&&AIGate("domestic:"+c.GNBJMIDPNMF,f.GOFNAOOIJBI,30)&&DayReady("domestic:"+c.GNBJMIDPNMF,DecisionDays(f.GOFNAOOIJBI))){
    DayReady("domestic:"+c.GNBJMIDPNMF,0,true);AssignDomestic(c,f);
   }
   if(StateCities(f).Count==0||!AIGate("administration:"+f.GOFNAOOIJBI,f.GOFNAOOIJBI,30)||!DayReady("administration:"+f.GOFNAOOIJBI,DecisionDays(f.GOFNAOOIJBI)))return;
   DayReady("administration:"+f.GOFNAOOIJBI,0,true);
   if(titles.Value)try{AssignTitles(f);}catch(Exception e){Error(e);}
   if(awards.Value&&f.GOFNAOOIJBI==FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL){
    var type=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("TreasuryAwards")).FirstOrDefault(t=>t!=null);
    var api=type?.GetMethod("RunScopedAutomatic",System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static);
    if(api==null)Note("treasury-auto unavailable: compatible Treasury Awards not loaded");
    else JournalTreasury(api.Invoke(null,new object[]{f,(Func<COAEICEFHJA,bool>)AutomaticAwardEligible}) as string);
   }
  }catch(Exception e){Error(e);}
 }
 static void AssignDomestic(DPEPLODJFLG c,GCABJCKPBLL f){
  var pool=c.OHMPACBIHCJ(1,false,true,false,false,false,false);if(pool==null)return;
  var available=new List<COAEICEFHJA>();foreach(var h in pool)if(SafeStateOfficer(c,h))available.Add(h);
  var counts=new Dictionary<DOAHFMMBMJC,int>();
  if(c.KMPECJMDLEB!=null)foreach(var h in c.KMPECJMDLEB){
   if(h?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI||h.AMPFPDCFKML.GDOGLAMADHM!=c.GNBJMIDPNMF||h.IPKIALENLGH?.DEDODPGACMI!=CGDBHKICJEJ.None )continue;
   var duty=h.HGJDKKPPEKO.DEDODPGACMI;counts.TryGetValue(duty,out int n);counts[duty]=n+1;
  }
  int Count(DOAHFMMBMJC d)=>counts.TryGetValue(d,out int n)?n:0;
  var rejected=new HashSet<DOAHFMMBMJC>();
  for(int i=0,attempts=0;i<2&&available.Count>0&&attempts<6;attempts++){
   DOAHFMMBMJC duty;var flow=ReadCivicFlow(c);
   if(!rejected.Contains(DOAHFMMBMJC.Security)&&(flow.Security<=0||c.EMGMHODBFIA(f.GOFNAOOIJBI)<80&&Count(DOAHFMMBMJC.Security)==0))duty=DOAHFMMBMJC.Security;
   else if(!rejected.Contains(DOAHFMMBMJC.Patrol)&&(flow.Popular<=0||c.OACPGDMDHGH()<80&&Count(DOAHFMMBMJC.Patrol)==0))duty=DOAHFMMBMJC.Patrol;
   else if(!rejected.Contains(DOAHFMMBMJC.Military)&&StateBorder(c,f)&&Count(DOAHFMMBMJC.Military)==0)duty=DOAHFMMBMJC.Military;
   else if(!rejected.Contains(DOAHFMMBMJC.Manage)&&Count(DOAHFMMBMJC.Manage)<Math.Max(1,(available.Count+Count(DOAHFMMBMJC.Manage))/3))duty=DOAHFMMBMJC.Manage;
   else break;
   double Fit(COAEICEFHJA h)=>duty==DOAHFMMBMJC.Manage?2d*h.FEELPLMDOPP()+h.HHGJLBJJKJD():duty==DOAHFMMBMJC.Military?2d*h.OELHLPGOJDB()+h.EIPKAPIIAPA():h.EIPKAPIIAPA()+h.HHGJLBJJKJD()+h.DPBOMEKBFCD();
   var hero=available.OrderByDescending(Fit).ThenBy(h=>h.GNBJMIDPNMF,StringComparer.Ordinal).First();available.Remove(hero);
   if(!SafeStateOfficer(c,hero))continue;
   var beforeDuty=hero.HGJDKKPPEKO?.DEDODPGACMI;var beforeJob=hero.IPKIALENLGH?.DEDODPGACMI;
   hero.AOEDNOECEOP(duty,false);
   bool started=hero.NDCPPOJGCEL&&hero.HGJDKKPPEKO?.DEDODPGACMI==duty;
   bool assigned=hero.HGJDKKPPEKO?.DEDODPGACMI==duty&&hero.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.None;
   if(assigned){counts[duty]=Count(duty)+1;i++;}else rejected.Add(duty);
   Report($"domestic city={c.GNBJMIDPNMF} officer={hero.GNBJMIDPNMF} duty={duty} assigned={assigned} working={started} beforeDuty={beforeDuty} beforeJob={beforeJob} afterJob={hero.IPKIALENLGH?.DEDODPGACMI} home={hero.AMPFPDCFKML.GDOGLAMADHM} faction={f.GOFNAOOIJBI}",()=>{if(assigned||started)Civil(c,"업무 배정",JHero(hero.GNBJMIDPNMF)+" · "+JDuty(duty.ToString()));});
  }
 }
 static void AssignTitles(GCABJCKPBLL f){foreach(var step in TitleSteps(f)){} }
 static IEnumerable<string> TitleSteps(GCABJCKPBLL f){
  if(UI_OfficialTitleUI.HBPDANLMOMG&&UI_OfficialTitleUI.HBPDANLMOMG.gameObject.activeInHierarchy)yield break;
  var defs=OOAOLFDEOIM.LDFIPOMBFEI;if(defs==null)yield break;
  var ruler=OOAOLFDEOIM.LFADKEFAPMN(f.GOFNAOOIJBI);if(ruler?.AMPFPDCFKML==null)yield break;
  var generation=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;
  var snapshot=TimedAI(f,"title-snapshot",()=>CopyOfficerRegistry());
  int registryCount=OOAOLFDEOIM.DBFAOPOHEEP.Count,probes=0,changed=0;var assigned=new HashSet<IntPtr>();
  var roster=new List<COAEICEFHJA>();var occupied=new HashSet<int>();
  foreach(var h in snapshot){
   if(++probes%16==0){yield return "title-roster";if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f))yield break;}
   if(h?.AMPFPDCFKML?.FCCCAEMCIEL!=f.GOFNAOOIJBI)continue;
   if(h.AMPFPDCFKML.AOPKMMLKGKP>=0)occupied.Add(h.AMPFPDCFKML.AOPKMMLKGKP);
   if(!h.NJGELJHBCOF&&h.GNBJMIDPNMF!=FDJBDOAONLG.NAOOFCELAOB&&h.GNBJMIDPNMF!=f.GOFNAOOIJBI&&ManagedOfficer(h,f))roster.Add(h);
  }
  for(int index=0;index<defs.Count&&changed<4;index++){
   yield return "title-candidate";
   if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f)||OOAOLFDEOIM.DBFAOPOHEEP.Count!=registryCount)yield break;
   if(UI_OfficialTitleUI.HBPDANLMOMG&&UI_OfficialTitleUI.HBPDANLMOMG.gameObject.activeInHierarchy)yield break;
   var d=defs[index];if(d==null||occupied.Contains(index))continue;
   if(d.IEELKJPJMIO<=ruler.AMPFPDCFKML.KPLJDGMHFIM&&ruler.AMPFPDCFKML.AOPKMMLKGKP>2)continue;
   COAEICEFHJA best=null;int skill=int.MinValue,merit=int.MinValue;
   foreach(var h in roster){
    if(++probes%16==0){yield return "title-rank";if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f))yield break;}
    if(!ManagedOfficer(h,f)||h.NJGELJHBCOF||assigned.Contains(h.Pointer)||(h.AMPFPDCFKML.AOPKMMLKGKP>=0&&h.AMPFPDCFKML.AOPKMMLKGKP<=index)||!d.BEMMLBIDNLF(h))continue;
    int a=h.FIHCNONLPNM(d.OLKAMLHNDON),b=h.FMOKCFKGAKC();
    if(best==null||a>skill||a==skill&&(b>merit||b==merit&&StringComparer.Ordinal.Compare(h.GNBJMIDPNMF,best.GNBJMIDPNMF)<0)){best=h;skill=a;merit=b;}
   }
   if(best==null||!ManagedOfficer(best,f))continue;
   bool conflict=false;
   foreach(var h in snapshot){if(++probes%16==0){yield return "title-revalidate";if(AKPDLMELHJO.GLCKKGJNMFO?.Pointer!=generation||!CurrentFaction(f))yield break;}
    if(h?.AMPFPDCFKML?.FCCCAEMCIEL==f.GOFNAOOIJBI&&h.AMPFPDCFKML.AOPKMMLKGKP==index){conflict=true;break;}}
   if(conflict){occupied.Add(index);continue;}
   if(OOAOLFDEOIM.DBFAOPOHEEP.Count!=registryCount||!CurrentFaction(f)||!ManagedOfficer(best,f)||best.AMPFPDCFKML.FCCCAEMCIEL!=f.GOFNAOOIJBI||best.NJGELJHBCOF||!d.BEMMLBIDNLF(best))continue;
   if(UI_OfficialTitleUI.HBPDANLMOMG&&UI_OfficialTitleUI.HBPDANLMOMG.gameObject.activeInHierarchy)yield break;
   int old=best.AMPFPDCFKML.AOPKMMLKGKP;if(old>=0&&old<=index)continue;
   best.AMPFPDCFKML.AOPKMMLKGKP=index;occupied.Add(index);if(old>=0)occupied.Remove(old);assigned.Add(best.Pointer);changed++;
   Report($"official-title faction={f.GOFNAOOIJBI} officer={best.GNBJMIDPNMF} title={old}->{index} nativeEligible=true",()=>Record(f.GOFNAOOIJBI,"관직 임명",JHero(best.GNBJMIDPNMF)));yield return "title-commit";
  }
 }
}
