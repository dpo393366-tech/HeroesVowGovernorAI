using System;using System.Collections;using System.Collections.Generic;using System.Linq;using System.Reflection;
public static class Wall98Tests {
 const BindingFlags F=BindingFlags.NonPublic|BindingFlags.Static;static int checks;
 static object Call(string name,params object[] args)=>typeof(StrategicSupport).GetMethod(name,F).Invoke(null,args);
 static void Check(bool ok,string message){checks++;if(!ok)throw new Exception("Wall98: "+message);}
 public static void Run(){
  typeof(CityIntegrationTests).GetMethod("Setup",F).Invoke(null,null);
  var c=(DPEPLODJFLG)typeof(CityIntegrationTests).GetField("c",F).GetValue(null);
  var f=(GCABJCKPBLL)typeof(CityIntegrationTests).GetField("f",F).GetValue(null);
  c.EDENKMNBOCG.Clear();var d=new FNAFEMNNBKP{GNBJMIDPNMF="wall",JAPMDGNEFOE=c,CGNMGLNJLLF=true,EDGHNCJEOKF=new()};c.EDENKMNBOCG.Add(d);
  var row=new Il2CppSystem.Collections.Generic.List<GMLKPHPKKOK>();d.EDGHNCJEOKF.Add(row);
  var tower=new HLPPHMOHLGP{GNBJMIDPNMF="JZ40009",DEDODPGACMI=BCOOOJIGDJK.Wall,NPELFPKLIKE=1,GPLBPOGEPLO=1,EILLIPCJFLD=1000,GIIPKLLADOL=0};OOAOLFDEOIM.NFDNLJELMEC[tower.GNBJMIDPNMF]=tower;
  for(int j=0;j<15;j++){var tile=new GMLKPHPKKOK{CKACGEEMJAH=d,DEDODPGACMI=1,PIKAHOMBDJG=j%4+1,PLFPDKHCMPL=j,EJFKFDKAGAI=new UnityEngine.Vector3(j*23-160,8.7f,205)};row.Add(tile);if(j<12)d.FCHFMLKOBJB(new BKBIKJFPJJC{GNBJMIDPNMF=j+1,POOICJGIGFM=tower,Cells=new[]{tile}},false);}
  d.BLGPFKKEFOP(false);Check(d.APOMOHHDBMM.Count==0,"native wall generator returns without ordinary parcels");
  var plans=((IEnumerable)Call("RebuildPlans",c,d,tower,true)).Cast<object>().Where(x=>x!=null).ToList();Check(plans.Count==3,"all three empty sockets found despite twelve existing towers and no borders");
  var original=row.Take(12).Select(x=>x.OMILGEBJBJK).ToArray();int cash=f.HEJGKKKAHMB+c.AMPFPDCFKML.HEJGKKKAHMB;
  for(int j=0;j<3;j++)Check((bool)Call("BuildBest",c,f),"each legal wall vacancy built through production planner");
  Check(!(bool)Call("BuildBest",c,f),"filled wall does not build overlapping duplicate");
  Check(d.FHEGCDAKJMK.Count==15&&row.All(x=>x.OMILGEBJBJK!=-9999),"fifteen sockets occupied after three registrations");
  Check(original.SequenceEqual(row.Take(12).Select(x=>x.OMILGEBJBJK)),"existing twelve towers unchanged");
  Check(cash-f.HEJGKKKAHMB-c.AMPFPDCFKML.HEJGKKKAHMB==3000,"three actual native registrations charged once each");
  for(int side=1;side<=4;side++)Check((int)Call("WallSocketDirection",side)==new[]{3,1,2,0}[side-1],"side encoding converted to building orientation");
  Check((int)Call("WallSocketDirection",0)<0,"unknown wall direction rejected");
  var book=new HLPPHMOHLGP{MLPFGCCJPMJ="JZ40001",IIHHKPMBCDG="XHP1000109",KJLNBJFGJHO=1};
  Check((bool)Call("HasMaterials",f,book),"public barracks upgrade does not require private estate book");
  using((IDisposable)Call("PayMaterials",f,book)){}
  book.FNDHJLOHABN=GHDPIEAINGP.Private;Check(!(bool)Call("HasMaterials",f,book),"private estate keeps book requirement");
  book.FNDHJLOHABN=GHDPIEAINGP.Public;book.IIHHKPMBCDG="mod-ore";Check(!(bool)Call("HasMaterials",f,book),"other mod materials are not waived");
  tower.OMOFNKIGJHG[0]=15;Check(!(bool)Call("CanBuild",c,f,tower,10000),"native building cap preserved");
  Console.WriteLine($"PASS Wall98 {checks} recorded 12+3 wall vacancies, build/cost/occupancy and public upgrade materials; native actions mocked.");
 }
}
