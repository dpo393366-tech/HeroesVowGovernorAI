using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed partial class StrategicSupport {
 static IEnumerable<GMLKPHPKKOK> WallSockets(FNAFEMNNBKP d){
  if(d?.EDGHNCJEOKF==null)yield break;
  foreach(var row in d.EDGHNCJEOKF)if(row!=null)foreach(var q in row)
   if(q!=null&&(int)q.DEDODPGACMI==1&&q.CKACGEEMJAH?.Pointer==d.Pointer)yield return q;
 }
 static Vector3 WallLocalPosition(DPEPLODJFLG c,FNAFEMNNBKP d,GMLKPHPKKOK q)=>q.EJFKFDKAGAI-c.KKFJGGKBJBD-d.EJFKFDKAGAI;
 static bool FinitePosition(Vector3 p)=>float.IsFinite(p.x)&&float.IsFinite(p.y)&&float.IsFinite(p.z);
 static GMLKPHPKKOK ConstructionSocket(DPEPLODJFLG c,FNAFEMNNBKP d,KCAOHCMKIMB p){
  if(!d.CGNMGLNJLLF||p.INDGOCKMIOA!=1||p.IELKFKHMMAH!=1)return null;
  var cells=PlotCells(p).ToArray();if(cells.Length!=1)return null;var q=cells[0];
  if(q==null||q.OMILGEBJBJK!=-9999||WallSocketDirection(q.PIKAHOMBDJG)<0||!FinitePosition(WallLocalPosition(c,d,q)))return null;
  return WallSockets(d).Any(t=>t.Pointer==q.Pointer)?q:null;
 }
 static void ShowWallBuilding(DPEPLODJFLG c,BKBIKJFPJJC x){
  if(FDJBDOAONLG.LFKFFHMDMCI?.Pointer!=c.Pointer)return;
  var ctrl=Ci_BuildingCtrl.GetOne(x);if(ctrl&&AKPDLMELHJO.OMIILBPGIPB!=null)AKPDLMELHJO.OMIILBPGIPB[x.GNBJMIDPNMF]=ctrl;
 }
 static void RemoveWallBuilding(FNAFEMNNBKP d,BKBIKJFPJJC x){
  d.HPGIBKCLPBH(x);
  if(AKPDLMELHJO.OMIILBPGIPB!=null&&AKPDLMELHJO.OMIILBPGIPB.TryGetValue(x.GNBJMIDPNMF,out var ctrl)&&ctrl){ctrl.RemoveBuilding(false);AKPDLMELHJO.OMIILBPGIPB.Remove(x.GNBJMIDPNMF);}
  RefreshDistrictZone(d);
 }
 static void RegisterConstruction(DPEPLODJFLG c,FNAFEMNNBKP d,HLPPHMOHLGP b,KCAOHCMKIMB p){
  SeedBook(c);
  if(!d.CGNMGLNJLLF){d.LLBMGBBFGBK(b,p);return;}
  var q=ConstructionSocket(c,d,p);
  if(q==null||b.DEDODPGACMI!=BCOOOJIGDJK.Wall||!DefensiveBuilding(b))throw new InvalidOperationException("Invalid wall construction socket");
  // LLBMGBBFGBK computes a ground-grid centre from row/column indices.
  // Wall sites are independent 3D sockets. Match ClickBuildingQuad's native
  // registration path and retain native cost, duration and progress handling.
  var x=new BKBIKJFPJJC{POOICJGIGFM=b,GADJICCIBLD=b.BHGJGEBJPLF(default),
   EJFKFDKAGAI=WallLocalPosition(c,d,q),JPNFLLKOENB=(GLILHGHKEDA)WallSocketDirection(q.PIKAHOMBDJG),
   LKIDHIAAKLF=b.LKIDHIAAKLF,EMKOILGELAL=b.LKIDHIAAKLF>0,PNOHAKFCNCM=0,HBEBOCNGAFE=b.JAMBOLFOCOB};
  d.CIGLDNPFLLP(x,false,true);
  bool registered=false;if(c.CMMOBJPCLMH!=null)foreach(var t in c.CMMOBJPCLMH)if(t?.Pointer==x.Pointer){registered=true;break;}
  if(!Present(d,x)||q.OMILGEBJBJK!=x.GNBJMIDPNMF||x.NPPGECGIAKF!=q.PIKAHOMBDJG||!registered){
   if(Present(d,x))RemoveWallBuilding(d,x);
   throw new InvalidOperationException("Wall registration did not link the socket and native construction list");
  }
  RefreshDistrictZone(d);ShowWallBuilding(c,x);
  Note($"wall-build-registered city={c.GNBJMIDPNMF} building={b.GNBJMIDPNMF} instance={x.GNBJMIDPNMF} socket={q.PLFPDKHCMPL},{q.AEEKFKFIIMF} local={x.EJFKFDKAGAI} progress={x.PNOHAKFCNCM}/{x.HBEBOCNGAFE} nativeWallList=true");
 }
 // Only the old mod's precise zero-progress ground-grid placement signature
 // is repaired. Completed, private, correctly linked or material-paid buildings
 // are not cancelled. No guessed construction completion is granted.
 static bool BrokenWallRegistration(DPEPLODJFLG c,FNAFEMNNBKP d,BKBIKJFPJJC x,List<GMLKPHPKKOK> sockets){
  var b=x?.POOICJGIGFM;
  if(!PublicBuilding(c,d,x)||!d.CGNMGLNJLLF||b==null||!DefensiveBuilding(b)||b.DEDODPGACMI!=BCOOOJIGDJK.Wall
   ||x.PNOHAKFCNCM!=0||x.HBEBOCNGAFE<=0||x.NPPGECGIAKF!=0||x.NDCPPOJGCEL||!string.IsNullOrEmpty(x.MNCLJJEGBJB)
   ||b.FNDHJLOHABN==GHDPIEAINGP.Private||b.EILLIPCJFLD<0||b.DMOLOMJCFJH!=0||b.GJHNPFMIBAC!=0||!string.IsNullOrEmpty(b.IIHHKPMBCDG))return false;
  if(!FinitePosition(x.EJFKFDKAGAI)||Math.Abs(x.EJFKFDKAGAI.y)>.01f)return false;
  if(sockets.Any(q=>q.OMILGEBJBJK==x.GNBJMIDPNMF||(WallLocalPosition(c,d,q)-x.EJFKFDKAGAI).sqrMagnitude<1))return false;
  return sockets.Any(q=>Math.Abs(WallLocalPosition(c,d,q).y)>1
   &&Math.Abs(x.EJFKFDKAGAI.x-(q.PLFPDKHCMPL*20+10))<.01f&&Math.Abs(x.EJFKFDKAGAI.z-(q.AEEKFKFIIMF*20+10))<.01f);
 }
 static IEnumerable<bool> RepairWallRegistrations(DPEPLODJFLG c,GCABJCKPBLL f){
  string governor=c.AMPFPDCFKML.LDLIJCDHLGO;
  foreach(var d in c.EDENKMNBOCG){
   if(d?.CGNMGLNJLLF!=true||d.FHEGCDAKJMK==null)continue;
   var sockets=WallSockets(d).ToList();var broken=new List<BKBIKJFPJJC>();foreach(var x in d.FHEGCDAKJMK)if(BrokenWallRegistration(c,d,x,sockets))broken.Add(x);
   foreach(var x in broken){
    yield return false;if(!CurrentCity(c,f,governor))yield break;
    if(!Present(d,x)||!BrokenWallRegistration(c,d,x,sockets))continue;
    int refund=x.POOICJGIGFM.EILLIPCJFLD;
    if((long)c.AMPFPDCFKML.HEJGKKKAHMB+refund>int.MaxValue)continue;
    RemoveWallBuilding(d,x);
    if(Present(d,x))throw new InvalidOperationException("Invalid wall construction could not be removed");
    c.AMPFPDCFKML.HEJGKKKAHMB+=refund;layoutIntents.Remove(c.GNBJMIDPNMF);
    Note($"wall-build-recovered city={c.GNBJMIDPNMF} instance={x.GNBJMIDPNMF} building={x.POOICJGIGFM.GNBJMIDPNMF} reason=legacy-ground-grid-zero-progress refund={refund} reconstruction=normal-native-sockets");
    yield return true;
   }
  }
  if(Gate("wall-progress:"+c.GNBJMIDPNMF,60)){
   int count=0,linked=0;var samples=new List<string>();
   foreach(var d in c.EDENKMNBOCG)if(d?.CGNMGLNJLLF==true&&d.FHEGCDAKJMK!=null){
    var sockets=WallSockets(d).ToList();
    foreach(var x in d.FHEGCDAKJMK)if(x?.POOICJGIGFM?.DEDODPGACMI==BCOOOJIGDJK.Wall&&x.PNOHAKFCNCM<x.HBEBOCNGAFE){
     count++;bool occupied=sockets.Any(q=>q.OMILGEBJBJK==x.GNBJMIDPNMF);if(occupied)linked++;
     if(samples.Count<12)samples.Add($"{x.GNBJMIDPNMF}:{x.PNOHAKFCNCM:F2}/{x.HBEBOCNGAFE:F2}:socket={occupied}");
    }
   }
   if(count>0)Note($"wall-build-progress city={c.GNBJMIDPNMF} projects={count} linked={linked} samples=[{string.Join(";",samples)}]");
  }
 }
}
