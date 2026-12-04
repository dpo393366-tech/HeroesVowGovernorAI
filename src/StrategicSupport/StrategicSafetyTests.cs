using System;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Collections;
public class PKFFMIMDFAH:Native{public string GNBJMIDPNMF;public int IMHLPCCPBIP,CICCNAGHHAH=1000,CKEBJPNDEAM=50;public float APKKCGCMNKH=1,PECIKPJPCCL=1;}
public partial class DPEPLODJFLG{public List<PKFFMIMDFAH> Recruitable=new();public List<PKFFMIMDFAH>DEKNPBJPJNL(bool caps)=>Recruitable;}
public static class StrategicSafetyTests
{
    static int count;static DPEPLODJFLG c;static GCABJCKPBLL f;
    static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
    static void Check(bool ok,string message){count++;if(!ok)throw new Exception(message);}
    static void Setup(){new StrategicSupport().Load();AKPDLMELHJO.GLCKKGJNMFO=new();JCCFMNEPIHL.NHMPIFHGAEK.Clear();FDJBDOAONLG.FNILOFPFKJE.Clear();FDJBDOAONLG.BJKBMIBJOOD.Clear();FDJBDOAONLG.MFIFIONMACH.Clear();
        f=new(){GOFNAOOIJBI="F",HEJGKKKAHMB=1000000};f.FCMJCOGCDFK["gov"]=new(){FCCCAEMCIEL="F"};f.LJLGEILIFKP["enemy"]=new(){PAEABACMIMN=EENMIPKGEJO.War};FDJBDOAONLG.FNILOFPFKJE["F"]=f;
        c=new(){GNBJMIDPNMF="border"};c.AMPFPDCFKML.FCCCAEMCIEL="F";c.AMPFPDCFKML.LDLIJCDHLGO="gov";c.AMPFPDCFKML.HEJGKKKAHMB=100000;AKPDLMELHJO.GLCKKGJNMFO[c.GNBJMIDPNMF]=c;
        for(int i=0;i<10;i++)c.AMPFPDCFKML.PBJLDMLAPFH.Add(new());Call("Ready");
    }
    static Wo_DeployTeamCtrl Generate(List<Wo_DeployTeamCtrl> teams=null,HashSet<IntPtr> reserved=null)=>(Wo_DeployTeamCtrl)Call("GenerateSupport",c,4000,teams??new(),reserved??new());
    static DPEPLODJFLG Enemy(int power){var e=new DPEPLODJFLG{GNBJMIDPNMF="enemy"+c.PPDFGFECLKN.Count,Power=power};e.AMPFPDCFKML.FCCCAEMCIEL="enemy";e.AMPFPDCFKML.PBJLDMLAPFH.Add(new(){CombatValue=power,CMHBAAEHCPF=Math.Max(1,power)});c.PPDFGFECLKN.Add(e);return e;}
    static PKFFMIMDFAH Quality(PKFFMIMDFAH original){object[] args={c,original};Call("ChooseRecruitQuality",args);return (PKFFMIMDFAH)args[1];}
    public static void Run(){
        Setup();var elite=c.AMPFPDCFKML.PBJLDMLAPFH[0];elite.CombatValue=12000;var team=Generate();
        Check(team!=null&&!team.m_dicDeployArmy.Values.SelectMany(v=>v).Contains(elite),"60 percent headcount cannot export most combat strength");
        Setup();Enemy(8000);Check(Generate()==null,"unattacked but exposed second front cannot lend below threat floor");
        Setup();Enemy(3000);Enemy(3000);team=Generate();Check(team!=null&&team.GetSoldierNum(false)<=2000,"two hostile borders combine their threat");
        Setup();team=Generate();Check(team!=null,"first support can use surplus");
        var reserved=team.m_dicDeployArmy.Values.SelectMany(v=>v).Select(a=>a.Pointer).ToHashSet();
        Check(Generate(new(){team},reserved)==null,"second simultaneous request cannot export troops already counted as departed or exhaust remaining guard");
        Enemy(9000);Check(Generate(new(){team},reserved)==null,"new hostile border blocks additional lending after first departure");
        Setup();var neighbour=Enemy(90000);f.LJLGEILIFKP["enemy"].PAEABACMIMN=EENMIPKGEJO.Ally;Check(Generate()!=null,"allied neighbour is not treated as hostile");
        Setup();c.HomeOfficerCount=2;Check(Generate()==null,"last two officers retained");
        Setup();c.HomeOfficerCount=3;team=Generate();Check(team!=null&&team.m_listHero.Count==1,"third officer can lead surplus support");
        Setup();var away=new Wo_DeployTeamCtrl{m_belongPower="F",m_assembleCity="other"};away.m_listHero.Add(c.KMPECJMDLEB[0]);team=Generate(new(){away});Check(team!=null&&team.m_listHero.All(h=>h.GNBJMIDPNMF!=away.m_listHero[0].GNBJMIDPNMF),"native candidate filter skips deployed officer and selects available alternate");
        Setup();var attack=new Wo_DeployTeamCtrl{m_belongPower="enemy",m_targetCity=c.GNBJMIDPNMF};Check(Generate(new(){attack})==null,"active attack blocks lending even without neighbour data");
        Setup();var basic=new PKFFMIMDFAH{GNBJMIDPNMF="basic-cavalry",IMHLPCCPBIP=2};var tiger=new PKFFMIMDFAH{GNBJMIDPNMF="11702",IMHLPCCPBIP=2,APKKCGCMNKH=3.6f,CICCNAGHHAH=5000,CKEBJPNDEAM=200};var archer=new PKFFMIMDFAH{GNBJMIDPNMF="12702",IMHLPCCPBIP=3,APKKCGCMNKH=3.2f,CICCNAGHHAH=5000,CKEBJPNDEAM=200};c.Recruitable.AddRange(new[]{basic,tiger,archer});
        Check(Quality(basic)==tiger,"unlocked affordable Tiger-Leopard cavalry preferred in cavalry role");
        var basicArcher=new PKFFMIMDFAH{GNBJMIDPNMF="archer",IMHLPCCPBIP=3};Check(Quality(basicArcher)==archer,"unlocked Unmatched Flying Army preferred in ranged role");
        c.Recruitable.Remove(tiger);Check(Quality(basic)==basic,"unavailable or capped elite not force-unlocked");c.Recruitable.Add(tiger);
        c.AMPFPDCFKML.HEJGKKKAHMB=12000;Check(Quality(basic)==basic,"elite spending cannot consume local operating reserve");
        c.AMPFPDCFKML.HEJGKKKAHMB=100000;tiger.PECIKPJPCCL=2;Check(Quality(basic)==basic,"extra food burden not forced");tiger.PECIKPJPCCL=1;
        c.AMPFPDCFKML.CJOMACINGIP=1;Check(Quality(basic)==basic,"food emergency retains native recruitment");
        c.AMPFPDCFKML.CJOMACINGIP=10000000;c.Player=true;c.HOIIMEELNCK=false;c.AMPFPDCFKML.BBDPNDGIEFN="player";Check(Quality(basic)==basic,"player-managed recruitment unchanged");
        Setup();c.HomeOfficerCount=10;var dest=new DPEPLODJFLG{GNBJMIDPNMF="thin",HomeOfficerCount=0};dest.AMPFPDCFKML.FCCCAEMCIEL="F";dest.AMPFPDCFKML.LDLIJCDHLGO="gov";c.PPDFGFECLKN.Add(dest);
        Check((bool)Call("BalanceGarrison",c)&&c.Last.m_targetCity=="thin"&&c.Last.GetSoldierNum(false)==1000&&c.Last.m_listHero.Count==1,"one real unit and commander sent to understaffed city");
        Check(!(bool)Call("BalanceGarrison",c),"balance check cooldown prevents immediate repeat");
        Setup();c.HomeOfficerCount=10;dest=new(){GNBJMIDPNMF="full",HomeOfficerCount=8};dest.AMPFPDCFKML.FCCCAEMCIEL="F";dest.AMPFPDCFKML.LDLIJCDHLGO="gov";c.PPDFGFECLKN.Add(dest);Check(!(bool)Call("BalanceGarrison",c),"already staffed city cannot attract more officers");
        Setup();c.HomeOfficerCount=10;dest=new(){GNBJMIDPNMF="thin",HomeOfficerCount=0};dest.AMPFPDCFKML.FCCCAEMCIEL="F";dest.AMPFPDCFKML.LDLIJCDHLGO="gov";c.PPDFGFECLKN.Add(dest);var incoming=new Wo_DeployTeamCtrl{m_targetCity="thin",m_belongPower="F"};for(int k=0;k<10;k++)incoming.m_listHero.Add(new(){GNBJMIDPNMF="inbound"+k});JCCFMNEPIHL.NHMPIFHGAEK[1]=incoming;Check(!(bool)Call("BalanceGarrison",c),"incoming commanders reserve destination demand");
        Setup();c.HomeOfficerCount=10;Enemy(20000);dest=new(){GNBJMIDPNMF="thin",HomeOfficerCount=0};dest.AMPFPDCFKML.FCCCAEMCIEL="F";dest.AMPFPDCFKML.LDLIJCDHLGO="gov";c.PPDFGFECLKN.Add(dest);Check(!(bool)Call("BalanceGarrison",c),"officer balancing cannot empty exposed front");
        Setup();c.HomeOfficerCount=10;dest=new(){GNBJMIDPNMF="thin",HomeOfficerCount=0};dest.AMPFPDCFKML.FCCCAEMCIEL="F";dest.AMPFPDCFKML.LDLIJCDHLGO="gov";c.PPDFGFECLKN.Add(dest);c.PathBlocked=true;Check(!(bool)Call("BalanceGarrison",c)&&c.Last.Dismissed,"blocked travel safely cancelled");
        var rng=new Random(813);for(int n=0;n<500;n++){Setup();int danger=rng.Next(0,12000);Enemy(danger);var sent=Generate();if(sent!=null){long remaining=c.AMPFPDCFKML.PBJLDMLAPFH.Sum(a=>a.KCDPGJMNHBD())-sent.m_dicDeployArmy.Values.SelectMany(v=>v).Sum(a=>a.KCDPGJMNHBD());Check(remaining>=Math.Ceiling(danger*1.2)&&remaining>=6000,"random border reserve invariant");}else Check(true,"unsafe support refused");}
        Setup();c.HomeOfficerCount=30;while(c.AMPFPDCFKML.PBJLDMLAPFH.Count<30)c.AMPFPDCFKML.PBJLDMLAPFH.Add(new());
        var cities=new List<DPEPLODJFLG>{c};for(int k=0;k<3;k++){dest=new(){GNBJMIDPNMF="district"+k,HomeOfficerCount=0};dest.AMPFPDCFKML.FCCCAEMCIEL="F";dest.AMPFPDCFKML.LDLIJCDHLGO="gov";cities.Add(dest);}
        foreach(var city in cities)city.PPDFGFECLKN=cities.Where(x=>x!=city).ToList();
        int moves=0;for(int tick=0;tick<60;tick++){
            ((IDictionary)typeof(StrategicSupport).GetField("next",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null)).Clear();
            foreach(var source in cities.OrderByDescending(x=>x.HomeOfficerCount).ToArray()){
                if(!(bool)Call("BalanceGarrison",source))continue;moves++;var dispatched=source.Last;var destination=cities.Single(x=>x.GNBJMIDPNMF==dispatched.m_targetCity);
                source.HomeOfficerCount--;destination.HomeOfficerCount++;
                foreach(var a in dispatched.m_dicDeployArmy.Values.SelectMany(v=>v)){source.AMPFPDCFKML.PBJLDMLAPFH.Remove(a);destination.AMPFPDCFKML.PBJLDMLAPFH.Add(a);}
                JCCFMNEPIHL.NHMPIFHGAEK.Clear();
            }
            Check(cities.Sum(x=>x.HomeOfficerCount)==30&&cities.Sum(x=>x.AMPFPDCFKML.PBJLDMLAPFH.Count)==30,"long-run redistribution conserves officers and troops");
        }
        Check(cities.Max(x=>x.HomeOfficerCount)-cities.Min(x=>x.HomeOfficerCount)<=3&&moves<=25,"concentration converges without endless shuttling");
        Console.WriteLine("Simulated completed-travel distribution [30,0,0,0] -> ["+string.Join(",",cities.Select(x=>x.HomeOfficerCount))+$"], moves={moves}, 60 rounds; fixture only.");
        Console.WriteLine($"PASS {count} strategic safety/elite recruitment checks (stubs; no live campaign claim)");
    }
}
