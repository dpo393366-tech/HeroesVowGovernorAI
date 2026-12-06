using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
public sealed partial class StrategicSupport {
 // Lazy exact-road ordering: a distant city's path need not be computed when
 // even its geometric LOWER BOUND exceeds a validated nearer road. The bound
 // is never an ETA or a selection distance. Allow both native endpoints to
 // snap by five units, as ReliefPathCoreSteps does. Curved roads still win or
 // lose solely by their full native path length, including intermediate roads.
 sealed class NearestReturnRoads {
  readonly Vector3 from;readonly GCABJCKPBLL faction;readonly IntPtr? world;readonly string stamp;
  readonly List<(DPEPLODJFLG City,double Bound)> pending;
  readonly List<(DPEPLODJFLG City,double Length)> ready=new();int next;bool invalid;
  public DPEPLODJFLG City;public double Length;public int RoutesChecked,Pruned;
  public NearestReturnRoads(Vector3 origin,GCABJCKPBLL f){
   from=origin;faction=f;world=AKPDLMELHJO.GLCKKGJNMFO?.Pointer;stamp=RoadPolicyStamp(f);
   pending=ReturnCities(f).Select(c=>(City:c,Bound:Math.Max(0d,Vector3.Distance(origin,c.BKBGONADDJA)-10.01)))
    .OrderBy(x=>x.Bound).ThenBy(x=>x.City.GNBJMIDPNMF,StringComparer.Ordinal).ToList();
  }
  bool Current()=>!invalid&&world==AKPDLMELHJO.GLCKKGJNMFO?.Pointer&&RoadPolicyStamp(faction)==stamp;
  public IEnumerable<string> Next(Func<bool> valid,Func<DPEPLODJFLG,bool> eligible){
   City=null;Length=double.PositiveInfinity;
   if(!valid()||!Current()){invalid=true;yield break;}
   while(true){
    // Test only the winning road, once. Revalidating all runners-up on
    // every iteration caused quadratic world roster scans.
    if(ready.Count>0&&(next>=pending.Count||pending[next].Bound>ready[0].Length+.01)){
     if(!valid()||!Current()){invalid=true;yield break;}
     if(!eligible(ready[0].City)){ready.RemoveAt(0);continue;}
     City=ready[0].City;Length=ready[0].Length;ready.RemoveAt(0);Pruned=pending.Count-next;yield break;
    }
    if(next>=pending.Count)yield break;
    var candidate=pending[next++].City;
    yield return "nearest-return-city";
    if(!valid()||!Current()){invalid=true;yield break;}
    if(!eligible(candidate))continue;
    yield return "nearest-return-road";if(!valid()||world!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer){invalid=true;yield break;}
    var road=new RoutePlan();RoutesChecked++;
    foreach(var phase in ReliefPathSteps(from,candidate.BKBGONADDJA,faction,null,true,road)){
     yield return phase;if(!valid()||world!=AKPDLMELHJO.GLCKKGJNMFO?.Pointer){invalid=true;yield break;}
    }
    if(road.Success){
     int i=ready.Count;string key=candidate.GNBJMIDPNMF;
     while(i>0&&(ready[i-1].Length>road.Length||ready[i-1].Length==road.Length&&StringComparer.Ordinal.Compare(ready[i-1].City.GNBJMIDPNMF,key)>0))i--;
     ready.Insert(i,(candidate,road.Length));
    }
   }
  }
 }
}
