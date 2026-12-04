using System;using System.Collections.Generic;using System.Reflection;using System.Linq;
public partial class DPEPLODJFLG {public List<KABCPBBBEHB> CAJAIJDDIPC=new();}
public partial class KABCPBBBEHB {public bool EHILFBJABKO=true;public int EJBMLEDMOPA,IPJNFPNIHDF;}
public static partial class LAOCCPECILG {public static int JOKLJICPNIB=100,IOBPGGNOBFF=100;}
public class UI_HeroListInfoUI {public void RowPress(int a,int b,int c,int d){}}
public static class Family121Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int checks;static DPEPLODJFLG city,dest;static COAEICEFHJA h;static KABCPBBBEHB troop;static GCABJCKPBLL faction;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,args);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Family121: "+why);}
 static void Setup(){
  typeof(City80Tests).GetMethod("Setup",F).Invoke(null,new object[]{new[]{21,5}});
  var cities=(List<DPEPLODJFLG>)typeof(City80Tests).GetField("cities",F).GetValue(null);city=cities[0];dest=cities[1];h=city.Roster[1];faction=FDJBDOAONLG.FNILOFPFKJE["F"];
  FDJBDOAONLG.MLPIBOOODNN=new COAEICEFHJA{GNBJMIDPNMF="player",AMPFPDCFKML=new(){FCCCAEMCIEL="F",GDOGLAMADHM=city.GNBJMIDPNMF}};
  FDJBDOAONLG.BJKBMIBJOOD.Add(h.GNBJMIDPNMF);h.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.PrivateMilitary;
  troop=new(){OBCCEJPMFHE=h.GNBJMIDPNMF,CMHBAAEHCPF=LAOCCPECILG.ELJOEEEBFDI,HBNILBFAPJA=LGEJGPLIEHN.Train};city.CAJAIJDDIPC.Add(troop);
 }
 static bool Protected()=>(bool)Call("FamilyRelocationProtected",h);
 static bool Guard()=>(bool)Call("GuardFamilyRelocation",h,dest.GNBJMIDPNMF);
 static bool Candidate()=>(bool)Call("AdministrativeCandidate",h,city,new List<DPEPLODJFLG>{city,dest});
 static void Finish(){troop.CMHBAAEHCPF=LAOCCPECILG.ELJOEEEBFDI;troop.EJBMLEDMOPA=LAOCCPECILG.JOKLJICPNIB;troop.IPJNFPNIHDF=LAOCCPECILG.IOBPGGNOBFF;}
 public static void Run(){
  Setup();Check(StrategicSupport.ProtectFamilyPrivateTraining.Value&&!StrategicSupport.ExcludeFamilyAutoRelocation.Value,"independent default protection options");
  Check(Protected()&&!Candidate()&&!Guard(),"ordinary retainer household trainer excluded from planner and native city move");
  Check((bool)Call("RelocationHome",h,city)&&Call("AssignedOfficerCity",h,faction)?.ToString()==city.GNBJMIDPNMF,"protected family still counted in actual city staffing");
  Check(h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.PrivateMilitary&&troop.OBCCEJPMFHE==h.GNBJMIDPNMF,"blocked move never clears private training assignment");
  Finish();Check(!Protected()&&Candidate()&&Guard(),"completion immediately releases protection even if native PrivateMilitary job label has not cleared");
  troop.CMHBAAEHCPF--;Check(Protected(),"recruitment still unfinished after training completion remains protected");
  Finish();troop.IPJNFPNIHDF--;Check(Protected(),"second training stat still incomplete remains protected");
  Finish();StrategicSupport.ExcludeFamilyAutoRelocation.Value=true;Check(Protected()&&!Guard(),"whole household option retains protection after completion");
  StrategicSupport.ExcludeFamilyAutoRelocation.Value=false;Check(!Protected()&&Guard(),"whole household off immediately releases finished officer");
  Setup();StrategicSupport.ProtectFamilyPrivateTraining.Value=false;Check(!Protected()&&Candidate()&&Guard(),"trainer protection can be disabled independently");
  StrategicSupport.ExcludeFamilyAutoRelocation.Value=true;Check(Protected(),"whole household remains effective with training option off");
  Setup();FDJBDOAONLG.BJKBMIBJOOD.Clear();Check(!Protected()&&Candidate()&&Guard(),"non-household NPC private trainer unaffected");
  Setup();h.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.None;Check(Protected()&&!Guard(),"actual troop assignment protects transient None job during trainer refresh");
  h.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.PrivateMilitary;troop.OBCCEJPMFHE="other";Check(!Protected(),"stale PrivateMilitary label without assigned troop is not indefinite protection");
  Setup();troop.HBNILBFAPJA=LGEJGPLIEHN.Deploy;Check(!Protected(),"deployed private army does not count as local training");
  Setup();troop.EHILFBJABKO=false;troop.DHBNHNDIDNB=false;Check(!Protected(),"both private growth tasks disabled releases relocation");
  Setup();object[] scope={0};Call("BeginManualInput",scope);try{Check(Guard(),"direct player move allowed despite protection");Call("BeginManualGovernor");try{Check(!Guard(),"governor called inside UI still uses automatic protection");}finally{Call("EndManualGovernor");}}finally{Call("EndManualInput",scope[0]);}
  Setup();dest.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check(Guard(),"capture or faction transfer not treated as same-faction relocation");
  Setup();h.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.CityMove;Check(Guard(),"already travelling order not cancelled or teleported");
  Setup();foreach(var member in city.Roster.Take(5)){FDJBDOAONLG.BJKBMIBJOOD.Add(member.GNBJMIDPNMF);member.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.PrivateMilitary;city.CAJAIJDDIPC.Add(new(){OBCCEJPMFHE=member.GNBJMIDPNMF,HBNILBFAPJA=LGEJGPLIEHN.Train});}
  foreach(var phase in (IEnumerable<string>)Call("AdministrativeStaffingSteps",faction)){}
  Check(city.Roster.Take(5).All(x=>x.MoveCalls==0),"five household trainers survive real sliced staffing batch");Check(city.Roster.Skip(5).Any(x=>x.MoveCalls>0),"other officers still move to address imbalance");
  Setup();var iterator=((IEnumerable<string>)Call("AdministrativeStaffingSteps",faction)).GetEnumerator();bool changed=false;while(iterator.MoveNext()){if(iterator.Current=="relocation-validation"){StrategicSupport.ExcludeFamilyAutoRelocation.Value=true;FDJBDOAONLG.BJKBMIBJOOD.Clear();foreach(var member in city.Roster)FDJBDOAONLG.BJKBMIBJOOD.Add(member.GNBJMIDPNMF);changed=true;}}iterator.Dispose();Check(changed&&city.Roster.All(x=>x.MoveCalls==0),"option change during sliced planning revalidated before movement commit");
  StrategicSupport.ExcludeFamilyAutoRelocation.Value=false;StrategicSupport.ProtectFamilyPrivateTraining.Value=true;FDJBDOAONLG.BJKBMIBJOOD.Clear();Call("ResetWork");
  Console.WriteLine("PASS Family121 "+checks+" household membership, actual unfinished training, automatic release, native transfer guard, manual commands, batch staffing and option-race checks; native actions mocked.");
 }
}
