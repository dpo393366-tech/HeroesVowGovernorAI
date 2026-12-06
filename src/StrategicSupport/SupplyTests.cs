using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
using System.Collections;
using UnityEngine;
namespace UnityEngine.AI {
 public enum NavMeshPathStatus{PathComplete,PathPartial}
 public struct NavMeshHit{public Vector3 position;}
 public class NavMeshPath{public Vector3[] corners;public NavMeshPathStatus status;}
 public static class NavMesh{
  public static float AreaCost=1;public static float GetAreaCost(int a)=>AreaCost;public static void SetAreaCost(int a,float v){AreaCost=v;}
  public const int AllAreas=-1;public static bool Blocked,LocalMissing;public static float Detour;
  public static bool SamplePosition(Vector3 p,out NavMeshHit hit,float distance,int area){hit=new(){position=p};return !Blocked&&(!LocalMissing||distance>0.75f);}
  public static int Calls105;
  public static bool CalculatePath(Vector3 a,Vector3 b,int mask,NavMeshPath p){Calls105++;p.corners=Detour>0?new[]{a,new Vector3(a.x,0,Detour),new Vector3(b.x,0,Detour),b}:new[]{a,b};p.status=NavMeshPathStatus.PathComplete;return !Blocked;}
 }
}
public static partial class JGPEBEJLCDM{public static DPEPLODJFLG Region;public static System.Func<Vector3,DPEPLODJFLG> RegionAt;public static DPEPLODJFLG OMNPCANJLCK(Vector3 p)=>RegionAt!=null?RegionAt(p):Region;}
public partial class Wo_TransportTeamCtrl:Native{public static float GetMoveSpeed(string faction)=>2;}
public partial class Wo_DeployTeamCtrl{
 public int Food=200,DailyFood=20,Morale=100;public bool ThrowFood,ThrowAfterFood;public int FoodCap=int.MaxValue;
 public int GetFood()=>Food;public int GetOneDayFood()=>DailyFood;public int GetMorale()=>Morale;
 public void AddFood(int n){if(ThrowFood)throw new Exception("food injection fault");Food=(int)Math.Min(FoodCap,(long)Food+n);if(ThrowAfterFood)throw new Exception("food post-credit fault");}
}
public static class SupplyTests
{
 static int tests;static BKEDHFGELMK war;static DPEPLODJFLG city;static Wo_DeployTeamCtrl army;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,args);
 static void Check(bool b,string text){tests++;if(!b)throw new Exception(text);}
 static void Tick(double t)=>Call("SupplyTick",war,t,true);
 static long Reserved()=> (long)Call("ReservedFood",city.GNBJMIDPNMF,null);
 static void Setup(){
  AKPDLMELHJO.GLCKKGJNMFO=new();JCCFMNEPIHL.NHMPIFHGAEK.Clear();FDJBDOAONLG.FNILOFPFKJE.Clear();
  JCCFMNEPIHL.MAFOJGCMMMI.Clear();JCCFMNEPIHL.CCAGIJJGGCE.Clear();
  ((IDictionary)typeof(StrategicSupport).GetField("supplyConvoys",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Clear();
  Wo_TransportTeamCtrl.FailMove=Wo_TransportTeamCtrl.FailDebit=Wo_TransportTeamCtrl.FailRegister=false;Time.unscaledTime=0;JGPEBEJLCDM.RegionAt=null;
  var f=new GCABJCKPBLL{GOFNAOOIJBI="F"};FDJBDOAONLG.FNILOFPFKJE["F"]=f;
  f.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};
  city=new(){GNBJMIDPNMF="C",BKBGONADDJA=new(0)};city.AMPFPDCFKML.FCCCAEMCIEL="F";city.AMPFPDCFKML.CJOMACINGIP=100000;
  city.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CMHBAAEHCPF=1000});AKPDLMELHJO.GLCKKGJNMFO["C"]=city;
  war=new(){HBDCHNBAMFL=new(20)};army=new(){m_id=88,m_belongPower="F",m_warInfo=war};army.m_dicDeployArmy["g"]=new(){new(){CMHBAAEHCPF=1000}};war.CAEGJINKHHG[0].Add(army);JCCFMNEPIHL.NHMPIFHGAEK[army.m_id]=army;JCCFMNEPIHL.CCAGIJJGGCE["C"]=new(){City=city};
  UnityEngine.AI.NavMesh.Blocked=false;UnityEngine.AI.NavMesh.Detour=0;JGPEBEJLCDM.Region=null;
  new StrategicSupport().Load();Call("Ready");
  Wa_Controller.m_warInfo=war;Wa_Controller.m_battleUI=new();Wa_Controller.FoodRefreshes=0;
  Wa_Controller.m_isQuiting=Wa_Controller.m_isBeforeWar=Wa_Controller.m_isByEvent=Wa_Controller.m_isRoundMode=false;
  Wa_Controller.m_mockInfo=null;Wa_Controller.m_battleSpeed=1;Time.timeScale=Time.deltaTime=Time.unscaledDeltaTime=1;
  OOAOLFDEOIM.BCGKLGIAKBM=false;OOAOLFDEOIM.PLMOHPCFMNI=1;
 }
 public static int Cargo()=>JCCFMNEPIHL.MAFOJGCMMMI.Values.Where(c=>c&&!c.Recycled).Sum(c=>c.m_food);
 public static void Travel(BKEDHFGELMK battle,int seconds){for(int i=0;i<seconds;i++){Time.unscaledTime++;Call("AdvanceSupplyConvoys",battle,1f);}}
 static Wo_TransportTeamCtrl First()=>JCCFMNEPIHL.MAFOJGCMMMI.Values.First();
 static void Allied176(){
  void Prepare(){
   Setup();Call("ResetSupply");FDJBDOAONLG.PLOCBFJAEHB+=100;
   var f=FDJBDOAONLG.FNILOFPFKJE["F"];f.FCMJCOGCDFK["gov"]=new(){FCCCAEMCIEL="F"};
   city.AMPFPDCFKML.LDLIJCDHLGO="gov";city.AMPFPDCFKML.CJOMACINGIP=1000000;
   FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL="F";
   var ally=new GCABJCKPBLL{GOFNAOOIJBI="ally"};FDJBDOAONLG.FNILOFPFKJE["ally"]=ally;
   f.LJLGEILIFKP["ally"]=new(){PAEABACMIMN=EENMIPKGEJO.Ally};
   ally.LJLGEILIFKP["F"]=new(){PAEABACMIMN=EENMIPKGEJO.Ally};ally.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};
   army.m_belongPower=war.MALCGFIEDGL[0]="ally";
  }
  Prepare();Tick(0);int amount=Cargo();Check(amount>0&&city.AMPFPDCFKML.CJOMACINGIP==1000000-amount,"allied physical debit");
  Tick(5);Check(Cargo()==amount,"no duplicate");Travel(war,20);Check(army.Food==200+amount,"allied physical credit");
  Prepare();Tick(0);FDJBDOAONLG.FNILOFPFKJE["ally"].LJLGEILIFKP.Remove("F");Travel(war,20);Check(army.Food==200,"broken alliance");
  Prepare();FDJBDOAONLG.FNILOFPFKJE["ally"].LJLGEILIFKP.Remove("F");Tick(0);Check(Cargo()==0,"unilateral");
  Prepare();JCCFMNEPIHL.NHMPIFHGAEK[789]=new(){m_id=789,m_belongPower="F",m_targetCity="attack"};Tick(0);Check(Cargo()==0,"domestic attack first");
  Prepare();JCCFMNEPIHL.NHMPIFHGAEK[789]=new(){m_id=789,m_belongPower="enemy",m_targetCity="C"};Tick(0);Check(Cargo()==0,"domestic defense first");
  Prepare();UnityEngine.AI.NavMesh.Blocked=true;Tick(0);Check(Cargo()==0,"no route");UnityEngine.AI.NavMesh.Blocked=false;
  Prepare();war.MALCGFIEDGL=new[]{"enemy","ally"};war.CAEGJINKHHG[0].Clear();war.CAEGJINKHHG[1].Add(army);
  var fort=new DPEPLODJFLG{GNBJMIDPNMF="fort",BKBGONADDJA=war.HBDCHNBAMFL,Siege=true};fort.AMPFPDCFKML.FCCCAEMCIEL="ally";fort.AMPFPDCFKML.CJOMACINGIP=0;
  AKPDLMELHJO.GLCKKGJNMFO["fort"]=fort;war.OMPCBHNDCGN=fort;war.DEDODPGACMI=1;Tick(0);int siegeCargo=Cargo();
  Check(siegeCargo>0,"allied siege departure");Call("ForgetSupplyConvoy",First());Call("RestoreSupplyConvoy",First());Tick(5);Check(Cargo()==siegeCargo,"siege save restore no duplicate");
  Travel(war,20);Check(fort.AMPFPDCFKML.CJOMACINGIP==siegeCargo&&army.Food==200&&Cargo()==0,"siege credit once to actual city");
  Console.WriteLine("PASS allied siege and saved cargo");
  Console.WriteLine("PASS allied food dispatch, arrival, duplicate, revocation, unilateral, attack, defense, route");
 }
 public static void Run(){
  Allied176();
  Setup();Tick(0);int cargo=Cargo();Check(cargo>0,"low supply dispatches actual registered cargo");
  Check(city.AMPFPDCFKML.CJOMACINGIP==100000-cargo&&army.Food==200&&Reserved()==0,"departure debits once, cargo not also reserved");
  Tick(5);Check(Cargo()==cargo,"sufficient moving cargo prevents duplicate shipment");Tick(100);Check(army.Food==200,"elapsed ETA cannot grant food without physical travel");
  Travel(war,9);Check(army.Food==200,"arrival not credited before final path distance");Travel(war,1);Check(army.Food==200+cargo&&Cargo()==0,"physical arrival transfers full cargo exactly");Travel(war,20);Check(army.Food==200+cargo,"repeated updates cannot repeat credit");Check(Wa_Controller.FoodRefreshes==1,"food UI refreshed once after actual delivery");
  Setup();Tick(0);cargo=Cargo();city.AMPFPDCFKML.FCCCAEMCIEL="enemy";Travel(war,10);Check(army.Food==200+cargo,"food already dispatched is not removed by source capture");
  Setup();Tick(0);cargo=Cargo();city.AMPFPDCFKML.CJOMACINGIP=30001;Travel(war,10);Check(army.Food==200+cargo&&city.AMPFPDCFKML.CJOMACINGIP==30001,"arrival never debits home stock a second time");
  Setup();city.PPDFGFECLKN.Add(new(){AMPFPDCFKML=new(){FCCCAEMCIEL="enemy"}});city.AMPFPDCFKML.CJOMACINGIP=60000;Tick(0);Check(Cargo()==0,"frontier reserve protected");
  Setup();Tick(0);army.m_id++;Travel(war,30);Check(army.Food==200&&Cargo()>0,"recycled target identity never receives cargo");
  Setup();Tick(0);var held=First();war.CAEGJINKHHG[0].Clear();Call("FinishSupplyConvoy",held);Check(army.Food==200&&held.m_food>0&&held.m_belongGroup==""&&held.m_listMovePos.Count>0,"withdrawn army cargo returns physically rather than disappearing");
  Setup();Tick(0);cargo=Cargo();Call("ForgetBattle",war);Check(Cargo()==cargo&&army.Food==200,"watcher cleanup does not erase saved physical cargo");
  Setup();Tick(0);Call("ResetBattleState");Travel(war,10);Check(army.Food>200&&Cargo()==0,"transient tracking reset cannot strand a live physical convoy");
  Setup();UnityEngine.AI.NavMesh.Blocked=true;Tick(0);Check(Cargo()==0&&city.AMPFPDCFKML.CJOMACINGIP==100000,"invalid route cannot debit source");
  Setup();JGPEBEJLCDM.Region=new(){GNBJMIDPNMF="hostile",AMPFPDCFKML=new(){FCCCAEMCIEL="third-party"}};Tick(0);Check(Cargo()==0,"hostile transit rejected");
  Setup();Tick(0);cargo=Cargo();army.Food=5000;Travel(war,10);Check(army.Food==5000+cargo,"departed food remains real cargo even after separate resupply");
  Setup();JCCFMNEPIHL.NHMPIFHGAEK[1]=new(){m_belongPower="enemy",m_targetCity="C"};Tick(0);Check(Cargo()==0,"invaded source retains food");
  Setup();Tick(0);cargo=Cargo();held=First();army.ThrowFood=true;Travel(war,10);Check(army.Food==200&&held.m_food==cargo&&held.m_belongGroup=="","failed credit returns undelivered cargo without inventing refunds");
  Setup();Tick(0);cargo=Cargo();army.ThrowAfterFood=true;Travel(war,10);Check(army.Food+city.AMPFPDCFKML.CJOMACINGIP+Cargo()==100200&&army.Food==200+cargo,"post-credit exception cannot duplicate food");
  Setup();Tick(0);cargo=Cargo();held=First();army.FoodCap=700;Travel(war,10);Check(army.Food==700&&held.m_food==cargo-500&&army.Food+city.AMPFPDCFKML.CJOMACINGIP+Cargo()==100200,"native cap leaves residual cargo for actual return");
  Setup();Tick(0);Call("SupplyTick",war,10000d,false);Check(army.Food==200,"clock transition cannot teleport delivery");
  Setup();army.Food=100000;Tick(0);Check(Cargo()==0,"well supplied army not topped up");
  Setup();Tick(0);army.m_dicDeployArmy.Clear();Travel(war,25);Check(army.Food==200,"destroyed army cannot receive food");
  Setup();Tick(0);held=First();for(int i=0;i<100;i++){Time.timeScale=0;Call("DirectBattleTick");}Check(army.Food==200&&held.Position.x==0,"paused direct battle never moves cargo");
  Setup();((BepInEx.Configuration.ConfigEntry<bool>)typeof(StrategicSupport).GetField("battleSupport",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Value=false;
  for(int i=0;i<26;i++)Call("DirectBattleTick");Check(army.Food>200,"supply works independently of troop reinforcement");
  Setup();Tick(0);held=First();((BepInEx.Configuration.ConfigEntry<bool>)typeof(StrategicSupport).GetField("autoSupply",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Value=false;Call("BeforeSupplyConvoyUpdate",held,null);Check(held.m_belongGroup==""&&held.m_food>0&&army.Food==200,"disabled supply returns physical cargo");
  Setup();city.AMPFPDCFKML.CJOMACINGIP=31000;Tick(0);var war2=new BKEDHFGELMK{DJCAONNAOAG="second",HBDCHNBAMFL=new(20)};
  var army2=new Wo_DeployTeamCtrl{m_id=99,m_belongPower="F",m_warInfo=war2};army2.m_dicDeployArmy["g"]=new(){new(){CMHBAAEHCPF=1000}};war2.CAEGJINKHHG[0].Add(army2);JCCFMNEPIHL.NHMPIFHGAEK[99]=army2;
  Call("SupplyTick",war2,0d,true);Check(Cargo()==1000&&city.AMPFPDCFKML.CJOMACINGIP==30000,"two battles cannot spend the same remaining city stock");
  var o=new SupplyObservation{Soldiers=1000,Food=1000,Burn=10,Morale=50,MoraleLoss=5};
  Check(SupplyPolicy.Amount(o,20,120,30,5000)>0,"observed morale decline requests earlier");
  o.Loss=100;Check(SupplyPolicy.Amount(o,20,120,30,5000)==0,"destroyed before arrival not promised rescue");
  o.Loss=0;Check(SupplyPolicy.Amount(o,double.NaN,120,30,5000)==0,"invalid ETA rejected");
  var r=new Random(53);
  for(int i=0;i<20000;i++){
   int stock=r.Next(int.MaxValue),reserve=r.Next(int.MaxValue),reservedStock=r.Next(int.MaxValue);int spare=SupplyPolicy.Available(stock,reserve,reservedStock);
   Check(spare>=0&&(long)spare<=Math.Max(0L,(long)stock-reserve-reservedStock),"bounded available food");
   o=new(){Soldiers=r.Next(1,1000000),Food=r.Next(10000000),Burn=r.NextDouble()*100000,Loss=r.NextDouble()*1000,Morale=r.Next(101),MoraleLoss=r.NextDouble()*2};
   int n=SupplyPolicy.Amount(o,r.NextDouble()*1000,120,30,spare);Check(n>=0&&n<=spare,"reservation within stock");
  }
  Console.WriteLine($"PASS {tests} supply policy, resource conservation and lifecycle assertions (mocked native path/clock; not gameplay)");
 }
}
