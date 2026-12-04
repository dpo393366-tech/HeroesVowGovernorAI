using System;
using System.Collections.Generic;
using System.Linq;
public sealed partial class StrategicSupport
{
    static void AuditCityIncome(DPEPLODJFLG city,GCABJCKPBLL faction){foreach(var _ in SafePhases(AuditCityIncomeSteps(city,faction))){} }
    static IEnumerable<string> AuditCityIncomeSteps(DPEPLODJFLG city,GCABJCKPBLL faction)
    {
        if(!Gate("income-audit:"+city.GNBJMIDPNMF,120)||city.EDENKMNBOCG==null)yield break;
        {
            bool Valid()=>CurrentFaction(faction)&&city.AMPFPDCFKML?.FCCCAEMCIEL==faction.GOFNAOOIJBI;
            if(!Valid())yield break;
            int income=TimedAI(faction,"income-native-total",()=>city.ILNNDNOPGGK()),illegal=0;
            yield return "income-total";if(!Valid())yield break;
            if(income<1000000&&!city.GMBCDFMHLLL(FDJBDOAONLG.NAOOFCELAOB)&&!Gate("enemy-income-detail:"+city.GNBJMIDPNMF,600))yield break;long baseMoney=0,baseFood=0;var descriptions=new List<string>();
            foreach(var d in city.EDENKMNBOCG.ToArray()){if(d?.FHEGCDAKJMK==null)continue;
                var counts=new Dictionary<string,int>();long m=0,f=0;double bonus=0;
                foreach(var x in d.FHEGCDAKJMK.ToArray()){yield return "income-building";if(!Valid())yield break;var b=x?.POOICJGIGFM;if(b==null)continue;
                    counts.TryGetValue(b.GNBJMIDPNMF,out int n);counts[b.GNBJMIDPNMF]=n+1;m+=b.GIIPKLLADOL;f+=b.HEMDOBOJALD;bonus+=b.MOLPEOHMOOH;
                    if(d.MNDPBCDFIEL==IPLHPBPEJGB.Public&&b.FNDHJLOHABN==GHDPIEAINGP.Private)illegal++;
                }
                baseMoney+=m;baseFood+=f;yield return "income-block";if(!Valid())yield break;
                int manager=0;if(!string.IsNullOrEmpty(d.IMNNKPGNBBF)&&OOAOLFDEOIM.LFADKEFAPMN(d.IMNNKPGNBBF,out var h)&&h!=null)manager=h.ICJGKAFMGGF(true);
                descriptions.Add($"{d.GNBJMIDPNMF}/{d.MNDPBCDFIEL}:native={d.ILNNDNOPGGK(faction.BJAIOOIOMDF,false)},base={m},food={f},bonus={bonus:F2},commerce={d.FIOEKALDGAE()},manager={manager},buildings=[{string.Join(",",counts.Select(k=>k.Key+"*"+k.Value))}]");
            }
            if(illegal>0||income>=1000000||city.GMBCDFMHLLL(FDJBDOAONLG.NAOOFCELAOB)){
                Note($"income-audit city={city.GNBJMIDPNMF} faction={faction.GOFNAOOIJBI} income={income} directMoney={baseMoney} directFood={baseFood} privateOnlyInPublic={illegal} factionBonus={faction.JIPNKFNDGJD((JEMJDOIFIDC)15,city)} cityBonus={city.NKPGLBHBJNM((CCGHJKKFOFE)12)}");
                foreach(var line in descriptions)Note("income-block city="+city.GNBJMIDPNMF+" "+line);
            }
        }
    }
}
