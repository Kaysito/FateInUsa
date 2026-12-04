using System;using System.Threading.Tasks;using UnityEngine;
public static class VerifyCarlosJump2026 {
 public static async Task<string> Run(){var p=GameObject.Find("Carlos - controlable");var motor=p.GetComponent<CharacterMotor2D>();var attack=p.GetComponent<PlayerAttack2D>();var anim=p.GetComponent<Animator>();var r=p.GetComponent<SpriteRenderer>();motor.QueueJump();await Task.Delay(140);bool grounded=motor.IsGrounded;bool fired=attack.TryPrimaryAttack();string frame=r.sprite?r.sprite.name:"none";bool attackState=anim.GetCurrentAnimatorStateInfo(0).IsName("Attack");return "grounded="+grounded+" fired="+fired+" attackState="+attackState+" frame="+frame;}
}
