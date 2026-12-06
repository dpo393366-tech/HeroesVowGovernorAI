using System;using System.Collections.Generic;using UnityEngine;
public sealed partial class StrategicSupport {
 sealed class EmptyAssembly {public int Id;public string Faction,Source;public double Day;}
 static readonly Dictionary<IntPtr,EmptyAssembly> abandonedAssemblies=new();
 static bool RepairAbandonedAssembly(Wo_DeployTeamCtrl t){
  bool candidate=LiveTeam(t)&&t.m_deployState==BCLMBKEEEMG.Assemble&&!t.m_isStarting&&t.m_assembleDay==0&&t.m_startAssembleDay==0&&t.m_isStatic
   &&t.m_warInfo==null&&t.m_targetWarInfo==null&&!OtherCampaignOrder(t)&&string.IsNullOrEmpty(t.m_targetCity)&&string.IsNullOrEmpty(t.m_tmpTargetCity)
   &&(t.m_listAssemblyCtrl?.Count??0)==0&&(t.m_listMovePos?.Count??0)==0&&(t.EFKKOGLBEDJ?.Count??0)==0
   &&!missions.ContainsKey(t.Pointer)&&!attackOrders.ContainsKey(t.Pointer)&&!capacityOrders.ContainsKey(t.Pointer)&&!huntOrders.ContainsKey(t.Pointer)&&!fieldReliefOrders.ContainsKey(t.Pointer)
   &&CampaignControlled(t,out _);
  if(!candidate){if(t)abandonedAssemblies.Remove(t.Pointer);return false;}
  if(!AKPDLMELHJO.GLCKKGJNMFO.TryGetValue(t.m_assembleCity??"",out var city)||city.AMPFPDCFKML?.FCCCAEMCIEL!=t.m_belongPower||city.NPKOEOFGNCK()||Vector3.Distance(t.GetPosition(),city.BKBGONADDJA)>8){abandonedAssemblies.Remove(t.Pointer);return false;}
  double day=FDJBDOAONLG.PLOCBFJAEHB;
  if(!abandonedAssemblies.TryGetValue(t.Pointer,out var old)||old.Id!=t.m_id||old.Source!=t.m_assembleCity||old.Faction!=t.m_belongPower||day<old.Day){
   abandonedAssemblies[t.Pointer]=new(){Id=t.m_id,Faction=t.m_belongPower,Source=t.m_assembleCity,Day=day};Note($"assembly-orphan-watch team={t.m_id} source={t.m_assembleCity} soldiers={t.GetSoldierNum(false)} reason=zero-dates-no-goal-no-assembly-controllers");return false;
  }
  if(day-old.Day<2)return false;
  int id=t.m_id,men=t.GetSoldierNum(false);string source=t.m_assembleCity;abandonedAssemblies.Remove(t.Pointer);
  DismissSupport(t);Note($"assembly-orphan-recovered team={id} source={source} soldiers={men} action=native-return-at-origin preservedManualOrders=true");return true;
 }
}
