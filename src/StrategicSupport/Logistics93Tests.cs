using System;using System.Collections.Generic;using System.Linq;using System.Reflection;using UnityEngine;
public class HUD_TransportTeam:Native{public Wo_TransportTeamCtrl m_teamCtrl;public GameObject gameObject=new(){activeSelf=true};public static implicit operator bool(HUD_TransportTeam h)=>h!=null;}
public partial class Wo_TransportTeamCtrl {
 public HUD_TransportTeam m_hud;public static Il2CppSystem.Collections.Generic.List<Wo_TransportTeamCtrl> m_listTransportTeamPool=new();
 public static int Serial=50000;public static bool FailMove,FailDebit,FailRegister;
 public bool m_isPrivate;public string m_belongPower,m_fromCity,m_toCity,m_belongGroup;public float m_curSpeed;public int m_money,m_food,m_id;
 public Il2CppSystem.Collections.Generic.List<KABCPBBBEHB> m_listArmy=new();
 public Il2CppSystem.Collections.Generic.List<Vector3> m_listMovePos=new(),EFKKOGLBEDJ=new();public Vector3 NBJKIDFNAGC,Position;
 public GameObject gameObject=new();public bool Recycled;
 public static implicit operator bool(Wo_TransportTeamCtrl t)=>t!=null&&!t.Recycled;
 public static Wo_TransportTeamCtrl GetOne(bool p,bool active)=>new(){m_isPrivate=p,gameObject=new(){activeSelf=active}};
 public void SetPosition(Vector3 p){Position=p;}public Vector3 GetPosition()=>Position;
 public void SetDestination(Vector3 p){if(FailMove)throw new Exception("injected route failure");NBJKIDFNAGC=p;m_listMovePos.Clear();m_listMovePos.Add(p);}
 public void UpdateMove(){float budget=m_curSpeed*Time.deltaTime;while(m_listMovePos.Count>0){var end=m_listMovePos[0];float d=Vector3.Distance(Position,end);if(d<=budget){Position=end;m_listMovePos.RemoveAt(0);budget-=d;}else{Position=new Vector3(Position.x+(end.x-Position.x)*budget/d,Position.y+(end.y-Position.y)*budget/d,Position.z+(end.z-Position.z)*budget/d);break;}}}
 public void MoveToCity(Ci_CityCtrl c,bool enter,bool sound){if(FailMove){m_toCity="rejected";return;}m_toCity=c.City.GNBJMIDPNMF;m_listMovePos.Add(c.City.BKBGONADDJA);}
 public void FinishMove(int mode){
  var flags=BindingFlags.NonPublic|BindingFlags.Static;var type=typeof(StrategicSupport);object[] scope={this,null};type.GetMethod("BeginCargoArrival",flags).Invoke(null,scope);
  try{if(!(bool)type.GetMethod("FinishSupplyConvoy",flags).Invoke(null,new object[]{this}))return;
   if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(m_toCity,out var city))return;
   object[] siege={city,false};bool native=(bool)type.GetMethod("DefenseUnloadSiege",flags).Invoke(null,siege);
   if(native?city.NPKOEOFGNCK():(bool)siege[1])return;
   if(city.AMPFPDCFKML.FCCCAEMCIEL==m_belongPower)city.AMPFPDCFKML.CJOMACINGIP+=m_food;
  }finally{type.GetMethod("EndCargoArrival",flags).Invoke(null,new[]{scope[1],null});}
 }
 public void BMFIGNBBINE(){}
 public void RemoveFromCity(){var row=AKPDLMELHJO.GLCKKGJNMFO[m_fromCity].AMPFPDCFKML;foreach(var a in m_listArmy){row.PBJLDMLAPFH.Remove(a);a.HBNILBFAPJA=LGEJGPLIEHN.Transport;}row.CJOMACINGIP-=m_food;if(FailDebit)throw new Exception("injected partial debit");}
 public void Recycle(){Recycled=true;gameObject.SetActive(false);}
}
public static partial class JCCFMNEPIHL {
 public static Dictionary<int,Wo_TransportTeamCtrl> MAFOJGCMMMI=new();
 public static void CJJENBPHGLC(Wo_TransportTeamCtrl t){t.m_id=++Wo_TransportTeamCtrl.Serial;MAFOJGCMMMI[t.m_id]=t;if(Wo_TransportTeamCtrl.FailRegister)throw new Exception("injected registration fault");}
}
public static class Logistics93Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,args);
 static void Check(bool value,string name){if(!value)throw new Exception("R93 "+name);checks++;}
 static void Setup(){typeof(Relief86Tests).GetMethod("Setup",F).Invoke(null,null);JCCFMNEPIHL.MAFOJGCMMMI.Clear();Wo_TransportTeamCtrl.FailMove=Wo_TransportTeamCtrl.FailDebit=Wo_TransportTeamCtrl.FailRegister=false;}
 static DPEPLODJFLG City(string id,float x)=> (DPEPLODJFLG)typeof(Relief86Tests).GetMethod("City",F).Invoke(null,new object[]{id,x});
 static void Link(DPEPLODJFLG a,DPEPLODJFLG b)=>typeof(Relief86Tests).GetMethod("Link",F).Invoke(null,new object[]{a,b});
 public static void Run(){
  for(int failure=0;failure<4;failure++){
   Setup();var s=City("ship-source",0);var d=City("ship-target",10);Link(s,d);d.AMPFPDCFKML.PBJLDMLAPFH.Clear();var f=FDJBDOAONLG.FNILOFPFKJE["F"];
   var cargo=new KABCPBBBEHB{CMHBAAEHCPF=1200};s.AMPFPDCFKML.PBJLDMLAPFH.Add(cargo);int before=s.AMPFPDCFKML.CJOMACINGIP;
   Wo_TransportTeamCtrl.FailMove=failure==1;Wo_TransportTeamCtrl.FailDebit=failure==2;Wo_TransportTeamCtrl.FailRegister=failure==3;
   var type=typeof(StrategicSupport).GetNestedType("RoutePlan",F);var plan=Activator.CreateInstance(type,true);type.GetField("Success").SetValue(plan,true);type.GetField("Points").SetValue(plan,new List<Vector3>{s.BKBGONADDJA,d.BKBGONADDJA});
   bool sent=(bool)Call("DispatchCityConvoy",s,d,f,new List<KABCPBBBEHB>{cargo},200,plan,1,"test");
   Check(sent==(failure==0),"transaction outcome "+failure);
   if(sent){
    Check(s.Last==null,"convoy does not assemble an army");Check(!s.AMPFPDCFKML.PBJLDMLAPFH.Contains(cargo)&&s.AMPFPDCFKML.CJOMACINGIP==before-200,"native source debit");
    Check(!d.AMPFPDCFKML.PBJLDMLAPFH.Contains(cargo),"no early destination credit");
    Check((int)Call("CapacityRoom",d,new List<Wo_DeployTeamCtrl>(),null)==d.Capacity-1,"native convoy reserves capacity");
    Check((long)Call("ConvoyFood",d)==200,"cargo counted once");
   }else Check(JCCFMNEPIHL.MAFOJGCMMMI.Count==0&&s.AMPFPDCFKML.PBJLDMLAPFH.Contains(cargo)&&s.AMPFPDCFKML.CJOMACINGIP==before&&cargo.HBNILBFAPJA==LGEJGPLIEHN.None,"fault rollback preserves resources "+failure);
  }
  Setup();Check(!(bool)Call("LogisticsUnit",new KABCPBBBEHB{OBCCEJPMFHE="busy-officer"},new HashSet<IntPtr>()),"native worker assignment protected");
  Console.WriteLine("PASS R93 "+checks+" convoy transaction, capacity reservation and failure recovery checks; native calls mocked.");
 }
}

public partial class GCABJCKPBLL {public bool InstantTransport172;public bool FOEGLEKLBIB()=>InstantTransport172;}
