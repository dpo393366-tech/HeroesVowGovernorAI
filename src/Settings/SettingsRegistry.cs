using System;using System.Collections.Generic;using System.Linq;
namespace Vow.Settings {
 internal readonly struct PanelShortcut {
  internal readonly UnityEngine.KeyCode key;
  internal readonly int modifiers;
  internal PanelShortcut(UnityEngine.KeyCode key,int modifiers){this.key=key;this.modifiers=modifiers;}
  internal static readonly PanelShortcut Default=new(UnityEngine.KeyCode.F12,0);
  internal static bool MainKey(UnityEngine.KeyCode k){
   int code=(int)k;
   return code>0&&code<300&&k!=UnityEngine.KeyCode.Escape&&Enum.IsDefined(typeof(UnityEngine.KeyCode),k);
  }
  internal bool Valid=>MainKey(key)&&modifiers>=0&&modifiers<8&&key!=UnityEngine.KeyCode.F11
   &&!(key==UnityEngine.KeyCode.F12&&(modifiers==1||modifiers==2));
  public override string ToString()=>((modifiers&1)!=0?"Ctrl+":"")+((modifiers&2)!=0?"Shift+":"")+((modifiers&4)!=0?"Alt+":"")+key;
  internal static PanelShortcut Parse(string text)=>Parse(text,Default);
  internal static PanelShortcut Parse(string text,PanelShortcut fallback){
   var parts=(text??"").Split('+');int mask=0;
   for(int i=0;i<parts.Length-1;i++){
    int bit=parts[i].Trim().ToLowerInvariant() switch {"ctrl"=>1,"shift"=>2,"alt"=>4,_=>0};
    if(bit==0||(mask&bit)!=0)return fallback;
    mask|=bit;
   }
   if(!Enum.TryParse<UnityEngine.KeyCode>(parts[parts.Length-1].Trim(),true,out var k))return fallback;
   var result=new PanelShortcut(k,mask);return result.Valid?result:fallback;
  }
 }
 internal sealed class SettingsRegistry {
  internal sealed class Tab {internal string key,title;internal Action draw;}
  internal readonly List<Tab> tabs=new List<Tab>();
  internal string selected="R";
  internal bool open;
  internal void Add(string key,string title,Action draw){
   if(draw==null||tabs.Any(t=>t.key==key))return;
   tabs.Add(new Tab{key=key,title=title,draw=draw});
   const string order="RWEG";tabs.Sort((a,b)=>Rank(order,a.key).CompareTo(Rank(order,b.key)));
   if(!tabs.Any(t=>t.key==selected))selected=tabs[0].key;
  }
  static int Rank(string order,string key){int i=order.IndexOf(key,StringComparison.Ordinal);return i<0?100:i;}
  internal bool Select(string key){if(!tabs.Any(t=>t.key==key))return false;selected=key;return true;}
  internal void DrawSelected(){if(open)tabs.FirstOrDefault(t=>t.key==selected)?.draw();}
 }
 // Local coordinates, Y increases up. The new row never participates in
 // measuring the menu or resizing any other mod's widgets.
 internal struct CityColumn {
  internal readonly float center,width,height;
  internal float bottom;
  internal CityColumn(float x,float w,float h,float low){center=x;width=w;height=h;bottom=low;}
  internal void Include(float x,float w,float h,float low){
   if(w<width*.24f||w>width*2.25f||h<height*.3f||h>height*3)return;
   if(Math.Abs(x-center)>=(width+w)*.5f-2)return;
   bottom=Math.Min(bottom,low);
  }
  internal float Gap=>Math.Max(3f,height*.14f);
  internal float NextCenter=>bottom-height*.5f-Gap;
  internal float NewBottom=>NextCenter-height*.5f;
  internal static float FrameMin(float current,float original,float edge,float buttonLow,float scale,float padding)
   =>Math.Min(original,current+(buttonLow-padding-edge)/scale);
 }
 internal readonly struct SettingsLayout {
  internal const float Zoom=1.2f;
  internal readonly float x,y,width,height,contentY,contentHeight,tabWidth;
  internal readonly int columns,rows;
  internal SettingsLayout(int screenWidth,int screenHeight,int count){
   float availableWidth=screenWidth/Zoom,availableHeight=screenHeight/Zoom;
   width=Math.Min(720,Math.Max(1,availableWidth-20));height=Math.Min(610,Math.Max(1,availableHeight-20));
   x=(availableWidth-width)*.5f;y=(availableHeight-height)*.5f;
   columns=Math.Max(1,Math.Min(4,(int)((width-20)/145)));rows=(count+columns-1)/columns;
   tabWidth=(width-20)/columns;contentY=76+rows*34;contentHeight=height-contentY-12;
  }
 }
}
