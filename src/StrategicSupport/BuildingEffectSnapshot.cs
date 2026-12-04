using System;using System.Collections.Generic;using System.Linq;
public sealed partial class StrategicSupport {
 static BuildingEffectsPolicy.Building BuildingProfile(HLPPHMOHLGP b,string district,IEnumerable<GMLKPHPKKOK> cells=null,long instance=0,IEnumerable<BKBIKJFPJJC> neighbours=null){
  var result=new BuildingEffectsPolicy.Building{Id=b.GNBJMIDPNMF,District=district,Instance=instance,Kind=(int)b.CCOHAIABLLP,Special=(int)b.IODOLFOFCNO,
   Money=b.GIIPKLLADOL,Food=b.HEMDOBOJALD,BlockMoney=b.MOLPEOHMOOH,BlockFood=b.MIDGFAILFON,AdjMoney=b.LPMNEFJMLDE,AdjFood=b.PMMKDHBCOPO,StackMoney=b.NNHLKBAIGIC,StackFood=b.FDFMIJBBFHL,
   Tech=b.MILFBNOMBDM,Strategy=b.LOJDPCMEOKM,Explore=b.EMPHMALIFNJ,Recruit=b.EKGPDGMCDPP,Coming=b.FNILJPJCDFK,Scheme=b.LGOPGCEHEMA,Population=b.LLCGDDNJKBC,Commerce=b.NEIBKFDGBHP,Agriculture=b.LKAFCIJDKIM};
  if(cells!=null)foreach(var q in cells){if(q==null)continue;if(!result.Geometry){result.X0=result.X1=q.PLFPDKHCMPL;result.Y0=result.Y1=q.AEEKFKFIIMF;result.Geometry=true;}else{result.X0=Math.Min(result.X0,q.PLFPDKHCMPL);result.X1=Math.Max(result.X1,q.PLFPDKHCMPL);result.Y0=Math.Min(result.Y0,q.AEEKFKFIIMF);result.Y1=Math.Max(result.Y1,q.AEEKFKFIIMF);}}
  if(neighbours!=null)foreach(var n in neighbours)if(n!=null)result.Neighbours.Add(n.Pointer.ToInt64());return result;
 }
 static IEnumerable<GMLKPHPKKOK> BuildingCells(BKBIKJFPJJC x){var cells=x?.FBLLGNLGAND();if(cells!=null)foreach(var q in cells)yield return q;}
 static IEnumerable<BKBIKJFPJJC> BuildingNeighbours(BKBIKJFPJJC x){if(x?.PCEGOLACFBL!=null)foreach(var n in x.PCEGOLACFBL)yield return n;}
 static List<BuildingEffectsPolicy.Building> DistrictEffects(FNAFEMNNBKP d,IEnumerable<BKBIKJFPJJC> omit=null){
  var excluded=omit==null?new HashSet<IntPtr>():new HashSet<IntPtr>(omit.Select(x=>x.Pointer));var result=new List<BuildingEffectsPolicy.Building>();
  if(d?.FHEGCDAKJMK!=null)foreach(var x in d.FHEGCDAKJMK)if(x?.POOICJGIGFM!=null&&!x.NDCPPOJGCEL&&!excluded.Contains(x.Pointer))result.Add(BuildingProfile(x.POOICJGIGFM,d.GNBJMIDPNMF,BuildingCells(x),x.Pointer.ToInt64(),BuildingNeighbours(x)));
  return result;
 }
 static List<BuildingEffectsPolicy.Building> CityEffects(DPEPLODJFLG c){var result=new List<BuildingEffectsPolicy.Building>();if(c.EDENKMNBOCG!=null)foreach(var d in c.EDENKMNBOCG)if(d?.MNDPBCDFIEL==IPLHPBPEJGB.Public)result.AddRange(DistrictEffects(d));return result;}
 static string EffectSignature(HLPPHMOHLGP b)=>$"{b.CCOHAIABLLP}/{b.GIIPKLLADOL}/{b.HEMDOBOJALD}/{b.NEIBKFDGBHP}/{b.LKAFCIJDKIM}/{b.AFNPFKDFJGN}/{b.CPPMGBHOPKJ}/{b.MOLPEOHMOOH:R}/{b.MIDGFAILFON:R}/{b.LPMNEFJMLDE:R}/{b.PMMKDHBCOPO:R}/{b.NNHLKBAIGIC}/{b.FDFMIJBBFHL}/{b.MILFBNOMBDM}/{b.LOJDPCMEOKM}/{b.EMPHMALIFNJ}/{b.EKGPDGMCDPP}/{b.FNILJPJCDFK}/{b.LGOPGCEHEMA}/{b.LLCGDDNJKBC}/{b.IODOLFOFCNO}";
}
