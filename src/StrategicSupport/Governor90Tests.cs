using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
public sealed class Localized90 {public string Text;public string JAKHMPMGKHB()=>Text;}
public enum IJDNELDJAKH {DisasterReduce}
public static class EONGLFEHIGF {public static NativeDict<string,int> EANNGHPLPOJ=new();}
public enum JDIMJKHCJGI {Male,Female}
public static class UI_NotifyUI {public static int Calls;public static void OpenUI(string text,bool a,COAEICEFHJA h,bool b,bool c,object d){Calls++;}}
public partial class BKEDHFGELMK {public int[] NNHNNPFJPMO={10000,20000};}
public partial class DPEPLODJFLG {public int PopularFlow90=300,SecurityFlow90=300,PopulationFlow90=100;
 public int CIFHLCIMNPK(out int a,out int b,out int c,out int d,out int e){a=b=c=d=e=0;return PopularFlow90;}
 public int KDIGHBKAADF(out int a,out int b,out int c,out int d){a=b=c=d=0;return SecurityFlow90;}
 public int MGPMFPAANDA(IJDNELDJAKH kind,string value)=>0;
 public int FAHDGOOFPII()=>PopulationFlow90;public Il2CppSystem.Collections.Generic.List<COAEICEFHJA> MGPAICLDMPP=new();}
public partial class GCABJCKPBLL {
 public void CLFIAEMGKLO(int index){var s=HKGEOLGAFPF[index].ABFNAABEOGI;if(s.HHOMNPNALFD>0)DEADJJAOADM[s.GNBJMIDPNMF]=s.HHOMNPNALFD;HKGEOLGAFPF.RemoveAt(index);}
 public Il2CppSystem.Collections.Generic.List<COAEICEFHJA> Captives90=new();
 public Il2CppSystem.Collections.Generic.List<COAEICEFHJA> DGHDHIGANGA(string faction)=>Captives90;
 public bool BLHPCAMCFFF(COAEICEFHJA h,bool b)=>h!=null&&!h.NJGELJHBCOF;
}
public partial class Wo_DeployTeamCtrl {
 public void SetPosition(UnityEngine.Vector3 p){Position=p;} public bool m_isStatic;public int m_assembleDay,m_startAssembleDay;public List<object> m_listAssemblyCtrl=new(); }
public partial class COAEICEFHJA {
 public static bool PlayerAuthority94=true;public bool BBGAPBMGDPL()=>PlayerAuthority94&&!NJGELJHBCOF&&IPKIALENLGH?.DEDODPGACMI==CGDBHKICJEJ.None;
 public JDIMJKHCJGI IEPIBONNOID;public bool RecruitFail90;
 public static Action<COAEICEFHJA,string> RecruitCallback104;
 public void OBCHIOKMFME(string target,bool a,bool b,bool c){if(RecruitCallback104!=null){RecruitCallback104(this,target);return;}if(RecruitFail90)return;IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.StartRecruit;IPKIALENLGH.CCGJKEPPCCN=target;}
}
public static class Governor90Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,args);
 static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("R90: "+why);}
 public static void Run(){
  foreach(int size in new[]{0,1,2,4,6}){
   var cells=Enumerable.Range(0,size).Select(_=>new GMLKPHPKKOK()).ToArray();
   var storage=(GMLKPHPKKOK[])Call("ParcelStorage",(object)cells);
   Check(storage.Length>=4&&storage.Take(size).SequenceEqual(cells),"native pool capacity and all actual cells preserved");
   var plot=new KCAOHCMKIMB{EDGHNCJEOKF=cells};Call("RepairParcelStorage",plot);
   Check(plot.EDGHNCJEOKF.Length>=4&&plot.EDGHNCJEOKF.Take(size).SequenceEqual(cells),"short recycled plot repaired before native 2x2 write");
   for(int i=0;i<4;i++)plot.EDGHNCJEOKF[i]=new();
  }
  Check((int)Call("CapacityJourneyDays",400d,2d,10d)==20,"army route converted to days rather than personal travel cap");
  Check((int)Call("CapacityJourneyDays",2000d,2d,10d)==100,"journeys above 90 days assessed by provisions, not called missing routes");
  Check((int)Call("CapacityJourneyDays",1d,2d,10d)==1,"short valid route needs at least one day");
  foreach(var bad in new[]{0d,-1d,double.NaN,double.PositiveInfinity})Check((int)Call("CapacityJourneyDays",100d,bad,10d)==-1,"invalid army speed never creates a free journey");
  Console.WriteLine($"PASS R90 {checks} parcel-pool regression checks; native calls mocked.");
 }
}

public partial class Wo_DeployTeamCtrl {

 public static int SplitCalls137;
 public static bool DirtySplit95;
 static int splitId90=1000000;
 public Wo_DeployTeamCtrl GenDivideTeam(int budget){
  SplitCalls137++;
  if(m_listHero.Count<2)return null;
  var sorted=new Il2CppSystem.Collections.Generic.List<COAEICEFHJA>();foreach(var h in m_listHero)sorted.Add(h);JGPEBEJLCDM.FNBBFKOOCLE(ref sorted,0,sorted.Count-1);var candidates=sorted.AsEnumerable().Reverse().ToList();
  var picked=new System.Collections.Generic.List<COAEICEFHJA>();int power=0;
  foreach(var h in candidates){int p=m_dicDeployArmy[h.GNBJMIDPNMF].Sum(a=>a.KCDPGJMNHBD());if(power+p>=budget*1.1)break;picked.Add(h);power+=p;}
  if(picked.Count==0||picked.Count>=m_listHero.Count)return null;
  int total=GetSoldierNum(false);var child=new Wo_DeployTeamCtrl{m_id=++splitId90,m_belongPower=m_belongPower,m_belongGroup=m_belongGroup,m_assembleCity=m_assembleCity,Position=Position,Combat=power};
  foreach(var h in picked){child.m_listHero.Add(h);child.m_dicDeployArmy[h.GNBJMIDPNMF]=m_dicDeployArmy[h.GNBJMIDPNMF];m_dicDeployArmy.Remove(h.GNBJMIDPNMF);m_listHero.Remove(h);}
  child.Food=(int)((long)Food*child.GetSoldierNum(false)/total);Food-=child.Food;Combat-=power;JCCFMNEPIHL.NHMPIFHGAEK[child.m_id]=child;
  if(DirtySplit95){child.MissingCampVisual=true;child.m_deployState=BCLMBKEEEMG.Expedition;child.m_mergeTarget=this;child.m_attackTarget=this;child.m_tmpTargetCity="pooled-old-target";child.m_targetCamp="old-camp";child.m_isStarting=true;child.m_responseToPlayer=true;}
  return child;
 }
 public void MergeToTeam(Wo_DeployTeamCtrl target){foreach(var h in m_listHero)target.m_listHero.Add(h);foreach(var kv in m_dicDeployArmy)target.m_dicDeployArmy[kv.Key]=kv.Value;target.Food+=Food;target.Combat+=Combat;Food=0;m_listHero.Clear();m_dicDeployArmy.Clear();JCCFMNEPIHL.NHMPIFHGAEK.Remove(m_id);}
}
public partial class COAEICEFHJA {public int? SplitOrder137;}
public partial class KABCPBBBEHB {public int KCDPGJMNHBD(COAEICEFHJA hero,bool first)=>KCDPGJMNHBD();}
public static partial class JGPEBEJLCDM {
 public static void FNBBFKOOCLE(ref Il2CppSystem.Collections.Generic.List<COAEICEFHJA> heroes,int start,int end){
  // Controllable native ordering boundary. Production uses the game's own
  // hero sorter; it does not assume ordering by group combat power.
  var ordered=heroes.OrderByDescending(h=>h.SplitOrder137??JCCFMNEPIHL.NHMPIFHGAEK.Values.Where(t=>t.m_listHero.Contains(h)&&t.m_dicDeployArmy.ContainsKey(h.GNBJMIDPNMF)).Select(t=>t.m_dicDeployArmy[h.GNBJMIDPNMF].Sum(a=>a.KCDPGJMNHBD())).FirstOrDefault()).ToArray();
  heroes.Clear();foreach(var h in ordered)heroes.Add(h);
 }
}
