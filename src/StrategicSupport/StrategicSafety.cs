using System;
using System.Collections.Generic;

public sealed partial class StrategicSupport
{
    // Reserve budgets sum uncommanded troop power. Enemy city Power() includes
    // commander multipliers and must not be compared to that unscaled budget.
    // Already deployed troops are not an additional home-border army.
    static long ReserveCityPower(DPEPLODJFLG city,List<Wo_DeployTeamCtrl> teams){
        return ReservePowerWithRoster(city,AttackReserved(teams));
    }
    static long ReservePowerWithRoster(DPEPLODJFLG city,HashSet<IntPtr> reserved){
        var seen=new HashSet<IntPtr>();long power=0;
        if(city?.AMPFPDCFKML?.PBJLDMLAPFH!=null)foreach(var a in city.AMPFPDCFKML.PBJLDMLAPFH)
            if(a!=null&&a.CMHBAAEHCPF>0&&!reserved.Contains(a.Pointer)&&seen.Add(a.Pointer))power+=Math.Max(0,a.KCDPGJMNHBD());
        return power;
    }
    static long BorderThreat(DPEPLODJFLG city,GCABJCKPBLL faction,List<Wo_DeployTeamCtrl> teams)
        =>BorderThreatWithRoster(city,faction,teams,null);
    static long BorderThreatWithRoster(DPEPLODJFLG city,GCABJCKPBLL faction,List<Wo_DeployTeamCtrl> teams,HashSet<IntPtr> used){
        long danger=0;var seen=new HashSet<string>();
        if(city.PPDFGFECLKN!=null)foreach(var neighbour in city.PPDFGFECLKN){
            if(neighbour?.AMPFPDCFKML==null||!seen.Add(neighbour.GNBJMIDPNMF)||!War(faction,neighbour.AMPFPDCFKML.FCCCAEMCIEL))continue;
            if(!ThreatRoadLength(neighbour,city,neighbour.AMPFPDCFKML.FCCCAEMCIEL,neighbour.BKBGONADDJA,out _,out string why)){if(Gate("border-screen:"+city.GNBJMIDPNMF+":"+neighbour.GNBJMIDPNMF,30))Note($"border-threat-screened city={city.GNBJMIDPNMF} enemyCity={neighbour.GNBJMIDPNMF} reason={why}");continue;}
            danger=Math.Min(int.MaxValue,danger+ReservePowerWithRoster(neighbour,used??=AttackReserved(teams)));
        }
        // Explicit attacks block lending even when the map's city power is stale.
        foreach(var t in teams)if(t&&War(faction,t.m_belongPower)&&(t.m_targetCity==city.GNBJMIDPNMF||t.m_warInfo?.OMPCBHNDCGN?.GNBJMIDPNMF==city.GNBJMIDPNMF))return long.MaxValue;
        return (long)Math.Ceiling(danger*Math.Round(coverage.Value,3));
    }
    static HashSet<string> HomeOfficers(DPEPLODJFLG city,List<Wo_DeployTeamCtrl> teams)
    {
        var home=new HashSet<string>();
        if(city.KMPECJMDLEB!=null)foreach(var h in city.KMPECJMDLEB){
            if(h==null||ManualProtected(h)||(int)h.DEDODPGACMI>1||h.NJGELJHBCOF||h.GNBJMIDPNMF==FDJBDOAONLG.NAOOFCELAOB||h.AMPFPDCFKML?.GDOGLAMADHM!=city.GNBJMIDPNMF
                ||h.AMPFPDCFKML.FCCCAEMCIEL!=city.AMPFPDCFKML.FCCCAEMCIEL
                ||FDJBDOAONLG.MFIFIONMACH?.Contains(h.GNBJMIDPNMF)==true||(h.IPKIALENLGH!=null&&h.IPKIALENLGH.DEDODPGACMI!=CGDBHKICJEJ.None))continue;
            home.Add(h.GNBJMIDPNMF);
        }
        // Subtract deployed officers from the much smaller local set.
        foreach(var t in teams){
            if(home.Count==0)break;
            if(t?.m_listHero!=null)foreach(var h in t.m_listHero)if(h!=null)home.Remove(h.GNBJMIDPNMF);
        }
        return home;
    }
}
