using System;
using System.Collections.Generic;
public sealed partial class StrategicSupport {
 static List<(BLMMJJOKCIG Row,Il2CppSystem.Collections.Generic.List<BLMMJJOKCIG> Stock)> MaterialRows(GCABJCKPBLL f,string id){
  var rows=new List<(BLMMJJOKCIG,Il2CppSystem.Collections.Generic.List<BLMMJJOKCIG>)>();var seen=new HashSet<IntPtr>();
  foreach(var list in new[]{f.NIJKHODDONC,f.IEIDLMDKKDB,f.DMELBKPPPME,f.EGBIOLGCLOK,f.NKENLNNLNEN,f.AFDLNNJIONG,f.BCKBIDGPHGN,f.GCFDEFPNJLN,f.MGIKAKBHDMH,f.MMAJGHAFJCK,f.CHBKEKCCGGF}){
   if(list==null)continue;foreach(var row in list)if(row!=null&&row.GNBJMIDPNMF==id&&row.CCEPLGKOGKF>0&&seen.Add(row.Pointer))rows.Add((row,list));
  }return rows;
 }
 // The base public-city upgrade path pays cash/tech/strategy, not the
 // private-estate renovation book. Keep other mod material costs intact.
 static bool PrivateRenovationBook(HLPPHMOHLGP b)=>b.FNDHJLOHABN!=GHDPIEAINGP.Private&&!string.IsNullOrEmpty(b.MLPFGCCJPMJ)&&b.IIHHKPMBCDG=="XHP1000109";
 static bool HasMaterials(GCABJCKPBLL f,HLPPHMOHLGP b){
  if(b.KJLNBJFGJHO<0)return false;if(PrivateRenovationBook(b)||string.IsNullOrEmpty(b.IIHHKPMBCDG)||b.KJLNBJFGJHO==0)return true;
  long count=0;foreach(var item in MaterialRows(f,b.IIHHKPMBCDG))count+=item.Row.CCEPLGKOGKF;return count>=b.KJLNBJFGJHO;
 }
 sealed class MaterialPayment:IDisposable {
  internal readonly List<(BLMMJJOKCIG Row,int Count,Il2CppSystem.Collections.Generic.List<BLMMJJOKCIG> Stock)> Rows=new();internal bool Committed;
  public void Dispose(){foreach(var v in Rows){if(!Committed)v.Row.CCEPLGKOGKF=v.Count;else if(v.Row.CCEPLGKOGKF==0)v.Stock.Remove(v.Row);}Rows.Clear();}
 }
 static MaterialPayment PayMaterials(GCABJCKPBLL f,HLPPHMOHLGP b){
  if(!HasMaterials(f,b))return null;var payment=new MaterialPayment();if(PrivateRenovationBook(b)||string.IsNullOrEmpty(b.IIHHKPMBCDG)||b.KJLNBJFGJHO<=0)return payment;
  try{int left=b.KJLNBJFGJHO;foreach(var v in MaterialRows(f,b.IIHHKPMBCDG)){int old=v.Row.CCEPLGKOGKF,take=Math.Min(old,left);payment.Rows.Add((v.Row,old,v.Stock));v.Row.CCEPLGKOGKF=old-take;left-=take;if(left==0)break;}if(left!=0)throw new InvalidOperationException("Material stock changed");return payment;}catch{payment.Dispose();throw;}
 }
 static bool SpendBuilding(DPEPLODJFLG c,GCABJCKPBLL f,HLPPHMOHLGP b,Action execute,Func<bool> changed){
  // Re-read at commit: a sliced plan may outlive a settings change. This
  // matches native NEMGAOHMJKE's player-faction test and both point costs.
  if(NativeUpgradePointsBanned(f,b))return false;
  using(var payment=PayMaterials(f,b)){if(payment==null)return false;
   try{return SpendMaintenance(c,f,b.EILLIPCJFLD,b.DMOLOMJCFJH,b.GJHNPFMIBAC,execute,changed);}finally{payment.Committed=changed();}
  }
 }
 static bool NativeUpgradePointsBanned(GCABJCKPBLL f,HLPPHMOHLGP b)=>
  f!=null&&b!=null&&f.GOFNAOOIJBI==FDJBDOAONLG.NAOOFCELAOB&&!KOGPOGOOCEH.FALDMFNBMLK
  &&!string.IsNullOrEmpty(b.MLPFGCCJPMJ)&&(b.DMOLOMJCFJH>0||b.GJHNPFMIBAC>0);
}
