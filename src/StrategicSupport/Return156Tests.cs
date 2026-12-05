using System;using System.Collections;using System.Collections.Generic;using System.Reflection;using System.Linq;using UnityEngine;using UnityEngine.AI;
public static class Return156Tests {
 const BindingFlags F=BindingFlags.Static|BindingFlags.NonPublic;static int checks;static Wo_DeployTeamCtrl t;static GCABJCKPBLL f;static DPEPLODJFLG home,near,far;static object goal;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static T Read<T>(Type type,string n)=>(T)type.GetField(n,F).GetValue(null);
 static void Set(string n,object v)=>goal.GetType().GetField(n).SetValue(goal,v);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("Return156: "+why);}
 static void Drain(string n,params object[] a){foreach(var phase in (IEnumerable<string>)Call(n,a)){} }
 static void Setup(){
  typeof(Return94Tests).GetMethod("Setup",F).Invoke(null,null);
  t=Read<Wo_DeployTeamCtrl>(typeof(Return94Tests),"army");f=Read<GCABJCKPBLL>(typeof(Return94Tests),"faction");
  home=Read<DPEPLODJFLG>(typeof(Return94Tests),"home");near=Read<DPEPLODJFLG>(typeof(Return94Tests),"near");far=Read<DPEPLODJFLG>(typeof(Return94Tests),"far");goal=Read<object>(typeof(Return94Tests),"goal");t.Food=0;
 }
 public static void Run(){
  Setup();var teams=(List<Wo_DeployTeamCtrl>)Call("AttackTeams");
  Check(!(bool)Call("ReturnSafe",t,near,f,teams,2,true),"new battle detachment still requires travel provisions");
  Check((bool)Call("ReturnEndpointSafe",t,near,f,teams,true),"endpoint safety remains independent of food");
  t.ReturnUnitsOnDismiss=true;var unit=t.m_dicDeployArmy.Values.First()[0];int men=unit.CMHBAAEHCPF;var pos=t.Position;
  Drain("ReturnWatchSteps",t,goal);
  Check(t.Dismissed&&!JCCFMNEPIHL.NHMPIFHGAEK.ContainsKey(t.m_id),"zero-food march dismisses immediately");
  Check(t.Position.x==pos.x&&home.AMPFPDCFKML.PBJLDMLAPFH.Count(x=>x.Pointer==unit.Pointer)==1&&unit.CMHBAAEHCPF==men,"native dismissal returns troops exactly once, no teleport or deletion");
  Check(!(bool)Call("DismissUnprovisioned",t,-1,null),"stale queued callback cannot dismiss same army again");
  Setup();Set("Staging",true);Set("Ordered",true);Set("OrderTarget",near.GNBJMIDPNMF);near.Capacity=far.Capacity=home.Capacity=0;
  Drain("ReturnWatchSteps",t,goal);Check(t.Dismissed,"zero-food full-city staging also dismisses");
  Setup();t.m_targetCity="";t.m_isEnterCity=false;t.m_deployState=BCLMBKEEEMG.Camp;t.m_listMovePos.Clear();Set("Ordered",false);Set("OrderTarget","");
  Drain("RecoverCampaign",t,goal);Check(t.Dismissed&&t.CityMoves==0,"zero-food camp dismisses before further support or movement");
  Setup();Set("Ordered",true);Set("OrderTarget",near.GNBJMIDPNMF);Set("Staging",false);Call("RestoreCampaignDeparture",t,f);
  Check(t.Dismissed&&t.CityMoves==0,"asynchronous startup cannot revive depleted return");
  Setup();t.Food=1;int daily=t.GetOneDayFood();Check(daily>1,"fixture has positive daily consumption");
  Drain("ReturnWatchSteps",t,goal);Check(t.Dismissed,"positive food below nearest return requirement dismisses before starvation");
  Setup();object[] route={t,near,f,0,0d};Check((bool)Call("CampaignRouteDistance",route),"fixture nearest route resolves");t.Food=t.GetOneDayFood()*(int)route[3];Drain("ReturnWatchSteps",t,goal);
  Check(!t.Dismissed&&t.m_targetCity==near.GNBJMIDPNMF,"exact provisions sufficient for nearest city is not compared against distant assembly city");
  Setup();t.Food=1;NavMesh.Blocked=true;Drain("ReturnWatchSteps",t,goal);
  Check(!t.Dismissed,"unknown or failed path is not treated as evidence of insufficient food");NavMesh.Blocked=false;
  foreach(string mode in new[]{"manual","private","battle","reinforcement","follow"}){
   Setup();string target=t.m_targetCity;
   if(mode=="manual")EONGLFEHIGF.EANNGHPLPOJ["local.heroesvow.governor/manual/v1/F/team/"+t.m_id]=-1;
   if(mode=="private")t.m_isPrivate=true;if(mode=="battle")t.m_warInfo=new();if(mode=="reinforcement")t.m_targetWarInfo=new();if(mode=="follow")t.m_responseToPlayer=true;
   Drain("ReturnWatchSteps",t,goal);Check(t.m_targetCity==target&&t.CityMoves==0&&!t.Dismissed,"provisions never override "+mode);
   Call("ResetManualOrders");EONGLFEHIGF.EANNGHPLPOJ.Clear();
  }
  Setup();t.Food=1;bool changed=false;
  foreach(var phase in (IEnumerable<string>)Call("ReturnProvisionSteps",t,goal,f))if(!changed){changed=true;t.m_isPrivate=true;}
  Check(changed&&!t.Dismissed,"ownership/control is rechecked after each yielded path slice");
  Setup();t.Food=1;bool replenished=false;
  foreach(var phase in (IEnumerable<string>)Call("ReturnProvisionSteps",t,goal,f))if(!replenished){replenished=true;t.Food=100000;}
  Check(replenished&&!t.Dismissed,"fresh supplies supersede stale initial food sample");
  Setup();t.Food=1;Drain("ReturnPartitionSteps",t,goal,f);
  Check(t.Dismissed&&JCCFMNEPIHL.NHMPIFHGAEK.Count==0,"insufficient food dismisses before splitting new return detachments");
  Call("ResetWork");Call("ResetBattleState");Call("ResetManualOrders");
  Console.WriteLine($"PASS Return157 {checks} provisions dismissal, nearest-road ETA, conservation and protected-order regressions; native calls simulated.");
 }
}
