using System;using System.Reflection;using System.Collections;using UnityEngine;
public static class Transit175Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int n;static Wo_DeployTeamCtrl army;static BKEDHFGELMK war;
 static object Call(string m,params object[] a)=>typeof(StrategicSupport).GetMethod(m,F).Invoke(null,a);
 static void Set(string name,object value)=>typeof(StrategicSupport).GetField(name,F).SetValue(null,value);
 static void Check(bool b,string why){n++;if(!b)throw new Exception("Transit175: "+why);}
 static void Setup(){
  typeof(Camp89Tests).GetMethod("Setup",F).Invoke(null,null);typeof(Camp89Tests).GetMethod("Decide",F).Invoke(null,null);
  army=(Wo_DeployTeamCtrl)typeof(Camp89Tests).GetField("army",F).GetValue(null);war=army.m_targetWarInfo;
  army.DailyFood=100;army.Food=1900;army.Morale=93;army.Position=new(50);army.m_listMovePos.Clear();army.m_listMovePos.Add(war.HBDCHNBAMFL);
  Set("dailyFoodTeam",army);Set("dailyFoodId",army.m_id);
 }
 static bool Keep()=> (bool)Call("KeepProvisionedSupport",army,false,false);
 public static void Run(){
  Setup();int food=army.Food,men=army.GetSoldierNum(false);Check(Keep(),"19-day convoy reserve still reaches battle in 3 days, no early retirement");
  Check(army.Food==food&&army.GetSoldierNum(false)==men,"guard does not fabricate provisions or troops");
  Check(!(bool)Call("RecordDismissalNative",army,false,false),"native false/false daily-food path is corrected before cleanup");
  foreach(string mode in new[]{"outside-day","recycled","zero-food","zero-morale","too-long","missing-route","unrelated-route","ended-war","private","replacement-city","in-battle","ordinary-return"}){
   Setup();switch(mode){case "outside-day":Set("dailyFoodTeam",null);break;case "recycled":army.m_id++;break;case "zero-food":army.Food=0;break;case "zero-morale":army.Morale=0;break;case "too-long":army.Position=new(-1000);break;case "missing-route":army.m_listMovePos.Clear();break;case "unrelated-route":army.m_listMovePos[0]=new(900);break;case "ended-war":war.CMHBAAEHCPF[0]=0;break;case "private":army.m_isPrivate=true;break;case "replacement-city":army.m_targetCity="manual";break;case "in-battle":army.m_warInfo=war;break;case "ordinary-return":army.m_targetWarInfo=null;break;}
   Check(!Keep(),"native lifecycle preserved: "+mode);
  }
  Setup();Check(!(bool)Call("KeepProvisionedSupport",army,true,false)&&!(bool)Call("KeepProvisionedSupport",army,true,true),"morale/zero-food/city/death dismissal flags are not intercepted");
  Setup();var city=AKPDLMELHJO.GLCKKGJNMFO[army.m_assembleCity];city.AMPFPDCFKML.CJOMACINGIP=10000000;army.Food=0;army.m_targetFoodDay=0;
  Check((bool)Call("RelayFoodSafe",army,city,20d)&&army.m_targetFoodDay>=45,"departure manifest includes travel plus native 20-day floor and 15-day margin");
  Check(city.AMPFPDCFKML.CJOMACINGIP==10000000&&army.Food==0,"native departure remains the single actual debit/load owner");
  Setup();Set("dailyFoodTeam",null);Set("dailyFoodId",0);Call("ResetWork");Call("ResetBattleState");
  Console.WriteLine($"PASS Transit175 {n} native low-reserve/provision regressions (boundary doubles, not gameplay)");
 }
}
