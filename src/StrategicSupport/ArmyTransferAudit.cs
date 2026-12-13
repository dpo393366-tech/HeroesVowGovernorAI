using System;using System.Collections.Generic;using System.Linq;using HarmonyLib;
public sealed partial class StrategicSupport {
 sealed class ArmyTransferSnapshot {
  public MixedJoin Mixed; public Wo_DeployTeamCtrl Team,Recipient;public BKEDHFGELMK War;public DPEPLODJFLG Home;
  public int Id,Food,RecipientFood,HomeFood;public long Soldiers;public string Faction,Operation;
  public HashSet<IntPtr> Units,BeforeBattle,BeforeHome;public int Morale;
 }
 static HashSet<IntPtr> ArmyUnitIds(Wo_DeployTeamCtrl t){var ids=new HashSet<IntPtr>();if(t?.m_dicDeployArmy!=null)foreach(var row in t.m_dicDeployArmy)if(row.Value!=null)foreach(var u in row.Value)if(u!=null)ids.Add(u.Pointer);return ids;}
 static HashSet<IntPtr> BattleUnitIds(BKEDHFGELMK w,string faction){var ids=new HashSet<IntPtr>();if(w?.CAEGJINKHHG!=null)foreach(var side in w.CAEGJINKHHG)if(side!=null)foreach(var t in side)if(t&&t.m_belongPower==faction)ids.UnionWith(ArmyUnitIds(t));return ids;}
 static HashSet<IntPtr> HomeUnitIds(DPEPLODJFLG c){var ids=new HashSet<IntPtr>();if(c?.AMPFPDCFKML?.PBJLDMLAPFH!=null)foreach(var u in c.AMPFPDCFKML.PBJLDMLAPFH)if(u!=null)ids.Add(u.Pointer);return ids;}
 static ArmyTransferSnapshot CaptureArmyTransfer(Wo_DeployTeamCtrl t,Wo_DeployTeamCtrl recipient,string operation){
  if(!t||t.m_isPrivate)return null;
  var war=t.m_targetWarInfo??recipient?.m_warInfo;
  if(war==null&&missions.TryGetValue(t.Pointer,out var m)&&m.Id==t.m_id&&m.Faction==t.m_belongPower)war=m.War;
  if(war==null)return null;
  AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity??"",out var home);
  long soldiers=0;if(t.m_dicDeployArmy!=null){var seen=new HashSet<IntPtr>();foreach(var row in t.m_dicDeployArmy)if(row.Value!=null)foreach(var u in row.Value)if(u!=null&&seen.Add(u.Pointer))soldiers+=Math.Max(0,u.CMHBAAEHCPF);}
  return new(){Team=t,Recipient=recipient,War=war,Home=home,Id=t.m_id,Faction=t.m_belongPower,Operation=operation,Food=t.GetFood(),RecipientFood=recipient?recipient.GetFood():0,HomeFood=home?.AMPFPDCFKML?.CJOMACINGIP??0,Units=ArmyUnitIds(t),BeforeBattle=BattleUnitIds(war,t.m_belongPower),BeforeHome=HomeUnitIds(home),Soldiers=soldiers,Morale=t.GetMorale()};
 }
 static string ArmyTransferResult(ArmyTransferSnapshot s,Exception error){
  if(s==null)return "not-observed";
  var battle=BattleUnitIds(s.War,s.Faction);if(s.Recipient&&s.Recipient.m_belongPower==s.Faction)battle.UnionWith(ArmyUnitIds(s.Recipient));
  int joined=s.Units.Count(u=>battle.Contains(u)),added=s.Units.Count(u=>battle.Contains(u)&&!s.BeforeBattle.Contains(u));
  var home=HomeUnitIds(s.Home);int returned=s.Units.Count(u=>home.Contains(u)&&!s.BeforeHome.Contains(u));
  bool retained=LiveTeam(s.Team)&&s.Team.m_id==s.Id&&s.Team.m_belongPower==s.Faction;
  string outcome=error!=null?"native-error":s.Units.Count>0&&joined==s.Units.Count?"battle-units-present":retained?"army-retained":s.Units.Count>0&&returned==s.Units.Count?"returned-home":"handoff-not-verified";
  Note($"army-transfer operation={s.Operation} team={s.Id} war={s.War?.DJCAONNAOAG} faction={s.Faction} outcome={outcome} beforeSoldiers={s.Soldiers} beforeFood={s.Food} beforeMorale={s.Morale} units={s.Units.Count} unitsInBattle={joined} newBattleUnits={added} newHomeUnits={returned} recipient={s.Recipient?.m_id??0} recipientFoodDelta={(s.Recipient?s.Recipient.GetFood()-s.RecipientFood:0)} homeFoodDelta={(s.Home?.AMPFPDCFKML?.CJOMACINGIP??s.HomeFood)-s.HomeFood} error={error?.GetType().Name??"none"}");return outcome;
 }
 // Separate declaring type isolates __state from native manual-order patches.
 static class ArmyTransferScope {
  public static void Hook(Harmony h){
   HarmonyMethod H(string n)=>new HarmonyMethod(typeof(ArmyTransferScope),n);
   h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"Dismiss"),prefix:H(nameof(BeginDismissTransfer)),finalizer:H(nameof(EndArmyTransfer)));
   h.Patch(AccessTools.Method(typeof(Wo_DeployTeamCtrl),"MergeToTeam"),prefix:H(nameof(BeginMergeTransfer)),finalizer:H(nameof(EndArmyTransfer)));
  }
  static void BeginDismissTransfer(Wo_DeployTeamCtrl __instance,out ArmyTransferSnapshot __state){__state=null;try{__state=CaptureArmyTransfer(__instance,null,"dismiss");}catch(Exception e){Error(e);}}
  static bool BeginMergeTransfer(Wo_DeployTeamCtrl __instance,Wo_DeployTeamCtrl __0,out ArmyTransferSnapshot __state){
   __state=null;try{
    if(__0&&__instance&&campaignGoals.TryGetValue(__instance.Pointer,out var g)&&g.ExitParent==__0.m_id&&
       __0.m_belongPower==__instance.m_belongPower&&LeavingSplitFront(__instance,__0.m_warInfo)){
     Note($"front-exit-preserved team={g.Id} parent={g.ExitParent} city={g.OrderTarget}");return false;
    }
    __state=CaptureArmyTransfer(__instance,__0,"merge");
    var join=PrepareMixed(__instance,__0);
    if(join!=null){__state??=new ArmyTransferSnapshot();__state.Mixed=join;}
   }catch(Exception e){Error(e);}return true;
  }
  static void EndArmyTransfer(ArmyTransferSnapshot __state,Exception __exception){try{if(__exception==null&&__state?.Mixed!=null)FinishMixed(__state.Mixed);if(__state?.Operation!=null)ArmyTransferResult(__state,__exception);}catch(Exception e){Error(e);}}
 }
}
