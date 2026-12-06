using System;using System.Collections;using System.Reflection;using UnityEngine;
public static class Arrival175Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int n;static Wo_DeployTeamCtrl army;static DPEPLODJFLG city;static BKEDHFGELMK war;
 static object Call(string m,params object[] a)=>typeof(StrategicSupport).GetMethod(m,F).Invoke(null,a);
 static object Field(Type t,string n)=>t.GetField(n,F).GetValue(null);
 static void Check(bool b,string why){n++;if(!b)throw new Exception("Arrival175: "+why);}
 static void SetupCity(){typeof(Campaign81Tests).GetMethod("Setup",F).Invoke(null,null);Call("ResetWork");Call("ResetBattleState");army=(Wo_DeployTeamCtrl)Field(typeof(Campaign81Tests),"t");city=(DPEPLODJFLG)Field(typeof(Campaign81Tests),"target");army.Position=city.BKBGONADDJA;army.m_deployState=BCLMBKEEEMG.Expedition;city.AMPFPDCFKML.FCCCAEMCIEL="neutral";}
 static void SetupSupport(){typeof(Transit175Tests).GetMethod("Setup",F).Invoke(null,null);army=(Wo_DeployTeamCtrl)Field(typeof(Transit175Tests),"army");war=army.m_targetWarInfo;city=new(){GNBJMIDPNMF="battle-city"};war.OMPCBHNDCGN=city;}
 static object Begin(string scope,params object[] args){var a=new object[args.Length+1];Array.Copy(args,a,args.Length);typeof(StrategicSupport).GetNestedType(scope,BindingFlags.NonPublic).GetMethod(scope=="CityTriggerScope"?"BeginCityTrigger":"Begin",F).Invoke(null,a);return a[a.Length-1];}
 static void End(string scope,object state)=>typeof(StrategicSupport).GetNestedType(scope,BindingFlags.NonPublic).GetMethod(scope=="CityTriggerScope"?"EndCityTrigger":"End",F).Invoke(null,new[]{state});
 static bool Keep()=> (bool)Call("KeepCityBattleReinforcement",army,true,false);
 public static void Run(){
  SetupCity();int men=army.GetSoldierNum(false),food=army.Food;float pos=army.Position.x;
  Check(!(bool)Call("BeforeChangedCityArrival",army),"obsolete hostile objective hands off before destructive native tail");
  Check(army.m_targetCity==""&&army.m_deployState==BCLMBKEEEMG.Camp&&!army.Dismissed,"obsolete target cleared without dismissal");
  ((WorkQueue)Field(typeof(StrategicSupport),"work")).Pump(10000,10000,(a,b)=>{},e=>throw e);
  Check(army.m_isEnterCity&&army.CityMoves>0&&!army.Dismissed,"without needed battle, native physical return starts");
  Check(army.Food==food&&army.GetSoldierNum(false)==men&&army.Position.x==pos,"no teleport, food or troop mutation");
  foreach(string mode in new[]{"hostile","entry","private","response","battle","reinforcement","distant","other-order","starting","untracked","recycled","manual"}){
   SetupCity();object key=null;switch(mode){case "hostile":city.AMPFPDCFKML.FCCCAEMCIEL="enemy";break;case "entry":army.m_isEnterCity=true;break;case "private":army.m_isPrivate=true;break;case "response":army.m_responseToPlayer=true;break;case "battle":army.m_warInfo=new();break;case "reinforcement":army.m_targetWarInfo=new();break;case "distant":army.Position=new(-1000);break;case "other-order":army.m_targetCamp="order";break;case "starting":army.m_isStarting=true;break;case "untracked":((IDictionary)Field(typeof(StrategicSupport),"campaignGoals")).Clear();break;case "recycled":army.m_id++;break;case "manual":FDJBDOAONLG.MLPIBOOODNN.AMPFPDCFKML.FCCCAEMCIEL=army.m_belongPower;key=Call("ManualKey",army.m_belongPower,"team",army.m_id.ToString());Call("QueueWrite",key,-1);break;}
   Check((bool)Call("BeforeChangedCityArrival",army),"native arrival retained: "+mode);if(key!=null){Call("QueueWrite",key,0);Call("ResetManualOrders");}
  }
  SetupSupport();var scope=Begin("CityTriggerScope",new Ci_CityCtrl{City=city},new Collider{Component=army});men=army.GetSoldierNum(false);food=army.Food;
  Check(Keep()&&!(bool)Call("RecordDismissalNative",army,true,false),"live committed reinforcement exempt from solo-raid retirement");
  Check(army.Food==food&&army.GetSoldierNum(false)==men&&army.m_targetWarInfo==war,"native join destination and resources preserved");
  var inner=Begin("CityTriggerScope",new Ci_CityCtrl{City=city},new Collider());Check(!Keep(),"nested unrelated trigger does not inherit exemption");End("CityTriggerScope",inner);Check(Keep(),"nested finalizer restores outer scope");End("CityTriggerScope",scope);Check(!Keep(),"ordinary dismissal outside callback unaffected");
  foreach(string mode in new[]{"other-city","ended","untracked","recycled","private","zero-food","zero-morale","new-city","entry","battle","starting"}){
   SetupSupport();scope=Begin("CityTriggerScope",new Ci_CityCtrl{City=city},new Collider{Component=army});switch(mode){case "other-city":war.OMPCBHNDCGN=new();break;case "ended":war.CMHBAAEHCPF[0]=0;break;case "untracked":((IDictionary)Field(typeof(StrategicSupport),"missions")).Clear();break;case "recycled":army.m_id++;break;case "private":army.m_isPrivate=true;break;case "zero-food":army.Food=0;break;case "zero-morale":army.Morale=0;break;case "new-city":army.m_targetCity="new";break;case "entry":army.m_isEnterCity=true;break;case "battle":army.m_warInfo=war;break;case "starting":army.m_isStarting=true;break;}
   Check(!Keep(),"native trigger retirement retained: "+mode);End("CityTriggerScope",scope);
  }
  SetupSupport();scope=Begin("CityTriggerScope",new Ci_CityCtrl{City=city},new Collider{Component=army});Check(!(bool)Call("KeepCityBattleReinforcement",army,false,false)&&!(bool)Call("KeepCityBattleReinforcement",army,true,true),"other native dismissal reasons not intercepted");End("CityTriggerScope",scope);
  typeof(StrategicSupport).GetField("dailyFoodTeam",F).SetValue(null,null);typeof(StrategicSupport).GetField("dailyFoodId",F).SetValue(null,0);
  scope=Begin("DailyFoodScope",army);var other=new Wo_DeployTeamCtrl{m_id=12345};inner=Begin("DailyFoodScope",other);Check(ReferenceEquals(Field(typeof(StrategicSupport),"dailyFoodTeam"),other),"nested day scope tracks current owner");End("DailyFoodScope",inner);Check(ReferenceEquals(Field(typeof(StrategicSupport),"dailyFoodTeam"),army),"daily finalizer restores outer owner");End("DailyFoodScope",scope);Check(Field(typeof(StrategicSupport),"dailyFoodTeam")==null,"daily finalizer clears completed scope");
  Call("ResetWork");Call("ResetBattleState");Console.WriteLine($"PASS Arrival175 {n} changed-city, reinforcement-trigger and callback-scope regressions (boundary doubles, not gameplay)");
 }
}
