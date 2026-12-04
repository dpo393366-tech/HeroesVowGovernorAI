using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Configuration;

public static class MaintenanceTests
{
    static int tests;static DPEPLODJFLG c;static GCABJCKPBLL f;static FNAFEMNNBKP d;
    static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,args);
    static void Check(bool value,string name){tests++;if(!value)throw new Exception(name);}
    static void Toggle(string name,bool value)=>((ConfigEntry<bool>)typeof(StrategicSupport).GetField(name,BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Value=value;
    static void Tick(){((IDictionary)typeof(StrategicSupport).GetField("next",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Clear();}
    static bool RunCity(){Tick();return (bool)Call("MaintainCity",c,f);}
    static void Setup(){
        new StrategicSupport().Load();AKPDLMELHJO.GLCKKGJNMFO=new();FDJBDOAONLG.FNILOFPFKJE.Clear();FDJBDOAONLG.LFKFFHMDMCI=null;OOAOLFDEOIM.NFDNLJELMEC.Clear();
        f=new(){GOFNAOOIJBI="F",HEJGKKKAHMB=1000000};f.FCMJCOGCDFK["gov"]=new(){FCCCAEMCIEL="F"};FDJBDOAONLG.FNILOFPFKJE["F"]=f;
        c=new(){GNBJMIDPNMF="maintenance-city"};c.AMPFPDCFKML.FCCCAEMCIEL="F";c.AMPFPDCFKML.LDLIJCDHLGO="gov";c.AMPFPDCFKML.HEJGKKKAHMB=100000;
        AKPDLMELHJO.GLCKKGJNMFO[c.GNBJMIDPNMF]=c;d=new(){GNBJMIDPNMF="source",JAPMDGNEFOE=c};c.EDENKMNBOCG.Add(d);Call("Ready");
    }
    static HLPPHMOHLGP Def(string id,int income=100){var b=new HLPPHMOHLGP{GNBJMIDPNMF=id,GIIPKLLADOL=income};OOAOLFDEOIM.NFDNLJELMEC[id]=b;return b;}
    static BKBIKJFPJJC Instance(FNAFEMNNBKP block,HLPPHMOHLGP b){var x=new BKBIKJFPJJC{CKACGEEMJAH=block,POOICJGIGFM=b,GNBJMIDPNMF=block.FHEGCDAKJMK.Count+1};block.FHEGCDAKJMK.Add(x);return x;}
    static BKBIKJFPJJC Layout(){
        var b=Def("market");var old=Instance(d,b);var farm=Def("farm",0);farm.DEDODPGACMI=BCOOOJIGDJK.Agriculture;farm.NPELFPKLIKE=8;Instance(d,farm);
        var other=new FNAFEMNNBKP{GNBJMIDPNMF="target",JAPMDGNEFOE=c,DEDODPGACMI=KDHNDPNBIEG.Commerce};c.EDENKMNBOCG.Add(other);
        var bonus=Def("exchange",0);bonus.MOLPEOHMOOH=1;Instance(other,bonus);other.APOMOHHDBMM.Add(new(){CKACGEEMJAH=other});return old;
    }
    public static void Run(){
        Setup();var x=Instance(d,Def("market"));x.LKIDHIAAKLF=400;long before=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
        Check(RunCity()&&x.LKIDHIAAKLF==650,"repair bounded to quarter health");Check(before-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==38,"proportional repair paid once");
        Check(!(bool)Call("MaintainCity",c,f),"maintenance interval blocks duplicate same tick");
        RunCity();RunCity();Check(x.LKIDHIAAKLF==1000,"repair reaches cap without overshoot");
        Setup();x=Instance(d,Def("market"));x.LKIDHIAAKLF=10;c.Siege=true;Check(!RunCity()&&x.LKIDHIAAKLF==10,"siege blocks repairs");
        c.Siege=false;FDJBDOAONLG.LFKFFHMDMCI=c;Check(RunCity()&&x.LKIDHIAAKLF>10,"loaded delegated city can repair");FDJBDOAONLG.LFKFFHMDMCI=null;c.Player=true;c.HOIIMEELNCK=false;c.AMPFPDCFKML.BBDPNDGIEFN="player";Check(!RunCity(),"player city protected");
        Setup();x=Instance(d,Def("market"));x.NDCPPOJGCEL=true;x.LKIDHIAAKLF=10;Check(!RunCity(),"private building protected");
        Setup();x=Instance(d,Def("market"));x.LKIDHIAAKLF=10;f.HEJGKKKAHMB=10000;c.AMPFPDCFKML.HEJGKKKAHMB=10000;Check(!RunCity()&&x.LKIDHIAAKLF==10,"cannot repair using reserve");
        Setup();x=Instance(d,Def("base"));var up=Def("advanced",200);up.MLPFGCCJPMJ="base";up.EILLIPCJFLD=5000;
        FDJBDOAONLG.LFKFFHMDMCI=c;before=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;Check(RunCity()&&x.POOICJGIGFM==up&&x.FGJGKGCCBOE(),"loaded delegated city upgrade retains native build time");Check(before-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==5000,"upgrade cost once");Check(!RunCity(),"no repeat upgrade during construction");
        Setup();x=Instance(d,Def("base"));up=Def("advanced",200);up.MLPFGCCJPMJ="base";up.TechAllowed=false;Check(!RunCity(),"locked upgrade rejected");up.TechAllowed=true;up.IIHHKPMBCDG="item";up.KJLNBJFGJHO=1;Check(!RunCity(),"item cost not bypassed");
        up.IIHHKPMBCDG=null;up.HEMDOBOJALD=-10;Check(!RunCity(),"upgrade that loses food rejected");up.HEMDOBOJALD=0;x.POOICJGIGFM.MLPFGCCJPMJ="advanced";Check(!RunCity(),"cyclic upgrade data rejected");
        Setup();x=Instance(d,Def("base"));up=Def("advanced",200);up.MLPFGCCJPMJ="base";x.ThrowBeforeUpgrade=true;before=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
        try{RunCity();}catch(TargetInvocationException){}Check(before==f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB,"pre-change failure refunds");
        x.ThrowBeforeUpgrade=false;x.ThrowAfterUpgrade=true;try{RunCity();}catch(TargetInvocationException){}Check(before-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==600,"post-change failure stays paid");
        Setup();x=Layout();before=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;Check(RunCity()&&d.FHEGCDAKJMK.Contains(x)&&c.EDENKMNBOCG[1].FHEGCDAKJMK.Count==2,"relocation builds before removing original");
        Check(!RunCity()&&d.FHEGCDAKJMK.Contains(x)&&c.EDENKMNBOCG[1].FHEGCDAKJMK.Count==2,"unfinished replacement neither removes original nor creates duplicates");
        var replacement=c.EDENKMNBOCG[1].FHEGCDAKJMK[1];replacement.PNOHAKFCNCM=replacement.HBEBOCNGAFE;
        Check(RunCity()&&!d.FHEGCDAKJMK.Contains(x),"completed replacement allows native removal");Check(before-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==600,"relocation charges full build with no demolition money creation");Check(!RunCity(),"stable layout does not oscillate");
        Setup();x=Layout();RunCity();replacement=c.EDENKMNBOCG[1].FHEGCDAKJMK[1];replacement.PNOHAKFCNCM=100;Toggle("demolishBuildings",false);Check(!RunCity()&&d.FHEGCDAKJMK.Contains(x),"demolition option blocks pending retirement");
        Setup();x=Layout();RunCity();replacement=c.EDENKMNBOCG[1].FHEGCDAKJMK[1];replacement.PNOHAKFCNCM=100;c.AMPFPDCFKML.LDLIJCDHLGO="newGov";f.FCMJCOGCDFK["newGov"]=new(){FCCCAEMCIEL="F"};Check(!RunCity()&&d.FHEGCDAKJMK.Contains(x),"ownership changes abandon job safely");
        Setup();x=Layout();RunCity();replacement=c.EDENKMNBOCG[1].FHEGCDAKJMK[1];replacement.PNOHAKFCNCM=100;AKPDLMELHJO.GLCKKGJNMFO=new();Call("Ready");Check(!RunCity()&&d.FHEGCDAKJMK.Contains(x),"reload never infers an old demolition order");
        Setup();x=Layout();c.PBEIPCKOKGL.Add(new(){Complete=true,EIMKHBHMAAJ=new(){new(){DEDODPGACMI=NBEOAEMKHIF.BuildingNum,KAHEPPKCPJB="market",IBGKPCKJFOG=1}}});Check(!RunCity(),"completed building milestone protected");
        Setup();x=Layout();var dependent=Def("needs-market");dependent.EJKGJDFEGKE="market,other";Check(!RunCity(),"prerequisite list protected");
        Setup();x=Layout();c.EDENKMNBOCG[1].NoRegister=true;before=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;Check(!RunCity()&&before==f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB&&d.FHEGCDAKJMK.Contains(x),"failed relocation preserves original and money");
        Check(!MaintenancePolicy.WorthMoving(100,105,1)&&!MaintenancePolicy.WorthMoving(100,200,20000),"marginal and long-payback moves rejected");
        var random=new Random(517);for(int i=0;i<10000;i++){int maximum=random.Next(1,int.MaxValue),hp=random.Next(maximum),price=random.Next(int.MaxValue);int amount=MaintenancePolicy.RepairAmount(hp,maximum),cost=MaintenancePolicy.RepairCost(price,amount,maximum);Check(amount>0&&(long)hp+amount<=maximum&&cost>0&&cost<=Math.Max(1,price),"repair arithmetic invariant");}
        Console.WriteLine($"PASS {tests} building-maintenance checks (native-call stubs and randomized arithmetic; not live gameplay)");
    }
}
