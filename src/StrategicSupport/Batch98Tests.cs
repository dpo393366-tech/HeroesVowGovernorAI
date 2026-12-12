using System;using System.Collections.Generic;using System.Linq;using System.Reflection;
public class GlobalUpdateCtrl {public void Update(){}}
public static class Batch98Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;
 static object Call(string n,params object[] args)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,args);
 static void Check(bool value,string why){checks++;if(!value)throw new Exception("Batch98 "+why);}
 static void Setup()=>typeof(StatecraftTests).GetMethod("Setup",F).Invoke(null,null);
 static BFDKMDIGFBB Add(string id,int kind,int amount=35)=>(BFDKMDIGFBB)typeof(StatecraftTests).GetMethod("Strategy",F).Invoke(null,new object[]{id,kind,amount,0});
 static GCABJCKPBLL Owner=>(GCABJCKPBLL)typeof(StatecraftTests).GetField("f",F).GetValue(null);
 static List<DPEPLODJFLG> Cities=>(List<DPEPLODJFLG>)typeof(StatecraftTests).GetField("cities",F).GetValue(null);
 public static void Run(){
  Setup();var f=Owner;f.LOJDPCMEOKM=200000;
  for(int i=0;i<20;i++)Add("benefit"+i,i%2==0?11:8);
  int committed=0,slices=0;foreach(bool done in (IEnumerable<bool>)Call("StateStrategyBatchSteps",f,Cities,true)){if(done)committed++;slices++;}
  Check(committed==20&&f.HKGEOLGAFPF.Count==20,"twenty pure research/exploration buffs committed in one census batch");Check(f.LOJDPCMEOKM==198000,"all native start costs paid");
  Check(slices<140,"bounded batch does not repeat whole-census twenty times");
  foreach(bool done in (IEnumerable<bool>)Call("StateStrategyBatchSteps",f,Cities,true))Check(!done,"active buffs cannot duplicate");
  Setup();f=Owner;var first=Add("a",11);var second=Add("b",8);f.LOJDPCMEOKM=200000;
  var iter=((IEnumerable<bool>)Call("StateStrategyBatchSteps",f,Cities,true)).GetEnumerator();bool changed=false;int steps=0;
  while(iter.MoveNext()){steps++;if(steps==4){first.DFAKOIJFDKN=true;changed=true;}}
  Check(changed&&f.HKGEOLGAFPF.Any(x=>x.ABFNAABEOGI==second)&&!f.HKGEOLGAFPF.Any(x=>x.ABFNAABEOGI==first),"native ban changed during scan cannot starve later valid choice");iter.Dispose();
  Setup();var city=Cities[0];WorkQueue.InStep=true;WorkQueue.StepToken++;
  var flow=Call("ReadCivicFlow",city);Check(ReferenceEquals(flow,Call("ReadCivicFlow",city)),"civic snapshot shared inside one queue step");
  WorkQueue.StepToken++;Check(!ReferenceEquals(flow,Call("ReadCivicFlow",city)),"snapshot expires at next step, never across frames");
  var population=Call("PopulationSnapshot",city);Check(ReferenceEquals(population,Call("PopulationSnapshot",city)),"population computation reused in current step");
  Call("InvalidatePlanningReads");Check(!ReferenceEquals(population,Call("PopulationSnapshot",city)),"mutation invalidates same-step population snapshot");WorkQueue.InStep=false;
  var q=new WorkQueue();IEnumerable<string> Fault(){if(Environment.TickCount64>=0)throw new Exception("injected");
   yield return "unreachable";
  }
  q.Add("test",()=>Fault().GetEnumerator());q.Pump(20,1,(_,__)=>{},_=>{});Check(!WorkQueue.InStep,"exception releases snapshot scope");
  Setup();var building=new HLPPHMOHLGP{DHNKAJEHIBA=true,NPELFPKLIKE=2,GPLBPOGEPLO=2};
  object[] before={building,false};typeof(StrategicSupport).GetMethod("BeginPlacementAdjacency",F).Invoke(null,before);
  Check(!building.DHNKAJEHIBA,"road requirement disabled inside original predicate");
  Check(building.NPELFPKLIKE==2&&building.GPLBPOGEPLO==2,"footprint remains unchanged");
  Call("EndPlacementAdjacency",building,before[1]);Check(building.DHNKAJEHIBA,"original definition restored even after failed placement");
  var setting=(BepInEx.Configuration.ConfigEntry<bool>)typeof(StrategicSupport).GetField("relaxBuildingAdjacency",F).GetValue(null);setting.Value=false;
  before=new object[]{building,false};typeof(StrategicSupport).GetMethod("BeginPlacementAdjacency",F).Invoke(null,before);Check(building.DHNKAJEHIBA,"disabled option retains native restriction");Call("EndPlacementAdjacency",building,before[1]);setting.Value=true;
  Console.WriteLine($"PASS Batch98 {checks} pure-benefit batching, option changes, cache lifetime and failure checks; native actions mocked.");
 }
}

namespace UnityEngine.EventSystems {public class EventSystem{public void Update(){}}}
public class UI_DeployUI {public class JCFLJFCIGHD{public bool MoveNext()=>false;}}
public class Wo_WorldPlaceCtrl {public void MouseLeftPress(){}}
public class Wo_PassCtrl:Native {public Localized90 m_name;public string m_id,m_belongPower;public void MouseLeftPress(){}}
