using System;using System.Collections.Generic;
// Simulation seconds only. Incoming armies add consumption at their expected
// arrival; unarrived carried food is deliberately not promised as usable stock.
public sealed class SupplyForecast {
 public readonly struct Change {public readonly double At,Burn,Food;public Change(double at,double burn,double food=0){At=at;Burn=burn;Food=food;}}
 public double Food,Burn;public readonly List<Change> Changes=new();
 public void Add(double at,double burn,double food=0){if(double.IsFinite(at)&&at>=0&&double.IsFinite(burn)&&burn>=0&&double.IsFinite(food)&&food>=0)Changes.Add(new(at,burn,food));}
 public void Sort()=>Changes.Sort((a,b)=>a.At.CompareTo(b.At));
 public double Demand(double seconds){double amount=Math.Max(0,Burn)*Math.Max(0,seconds);foreach(var c in Changes)if(c.At<seconds)amount+=c.Burn*(seconds-c.At);return amount;}
 public double EmptyAt(double horizon){
  double at=0,stock=Math.Max(0,Food),burn=Math.Max(0,Burn);int i=0;
  while(i<Changes.Count&&Changes[i].At<=horizon){double next=Changes[i].At,dt=next-at;
   if(burn>0&&stock<burn*dt-1e-7)return at+stock/burn;
   stock-=burn*dt;at=next;
   do{stock+=Changes[i].Food;burn+=Changes[i].Burn;i++;}while(i<Changes.Count&&Changes[i].At==next);
   if(stock<=0&&burn>0)return at;
  }
  return burn>0&&stock<=burn*(horizon-at)?at+Math.Max(0,stock)/burn:double.PositiveInfinity;
 }
 public int Deficit(double horizon,int spare,double from=0){
  if(!double.IsFinite(horizon)||horizon<0||spare<=0)return 0;
  double peak=0,credits=0,spent=0,burn=Math.Max(0,Burn),at=0;
  foreach(var c in Changes){if(c.At>horizon)break;spent+=burn*(c.At-at);at=c.At;if(c.At>=from)peak=Math.Max(peak,spent-Food-credits);credits+=c.Food;burn+=c.Burn;}
  peak=Math.Max(peak,spent+burn*(horizon-at)-Food-credits);
  return (int)Math.Clamp(Math.Ceiling(peak),0,spare);
 }
 public int Shipment(double eta,double cover,double safety,int spare){
  if(!double.IsFinite(eta)||eta<0||!double.IsFinite(cover)||cover<=0||!double.IsFinite(safety)||safety<0)return 0;
  double reach=eta+safety;
  if(Deficit(reach,int.MaxValue,eta)<=0)return 0;
  // A distant route must replenish enough to span the NEXT delivery cycle too.
  return Deficit(eta+Math.Max(cover,reach),spare,eta);
 }
}
