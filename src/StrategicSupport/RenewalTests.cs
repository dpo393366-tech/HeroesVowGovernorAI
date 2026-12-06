using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;
public static class RenewalTests {
 static int count;static DPEPLODJFLG c;static GCABJCKPBLL f;static FNAFEMNNBKP d;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,a);
 static void Check(bool b,string n){count++;if(!b)throw new Exception(n);}
 static void Setup(){typeof(MaintenanceTests).GetMethod("Setup",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,null);
  object Field(string n)=>typeof(MaintenanceTests).GetField(n,BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
  c=(DPEPLODJFLG)Field("c");f=(GCABJCKPBLL)Field("f");d=(FNAFEMNNBKP)Field("d");}
 static HLPPHMOHLGP Def(string id,int income=100){var b=new HLPPHMOHLGP{GNBJMIDPNMF=id,GIIPKLLADOL=income,DHNKAJEHIBA=true};OOAOLFDEOIM.NFDNLJELMEC[id]=b;return b;}
 static BKBIKJFPJJC Instance(HLPPHMOHLGP b){var x=new BKBIKJFPJJC{POOICJGIGFM=b,CKACGEEMJAH=d};d.FHEGCDAKJMK.Add(x);return x;}
 static bool Run(){((IDictionary)typeof(StrategicSupport).GetField("next",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null)).Clear();bool result=false;foreach(bool r in (IEnumerable<bool>)Call("RenewalSteps",c,f))result|=r;return result;}
 static HLPPHMOHLGP Goal(){var b=Def("JZ30004",0);b.DEDODPGACMI=BCOOOJIGDJK.Civil;b.CPPMGBHOPKJ=2;c.PBEIPCKOKGL.Add(new(){EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.BuildingNum,KAHEPPKCPJB=b.GNBJMIDPNMF,IBGKPCKJFOG=1}}});return b;}
 static (BKBIKJFPJJC,BKBIKJFPJJC,HLPPHMOHLGP) FullGrid(){Setup();var a=Instance(Def("small-a",10));var b=Instance(Def("small-b",10));Instance(Def("protected-economy",200)).NPPGECGIAKF=1;
  a.POOICJGIGFM.NPELFPKLIKE=a.POOICJGIGFM.GPLBPOGEPLO=b.POOICJGIGFM.NPELFPKLIKE=b.POOICJGIGFM.GPLBPOGEPLO=1;a.GNBJMIDPNMF=1;b.GNBJMIDPNMF=2;
  d.EDGHNCJEOKF=new(){new(){new(){OMILGEBJBJK=1,LJHBEIMGELF=true,CKACGEEMJAH=d},new(){OMILGEBJBJK=2,LJHBEIMGELF=true,CKACGEEMJAH=d}}};a.Cells=new[]{d.EDGHNCJEOKF[0][0]};b.Cells=new[]{d.EDGHNCJEOKF[0][1]};d.NEGGIIOKJCE=2;d.JCFOLLDODEG=1;
  var goal=Goal();goal.GPLBPOGEPLO=1;return(a,b,goal);
 }
 static void ChangeDuringScan(int mode){
  Setup();var low=Instance(Def("low",20));Instance(Def("high",200));var goal=Goal();
  OOAOLFDEOIM.NFDNLJELMEC.Remove("low");OOAOLFDEOIM.NFDNLJELMEC.Remove("high");
  for(int i=0;i<60;i++)d.APOMOHHDBMM.Add(new(){CKACGEEMJAH=d,Occupied=true});
  ((IDictionary)typeof(StrategicSupport).GetField("next",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null)).Clear();
  int cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
  using var scan=((IEnumerable<bool>)Call("RenewalSteps",c,f)).GetEnumerator();
  Check(scan.MoveNext()&&!scan.Current&&scan.MoveNext()&&!scan.Current,"suspend inside a long public plot scan");
  if(mode==0)d.APOMOHHDBMM.Clear();
  if(mode==1)d.APOMOHHDBMM[0]=new(){CKACGEEMJAH=d};
  if(mode==2)c.EDENKMNBOCG.Clear();
  if(mode==3)d.APOMOHHDBMM=new(){new(){CKACGEEMJAH=d}};
  if(mode==4)c.EDENKMNBOCG[0]=new(){JAPMDGNEFOE=c};
  while(scan.MoveNext())Check(!scan.Current,"stale layout cannot commit");
  Check(low.POOICJGIGFM.GNBJMIDPNMF=="low"&&cash==f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB,"interrupted scan keeps building and cash");
  c.EDENKMNBOCG.Clear();c.EDENKMNBOCG.Add(d);d.APOMOHHDBMM.Clear();
  Check(Run()&&low.POOICJGIGFM==goal&&cash-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==goal.EILLIPCJFLD,"next stable scan renews once at exact cost");
 }
 public static void RunAll(){
  for(int mode=0;mode<5;mode++)ChangeDuringScan(mode);
  Setup();var low=Instance(Def("low",20));var high=Instance(Def("high",200));var goal=Goal();goal.TechAllowed=false;
  Check(!Run()&&low.POOICJGIGFM.GNBJMIDPNMF=="low","locked goal must never remove a building");
  goal.TechAllowed=true;FDJBDOAONLG.LFKFFHMDMCI=c;int cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
  Check(Run()&&low.POOICJGIGFM==goal&&high.POOICJGIGFM.GNBJMIDPNMF=="high","loaded full city replaces lowest-value compatible building");
  Check(low.FGJGKGCCBOE()&&d.FHEGCDAKJMK.Count==2&&cash-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==goal.EILLIPCJFLD,"native construction time, occupied site and exact cost retained");
  Check(!Run(),"registered goal not duplicated while under construction");
  Setup();low=Instance(Def("low",20));high=Instance(Def("high",200));goal=Goal();d.APOMOHHDBMM.Add(new(){CKACGEEMJAH=d});Check(!Run(),"empty plot preferred over replacement");
  Setup();low=Instance(Def("low",20));high=Instance(Def("high",200));goal=Goal();goal.GPLBPOGEPLO=1;Check(!Run(),"different footprint cannot use same-parcel replacement");
  Setup();low=Instance(Def("low",20));high=Instance(Def("high",200));goal=Goal();low.NPPGECGIAKF=1;high.NPPGECGIAKF=1;Check(!Run(),"occupied facilities protected");
  Setup();low=Instance(Def("low",20));high=Instance(Def("high",200));goal=Goal();f.HEJGKKKAHMB=10000;c.AMPFPDCFKML.HEJGKKKAHMB=10000;Check(!Run(),"reserve cannot fund destructive replacement");
  Setup();low=Instance(Def("low",20));high=Instance(Def("high",200));goal=Goal();low.ThrowBeforeUpgrade=true;cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;try{Run();}catch{}Check(low.POOICJGIGFM.GNBJMIDPNMF=="low"&&cash==f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB,"precommit failure retains original and refunds");
  low.ThrowBeforeUpgrade=false;low.ThrowAfterUpgrade=true;try{Run();}catch{}Check(low.POOICJGIGFM==goal&&cash-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==goal.EILLIPCJFLD,"postcommit scene error never creates free building");
  Setup();low=Instance(Def("low",20));high=Instance(Def("high",200));goal=Goal();c.PBEIPCKOKGL.Add(new(){Complete=true,EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.BuildingNum,KAHEPPKCPJB="low",IBGKPCKJFOG=1}}});Check(!(bool)Call("RenewalVictim",c,d,low,goal),"achieved count protected");
  Instance(low.POOICJGIGFM);Check((bool)Call("RenewalVictim",c,d,low,goal),"excess duplicate above goal can be replaced");
  Setup();low=Instance(Def("low",20));var better=Def("better",250);Check(Run()&&low.POOICJGIGFM==better,"unlocked more productive building replaces low-output predecessor");
  Setup();var tower=Def("JZ40009",0);tower.DEDODPGACMI=BCOOOJIGDJK.Wall;Check((bool)Call("CanBuild",c,f,tower,10000),"wall weapon admitted to legal placement candidates");Check((int)Call("DefenseShortfall",c,f,tower)==1,"peaceful interior still fills legal wall sockets");
  var border=new DPEPLODJFLG();border.AMPFPDCFKML.FCCCAEMCIEL="enemy";c.PPDFGFECLKN.Add(border);f.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};
  Check((int)Call("DefenseShortfall",c,f,tower)==2,"one hostile border requests two towers");
  var pending=Instance(tower);pending.PNOHAKFCNCM=0;Check((int)Call("DefenseShortfall",c,f,tower)==2,"registered towers do not impose artificial quota");
  var stone=Def("JZ40008",0);stone.DEDODPGACMI=BCOOOJIGDJK.Wall;Check((int)Call("DefenseShortfall",c,f,stone)==2,"hostile border raises stone thrower urgency");
  f.LJLGEILIFKP["enemy"].PAEABACMIMN=EENMIPKGEJO.StopWar;Check((int)Call("DefenseShortfall",c,f,tower)==1,"ceasefire removes urgency but permits wall completion");
  var fixture=FullGrid();cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
  var plans=((IEnumerable)Call("RebuildPlans",c,d,fixture.Item3,false)).Cast<object>().Where(x=>x!=null).ToList();Check(plans.Count>0&&d.EDGHNCJEOKF[0][0].OMILGEBJBJK==1&&d.FHEGCDAKJMK.Count==3,"layout planning never changes live occupancy or buildings");
  Check(Run()&&d.FHEGCDAKJMK.Count==2&&d.FHEGCDAKJMK.Exists(x=>x.POOICJGIGFM==fixture.Item3),"two low-value one-tile buildings become native two-tile goal construction");
  Check(cash-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==fixture.Item3.EILLIPCJFLD,"rebuild pays exact cost with no demolition refund");
  fixture=FullGrid();d.NoRegister=true;cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;try{Run();}catch{}Check(d.FHEGCDAKJMK.Contains(fixture.Item1)&&d.FHEGCDAKJMK.Contains(fixture.Item2)&&d.EDGHNCJEOKF[0][0].OMILGEBJBJK==1&&d.EDGHNCJEOKF[0][1].OMILGEBJBJK==2&&cash==f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB,"failed native registration restores both originals, occupancy and money");
  fixture=FullGrid();d.ThrowAfterRegister=true;cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;Check(Run()&&d.FHEGCDAKJMK.Exists(x=>x.POOICJGIGFM==fixture.Item3)&&cash-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==fixture.Item3.EILLIPCJFLD,"post-registration scene failure retains valid construction and payment");
  fixture=FullGrid();foreach(var q in d.EDGHNCJEOKF[0])q.LJHBEIMGELF=false;Check(!Run()&&d.FHEGCDAKJMK.Count==3,"no legal street parcel means no demolition");
  fixture=FullGrid();fixture.Item2.NPPGECGIAKF=1;Check(!Run()&&d.FHEGCDAKJMK.Count==3,"one protected occupant prevents joined parcel demolition");
  fixture=FullGrid();plans=((IEnumerable)Call("RebuildPlans",c,d,fixture.Item3,false)).Cast<object>().Where(x=>x!=null).ToList();d.EDGHNCJEOKF[0][1].OMILGEBJBJK=999;Check(!(bool)Call("RebuildParcelCurrent",plans[0]),"new parcel occupant invalidates plan before demolition");
  fixture=FullGrid();c.PBEIPCKOKGL.Add(new(){GoalCheck=city=>city.NNJENCFINMD("small-a",false,true).Count>0});cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;try{Run();}catch{}Check(d.FHEGCDAKJMK.Contains(fixture.Item1)&&d.FHEGCDAKJMK.Contains(fixture.Item2)&&!d.FHEGCDAKJMK.Exists(x=>x.POOICJGIGFM==fixture.Item3)&&cash==f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB,"native goal invalidated after registration restores old buildings and payment");
  Setup();low=Instance(Def("low",20));Instance(Def("high",200));goal=Goal();c.MoneyIncome=10000;c.PBEIPCKOKGL.Add(new(){EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.CityMoneyIncome,IBGKPCKJFOG=500}}});Check((bool)Call("RenewalVictim",c,d,low,goal),"large income surplus does not unconditionally protect weakest market");c.MoneyIncome=500;Check(!(bool)Call("RenewalVictim",c,d,low,goal),"income at goal threshold protects needed production");
  Console.WriteLine($"PASS {count} renewal checks; managed native-call stubs, not gameplay");
 }
}
