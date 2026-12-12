using System;using System.Collections.Generic;using System.Linq;using System.Reflection;
using BepInEx;using BepInEx.Configuration;using BepInEx.Unity.IL2CPP;using HarmonyLib;using UnityEngine;
namespace Vow.Settings {
 [BepInPlugin("local.heroesvow.unifiedsettings","Heroes Vow governor settings","1.4.8")]
 [BepInDependency("local.heroesvow.treasuryawards",BepInDependency.DependencyFlags.SoftDependency)]
 [BepInDependency("local.heroesvow.governorwatch",BepInDependency.DependencyFlags.SoftDependency)]
 public sealed class UnifiedSettings:BasePlugin {
  internal static UnifiedSettings instance;
  public override void Load(){instance=this;SettingsPanel.BindShortcut(Config);NativeJournal.InstallMapInput();AddComponent<SettingsPanel>();SettingsPanel.Discover();Log.LogInfo("Governor settings 1.4.8 loaded. Shortcut: "+SettingsPanel.bindingText);}
 }
 public sealed class SettingsPanel:MonoBehaviour {
  public SettingsPanel(IntPtr p):base(p){}
  internal static readonly SettingsRegistry menu=new SettingsRegistry();
  static readonly Harmony patches=new Harmony("local.heroesvow.unifiedsettings");
  const BindingFlags Fields=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Static;
  static readonly Dictionary<MethodBase,FieldInfo> overlays=new Dictionary<MethodBase,FieldInfo>();
  static readonly List<FieldInfo> openFields=new List<FieldInfo>();
  static readonly HashSet<string> faults=new HashSet<string>();
  static readonly string[] modules={"GovernorWatch","TreasuryAwards","StrategicSupport"};
  static ConfigEntry<int> treasuryPercent;static Type governorApi;static int governorTab,recruitGender;static string recruitAmount="30",recruitMessage="";
  Vector2 scroll;float nextScan;
  static ConfigEntry<string> shortcut,logShortcut,journalPosition;
  static readonly PanelShortcut defaultLog=new(KeyCode.L,0);
  static PanelShortcut logBinding;
  static string logKeyText;
  static string reserveText,reserveFeedback;
  bool recordingLog;
  static PanelShortcut binding;
  internal static string bindingText;
  static readonly KeyCode[] keys=Enum.GetValues(typeof(KeyCode)).Cast<KeyCode>().Where(PanelShortcut.MainKey).Distinct().ToArray();
  bool recording,editingAmount;
  string keyNotice;
  internal static void BindShortcut(ConfigFile config){
   shortcut=config.Bind("Controls","ToggleSettings","F12","Open or close governor settings. Example: Ctrl+Shift+K");
   binding=PanelShortcut.Parse(shortcut.Value);bindingText=binding.ToString();
   logShortcut=config.Bind("Controls","ToggleActivityLog","L","Expand or collapse the AI journal.");
   journalPosition=config.Bind("Controls","ActivityPosition","","AI journal position as fractions of free screen space (0..10000).");
   var pos=journalPosition.Value.Split(',');
   moved=pos.Length==2&&int.TryParse(pos[0],out savedX)&&int.TryParse(pos[1],out savedY);
   logBinding=PanelShortcut.Parse(logShortcut.Value,defaultLog);
   if(logBinding.Equals(binding))logBinding=binding.Equals(defaultLog)?new PanelShortcut(KeyCode.L,1):defaultLog;
   logKeyText=logBinding.ToString();
  }
  static int Modifiers()=>
   (Input.GetKey(KeyCode.LeftControl)||Input.GetKey(KeyCode.RightControl)?1:0)|
   (Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift)?2:0)|
   (Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt)?4:0);
  void SaveKey(PanelShortcut next,bool journal){
   if(next.Equals(journal?binding:logBinding)){keyNotice="두 단축키는 다르게 지정하세요.";return;}
   if(!next.Valid){keyNotice="다른 모드가 사용하는 키입니다. 다시 입력하세요.";return;}
   if(journal){logBinding=next;logKeyText=next.ToString();logShortcut.Value=logKeyText;}
   else{binding=next;bindingText=next.ToString();shortcut.Value=bindingText;}
   recording=false;keyNotice=null;
  }
  void ClosePanel(){
   menu.open=false;recording=false;editingAmount=false;keyNotice=null;
   foreach(var field in openFields)field.SetValue(null,false);
  }
  internal static void Discover(){
   foreach(var assembly in AppDomain.CurrentDomain.GetAssemblies()){
    if(!modules.Contains(assembly.GetName().Name))continue;
    try{
     if(assembly.GetName().Name=="StrategicSupport"){
      governorApi=assembly.GetType("StrategicSupport");menu.Add("R","도독 AI",Governor);continue;
     }
     if(assembly.GetName().Name=="TreasuryAwards"){
      var entry=assembly.GetType("TreasuryAwards")?.GetField("RecipientPercent",Fields)?.GetValue(null) as ConfigEntry<int>;
      if(entry!=null){treasuryPercent=entry;menu.Add("R","도독 AI",Governor);}
      continue;
     }
     foreach(var type in assembly.GetTypes()){
     if(type.Name!="Panel")continue;
     var gui=type.GetMethod("OnGUI",BindingFlags.Public|BindingFlags.Instance);
     if(gui==null||overlays.ContainsKey(gui))continue;
     if(type.Name=="Panel"){
      var draw=type.GetField("Draw",Fields);var key=type.GetField("key",Fields)?.GetValue(null) as string;
      var opened=type.GetField("opened",Fields);var title=type.GetField("title",Fields)?.GetValue(null) as string;
      if(draw?.GetValue(null) is not Action||key==null||opened?.FieldType!=typeof(bool))continue;
      patches.Patch(gui,prefix:new HarmonyMethod(typeof(SettingsPanel),nameof(LegacyGUI)));
      overlays.Add(gui,type.GetField("Overlay",Fields));openFields.Add(opened);
      // Hide controls only; retain each module's updates and gameplay overlays.
      if(key=="G")continue;
      menu.Add(key,title,()=>((Action)draw.GetValue(null))?.Invoke());
     }
     UnifiedSettings.instance.Log.LogInfo("Settings UI registered: "+assembly.GetName().Name+" / "+type.FullName);
    }}catch(Exception e){Fault(assembly.GetName().Name,e);}
   }
  }
  static bool LegacyGUI(MethodBase __originalMethod){
   if(!overlays.TryGetValue(__originalMethod,out var field))return true;
   // Timers/map forecasts are gameplay overlays, not settings windows.
   try{(field?.GetValue(null) as Action)?.Invoke();}catch(Exception e){Fault("overlay "+__originalMethod.DeclaringType.FullName,e);}
   return false;
  }
  static void Fault(string name,Exception e){if(faults.Add(name))UnifiedSettings.instance.Log.LogError(name+": "+e);}
  public void Update(){
   NativeJournal.PollHandle();
   if(recording){
    if(!menu.open||Input.GetKeyDown(KeyCode.Escape)){recording=false;keyNotice=null;return;}
    if(Input.anyKeyDown)foreach(var key in keys)if(Input.GetKeyDown(key)){SaveKey(new PanelShortcut(key,Modifiers()),recordingLog);break;}
    return;
   }
   if(!menu.open&&Input.GetKeyDown(logBinding.key)&&logBinding.modifiers==Modifiers()&&!NativeJournal.Typing()){
    if(journalCity!=null)journalCity=null;
    journalOpen=!journalOpen;ResetJournalPage();return;
   }
   if(!menu.open&&journalCity!=null&&Input.GetKeyDown(KeyCode.Escape)){journalCity=null;ResetJournalPage();return;}
   if(!Input.GetKeyDown(binding.key)||binding.modifiers!=Modifiers())return;
   if(menu.open){
    if(editingAmount&&binding.modifiers==0&&(int)binding.key<(int)KeyCode.F1)return;
    ClosePanel();
   }else if(!NativeJournal.Typing()){dragging=false;menu.open=true;scroll=Vector2.zero;}
  }
  public void LateUpdate(){
   NativeJournal.Tick();
   LayoutJournal();
   NativeJournal.SyncShield();
   if(Time.unscaledTime>=nextScan){nextScan=Time.unscaledTime+2;Discover();}
   // Synchronize convenience panels only; never touch the independent parry input gate.
   foreach(var field in openFields)field.SetValue(null,menu.open);
  }
  public void OnGUI(){
   if(!menu.open){DrawJournal();return;}
   if(menu.tabs.Count==0)return;
   var oldMatrix=GUI.matrix;var oldColor=GUI.color;var oldBackground=GUI.backgroundColor;
   try{
    GUI.matrix=Matrix4x4.Scale(new Vector3(SettingsLayout.Zoom,SettingsLayout.Zoom,1));
    GUI.backgroundColor=Color.white;
    DrawPanel();
   }finally{GUI.matrix=oldMatrix;GUI.color=oldColor;GUI.backgroundColor=oldBackground;}
  }
  void DrawPanel(){
   var layout=new SettingsLayout(Screen.width,Screen.height,menu.tabs.Count);
   var box=new Rect(layout.x,layout.y,layout.width,layout.height);
   GUI.color=new Color(.075f,.092f,.112f,1f);GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=Color.white;
   GUI.Box(box,"");
   GUI.Label(new Rect(box.x+12,box.y+8,box.width-86,24),keyNotice??(recording?"새 단축키를 누르세요 · Ctrl / Shift / Alt 조합 가능 · Esc 취소":"도독 AI · 국고 · 등용"));
   if(GUI.Button(new Rect(box.xMax-66,box.y+5,58,26),"닫기")){ClosePanel();return;}
   float resetWidth=92,keyWidth=Math.Min(250,(box.width-24-resetWidth)*.64f);
   float tabWidth=(box.width-28-keyWidth-resetWidth)/Math.Min(layout.columns,menu.tabs.Count);
   for(int i=0;i<menu.tabs.Count;i++){
    var tab=menu.tabs[i];var r=new Rect(box.x+10+(i%layout.columns)*tabWidth,box.y+36+(i/layout.columns)*34,tabWidth-4,30);
    var old=GUI.backgroundColor;if(tab.key==menu.selected)GUI.backgroundColor=new Color(.5f,.8f,1);
    bool clicked=GUI.Button(r,tab.title);GUI.backgroundColor=old;
    if(clicked&&menu.selected!=tab.key){menu.Select(tab.key);scroll=Vector2.zero;AppDomain.CurrentDomain.SetData("HeroesVow.Expansion.SettingsTab",tab.key);return;}
   }
   if(GUI.Button(new Rect(box.xMax-14-resetWidth-keyWidth,box.y+36,keyWidth,30),recording&&!recordingLog?"입력 취소":"단축키 변경 · "+bindingText)){
    recording=!recording||recordingLog;recordingLog=false;keyNotice=null;GUI.FocusControl(null);editingAmount=false;
   }
   if(GUI.Button(new Rect(box.xMax-10-resetWidth,box.y+36,resetWidth,30),"기본키 F12"))SaveKey(PanelShortcut.Default,false);
   GUI.Label(new Rect(box.x+12,box.y+73,box.width-keyWidth-resetWidth-26,25),"AI 행동 기록");
   if(GUI.Button(new Rect(box.xMax-14-resetWidth-keyWidth,box.y+70,keyWidth,30),recording&&recordingLog?"입력 취소":"기록 단축키 변경 · "+logKeyText)){
    recording=!recording||!recordingLog;recordingLog=true;keyNotice=null;GUI.FocusControl(null);editingAmount=false;
   }
   if(GUI.Button(new Rect(box.xMax-10-resetWidth,box.y+70,resetWidth,30),"기본키 L"))SaveKey(defaultLog,true);
   GUILayout.BeginArea(new Rect(box.x+12,box.y+layout.contentY,box.width-24,layout.contentHeight));
   try{scroll=GUILayout.BeginScrollView(scroll);try{menu.DrawSelected();editingAmount=(governorTab==1&&GUI.GetNameOfFocusedControl()=="HVRecruitAmount")||(governorTab==4&&GUI.GetNameOfFocusedControl()=="HVReserve");}finally{GUILayout.EndScrollView();}}finally{GUILayout.EndArea();}
  }
  static object GovernorCall(string name,params object[] args){try{return governorApi?.GetMethod(name,BindingFlags.Public|BindingFlags.Static)?.Invoke(null,args);}catch(Exception e){Fault("governor "+name,e);return "처리를 완료하지 못했습니다. 로그를 확인해 주세요.";}}
  static void Governor(){
   GUILayout.BeginHorizontal();if(GUILayout.Button("국고 분배"))governorTab=0;if(GUILayout.Button("자동 등용"))governorTab=1;if(GUILayout.Button("보고 설정"))governorTab=2;if(GUILayout.Button("장수 배치"))governorTab=3;if(GUILayout.Button("책략 사용"))governorTab=4;GUILayout.EndHorizontal();
   if(governorTab==4){StrategyBudget();return;}
   if(governorTab==3){OfficerDeployment();return;}
   if(governorTab==2){ArrivalReports();return;}
   if(governorTab==0){if(treasuryPercent!=null)Treasury();else GUILayout.Label("국고 분배 모드 로딩 대기");return;}
   if(governorApi?.GetMethod("RecruitmentQueueRows")==null){GUILayout.Label("목록형 자동 등용을 지원하는 도독 AI 버전이 필요합니다.");return;}
   GUILayout.Label((string)GovernorCall("RecruitmentQueueStatus"));
   GUILayout.BeginHorizontal();if(GUILayout.Toggle(recruitGender==0,"전체"))recruitGender=0;if(GUILayout.Toggle(recruitGender==1,"남성만"))recruitGender=1;if(GUILayout.Toggle(recruitGender==2,"여성만"))recruitGender=2;GUILayout.EndHorizontal();
   GUILayout.Label("실제 합류 목표 인원 · 능력이 높은 재야 장수와 포로 우선");GUI.SetNextControlName("HVRecruitAmount");recruitAmount=GUILayout.TextField(recruitAmount,4);
   if(GUILayout.Button("예약 등록"))recruitMessage=int.TryParse(recruitAmount,out int count)?(string)GovernorCall("StartRecruitmentQueue",count,recruitGender):"인원을 숫자로 입력해 주세요.";
   GUILayout.Label("위에서부터 하나씩 실행합니다. 선두 예약 중지 시 뒤 예약도 대기합니다.");
   var rows=GovernorCall("RecruitmentQueueRows") as string[][];int changed=0;string operation=null;
   if(rows==null||rows.Length==0)GUILayout.Label("등록된 예약이 없습니다.");
   else foreach(var row in rows){
    if(row==null||row.Length<7||!int.TryParse(row[0],out int id))continue;
    var color=GUI.backgroundColor;GUI.backgroundColor=row[6]=="2"?new Color(.9f,.75f,.4f):row[4].StartsWith("실행 중")?new Color(.4f,.85f,.55f):color;
    GUILayout.BeginVertical("box");GUI.backgroundColor=color;
    try{
     GUILayout.BeginHorizontal();GUILayout.Label("#"+id+" · "+row[1]+" · 성공 "+row[2]);if(GUILayout.Button("X",GUILayout.Width(32))){changed=id;operation="cancel";}GUILayout.EndHorizontal();
     GUILayout.Label(row[4]+"  |  진행 중 임무 "+row[3]+"명");
     if(!string.IsNullOrEmpty(row[5])&&GUILayout.Button(row[5])){changed=id;operation=row[5]=="중지"?"pause":"resume";}
    }finally{GUILayout.EndVertical();}
   }
   if(operation!=null)recruitMessage=(string)(operation=="cancel"?GovernorCall("CancelRecruitmentQueue",changed):GovernorCall("SetRecruitmentQueuePaused",changed,operation=="pause"));
   GUILayout.Label("X: 새 파견 종료. 이미 진행 중인 임무를 정리한 뒤 다음 예약으로 넘어갑니다. 완료 항목의 X는 목록에서 제거합니다.");
   if(!string.IsNullOrEmpty(recruitMessage))GUILayout.Label(recruitMessage);
  }
  internal static bool journalOpen;
  internal static string journalCity;
  static string cityTitle;
  static int filter,topic,page,lastRev=-1,lastCount;
  static float readAt;
  static bool dragging,moved,pressed,handleVisible;
  static int savedX,savedY;
  static float grabX,grabY,pressX,pressY,freeX,freeY,handleZoom;
  static Rect hitHandle;
  static bool surfaceVisible,surfaceFolded,surfaceCity;
  static Rect surface;
  static int capturedButtons;
  internal static bool HasGesture=>capturedButtons!=0;
  internal static bool Surface(out Rect bounds,out bool circle){
   bounds=surface;circle=surfaceFolded;
   return surfaceVisible&&!menu.open&&surfaceCity==(journalCity!=null)&&(surfaceCity||circle!=journalOpen);
  }
  internal static bool OverJournal(float x,float y){
   if(!Surface(out var r,out bool circle))return false;
   float dx=x-r.x,dy=y-r.y;
   if(dx<0||dy<0||dx>=r.width||dy>=r.height)return false;
   if(!circle)return true;
   float radius=r.width*.5f;dx-=radius;dy-=radius;
   return dx*dx+dy*dy<=radius*radius;
  }
  // Button ownership is decided on press, independently of the draw event.
  // Keep the release frame even when the pointer has already left the panel.
  internal static bool RoutePointer(float x,float y,int down,int held,int up,bool wheel){
   bool over=OverJournal(x,y);
   if(over)capturedButtons|=down;
   int active=capturedButtons;
   capturedButtons&=held&~up;
   if((active&1)!=0)
    HandlePointer(x,y,(down&1)!=0,(held&1)!=0,(up&1)!=0);
   return active!=0||(over&&wheel);
  }
  static string[][] rows=Array.Empty<string[]>();
  static readonly string[] sides={"전체","아군","타 세력"},topics={"전체 분야","전투","책략","연구"};
  static void ResetJournalPage(){dragging=false;page=0;lastRev=-1;readAt=0;rows=Array.Empty<string[]>();}
  internal static void EndJournalSession(){
   CancelHandle();journalOpen=false;journalCity=null;cityTitle=null;filter=topic=lastCount=0;ResetJournalPage();GovernorCall("ClearActivity");
  }
  internal static void OpenCityJournal(string id){
   journalCity=id;cityTitle=GovernorCall("CityJournalName",id) as string??"도시";ResetJournalPage();
  }
  const float Heading=105,Footer=34,RowHeight=40;
  static float JournalZoom()=>Mathf.Clamp(Screen.height/1080f,1,1.28f);
  static int PageSize(float bottom)=>Math.Min(20,(int)((bottom-Heading-Footer-5)/RowHeight));
  static void SyncCapacity(int count){
   if(count<1||lastCount==count)return;
   GovernorCall("SetActivityPageSize",count);lastCount=count;readAt=0;lastRev=-1;
  }
  static string[] SplitRow(string line){
   int at=line.IndexOf('\n');
   return at<0?new[]{line,"","normal"}:new[]{line.Substring(0,at),line.Substring(at+1),"normal"};
  }
  static void RefreshJournal(bool city,int count){
   if(Time.unscaledTime<readAt)return;
   readAt=Time.unscaledTime+.35f;
   int rev=GovernorCall(city?"CityJournalRevision":"ActivityRevision") is int r?r:0;
   if(lastRev==rev)return;
   var previous=page!=0&&page*count<rows.Length?rows[page*count]:null;
   var view=city?null:GovernorCall("ActivityView",filter,topic) as string[][];
   rows=view??Array.ConvertAll((city?GovernorCall("CityJournalRows",journalCity):GovernorCall("ActivityRows",filter)) as string[]??Array.Empty<string>(),SplitRow);
   // Keep the viewed entry on screen as new results arrive, without retaining expired entries.
   if(previous!=null&&view!=null){int index=Array.IndexOf(view,previous);if(index>=0)page=index/count;}
   lastRev=rev;
  }
  static bool DrawFilter(float x,float y,float width,string[] labels,ref int selected){
   float slot=(width-10)/labels.Length;
   for(int i=0;i<labels.Length;i++){
    GUI.backgroundColor=selected==i?new Color(.45f,.84f,.97f):Color.white;
    if(GUI.Button(new Rect(x+5+i*slot,y,slot-2,25),labels[i])){
     selected=i;ResetJournalPage();return true;
    }
   }
   GUI.backgroundColor=Color.white;return false;
  }
  // Only a press originating inside the disc owns a gesture. Track it until
  // release even outside the window. Do not toggle after a drag back to origin.
  internal static bool HandlePointer(float mouseX,float mouseY,bool down,bool held,bool up){
   if(!pressed&&(!down||!handleVisible||menu.open||journalCity!=null))return false;
   float px=mouseX/handleZoom,py=mouseY/handleZoom;
   float rx=px-hitHandle.x-21,ry=py-hitHandle.y-21;
   bool inside=rx*rx+ry*ry<=441;
   if(!pressed){
    if(!inside)return false;
    pressed=true;dragging=false;pressX=px;pressY=py;
    grabX=px-hitHandle.x+5;grabY=py-hitHandle.y+4;
   }
   if(menu.open||journalCity!=null||!handleVisible||(!held&&!up&&!down)){
    dragging=pressed=false;return true;
   }
   float mx=px-pressX,my=py-pressY;
   if(mx*mx+my*my>=25)dragging=true;
   if(dragging){
    savedX=Mathf.RoundToInt(Mathf.Clamp((px-grabX-5)/freeX,0,1)*10000);
    savedY=Mathf.RoundToInt(Mathf.Clamp((py-grabY-5)/freeY,0,1)*10000);
    moved=true;
   }
   if(up){
    pressed=false;
    if(dragging){dragging=false;journalPosition.Value=savedX+","+savedY;}
    else if(inside){journalOpen=!journalOpen;ResetJournalPage();}
   }
   return true;
  }
  internal static void CancelHandle(){dragging=pressed=handleVisible=surfaceVisible=false;capturedButtons=0;}
  static int layoutFrame=-1,visibleRows;
  static Rect panel;
  static float panelZoom;
  static void SetJournalBounds(bool city,float zoom,float width,float height,float x,float y){
   if(!city){
    freeX=Math.Max(1,Screen.width/zoom-width-10);freeY=Math.Max(1,Screen.height/zoom-height-10);
    if(moved){x=5+freeX*Mathf.Clamp(savedX,0,10000)/10000f;y=5+freeY*Mathf.Clamp(savedY,0,10000)/10000f;}
    hitHandle=new Rect(x+5,y+4,42,42);handleZoom=zoom;handleVisible=true;
   }
   surfaceCity=city;surfaceFolded=!city&&!journalOpen;
   surface=surfaceFolded?new Rect(hitHandle.x*zoom,hitHandle.y*zoom,hitHandle.width*zoom,hitHandle.height*zoom)
                        :new Rect(x*zoom,y*zoom,width*zoom,height*zoom);
   panel=new Rect(x,y,width,height);panelZoom=zoom;surfaceVisible=true;
  }
  static void JournalWheel(int pages){
   var e=Event.current;if(e==null||e.type!=EventType.ScrollWheel)return;
   if(OverJournal(e.mousePosition.x,e.mousePosition.y)){
    if(!surfaceFolded)page=Mathf.Clamp(page+Math.Sign(e.delta.y),0,pages-1);
    e.Use();
   }
  }
  // The raycast surface and the rendered panel must use the same bounds
  // on the very first frame of opening, folding or moving.
  static void LayoutJournal(){
   layoutFrame=Time.frameCount;
   handleVisible=surfaceVisible=false;
   if(menu.open||governorApi==null)return;
   bool city=journalCity!=null,folded=!city&&!journalOpen;
   float w=Screen.width,h=Screen.height,zoom=JournalZoom();
   float left,right,top;
   if(city){left=w*.64f;right=w-12;top=h*.77f;}
   else if(!(folded?NativeJournal.FoldedPosition(out left,out right,out top):NativeJournal.Position(out left,out right,out top))){dragging=false;return;}
   float screen=w/zoom,bottom=top/zoom-5;
   float width=Math.Min(screen*.44f,Math.Max(350,Math.Min(510,(right-left)/zoom)));
   float x=left+right>w?Mathf.Clamp(right/zoom-width,screen*.54f,screen-width-5):Mathf.Clamp(left/zoom,5,screen*.46f-width);
   float header=city?34:Heading;
   int count=city?Math.Min(10,(int)((bottom-header-Footer-5)/RowHeight)):PageSize(bottom);
   if(count<1){dragging=false;return;}
   if(!city)SyncCapacity(count);
   visibleRows=count;
   float height=header+RowHeight*count+Footer;
   SetJournalBounds(city,zoom,width,height,x,bottom-height);
  }
  static void DrawJournal(){
   if(layoutFrame!=Time.frameCount)LayoutJournal();
   if(!Surface(out _,out bool folded))return;
   bool city=surfaceCity;int count=visibleRows;
   float x=panel.x,y=panel.y,width=panel.width,height=panel.height,bottom=y+height;
   float header=city?34:Heading,zoom=panelZoom;
   if(!folded)RefreshJournal(city,count);
   int pages=Math.Max(1,(rows.Length+count-1)/count);
   if(!city)pages=Math.Min(50,pages);
   page=Math.Min(page,pages-1);
   var matrix=GUI.matrix;var color=GUI.color;var bg=GUI.backgroundColor;
   try{
    JournalWheel(pages);
    GUI.matrix=Matrix4x4.Scale(new Vector3(zoom,zoom,1));
    GUI.color=new Color(.045f,.067f,.079f,.96f);
    if(!folded)GUI.DrawTexture(new Rect(x,y,width,height),Texture2D.whiteTexture);
    GUI.backgroundColor=Color.white;GUI.color=Color.white;
    if(!city)NativeJournal.DrawDisc(hitHandle,pressed);
    if(folded)return;
    GUI.color=new Color(.98f,.84f,.51f);
    GUI.Label(new Rect(x+(city?10:57),y+(city?5:14),width-(city?72:67),25),city?cityTitle+" · 건설 기록":"AI 행동 기록  ["+logKeyText+"]");
    GUI.color=Color.white;
    if(city&&GUI.Button(new Rect(x+width-61,y+4,56,24),"닫기")){
     journalCity=null;ResetJournalPage();return;
    }
    if(!city&&(DrawFilter(x,y+49,width,sides,ref filter)||DrawFilter(x,y+77,width,topics,ref topic)))return;
    if(rows.Length==0)GUI.Label(new Rect(x+10,y+header,width-20,40),city?"이번 게임에서 확인한 건설 내역이 없습니다.":"아직 기록된 행동이 없습니다.");
    for(int i=0;i<count&&page*count+i<rows.Length;i++){
     float line=y+header+i*RowHeight;
     if(i%2==0){GUI.color=new Color(.17f,.24f,.26f,.52f);GUI.DrawTexture(new Rect(x+5,line,width-10,RowHeight-1),Texture2D.whiteTexture);}
     var row=rows[page*count+i];
     var tone=row[2]=="red"?new Color(1,.40f,.35f):row[2]=="gold"?new Color(1,.87f,.21f):Color.white;
     GUI.color=row[2]=="normal"?new Color(.65f,.87f,1f):tone;GUI.Label(new Rect(x+10,line,width-18,20),row[0]);
     GUI.color=tone;GUI.Label(new Rect(x+10,line+18,width-18,22),row[1]);
    }
    GUI.color=Color.white;
    if(GUI.Button(new Rect(x+5,bottom-30,54,25),"최신"))ResetJournalPage();
    GUI.Label(new Rect(x+65,bottom-28,78,24),(page+1)+" / "+pages);
    if(!city&&moved&&GUI.Button(new Rect(x+width-184,bottom-30,66,25),"원위치")){moved=false;journalPosition.Value="";}
    if(GUI.Button(new Rect(x+width-114,bottom-30,53,25),"이전")&&page>0)page--;
    if(GUI.Button(new Rect(x+width-58,bottom-30,53,25),"다음")&&page+1<pages)page++;
   }catch(Exception e){Fault("journal",e);}finally{
    GUI.matrix=matrix;GUI.color=color;GUI.backgroundColor=bg;
    // Let the journal's own IMGUI buttons process the event first.
    var evt=Event.current;
    if(evt!=null&&(evt.type==EventType.MouseDown||evt.type==EventType.MouseDrag||evt.type==EventType.MouseUp)
       &&(HasGesture||OverJournal(evt.mousePosition.x,evt.mousePosition.y)))evt.Use();
   }
  }
  static void StrategyBudget(){
   var min=governorApi?.GetField("PlayerStrategyReserve",Fields)?.GetValue(null) as ConfigEntry<int>;
   var free=governorApi?.GetField("UnlimitedPlayerStrategy",Fields)?.GetValue(null) as ConfigEntry<bool>;
   if(min==null||free==null){GUILayout.Label("책략 사용 설정을 지원하는 도독 AI가 필요합니다.");return;}
   bool serving=GovernorCall("HasStrategyFaction") is true;
   GUILayout.Label("내 세력 AI가 남겨 둘 책략 포인트");
   if(!serving)GUILayout.Label("현재 소속 세력 없음 · 하야·재야 중에는 제한이 해제됩니다. 임관 시 다시 적용됩니다.");
   bool unlimited=GUILayout.Toggle(free.Value,"제한 해제 · AI가 전부 사용해도 됨");
   if(unlimited!=free.Value){free.Value=unlimited;reserveFeedback=null;}
   if(unlimited)GUILayout.Label("현재 제한 없음 · 체크를 해제하면 "+min.Value+"점을 다시 남깁니다.");
   else{
    GUILayout.Label((serving?"현재 보호 중  ":"임관 후 보호  ")+min.Value+"점   ·   이보다 적으면 AI가 추가로 쓰지 않습니다.");
    GUILayout.BeginHorizontal();GUI.SetNextControlName("HVReserve");reserveText=GUILayout.TextField(reserveText??min.Value.ToString(),6);
    if(GUILayout.Button("점수 적용")){
     if(int.TryParse(reserveText,out int points)&&points>=1&&points<=999999){min.Value=points;reserveText=points.ToString();reserveFeedback="저장했습니다.";}
     else reserveFeedback="1~999999 사이의 정수를 입력하세요.";
    }
    if(GUILayout.Button("기본 100점")){min.Value=100;reserveText="100";reserveFeedback=null;}
    GUILayout.EndHorizontal();if(reserveFeedback!=null)GUILayout.Label(reserveFeedback);
   }
   GUILayout.Label("도독 AI의 책략과 건설 비용에 적용됩니다. 직접 쓰는 책략과 다른 세력은 제한하지 않습니다.");
   GUILayout.Label("이미 사용 중인 책략의 유지비는 게임 규칙을 따릅니다.");
  }
  static void OfficerDeployment(){
   GUILayout.Label("같은 세력의 도독 배정 도시 전체 사이에서 자동 배치합니다. 주인공 태수·도독 도시는 제외합니다.");
   var training=governorApi?.GetField("ProtectFamilyPrivateTraining",Fields)?.GetValue(null) as ConfigEntry<bool>;
   var family=governorApi?.GetField("ExcludeFamilyAutoRelocation",Fields)?.GetValue(null) as ConfigEntry<bool>;
   if(training==null||family==null){GUILayout.Label("장수 배치 보호를 지원하는 도독 AI 버전이 필요합니다.");return;}
   bool value=GUILayout.Toggle(training.Value,"사병 육성 중인 가문 장수 보호");if(value!=training.Value)training.Value=value;
   GUILayout.Label("사병 모집·훈련이 남아 있는 담당 장수의 자동 전근을 막습니다. 육성이 끝나면 다시 배치 후보에 포함합니다.");
   value=GUILayout.Toggle(family.Value,"가문 장수 전체 자동 전근 제외");if(value!=family.Value)family.Value=value;
   GUILayout.Label("켜면 육성 여부와 관계없이 내 가문 장수 전체를 자동 전근에서 제외합니다.");
   GUILayout.Label("군주의 부하로 임관 중이어도 적용 · 직접 내리는 이동 명령은 허용");
   GUILayout.Label("변경 즉시 저장·적용 · 이미 이동 중인 장수는 자동 복귀시키지 않습니다.");
  }
  static void ArrivalReports(){
   var ordinary=governorApi?.GetField("ShowCityArrivalReport",Fields)?.GetValue(null) as ConfigEntry<bool>;
   var capacity=governorApi?.GetField("ShowCityCapacityReport",Fields)?.GetValue(null) as ConfigEntry<bool>;
   if(ordinary==null||capacity==null){GUILayout.Label("보고 설정을 지원하는 도독 AI 버전이 필요합니다.");return;}
   bool show=GUILayout.Toggle(ordinary.Value,"부대 입성 보고 표시");if(show!=ordinary.Value)ordinary.Value=show;
   GUILayout.Label("일반 입성 보고창 · 켜도 바닐라 전령 보고 설정을 따릅니다.");
   show=GUILayout.Toggle(capacity.Value,"병력 수용량 초과 보고 표시");if(show!=capacity.Value)capacity.Value=show;
   GUILayout.Label("입성 시 수용량 초과 보고창 · 바닐라 설정과 별도로 끌 수 있습니다.");
   GUILayout.Label("변경 즉시 저장·적용 · 이미 열린 보고창은 유지됩니다.");
   GUILayout.Label("보고창만 제어합니다. 부대 입성·병력 수용량·초과 병력 처리는 그대로입니다.");
  }
  static void Treasury(){
   Slider("분배 대상 · 능력치 상위 (%)",treasuryPercent,1,100);
   GUILayout.Label("자동 분배: 도독 배정 지역 장수만 · 주인공 태수·도독 도시 제외 · 수동 분배는 기존 범위");
   GUILayout.Label("다음 자동분배 실행부터 적용 · 주인공 제외 · 인원 올림");
   GUILayout.Label("현재 장비보다 확실히 개선되는 장비만 · 무기는 현재와 같은 종류");
   GUILayout.Label("무력/지력 성향에 맞는 성장 소비품 우선 · 남은 빈칸은 가격순");
  }
  static void Slider(string label,ConfigEntry<int> entry,int min,int max){GUILayout.Label(label+"  "+entry.Value);int n=Mathf.Clamp(Mathf.RoundToInt(GUILayout.HorizontalSlider(entry.Value,min,max)),min,max);if(n!=entry.Value)entry.Value=n;}
 }
}
