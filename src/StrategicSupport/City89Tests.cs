using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
public static class City89Tests
{
    const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;
    static DPEPLODJFLG c;static GCABJCKPBLL f;static FNAFEMNNBKP d;
    static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,args);
    static void Check(bool ok,string why){checks++;if(!ok)throw new Exception("R89 city: "+why);}
    static HLPPHMOHLGP Setup(){
        typeof(CityIntegrationTests).GetMethod("Setup",F).Invoke(null,null);
        c=(DPEPLODJFLG)typeof(CityIntegrationTests).GetField("c",F).GetValue(null);
        f=FDJBDOAONLG.FNILOFPFKJE["F"];d=c.EDENKMNBOCG[0];c.AMPFPDCFKML.PBJLDMLAPFH.Clear();
        var b=new HLPPHMOHLGP{GNBJMIDPNMF="barracks",DEDODPGACMI=BCOOOJIGDJK.Military,OKEJELMFEKC=1,GIIPKLLADOL=0,OMOFNKIGJHG=new[]{2,4,6,8}};
        OOAOLFDEOIM.NFDNLJELMEC[b.GNBJMIDPNMF]=b;
        OOAOLFDEOIM.NFDNLJELMEC["market"]=new(){GNBJMIDPNMF="market",GIIPKLLADOL=100000};return b;
    }
    static Dictionary<string,int> Missing()=>(Dictionary<string,int>)Call("BarracksMissing",c,f);
    static bool Build()=>(bool)Call("BuildBest",c,f);
    static object Revision()=>Call("ReadLayoutRevision",c,f);
    static string Changed(object before)=>(string)before.GetType().GetMethod("Change").Invoke(before,new[]{Revision()});
    public static void Run(){
        Setup();c.AMPFPDCFKML.CJOMACINGIP=0;
        OOAOLFDEOIM.NFDNLJELMEC["farm"]=new(){GNBJMIDPNMF="farm",DEDODPGACMI=BCOOOJIGDJK.Agriculture,HEMDOBOJALD=100000};
        Check(Build()&&d.FHEGCDAKJMK.Last().POOICJGIGFM.GNBJMIDPNMF=="barracks","empty army and food shortage still build barracks first");
        Check(Missing()["barracks"]==1,"unfinished work consumes an allowance");
        Check(Build()&&d.FHEGCDAKJMK.Last().POOICJGIGFM.GNBJMIDPNMF=="barracks"&&Missing().Count==0,"all legal barracks slots registered before other buildings");
        Check(Build()&&d.FHEGCDAKJMK.Last().POOICJGIGFM.GNBJMIDPNMF!="barracks","economic work resumes after allowance committed");
        c.Scale=1;Check(Missing()["barracks"]==2&&Build()&&d.FHEGCDAKJMK.Last().POOICJGIGFM.GNBJMIDPNMF=="barracks","city expansion immediately raises target and restores barracks priority");
        var b=Setup();b.EILLIPCJFLD=2000000;int cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
        Check(!Build()&&d.FHEGCDAKJMK.Count==0&&f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB==cash,"unaffordable required barracks preserves budget instead of buying a cheap market");
        b.TechAllowed=false;Check(Missing().Count==0&&Build(),"locked barracks do not freeze the city");
        b.TechAllowed=true;Check(Missing().Count==1&&Missing()["barracks"]==2,"research unlock makes barracks mandatory");
        b=Setup();b.OMOFNKIGJHG[0]=-1;Check(Missing().Count==0,"unlimited mod building is not an infinite mandatory quota");
        b=Setup();b.FNDHJLOHABN=GHDPIEAINGP.Private;Check(Missing().Count==0,"private estate never becomes a public barracks target");
        b=Setup();d.FHEGCDAKJMK.Add(new(){POOICJGIGFM=new(){GNBJMIDPNMF="barracks2",MLPFGCCJPMJ="barracks"}});Check(Missing()["barracks"]==1,"upgraded barracks count toward base allowance");
        Setup();var revision=Revision();Check(Changed(revision)==null,"unchanged city preserves plan");
        c.Scale++;Check(Changed(revision)=="city-expansion-or-plots","scale change invalidates plan");
        revision=Revision();d.APOMOHHDBMM.Add(new(){CKACGEEMJAH=d});Check(Changed(revision)=="city-expansion-or-plots","new plots invalidate plan even at identical scale");
        revision=Revision();d.APOMOHHDBMM.Reverse();Check(Changed(revision)==null,"enumeration order alone does not trigger replanning");
        revision=Revision();OOAOLFDEOIM.NFDNLJELMEC["barracks"].TechAllowed=false;Check(Changed(revision)=="research-or-building-caps","available catalogue changes invalidate plan");
        revision=Revision();c.PBEIPCKOKGL.Add(new(){EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.BuildingNum,KAHEPPKCPJB="relief",IBGKPCKJFOG=2}}});Check(Changed(revision)=="city-goals","new goal invalidates plan");
        revision=Revision();d.FHEGCDAKJMK.Add(new(){POOICJGIGFM=OOAOLFDEOIM.NFDNLJELMEC["market"]});Check(Changed(revision)=="buildings-changed","external construction invalidates plan");
        Setup();var scan=((IEnumerable<bool>)Call("BuildSteps",c,f)).GetEnumerator();Check(scan.MoveNext(),"building scan yields");c.Scale++;
        bool purchased=false;while(scan.MoveNext())purchased|=scan.Current;Check(!purchased&&d.FHEGCDAKJMK.Count==0,"expansion during scan cancels stale purchase");
        Console.WriteLine($"PASS R89 {checks} barracks-priority, expansion, unlock and stale-plan checks; native calls mocked.");
    }
}
