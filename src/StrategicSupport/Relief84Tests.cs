using System;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;using UnityEngine;
public static class Relief84Tests{
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int n;
 static object Call(string m,params object[] a)=>typeof(StrategicSupport).GetMethod(m,F).Invoke(null,a);
 static void Check(bool ok,string why){n++;if(!ok)throw new Exception("R84: "+why);}
 static void Setup()=>typeof(StrategicSafetyTests).GetMethod("Setup",F).Invoke(null,null);
 static DPEPLODJFLG Source()=>(DPEPLODJFLG)typeof(StrategicSafetyTests).GetField("c",F).GetValue(null);
 public static void Run(){
  Setup();var s=Source();var f=FDJBDOAONLG.FNILOFPFKJE["F"];
  var wan=new DPEPLODJFLG{GNBJMIDPNMF="CS1045",BKBGONADDJA=new(40)};wan.AMPFPDCFKML.FCCCAEMCIEL="F";
  s.BKBGONADDJA=new(0);s.EJIFHEPEFFD[wan.GNBJMIDPNMF]=new(){BKFHEOCAHJO=new()};
  JGPEBEJLCDM.RegionAt=p=>p.x<1?s:wan;
  object[] args={s.BKBGONADDJA,wan.BKBGONADDJA,f,2f,0d,null};
  Check((bool)Call("RouteSeconds",args)&&(double)args[4]==20,"live Xinye empty intermediate route accepted");
  var via=new DPEPLODJFLG{GNBJMIDPNMF="CS1002",BKBGONADDJA=new(20)};via.AMPFPDCFKML.FCCCAEMCIEL="F";
  s.EJIFHEPEFFD[wan.GNBJMIDPNMF].BKFHEOCAHJO.Add(via);
  Check((bool)Call("RouteSeconds",args)&&(double)args[4]==20,"live Runan single intermediate route accepted");
  via.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check(!(bool)Call("RouteSeconds",args),"captured Xinye still blocks relief corridor");
  via.AMPFPDCFKML.FCCCAEMCIEL="F";s.EJIFHEPEFFD[wan.GNBJMIDPNMF].BKFHEOCAHJO.Add(via);
  Check(!(bool)Call("RouteSeconds",args),"cyclic corrupt road rejected");JGPEBEJLCDM.RegionAt=null;
  Setup();s=Source();f=FDJBDOAONLG.FNILOFPFKJE["F"];
  var enemy=new DPEPLODJFLG{GNBJMIDPNMF="front",Power=100000};enemy.AMPFPDCFKML.FCCCAEMCIEL="enemy";
  var enemyUnit=new KABCPBBBEHB{CombatValue=2000};enemy.AMPFPDCFKML.PBJLDMLAPFH.Add(enemyUnit);s.PPDFGFECLKN.Add(enemy);
  Check((long)Call("BorderThreat",s,f,new List<Wo_DeployTeamCtrl>())==2400,"same raw power scale despite 100000 commander-adjusted city value");
  var team=(Wo_DeployTeamCtrl)Call("GenerateSupport",s,2000,new List<Wo_DeployTeamCtrl>(),new HashSet<IntPtr>());
  Check(team!=null,"mixed power scale no longer blocks otherwise safe lending");
  enemyUnit.CombatValue=20000;Check(Call("GenerateSupport",s,2000,new List<Wo_DeployTeamCtrl>(),new HashSet<IntPtr>())==null,"genuinely strong raw border still blocks");
  var deployed=new Wo_DeployTeamCtrl{m_belongPower="enemy",m_targetCity="elsewhere"};deployed.m_dicDeployArmy["enemy"]=new(){enemyUnit};
  Check((long)Call("ReserveCityPower",enemy,new List<Wo_DeployTeamCtrl>{deployed})==0,"already deployed enemy troops not counted twice as home threat");
  deployed.m_targetCity=s.GNBJMIDPNMF;Check((long)Call("BorderThreat",s,f,new List<Wo_DeployTeamCtrl>{deployed})==long.MaxValue,"direct invasion still overrides home budget");
  Setup();s=Source();f=FDJBDOAONLG.FNILOFPFKJE["F"];s.Capacity=11;
  s.AMPFPDCFKML.PBJLDMLAPFH.Clear();for(int i=0;i<12;i++)s.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CMHBAAEHCPF=9282,CombatValue=1975});
  s.AMPFPDCFKML.CJOMACINGIP=5948278;
  var recipient=new DPEPLODJFLG{GNBJMIDPNMF="recipient",Capacity=11};recipient.AMPFPDCFKML.FCCCAEMCIEL="F";recipient.AMPFPDCFKML.LDLIJCDHLGO="gov";s.PPDFGFECLKN.Add(recipient);recipient.PPDFGFECLKN.Add(s);AKPDLMELHJO.GLCKKGJNMFO[recipient.GNBJMIDPNMF]=recipient;
  enemy=new(){GNBJMIDPNMF="front",Power=100000};enemy.AMPFPDCFKML.FCCCAEMCIEL="enemy";enemy.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=2000});s.PPDFGFECLKN.Add(enemy);
  JCCFMNEPIHL.MAFOJGCMMMI.Clear();JCCFMNEPIHL.CCAGIJJGGCE[recipient.GNBJMIDPNMF]=new(){City=recipient};
  foreach(var phase in (IEnumerable<string>)Call("CapacityTransferSteps",s,f)){}
  var convoy=JCCFMNEPIHL.MAFOJGCMMMI.Values.Single();
  Check(convoy.m_toCity==recipient.GNBJMIDPNMF&&s.Last==null,"Runan 12/11 overflow uses native convoy");
  Check(convoy.m_listArmy.Count==1&&s.AMPFPDCFKML.PBJLDMLAPFH.Count==11,"only excess leaves with immediate source capacity relief");
  Check(s.AMPFPDCFKML.CJOMACINGIP+convoy.m_food==5948278,"cargo is transferred not consumed as expedition upkeep");
  JCCFMNEPIHL.MAFOJGCMMMI.Clear();
  Console.WriteLine($"PASS R84 {n} native-route shape, consistent reserve scale, overflow-food regressions; mock movement only.");
 }
}
