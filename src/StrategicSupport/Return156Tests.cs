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
  Check(!(bool)Call("ReturnSafe",t,near,f,teams,2,true),"new detachment from active battle still requires journey provisions");
  Check((bool)Call("ReturnEndpointSafe",t,near,f,teams,true),"zero food does not invalidate a safe return endpoint");
  int men=t.GetSoldierNum(false);var position=t.Position;Drain("ReturnWatchSteps",t,goal);
  Check(t.m_deployState==BCLMBKEEEMG.Expedition&&t.m_isEnterCity&&t.m_targetCity==near.GNBJMIDPNMF,"Ying Zheng reproduction: depleted return keeps/chooses nearest legal home route");
  Check(t.Food==0&&t.GetSoldierNum(false)==men&&t.Position.x==position.x&&!t.Dismissed,"no conjured provisions, teleport, losses or forced distant dismissal");
  int moves=t.CityMoves;for(int i=0;i<20;i++)Drain("ReturnWatchSteps",t,goal);
  Check(t.CityMoves==moves&&t.m_deployState==BCLMBKEEEMG.Expedition,"twenty reassessments do not cancel/reissue depleted march");
  Setup();near.Capacity=far.Capacity=home.Capacity=0;Set("Staging",true);Set("Ordered",true);Set("OrderTarget",near.GNBJMIDPNMF);
  t.m_targetCity="";t.m_isEnterCity=false;t.m_listMovePos.Clear();t.m_listMovePos.Add(near.BKBGONADDJA);
  for(int i=0;i<20;i++)Drain("ReturnWatchSteps",t,goal);
  Check(t.m_deployState==BCLMBKEEEMG.Expedition&&t.m_listMovePos.Count>0&&!t.Dismissed,"Arthur reproduction: zero-food staging march is retained despite full garrisons");
  Setup();t.m_targetCity="";t.m_isEnterCity=false;t.m_deployState=BCLMBKEEEMG.Camp;t.m_listMovePos.Clear();Set("Ordered",false);Set("OrderTarget","");
  Drain("RecoverCampaign",t,goal);
  Check(t.m_deployState==BCLMBKEEEMG.Expedition&&t.m_isEnterCity&&t.Food==0,"already stranded zero-food camp can resume physical return");
  Setup();Set("Ordered",true);Set("OrderTarget",near.GNBJMIDPNMF);Set("Staging",false);t.m_targetCity="";t.m_isEnterCity=false;
  Call("RestoreCampaignDeparture",t,f);
  Check(t.m_isEnterCity&&t.m_targetCity==near.GNBJMIDPNMF&&t.Food==0,"asynchronous model startup restores return even after provisions run out");
  foreach(string mode in new[]{"manual","private","battle","reinforcement","follow"}){
   Setup();string target=t.m_targetCity;var path=t.m_listMovePos.ToArray();
   if(mode=="manual")EONGLFEHIGF.EANNGHPLPOJ["local.heroesvow.governor/manual/v1/F/team/"+t.m_id]=-1;
   if(mode=="private")t.m_isPrivate=true;if(mode=="battle")t.m_warInfo=new();if(mode=="reinforcement")t.m_targetWarInfo=new();if(mode=="follow")t.m_responseToPlayer=true;
   Drain("ReturnWatchSteps",t,goal);Check(t.m_targetCity==target&&t.CityMoves==0&&!t.Dismissed,"depleted return does not override "+mode);
   Call("ResetManualOrders");EONGLFEHIGF.EANNGHPLPOJ.Clear();
  }
  Setup();near.AMPFPDCFKML.FCCCAEMCIEL="enemy";Drain("ReturnWatchSteps",t,goal);Check(t.m_targetCity!=near.GNBJMIDPNMF,"captured destination remains rejected");
  Setup();near.Capacity=0;Drain("ReturnWatchSteps",t,goal);Check(t.m_targetCity!=near.GNBJMIDPNMF,"zero food never bypasses city capacity");
  Setup();NavMesh.Blocked=true;Drain("ReturnWatchSteps",t,goal);Check(t.CityMoves==0&&!t.Dismissed,"no fabricated path when native route is unavailable");NavMesh.Blocked=false;
  // Reuse the exact native-dismissal fixture; only provisions differ.
  typeof(Campaign81Tests).GetMethod("Setup",F).Invoke(null,null);
  t=Read<Wo_DeployTeamCtrl>(typeof(Campaign81Tests),"t");home=Read<DPEPLODJFLG>(typeof(Campaign81Tests),"home");
  var goals=Read<IDictionary>(typeof(StrategicSupport),"campaignGoals");goal=goals[t.Pointer];Set("Returning",true);
  t.Food=0;t.Combat=1;home.Capacity=0;t.Position=home.BKBGONADDJA;t.ReturnUnitsOnDismiss=true;
  var unit=t.m_dicDeployArmy["troops"][0];Drain("RecoverCampaign",t,goal);
  Check(t.Dismissed&&!JCCFMNEPIHL.NHMPIFHGAEK.ContainsKey(t.m_id),"zero food no longer blocks native dismissal at a full safe city");
  Check(home.AMPFPDCFKML.PBJLDMLAPFH.Count(x=>x.Pointer==unit.Pointer)==1&&unit.CMHBAAEHCPF==10000,"normal dismissal preserves troop return and counts exactly once");
  typeof(Return137Tests).GetMethod("Setup",F).Invoke(null,new object[]{new[]{1,1,1},new[]{100,100,100}});
  t=Read<Wo_DeployTeamCtrl>(typeof(Return137Tests),"army");home=Read<DPEPLODJFLG>(typeof(Campaign81Tests),"home");f=FDJBDOAONLG.FNILOFPFKJE["F"];
  goals=Read<IDictionary>(typeof(StrategicSupport),"campaignGoals");goal=goals[t.Pointer];Set("Returning",true);t.Food=0;home.Capacity=1;home.AMPFPDCFKML.PBJLDMLAPFH.Clear();men=t.GetSoldierNum(false);
  Drain("ReturnPartitionSteps",t,goal,f);
  var children=JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(a=>a.Pointer!=t.Pointer&&a.m_isEnterCity&&a.m_targetCity==home.GNBJMIDPNMF).ToList();
  Check(children.Count==1&&children[0].Food==0&&children[0].m_deployState==BCLMBKEEEMG.Expedition,"zero-food split group can use a legal single-slot destination");
  Check(t.GetSoldierNum(false)+children.Sum(a=>a.GetSoldierNum(false))==men&&t.Food+children.Sum(a=>a.Food)==0,"zero-food return split conserves soldiers and supplies");
  Call("ResetWork");Call("ResetBattleState");Call("ResetManualOrders");
  Console.WriteLine($"PASS Return156 {checks} depleted-return, staging, startup, capacity and protection regressions; native movement simulated.");
 }
}
