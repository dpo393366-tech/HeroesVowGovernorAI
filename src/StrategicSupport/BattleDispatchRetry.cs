using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
public sealed partial class StrategicSupport {
 sealed class RejectedBattleDispatch {
  public IntPtr War;public string Name,Signature,Reason;public double Day,Until,Eta;public int Count;public long Food;public string JourneyRoster;public long TripFood,JourneyRaw,DepartingMen;public int Requested;public double Forecast;
 }
 static readonly Dictionary<string,RejectedBattleDispatch> rejectedBattleDispatches=new();
 [ThreadStatic] static string supportGenerationFailure;
 [ThreadStatic] static bool supportGenerationCreated;
 static string BattleDispatchKey(DPEPLODJFLG c,BKEDHFGELMK w,int side,bool direct)=>w.Pointer+"|"+w.DJCAONNAOAG+"|"+side+"|"+direct+"|"+c.Pointer+"|"+c.AMPFPDCFKML.FCCCAEMCIEL;
 static string BattleDispatchSignature(DPEPLODJFLG c,BKEDHFGELMK w,GCABJCKPBLL f,List<Wo_DeployTeamCtrl> teams)=>
  BattleRosterSignature(c,w,f,AttackReserved(teams),HomeOfficers(c,teams));
 static string BattleRosterSignature(DPEPLODJFLG c,BKEDHFGELMK w,GCABJCKPBLL f,HashSet<IntPtr> reserved,HashSet<string> officers,string verifiedRoads=null)=>
  AKPDLMELHJO.GLCKKGJNMFO?.Pointer+"|"+ProbeRosterSignature(c,0,reserved,officers)+"|"+(verifiedRoads??RoadPolicyStamp(f))+"|"+
  c.BKBGONADDJA.x+","+c.BKBGONADDJA.y+","+c.BKBGONADDJA.z+"|"+w.HBDCHNBAMFL.x+","+w.HBDCHNBAMFL.y+","+w.HBDCHNBAMFL.z+
  "|"+Wo_DeployTeamCtrl.GetMoveSpeed(f.GOFNAOOIJBI,false)+"|"+maxTravelSeconds.Value+"|"+mobilizeSeconds.Value+"|"+foodDays.Value;
 static bool JourneyStillShort(DPEPLODJFLG c,BKEDHFGELMK w,int side,bool direct,double estimate,int requested,long home,long stock,HashSet<IntPtr> reserved,HashSet<string> officers){
  if(!rejectedBattleDispatches.TryGetValue(BattleDispatchKey(c,w,side,direct),out var last)||last.JourneyRoster==null||last.TripFood<=0)return false;
  double age=FDJBDOAONLG.PLOCBFJAEHB-last.Day;
  long reserve=5L*Math.Max(0,home-last.DepartingMen);
  if(age<0||age>=10||estimate+.01<last.Forecast||requested<last.Requested*.9||stock-ReservedFood(c.GNBJMIDPNMF)-reserve>=last.TripFood)return false;
  var now=FormationRoster(c,reserved,officers);
  if(last.JourneyRoster!=now.Shape||now.Raw<last.JourneyRaw*.95)return false;
  if(Gate("journey-short:"+c.GNBJMIDPNMF+":"+w.Pointer,10))Note($"battle-food-preflight source={c.GNBJMIDPNMF} war={w.DJCAONNAOAG} stock={stock} reserve={reserve} lastTrip={last.TripFood} noArmyCreated=true");
  return true;
 }
 static bool BattleDispatchReady(DPEPLODJFLG c,BKEDHFGELMK w,int side,bool direct,string signature,Func<double,bool> useful){
  string key=BattleDispatchKey(c,w,side,direct);if(!rejectedBattleDispatches.TryGetValue(key,out var old))return true;
  double day=FDJBDOAONLG.PLOCBFJAEHB;
  bool changed=old.Signature!=signature||day<old.Day||
   (old.Reason=="arrival-not-useful"&&double.IsFinite(old.Eta)&&useful(old.Eta))||
   (old.Reason=="journey-food"&&c.AMPFPDCFKML.CJOMACINGIP>old.Food+Math.Max(100,old.Food/10));
  if(changed){rejectedBattleDispatches.Remove(key);Note($"battle-retry-reopened source={c.GNBJMIDPNMF} war={w.DJCAONNAOAG} previousReason={old.Reason} reason=conditions-changed");return true;}
  if(day>=old.Until)return true;
  if(Gate("battle-retry:"+key,15))Note($"battle-retry-deferred source={c.GNBJMIDPNMF} war={w.DJCAONNAOAG} reason={old.Reason} retryDay={old.Until:F3} day={day:F3} unchangedFailures={old.Count} noArmyCreated=true");
  return false;
 }
 static void RejectBattleDispatch(DPEPLODJFLG c,BKEDHFGELMK w,int side,bool direct,string signature,string reason,double eta,int teamId,long sourceFood){
  string key=BattleDispatchKey(c,w,side,direct);double day=FDJBDOAONLG.PLOCBFJAEHB;int count=1;
  if(rejectedBattleDispatches.TryGetValue(key,out var old)&&old.Signature==signature&&old.Reason==reason&&day>=old.Day)count=Math.Min(3,old.Count+1);
  if(rejectedBattleDispatches.Count>=1024)rejectedBattleDispatches.Clear();
  double until=day+Math.Min(7,3*count);
  rejectedBattleDispatches[key]=new(){War=w.Pointer,Name=w.DJCAONNAOAG,Signature=signature,Reason=reason,Day=day,Until=until,Eta=eta,Count=count,Food=sourceFood};
  Note($"battle-dispatch-rejected source={c.GNBJMIDPNMF} faction={c.AMPFPDCFKML.FCCCAEMCIEL} war={w.DJCAONNAOAG} team={teamId} reason={reason} actualEta={eta:F1} retryDay={until:F3} attempt={count} scope=this-city-this-battle");
 }
 static void ObserveBattleDispatchDismissal(Wo_DeployTeamCtrl t){
  if(!t||!missions.TryGetValue(t.Pointer,out var m)||m.Id!=t.m_id||m.Faction!=t.m_belongPower||m.War==null||m.Name!=m.War.DJCAONNAOAG||t.m_warInfo!=null||ManualProtected(t)||string.IsNullOrEmpty(m.ProbeSignature))return;
  // A LeaveCity callback is not proof of useful travel. Remember immediate
  // native rollback too, but never blacklist normal arrival, merging, manual
  // redirection, or a later demobilization after a real journey.
  if(m.Departed&&(Environment.TickCount64-m.DepartureTick>10000||Environment.TickCount64<m.DepartureTick
   ||FDJBDOAONLG.PLOCBFJAEHB-m.DepartureDay>1||FDJBDOAONLG.PLOCBFJAEHB<m.DepartureDay
   ||t.m_deployState!=BCLMBKEEEMG.Expedition||!Same(t.m_targetWarInfo,m.War)||t.m_isEnterCity
   ||!string.IsNullOrEmpty(t.m_targetCity)||t.m_mergeTarget!=null||t.m_attackTarget!=null
   ||Vector3.Distance(t.GetPosition(),m.DeparturePosition)>5||Vector3.Distance(t.GetPosition(),m.War.HBDCHNBAMFL)<=10))return;
  missions.Remove(t.Pointer);
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(m.Source??"",out var c)||c.AMPFPDCFKML?.FCCCAEMCIEL!=m.Faction)return;
  RejectBattleDispatch(c,m.War,m.Side,m.Direct,m.ProbeSignature,m.Departed?"native-early-dismissal":"native-cancel-before-departure",m.ProbeEta,t.m_id,m.ProbeFood);
  Note($"battle-departure-cancelled team={t.m_id} source={m.Source} war={m.Name} state={t.m_deployState} target={t.m_targetCity} targetWar={t.m_targetWarInfo?.DJCAONNAOAG} power={t.GetCombatVal()} soldiers={t.GetSoldierNum(false)} nativeLeaveCityObserved={m.Departed} moved={Vector3.Distance(t.GetPosition(),m.DeparturePosition):F2} reason=see-dismiss-callsite");
 }
 static void ForgetBattleDispatchRetries(BKEDHFGELMK w){foreach(var key in rejectedBattleDispatches.Where(p=>p.Value.War==w.Pointer).Select(p=>p.Key).ToArray())rejectedBattleDispatches.Remove(key);}
}
