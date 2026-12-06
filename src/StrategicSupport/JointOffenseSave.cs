using System;using System.Linq;using System.Collections.Generic;
public sealed partial class StrategicSupport {
 const string JointAttackPrefix="local.heroesvow.governor/joint-attack/v1/";
 static IntPtr jointRestoreWorld;
 static string JointSaveKey(JointAttack g,AttackOrder o)=>JointAttackPrefix+string.Join("/",new[]{g.Faction,g.Target.GNBJMIDPNMF,g.Stage.GNBJMIDPNMF,g.Enemy??"",o.City,o.Governor??"",o.Id.ToString(),((int)Math.Ceiling(g.Deadline*1000)).ToString(),g.Required.ToString(),o.Team.m_listHero?[0]?.GNBJMIDPNMF??"",g.Capacity.ToString(),g.NativeMuster?"native":"legacy"}.Select(Uri.EscapeDataString));
 static void SaveJointAttack(JointAttack g){if(EONGLFEHIGF.EANNGHPLPOJ==null)return;foreach(var o in g.Members){o.JournalKey=JointSaveKey(g,o);QueueWrite(o.JournalKey,1);}}
 static void DeleteJointAttackSave(JointAttack g,AttackOrder o){if(!string.IsNullOrEmpty(o.JournalKey)&&EONGLFEHIGF.EANNGHPLPOJ!=null)EONGLFEHIGF.EANNGHPLPOJ.Remove(o.JournalKey);}
 static void RestoreJointAttacks(){
  RestoreJointHunts();
  if(AKPDLMELHJO.GLCKKGJNMFO==null||EONGLFEHIGF.EANNGHPLPOJ==null||jointRestoreWorld==AKPDLMELHJO.GLCKKGJNMFO.Pointer)return;
  jointRestoreWorld=AKPDLMELHJO.GLCKKGJNMFO.Pointer;
  var entries=new List<(string Key,int Value)>();foreach(var e in EONGLFEHIGF.EANNGHPLPOJ)entries.Add((e.Key,e.Value));
  foreach(var entry in entries){
   if(entry.Value!=1||!entry.Key.StartsWith(JointAttackPrefix,StringComparison.Ordinal))continue;
   try{
    var p=entry.Key.Substring(JointAttackPrefix.Length).Split('/').Select(Uri.UnescapeDataString).ToArray();
    if((p.Length!=11&&p.Length!=12)||!long.TryParse(p[10],out long capacity)||!int.TryParse(p[6],out int id)||!int.TryParse(p[7],out int deadline)||!int.TryParse(p[8],out int required)
     ||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(p[1],out var target)||!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(p[2],out var stage)
     ||!JCCFMNEPIHL.NHMPIFHGAEK.TryGetValue(id,out var t)||!t||t.m_belongPower!=p[0]||t.m_assembleCity!=(p.Length==12&&p[11]=="native"?p[2]:p[4])
     ||t.m_listHero==null||!t.m_listHero.ToArray().Any(h=>h?.GNBJMIDPNMF==p[9])){EONGLFEHIGF.EANNGHPLPOJ.Remove(entry.Key);continue;}
    string key=JointAttackKey(p[0],p[1]);if(!jointAttacks.TryGetValue(key,out var g)){g=new(){Key=key,Faction=p[0],Enemy=p[3],Target=target,Stage=stage,World=jointRestoreWorld,Required=required,Capacity=capacity,Deadline=deadline/1000d,Approved=true,NativeMuster=p.Length==12&&p[11]=="native"};jointAttacks[key]=g;}
    if(g.Members.Any(o=>o.Id==id))continue;
    g.Members.Add(new(){Team=t,Id=id,City=p[4],Governor=p[5],Faction=p[0],Enemy=p[3],Target=p[1],JournalKey=entry.Key});jointAttackTeams[t.Pointer]=g;
   }catch(Exception e){Note("offense-joint-restore-skipped "+e.GetType().Name);}
  }
 }
}
