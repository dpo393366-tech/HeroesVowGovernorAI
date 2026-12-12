using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Vow.Settings {
 internal static class NativeJournal {
  // Map controllers poll Unity Input directly, outside IMGUI. No
  // instance is accessed by the prefix. Sample once regardless of Update order.
  static int sampledFrame=-1;
  static bool ownsFrame;
  internal static void InstallMapInput(){
   var h=new HarmonyLib.Harmony("local.heroesvow.unifiedsettings.logpointer");
   foreach(var type in new[]{typeof(WorldCameraCtrl),typeof(BigMapCameraCtrl),typeof(Ci_CameraCtrl),typeof(Ci_VillageCameraCtrl),typeof(CampCameraCtrl)}){
    try{
     var method=HarmonyLib.AccessTools.DeclaredMethod(type,type==typeof(CampCameraCtrl)?"LateUpdate":"Update",Type.EmptyTypes);
     if(method==null||method.IsStatic||method.ReturnType!=typeof(void))continue;
     h.Patch(method,prefix:new HarmonyLib.HarmonyMethod(typeof(NativeJournal),nameof(AllowMapInput)));
     UnifiedSettings.instance.Log.LogInfo("Log pointer capture ready: "+type.Name);
    }catch(Exception e){Warn(e);}
   }
  }
  static bool AllowMapInput(){PollHandle();return !ownsFrame;}
  internal static void PollHandle(){
   int frame=Time.frameCount;if(frame==sampledFrame)return;
   sampledFrame=frame;
   ownsFrame=false;
   try{
    if(!SettingsPanel.HasGesture&&!SettingsPanel.Surface(out _,out _))return;
    var pos=Input.mousePosition;float x=pos.x,y=Screen.height-pos.y;
    if(!SettingsPanel.HasGesture&&!SettingsPanel.OverJournal(x,y))return;
    int down=0,held=0,up=0;
    for(int b=0;b<3;b++){
     if(Input.GetMouseButtonDown(b))down|=1<<b;
     if(Input.GetMouseButton(b))held|=1<<b;
     if(Input.GetMouseButtonUp(b))up|=1<<b;
    }
    var delta=Input.mouseScrollDelta;
    ownsFrame=SettingsPanel.RoutePointer(x,y,down,held,up,delta.x!=0||delta.y!=0);
   }catch(Exception e){SettingsPanel.CancelHandle();Warn(e);}
  }
  // A native GraphicRaycaster prevents clicks and scroll from reaching the
  // vanilla buttons beneath IMGUI. Never change the game's EventSystem or canvas.
  static GameObject shield;
  static RectTransform hitArea;
  static Image blocker;
  static Sprite buttonMask;
  static bool maskFailed;
  internal static void SyncShield(){
   if(maskFailed)return;
   try{
    if(!SettingsPanel.Surface(out var r,out bool circle)){
     if(shield&&shield.activeSelf)shield.SetActive(false);
     return;
    }
    if(!shield){
     shield=new GameObject("GovernorJournalInput",new Il2CppReferenceArray<Il2CppSystem.Type>(new[]{Il2CppInterop.Runtime.Il2CppType.Of<RectTransform>()}));
     shield.SetActive(false);
     var layer=shield.AddComponent<Canvas>();
     layer.renderMode=RenderMode.ScreenSpaceOverlay;layer.sortingOrder=32767;
     shield.AddComponent<GraphicRaycaster>();
     hitArea=MakeRect("Journal hit area",shield.transform);
     hitArea.anchorMin=hitArea.anchorMax=hitArea.pivot=new Vector2(0,1);
     blocker=hitArea.gameObject.AddComponent<Image>();
     blocker.color=new Color(0,0,0,0);blocker.raycastTarget=true;
     blocker.canvasRenderer.cullTransparentMesh=false;
    }
    if(circle&&!buttonMask){
     EnsureDisc();
     buttonMask=Sprite.Create(disc,new Rect(0,0,96,96),new Vector2(.5f,.5f),100f);
     buttonMask.hideFlags=HideFlags.HideAndDontSave;
    }
    var sprite=circle?buttonMask:null;
    if(blocker.sprite!=sprite){
     blocker.alphaHitTestMinimumThreshold=0;blocker.sprite=sprite;
     if(circle)blocker.alphaHitTestMinimumThreshold=.25f;
    }
    var size=new Vector2(r.width,r.height);var pos=new Vector2(r.x,-r.y);
    if(hitArea.sizeDelta!=size)hitArea.sizeDelta=size;
    if(hitArea.anchoredPosition!=pos)hitArea.anchoredPosition=pos;
    if(!shield.activeSelf)shield.SetActive(true);
   }catch(Exception e){
    maskFailed=true;if(shield)shield.SetActive(false);Warn(e);
   }
  }
  static Texture2D disc;
  static GUIStyle caption;
  static void EnsureDisc(){
   if(!disc){
    const int n=96;
    var data=new Il2CppStructArray<Color32>(n*n);
    for(int y=0;y<n;y++)for(int x=0;x<n;x++){
     float dx=x-47.5f,dy=y-47.5f,d=(float)Math.Sqrt(dx*dx+dy*dy);
     byte alpha=(byte)(Math.Clamp(48-d,0f,1f)*255);
     data[y*n+x]=d>45?new Color32(5,14,19,alpha):d>42?new Color32(217,182,104,alpha):
       new Color32(18,(byte)(43+18*y/n),(byte)(52+20*y/n),alpha);
    }
    disc=new Texture2D(n,n,TextureFormat.RGBA32,false);
    disc.hideFlags=HideFlags.HideAndDontSave;disc.filterMode=FilterMode.Bilinear;
    disc.SetPixels32(data);disc.Apply(false,false);
   }
  }
  internal static void DrawDisc(Rect r,bool pressed){
   if(Event.current.type!=EventType.Repaint)return;
   EnsureDisc();
   caption??=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=14,wordWrap=false,padding=new RectOffset(0,0,0,0)};
   GUI.color=pressed?new Color(.8f,.85f,.9f):Color.white;
   GUI.DrawTexture(r,disc);GUI.color=new Color(1,.91f,.67f);GUI.Label(r,"로그",caption);GUI.color=Color.white;
  }
  static UI_TipsCornerUI tips;
  static RectTransform anchor;
  static Canvas canvas;
  static Il2CppStructArray<Vector3> corners;
  static Button extra;
  static string cityId;
  static bool wasMenu,failed;
  static int retry;
  static float checkAt;
  static RectTransform shifted,back;
  static float originalMin,appliedMin;
  static bool enlarged;
  // Only extend the lower edge of the native frame. A new native layout or
  // another mod's resize supersedes our saved edge; never restore over it.
  static void RestoreFrame(){
   if(enlarged&&back&&Math.Abs(back.offsetMin.y-appliedMin)<.05f)
    back.offsetMin=new Vector2(back.offsetMin.x,originalMin);
   enlarged=false;back=null;
  }
  static void FitFrame(RectTransform panel,RectTransform root,CityColumn column){
   if(!panel)return;
   if(panel!=back){RestoreFrame();back=panel;}
   float current=panel.offsetMin.y;
   if(enlarged&&Math.Abs(current-appliedMin)>.05f)enlarged=false;
   if(!enlarged)originalMin=current;
   // Convert between potentially different parent scales. The option and
   // frame need not share a pivot or anchors.
   var parent=panel.parent;
   if(!parent)return;
   float unit=root.InverseTransformVector(parent.TransformVector(Vector3.up)).y;
   if(unit<=.0001f)return;
   panel.GetWorldCorners(corners);
   float edge=root.InverseTransformPoint(corners[0]).y;
   float desired=CityColumn.FrameMin(current,originalMin,edge,column.NewBottom,unit,column.Gap);
   if(Math.Abs(desired-current)<.05f)return;
   panel.offsetMin=new Vector2(panel.offsetMin.x,desired);
   appliedMin=panel.offsetMin.y;enlarged=Math.Abs(originalMin-appliedMin)>.05f;
  }
  static Vector3 before,after;
  static UnityEngine.Events.UnityAction clicked;
  static void Warn(Exception e){if(!failed){failed=true;UnifiedSettings.instance.Log.LogError("AI journal UI: "+e);}}
  // Native Update/Init thunks may be shared by unrelated IL2CPP classes.
  // Never interpret a detoured instance as a menu. Sample the live scene from
  // our own LateUpdate, and use a typed search only around scene transitions.
  static int observedScene=int.MinValue;
  static float nextSceneCheck,nextTipsCheck;
  static int remaining;
  static bool inWorld;
  static void CheckSession(){
   float now=Time.unscaledTime;
   if(now<nextSceneCheck)return;
   nextSceneCheck=now+.45f;
   int scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene().handle;
   bool playing=JCCFMNEPIHL.OPNGLDBBCHO;
   if(observedScene!=scene||inWorld!=playing){
    observedScene=scene;inWorld=playing;remaining=10;sampledAt=-1;
    tips=null;anchor=null;canvas=null;nextTipsCheck=0;
    Release();
    if(playing)wasMenu=false;
   }
   if(remaining<=0&&playing)return;
   if(remaining>0)remaining--;
   else nextSceneCheck=now+2f;
   bool atMenu=UnityEngine.Object.FindObjectOfType<UI_StartMenuUI>();
   if(atMenu&&!wasMenu){
    wasMenu=true;Release();tips=null;anchor=null;canvas=null;
    SettingsPanel.EndJournalSession();
    UnifiedSettings.instance.Log.LogInfo("Governor settings 1.4.8: start menu detected, journal cleared.");
   }else if(!atMenu)wasMenu=false;
  }
  static void Release(){
   cityId=null;retry=0;checkAt=0;
   try{RestoreFrame();}catch(Exception e){back=null;enlarged=false;Warn(e);}
   try{if(shifted&&shifted.localPosition==after)shifted.localPosition=before;}catch(Exception e){Warn(e);}
   shifted=null;
   try{if(extra)extra.gameObject.SetActive(false);}catch(Exception e){Warn(e);}
  }
  static void OpenBook(){
   try{
    var id=cityId;var menu=UI_RightButtonUI.JJLBMBEKEFO;
    if(!menu||string.IsNullOrEmpty(id)||!UI_RightButtonUI.m_isOpen)return;
    var current=UI_RightButtonUI.m_cityCtrl;
    if(!current||current.m_cityID!=id){Release();return;}
    Release();menu.CloseUI();SettingsPanel.OpenCityJournal(id);
   }catch(Exception e){Warn(e);}
  }
  static RectTransform MakeRect(string name,Transform parent){
   var go=new GameObject(name,new Il2CppReferenceArray<Il2CppSystem.Type>(new[]{Il2CppInterop.Runtime.Il2CppType.Of<RectTransform>()}));
   go.layer=parent.gameObject.layer;
   var rect=go.GetComponent<RectTransform>();rect.SetParent(parent,false);return rect;
  }
  static Button MakeButton(Button template,RectTransform root){
   // Reuse only the appearance. Cloning a modded GameObject would also copy
   // its serialized click events, hover handlers and arbitrary MonoBehaviours.
   var rect=MakeRect("GovernorCityConstructionJournal",root);
   try{
    var obj=rect.gameObject;obj.SetActive(false);
    obj.AddComponent<LayoutElement>().ignoreLayout=true;
    var image=obj.AddComponent<Image>();var src=template.GetComponent<Image>();
    if(src&&src.sprite){image.sprite=src.sprite;image.type=src.type;image.color=src.color;}
    else image.color=new Color(.13f,.17f,.19f,1);
    var native=template.GetComponent<UI_MyButton>();
    var btn=obj.AddComponent<UI_MyButton>();btn.targetGraphic=image;btn.colors=template.colors;
    btn.m_soundType=native?native.m_soundType:CKGFOLPLKBF.ButtonPress;
    if(native)btn.m_soundEnterType=native.m_soundEnterType;
    btn.navigation=new Navigation{mode=Navigation.Mode.None};
    clicked??=(UnityEngine.Events.UnityAction)(Action)OpenBook;
    btn.onClick.AddListener(clicked);
    var tr=MakeRect("Caption",rect);tr.anchorMin=Vector2.zero;tr.anchorMax=Vector2.one;
    tr.offsetMin=new Vector2(4,1);tr.offsetMax=new Vector2(-4,-1);
    var text=tr.gameObject.AddComponent<Text>();var label=template.GetComponentInChildren<Text>(true);
    if(!label)throw new InvalidOperationException("Missing city option font");
    text.font=label.font;text.fontSize=label.fontSize;text.color=new Color(1f,.86f,.19f,1f);
    text.alignment=TextAnchor.MiddleCenter;text.raycastTarget=false;
    text.resizeTextForBestFit=true;text.resizeTextMinSize=9;text.resizeTextMaxSize=Math.Max(14,label.fontSize);
    text.text="건설 로그 확인";return btn;
   }catch{UnityEngine.Object.Destroy(rect.gameObject);throw;}
  }
  static bool BoundsOf(Component control,RectTransform root,out CityColumn bounds){
   bounds=default;
   if(!control||!control.gameObject.activeInHierarchy||extra&&control.transform==extra.transform)return false;
   var r=control.GetComponent<RectTransform>();if(!r)return false;
   corners??=new Il2CppStructArray<Vector3>(4);r.GetWorldCorners(corners);
   var a=root.InverseTransformPoint(corners[0]);var b=root.InverseTransformPoint(corners[2]);
   bounds=new CityColumn((a.x+b.x)/2,Math.Abs(b.x-a.x),Math.Abs(b.y-a.y),Math.Min(a.y,b.y));
   return bounds.width>1&&bounds.height>1;
  }
  internal static void Tick(){
   try{
    CheckSession();
    if(!inWorld||wasMenu||!UI_RightButtonUI.m_isOpen){
     if(cityId!=null)Release();
     return;
    }
    var menu=UI_RightButtonUI.JJLBMBEKEFO;
    var city=UI_RightButtonUI.m_cityCtrl;
    if(!menu||!city||!menu.gameObject.activeInHierarchy||
       (menu.m_partCityInfo&&!menu.m_partCityInfo.activeInHierarchy)){
     if(cityId!=null)Release();
     return;
    }
    string id=city.m_cityID;
    if(string.IsNullOrEmpty(id)){if(cityId!=null)Release();return;}
    if(cityId!=id){Release();cityId=id;retry=6;}
    if(retry>0)retry--;
    else if(Time.unscaledTime<checkAt)return;
    checkAt=Time.unscaledTime+.15f;
    var options=menu.m_buttonOption;var root=menu.m_transform;
    if(options==null||!root)return;
    Button template=null;CityColumn column=default;
    for(int i=0;i<options.Length;i++){
     var button=options[i];
     if(!BoundsOf(button,root,out var box))continue;
     if(!template){template=button;column=box;}else column.Include(box.center,box.width,box.height,box.bottom);
    }
    if(!template){if(extra)extra.gameObject.SetActive(false);return;}
    // Include sibling containers and mod-added rows outside m_buttonOption.
    // Re-sample while this menu is visible so delayed insertions/removals work.
    void Include(Component row){
     if(BoundsOf(row,root,out var box))column.Include(box.center,box.width,box.height,box.bottom);
    }
    foreach(var button in menu.GetComponentsInChildren<Button>(false))Include(button);
    foreach(var trigger in menu.GetComponentsInChildren<EventTrigger>(false))if(trigger.enabled)Include(trigger);
    if(!extra||extra.transform.parent!=root){
     if(extra){extra.gameObject.SetActive(false);UnityEngine.Object.Destroy(extra.gameObject);}
     extra=MakeButton(template,root);
    }
    FitFrame(menu.m_transformBack,root,column);
    var r=extra.GetComponent<RectTransform>();
    var size=new Vector2(column.width,column.height);
    var pos=new Vector3(column.center,column.NextCenter,0);
    if(r.sizeDelta!=size)r.sizeDelta=size;
    if(r.localPosition!=pos)r.localPosition=pos;
    if(!extra.gameObject.activeSelf)extra.gameObject.SetActive(true);
    var cv=r.GetComponentInParent<Canvas>();
    if(cv){
     var cam=cv.renderMode==RenderMode.ScreenSpaceOverlay?null:cv.worldCamera;
     r.GetWorldCorners(corners);
     var low=RectTransformUtility.WorldToScreenPoint(cam,corners[0]);
     var high=RectTransformUtility.WorldToScreenPoint(cam,corners[1]);
     float pad=4f+column.Gap*(high.y-low.y)/column.height;
     if(low.y<pad-.1f&&high.y>low.y){
      if(shifted!=root||root.localPosition!=after){shifted=root;before=root.localPosition;}
      root.position+=Vector3.up*((pad-low.y)*(corners[1].y-corners[0].y)/(high.y-low.y));
      after=root.localPosition;
     }
    }
   }catch(Exception ex){Release();Warn(ex);}
  }
  internal static bool Typing(){
   try{var es=EventSystem.current;var obj=es?es.currentSelectedGameObject:null;
    var input=obj?obj.GetComponentInParent<InputField>():null;return input&&input.isFocused;
   }catch{return false;}
  }
  static bool Measure(RectTransform rect,out float left,out float right,out float top){
   left=right=top=0;
   if(!rect||!rect.gameObject.activeInHierarchy)return false;
   if(rect!=anchor||!canvas){anchor=rect;canvas=rect.GetComponentInParent<Canvas>();}
   if(!canvas||!canvas.isActiveAndEnabled)return false;
   corners??=new Il2CppStructArray<Vector3>(4);rect.GetWorldCorners(corners);
   var camera=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
   var a=RectTransformUtility.WorldToScreenPoint(camera,corners[1]);var b=RectTransformUtility.WorldToScreenPoint(camera,corners[2]);
   left=a.x;right=b.x;top=Screen.height-Math.Max(a.y,b.y);
   return right-left>=90&&right>0&&left<Screen.width&&top>130&&top<Screen.height;
  }
  static float sampledAt=-1,cachedLeft,cachedRight,cachedTop;
  static int cachedW,cachedH;
  static bool located;
  // The collapsed handle needs only the anchor, not a new world-to-screen
  // conversion for every IMGUI layout, repaint and mouse event.
  internal static bool FoldedPosition(out float left,out float right,out float top){
   left=right=top=0;
   if(!inWorld||wasMenu)return false;
   float now=Time.unscaledTime;
   if(now>=sampledAt||cachedW!=Screen.width||cachedH!=Screen.height){
    sampledAt=now+.15f;cachedW=Screen.width;cachedH=Screen.height;
    located=Position(out cachedLeft,out cachedRight,out cachedTop);
   }
   left=cachedLeft;right=cachedRight;top=cachedTop;
   return located&&anchor&&anchor.gameObject.activeInHierarchy;
  }
  internal static bool Position(out float left,out float right,out float top){
   left=right=top=0;
   try{
    if(wasMenu)return false;
    if(!tips||!tips.gameObject.activeInHierarchy){
     if(Time.unscaledTime<nextTipsCheck)return false;
     nextTipsCheck=Time.unscaledTime+.5f;
     var world=JCCFMNEPIHL.OPNGLDBBCHO;
     tips=world?world.m_tipsCornerUI:null;
     if(!tips||!tips.gameObject.activeInHierarchy)tips=UnityEngine.Object.FindObjectOfType<UI_TipsCornerUI>();
     anchor=null;canvas=null;
     if(!tips)return false;
    }
    if(Measure(anchor,out left,out right,out top))return true;
    if(tips.m_fixedRect&&Measure(tips.m_fixedRect.GetComponent<RectTransform>(),out left,out right,out top))return true;
    var parent=tips.m_logParentTransform?tips.m_logParentTransform.parent:null;
    if(parent&&Measure(parent.GetComponent<RectTransform>(),out left,out right,out top))return true;
    return Measure(tips.GetComponent<RectTransform>(),out left,out right,out top);
   }catch(Exception e){Warn(e);return false;}
  }
 }
}
