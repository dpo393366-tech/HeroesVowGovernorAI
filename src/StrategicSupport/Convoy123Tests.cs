using System;using System.Linq;using System.Reflection;using System.Collections;using System.Collections.Generic;
public static class Convoy123Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int checks;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,args);
 static void Check(bool value,string why){checks++;if(!value)throw new Exception("Convoy123: "+why);}
 static DPEPLODJFLG City(string name,float x)=>(DPEPLODJFLG)typeof(Relief86Tests).GetMethod("City",F).Invoke(null,new object[]{name,x});
 static bool Credited(object snapshot,object cargo){object[] args={snapshot,cargo,false};Call("CargoDelta",args);return (bool)args[2];}
 static object Field(object value,string name)=>value.GetType().GetField(name).GetValue(value);
 public static void Run(){
  typeof(Logistics93Tests).GetMethod("Setup",F).Invoke(null,null);
  var source=City("CS1027",0);var dest=City("CS1015",10);var unit=new KABCPBBBEHB{CMHBAAEHCPF=12000};
  var convoy=new Wo_TransportTeamCtrl{m_id=123001,m_belongPower="F",m_fromCity="CS1027",m_toCity="CS1015",m_food=12345,m_money=67};convoy.m_listArmy.Add(unit);
  convoy.m_hud=new HUD_TransportTeam{m_teamCtrl=convoy};convoy.gameObject.SetActive(false);
  JCCFMNEPIHL.MAFOJGCMMMI[convoy.m_id]=convoy;
  Check(!(bool)Call("HideRetiredCargoHud",convoy),"registered hidden convoy is live");
  JCCFMNEPIHL.MAFOJGCMMMI.Remove(convoy.m_id);
  convoy.m_hud.m_teamCtrl=new Wo_TransportTeamCtrl();
  Check(!(bool)Call("HideRetiredCargoHud",convoy),"rebound icon untouched");
  convoy.m_hud.m_teamCtrl=convoy;
  Check((bool)Call("HideRetiredCargoHud",convoy)&&!convoy.m_hud.gameObject.activeSelf&&convoy.m_food==12345&&convoy.m_listArmy.Count==1,"hide only detached pooled icon");
  convoy.gameObject.SetActive(true);convoy.m_hud.gameObject.SetActive(true);
  Check(!(bool)Call("HideRetiredCargoHud",convoy),"reused controller protected");
  convoy.gameObject.SetActive(false);Wo_TransportTeamCtrl.m_listTransportTeamPool.Add(convoy);Call("AfterCargoRecycle",convoy);
  convoy.gameObject.SetActive(true);convoy.m_hud.gameObject.SetActive(true);Call("RestoreCargoVisibility");
  Check(!convoy.m_hud.gameObject.activeSelf&&convoy.m_food==12345&&convoy.m_listArmy.Count==1,"popup restored both objects after retirement hides only stale icon");
  Check(!convoy.gameObject.activeSelf,"reactivated model is hidden only while pooled");Wo_TransportTeamCtrl.m_listTransportTeamPool.Remove(convoy);convoy.gameObject.SetActive(true);
  convoy.m_hud.gameObject.SetActive(true);Call("CargoReused",convoy);Call("RestoreCargoVisibility");
  Check(convoy.m_hud.gameObject.activeSelf,"new dispatch is safe before registry insertion");
  var s=Call("CaptureCargo",convoy,"arrival");long sourceFood=source.AMPFPDCFKML.CJOMACINGIP,destFood=dest.AMPFPDCFKML.CJOMACINGIP;
  Check(!Credited(Field(s,"Destination"),s),"vanished icon alone never proves delivery");
  dest.AMPFPDCFKML.CJOMACINGIP+=convoy.m_food;dest.AMPFPDCFKML.HEJGKKKAHMB+=convoy.m_money;
  Check(!Credited(Field(s,"Destination"),s),"food credit without troop admission is not a complete shipment");
  dest.AMPFPDCFKML.PBJLDMLAPFH.Add(unit);Check(Credited(Field(s,"Destination"),s),"exact cargo and original troop pointer in destination verifies arrival");
  Check(!Credited(Field(s,"Source"),s),"normal arrival is not source refund");
  Call("FinishCargoAudit",s,null);Check(source.AMPFPDCFKML.CJOMACINGIP==sourceFood&&dest.AMPFPDCFKML.CJOMACINGIP==destFood+12345&&convoy.m_food==12345&&!convoy.Recycled,"auditing never changes city stocks, cargo or native lifecycle");
  s=Call("CaptureCargo",convoy,"dismiss");source.AMPFPDCFKML.CJOMACINGIP+=convoy.m_food;source.AMPFPDCFKML.HEJGKKKAHMB+=convoy.m_money;source.AMPFPDCFKML.PBJLDMLAPFH.Add(unit);
  Check(Credited(Field(s,"Source"),s)&&!Credited(Field(s,"Destination"),s),"native dismissal refund is distinguished from delivery");
  Call("FinishCargoAudit",s,null);Check(convoy.m_toCity=="CS1015"&&!convoy.Recycled,"cancel audit does not cancel or reroute manual order");
  s=Call("CaptureCargo",convoy,"arrival");Check(!Credited(Field(s,"Destination"),s),"already present troop cannot be counted as newly delivered");
  AKPDLMELHJO.GLCKKGJNMFO.Remove("CS1015");Check(!Credited(Field(s,"Destination"),s),"missing destination cannot be reported delivered");
  convoy.m_toCity="CS1013";dest=City("CS1013",20);convoy.m_listArmy.Clear();convoy.m_money=0;s=Call("CaptureCargo",convoy,"arrival");dest.AMPFPDCFKML.CJOMACINGIP+=convoy.m_food;Check(Credited(Field(s,"Destination"),s),"food-only convoy also verifies exact deposit");
  Console.WriteLine($"PASS Convoy123 {checks} arrival, source-refund, incomplete-credit and read-only audit checks; native delivery mocked.");
 }
}
