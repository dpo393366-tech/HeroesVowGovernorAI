using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
namespace Il2CppInterop.Runtime.InteropTypes.Arrays {
 public class Il2CppReferenceArray<T>:IEnumerable<T> {
  readonly T[] items;public Il2CppReferenceArray(int n){items=new T[n];}public int Length=>items.Length;
  public T this[int i]{get=>items[i];set=>items[i]=value;}
  public static implicit operator T[](Il2CppReferenceArray<T> a)=>a.items;
  public IEnumerator<T> GetEnumerator()=>((IEnumerable<T>)items).GetEnumerator();IEnumerator IEnumerable.GetEnumerator()=>GetEnumerator();
 }
}
public static class City80Tests {
 static int checks;static GCABJCKPBLL f;static List<DPEPLODJFLG> cities;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,a);
 static void Check(bool b,string why){checks++;if(!b)throw new Exception("R80: "+why);}
 static void Setup(params int[] counts){
  new StrategicSupport().Load();AKPDLMELHJO.GLCKKGJNMFO=new();FDJBDOAONLG.FNILOFPFKJE.Clear();JCCFMNEPIHL.NHMPIFHGAEK.Clear();OOAOLFDEOIM.DBFAOPOHEEP.Clear();FDJBDOAONLG.MFIFIONMACH.Clear();FDJBDOAONLG.BJKBMIBJOOD.Clear();
  f=new(){GOFNAOOIJBI="F"};f.FCMJCOGCDFK["gov"]=new(){FCCCAEMCIEL="F"};FDJBDOAONLG.FNILOFPFKJE["F"]=f;cities=new();
  for(int i=0;i<counts.Length;i++){var c=new DPEPLODJFLG{GNBJMIDPNMF="city"+i,Roster=new()};c.AMPFPDCFKML.FCCCAEMCIEL="F";c.AMPFPDCFKML.LDLIJCDHLGO="gov";cities.Add(c);AKPDLMELHJO.GLCKKGJNMFO[c.GNBJMIDPNMF]=c;
   for(int j=0;j<counts[i];j++){var h=new COAEICEFHJA{GNBJMIDPNMF="h"+i+"_"+j,AMPFPDCFKML=new(){GDOGLAMADHM=c.GNBJMIDPNMF,FCCCAEMCIEL="F"}};c.Roster.Add(h);OOAOLFDEOIM.DBFAOPOHEEP[h.GNBJMIDPNMF]=h;}
  }
  foreach(var c in cities)foreach(var other in cities)if(other!=c)c.PPDFGFECLKN.Add(other);Call("Ready");
 }
 static IEnumerable<COAEICEFHJA> Heroes=>OOAOLFDEOIM.DBFAOPOHEEP.Values;
 static IEnumerable<COAEICEFHJA> At(DPEPLODJFLG c)=>Heroes.Where(h=>h.IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.CityMove?h.IPKIALENLGH.ECGCOGKJHGL==c.GNBJMIDPNMF:h.AMPFPDCFKML.GDOGLAMADHM==c.GNBJMIDPNMF);
 static void RunStaff(){foreach(var phase in (IEnumerable<string>)Call("AdministrativeStaffingSteps",f)){} }
 public static void Run(){
  Setup(80,0);RunStaff();Check(At(cities[0]).Count()==40&&At(cities[1]).Count()==40,"80/0 converges to projected40/40 in one assessment, exceeding old12 cap");
  Check(Heroes.Sum(h=>h.MoveCalls)==40&&cities.All(c=>c.AMPFPDCFKML.PBJLDMLAPFH.Count==0),"forty independent native commands require no soldiers");RunStaff();Check(Heroes.Sum(h=>h.MoveCalls)==40,"incoming40 blocks duplicate movement before arrival");
  Setup(60,0,0);RunStaff();Check(cities.All(c=>At(c).Count()==20),"multiple recipients each filled20 without concentrating on first city");
  Setup(80,0);for(int i=0;i<80;i++)cities[0].Roster[i].Ability=Enumerable.Repeat(i<40?90d:30d,14).ToArray();RunStaff();
  for(int d=0;d<14;d++)Check(Math.Abs(At(cities[0]).Average(h=>h.Ability[d])-At(cities[1]).Average(h=>h.Ability[d]))<=3,"batch balances each ability dimension, not just counts");
  Setup(40,0);var onlyExpert=cities[0].Roster[0];onlyExpert.Ability[6]=1000;RunStaff();Check(onlyExpert.MoveCalls==0,"unique outstanding specialist retained across the entire batch");
  Setup(30,0);var research=cities[0].Roster[1];research.IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.Technology;var companion=cities[0].Roster[2];FDJBDOAONLG.MFIFIONMACH.Add(companion.GNBJMIDPNMF);var worker=cities[0].Roster[3];worker.HGJDKKPPEKO.DEDODPGACMI=DOAHFMMBMJC.Manage;
  RunStaff();Check(research.MoveCalls==0&&companion.MoveCalls==0&&worker.MoveCalls==0,"research, actual party and sole civil worker preserved during bulk relocation");
  Setup(1,0);var solo=cities[0].Roster[0];solo.HGJDKKPPEKO.DEDODPGACMI=DOAHFMMBMJC.Military;RunStaff();Check(cities[0].AMPFPDCFKML.BBDPNDGIEFN==solo.GNBJMIDPNMF&&solo.MoveCalls==0,"sole local military worker can become mayor without being moved away");
  Setup(40,0);f.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};JCCFMNEPIHL.NHMPIFHGAEK[1]=new(){m_id=1,m_belongPower="enemy",m_targetCity=cities[0].GNBJMIDPNMF};RunStaff();Check(Heroes.All(h=>h.MoveCalls==0),"attacked source retains officers despite large imbalance");
  Setup(20,0);var scan=((IEnumerable<string>)Call("AdministrativeStaffingSteps",f)).GetEnumerator();bool registryMutated=false,poolMutated=false;
  while(scan.MoveNext()){
   if(scan.Current=="staffing-roster"&&!registryMutated){OOAOLFDEOIM.DBFAOPOHEEP["new-neutral"]=new(){GNBJMIDPNMF="new-neutral",AMPFPDCFKML=new(){FCCCAEMCIEL="other"}};registryMutated=true;}
   if(scan.Current=="relocation-candidate"&&!poolMutated){cities[0].LastNativePool.Clear();poolMutated=true;}
  }scan.Dispose();Check(registryMutated&&poolMutated&&Heroes.Any(h=>h.MoveCalls>0),"registry and shared native candidate list may mutate between yielded frames without aborting staffing");
  Setup(30,0);var missions=new List<COAEICEFHJA>();var pool=new List<(DPEPLODJFLG City,COAEICEFHJA Hero)>();scan=((IEnumerable<string>)Call("StateOfficerSteps",cities,f,pool,missions)).GetEnumerator();bool homeMutated=false;registryMutated=false;
  while(scan.MoveNext()){
   if(scan.Current=="mission-registry"&&!registryMutated){OOAOLFDEOIM.DBFAOPOHEEP["new-neutral"]=new(){GNBJMIDPNMF="new-neutral",AMPFPDCFKML=new(){FCCCAEMCIEL="other"}};registryMutated=true;}
   if(scan.Current=="mission-home"&&!homeMutated){cities[0].Roster.RemoveAt(cities[0].Roster.Count-1);homeMutated=true;}
  }scan.Dispose();Check(homeMutated&&registryMutated,"mission scan tolerates registry and local roster changes across frames");
  Setup(30,0);scan=((IEnumerable<string>)Call("AdministrativeStaffingSteps",f)).GetEnumerator();while(scan.MoveNext()){if(scan.Current=="relocation-commit"){f.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};JCCFMNEPIHL.NHMPIFHGAEK[1]=new(){m_id=1,m_belongPower="enemy",m_targetCity=cities[0].GNBJMIDPNMF};}}
  scan.Dispose();Check(Heroes.Sum(h=>h.MoveCalls)==1,"new attack halfway through batch stops further transfers");
  Console.WriteLine($"PASS R80 {checks} checks; bulk staffing/mutable roster replay native calls mocked, not gameplay or FPS proof.");
 }
}
