using System;
using System.Collections.Generic;
using System.Globalization;

// The AI's execution sites emit these events synchronously. Only strings survive
// the callback. Never retain IL2CPP objects or read the diagnostic file on a frame.
public sealed partial class StrategicSupport {
 const int MaxJournalRows=20,JournalPages=50,JournalLimit=MaxJournalRows*JournalPages;
 static readonly (int side,int topic,string[] row)[] history=new (int,int,string[])[JournalLimit];
 static int cursor,used,revision,capacity=JournalLimit;
 static bool journalWarned;
 public static int ActivityRevision()=>revision;
 public static void ClearActivity(){
  ClearBooks();journalFront.Clear();Array.Clear(history,0,history.Length);cursor=used=0;revision++;
 }
 static void TrimHistory(){
  while(used>capacity){history[(cursor+JournalLimit-used)%JournalLimit]=default;used--;}
 }
 public static void SetActivityPageSize(int size){
  int limit=JournalPages*Math.Clamp(size,1,MaxJournalRows);
  if(capacity==limit)return;
  capacity=limit;TrimHistory();revision++;
 }
 // Topic and emphasis are independent: routine troop increases are not alerts.
 static (int topic,string tone) Classify(string action,bool military){
  if(action.Contains("수송")||action.Contains("보급"))return (0,"gold");
  if(action is "기술 연구")return (3,"normal");
  if(action is "책략 실행" or "첩보 파견" or "구출 시도" or "암살 시도")return (2,"normal");
  if(!military)return (0,"normal");
  bool routine=action is "병력 재배치" or "전후 병력 배치" or "토벌대 보강" or "병력 증원" or "증원 출발" or "증원 합류";
  return (1,routine?"normal":"red");
 }
 public static string[][] ActivityView(int side,int topic){
  var result=new List<string[]>(used);
  for(int i=1;i<=used;i++){
   var entry=history[(cursor+JournalLimit-i)%JournalLimit];
   if((side==0||side==entry.side)&&(topic==0||topic==entry.topic))result.Add(entry.row);
  }
  return result.ToArray();
 }
 // Allow a previous settings UI to read unstyled entries.
 public static string[] ActivityRows(int filter)=>Array.ConvertAll(ActivityView(filter,0),r=>r[0]+"\n"+r[1]);
 static void JournalFailure(Exception ex){
  if(journalWarned)return;
  journalWarned=true;log?.LogWarning("AI activity entry skipped: "+ex.Message);
 }
 static void Report(string diagnostic,Action entry){
  Note(diagnostic);
  try{entry();}catch(Exception ex){JournalFailure(ex);}
 }
 static string JClean(string text,string fallback){
  if(string.IsNullOrWhiteSpace(text))return fallback;
  text=text.Replace("\n"," ").Replace("\r"," ").Replace("<","").Replace(">","").Trim();
  return text.Length>13?text.Substring(0,12)+"…":text;
 }
 static string JHero(string id,string fallback="장수"){
  if(!string.IsNullOrEmpty(id)&&OOAOLFDEOIM.DBFAOPOHEEP?.TryGetValue(id,out var h)==true)
   return JClean(h?.DJCAONNAOAG?.JAKHMPMGKHB(),fallback);
  return fallback;
 }
 static string JCity(string id){
  if(!string.IsNullOrEmpty(id)&&AKPDLMELHJO.GLCKKGJNMFO?.TryGetValue(id,out var c)==true)
   return JClean(c?.DJCAONNAOAG?.JAKHMPMGKHB(),"도시");
  return "야전";
 }
 static string JBuilding(string id){
  if(!string.IsNullOrEmpty(id)&&OOAOLFDEOIM.NFDNLJELMEC?.TryGetValue(id,out var b)==true)
   return JClean(b?.DJCAONNAOAG?.JAKHMPMGKHB(),"건물");
  return "건물";
 }
 static string JTeam(Wo_DeployTeamCtrl t)=>t&&(t.m_listHero?.Count??0)>0?JHero(t.m_listHero[0]?.GNBJMIDPNMF,"지원")+"대":"부대";
 static string JFaction(string id){string n=JHero(id,"타 세력");return n=="타 세력"?n:n+"군";}
 static string JMove(string source,string target)=>JCity(source)+" → "+JCity(target);
 static string JNum(long count)=>count.ToString("N0",CultureInfo.InvariantCulture);
 static string JDuty(string v)=>v switch {"Manage"=>"내정","Military"=>"군사","Security"=>"치안","Patrol"=>"순찰","Explore"=>"탐색",_=>"업무"};
 static string JDiplomacy(string v)=>v switch {"StopWar"=>"휴전","AskForHelp"=>"원군 요청","Ally1" or "Ally2"=>"동맹",_=>"외교"};
 static void Civil(DPEPLODJFLG city,string action,string detail)=>Record(city?.AMPFPDCFKML?.FCCCAEMCIEL,action,JCity(city?.GNBJMIDPNMF)+" · "+detail);
 static void Military(string faction,string action,string detail,long men=0)=>Record(faction,action,detail+(men>0?" · "+JNum(men)+"명":""),true);
 static void Record(string faction,string action,string detail,bool military=false){
  if(enabled?.Value!=true||string.IsNullOrEmpty(faction))return;
  string player=ManualFaction;
  bool own=faction==player;
  if(!own&&!military)return;
  long day=(long)Math.Max(0,FDJBDOAONLG.PLOCBFJAEHB)+1;
  var category=Classify(action,military);
  string title=day+"일차  "+(own?"아군":JFaction(faction))+"  ·  "+action;
  history[cursor]=(own?1:2,category.topic,new[]{title,detail,category.tone});
  cursor=(cursor+1)%JournalLimit;used=Math.Min(used+1,JournalLimit);TrimHistory();revision++;
 }
 static void JournalTreasury(string result){
  Note("treasury-auto "+result);
  try{
   if(result==null||!result.StartsWith("faction=",StringComparison.Ordinal))return;
   string faction=null;int count=0;
   foreach(string field in result.Split(' ')){
    if(field.StartsWith("faction="))faction=field.Substring(8);
    if(field.StartsWith("granted="))int.TryParse(field.Substring(8),out count);
   }
   if(count>0)Record(faction,"국고 분배","장수에게 물품 "+JNum(count)+"개 하사");
  }catch(Exception e){JournalFailure(e);}
 }
 // A gate can be encountered long after LeaveCity, including after loading a save.
 // Observe actual states independently of AI ownership of the next order.
 static readonly Dictionary<IntPtr,(int id,string faction,BCLMBKEEEMG state,IntPtr target,string location)> journalFront=new();
 static void JournalFront(Wo_DeployTeamCtrl t){
  try{
   if(!t||enabled?.Value!=true)return;
   var state=t.m_deployState;var key=t.Pointer;
   if(state!=BCLMBKEEEMG.PassSuppress&&state!=BCLMBKEEEMG.VillageSuppress&&state!=BCLMBKEEEMG.Battle){
    if(journalFront.Count>0)journalFront.Remove(key);return;
   }
   var pass=state==BCLMBKEEEMG.PassSuppress?t.m_targetPass:null;
   var village=state==BCLMBKEEEMG.VillageSuppress?t.m_targetVillage:null;
   var war=state==BCLMBKEEEMG.Battle?t.m_warInfo:null;
   var target=pass?.Pointer??village?.Pointer??war?.Pointer??IntPtr.Zero;
   if(target==IntPtr.Zero||t.m_isPrivate||t.IncludePlayer())return;
   string faction=t.m_belongPower;
   if(journalFront.TryGetValue(key,out var prev)&&prev.id==t.m_id&&prev.faction==faction&&prev.state==state&&prev.target==target)return;
   if(string.IsNullOrEmpty(faction)||!t.gameObject.activeSelf)return;
   string action,place;
   if(pass!=null){
    if(pass.m_belongPower==faction)return;
    action="관문 압제";place=JClean(pass.m_name?.JAKHMPMGKHB(),"관문");
   }else if(village!=null){
    if(village.m_village==null||village.m_village.FCCCAEMCIEL==faction)return;
    action="마을 압제";place=JClean(village.m_village.DJCAONNAOAG?.JAKHMPMGKHB(),"마을");
   }else{
    action=war.OMPCBHNDCGN==null?"야전 교전":"교전";
    place=war.OMPCBHNDCGN==null?"야전":JCity(war.OMPCBHNDCGN.GNBJMIDPNMF);
   }
   journalFront[key]=(t.m_id,faction,state,target,place);
   string name=JTeam(t);
   Military(faction,action,name+" · "+place,t.GetSoldierNum(false));
   Note($"journal-front team={t.m_id} leader={name} faction={faction} state={state} location={place}");
  }catch(Exception e){JournalFailure(e);}
 }
 static void JournalCaptured(Wo_DeployTeamCtrl t){
  try{
   if(!t||!journalFront.TryGetValue(t.Pointer,out var prev)||prev.id!=t.m_id||prev.faction!=t.m_belongPower)return;
   bool gate=prev.state==BCLMBKEEEMG.PassSuppress;
   if(!gate&&prev.state!=BCLMBKEEEMG.VillageSuppress)return;
   journalFront.Remove(t.Pointer);
   Military(prev.faction,gate?"관문 점령":"마을 점령",JTeam(t)+" · "+prev.location,t.GetSoldierNum(false));
  }catch(Exception e){JournalFailure(e);}
 }
 static bool JExcluded(Wo_DeployTeamCtrl t){
  if(!t||t.m_isPrivate||ManualInput||t.IncludePlayer())return true;
  // The journal must not renew or inherit a manual order in the save.
  var owner=t.m_belongPower;
  if(EONGLFEHIGF.EANNGHPLPOJ==null||string.IsNullOrEmpty(owner)||owner!=ManualFaction)return false;
  int until=QueueRead(ManualKey(owner,"team",t.m_id.ToString()));
  if(until!=0)return ManualPending(until,ManualNow);
  if(t.m_listHero!=null)foreach(var hero in t.m_listHero){
   if(hero==null)continue;
   string key=ManualKey(owner,"hero",hero.GNBJMIDPNMF);
   if(QueueRead(key+"/army")!=0&&ManualPending(QueueRead(key),ManualNow))return true;
  }
  return false;
 }
 static void JournalIntercept(Wo_DeployTeamCtrl t,Wo_DeployTeamCtrl target){
  try{if(t&&t.m_deployState==BCLMBKEEEMG.Expedition&&(t.m_listMovePos?.Count??0)>0&&!JExcluded(t))Military(t.m_belongPower,"요격 대상 변경",JTeam(t)+" → "+JTeam(target),t.GetSoldierNum(false));}catch(Exception e){JournalFailure(e);}
 }
 static void JournalDeparture(Wo_DeployTeamCtrl t,DPEPLODJFLG city){
  try{
   if(JExcluded(t)||capacityOrders.ContainsKey(t.Pointer))return;
   var id=t.m_belongPower;var dest=t.m_targetWarInfo?.OMPCBHNDCGN?.GNBJMIDPNMF??t.m_targetCity;
   bool hasCity=AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(dest??"",out var target);
   var owner=target?.AMPFPDCFKML?.FCCCAEMCIEL;
   var opponent=t.m_responseTeam?t.m_responseTeam:t.m_responseTeamAI?t.m_responseTeamAI:t.m_attackTarget;
   bool relief=missions.TryGetValue(t.Pointer,out var mission)&&mission.Id==t.m_id&&mission.Faction==id;
   bool allied=relief&&!string.IsNullOrEmpty(mission.Partner);
   bool guard=allyGuards.TryGetValue(t.Pointer,out var g)&&g.Id==t.m_id;
   string kind=guard?"동맹 요격":allied?"동맹 지원":
    coverOrders.ContainsKey(t.Pointer)?"후방 방어 지원":
    huntOrders.ContainsKey(t.Pointer)?"토벌":opponent?"요격":
    defenseOrders.ContainsKey(t.Pointer)?"방어":
    relief?"전투 지원":t.m_targetWarInfo!=null?"증원":
    attackOrders.ContainsKey(t.Pointer)?"공격":
    hasCity&&owner==id?(t.m_isEnterCity?"이동":"방어"):
    hasCity&&!t.m_isEnterCity&&FDJBDOAONLG.FNILOFPFKJE.TryGetValue(id,out var f)&&War(f,owner)?"공격":"출진";
   string where=JCity(city.GNBJMIDPNMF)+(opponent?" → "+JTeam(opponent):hasCity?" → "+JCity(dest):"");
   if(allied||guard)where+=" · "+JFaction(allied?mission.Partner:g.Ally);
   if(kind=="이동")Record(id,"이동 출발",JTeam(t)+" · "+where);
   else Military(id,kind=="출진"?kind:kind+" 출발",JTeam(t)+" · "+where,t.GetSoldierNum(false));
  }catch(Exception e){JournalFailure(e);}
 }
}
