using System;
using System.Collections.Generic;
using System.Reflection;
public partial class HeroRow{public int AOPKMMLKGKP=-1,KPLJDGMHFIM;}
public partial class COAEICEFHJA{
 public static bool RejectMilitary,MilitaryWorking=true; public void AOEDNOECEOP(DOAHFMMBMJC d,bool b){if(d==DOAHFMMBMJC.Military&&RejectMilitary)return;HGJDKKPPEKO.DEDODPGACMI=d;NDCPPOJGCEL=d!=DOAHFMMBMJC.Military||MilitaryWorking;}
 public int FIHCNONLPNM(int n)=>HHGJLBJJKJD();public int FMOKCFKGAKC()=>50;
}
public class UI_OfficialTitleUI:Native{public static implicit operator bool(UI_OfficialTitleUI t)=>t!=null;public static UI_OfficialTitleUI HBPDANLMOMG;public UnityEngine.GameObject gameObject=new();}
public class ANMHPJCDFNJ{public int IEELKJPJMIO,OLKAMLHNDON;public bool BEMMLBIDNLF(COAEICEFHJA h)=>true;}
public static partial class OOAOLFDEOIM{public static List<ANMHPJCDFNJ> LDFIPOMBFEI=new();}
public static class AdministrationTests{
 public static void Run(){
  var type=typeof(StrategicSupport);var instance=new StrategicSupport();instance.Load();
  object Call(string n,params object[] a)=>type.GetMethod(n,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,a);
  void Check(bool ok,string name){if(!ok)throw new Exception(name);}
  var player=new COAEICEFHJA{GNBJMIDPNMF="player",AMPFPDCFKML=new(){FCCCAEMCIEL="P"}};FDJBDOAONLG.MLPIBOOODNN=player;
  FDJBDOAONLG.NAOOFCELAOB="player";var f=new GCABJCKPBLL{GOFNAOOIJBI="P"};var g=new MKDMPIHLAFE{FCCCAEMCIEL="P"};f.FCMJCOGCDFK["AI"]=g;FDJBDOAONLG.FNILOFPFKJE["P"]=f;
  var c=new DPEPLODJFLG{GNBJMIDPNMF="C",AMPFPDCFKML=new(){FCCCAEMCIEL="P",LDLIJCDHLGO="AI",BBDPNDGIEFN="player"}};
  Check(!(bool)Call("ExplicitDelegation",c),"player mayor cannot be overridden by AI governor");
  c.AMPFPDCFKML.LDLIJCDHLGO="player";Check(!(bool)Call("ExplicitDelegation",c),"personal governor preserved");
  c.AMPFPDCFKML.LDLIJCDHLGO="missing";Check(!(bool)Call("ExplicitDelegation",c),"invalid governor rejected");
  c.AMPFPDCFKML.LDLIJCDHLGO="AI";c.AMPFPDCFKML.FCCCAEMCIEL="enemy";Check(!(bool)Call("ExplicitDelegation",c),"wrong owner rejected");
  c.AMPFPDCFKML.FCCCAEMCIEL="P";c.AMPFPDCFKML.BBDPNDGIEFN="";AKPDLMELHJO.GLCKKGJNMFO["C"]=c;
  var workers=new List<COAEICEFHJA>();for(int i=0;i<12;i++)workers.Add(new(){GNBJMIDPNMF="h"+i,AMPFPDCFKML=new(){FCCCAEMCIEL="P",GDOGLAMADHM="C"},NDCPPOJGCEL=true,HGJDKKPPEKO=new(){DEDODPGACMI=DOAHFMMBMJC.Explore}});
  workers[0].IPKIALENLGH.DEDODPGACMI=CGDBHKICJEJ.Technology;workers[1].HGJDKKPPEKO.DEDODPGACMI=DOAHFMMBMJC.Military;workers[2].HGJDKKPPEKO.DEDODPGACMI=DOAHFMMBMJC.Security;
  c.Roster=workers;Call("AssignDomestic",c,f);
  Check(workers[0].IPKIALENLGH.DEDODPGACMI==CGDBHKICJEJ.Technology,"research protected");
  Check(workers[1].HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.Military,"defense protected");
  Check(workers[2].HGJDKKPPEKO.DEDODPGACMI==DOAHFMMBMJC.Security,"security protected");
  int changed=0;for(int i=3;i<workers.Count;i++)if(workers[i].HGJDKKPPEKO.DEDODPGACMI!=DOAHFMMBMJC.Explore)changed++;
  Check(changed>0&&changed<=2,"bounded domestic changes");
  OOAOLFDEOIM.DBFAOPOHEEP.Clear();foreach(var h in workers)OOAOLFDEOIM.DBFAOPOHEEP[h.GNBJMIDPNMF]=h;
  workers[0].AMPFPDCFKML.AOPKMMLKGKP=0;OOAOLFDEOIM.LDFIPOMBFEI=new(){new(),new(),new()};Call("AssignTitles",f);
  Check(workers[0].AMPFPDCFKML.AOPKMMLKGKP==0,"existing title protected");
  var ids=new HashSet<int>();foreach(var h in workers)if(h.AMPFPDCFKML.AOPKMMLKGKP>=0)Check(ids.Add(h.AMPFPDCFKML.AOPKMMLKGKP),"unique title");
  Console.WriteLine("PASS administration delegation, domestic staffing, research/defense preservation and title uniqueness");
 }
}
