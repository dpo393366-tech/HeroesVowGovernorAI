using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
namespace BepInEx {public class BepInPlugin:Attribute{public BepInPlugin(string a,string b,string c){}}}
namespace BepInEx {public static class Paths{public static string BepInExRootPath=>System.IO.Path.GetTempPath();}}
namespace BepInEx.Logging {public class ManualLogSource{public void LogInfo(object o){}public void LogWarning(object o){}}}
namespace BepInEx.Configuration {
 public class ConfigEntry<T>{public T Value;public ConfigEntry(T v){Value=v;}}
 public class AcceptableValueRange<T>{public AcceptableValueRange(T a,T b){}}
 public class ConfigDescription {public ConfigDescription(string s,object o){}}
 public class ConfigFile{public ConfigEntry<T> Bind<T>(string s,string n,T d,object x)=>new(d);}
}
namespace BepInEx.Unity.IL2CPP{public class BasePlugin{public BepInEx.Logging.ManualLogSource Log=new();public BepInEx.Configuration.ConfigFile Config=new();public T AddComponent<T>() where T:class=>null;public virtual void Load(){}}}
namespace HarmonyLib{
 public class HarmonyMethod{public HarmonyMethod(Type t,string s){}}
 public class Harmony{public Harmony(string s){}public void UnpatchSelf(){}public void Patch(object o,HarmonyMethod prefix=null,HarmonyMethod postfix=null,HarmonyMethod finalizer=null){}}
 public static class AccessTools{public static object Method(Type t,string s,params Type[] args)=>null;}
}
namespace UnityEngine{
 public class MonoBehaviour{public MonoBehaviour(IntPtr p){}}
 public struct Vector3{public float x,y,z;public Vector3(float a,float b=0,float c=0){x=a;y=b;z=c;} public static Vector3 Lerp(Vector3 a,Vector3 b,float t)=>new(a.x+(b.x-a.x)*t,a.y+(b.y-a.y)*t,a.z+(b.z-a.z)*t);public float sqrMagnitude=>x*x+y*y+z*z;public static Vector3 operator -(Vector3 a,Vector3 b)=>new(a.x-b.x,a.y-b.y,a.z-b.z);public static float Distance(Vector3 a,Vector3 b)=>(float)Math.Sqrt((a-b).sqrMagnitude);}
 public class GameObject{public bool activeSelf;public bool activeInHierarchy=>activeSelf&&WorldVisible;public static bool WorldVisible;public void SetActive(bool b){activeSelf=b;}}
}
public class Native {static int serial;public IntPtr Pointer=(IntPtr)(++serial);}
public class NativeDict<K,V>:Dictionary<K,V>{static int n;public IntPtr Pointer=(IntPtr)(++n);}
public enum ALLNEMONIFJ{Auto,StopWar,AttackPower}
public enum EENMIPKGEJO{StopWar,ArmyPass,War,Ally}
public enum LGEJGPLIEHN{None,Supplement,Train,Deploy,Transport}
public partial class MKDMPIHLAFE:Native{public string FCCCAEMCIEL,HNKGEINDHNC;public ALLNEMONIFJ HJDLBLHKFGL;}
public enum CGDBHKICJEJ{None=100,Diplomacy=101,StartDiplomacy=102,EndDiplomacy=103,Scheme=111,StartScheme=112,EndScheme=113,CityMove=104,War=105,Follow=106,Technology=107,Recruit=108,StartRecruit=109,EndRecruit=110,PrivateMilitary=114}
public enum DOAHFMMBMJC{None,Manage,Military,Security,Patrol,Explore,WallEast,WallSouth,WallWest,WallNorth}
public partial class JHMOMCAOPBG{public List<DAMJCPDFIMD> IAFEGBIAMID=new();public MPIIMPCPOKJ ECILMAJEDLI;public CGDBHKICJEJ DEDODPGACMI=CGDBHKICJEJ.None;}
public class BLAHLLOLPBJ{public DOAHFMMBMJC DEDODPGACMI;}
public partial class HeroRow{public string FCCCAEMCIEL="F",GDOGLAMADHM;}
public partial class COAEICEFHJA:Native{
 public bool NDCPPOJGCEL;public JHMOMCAOPBG IPKIALENLGH=new();public BLAHLLOLPBJ HGJDKKPPEKO=new();
 public string GNBJMIDPNMF;public int DEDODPGACMI,CommandSlots=1;public int IMIEPOFHOMI(bool official)=>CommandSlots;public bool NJGELJHBCOF,NativeEligible=true;public HeroRow AMPFPDCFKML=new();
 public double[] Ability=Enumerable.Repeat(50d,14).ToArray();
 public int ICJGKAFMGGF(bool b)=>(int)Ability[0];public int GDFDCMJLFKA(bool b)=>(int)Ability[1];
 public int HPCMNOCDPJN(bool b,bool c)=>(int)Ability[2];public int IFLLGHIKLCI(bool b,bool c)=>(int)Ability[3];
 public int LENBPJEACGJ(bool b,bool c)=>(int)Ability[4];public int CCJJEAPCIJC(bool b)=>(int)Ability[5];
 public int FDIHFMIKMHB(bool b)=>(int)Ability[6];public int MPMDPIDHDFA(bool b)=>(int)Ability[7];
 public int OELHLPGOJDB()=>(int)Ability[8];public int EIPKAPIIAPA()=>(int)Ability[9];
 public int HHGJLBJJKJD()=>(int)Ability[10];public int FEELPLMDOPP()=>(int)Ability[11];
 public int DPBOMEKBFCD()=>(int)Ability[12];public int GIPOLOGDFCP()=>(int)Ability[13];
}
public class JMNPJDHBFGC{public EENMIPKGEJO PAEABACMIMN;}
public partial class GCABJCKPBLL:Native{public string GOFNAOOIJBI;public int HEJGKKKAHMB;public Dictionary<string,MKDMPIHLAFE> FCMJCOGCDFK=new();public Dictionary<string,JMNPJDHBFGC>LJLGEILIFKP=new();}
public class EPAHEEGHJAB{public float PPNJGJJFLMI=500;public Dictionary<string,float> MPMJKOMIHGM=new();public string FCCCAEMCIEL,LDLIJCDHLGO,BBDPNDGIEFN;public int HEJGKKKAHMB,DNNLCFGBLNI=10000,CJOMACINGIP=10000000;public Il2CppSystem.Collections.Generic.List<KABCPBBBEHB>PBJLDMLAPFH=new();}
public partial class KABCPBBBEHB:Native{public string FCCCAEMCIEL,DGPFCIEJEGE;public string OBCCEJPMFHE="";public int GNBJMIDPNMF;public PKFFMIMDFAH NPJKMAFKCFK;public int CombatValue;public int KCDPGJMNHBD()=>CombatValue>0?CombatValue:CMHBAAEHCPF;public bool NDCPPOJGCEL=true,DHBNHNDIDNB=true;public int CMHBAAEHCPF=1000;public LGEJGPLIEHN HBNILBFAPJA;}
public static partial class LAOCCPECILG{public static int[] BKOMOEHLFKJ={1000,2000,3000,4000},HAOIPKJFMML={100000,200000,300000,400000};public static int ELJOEEEBFDI=2000;}
public static class FDJBDOAONLG{public static DPEPLODJFLG LFKFFHMDMCI;public static double PLOCBFJAEHB;public static COAEICEFHJA MLPIBOOODNN=new();public static string NAOOFCELAOB="player";public static Dictionary<string,GCABJCKPBLL>FNILOFPFKJE=new();public static List<string> BJKBMIBJOOD=new(),MFIFIONMACH=new();}
public static class AKPDLMELHJO{public static Dictionary<int,Ci_BuildingCtrl> OMIILBPGIPB=new();public static NativeDict<string,DPEPLODJFLG> GLCKKGJNMFO=new();}
public static partial class JCCFMNEPIHL{public static Dictionary<int,Wo_DeployTeamCtrl>NHMPIFHGAEK=new();}
public partial class DPEPLODJFLG:Native{public int HomeOfficerCount=5;public List<COAEICEFHJA> Roster;public List<COAEICEFHJA> KMPECJMDLEB=>Roster??Enumerable.Range(0,HomeOfficerCount).Select(i=>new COAEICEFHJA{GNBJMIDPNMF=i==0?"officer":"officer"+i,AMPFPDCFKML=new HeroRow{GDOGLAMADHM=GNBJMIDPNMF,FCCCAEMCIEL=AMPFPDCFKML.FCCCAEMCIEL}}).ToList();
 public string GNBJMIDPNMF;public EPAHEEGHJAB AMPFPDCFKML=new();public bool HOIIMEELNCK=true,Player;public UnityEngine.Vector3 BKBGONADDJA;
 public List<DPEPLODJFLG>PPDFGFECLKN=new();public int Power=100,Calls;public bool Invalid,PathBlocked,ThrowGeneration,WrongGeneratedFaction,OwnershipChangesDuringGeneration;
 public bool GMBCDFMHLLL(string id)=>Player||AMPFPDCFKML.FCCCAEMCIEL==id||AMPFPDCFKML.LDLIJCDHLGO==id||AMPFPDCFKML.BBDPNDGIEFN==id;public int Capacity=10;public int PADAAGAGELK()=>Capacity;public int DPEMKCJJGIM(bool p)=>1000;
 public int KCDPGJMNHBD(int a,bool b,float c,out int count){count=1;return Power;}
 public Wo_DeployTeamCtrl Last;public Action Generated;public Func<DPEPLODJFLG,int,int,Il2CppSystem.Collections.Generic.List<COAEICEFHJA>,Wo_DeployTeamCtrl> AssemblyModel;
 public Wo_DeployTeamCtrl OAFNPOJFFJI(int leave,int power,int food,bool force,bool response){
  if(ThrowGeneration)throw new InvalidOperationException("injected native fault");
  var eligible=new Il2CppSystem.Collections.Generic.List<COAEICEFHJA>();foreach(var h in KMPECJMDLEB)if(h.NativeEligible)eligible.Add(h);
  object[] filter={this,eligible};typeof(StrategicSupport).GetMethod("FilterBalanceOfficer",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,filter);
  eligible=(Il2CppSystem.Collections.Generic.List<COAEICEFHJA>)filter[1];if(eligible.Count==0)return null;
  if(AssemblyModel!=null)return Last=AssemblyModel(this,leave,power,eligible);
  Calls++;var t=new Wo_DeployTeamCtrl{m_belongPower=AMPFPDCFKML.FCCCAEMCIEL,m_assembleCity=GNBJMIDPNMF,Blocked=PathBlocked,Position=BKBGONADDJA};t.m_id=(int)t.Pointer;JCCFMNEPIHL.NHMPIFHGAEK[t.m_id]=t;
  t.m_listHero.Add(Invalid?new COAEICEFHJA{GNBJMIDPNMF="retainer",AMPFPDCFKML=new HeroRow{GDOGLAMADHM=GNBJMIDPNMF,FCCCAEMCIEL=AMPFPDCFKML.FCCCAEMCIEL}}:eligible[0]);
  t.m_dicDeployArmy[t.m_listHero[0].GNBJMIDPNMF]=AMPFPDCFKML.PBJLDMLAPFH.Where(a=>a.CMHBAAEHCPF>=100&&a.CMHBAAEHCPF>LAOCCPECILG.ELJOEEEBFDI*.4).Take(AMPFPDCFKML.PBJLDMLAPFH.Count-leave).ToList();Last=t;
  Generated?.Invoke();
  if(WrongGeneratedFaction)t.m_belongPower="other";
  if(OwnershipChangesDuringGeneration)AMPFPDCFKML.FCCCAEMCIEL="other";
  return t;
 }
}
public partial class Wo_DeployTeamCtrl:Native{
 public static implicit operator bool(Wo_DeployTeamCtrl t)=>t!=null;
 public bool m_responseToPlayer;public bool m_isPrivate,m_isEnterCity,Dismissed,Blocked;public int m_id;public string m_targetCity,m_belongPower,m_assembleCity;
 public UnityEngine.GameObject gameObject=new();public List<COAEICEFHJA>m_listHero=new();public Dictionary<string,List<KABCPBBBEHB>>m_dicDeployArmy=new();
 public int Combat=10000;public int GetCombatVal()=>Combat;public bool IncludePlayer()=>false;
 public int GetSoldierNum(bool b)=>m_dicDeployArmy.Values.SelectMany(x=>x).Sum(x=>x.CMHBAAEHCPF);
 public bool IsPassEnemyCity(UnityEngine.Vector3 v)=>Blocked;public bool ReturnUnitsOnDismiss;
 public Action<bool,bool> DismissProbe;
 public void Dismiss(bool a,bool b){DismissProbe?.Invoke(a,b);Dismissed=true;if(ReturnUnitsOnDismiss&&AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(m_assembleCity,out var city))foreach(var list in m_dicDeployArmy.Values)foreach(var unit in list)city.AMPFPDCFKML.PBJLDMLAPFH.Add(unit);JCCFMNEPIHL.NHMPIFHGAEK.Remove(m_id);}
}
public class IntegrationTests{
 static int tests;
 static void Check(bool b,string s){tests++;if(!b)throw new Exception(s);}
 static object Invoke(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
 static DPEPLODJFLG source,target;static GCABJCKPBLL faction;static MKDMPIHLAFE governor;
 static void Setup(){
  AKPDLMELHJO.GLCKKGJNMFO=new();JCCFMNEPIHL.NHMPIFHGAEK.Clear();FDJBDOAONLG.FNILOFPFKJE.Clear();FDJBDOAONLG.BJKBMIBJOOD.Clear();FDJBDOAONLG.MFIFIONMACH.Clear();
  faction=new(){GOFNAOOIJBI="F",HEJGKKKAHMB=1000000};governor=new(){FCCCAEMCIEL="F"};
 }
 public static void Main(){
  new StrategicSupport().Load();
  Prepare();Invoke("BeforeRecruit",source,true);Check(source.AMPFPDCFKML.HEJGKKKAHMB==0,"private recruitment excluded");
  Invoke("BeforeRecruit",source,false);Check(source.AMPFPDCFKML.HEJGKKKAHMB==3000&&faction.HEJGKKKAHMB==997000,"balanced native public funding");
  Prepare();source.Player=true;source.HOIIMEELNCK=false;source.AMPFPDCFKML.BBDPNDGIEFN="player";Invoke("BeforeRecruit",source,false);Check(source.AMPFPDCFKML.HEJGKKKAHMB==0,"manual player city excluded");
  Prepare();source.Player=true;source.HOIIMEELNCK=false;Invoke("BeforeRecruit",source,false);Check(source.AMPFPDCFKML.HEJGKKKAHMB==3000,"delegated player-faction city receives recruitment funding");
  Prepare();source.Player=true;source.HOIIMEELNCK=false;Invoke("AfterPlan",governor);Check(source.Calls==1,"delegated player-faction city can send guarded border support");
  Prepare();source.AMPFPDCFKML.LDLIJCDHLGO="player";Invoke("BeforeRecruit",source,false);Check(source.AMPFPDCFKML.HEJGKKKAHMB==0,"personal district excluded");
  Prepare();Invoke("BeforeStaff",source);Check(source.AMPFPDCFKML.HEJGKKKAHMB==0,"manual staffing UI not funded");
  Prepare();Invoke("AfterPlan",governor);Check(source.Calls==1&&source.Last.m_targetCity=="target"&&source.Last.gameObject.activeSelf,"cross-district support queued");
  Invoke("AfterPlan",governor);Check(source.Calls==1,"repeat plan throttled");
  Prepare();source.Player=true;source.HOIIMEELNCK=false;source.AMPFPDCFKML.BBDPNDGIEFN="player";Invoke("AfterPlan",governor);Check(source.Calls==0,"direct city cannot send AI help");
  Prepare();source.Invalid=true;FDJBDOAONLG.MFIFIONMACH.Add("retainer");Invoke("AfterPlan",governor);Check(source.Last.Dismissed&&!source.Last.gameObject.activeSelf,"retainer reservation rejected");
  Prepare();source.PathBlocked=true;Invoke("AfterPlan",governor);Check(!source.Last.Dismissed,"obsolete native direct-line veto does not reject validated road");
  Prepare();source.Generated=()=>UnityEngine.AI.NavMesh.Blocked=true;Invoke("AfterPlan",governor);Check(source.Last.Dismissed,"physical route blocked during assembly rejects departure");UnityEngine.AI.NavMesh.Blocked=false;
  Prepare();source.AMPFPDCFKML.PBJLDMLAPFH[0].HBNILBFAPJA=LGEJGPLIEHN.Deploy;Invoke("AfterPlan",governor);Check(source.Calls==1&&!source.Last.m_dicDeployArmy.Values.SelectMany(x=>x).Contains(source.AMPFPDCFKML.PBJLDMLAPFH[0]),"busy unit excluded while idle units support");
  Prepare();JCCFMNEPIHL.NHMPIFHGAEK[2]=new(){m_belongPower="F",m_targetCity="target",Combat=20000};Invoke("AfterPlan",governor);Check(source.Calls==0,"incoming help prevents oversupply");
  Prepare();faction.LJLGEILIFKP["enemy"].PAEABACMIMN=EENMIPKGEJO.Ally;Invoke("AfterPlan",governor);Check(source.Calls==0,"allied visitors not threats");
  Prepare();source.AMPFPDCFKML.CJOMACINGIP=0;Invoke("AfterPlan",governor);Check(source.Calls==0,"no food no departure");
  Console.WriteLine($"PASS {tests} prior integration scenarios using native-call stubs; not gameplay");
  BattleIntegrationTests.Run(); CityIntegrationTests.Run();
 }
 static void Prepare(){
  AKPDLMELHJO.GLCKKGJNMFO=new();JCCFMNEPIHL.NHMPIFHGAEK.Clear();FDJBDOAONLG.FNILOFPFKJE.Clear();FDJBDOAONLG.BJKBMIBJOOD.Clear();FDJBDOAONLG.MFIFIONMACH.Clear();
  faction=new(){GOFNAOOIJBI="F",HEJGKKKAHMB=1000000};governor=new(){FCCCAEMCIEL="F"};
  faction.FCMJCOGCDFK["gov"]=governor;faction.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};FDJBDOAONLG.FNILOFPFKJE["F"]=faction;
  source=new(){GNBJMIDPNMF="source"};target=new(){GNBJMIDPNMF="target"};
  source.AMPFPDCFKML.FCCCAEMCIEL=target.AMPFPDCFKML.FCCCAEMCIEL="F";
  source.AMPFPDCFKML.LDLIJCDHLGO="gov";target.AMPFPDCFKML.LDLIJCDHLGO="otherGov";
  for(int i=0;i<10;i++)source.AMPFPDCFKML.PBJLDMLAPFH.Add(new());
  target.PPDFGFECLKN.Add(source);source.PPDFGFECLKN.Add(target);
  AKPDLMELHJO.GLCKKGJNMFO["source"]=source;AKPDLMELHJO.GLCKKGJNMFO["target"]=target;
  JCCFMNEPIHL.NHMPIFHGAEK[1]=new(){m_targetCity="target",m_belongPower="enemy",Position=new UnityEngine.Vector3(100),m_deployState=BCLMBKEEEMG.Expedition};JCCFMNEPIHL.NHMPIFHGAEK[1].m_listMovePos.Add(target.BKBGONADDJA);
 }
}









public class LGGLELPMAIG:Native {public string GNBJMIDPNMF;}
public partial class Wo_DeployTeamCtrl {public Wo_DeployTeamCtrl m_responseTeam,m_responseTeamAI;public bool m_isInstantTeam;public LGGLELPMAIG m_bma;public void ClearTarget(bool b){m_attackTarget=null;m_mergeTarget=null;if(!b)m_targetCity="";m_isEnterCity=false;m_targetVillage=null;m_targetPass=null;m_targetWarInfo=null;}public void SetAttackTarget(Wo_DeployTeamCtrl t,bool b){ClearTarget(b);m_attackTarget=t;m_deployState=BCLMBKEEEMG.Expedition;}}

public static class SettingCtrl {public static bool m_isZhengShi;}
