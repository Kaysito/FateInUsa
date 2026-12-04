using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
public static class InstallCarlosAirAttack2026 {
 public static string Run() {
  string root="Assets/_FateInUSA/Generated/Characters/Carlos/";
  string cp=root+"Carlos_Animator.controller", backup=root+"Carlos_Animator_antes_ataque_aereo.controller", ap=root+"Carlos_AirAttack.anim";
  var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(cp);
  if(controller==null) throw new Exception("Controller missing");
  var sm=controller.layers[0].stateMachine;
  var states=sm.states.Select(x=>x.state).ToDictionary(x=>x.name);
  foreach(var n in new[]{"Idle","Jump","Fall"}) if(!states.ContainsKey(n)) throw new Exception("State missing: "+n);
  foreach(var n in new[]{"Grounded","VerticalSpeed"}) if(!controller.parameters.Any(x=>x.name==n)) throw new Exception("Parameter missing: "+n);
  var sprites=AssetDatabase.LoadAllAssetsAtPath("Assets/_FateInUSA/Art/Prepared/Characters/CarlosAir/Carlos_AirAttack_Sheet.png").OfType<Sprite>().OrderBy(x=>x.name).ToArray();
  if(sprites.Length!=4) throw new Exception("Expected 4 sprites, got "+sprites.Length);
  if(AssetDatabase.LoadAssetAtPath<AnimationClip>(ap)!=null || states.ContainsKey("AirAttack")) throw new Exception("Already installed; refusing to overwrite");
  if(!System.IO.File.Exists(backup) && !AssetDatabase.CopyAsset(cp,backup)) throw new Exception("Backup failed");
  var clip=new AnimationClip { name="Carlos_AirAttack", frameRate=12f };
  var keys=new ObjectReferenceKeyframe[5]; for(int i=0;i<5;i++) keys[i]=new ObjectReferenceKeyframe{time=i/12f,value=sprites[Math.Min(i,3)]};
  AnimationUtility.SetObjectReferenceCurve(clip,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),keys);
  AssetDatabase.CreateAsset(clip,ap);
  if(!controller.parameters.Any(x=>x.name=="AirAttack")) controller.AddParameter("AirAttack",AnimatorControllerParameterType.Trigger);
  var state=sm.AddState("AirAttack"); state.motion=clip;
  var enter=sm.AddAnyStateTransition(state); enter.hasExitTime=false;enter.hasFixedDuration=true;enter.duration=0.03f;enter.canTransitionToSelf=false;enter.AddCondition(AnimatorConditionMode.If,0,"AirAttack");enter.AddCondition(AnimatorConditionMode.IfNot,0,"Grounded");
  var idle=state.AddTransition(states["Idle"]);idle.hasExitTime=true;idle.exitTime=1;idle.duration=0;idle.AddCondition(AnimatorConditionMode.If,0,"Grounded");
  var jump=state.AddTransition(states["Jump"]);jump.hasExitTime=true;jump.exitTime=1;jump.duration=0;jump.AddCondition(AnimatorConditionMode.IfNot,0,"Grounded");jump.AddCondition(AnimatorConditionMode.Greater,0.01f,"VerticalSpeed");
  var fall=state.AddTransition(states["Fall"]);fall.hasExitTime=true;fall.exitTime=1;fall.duration=0;fall.AddCondition(AnimatorConditionMode.IfNot,0,"Grounded");fall.AddCondition(AnimatorConditionMode.Less,0.01f,"VerticalSpeed");
  EditorUtility.SetDirty(controller);AssetDatabase.SaveAssets();return "Installed 4-frame aerial animation; controller backup: "+backup;
 }
}
