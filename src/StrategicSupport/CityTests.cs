using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
namespace Il2CppSystem.Collections.Generic{public class List<T>:System.Collections.Generic.List<T>{static int serial;public IntPtr Pointer=(IntPtr)(++serial);
 public int _version=>(int)typeof(System.Collections.Generic.List<T>).GetField("_version",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(this);}}
public enum BCOOOJIGDJK{None,Military,Civil,Agriculture,Commerce,Resources,Special,Wall}
public enum GHDPIEAINGP{None,Public,Private}
public enum JEMJDOIFIDC{None}
public enum CCGHJKKFOFE{None}
public enum IPLHPBPEJGB{Government,Public,Private,Forest}
public enum GLILHGHKEDA{Up,Down,Left,Right}
public enum KDHNDPNBIEG{Commerce,Agriculture,Function}
public enum NBEOAEMKHIF{BuildingMax,BuildingNum,CityCommerce,CityAgriculture,CityMoneyIncome,CityFoodIncome,CityPopularFeel,CitySecurity,CityPopulation,TwoBlockCommerce,TwoBlockAgriculture}
public class PMDMCHGICCH{}
public class HLPPHMOHLGP:Native{public Localized90 DJCAONNAOAG;
 public GHDPIEAINGP FNDHJLOHABN;
 public string GNBJMIDPNMF,MLPFGCCJPMJ,EJKGJDFEGKE,IIHHKPMBCDG;public bool ABOLIJHDGIF,DHNKAJEHIBA;
 public int EILLIPCJFLD=600,NPELFPKLIKE=2,GPLBPOGEPLO=2,OKEJELMFEKC,DMOLOMJCFJH,GJHNPFMIBAC,KJLNBJFGJHO;
 public int LKIDHIAAKLF=1000,IODOLFOFCNO,LLCGDDNJKBC,OFKLBMCENIE,EIEKEKEAIEL,MILFBNOMBDM,LOJDPCMEOKM,MMACBOMJFCD,EMPHMALIFNJ,EKGPDGMCDPP,FNILJPJCDFK,LGOPGCEHEMA;public bool FJIIHICBLAL=true;public float JAMBOLFOCOB=20;public string BHGJGEBJPLF(int language)=>GNBJMIDPNMF;
 public BCOOOJIGDJK DEDODPGACMI=BCOOOJIGDJK.Commerce;public int[]OMOFNKIGJHG={-1,-1,-1,-1};
 public int GIIPKLLADOL=100,HEMDOBOJALD,NEIBKFDGBHP,LKAFCIJDKIM,AFNPFKDFJGN,CPPMGBHOPKJ;
 public float MOLPEOHMOOH,MIDGFAILFON,LPMNEFJMLDE,PMMKDHBCOPO;
 public int CCOHAIABLLP;public bool NNHLKBAIGIC,FDFMIJBBFHL;
 public bool TechAllowed=true,Prerequisite=true;
 public int CatalogueReads181;public bool LGLHAIIKHEA(PMDMCHGICCH f){CatalogueReads181++;return TechAllowed;}
 public bool OFNLBNBKCGD(DPEPLODJFLG c,bool p)=>Prerequisite;
 public bool GMELNFHINBM(DPEPLODJFLG c,bool p)=>OMOFNKIGJHG[c.BBDGOHFAAJH(true)]>=0&&c.NNJENCFINMD(GNBJMIDPNMF,true,true).Count>=OMOFNKIGJHG[c.BBDGOHFAAJH(true)];
}
public class BKBIKJFPJJC:Native{
 public UnityEngine.Vector3 EJFKFDKAGAI;public GLILHGHKEDA JPNFLLKOENB;public bool EMKOILGELAL;public string GADJICCIBLD;
 public GMLKPHPKKOK[] Cells=Array.Empty<GMLKPHPKKOK>();public GMLKPHPKKOK[] FBLLGNLGAND()=>Cells;
 public HLPPHMOHLGP POOICJGIGFM;public FNAFEMNNBKP CKACGEEMJAH;public int GNBJMIDPNMF,LKIDHIAAKLF=1000,NPPGECGIAKF;public string MNCLJJEGBJB;
 public float PNOHAKFCNCM=100,HBEBOCNGAFE=100;public bool NDCPPOJGCEL,ThrowBeforeUpgrade,ThrowAfterUpgrade,ThrowRepair;
 public List<string>BJKBMIBJOOD=new(),LNMEBMEGGHG=new();public List<BKBIKJFPJJC>PCEGOLACFBL=new();
 public bool FGJGKGCCBOE()=>PNOHAKFCNCM<HBEBOCNGAFE;
 public void FGBJMMPDHIA(int n){LKIDHIAAKLF=(int)Math.Clamp((long)LKIDHIAAKLF+n,0,POOICJGIGFM.LKIDHIAAKLF);if(ThrowRepair)throw new Exception("repair post-change failure");}
 public static int NativeRenewalCalls146;public void IIKDACALCJI(string id,bool complete){NativeRenewalCalls146++;if(ThrowBeforeUpgrade)throw new Exception("upgrade pre-change failure");POOICJGIGFM=OOAOLFDEOIM.NFDNLJELMEC[id];PNOHAKFCNCM=complete?100:0;if(ThrowAfterUpgrade)throw new Exception("upgrade post-change failure");}
}
public class GMLKPHPKKOK:Native{
 public UnityEngine.Vector3 EJFKFDKAGAI;public int DEDODPGACMI,PLFPDKHCMPL,AEEKFKFIIMF,OMILGEBJBJK=-9999,PIKAHOMBDJG,CGFFMJCGHHA,OFIFKMFNFCD;public bool LJHBEIMGELF;public FNAFEMNNBKP CKACGEEMJAH;
}
public class Ci_BuildingCtrl {public static implicit operator bool(Ci_BuildingCtrl x)=>x!=null;public void RemoveBuilding(bool x){}public static Ci_BuildingCtrl GetOne(BKBIKJFPJJC x)=>new();}
public class KCAOHCMKIMB:Native{
 public static KCAOHCMKIMB ALDDOHJIKJL(FNAFEMNNBKP d)=>new(){CKACGEEMJAH=d};
 public bool KCIFHKMONIB=true;public GLILHGHKEDA EJHDGPAHNPB;
 public GMLKPHPKKOK[] EDGHNCJEOKF={new(),new(),new(),new()};public FNAFEMNNBKP CKACGEEMJAH;public int INDGOCKMIOA=2,IELKFKHMMAH=2;public bool Occupied,Street=true;
 public List<BKBIKJFPJJC> PCEGOLACFBL=new();
 public bool CDCOIGLLMGL(HLPPHMOHLGP b)=>!Occupied&&Street&&INDGOCKMIOA*IELKFKHMMAH==b.NPELFPKLIKE*b.GPLBPOGEPLO;
}
public class FNAFEMNNBKP:Native{
 public bool CGNMGLNJLLF;public UnityEngine.Vector3 EJFKFDKAGAI;public int IOHPHCBJBDM,NEGGIIOKJCE,JCFOLLDODEG;
 public Il2CppSystem.Collections.Generic.List<Il2CppSystem.Collections.Generic.List<GMLKPHPKKOK>> EDGHNCJEOKF;
 public void ILHJJHJILDA(){} public void BLGPFKKEFOP(bool unused){if(EDGHNCJEOKF==null)return;APOMOHHDBMM.Clear();if(CGNMGLNJLLF)return;for(int y=0;y<EDGHNCJEOKF.Count;y++)for(int x=0;x<EDGHNCJEOKF[y].Count;x++)for(int h=1;h<=2;h++)for(int w=1;w<=2;w++){
  if(y+h>EDGHNCJEOKF.Count||x+w>EDGHNCJEOKF[y].Count)continue;var cells=new List<GMLKPHPKKOK>();for(int yy=y;yy<y+h;yy++)for(int xx=x;xx<x+w;xx++)cells.Add(EDGHNCJEOKF[yy][xx]);if(cells.Any(q=>q.OMILGEBJBJK!=-9999))continue;
  APOMOHHDBMM.Add(new(){CKACGEEMJAH=this,INDGOCKMIOA=w,IELKFKHMMAH=h,EDGHNCJEOKF=cells.ToArray(),Street=cells.Any(q=>q.LJHBEIMGELF),KCIFHKMONIB=cells.Any(q=>q.LJHBEIMGELF)});
 }}
 public void FCHFMLKOBJB(BKBIKJFPJJC x,bool unused){x.CKACGEEMJAH=this;FHEGCDAKJMK.Add(x);foreach(var q in x.Cells)q.OMILGEBJBJK=x.GNBJMIDPNMF;if(CGNMGLNJLLF&&x.Cells.Length>0){x.NPPGECGIAKF=x.Cells[0].PIKAHOMBDJG;JAPMDGNEFOE.CMMOBJPCLMH.Add(x);}}
 static int wallSerial=30000;public int GroundWallCalls,WallCalls;public bool FailWallLink;
 public void CIGLDNPFLLP(BKBIKJFPJJC x,bool skipRefresh,bool register){
  WallCalls++;if(NoRegister)return;x.GNBJMIDPNMF=++wallSerial;
  x.Cells=FailWallLink?Array.Empty<GMLKPHPKKOK>():EDGHNCJEOKF.SelectMany(r=>r).Where(q=>(q.EJFKFDKAGAI-JAPMDGNEFOE.KKFJGGKBJBD-EJFKFDKAGAI-x.EJFKFDKAGAI).sqrMagnitude<1).Take(1).ToArray();
  FCHFMLKOBJB(x,true);if(ThrowAfterRegister)throw new InvalidOperationException("scene refresh failed");
 }
 public string IMNNKPGNBBF;public int ILNNDNOPGGK(PMDMCHGICCH faction,bool privateTax)=>FHEGCDAKJMK.Sum(x=>x.POOICJGIGFM.GIIPKLLADOL);
 public string GNBJMIDPNMF;public DPEPLODJFLG JAPMDGNEFOE;public IPLHPBPEJGB MNDPBCDFIEL=IPLHPBPEJGB.Public;
 public KDHNDPNBIEG DEDODPGACMI=KDHNDPNBIEG.Function;public List<BKBIKJFPJJC>FHEGCDAKJMK=new();public Il2CppSystem.Collections.Generic.List<KCAOHCMKIMB>APOMOHHDBMM=new();
 public int FIOEKALDGAE()=>FHEGCDAKJMK.Sum(x=>x.POOICJGIGFM.NEIBKFDGBHP);
 public int ONOELHPCIHK()=>FHEGCDAKJMK.Sum(x=>x.POOICJGIGFM.LKAFCIJDKIM);
 public bool NoRegister,ThrowAfterRegister;
 public void LLBMGBBFGBK(HLPPHMOHLGP b,KCAOHCMKIMB p){if(CGNMGLNJLLF)GroundWallCalls++;if(NoRegister)return;p.Occupied=true;var created=new BKBIKJFPJJC{GNBJMIDPNMF=10000+FHEGCDAKJMK.Count,POOICJGIGFM=b,CKACGEEMJAH=this,PNOHAKFCNCM=0,LKIDHIAAKLF=b.LKIDHIAAKLF,Cells=CGNMGLNJLLF?Array.Empty<GMLKPHPKKOK>():p.EDGHNCJEOKF.Take(p.INDGOCKMIOA*p.IELKFKHMMAH).ToArray()};FCHFMLKOBJB(created,false);if(ThrowAfterRegister)throw new InvalidOperationException("scene refresh failed");}
 public void HPGIBKCLPBH(BKBIKJFPJJC x){FHEGCDAKJMK.Remove(x);JAPMDGNEFOE?.CMMOBJPCLMH.Remove(x);foreach(var q in x.Cells)if(q.OMILGEBJBJK==x.GNBJMIDPNMF)q.OMILGEBJBJK=-9999;}
}
public class KPDEIMJOKMH{public NBEOAEMKHIF DEDODPGACMI;public string KAHEPPKCPJB;public int IBGKPCKJFOG;}
public class AKDIJHLFNGB{
 public Func<DPEPLODJFLG,bool> GoalCheck;public bool JEEIEPDMEEH,Complete;public int DKLNNBIEKJD;public List<KPDEIMJOKMH>EIMKHBHMAAJ=new();public bool AEALBPBCFNL(DPEPLODJFLG c)=>GoalCheck?.Invoke(c)??Complete;
}
public class LDJBMBCGPAO{public int Cost,ABOGMOONNGM,BOHHODIGJPA,FDEOIMBOCNN;public string LEKEIDCCIDP;public Il2CppSystem.Collections.Generic.List<COAEICEFHJA> KMPECJMDLEB=new();public int HPABPGOEIDD()=>Cost;}
public class NHFJBJJBAKC {public int MinAbility;public int[] EOJLFKDNIMG={500},JAMBOLFOCOB={10000},MJNMACCGIIH={1};public Il2CppSystem.Collections.Generic.List<string> GJDCMMGEPDI=new();public bool CCFLNDKPNCI(COAEICEFHJA h,int level)=>h.NativeEligible&&h.Ability[2]>=MinAbility;}
public partial class GCABJCKPBLL{public float JIPNKFNDGJD(JEMJDOIFIDC kind,DPEPLODJFLG c)=>0;public int MILFBNOMBDM=1000,LOJDPCMEOKM=1000;public PMDMCHGICCH BJAIOOIOMDF=new();public Dictionary<string,LDJBMBCGPAO> ICIPFONAGCC=new();}
public partial class MKDMPIHLAFE{public int ResearchCalls;public Action OnResearch;public bool ThrowResearch;public void NFFNJFDHNIA(){ResearchCalls++;OnResearch?.Invoke();if(ThrowResearch)throw new Exception("injected research failure");}public Il2CppSystem.Collections.Generic.List<DPEPLODJFLG> LHGKFIOICMM(){var result=new Il2CppSystem.Collections.Generic.List<DPEPLODJFLG>();foreach(var c in AKPDLMELHJO.GLCKKGJNMFO.Values)if(c.AMPFPDCFKML.FCCCAEMCIEL==FCCCAEMCIEL && FDJBDOAONLG.FNILOFPFKJE[FCCCAEMCIEL].FCMJCOGCDFK.TryGetValue(c.AMPFPDCFKML.LDLIJCDHLGO,out var g) && g.Pointer==Pointer)result.Add(c);return result;}}
public static partial class OOAOLFDEOIM{public static bool LFADKEFAPMN(string id,out COAEICEFHJA h){h=null;return false;}public static Dictionary<string,HLPPHMOHLGP> NFDNLJELMEC=new();public static Dictionary<string,NHFJBJJBAKC> HJMOGPOMJDN=new();}
public partial class DPEPLODJFLG{
 public UnityEngine.Vector3 KKFJGGKBJBD;public Il2CppSystem.Collections.Generic.List<BKBIKJFPJJC> CMMOBJPCLMH=new();
 // Native DAEIKODOFGJ visits only the requested wall side, then advances
 // the first unfinished project on it. A registered row with side zero stalls.
 public float DAEIKODOFGJ(float effort,int side){foreach(var x in CMMOBJPCLMH)if(x.NPPGECGIAKF==side&&x.FGJGKGCCBOE()){float used=Math.Min(effort,x.HBEBOCNGAFE-x.PNOHAKFCNCM);x.PNOHAKFCNCM+=used;return effort-used;}return effort;}
 public float NKPGLBHBJNM(CCGHJKKFOFE kind)=>0;
 public Il2CppSystem.Collections.Generic.List<FNAFEMNNBKP>EDENKMNBOCG=new();public List<AKDIJHLFNGB>PBEIPCKOKGL=new();public bool Siege,CanPlan=true;
 public int StaffingCalls;public void KOHFPFADOEF(){StaffingCalls++;}
 // Matches installed native LFCDPHOEDCB: only the actual mayor/governor
 // being the player makes the personal automation flag relevant.
 public bool LFCDPHOEDCB(bool x)=>CanPlan&&((AMPFPDCFKML.LDLIJCDHLGO!=FDJBDOAONLG.NAOOFCELAOB&&AMPFPDCFKML.BBDPNDGIEFN!=FDJBDOAONLG.NAOOFCELAOB)||(x&&HOIIMEELNCK));public bool NPKOEOFGNCK()=>Siege;
 public Il2CppSystem.Collections.Generic.List<COAEICEFHJA> OHMPACBIHCJ(int mode,bool a,bool b,bool cc,bool d,bool e,bool f){object[] prefix={this,mode,b};typeof(StrategicSupport).GetMethod("IncludeResearchWorkers",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,prefix);b=(bool)prefix[2];var result=new Il2CppSystem.Collections.Generic.List<COAEICEFHJA>();foreach(var h in KMPECJMDLEB)if(h.NativeEligible&&(!h.NDCPPOJGCEL||b)&&h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.None)result.Add(h);object[] postfix={this,result};typeof(StrategicSupport).GetMethod("FilterResearchWorkers",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,postfix);LastNativePool=(Il2CppSystem.Collections.Generic.List<COAEICEFHJA>)postfix[1];return LastNativePool;}
 public Il2CppSystem.Collections.Generic.List<COAEICEFHJA> LastNativePool;
 public int MoneyIncome,FoodIncome;public int Security,Popular,Scale;public int[] MetricReads169=new int[6];public int EMGMHODBFIA(string faction){MetricReads169[4]++;return Security;}public int OACPGDMDHGH(){MetricReads169[5]++;return Popular;}public int BBDGOHFAAJH(bool x)=>Scale;public int IDELHPCACNK(){MetricReads169[0]++;return 0;}public int AGEOGJAODDA(){MetricReads169[1]++;return 0;}public int ILNNDNOPGGK(){MetricReads169[2]++;return MoneyIncome;}public int KEPCMCNEJBC(bool x){MetricReads169[3]++;return FoodIncome;}
 public List<BKBIKJFPJJC> NNJENCFINMD(string id,bool a,bool b)=>EDENKMNBOCG.SelectMany(x=>x.FHEGCDAKJMK).Where(x=>(a||!x.FGJGKGCCBOE())&&(x.POOICJGIGFM.GNBJMIDPNMF==id||(b&&x.POOICJGIGFM.MLPFGCCJPMJ==id))).ToList();
}
public static class CityIntegrationTests
{
 static int tests;static DPEPLODJFLG c;static GCABJCKPBLL f;static FNAFEMNNBKP d;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
 static void Check(bool x,string reason){tests++;if(!x)throw new Exception(reason);}
 static void Set(string name,object value)=>typeof(StrategicSupport).GetField(name,BindingFlags.Static|BindingFlags.NonPublic).SetValue(null,value);
 static void Setup(){
  new StrategicSupport().Load();AKPDLMELHJO.GLCKKGJNMFO=new();FDJBDOAONLG.FNILOFPFKJE.Clear();OOAOLFDEOIM.NFDNLJELMEC.Clear();
  f=new(){GOFNAOOIJBI="F",HEJGKKKAHMB=1000000};f.FCMJCOGCDFK["gov"]=new(){FCCCAEMCIEL="F"};FDJBDOAONLG.FNILOFPFKJE["F"]=f;
  c=new(){GNBJMIDPNMF="city"};c.AMPFPDCFKML.FCCCAEMCIEL="F";c.AMPFPDCFKML.LDLIJCDHLGO="gov";c.AMPFPDCFKML.HEJGKKKAHMB=70000;AKPDLMELHJO.GLCKKGJNMFO["city"]=c;
  for(int i=0;i<10;i++)c.AMPFPDCFKML.PBJLDMLAPFH.Add(new());
  d=new(){GNBJMIDPNMF="block",JAPMDGNEFOE=c};c.EDENKMNBOCG.Add(d);
  for(int i=0;i<8;i++)d.APOMOHHDBMM.Add(new(){CKACGEEMJAH=d});Call("Ready");
 }
 static HLPPHMOHLGP Add(string id,BCOOOJIGDJK type=BCOOOJIGDJK.Commerce,int cost=600){var b=new HLPPHMOHLGP{GNBJMIDPNMF=id,DEDODPGACMI=type,EILLIPCJFLD=cost};OOAOLFDEOIM.NFDNLJELMEC[id]=b;return b;}
 static bool Build()=>(bool)Call("BuildBest",c,f);
 public static void Run(){
  // Recorded live failure: Xuchang, Wu Zetian as both governor and mayor,
  // player faction, personal automation false. This is delegated, not manual.
  Setup();Add("market");c.GNBJMIDPNMF="CS1026";AKPDLMELHJO.GLCKKGJNMFO.Clear();AKPDLMELHJO.GLCKKGJNMFO[c.GNBJMIDPNMF]=c;c.Player=true;c.HOIIMEELNCK=false;c.AMPFPDCFKML.BBDPNDGIEFN="player";
  f.FCMJCOGCDFK["WJ1000612bed"]=f.FCMJCOGCDFK["gov"];
  c.AMPFPDCFKML.LDLIJCDHLGO=c.AMPFPDCFKML.BBDPNDGIEFN="WJ1000612bed";
  f.HEJGKKKAHMB=137500;c.AMPFPDCFKML.HEJGKKKAHMB=0;
  Check(c.GMBCDFMHLLL("player")&&c.LFCDPHOEDCB(true),"Live native distinction: player affiliation does not mean personal management");
  Call("AfterGovernorEconomy",f.FCMJCOGCDFK["gov"]);
  Check(d.FHEGCDAKJMK.Count>0,"LIVE REGRESSION: delegated Xuchang must build despite personal automation false");
  Check(f.FCMJCOGCDFK["gov"].ResearchCalls==1,"Delegated Xuchang research path reached");
  Check(f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB==137500-d.FHEGCDAKJMK.Count*600,"Delegated investment charges exact construction cost");
  for(int affiliation=0;affiliation<2;affiliation++)for(int playerGovernor=0;playerGovernor<2;playerGovernor++)for(int playerMayor=0;playerMayor<2;playerMayor++)for(int automation=0;automation<2;automation++){
   Setup();c.Player=affiliation==1;c.HOIIMEELNCK=automation==1;
   f.FCMJCOGCDFK["player"]=f.FCMJCOGCDFK["gov"];
   c.AMPFPDCFKML.LDLIJCDHLGO=playerGovernor==1?"player":"gov";
   c.AMPFPDCFKML.BBDPNDGIEFN=playerMayor==1?"player":"mayor";
   object[] eligibilityArgs={c,null};
   Check((bool)Call("Eligible",eligibilityArgs)==(playerGovernor==0&&playerMayor==0),"Affiliation/governor/mayor/automation eligibility matrix");
  }
  Setup();Add("market");var barracks=Add("barracks",BCOOOJIGDJK.Military);barracks.OKEJELMFEKC=1;barracks.OMOFNKIGJHG[0]=1;
  Check(Build()&&d.FHEGCDAKJMK[0].POOICJGIGFM==barracks,"barracks first");Check(Build()&&d.FHEGCDAKJMK[1].POOICJGIGFM.GNBJMIDPNMF=="market","native barracks limit");
  Check(c.AMPFPDCFKML.HEJGKKKAHMB+f.HEJGKKKAHMB==1070000-1200,"real costs, no money creation");
  Setup();Add("market");var needed=Add("temple",BCOOOJIGDJK.Civil);needed.GIIPKLLADOL=0;c.PBEIPCKOKGL.Add(new(){EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.BuildingNum,KAHEPPKCPJB="temple",IBGKPCKJFOG=1}}});
  Check(Build()&&d.FHEGCDAKJMK[0].POOICJGIGFM==needed,"missing development building before economy");Check(Build()&&d.FHEGCDAKJMK[1].POOICJGIGFM.GNBJMIDPNMF=="market","goal count not overbuilt");
  Setup();Add("market");d.DEDODPGACMI=KDHNDPNBIEG.Agriculture;Check(Build(),"agricultural district permits beneficial commerce when no farm is available");
  Setup();Add("market");d.DEDODPGACMI=KDHNDPNBIEG.Agriculture;
  var farm=Add("farm",BCOOOJIGDJK.Agriculture);farm.GIIPKLLADOL=0;farm.HEMDOBOJALD=400;c.PBEIPCKOKGL.Add(new(){EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.BuildingNum,KAHEPPKCPJB="farm",IBGKPCKJFOG=1}}});Check(Build()&&d.FHEGCDAKJMK[0].POOICJGIGFM==farm,"city farm goal takes priority over a permitted market");
  Setup();var m=Add("market");d.FHEGCDAKJMK.Add(new(){POOICJGIGFM=m});var a=Add("farm",BCOOOJIGDJK.Agriculture);a.GIIPKLLADOL=999999;Check(Build()&&d.FHEGCDAKJMK.Last().POOICJGIGFM==a,"existing commerce permits a higher-value mixed build");
  Setup();Add("market");d.MNDPBCDFIEL=IPLHPBPEJGB.Private;Check(!Build(),"private property untouched");
  Setup();var b=Add("market");b.TechAllowed=false;Check(!Build(),"technology lock preserved");b.TechAllowed=true;b.Prerequisite=false;Check(!Build(),"prerequisite preserved");
  b.Prerequisite=true;b.ABOLIJHDGIF=true;Check(!Build(),"banAI preserved");b.ABOLIJHDGIF=false;b.MLPFGCCJPMJ="base";Check(!Build(),"upgrades not created as free new building");
  b.MLPFGCCJPMJ=null;b.IIHHKPMBCDG="item";b.KJLNBJFGJHO=1;Check(!Build(),"item payment not bypassed");
  Setup();b=Add("book");b.GJHNPFMIBAC=80;
  var playerOwner=FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL;
  try{
   FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="F";
   f.LOJDPCMEOKM=179;Check(!Build()&&f.LOJDPCMEOKM==179&&d.FHEGCDAKJMK.Count==0,"construction cannot overdraw reserved points");
   f.LOJDPCMEOKM=180;Check(Build()&&f.LOJDPCMEOKM==100,"construction can spend down to reserve");
   Check(StrategicSupport.CityJournalRows("city").Length==1&&StrategicSupport.ActivityRows(0).Length==0,"committed construction belongs only in city journal");
  }finally{FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL=playerOwner;}
  Setup();b=Add("building");b.DMOLOMJCFJH=100;b.GJHNPFMIBAC=80;Check(Build()&&f.MILFBNOMBDM==900&&f.LOJDPCMEOKM==920,"points charged once");
  Setup();Add("market");f.HEJGKKKAHMB=10000;c.AMPFPDCFKML.HEJGKKKAHMB=10000;Check(!Build(),"reserves cannot be spent");
  f.HEJGKKKAHMB=104000;((System.Collections.IDictionary)typeof(StrategicSupport).GetField("budgets",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null)).Clear();Check(Build()&&f.HEJGKKKAHMB==103400&&c.AMPFPDCFKML.HEJGKKKAHMB==10000,"exact required treasury transfer");
  Setup();Add("market");d.NoRegister=true;try{Build();throw new Exception("missing failure");}catch(TargetInvocationException){}Check(c.AMPFPDCFKML.HEJGKKKAHMB==70000&&f.HEJGKKKAHMB==1000000,"failed registration refunds");
  Setup();Add("market");d.ThrowAfterRegister=true;try{Build();throw new Exception("missing failure");}catch(TargetInvocationException){}Check(c.AMPFPDCFKML.HEJGKKKAHMB==69400&&d.FHEGCDAKJMK.Count==1,"partial native scene failure never creates free building");
  Setup();Add("market");foreach(var p in d.APOMOHHDBMM)p.Occupied=true;Check(!Build(),"occupied tiles excluded");
  Setup();Add("market");c.Siege=true;Call("AfterRecruitInvestment",c,false);Check(d.FHEGCDAKJMK.Count==0&&f.FCMJCOGCDFK["gov"].ResearchCalls==0,"besieged city not disturbed");
  Setup();Add("market");c.AMPFPDCFKML.LDLIJCDHLGO="player";Call("AfterRecruitInvestment",c,false);Check(d.FHEGCDAKJMK.Count==0,"player personal district excluded");
  Setup();Add("market");c.Player=true;c.HOIIMEELNCK=false;c.AMPFPDCFKML.BBDPNDGIEFN="player";Call("AfterRecruitInvestment",c,false);Check(d.FHEGCDAKJMK.Count==0,"manually managed city excluded");
  Setup();Add("market");Call("AfterRecruitInvestment",c,true);Check(d.FHEGCDAKJMK.Count==0,"private recruitment update excluded");
  ((BepInEx.Configuration.ConfigEntry<int>)typeof(StrategicSupport).GetField("buildsPerCity",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Value=2;
  Call("AfterRecruitInvestment",c,false);Check(d.FHEGCDAKJMK.Count>0&&d.FHEGCDAKJMK.Count<=2,"explicit two-building user limit retained");Check(f.FCMJCOGCDFK["gov"].ResearchCalls==1,"native research reconsidered");
  Call("AfterRecruitInvestment",c,false);Check(f.FCMJCOGCDFK["gov"].ResearchCalls==1,"no repeated research on same tick");
  Setup();Set("researchOwner",f);f.HEJGKKKAHMB=30500;
  var list=new Il2CppSystem.Collections.Generic.List<LDJBMBCGPAO>{new(){Cost=600},new(){Cost=400}};object[] args={f,list,null};
  Check((bool)Call("FilterResearchBudget",args)&&((Il2CppSystem.Collections.Generic.List<LDJBMBCGPAO>)args[1]).Count==1,"research candidates honor reserve");
  f.HEJGKKKAHMB=30000;args=new object[]{f,list,null};Check(!(bool)Call("FilterResearchBudget",args)&&args[2]==null,"empty research list safely stops selection");Set("researchOwner",null);
  // Regression: the reported 137,500 treasury could not fund even a cheap
  // building after the old 100k + 25% + 50,001 city-reserve combination.
  Check(!InvestmentPolicy.CanPurchase(109375,0,600,100000,50001),"Old usable 9375 cannot bridge old local reserve");
  Setup();Add("market");f.HEJGKKKAHMB=137500;c.AMPFPDCFKML.HEJGKKKAHMB=0;
  c.AMPFPDCFKML.PBJLDMLAPFH.Clear();
  Call("AfterGovernorEconomy",f.FCMJCOGCDFK["gov"]);
  Check(d.FHEGCDAKJMK.Count>0,"137500 treasury and empty garrison still fund construction without recruitment callback");
  Check(f.FCMJCOGCDFK["gov"].ResearchCalls==1,"Independent governor visit evaluates research");
  Check(f.HEJGKKKAHMB>=10000&&c.AMPFPDCFKML.HEJGKKKAHMB>=10000,"Keep emergency and operating reserves");
  Check(f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB==137500-d.FHEGCDAKJMK.Count*600,"Construction transfers conserve money and charge actual cost");
  Setup();Add("market");c.Player=true;c.HOIIMEELNCK=true;c.AMPFPDCFKML.BBDPNDGIEFN="player";
  Call("AfterRecruitInvestment",c,false);Check(d.FHEGCDAKJMK.Count==0,"Player mayor remains manual even under delegated governor with automation enabled");
  Setup();Add("market");f.FCMJCOGCDFK["gov"].HJDLBLHKFGL=ALLNEMONIFJ.StopWar;
  Call("AfterPlan",f.FCMJCOGCDFK["gov"]);Check(d.FHEGCDAKJMK.Count>0,"Peace policy does not suppress economic work");
  Setup();Add("market");f.FCMJCOGCDFK["gov"].ThrowResearch=true;
  Call("AfterRecruitInvestment",c,false);Check(d.FHEGCDAKJMK.Count>0,"Research failure does not cancel construction");
  var rng=new Random(234);
  for(int i=0;i<100000;i++){int treasury=rng.Next(int.MaxValue),cash=rng.Next(int.MaxValue),price=rng.Next(1000000),r=rng.Next(1000000),cr=rng.Next(1000000);int transfer=InvestmentPolicy.TransferForPurchase(treasury,cash,price,r,cr);
    if(transfer<0||(long)cash+transfer>int.MaxValue||transfer>Math.Max(0L,(long)treasury-r))throw new Exception("transfer invariant");
    if(InvestmentPolicy.CanPurchase(treasury,cash,price,r,cr)&&(long)cash+transfer-price<cr)throw new Exception("purchase invariant");
  }
  Console.WriteLine($"PASS {tests} investment integration checks + 100000 budget invariants; native-call stubs, not gameplay");
 }
}




public class BLMMJJOKCIG:Native {public string GNBJMIDPNMF;public int CCEPLGKOGKF;}
public partial class GCABJCKPBLL {public Il2CppSystem.Collections.Generic.List<BLMMJJOKCIG> NIJKHODDONC=new(),IEIDLMDKKDB=new(),DMELBKPPPME=new(),EGBIOLGCLOK=new(),NKENLNNLNEN=new(),AFDLNNJIONG=new(),BCKBIDGPHGN=new(),GCFDEFPNJLN=new(),MGIKAKBHDMH=new(),MMAJGHAFJCK=new(),CHBKEKCCGGF=new();}
