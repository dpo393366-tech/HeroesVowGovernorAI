using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
public sealed partial class StrategicSupport {
 // Native bulk copy avoids thousands of interop Enumerator calls. This array
 // belongs to this evaluation only; jobs/ownership are rechecked before acting.
 static Il2CppReferenceArray<COAEICEFHJA> CopyOfficerRegistry(){
  var registry=OOAOLFDEOIM.DBFAOPOHEEP;
  var snapshot=new Il2CppReferenceArray<COAEICEFHJA>(registry?.Count??0);
  registry?.Values.CopyTo(snapshot,0);return snapshot;
 }
 // Cooperatively advance ONE immutable ID index for all queued factions.
 // No native jobs, suitability decisions or command permissions are cached.
 sealed class OfficerIndex {
  public System.IntPtr? World=AKPDLMELHJO.GLCKKGJNMFO?.Pointer,Save=EONGLFEHIGF.EANNGHPLPOJ?.Pointer;
  public Il2CppReferenceArray<COAEICEFHJA> Rows=CopyOfficerRegistry();
  public int Cursor,Count;public double Day=FDJBDOAONLG.PLOCBFJAEHB;public long Finished;
  public readonly Dictionary<string,List<string>> Owners=new();
  public readonly List<string>[] Free={new(),new(),new()};
  public OfficerIndex(){Count=(int)Rows.Length;}
  public bool Current()=>World==AKPDLMELHJO.GLCKKGJNMFO?.Pointer&&Save==EONGLFEHIGF.EANNGHPLPOJ?.Pointer&&FDJBDOAONLG.PLOCBFJAEHB>=Day;
  public bool Advance(){
   if(Rows==null)return false;
   int end=System.Math.Min(Count,Cursor+48);
   while(Cursor<end){
    var h=Rows[Cursor++];var data=h?.AMPFPDCFKML;if(data==null)continue;
    string id=h.GNBJMIDPNMF,owner=data.FCCCAEMCIEL??"";if(string.IsNullOrEmpty(id))continue;
    if(owner.Length==0){
     if((int)h.DEDODPGACMI<=1){
      Free[0].Add(id);
      if(RecruitGender(h,1))Free[1].Add(id);else if(RecruitGender(h,2))Free[2].Add(id);
     }
     continue;
    }
    if(!Owners.TryGetValue(owner,out var ids))Owners[owner]=ids=new();ids.Add(id);
   }
   if(Cursor==Count){Rows=null;Day=FDJBDOAONLG.PLOCBFJAEHB;Finished=System.Environment.TickCount64;}
   return true;
  }
  public IEnumerable<string> Ids(string owner)=>Owners.TryGetValue(owner,out var ids)?ids:System.Array.Empty<string>();
 }
 static OfficerIndex officerIndex;
 static OfficerIndex CurrentOfficerIndex(){
  var x=officerIndex;
  if(x==null||!x.Current()||x.Count!=(OOAOLFDEOIM.DBFAOPOHEEP?.Count??0)||
    x.Rows==null&&(FDJBDOAONLG.PLOCBFJAEHB-x.Day>=6||System.Environment.TickCount64-x.Finished>=15000))
   officerIndex=x=new OfficerIndex();
  return x;
 }
 static IEnumerable<COAEICEFHJA> OfficerRegistrySnapshot(){
  var snapshot=CopyOfficerRegistry();for(int i=0;i<snapshot.Length;i++)yield return snapshot[i];
 }
}
