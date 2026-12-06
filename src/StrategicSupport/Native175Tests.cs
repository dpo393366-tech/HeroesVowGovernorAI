using System;using System.Linq;using System.Reflection;using System.Collections;using UnityEngine;
public static class Native175Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int n;
 static object Call(string m,params object[] a)=>typeof(StrategicSupport).GetMethod(m,F).Invoke(null,a);
 static object Fixture(Type t,string m,params object[] a)=>t.GetMethod(m,F).Invoke(null,a);
 static void Check(bool b,string why){n++;if(!b)throw new Exception("Native175: "+why);}
 static void ReusedHosts(){foreach(var c in AKPDLMELHJO.GLCKKGJNMFO.Values){var original=c.Generated;c.Generated=()=>{original?.Invoke();if(c.Last){c.Last.m_isStarting=true;c.Last.m_startAssembleDay=7199;c.Last.gameObject.SetActive(true);}};}}
 public static void Run(){
  Fixture(typeof(JointOffense162Tests),"Setup",300000);ReusedHosts();Fixture(typeof(JointOffense162Tests),"Drain");
  var teams=JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>(bool)Call("JointAttackOwned",t)).ToList();
  Check(teams.Count==2,"pooled host previous start date must not cancel newly generated joint attack");
  Check(teams.All(t=>t.m_startAssembleDay==0&&t.m_isStarting&&!t.Dismissed),"fresh host resets stale date without clearing native startup flag");
  var existing=new Wo_DeployTeamCtrl{m_startAssembleDay=7199};Check(!(bool)Call("CanNativeMuster",existing),"existing started assembly guard is preserved");
  Fixture(typeof(Joint145Tests),"Setup");ReusedHosts();Fixture(typeof(Joint145Tests),"Drain","HuntSteps",new object[]{FDJBDOAONLG.FNILOFPFKJE["F"]});
  var map=(IDictionary)typeof(StrategicSupport).GetField("huntOrders",F).GetValue(null);
  Check(JCCFMNEPIHL.NHMPIFHGAEK.Values.Count(t=>map.Contains(t.Pointer))==2,"pooled host reset also permits native joint hunt");
  Console.WriteLine($"PASS Native175 {n} pooled-host regressions (boundary doubles, not gameplay)");
 }
}
