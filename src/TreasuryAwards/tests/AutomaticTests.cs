using System;
using System.Linq;
using System.Collections.Generic;
public class MockPlugin{public MockPlugin Log=>this;public void LogError(object e){Console.WriteLine(e);}}
public partial class UI_RewardUI{public static UI_RewardUI m_UI;public static bool m_isDragging;public Go gameObject=new();public static implicit operator bool(UI_RewardUI x)=>x!=null;}
public partial class Go{public bool activeInHierarchy=>activeSelf;}
public partial class COAEICEFHJA{public bool NJGELJHBCOF;public bool MNGCFDBKBBH=>!instant;public void MIJIGPGEHJM(string id){instant=false;given.Add(id);}}
public partial class BLMMJJOKCIG{
 static int serial;public IntPtr Pointer=new(++serial);
 public static BLMMJJOKCIG ALDDOHJIKJL(string id,int n,bool a,bool b,float f)=>new(){GNBJMIDPNMF=id,CCEPLGKOGKF=n};public void Recycle(){}
}
public partial class GCABJCKPBLL{
 public Il2CppSystem.Collections.Generic.List<BLMMJJOKCIG> NIJKHODDONC=new(),IEIDLMDKKDB=new(),DMELBKPPPME=new(),EGBIOLGCLOK=new(),NKENLNNLNEN=new(),AFDLNNJIONG=new(),BCKBIDGPHGN=new(),GCFDEFPNJLN=new(),MGIKAKBHDMH=new(),MMAJGHAFJCK=new(),CHBKEKCCGGF=new();
 public Dictionary<string,Il2CppSystem.Collections.Generic.List<BLMMJJOKCIG>> BMFNBENJNCO=new();
}
public static class AutomaticTests{
 public static void Run(){
  int assertions=0;void Check(bool b,string name){assertions++;if(!b)throw new Exception(name);}
  UI_HeroListInfoUI.JMJLHEIKDOE.Clear();UI_RewardUI.KMPECJMDLEB.Clear();EONGLFEHIGF.EANNGHPLPOJ.Clear();
  OOAOLFDEOIM.BNBJHCBIEDF.Clear();OOAOLFDEOIM.MGMCNFJEJBA.Clear();
  var f=new GCABJCKPBLL();var city=new DPEPLODJFLG();f.cities.Add(city);
  var p=new COAEICEFHJA{Pointer=100,GNBJMIDPNMF="player",AMPFPDCFKML=new(){FCCCAEMCIEL="mine"}};FDJBDOAONLG.MLPIBOOODNN=p;city.list.Add(p);
  for(int i=0;i<10;i++)city.list.Add(new(){Pointer=i+1,stat=100-i,GNBJMIDPNMF="h"+i,AMPFPDCFKML=new(){FCCCAEMCIEL="mine"}});
  var row=new BLMMJJOKCIG{GNBJMIDPNMF="gift",CCEPLGKOGKF=1000,price=10};f.NIJKHODDONC.Add(row);
  TreasuryAwards.RecipientPercent.Value=20;string result=TreasuryAwards.RunAutomatic(f);
  Check(result.Contains("percent=20")&&result.Contains("recipients=2"),"live 20% read");
  Check(f.BMFNBENJNCO.Count==2&&row.CCEPLGKOGKF==992,"2 recipients x (instant+3 monthly), conservation");
  Check(p.given.Count==0,"player excluded");
  TreasuryAwards.RecipientPercent.Value=80;result=TreasuryAwards.RunAutomatic(f);
  Check(result.Contains("percent=80")&&result.Contains("recipients=8"),"80% next invocation without reload");
  Check(f.BMFNBENJNCO.Count==8&&row.CCEPLGKOGKF==968,"only newly eligible recipients get stock");
  TreasuryAwards.RecipientPercent.Value=10;result=TreasuryAwards.RunAutomatic(f);Check(result.Contains("recipients=1"),"lowered setting respected immediately");
  Check(row.CCEPLGKOGKF==968,"full queues and instant flags prevent duplicates");
  Check(f.BMFNBENJNCO.Values.All(q=>q.Count==3),"monthly cap");
  UI_RewardUI.m_UI=new();UI_RewardUI.m_UI.gameObject.activeSelf=true;
  Check(TreasuryAwards.RunAutomatic(f).Contains("manual-reward-screen"),"manual editing protected");UI_RewardUI.m_UI=null;
  f.GOFNAOOIJBI="other";Check(TreasuryAwards.RunAutomatic(f).Contains("owner"),"foreign treasury rejected");f.GOFNAOOIJBI="mine";
  // Exhaust one-item stock at the instant boundary: never use a recycled row twice.
  f.NIJKHODDONC.Clear();f.NIJKHODDONC.Add(new(){GNBJMIDPNMF="last",CCEPLGKOGKF=1});
  foreach(var h in city.list)h.instant=true;f.BMFNBENJNCO.Clear();EONGLFEHIGF.EANNGHPLPOJ.Clear();TreasuryAwards.RecipientPercent.Value=100;
  Check(TreasuryAwards.RunAutomatic(f).Contains("granted=1"),"last item exactly once");Check(f.NIJKHODDONC.Count==0,"empty source removed");
  // Scoped callers filter before ranking/percentage, and again before every debit.
  f.NIJKHODDONC.Clear();row=new(){GNBJMIDPNMF="scoped",CCEPLGKOGKF=1000,price=10};f.NIJKHODDONC.Add(row);
  foreach(var h in city.list){h.instant=true;h.given.Clear();}f.BMFNBENJNCO.Clear();EONGLFEHIGF.EANNGHPLPOJ.Clear();
  Check(TreasuryAwards.RunScopedAutomatic(f,h=>false).Contains("recipients=0")&&row.CCEPLGKOGKF==1000,"no assigned recipient leaves treasury untouched");
  TreasuryAwards.RecipientPercent.Value=50;result=TreasuryAwards.RunScopedAutomatic(f,h=>h.GNBJMIDPNMF=="h8"||h.GNBJMIDPNMF=="h9");
  Check(result.Contains("recipients=1")&&f.BMFNBENJNCO.Count==1&&f.BMFNBENJNCO.ContainsKey("h8"),"percentage computed on appointed officers; higher-scoring unassigned officers excluded");
  Check(city.list.Where(h=>h.GNBJMIDPNMF!="h8").All(h=>h.given.Count==0)&&row.CCEPLGKOGKF==996,"only scoped officer receives exactly four items");
  foreach(var h in city.list){h.instant=true;h.given.Clear();}f.BMFNBENJNCO.Clear();EONGLFEHIGF.EANNGHPLPOJ.Clear();TreasuryAwards.RecipientPercent.Value=100;
  bool eligible=true,revoked=false;int stockBefore=row.CCEPLGKOGKF;
  foreach(var phase in TreasuryAwards.RunScopedAutomaticSteps(f,h=>eligible))if(phase=="treasury-match"){eligible=false;revoked=true;}
  Check(revoked&&row.CCEPLGKOGKF==stockBefore&&f.BMFNBENJNCO.Count==0&&city.list.All(h=>h.given.Count==0),"revocation after ranking before debit cancels all grants");
  Console.WriteLine($"PASS automatic treasury {assertions} checks: live option changes, conservation, monthly cap, owner/UI protection");
 }
}
