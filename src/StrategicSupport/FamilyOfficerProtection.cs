using System;using BepInEx.Configuration;using HarmonyLib;
public sealed partial class StrategicSupport {
 public static ConfigEntry<bool> ProtectFamilyPrivateTraining,ExcludeFamilyAutoRelocation;
 void ConfigureFamilyProtection(){
  ProtectFamilyPrivateTraining=Config.Bind("OfficerDeployment","ProtectFamilyPrivateTraining",true,"Exclude player-household officers tending private troops from automatic city relocation. Direct player commands remain available.");
  ExcludeFamilyAutoRelocation=Config.Bind("OfficerDeployment","ExcludeFamilyAutoRelocation",false,"Exclude all player-household officers from automatic city relocation, including idle officers. Independent of ruler/governor rank; F12 Officer Deployment.");
 }
 static bool FamilyRelocationProtected(COAEICEFHJA h){
  if(enabled?.Value!=true||h==null||string.IsNullOrEmpty(h.GNBJMIDPNMF)||FDJBDOAONLG.BJKBMIBJOOD?.Contains(h.GNBJMIDPNMF)!=true)return false;
  if(ExcludeFamilyAutoRelocation?.Value==true)return true;
  if(ProtectFamilyPrivateTraining?.Value!=true)return false;
  // The private-training module can briefly clear the job while rebuilding
  // assignments. The actual local troop worker is still protected in that gap.
  if(AKPDLMELHJO.GLCKKGJNMFO==null||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(h.AMPFPDCFKML?.GDOGLAMADHM??"",out var c)||c.CAJAIJDDIPC==null)return false;
  foreach(var a in c.CAJAIJDDIPC)if(a!=null&&a.OBCCEJPMFHE==h.GNBJMIDPNMF&&a.NDCPPOJGCEL
   &&(a.HBNILBFAPJA==LGEJGPLIEHN.None||a.HBNILBFAPJA==LGEJGPLIEHN.Train||a.HBNILBFAPJA==LGEJGPLIEHN.Supplement)
   &&(a.DHBNHNDIDNB&&a.CMHBAAEHCPF<LAOCCPECILG.ELJOEEEBFDI||a.EHILFBJABKO&&(a.EJBMLEDMOPA<LAOCCPECILG.JOKLJICPNIB||a.IPJNFPNIHDF<LAOCCPECILG.IOBPGGNOBFF)))return true;
  return false;
 }
 static bool FamilyCityOfficerProtected(DPEPLODJFLG c,string id){
  if(FDJBDOAONLG.BJKBMIBJOOD?.Contains(id)!=true||c.KMPECJMDLEB==null)return false;
  foreach(var h in c.KMPECJMDLEB)if(h?.GNBJMIDPNMF==id)return FamilyRelocationProtected(h);return false;
 }
 static void HookFamilyProtection(Harmony h){
  HarmonyMethod H(string n)=>new HarmonyMethod(typeof(StrategicSupport),n);
  h.Patch(AccessTools.Method(typeof(COAEICEFHJA),"HBEFCIIHEGK"),prefix:H(nameof(GuardFamilyRelocation)));
  // The native transfer UI issues HBEFCIIHEGK from RowPress synchronously.
  h.Patch(AccessTools.Method(typeof(UI_HeroListInfoUI),"RowPress"),prefix:H(nameof(BeginManualInput)),finalizer:H(nameof(EndManualInput)));
 }
 static bool JurisdictionRelocationAllowed(COAEICEFHJA h,string target){
  // Only new ordinary automatic transfers. Explicit UI commands, mission
  // returns, capture/faction changes and already-travelling jobs remain native.
  if(enabled?.Value!=true||ManualInput||h?.AMPFPDCFKML==null||h.NJGELJHBCOF||h.GNBJMIDPNMF==FDJBDOAONLG.NAOOFCELAOB)return true;
  var job=h.IPKIALENLGH?.DEDODPGACMI;
  if(job!=CGDBHKICJEJ.None&&job!=CGDBHKICJEJ.PrivateMilitary)return true;
  var cities=AKPDLMELHJO.GLCKKGJNMFO;var owner=h.AMPFPDCFKML.FCCCAEMCIEL;var home=h.AMPFPDCFKML.GDOGLAMADHM;
  if(cities==null||string.IsNullOrEmpty(owner)||home==target||!cities.TryGetValue(home??"",out var from)||!cities.TryGetValue(target??"",out var to)
   ||from.AMPFPDCFKML?.FCCCAEMCIEL!=owner||to.AMPFPDCFKML?.FCCCAEMCIEL!=owner)return true;
  return DistributionCity(from,out var faction)&&StaffingDestination(from,faction)&&StaffingDestination(to,faction);
 }
 static bool GuardFamilyRelocation(COAEICEFHJA __instance,string __0){
  try {
   var h=__instance;
   if(!JurisdictionRelocationAllowed(h,__0)){
    if(Gate("jurisdiction-relocation:"+h.GNBJMIDPNMF,30))Note($"jurisdiction-relocation-block officer={h.GNBJMIDPNMF} source={h.AMPFPDCFKML.GDOGLAMADHM} target={__0} unassignedOrPersonal=true");
    return false;
   }
   if(ManualInput||h?.AMPFPDCFKML==null||h.NJGELJHBCOF||h.GNBJMIDPNMF==FDJBDOAONLG.NAOOFCELAOB||h.IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.CityMove||!FamilyRelocationProtected(h))return true;
   // Intercept ordinary same-faction transfers only. Capture, faction changes,
   // invalid destination handling and current travel completion stay native.
   var world=AKPDLMELHJO.GLCKKGJNMFO;string source=h.AMPFPDCFKML.GDOGLAMADHM,owner=h.AMPFPDCFKML.FCCCAEMCIEL;
   if(world==null||string.IsNullOrEmpty(owner)||source==__0||!world.TryGetValue(source??"",out var from)||!world.TryGetValue(__0??"",out var to)||from.AMPFPDCFKML?.FCCCAEMCIEL!=owner||to.AMPFPDCFKML?.FCCCAEMCIEL!=owner)return true;
   if(Gate("family-relocation:"+h.GNBJMIDPNMF,30))Note($"family-relocation-protected officer={h.GNBJMIDPNMF} source={source} target={__0} reason={(ExcludeFamilyAutoRelocation.Value?"household-option":"private-training")} nativeCommandSkipped=true");
   return false;
  }catch(Exception e){Error(e);return true;}
 }
}
