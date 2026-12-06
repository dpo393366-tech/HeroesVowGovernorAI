using System;using System.Linq;using System.Collections;using System.Collections.Generic;using System.Reflection;using UnityEngine;
public static class Supply170Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static T Field<T>(string n)=>(T)typeof(StrategicSupport).GetField(n,F).GetValue(null);
 static T Data<T>(object v,string n)=>(T)v.GetType().GetField(n).GetValue(v);
 static T Fixture<T>(string n)=>(T)typeof(SupplyTests).GetField(n,F).GetValue(null);
 static void Setup(){typeof(SupplyTests).GetMethod("Setup",F).Invoke(null,null);Wo_DeployTeamCtrl.Speed105=2;}
 static void Check(bool b,string text){checks++;if(!b)throw new Exception("Supply170: "+text);}
 static IList Orders(BKEDHFGELMK w)=>Data<IList>(Field<IDictionary>("foodBattles")[w.Pointer],"Orders");
 static Wo_DeployTeamCtrl Incoming(BKEDHFGELMK w){var t=new Wo_DeployTeamCtrl{m_id=901,m_belongPower="F",m_targetWarInfo=w,Position=new(-20),DailyFood=200,m_deployState=BCLMBKEEEMG.Expedition};t.m_dicDeployArmy["g"]=new(){new(){CMHBAAEHCPF=10000}};t.m_listMovePos.Add(w.HBDCHNBAMFL);JCCFMNEPIHL.NHMPIFHGAEK[901]=t;return t;}
 static void Pure(){
  var f=new SupplyForecast{Food=10000,Burn=10};f.Add(20,90);f.Sort();Check(Math.Abs(f.EmptyAt(300)-118)<.001,"future 10x consumption advances exhaustion from1000s to118s");
  int cargo=f.Shipment(90,120,37,100000);Check(cargo>0,"request before transport deadline even when present army alone has1000s food");
  double stock=f.Food;for(int t=0;t<210;t++){if(t==90)stock+=cargo;stock-=t>=20?100:10;Check(stock>=-.001,"reinforced army never starves before or after first on-time supply");}
  var p=new SupplyForecast{Food=5000,Burn=10};p.Add(10,100);p.Add(100,0,15000);p.Sort();int bridge=p.Shipment(20,120,37,100000);Check(bridge>0,"late existing shipment does not suppress earlier supplemental supply");p.Add(20,0,bridge);p.Sort();Check(p.EmptyAt(120)>120,"bridge prevents pre-arrival gap despite large later cargo");Check(p.Shipment(20,120,37,100000)==0,"same pending cargo counted once so no duplicate request");
  var longRoute=new SupplyForecast{Food=4000,Burn=10};int large=longRoute.Shipment(380,120,37,100000);Check(large>1200,"long route provisions span next transport cycle instead of only120s");
  var timely=new SupplyForecast{Food=100,Burn=10};timely.Add(10,0,10000);timely.Sort();Check(timely.Shipment(20,120,37,100000)==0,"simultaneous arrival covers boundary without duplicate order");
  var r=new Random(170);for(int i=0;i<2000;i++){
   var x=new SupplyForecast{Food=r.Next(10000),Burn=r.Next(1,50)};for(int j=0;j<8;j++)x.Add(r.Next(0,120),r.Next(10),r.Next(500));x.Sort();
   double stock2=x.Food,burn=x.Burn,min=0;int k=0;for(int t=0;t<=150;t++){if(t>0)stock2-=burn;min=Math.Min(min,stock2);while(k<x.Changes.Count&&x.Changes[k].At==t){stock2+=x.Changes[k].Food;burn+=x.Changes[k].Burn;k++;}}
   Check(x.Deficit(150,int.MaxValue)==(int)Math.Ceiling(Math.Max(0,-min)),"piecewise deficit agrees with independent per-second simulation");int max=r.Next(1000);Check(x.Shipment(30,120,37,max)<=max,"forecast never spends unavailable city stock");
  }
 }
 static void Integration(){
  Setup();var w=Fixture<BKEDHFGELMK>("war");var a=Fixture<Wo_DeployTeamCtrl>("army");var c=Fixture<DPEPLODJFLG>("city");a.Food=1000;var t=Incoming(w);
  int nav=UnityEngine.AI.NavMesh.Calls105;var incoming=(IList)Call("IncomingFood",w,true);Check(incoming.Count==1&&UnityEngine.AI.NavMesh.Calls105==nav,"committed reinforcement demand read without extra pathfinding");
  Call("SupplyTick",w,0d,true);var orders=Orders(w);Check(orders.Count==1&&Data<double>(orders[0],"Due")==20,"incoming army triggers supply before old present-consumption threshold");var original=orders[0];int reserved=Data<int>(original,"Amount");Check(reserved>1200&&c.AMPFPDCFKML.CJOMACINGIP==100000-reserved,"larger forecast leaves in actual cargo at departure");
  Call("SupplyTick",w,5d,true);Check(orders.Count==1&&ReferenceEquals(Data<Wo_TransportTeamCtrl>(orders[0],"Convoy"),Data<Wo_TransportTeamCtrl>(original,"Convoy")),"resampling observes same actual convoy without duplication");
  t.m_targetWarInfo=null;t.m_targetCity="unrelated";Check(((IList)Call("IncomingFood",w,true)).Count==0,"cancelled or redirected reinforcement no longer inflates demand");
  a.Food=0;SupplyTests.Travel(w,10);Call("SupplyTick",w,24d,true);Check(a.Food+c.AMPFPDCFKML.CJOMACINGIP+SupplyTests.Cargo()==100000,"changed forecast delivery conserves real resources");
  Setup();w=Fixture<BKEDHFGELMK>("war");a=Fixture<Wo_DeployTeamCtrl>("army");a.Food=1000;t=Incoming(w);t.m_belongPower="enemy";Call("SupplyTick",w,0d,true);Check(Orders(w).Count==0,"enemy reinforcements never create friendly supply demand");
  Setup();w=Fixture<BKEDHFGELMK>("war");a=Fixture<Wo_DeployTeamCtrl>("army");a.Food=1000;t=Incoming(w);t.m_listMovePos.Clear();Check(((IList)Call("IncomingFood",w,true)).Count==0,"stalled army without committed path is not promised as an arriving army");
  Setup();w=Fixture<BKEDHFGELMK>("war");a=Fixture<Wo_DeployTeamCtrl>("army");a.Food=1000;t=Incoming(w);t.m_warInfo=w;Check(((IList)Call("IncomingFood",w,true)).Count==0,"already joined army not counted twice");
  Setup();w=Fixture<BKEDHFGELMK>("war");a=Fixture<Wo_DeployTeamCtrl>("army");a.Food=1000;Call("SupplyTick",w,0d,true);var state=Field<IDictionary>("foodBattles")[w.Pointer];Data<double[]>(state,"NextDecision")[0]=100;t=Incoming(w);Call("SupplyTick",w,5d,true);Check(Orders(w).Count>0,"new reinforcement demand overrides long faction decision interval");
  Setup();w=Fixture<BKEDHFGELMK>("war");a=Fixture<Wo_DeployTeamCtrl>("army");a.Food=1000;Call("SupplyTick",w,0d,true);state=Field<IDictionary>("foodBattles")[w.Pointer];Data<double[]>(state,"NextDecision")[0]=100;a.DailyFood=200;Call("SupplyTick",w,5d,true);Check(Orders(w).Count>0,"actual native consumption surge overrides long decision interval");
  Setup();w=Fixture<BKEDHFGELMK>("war");a=Fixture<Wo_DeployTeamCtrl>("army");a.Food=1000;t=Incoming(w);var second=new Wo_DeployTeamCtrl{m_id=902,m_belongPower="F",m_warInfo=w,Food=1000};second.m_dicDeployArmy["g"]=new(){new(){CMHBAAEHCPF=1000}};w.CAEGJINKHHG[0].Add(second);Call("SupplyTick",w,0d,true);
  var b=Field<IDictionary>("foodBattles")[w.Pointer];var watches=Data<IDictionary>(b,"Watches");var wave=Call("IncomingFood",w,true);double sum=0;foreach(DictionaryEntry item in watches){var forecast=(SupplyForecast)Call("FoodForecast",b,item.Value,0d,wave,null,null,null);sum+=forecast.Changes.Sum(x=>x.Burn);}Check(Math.Abs(sum-100)<.001,"shared incoming consumption allocated once across friendly armies");
 }
 static void Replay(){
  Setup();var w=Fixture<BKEDHFGELMK>("war");var a=Fixture<Wo_DeployTeamCtrl>("army");var c=Fixture<DPEPLODJFLG>("city");a.Food=1200;var incoming=Incoming(w);int spent=0;
  for(int second=0;second<=150;second++){
   if(second==20){incoming.m_warInfo=w;incoming.m_targetWarInfo=null;a.DailyFood=220;a.m_dicDeployArmy["g"].Add(new(){CMHBAAEHCPF=10000});}
   if(second<20)incoming.Position=new(-20+second*2);
   if(second%5==0)Call("SupplyTick",w,(double)second,true);SupplyTests.Travel(w,1);
   if(second==150)break;int burn=a.DailyFood/2;a.Food-=burn;spent+=burn;
   Check(a.Food>0,"discrete pipeline replay never exhausts food during10x reinforcement growth");
   Check(c.AMPFPDCFKML.CJOMACINGIP>=30000,"replay never consumes home reserve");
   Check((long)a.Food+c.AMPFPDCFKML.CJOMACINGIP+spent+SupplyTests.Cargo()==101200,"every replayed unit of food accounted for without phantom reinforcement credit");
  }
 }
 public static void Run(){Pure();Integration();Replay();Console.WriteLine($"PASS {checks} supply r170 forecast replay, pipeline, conservation and ownership checks (mock native state; not gameplay)");}
}
