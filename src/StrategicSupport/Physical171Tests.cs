using System;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;using UnityEngine;
public static class Physical171Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int n;
 static object Call(string name,params object[] a)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,a);
 static IDictionary Map(string n)=>(IDictionary)typeof(StrategicSupport).GetField(n,F).GetValue(null);
 static T Data<T>(string n)=>(T)typeof(SupplyTests).GetField(n,F).GetValue(null);
 static void Check(bool b,string s){n++;if(!b)throw new Exception("Physical171: "+s);}
 static void Setup()=>typeof(SupplyTests).GetMethod("Setup",F).Invoke(null,null);
 static Wo_TransportTeamCtrl Ship(){Call("SupplyTick",Data<BKEDHFGELMK>("war"),0d,true);return JCCFMNEPIHL.MAFOJGCMMMI.Values.Single();}
 static void Set(string name,bool value)=>((BepInEx.Configuration.ConfigEntry<bool>)typeof(StrategicSupport).GetField(name,F).GetValue(null)).Value=value;
 public static void Run(){
  for(int fault=0;fault<3;fault++){Setup();Wo_TransportTeamCtrl.FailMove=fault==0;Wo_TransportTeamCtrl.FailDebit=fault==1;Wo_TransportTeamCtrl.FailRegister=fault==2;Call("SupplyTick",Data<BKEDHFGELMK>("war"),0d,true);Check(SupplyTests.Cargo()==0&&Data<DPEPLODJFLG>("city").AMPFPDCFKML.CJOMACINGIP==100000,"departure failure rolls back food and native registry "+fault);}
  Setup();var a=Data<Wo_DeployTeamCtrl>("army");var w=Data<BKEDHFGELMK>("war");a.m_listHero.Add(new(){GNBJMIDPNMF="hero:한글/한자"});w.DJCAONNAOAG="전투:자동/戰";var c=Ship();int cargo=c.m_food;
  SupplyTests.Travel(w,4);Check(c.Position.x==8&&a.Food==200,"travel consumes actual distance before delivery");
  // Emulate the fields serialized by native Write/ReadFromBinary, then rebuild
  // registry and all mod tracking. This is a save-boundary double, not a game save.
  var restored=new Wo_TransportTeamCtrl{m_id=c.m_id,m_belongPower=c.m_belongPower,m_fromCity=c.m_fromCity,m_toCity=c.m_toCity,m_belongGroup=c.m_belongGroup,m_food=c.m_food,Position=c.Position};foreach(var p in c.m_listMovePos)restored.m_listMovePos.Add(p);foreach(var p in c.EFKKOGLBEDJ)restored.EFKKOGLBEDJ.Add(p);restored.NBJKIDFNAGC=c.NBJKIDFNAGC;restored.gameObject.SetActive(true);
  JCCFMNEPIHL.MAFOJGCMMMI[c.m_id]=restored;Map("supplyConvoys").Clear();Call("ResetSupply");Call("RestoreSupplyConvoy",restored);Call("SupplyTick",w,0d,true);Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==1,"native saved cargo suppresses duplicate request after reload");
  SupplyTests.Travel(w,5);Check(a.Food==200,"restored convoy still travels remaining route");SupplyTests.Travel(w,1);Check(a.Food==200+cargo&&JCCFMNEPIHL.MAFOJGCMMMI.Count==0,"reload restores exact target and single delivery");
  Setup();a=Data<Wo_DeployTeamCtrl>("army");w=Data<BKEDHFGELMK>("war");c=Ship();var stale=Call("ReadSupplyConvoy",c);JCCFMNEPIHL.MAFOJGCMMMI[c.m_id]=new(){m_id=c.m_id,m_food=99};Check(Call("SupplyRecipient",stale)==null,"same convoy ID reused at different pointer is rejected");Call("FinishSupplyConvoy",c);Check(a.Food==200,"stale convoy cannot transfer cargo");
  Setup();a=Data<Wo_DeployTeamCtrl>("army");c=Ship();Call("RedirectSupplyConvoy",c);Check(c.m_food>0&&c.m_belongGroup==""&&(bool)Call("FinishSupplyConvoy",c),"native manual redirect relinquishes mod control without losing food");
  Setup();c=Ship();Set("enabled",false);Call("BeforeSupplyConvoyUpdate",c);Check(c.m_food>0&&c.m_belongGroup=="","disabled module returns physical cargo instead of dropping it");
  Setup();w=Data<BKEDHFGELMK>("war");c=Ship();a=Data<Wo_DeployTeamCtrl>("army");a.m_warInfo=null;UnityEngine.AI.NavMesh.Blocked=true;Call("BeforeSupplyConvoyUpdate",c);Check(c.m_food>0&&c.m_listMovePos.Count==0&&c.m_belongGroup.StartsWith("HVSUP1:"),"no safe return retains stranded cargo");
  UnityEngine.AI.NavMesh.Blocked=false;Time.unscaledTime=11;Call("BeforeSupplyConvoyUpdate",c);Check(c.m_food>0&&c.m_belongGroup==""&&c.m_listMovePos.Count>0,"return retries after route becomes available");
  Setup();c=Ship();w=Data<BKEDHFGELMK>("war");a=Data<Wo_DeployTeamCtrl>("army");c.m_listMovePos.Clear();Time.timeScale=0;Call("BeforeSupplyConvoyUpdate",c);Check(c.Position.x==0&&a.Food==200,"pause cannot trigger completion or replan");Time.timeScale=1;Call("BeforeSupplyConvoyUpdate",c);Check(c.m_listMovePos.Count>0&&a.Food==200,"lost path replans without fake delivery");
  var ordinary=new Wo_TransportTeamCtrl{m_belongGroup="governor",m_food=99};Check((bool)Call("FinishSupplyConvoy",ordinary)&&(bool)Call("BeforeSupplyConvoyUpdate",ordinary),"unowned native convoys unaffected");
  foreach(string malformed in new[]{"HVSUP1:","HVSUP1:a:!!:??","HVSUP1:2:!:abc","HVSUP1:2::a:b"}){ordinary.m_belongGroup=malformed;Check(Call("ReadSupplyConvoy",ordinary)==null,"malformed mission ignored safely "+malformed);}
  Console.WriteLine($"PASS Physical171 {n} physical arrival, save boundary, failure, manual redirect and no-duplication checks (native doubles, not gameplay)");
 }
}
public static class Assembly171Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int n;static Wo_DeployTeamCtrl t;static DPEPLODJFLG city;
 static object Call(string name,params object[] a)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,a);
 static IDictionary Map(string n)=>(IDictionary)typeof(StrategicSupport).GetField(n,F).GetValue(null);
 static void Check(bool ok,string s){n++;if(!ok)throw new Exception("Assembly171: "+s);}
 static void Setup(){EONGLFEHIGF.EANNGHPLPOJ=new();Call("ResetManualOrders");typeof(Campaign81Tests).GetMethod("Setup",F).Invoke(null,null);t=(Wo_DeployTeamCtrl)typeof(Campaign81Tests).GetField("t",F).GetValue(null);city=(DPEPLODJFLG)typeof(Campaign81Tests).GetField("home",F).GetValue(null);t.m_deployState=BCLMBKEEEMG.Assemble;t.m_isStatic=true;t.m_targetCity="";t.m_tmpTargetCity="";t.Position=city.BKBGONADDJA;t.Food=0;t.ReturnUnitsOnDismiss=true;Map("campaignGoals").Clear();Map("abandonedAssemblies").Clear();}
 static bool Step(double d){FDJBDOAONLG.PLOCBFJAEHB+=d;return (bool)Call("RepairAbandonedAssembly",t);}
 public static void Run(){
  Setup();int before=city.AMPFPDCFKML.PBJLDMLAPFH.Sum(x=>x.CMHBAAEHCPF),men=t.GetSoldierNum(false);Check(!Step(0)&&!Step(1),"one observation never destroys pending assembly");Check(Step(1)&&t.Dismissed,"zero dates/no goals/no controllers recovers after two simulation days");Check(city.AMPFPDCFKML.PBJLDMLAPFH.Sum(x=>x.CMHBAAEHCPF)==before+men,"native return retains troops at origin");
  var cases=new Dictionary<string,Action>{["normal-date"]=()=>t.m_assembleDay=4,["start-date"]=()=>t.m_startAssembleDay=1,["starting"]=()=>t.m_isStarting=true,["moving"]=()=>t.m_isStatic=false,["city-target"]=()=>t.m_targetCity="next",["temporary-target"]=()=>t.m_tmpTargetCity="next",["path"]=()=>t.m_listMovePos.Add(new(5)),["waypoints"]=()=>t.EFKKOGLBEDJ.Add(new(5)),["native-assembly-children"]=()=>t.m_listAssemblyCtrl.Add(new()),["battle"]=()=>t.m_warInfo=new(),["relief"]=()=>t.m_targetWarInfo=new(),["merge"]=()=>t.m_mergeTarget=new(),["private"]=()=>t.m_isPrivate=true,["player-response"]=()=>t.m_responseToPlayer=true,["far-away"]=()=>t.Position=new(1000),["captured-home"]=()=>city.AMPFPDCFKML.FCCCAEMCIEL="enemy"};
  foreach(var test in cases){Setup();test.Value();Check(!Step(0)&&!Step(3)&&!t.Dismissed,"preserve "+test.Key);}
  Setup();FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL=t.m_belongPower;t.m_listHero.Add(new(){GNBJMIDPNMF="manual-assembly",AMPFPDCFKML=new(){FCCCAEMCIEL=t.m_belongPower}});object[] scope={null};Call("BeginManualDeploy",scope);Call("AfterManualAssembly",t);Call("EndManualDeploy",scope[0]);Check(!Step(0)&&!Step(10)&&!t.Dismissed,"explicit player order preserved");
  Setup();Step(0);t.m_id++;Check(!Step(3)&&!t.Dismissed,"reused team identity starts a fresh observation");
  Setup();Step(0);Check(!Step(-10)&&!Step(1)&&!t.Dismissed,"loading earlier date cannot trigger stale timeout");
  EONGLFEHIGF.EANNGHPLPOJ=new();Call("ResetManualOrders");Console.WriteLine($"PASS Assembly171 {n} zero-state recovery, resource conservation and normal/manual order protection checks (native doubles, not gameplay)");
 }
}
