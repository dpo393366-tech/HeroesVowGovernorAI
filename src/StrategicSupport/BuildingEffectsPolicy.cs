using System;using System.Collections.Generic;using System.Linq;
// Public-building structural outputs. Faction/tax/manager multipliers remain
// native; Utility is an explicit planning preference, NOT monetary income.
public static class BuildingEffectsPolicy {
 public sealed class Building {
  public string Id,District;public long Instance;public HashSet<long> Neighbours=new();
  public int X0,X1,Y0,Y1;public bool Geometry;public int Kind,Special;
  public double Money,Food,BlockMoney,BlockFood,AdjMoney,AdjFood,Tech,Strategy,Explore,Recruit,Coming,Scheme,Population,Commerce,Agriculture;
  public bool StackMoney,StackFood;
 }
 public readonly struct Output {public readonly double Money,Food,Utility;public double Value=>Money+Food/4+Utility;public Output(double m,double f,double u){Money=m;Food=f;Utility=u;}}
 public static bool Adjacent(Building a,Building b){
  if(a.District!=b.District||ReferenceEquals(a,b))return false;
  if(a.Instance!=0&&b.Instance!=0)return a.Neighbours.Contains(b.Instance)||b.Neighbours.Contains(a.Instance);
  if(!a.Geometry||!b.Geometry)return false;
  return ((a.X1+1==b.X0||b.X1+1==a.X0)&&a.Y0<=b.Y1&&b.Y0<=a.Y1)||((a.Y1+1==b.Y0||b.Y1+1==a.Y0)&&a.X0<=b.X1&&b.X0<=a.X1);
 }
 static double Trunc(double value)=>double.IsFinite(value)?Math.Truncate(value):0;
 public static double Utility(Building b)=>b.Tech*100+b.Strategy*50+b.Explore*20+b.Recruit*20+b.Coming*20+b.Scheme*20;
 public static Output Evaluate(IReadOnlyList<Building> buildings,bool includeSpecial=true){
  double money=0,food=0,utility=0;var districts=new Dictionary<string,List<Building>>();var special=new HashSet<int>();
  foreach(var b in buildings){if(!districts.TryGetValue(b.District??"",out var list))districts[b.District??""]=list=new();list.Add(b);utility+=Utility(b);if(includeSpecial&&b.Special>0&&special.Add(b.Special))utility+=100;}
  // One reusable set per evaluation instead of one allocation per recipient
  // and a LINQ source array per district, across thousands of layout probes.
  var seen=new HashSet<string>();var sources=new List<Building>();
  foreach(var list in districts.Values){sources.Clear();foreach(var source in list)if(source.AdjMoney>=.01f||source.AdjFood>=.01f)sources.Add(source);
   double dm=0,df=0;foreach(var recipient in list){dm+=recipient.Money;df+=recipient.Food;seen.Clear();
   foreach(var source in sources){if(!Adjacent(source,recipient))continue;
    Apply(source,recipient,seen,ref dm,ref df,false);
   }
  }
  // Native applies each district multiplier to the running total, truncating
  // each increment. Two +50% facilities produce 2.25x, not 2x.
  foreach(var b in list){Multiply(b,ref dm,ref df);}
  money+=dm;food+=df;
  }
  return new(money,food,utility);
 }
 static void Multiply(Building b,ref double dm,ref double df){if(b.BlockMoney>=.01f)dm+=Trunc((float)dm*(float)b.BlockMoney);if(b.BlockFood>=.01f)df+=Trunc((float)df*(float)b.BlockFood);}
 // In a projection the candidate is always the last source. Read the existing
 // recipients' dedup sets without mutating them, including the shared channel.
 static void Apply(Building source,Building recipient,HashSet<string> seen,ref double dm,ref double df,bool last){
  string id=source.Id??"";
  if(source.AdjMoney>=.01f){
   if(recipient.Kind!=6&&recipient.Kind!=61)return;
   if(source.StackMoney||(last?!seen.Contains(id):seen.Add(id)))dm+=Trunc((float)recipient.Money*(float)source.AdjMoney);
  }
  if(source.AdjFood>=.01f&&(source.StackFood||(last?(source.AdjMoney<.01f||source.StackMoney)&&!seen.Contains(id):seen.Add(id))))df+=Trunc((float)recipient.Food*(float)source.AdjFood);
 }
 // Per district, per revision. Only edges touching the proposed plot change.
 public sealed class DistrictProjection {
  readonly List<Building> existing,sources=new(),multipliers=new();
  readonly List<HashSet<string>> used=new();readonly HashSet<string> scratch=new();
  readonly HashSet<int> special=new();readonly double money,food,utility;
  public readonly Output Baseline;
  public DistrictProjection(List<Building> buildings){
   existing=buildings;double m=0,f=0,u=0;
   foreach(var b in buildings){
    if(b.AdjMoney>=.01f||b.AdjFood>=.01f)sources.Add(b);
    if(b.BlockMoney>=.01f||b.BlockFood>=.01f)multipliers.Add(b);
    u+=Utility(b);if(b.Special>0&&special.Add(b.Special))u+=100;
   }
   foreach(var b in buildings){
    m+=b.Money;f+=b.Food;var ids=new HashSet<string>();used.Add(ids);
    foreach(var s in sources)if(Adjacent(s,b))Apply(s,b,ids,ref m,ref f,false);
   }
   money=m;food=f;utility=u;
   foreach(var b in multipliers)Multiply(b,ref m,ref f);Baseline=new(m,f,u);
  }
  public Output With(Building b){
   double m=money,f=food,u=utility+Utility(b);
   if(b.Special>0&&!special.Contains(b.Special))u+=100;
   if(b.AdjMoney>=.01f||b.AdjFood>=.01f)
    for(int i=0;i<existing.Count;i++)if(Adjacent(b,existing[i]))Apply(b,existing[i],used[i],ref m,ref f,true);
   m+=b.Money;f+=b.Food;scratch.Clear();
   foreach(var s in sources)if(Adjacent(s,b))Apply(s,b,scratch,ref m,ref f,false);
   foreach(var s in multipliers)Multiply(s,ref m,ref f);Multiply(b,ref m,ref f);
   return new(m,f,u);
  }
 }
 public static bool PreservesUtility(Building a,Building b)=>b.Tech>=a.Tech&&b.Strategy>=a.Strategy&&b.Explore>=a.Explore&&b.Recruit>=a.Recruit&&b.Coming>=a.Coming&&b.Scheme>=a.Scheme&&b.Population>=a.Population&&(a.Special==0||b.Special==a.Special)&&(!a.StackMoney||b.StackMoney||a.AdjMoney==0)&&(!a.StackFood||b.StackFood||a.AdjFood==0);
}
