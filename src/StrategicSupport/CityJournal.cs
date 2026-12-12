using System;
using System.Collections.Generic;

public sealed partial class StrategicSupport {
 // Compare completed world mutations, outside the native rebuild/rollback stack.
 // One city per slice. Keep only ids, names and amounts, never native references.
 sealed class CityBook {
  internal int Scale,Plots;
  internal bool Initialized;
  internal Dictionary<int,string> Buildings=new(),Scratch=new();
  internal readonly Queue<string> Entries=new();
 }
 static readonly Dictionary<string,CityBook> books=new();
 static readonly List<string> bookKeys=new();
 static int bookIndex,bookRevision;
 static long nextBook;
 static void ClearBooks(){books.Clear();bookKeys.Clear();bookIndex=0;nextBook=0;bookRevision++;}
 static string ScaleName(int n)=>n switch {0=>"소도시",1=>"중도시",2=>"대도시",3=>"거대 도시",_=>"규모 "+n};
 static void BuildingRow(CityBook book,string kind,string detail){
  if(book.Entries.Count>=384)book.Entries.Dequeue();
  book.Entries.Enqueue(((long)Math.Max(0,FDJBDOAONLG.PLOCBFJAEHB)+1)+"일차  ·  "+kind+"\n"+detail);
  bookRevision++;
 }
 static void ObserveBuildings(DPEPLODJFLG c){
  if(c?.EDENKMNBOCG==null||string.IsNullOrEmpty(c.GNBJMIDPNMF)||c.EDENKMNBOCG.Count==0)return;
  var id=c.GNBJMIDPNMF;
  if(!books.TryGetValue(id,out var book))books[id]=book=new();
  var old=book.Buildings;var now=book.Scratch;now.Clear();
  int plots=0,scale=(int)c.BBDGOHFAAJH(true);
  foreach(var d in c.EDENKMNBOCG){
   if(d==null)continue;
   if(d.MNDPBCDFIEL==IPLHPBPEJGB.Public)plots++;
   if(d.FHEGCDAKJMK==null)continue;
   foreach(var x in d.FHEGCDAKJMK){
    if(x?.POOICJGIGFM==null)continue;
    string name=x.POOICJGIGFM.GNBJMIDPNMF;
    if(!string.IsNullOrEmpty(name))now[x.GNBJMIDPNMF]=name;
   }
  }
  if(book.Initialized){
   if(scale>book.Scale)BuildingRow(book,"도시 확장",ScaleName(book.Scale)+" → "+ScaleName(scale));
   else if(plots>book.Plots)BuildingRow(book,"구역 확장","공공 구역 "+book.Plots+" → "+plots);
   foreach(var pair in old)if(!now.ContainsKey(pair.Key))BuildingRow(book,"철거",JBuilding(pair.Value));
   foreach(var pair in now){
    if(!old.TryGetValue(pair.Key,out string prior))BuildingRow(book,"건설",JBuilding(pair.Value));
    else if(prior!=pair.Value)BuildingRow(book,"업그레이드·개축",JBuilding(prior)+" → "+JBuilding(pair.Value));
   }
  }
  book.Initialized=true;book.Scale=scale;book.Plots=plots;book.Buildings=now;book.Scratch=old;
 }
 static void BookChange(string diagnostic,DPEPLODJFLG c){
  Note(diagnostic);
  try{ObserveBuildings(c);}catch(Exception e){JournalFailure(e);}
 }
 static void SeedBook(DPEPLODJFLG city){
  try{if(world!=IntPtr.Zero&&city!=null&&city.GNBJMIDPNMF!=null&&!books.ContainsKey(city.GNBJMIDPNMF))ObserveBuildings(city);}catch(Exception ex){JournalFailure(ex);}
 }
 static void PollBuildings(){
  long tick=Environment.TickCount64;if(tick<nextBook)return;nextBook=tick+50;
  try{
   var map=AKPDLMELHJO.GLCKKGJNMFO;
   if(bookIndex>=bookKeys.Count){
    bookIndex=0;
    if(bookKeys.Count!=map.Count){bookKeys.Clear();foreach(var city in map.Values)if(!string.IsNullOrEmpty(city?.GNBJMIDPNMF))bookKeys.Add(city.GNBJMIDPNMF);}
   }
   if(bookIndex<bookKeys.Count&&map.TryGetValue(bookKeys[bookIndex++],out var c))ObserveBuildings(c);
  }catch(Exception ex){JournalFailure(ex);}
 }
 public static int CityJournalRevision()=>bookRevision;
 public static string CityJournalName(string id)=>JCity(id);
 public static string[] CityJournalRows(string id){
  if(string.IsNullOrEmpty(id))return Array.Empty<string>();
  if(AKPDLMELHJO.GLCKKGJNMFO?.TryGetValue(id,out var city)==true)ObserveBuildings(city);
  if(!books.TryGetValue(id,out var book))return Array.Empty<string>();
  var rows=book.Entries.ToArray();Array.Reverse(rows);return rows;
 }
}
