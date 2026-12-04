using System;using System.Linq;using System.Reflection;
static class NewTests{
 static int checks;
 static void Ok(bool b,string s){checks++;if(!b)throw new Exception(s);}
 static AwardRules.Gear G(double x,int kind=0,string soul="")=>new(){kind=kind,values=new[]{x,0d},souls=new[]{soul,"",""}};
 static void RunUI(UI_RewardUI u)=>typeof(TreasuryAwards).GetMethod("Run",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{u});
 static COAEICEFHJA H(int id,int f,int w)=>new(){Pointer=id,stat=100,force=f,wise=w,GNBJMIDPNMF=id.ToString(),AMPFPDCFKML=new(){FCCCAEMCIEL="mine"}};
 static void Stock(string id,int price,LDCEHEJLPBP e=null,Drug d=null,int n=1){UI_RewardUI.m_listBagItem[0].Add(new(){GNBJMIDPNMF=id,price=price,CCEPLGKOGKF=n});if(e!=null)OOAOLFDEOIM.BNBJHCBIEDF[id]=e;if(d!=null)OOAOLFDEOIM.MGMCNFJEJBA[id]=d;}
 static string[] All(COAEICEFHJA h)=>h.given.Concat(h.queue).Where(x=>!string.IsNullOrEmpty(x)).ToArray();
 public static void Run(){
  Ok(AwardRules.RecipientCount(5,50)==3,"odd percentage ceiling");Ok(AwardRules.RecipientCount(10,1)==1,"1 percent");Ok(AwardRules.RecipientCount(10,100)==10,"100 percent");Ok(AwardRules.RecipientCount(0,50)==0,"empty roster");
  Ok(!AwardRules.Upgrade(G(5),G(5),true),"equal blocked");Ok(!AwardRules.Upgrade(G(5),G(6),false),"downgrade blocked");Ok(AwardRules.Upgrade(G(6),G(5),true),"strict improvement");Ok(!AwardRules.Upgrade(G(999,1),G(1,0),true),"wrong weapon kind despite stronger stats");
  var mixed=G(20);mixed.values[1]=-1;Ok(!AwardRules.Upgrade(mixed,G(1),false),"mixed downgrade preserved");
  Ok(!AwardRules.Upgrade(G(10),G(1,0,"soul"),false),"existing soul protected");Ok(AwardRules.Upgrade(G(10,0,"soul"),G(1,0,"soul"),false),"same soul improved");
  Ok(AwardRules.GrowthRole(2,0)==1&&AwardRules.GrowthRole(0,2)==2&&AwardRules.GrowthRole(2,2)==0,"native growth fields");
  Ok(AwardRules.PreferredGrowth(1,100,50)&&!AwardRules.PreferredGrowth(2,100,50)&&!AwardRules.PreferredGrowth(1,50,50),"role preference and tie");
  var p=H(1000,200,200);var warrior=H(10,150,20);var scholar=H(11,20,140);var u=new UI_RewardUI();
  TreasuryAwards.RecipientPercent.Value=100;EONGLFEHIGF.EANNGHPLPOJ.Clear();OOAOLFDEOIM.BNBJHCBIEDF.Clear();OOAOLFDEOIM.MGMCNFJEJBA.Clear();
  UI_HeroListInfoUI.JMJLHEIKDOE.Clear();UI_RewardUI.KMPECJMDLEB.Clear();UI_RewardUI.m_playerPower=new();UI_RewardUI.m_playerPower.cities.Add(new());UI_RewardUI.m_playerPower.cities[0].list.AddRange(new[]{p,warrior,scholar});
  FDJBDOAONLG.MLPIBOOODNN=p;UI_RewardUI.m_curHero=warrior;UI_RewardUI.m_rewards=new[]{"","","",""};UI_RewardUI.m_listBagItem[0].Clear();
  Stock("intGrowth",10000,d:new(){JFHLODNMABH=2});Stock("strGrowth",10,d:new(){GHOKCGLHNPL=2});
  var old=new LDCEHEJLPBP{PCKFBGAFKMP=FGJEIPJKNLF.Weapon,GFCCLNNDMDC=2,AEDNPHFHKOC=100};OOAOLFDEOIM.BNBJHCBIEDF["old"]=old;
  warrior.AMPFPDCFKML.BCLIHOJNBKB=new[]{"old"};
  OOAOLFDEOIM.BNBJHCBIEDF["weak"]=new(){PCKFBGAFKMP=FGJEIPJKNLF.Weapon,GFCCLNNDMDC=2,AEDNPHFHKOC=10};scholar.AMPFPDCFKML.BCLIHOJNBKB=new[]{"weak"};
  Stock("equal",9000,new(){PCKFBGAFKMP=FGJEIPJKNLF.Weapon,GFCCLNNDMDC=2,AEDNPHFHKOC=100});
  Stock("wrongKind",8000,new(){PCKFBGAFKMP=FGJEIPJKNLF.Weapon,GFCCLNNDMDC=4,AEDNPHFHKOC=1000});
  Stock("title",100,n:8);RunUI(u);
  Ok(warrior.given.Single()=="strGrowth"&&scholar.given.Single()=="intGrowth","growth routed before expensive fallback across roster");
  Ok(!All(warrior).Contains("equal")&&All(scholar).Contains("equal"),"equal equipment skipped for leader, passed to next weaker officer");
  Ok(!All(warrior).Contains("wrongKind")&&!All(scholar).Contains("wrongKind")&&UI_RewardUI.m_listBagItem[0].Any(x=>x.GNBJMIDPNMF=="wrongKind"),"incompatible weapon retained");
  Ok(All(warrior).Length==4&&All(scholar).Length==4,"two-pass four-slot limit");
  Ok(All(p).Length==0,"protagonist excluded at 100 percent");
  Ok(EONGLFEHIGF.EANNGHPLPOJ["local.heroesvow.treasuryawards/v1/mine/cycle"]==2,"two-pass cycle completed once");
  Console.WriteLine("PASS "+checks+" new percentage/equipment/growth integration cases (mock UI).");
 }
}
