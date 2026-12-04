using System;using System.Collections;using System.Collections.Generic;using System.Reflection;
public static class Options99Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;
 static object Call(string n,params object[] a)=>typeof(StrategicSupport).GetMethod(n,F).Invoke(null,a);
 static T Field<T>(Type t,string n)=>(T)t.GetField(n,F).GetValue(null);
 static void Setup(Type t)=>t.GetMethod("Setup",F).Invoke(null,null);
 static void Check(bool ok,string message){checks++;if(!ok)throw new Exception("Options99: "+message);}
 static void Plan(){var c=Field<DPEPLODJFLG>(typeof(OffensiveTests),"c");var f=Field<GCABJCKPBLL>(typeof(OffensiveTests),"f");foreach(var x in (IEnumerable<string>)Call("OffensiveSteps",c,f,"gov")){} }
 public static void Run(){
  int oldMode=KOGPOGOOCEH.HJNPHCKEEID;bool oldUpgrade=KOGPOGOOCEH.FALDMFNBMLK;string oldPlayer=FDJBDOAONLG.NAOOFCELAOB;
  try {
   Setup(typeof(MaintenanceTests));var c=Field<DPEPLODJFLG>(typeof(MaintenanceTests),"c");var f=Field<GCABJCKPBLL>(typeof(MaintenanceTests),"f");var d=Field<FNAFEMNNBKP>(typeof(MaintenanceTests),"d");
   var a=new HLPPHMOHLGP{GNBJMIDPNMF="base",GIIPKLLADOL=100};var b=new HLPPHMOHLGP{GNBJMIDPNMF="advanced",MLPFGCCJPMJ="base",GIIPKLLADOL=200,GJHNPFMIBAC=30,DMOLOMJCFJH=0};
   OOAOLFDEOIM.NFDNLJELMEC[a.GNBJMIDPNMF]=a;OOAOLFDEOIM.NFDNLJELMEC[b.GNBJMIDPNMF]=b;
   var x=new BKBIKJFPJJC{GNBJMIDPNMF=1,CKACGEEMJAH=d,POOICJGIGFM=a,PNOHAKFCNCM=100,LKIDHIAAKLF=a.LKIDHIAAKLF};d.FHEGCDAKJMK.Add(x);f.LOJDPCMEOKM=1000;f.MILFBNOMBDM=1000;
   FDJBDOAONLG.NAOOFCELAOB="F";KOGPOGOOCEH.FALDMFNBMLK=false;
   Check((string)Call("UpgradeBlock",c,f,x,b)=="native-upgrade-points-disabled","normal upgrade reports explicit native option");
   Check(!(bool)Call("RebuildAllowed",c,f,b),"demolition/rebuild cannot bypass upgrade consent");
   int cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;int points=f.LOJDPCMEOKM;bool invoked=false;
   Check(!(bool)Call("SpendBuilding",c,f,b,(Action)(()=>invoked=true),(Func<bool>)(()=>invoked)),"commit stops a previously planned upgrade");
   Check(!invoked&&points==f.LOJDPCMEOKM&&cash==f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB,"blocked commit neither mutates nor spends");
   b.GJHNPFMIBAC=0;b.DMOLOMJCFJH=30;Check((bool)Call("NativeUpgradePointsBanned",f,b),"native also protects technology points despite shorter UI label");
   b.DMOLOMJCFJH=0;Check(!(bool)Call("NativeUpgradePointsBanned",f,b),"cash-only upgrade still allowed");
   b.GJHNPFMIBAC=30;b.MLPFGCCJPMJ="";Check(!(bool)Call("NativeUpgradePointsBanned",f,b),"new construction is not disabled");b.MLPFGCCJPMJ="base";
   FDJBDOAONLG.NAOOFCELAOB="other";Check(!(bool)Call("NativeUpgradePointsBanned",f,b),"player consent does not block NPC development");FDJBDOAONLG.NAOOFCELAOB="F";
   KOGPOGOOCEH.FALDMFNBMLK=true;
   Check((string)Call("UpgradeBlock",c,f,x,b)==null,"enable option immediately makes real upgrade eligible");
   Check((bool)Call("SpendBuilding",c,f,b,(Action)(()=>x.IIKDACALCJI(b.GNBJMIDPNMF,false)),(Func<bool>)(()=>x.POOICJGIGFM==b)),"enabled option commits actual upgrade path");
   Check(f.LOJDPCMEOKM==points-30&&x.POOICJGIGFM==b,"one successful mutation pays once");
   FDJBDOAONLG.NAOOFCELAOB=oldPlayer;
   KOGPOGOOCEH.HJNPHCKEEID=2;Setup(typeof(OffensiveTests));Plan();c=Field<DPEPLODJFLG>(typeof(OffensiveTests),"c");Check(c.Calls==0,"no-war stops initial custom city attack");
   KOGPOGOOCEH.HJNPHCKEEID=1;Setup(typeof(OffensiveTests));Plan();c=Field<DPEPLODJFLG>(typeof(OffensiveTests),"c");Check(c.Last!=null&&!c.Last.Dismissed,"frequent mode plans attack");
   KOGPOGOOCEH.HJNPHCKEEID=2;Check(!(bool)Call("GuardAttackStart",c.Last)&&c.Last.Dismissed,"option changed during assembly cancels tracked attack");
   KOGPOGOOCEH.HJNPHCKEEID=1;Setup(typeof(OffensiveTests));Plan();c=Field<DPEPLODJFLG>(typeof(OffensiveTests),"c");((IDictionary)typeof(StrategicSupport).GetField("attackOrders",F).GetValue(null)).Clear();KOGPOGOOCEH.HJNPHCKEEID=2;
   Check(!(bool)Call("GuardAttackStart",c.Last)&&c.Last.Dismissed,"restored native assembly respects no-war");
   KOGPOGOOCEH.HJNPHCKEEID=1;Setup(typeof(OffensiveTests));Plan();c=Field<DPEPLODJFLG>(typeof(OffensiveTests),"c");((IDictionary)typeof(StrategicSupport).GetField("attackOrders",F).GetValue(null)).Clear();c.Last.m_responseToPlayer=true;KOGPOGOOCEH.HJNPHCKEEID=2;
   Check((bool)Call("GuardAttackStart",c.Last)&&!c.Last.Dismissed,"explicit player dispatch is not cancelled");
   KOGPOGOOCEH.HJNPHCKEEID=0;double normal=(double)Call("NativeWarFrequencyMargin");KOGPOGOOCEH.HJNPHCKEEID=1;Check(normal-(double)Call("NativeWarFrequencyMargin")>.399,"native normal/frequent power-margin difference retained");
   KOGPOGOOCEH.HJNPHCKEEID=2;
   Emergency88Tests.Run();Camp89Tests.Run();
   typeof(Hunt94Tests).GetMethod("Setup",F).Invoke(null,new object[]{50});typeof(Hunt94Tests).GetMethod("RunHunt",F).Invoke(null,null);
   var hunter=Field<DPEPLODJFLG>(typeof(Hunt94Tests),"source").Last;Check(hunter!=null&&!hunter.Dismissed,"nearby bandit defense still dispatches");
   Check(true,"existing emergency reinforcement, camp relief and bandit cases pass with no-war enabled");
  }finally{KOGPOGOOCEH.HJNPHCKEEID=oldMode;KOGPOGOOCEH.FALDMFNBMLK=oldUpgrade;FDJBDOAONLG.NAOOFCELAOB=oldPlayer;}
  Console.WriteLine($"PASS Options99 {checks} native option scopes, runtime changes, payment and dispatch boundaries; native calls mocked.");
 }
}
