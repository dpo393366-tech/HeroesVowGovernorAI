using System;using System.IO;using System.Linq;using System.Reflection;using System.Runtime.Loader;using System.Collections.Generic;using Vow.Settings;
namespace Vow.Settings {
 static class NativeJournal{
  public static bool typing,away;
  public static bool FoldedPosition(out float l,out float r,out float t)=>Position(out l,out r,out t)&&!away;
  public static bool Typing()=>typing;
  public static void Tick(){}
  public static void InstallMapInput(){}
  public static void PollHandle(){}
  public static void SyncShield(){}
  public static void DrawDisc(UnityEngine.Rect r,bool pressed){UnityEngine.GUI.handle=r;}
  public static bool Position(out float l,out float r,out float t){l=950;r=1270;t=475;return true;}
 }
}
class SettingsTest {
 static void Check(bool b,string s){if(!b)throw new Exception(s);Console.WriteLine("PASS "+s);}
 static void Main(){AssemblyLoadContext.Default.Resolving+=(c,n)=>{string p=Path.Combine(Environment.GetEnvironmentVariable("HV_BEPINEX"),"core",n.Name+".dll");return File.Exists(p)?c.LoadFromAssemblyPath(p):null;};Run();}
 static void Run(){
  string[] names={"DuelCounters","FieldEncounters","ReserveWaves","GovernorWatch","EnemyTempo","DuelAggression","FramePacing","DodgeLimit"};string[] keys={"T","E","W","G","U","C","X"};
  var types=new List<Type>();var instances=new List<object>();var draws=new Dictionary<string,int>();int overlay=0;
  for(int i=0;i<names.Length;i++){
   var a=Assembly.LoadFrom(Path.GetFullPath("settings-test/"+names[i]+".dll"));var t=a.GetType(i==7?"Vow.Dodge.DodgePanel":"Fake.Panel");types.Add(t);instances.Add(Activator.CreateInstance(t));
   if(i<7){string k=keys[i];draws[k]=0;t.GetField("key").SetValue(null,k);t.GetField("title").SetValue(null,k);t.GetField("Draw").SetValue(null,(Action)(()=>draws[k]++));t.GetField("Overlay").SetValue(null,(Action)(()=>overlay++));}
  }
  var treasury=Assembly.LoadFrom(Path.GetFullPath("settings-test/TreasuryAwards.dll")).GetType("TreasuryAwards");
  var recipient=(BepInEx.Configuration.ConfigEntry<int>)treasury.GetField("RecipientPercent").GetValue(null);
  var governor=Assembly.LoadFrom(Path.GetFullPath("settings-test/StrategicSupport.dll")).GetType("StrategicSupport");
  new UnifiedSettings().Load();var ui=new SettingsPanel(IntPtr.Zero);var menu=SettingsPanel.menu;
  Check(menu.tabs.Select(x=>x.key).SequenceEqual(new[]{"R"}),"F12 exposes only existing convenience tabs");
  Check(!menu.Select("T")&&!menu.Select("Q"),"parry and dodge never attach to F12");
  SettingsPanel.Discover();Check(menu.tabs.Count==1,"repeated discovery is idempotent");
  for(int i=0;i<types.Count;i++)types[i].GetMethod("OnGUI").Invoke(instances[i],null);
  Check((int)types[3].GetField("originalDraws").GetValue(null)==0&&(int)types[1].GetField("originalDraws").GetValue(null)==1&&(int)types[2].GetField("originalDraws").GetValue(null)==1,"convenience legacy windows intercepted");
  Check((int)types[0].GetField("originalDraws").GetValue(null)==1&&(int)types[7].GetField("originalDraws").GetValue(null)==1,"independent parry and dodge rendering untouched");
  Check(overlay==7,"all gameplay overlays still run");
  UnityEngine.Input.f11=true;ui.Update();for(int i=0;i<types.Count;i++)types[i].GetMethod("Update").Invoke(instances[i],null);ui.LateUpdate();UnityEngine.Input.f11=false;
  Check(!menu.open,"F11 does not open convenience settings");Check((bool)types[0].GetField("opened").GetValue(null),"F11 still opens parry");
  Check(types.Skip(1).Take(3).All(t=>!(bool)t.GetField("opened").GetValue(null)),"F11 leaves convenience panels closed");
  UnityEngine.Input.f12=true;ui.Update();for(int i=0;i<types.Count;i++)types[i].GetMethod("Update").Invoke(instances[i],null);ui.LateUpdate();UnityEngine.Input.f12=false;
  Check(menu.open&&types.Skip(1).Take(3).All(t=>(bool)t.GetField("opened").GetValue(null)),"F12 opens convenience UI and synchronizes owned gates");
  Check((bool)types[0].GetField("opened").GetValue(null),"F12 does not change parry open state");
  menu.Select("R");UnityEngine.GUILayout.sliders=0;ui.OnGUI();Check(recipient.Value==50&&UnityEngine.GUILayout.sliders==1,"treasury value preserved on open");
  UnityEngine.GUILayout.edit=0;UnityEngine.GUILayout.replacement=75;UnityEngine.GUILayout.sliders=0;ui.OnGUI();Check(recipient.Value==75,"treasury editable in F12");UnityEngine.GUILayout.edit=-1;
  UnityEngine.GUILayout.click="자동 등용";ui.OnGUI();
  UnityEngine.GUILayout.select="여성만";UnityEngine.GUILayout.text="30";UnityEngine.GUILayout.click="예약 등록";ui.OnGUI();
  Check((int)governor.GetField("Amount").GetValue(null)==30&&(int)governor.GetField("Gender").GetValue(null)==2,"recruitment tab sends exact count and female filter");
  UnityEngine.GUILayout.select=null;UnityEngine.GUILayout.text="bad";UnityEngine.GUILayout.click="예약 등록";ui.OnGUI();Check((int)governor.GetField("Calls").GetValue(null)==1,"invalid count never starts queue");
  UnityEngine.GUILayout.click="중지";ui.OnGUI();Check((bool)governor.GetField("Paused").GetValue(null),"pause calls governor queue");
  UnityEngine.GUILayout.click="재개";ui.OnGUI();Check(!(bool)governor.GetField("Paused").GetValue(null),"resume calls governor queue");
  UnityEngine.GUILayout.click="X";ui.OnGUI();Check((int)governor.GetField("CancelledId").GetValue(null)==1,"per-card X uses stable queue ID");
  UnityEngine.GUILayout.click="X";UnityEngine.GUILayout.skipMatches=1;ui.OnGUI();Check((int)governor.GetField("CancelledId").GetValue(null)==2,"second-card X never cancels first card");
  UnityEngine.GUILayout.click="중지";UnityEngine.GUILayout.skipMatches=1;ui.OnGUI();Check((int)governor.GetField("PausedId").GetValue(null)==2&&!(bool)governor.GetField("Paused").GetValue(null),"second-card pause never pauses first card");
  UnityEngine.GUILayout.text=null;
  UnityEngine.GUILayout.click="보고 설정";ui.OnGUI();
  var arrival=(BepInEx.Configuration.ConfigEntry<bool>)governor.GetField("ShowCityArrivalReport").GetValue(null);
  var capacity=(BepInEx.Configuration.ConfigEntry<bool>)governor.GetField("ShowCityCapacityReport").GetValue(null);
  Check(arrival.Value&&capacity.Value,"report defaults preserved on opening");
  UnityEngine.GUILayout.select="병력 수용량 초과 보고 표시";ui.OnGUI();UnityEngine.GUILayout.select=null;
  Check(arrival.Value&&!capacity.Value,"capacity-only toggle updates governor config immediately");
  UnityEngine.GUILayout.select="부대 입성 보고 표시";ui.OnGUI();UnityEngine.GUILayout.select=null;
  Check(!arrival.Value&&!capacity.Value,"ordinary toggle independent from capacity");
  SettingsPanel.Discover();ui.OnGUI();Check(!arrival.Value&&!capacity.Value,"report rediscovery preserves choices");
  UnityEngine.GUILayout.select="병력 수용량 초과 보고 표시";ui.OnGUI();UnityEngine.GUILayout.select=null;
  Check(!arrival.Value&&capacity.Value,"capacity reports can be reenabled independently");
  UnityEngine.GUILayout.click="장수 배치";ui.OnGUI();
  var train=(BepInEx.Configuration.ConfigEntry<bool>)governor.GetField("ProtectFamilyPrivateTraining").GetValue(null);
  var family=(BepInEx.Configuration.ConfigEntry<bool>)governor.GetField("ExcludeFamilyAutoRelocation").GetValue(null);
  Check(train.Value&&!family.Value,"family deployment defaults: unfinished private training protected, whole household opt-in");
  UnityEngine.GUILayout.select="가문 장수 전체 자동 전근 제외";ui.OnGUI();UnityEngine.GUILayout.select=null;Check(train.Value&&family.Value,"whole household toggle independent of trainer protection");
  UnityEngine.GUILayout.select="사병 육성 중인 가문 장수 보호";ui.OnGUI();UnityEngine.GUILayout.select=null;Check(!train.Value&&family.Value,"trainer toggle does not silently release whole household protection");
  SettingsPanel.Discover();ui.OnGUI();Check(!train.Value&&family.Value,"family relocation choices survive panel rediscovery");
  Check(!arrival.Value&&capacity.Value,"family toggles preserve independent report settings");
  foreach(var k in new[]{"E","W"})Check(!menu.Select(k),"separate module excluded from governor tabs "+k);
  var parryBefore=(bool)types[0].GetField("opened").GetValue(null);
  UnityEngine.Input.f12=true;foreach(var t in types.Select((t,i)=>(t,i)))t.t.GetMethod("Update").Invoke(instances[t.i],null);ui.Update();ui.LateUpdate();UnityEngine.Input.f12=false;
  Check(!menu.open&&types.Skip(1).Take(3).All(t=>!(bool)t.GetField("opened").GetValue(null)),"F12 closes regardless of update order");Check((bool)types[0].GetField("opened").GetValue(null)==parryBefore,"closing F12 preserves F11 state");
  Check(recipient.Value==75,"rediscovery preserves saved settings");
  menu.open=true;UnityEngine.GUI.click="닫기";ui.OnGUI();Check(!menu.open,"close button returns without throwing ExitGUI across IL2CPP");
  menu.open=false;UnityEngine.Input.f12=true;
  foreach(var modifier in new[]{UnityEngine.KeyCode.LeftControl,UnityEngine.KeyCode.RightControl,UnityEngine.KeyCode.LeftShift,UnityEngine.KeyCode.RightShift,UnityEngine.KeyCode.LeftAlt}){UnityEngine.Input.held=modifier;ui.Update();Check(!menu.open,"modified F12 does not open governor "+modifier);}
  UnityEngine.Input.held=null;UnityEngine.Input.f12=false;
  foreach(var size in new[]{(640,480),(1280,720),(1920,1080),(2560,1440)}){var l=new SettingsLayout(size.Item1,size.Item2,3);Check(l.x>=0&&l.y>=0&&(l.x+l.width)*SettingsLayout.Zoom<=size.Item1&&(l.y+l.height)*SettingsLayout.Zoom<=size.Item2&&l.contentHeight>120,"scaled layout fits "+size);}
  var big=new SettingsLayout(1920,1080,1);Check(Math.Abs(big.width*SettingsLayout.Zoom-864)<.001f&&Math.Abs(big.height*SettingsLayout.Zoom-732)<.001f,"desktop dimensions enlarged 20 percent");
  void Press(UnityEngine.KeyCode key,UnityEngine.KeyCode? modifier=null){UnityEngine.Input.pressed=key;UnityEngine.Input.held=modifier;ui.Update();UnityEngine.Input.pressed=null;UnityEngine.Input.held=null;}
  void Click(string caption){UnityEngine.GUI.click=caption;ui.OnGUI();Check(UnityEngine.GUI.click==null,"clicked "+caption);}
  menu.open=true;
  UnityEngine.GUI.matrix=new UnityEngine.Matrix4x4{zoom=.7f};UnityEngine.GUI.color=new UnityEngine.Color(.3f,.3f,.3f,.2f);
  Click("단축키 변경 · F12");
  Check(UnityEngine.GUI.zoom==1.2f&&UnityEngine.GUI.alpha==1&&UnityEngine.GUI.matrix.zoom==.7f&&UnityEngine.GUI.color.a==.2f,"opaque backdrop, scaled contents and GUI state restored");
  Press(UnityEngine.KeyCode.F12,UnityEngine.KeyCode.LeftControl);Press(UnityEngine.KeyCode.F11);Check(menu.open&&SettingsPanel.bindingText=="F12","reserved shortcuts cannot replace shortcut");
  Press(UnityEngine.KeyCode.K,UnityEngine.KeyCode.RightControl);
  Check(menu.open&&SettingsPanel.bindingText=="Ctrl+K","right modifier captured without closing");
  SettingsPanel.BindShortcut(UnifiedSettings.instance.Config);
  Press(UnityEngine.KeyCode.F12);Press(UnityEngine.KeyCode.K);Press(UnityEngine.KeyCode.K,UnityEngine.KeyCode.LeftShift);Check(menu.open,"old binding and mismatched modifier no longer toggle");
  Press(UnityEngine.KeyCode.K,UnityEngine.KeyCode.LeftControl);Check(!menu.open,"persisted shortcut accepts either control key");
  Press(UnityEngine.KeyCode.K,UnityEngine.KeyCode.RightControl);Click("단축키 변경 · Ctrl+K");Press(UnityEngine.KeyCode.Escape);
  Check(menu.open&&SettingsPanel.bindingText=="Ctrl+K","escape cancels capture");
  Click("단축키 변경 · Ctrl+K");Press(UnityEngine.KeyCode.Alpha2);UnityEngine.GUILayout.click="자동 등용";UnityEngine.GUI.focus="HVRecruitAmount";ui.OnGUI();Press(UnityEngine.KeyCode.Alpha2);Check(menu.open,"recruitment number input protected");
  UnityEngine.GUI.focus=null;ui.OnGUI();Press(UnityEngine.KeyCode.Alpha2);Check(!menu.open,"ordinary key closes outside text editing");
  Press(UnityEngine.KeyCode.Alpha2);Click("기본키 F12");Press(UnityEngine.KeyCode.F12);Check(!menu.open&&SettingsPanel.bindingText=="F12","reset to default");
  var column=new CityColumn(150,200,40,300);column.Include(150,200,40,260);
  Check(column.NextCenter==234.4f,"native menu appended below bottom edge");
  column.Include(145,175,55,200);column.Include(150,210,36,155);
  Check(column.NextCenter==129.4f,"extra mod rows of unequal height included");
  column.Include(470,150,40,50);column.Include(150,700,400,0);
  Check(column.NextCenter==129.4f,"adjacent column and background ignored");
  column.Include(152,180,50,85);Check(column.NextCenter==59.4f,"delayed insertion moves journal below new last row");
  var reopened=new CityColumn(150,200,40,300);Check(reopened.NextCenter==274.4f,"reopen does not accumulate offsets");
  float lower=CityColumn.FrameMin(0,0,100,50,1,6);
  Check(lower==-56&&CityColumn.FrameMin(lower,0,44,50,1,6)==lower,"city border encloses extra button without repeated growth");
  Check(CityColumn.FrameMin(-56,0,44,110,1,6)==0&&CityColumn.FrameMin(0,0,100,50,2,6)==-28,"city border shrinks when mod row removed; scaled parent");
  Press(UnityEngine.KeyCode.L);Check(SettingsPanel.journalOpen&&!menu.open,"L opens independent journal");
  ui.OnGUI();
  var handle=UnityEngine.GUI.handle;
  Check(UnityEngine.GUI.pages=="1 / 50"&&handle.y<40&&(int)governor.GetField("Size").GetValue(null)==8,"taller journal and 50 page limit at 720p");
  bool Mouse(UnityEngine.EventType kind,float px,float py,float wheel=0){
   if(kind!=UnityEngine.EventType.ScrollWheel){
    bool captured=SettingsPanel.RoutePointer(px,py,kind==UnityEngine.EventType.MouseDown?1:0,kind!=UnityEngine.EventType.MouseUp?1:0,kind==UnityEngine.EventType.MouseUp?1:0,false);
    ui.OnGUI();return captured;
   }
   var e=UnityEngine.Event.current;e.type=kind;e.mousePosition=new UnityEngine.Vector2{x=px,y=py};e.delta=new UnityEngine.Vector2{y=wheel};ui.OnGUI();
   bool used=e.type==UnityEngine.EventType.Used;e.type=UnityEngine.EventType.Repaint;return used;
  }
  void CheckMapGate(string label){
   Check(SettingsPanel.Surface(out var rect,out bool circle)&&!circle,label+" rectangular UI shield");
   float x=rect.x+rect.width*.67f,y=rect.y+rect.height*.55f;
   bool Route(int down,int held,int up,bool outside=false,bool wheel=false)=>SettingsPanel.RoutePointer(outside?1:x,outside?1:y,down,held,up,wheel);
   Check(Route(0,0,0,false,true)&&!Route(0,0,0,true,true)&&!Route(0,0,0),label+" wheel isolated, outside input and idle updates preserved");
   foreach(int b in new[]{1,2,4}){
    Check(Route(b,b,0)&&Route(0,b,0,true)&&Route(0,0,b,true)&&!Route(0,0,0,true),label+" drag out and release isolated, button "+b);
    Check(!Route(b,b,0,true)&&!Route(0,b,0)&&!Route(0,0,b),label+" outside-origin drag stays with map");
   }
   Check(Route(1,1,0)&&Route(2,3,0)&&Route(0,2,1,true)&&Route(0,0,2,true)&&!SettingsPanel.HasGesture,label+" simultaneous buttons");
   Check(Route(1,1,0)&&Route(0,0,0,true)&&!SettingsPanel.HasGesture,label+" recover missing release");
   Check(SettingsPanel.OverJournal(rect.x,rect.y)&&!SettingsPanel.OverJournal(rect.x+rect.width,rect.y),label+" exact edges");
  }
  CheckMapGate("AI journal");
  Check(Mouse(UnityEngine.EventType.MouseDown,handle.x+21,handle.y+21)&&Mouse(UnityEngine.EventType.MouseDrag,1,1)&&Mouse(UnityEngine.EventType.MouseUp,handle.x+21,handle.y+21)&&SettingsPanel.journalOpen,"drag back never toggles panel");
  Click("원위치");ui.OnGUI();
  Check(!Mouse(UnityEngine.EventType.ScrollWheel,100,250,1)&&UnityEngine.GUI.pages=="1 / 50","outside wheel untouched");
  Check(Mouse(UnityEngine.EventType.ScrollWheel,1050,250,3)&&UnityEngine.GUI.pages=="2 / 50","one page down");
  Check(Mouse(UnityEngine.EventType.ScrollWheel,1050,250,-3)&&UnityEngine.GUI.pages=="1 / 50","one page up");
  for(int wheel=0;wheel<52;wheel++)Mouse(UnityEngine.EventType.ScrollWheel,1050,250,1);
  Check(UnityEngine.GUI.pages=="50 / 50","wheel clamps at oldest page");Click("최신");
  Check(Mouse(UnityEngine.EventType.MouseDown,handle.x+21,handle.y+21)&&Mouse(UnityEngine.EventType.MouseDrag,126,101)&&Mouse(UnityEngine.EventType.MouseUp,126,101),"drag by top left handle");
  Press(UnityEngine.KeyCode.L);SettingsPanel.BindShortcut(UnifiedSettings.instance.Config);Press(UnityEngine.KeyCode.L);ui.OnGUI();
  Check(!SettingsPanel.OverJournal(1100,250)&&SettingsPanel.OverJournal(200,210),"shield follows movement and frees old location");
  Check(Math.Abs(UnityEngine.GUI.handle.x-105)<.2&&Math.Abs(UnityEngine.GUI.handle.y-80)<.2,"L reopen and config reload preserve drag position");
  Click("원위치");ui.OnGUI();Check(UnityEngine.GUI.handle.x==handle.x,"restore journal position");
  Click("타 세력");Click("전투");ui.OnGUI();
  Check((int)governor.GetField("LastSide").GetValue(null)==2&&(int)governor.GetField("LastTopic").GetValue(null)==1,"combined military faction filter");
  Click("아군");Click("책략");ui.OnGUI();Check((int)governor.GetField("LastTopic").GetValue(null)==2,"strategy tab");
  Click("연구");ui.OnGUI();Check((int)governor.GetField("LastTopic").GetValue(null)==3,"research tab");
  Click("전체 분야");ui.OnGUI();
  Check(Mouse(UnityEngine.EventType.MouseDown,handle.x+1,handle.y+1)&&Mouse(UnityEngine.EventType.MouseUp,handle.x+1,handle.y+1)&&SettingsPanel.journalOpen,"panel under round corner captures map without toggling");
  bool Tap()=>Mouse(UnityEngine.EventType.MouseDown,handle.x+21,handle.y+21)&&Mouse(UnityEngine.EventType.MouseUp,handle.x+22,handle.y+22);
  Check(Tap()&&!SettingsPanel.journalOpen,"click log disc to fold");
  Check(!Mouse(UnityEngine.EventType.MouseDown,handle.x+1,handle.y+1)&&!SettingsPanel.HasGesture,"folded transparent corners pass through");
  Check(SettingsPanel.RoutePointer(handle.x+21,handle.y+21,0,0,0,true)&&!SettingsPanel.RoutePointer(1050,250,0,0,0,true),"folded wheel shield follows disc only");
  Check(Tap()&&SettingsPanel.journalOpen,"click log disc to expand");
  Check(Tap()&&!SettingsPanel.journalOpen,"click again to fold");
  UnityEngine.GUI.handle=default;UnityEngine.GUI.pages=null;ui.OnGUI();
  Check(UnityEngine.GUI.handle.width==42&&UnityEngine.GUI.pages==null,"folded log shows only handle");
  Check(!Mouse(UnityEngine.EventType.ScrollWheel,1050,250,1)&&!Mouse(UnityEngine.EventType.MouseDown,1050,250),"folded body leaves wheel and clicks untouched");
  Check(Mouse(UnityEngine.EventType.MouseDown,handle.x+21,handle.y+21)&&Mouse(UnityEngine.EventType.MouseDrag,326,121)&&Mouse(UnityEngine.EventType.MouseUp,326,121)&&!SettingsPanel.journalOpen,"drag folded handle without opening");
  SettingsPanel.BindShortcut(UnifiedSettings.instance.Config);Press(UnityEngine.KeyCode.L);ui.OnGUI();
  Check(Math.Abs(UnityEngine.GUI.handle.x-305)<.2&&Math.Abs(UnityEngine.GUI.handle.y-100)<.2&&UnityEngine.GUI.pages=="1 / 50","L uses position saved while folded");
  Press(UnityEngine.KeyCode.L);UnityEngine.GUI.handle=default;ui.OnGUI();
  Check(Math.Abs(UnityEngine.GUI.handle.x-305)<.2&&Math.Abs(UnityEngine.GUI.handle.y-100)<.2,"handle remains after folding with keyboard");
  NativeJournal.away=true;UnityEngine.GUI.handle=default;ui.OnGUI();
  Check(UnityEngine.GUI.handle.width==0,"no floating handle outside map");NativeJournal.away=false;
  NativeJournal.typing=true;Press(UnityEngine.KeyCode.L);NativeJournal.typing=false;Check(!SettingsPanel.journalOpen,"no log during text input");
  Press(UnityEngine.KeyCode.F12);Click("기록 단축키 변경 · L");Press(UnityEngine.KeyCode.F12);Check(menu.open,"duplicate binding rejected");
  Press(UnityEngine.KeyCode.K,UnityEngine.KeyCode.LeftAlt);SettingsPanel.BindShortcut(UnifiedSettings.instance.Config);
  var reserve=(BepInEx.Configuration.ConfigEntry<int>)governor.GetField("PlayerStrategyReserve").GetValue(null);
  var unlimited=(BepInEx.Configuration.ConfigEntry<bool>)governor.GetField("UnlimitedPlayerStrategy").GetValue(null);
  UnityEngine.GUILayout.click="책략 사용";ui.OnGUI();UnityEngine.GUILayout.text="250";UnityEngine.GUILayout.click="점수 적용";ui.OnGUI();
  Check(reserve.Value==250&&!unlimited.Value,"manual reserve edit");
  UnityEngine.GUILayout.text="0";UnityEngine.GUILayout.click="점수 적용";ui.OnGUI();Check(reserve.Value==250,"invalid input not applied");
  UnityEngine.GUILayout.text=null;UnityEngine.GUILayout.select="제한 해제 · AI가 전부 사용해도 됨";ui.OnGUI();Check(unlimited.Value&&reserve.Value==250,"unlimited saves previous floor");
  ui.OnGUI();UnityEngine.GUILayout.select=null;UnityEngine.GUILayout.click="기본 100점";ui.OnGUI();Check(!unlimited.Value&&reserve.Value==100,"restore reserve");
  Press(UnityEngine.KeyCode.F12);Press(UnityEngine.KeyCode.L);Check(!SettingsPanel.journalOpen,"old log key disabled");
  Press(UnityEngine.KeyCode.K,UnityEngine.KeyCode.RightAlt);Check(SettingsPanel.journalOpen,"changed journal shortcut persisted");
  SettingsPanel.OpenCityJournal("city");ui.OnGUI();CheckMapGate("construction journal");
  UnityEngine.Screen.width=2560;UnityEngine.Screen.height=1440;ui.OnGUI();CheckMapGate("scaled city journal");
  UnityEngine.Screen.width=1280;UnityEngine.Screen.height=720;ui.OnGUI();
  Click("닫기");Check(SettingsPanel.journalCity==null&&SettingsPanel.journalOpen,"city closed without losing L");
  ui.OnGUI();CheckMapGate("restored AI journal");
  SettingsPanel.OpenCityJournal("city");ui.OnGUI();SettingsPanel.EndJournalSession();Check(!SettingsPanel.Surface(out _,out _)&&!SettingsPanel.HasGesture,"no stale shield after menu");Check(SettingsPanel.journalCity==null&&!SettingsPanel.journalOpen,"menu clears both panels");
  Check(PanelShortcut.Parse("Ctrl+Shift+Alt+K").ToString()=="Ctrl+Shift+Alt+K"&&PanelShortcut.Parse("unbound").ToString()=="F12","multi-modifier config and invalid config recovery");
 }
}
namespace BepInEx {
 [AttributeUsage(AttributeTargets.Class)]public sealed class BepInPlugin:Attribute{public BepInPlugin(string a,string b,string c){}}
 [AttributeUsage(AttributeTargets.Class,AllowMultiple=true)]public sealed class BepInDependency:Attribute{public enum DependencyFlags{SoftDependency}public BepInDependency(string a,DependencyFlags b){}}
}
namespace BepInEx.Configuration {public class ConfigFile { readonly Dictionary<string,object> entries=new();public ConfigEntry<T> Bind<T>(string section,string key,T value,string description){if(!entries.TryGetValue(section+key,out var entry))entries[section+key]=entry=new ConfigEntry<T>(value);return (ConfigEntry<T>)entry;} }public class ConfigEntry<T>{public T Value{get;set;}public ConfigEntry(T v){Value=v;}}}
namespace BepInEx.Unity.IL2CPP {public abstract class BasePlugin {public BepInEx.Configuration.ConfigFile Config=new();public class Logger{public void LogInfo(object v){}public void LogError(object v){Console.WriteLine(v);}}public Logger Log=new Logger();public abstract void Load();public T AddComponent<T>(){return (T)Activator.CreateInstance(typeof(T),IntPtr.Zero);}}}
namespace UnityEngine {
 public class MonoBehaviour{public MonoBehaviour(IntPtr p){}}
 public enum KeyCode{None=0,Escape=27,Alpha2=50,K=107,L=108,F1=282,F11=292,F12,LeftControl=306,RightControl,LeftShift,RightShift,LeftAlt,RightAlt}public static class Input{public static KeyCode? held,pressed;public static bool anyKeyDown=>pressed!=null||f11||f12;public static bool GetKey(KeyCode k)=>held==k;public static bool f11,f12;public static bool GetKeyDown(KeyCode k)=>pressed==k||(k==KeyCode.F11&&f11)||(k==KeyCode.F12&&f12);}
 public static class Time{static int frame;public static int frameCount=>++frame;public static float unscaledTime;}public static class Screen{public static int width=1280,height=720;}
 public enum EventType{Repaint,MouseDown,MouseUp,MouseDrag,ScrollWheel,Used}
 public class Event{public static Event current=new();public EventType type;public int button;public Vector2 delta,mousePosition;public void Use()=>type=EventType.Used;}
 public struct Vector2{public float x,y;public static Vector2 zero=>default;}
 public struct Color{public float a;public Color(float r,float g,float b,float alpha=1){a=alpha;}public static Color white=>new(1,1,1);}
 public struct Vector3{public float x;public Vector3(float a,float b,float c){x=a;}}
 public struct Matrix4x4{public float zoom;public static Matrix4x4 Scale(Vector3 v)=>new(){zoom=v.x};}
 public class Texture2D{public static Texture2D whiteTexture=new();}
 public struct Rect{public float x,y,width,height;public float xMax=>x+width;public Rect(float a,float b,float c,float d){x=a;y=b;width=c;height=d;}}
 public static class GUI{public static Color backgroundColor,color;public static Matrix4x4 matrix;public static string focus;public static float zoom,alpha;public static void DrawTexture(Rect r,Texture2D t){zoom=matrix.zoom;alpha=color.a;}public static void FocusControl(string s)=>focus=s;public static void SetNextControlName(string s){}public static string GetNameOfFocusedControl()=>focus;public static string pages;public static Rect handle;public static void Label(Rect r,string s){if(s.Contains(" / "))pages=s;}public static void Box(Rect r,string s){}public static string click;public static bool Button(Rect r,string s){if(click!=s)return false;click=null;return true;}}
 public static class GUIUtility{public static void ExitGUI(){throw new Exception("ExitGUI test path");}}
 public class GUILayoutOption {}
 public static class GUILayout{public static GUILayoutOption Width(float n)=>new();public static void BeginVertical(string style){}public static void EndVertical(){}public static int skipMatches;public static string click,select,text;public static void BeginHorizontal(){}public static void EndHorizontal(){}public static bool Button(string s,params GUILayoutOption[] options){if(click!=s)return false;if(skipMatches>0){skipMatches--;return false;}click=null;return true;}public static string TextField(string s,int max)=>text??s;public static bool? toggle;public static int sliders,edit=-1;public static float replacement;public static void BeginArea(Rect r){}public static void EndArea(){}public static Vector2 BeginScrollView(Vector2 p)=>p;public static void EndScrollView(){}public static bool Toggle(bool b,string s){if(s=="전체"||s=="남성만"||s=="여성만")return select==null?b:select==s;if(s=="제한 해제 · AI가 전부 사용해도 됨"||s=="부대 입성 보고 표시"||s=="병력 수용량 초과 보고 표시"||s=="사병 육성 중인 가문 장수 보호"||s=="가문 장수 전체 자동 전근 제외")return select==s?!b:b;if(!s.StartsWith("패링 이펙트 표시")&&!s.StartsWith("회피 제한 사용"))throw new Exception("Unexpected checkbox "+s);return toggle??b;}public static void Label(string s){}public static float HorizontalSlider(float v,float a,float b)=>sliders++==edit?replacement:v;}
 public static class Mathf{public static int Clamp(int v,int a,int b)=>Math.Clamp(v,a,b);public static int RoundToInt(float v)=>(int)Math.Round(v);public static float Round(float v)=>(float)Math.Round(v);public static float Clamp(float v,float a,float b)=>Math.Clamp(v,a,b);}
}


