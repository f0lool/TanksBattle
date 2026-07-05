using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.TextCore.Text;

public class TankAnimation : MonoBehaviour
{
    [SerializeField] private Character character;
    private bool inMove;
    private float lastMoveTime;
    [SerializeField] private Animator animator;
    [SerializeField] private float hitWeight = 1f;
    [SerializeField] private float shootWeight = 1f;
    private float lastHitTime;
    //private int shootHash = Animator.StringToHash("Shoot");
    private int moveHash = Animator.StringToHash("Move");
    private int stopHash = Animator.StringToHash("Stop");
    private int hitHash = Animator.StringToHash("Hit");
    private int hitDirXHash = Animator.StringToHash("HitDirX");
    private int hitDirYHash = Animator.StringToHash("HitDirY");
    private int hitWeightHash = Animator.StringToHash("HitWeight");
    private int shootDirXHash = Animator.StringToHash("ShootDirX");
    private int shootDirYHash = Animator.StringToHash("ShootDirY");
    private int shootWeightHash = Animator.StringToHash("ShootWeight");

    private void Awake()
    {
        if (character != null)
        {
            animator.SetFloat(hitWeightHash, hitWeight);
            animator.SetFloat(shootWeightHash, shootWeight);
            character.Movement.OnMoveChange += OnMoveChange;
            OnMoveChange(character.Movement.HasMovement);
            character.OnHurt += OnHurt;
            //character.Weapon.OnShoot += OnShoot;
        }
        else
        {
            enabled = false;
            animator.enabled = false;
        }
    }
    private void OnDestroy()
    {
        if (character != null)
        {
            character.Movement.OnMoveChange -= OnMoveChange;
            character.OnHurt -= OnHurt;
            //character.Weapon.OnShoot -= OnShoot;
        }
    }
    private void OnMoveChange(bool move)
    {
        if (character.IsAlive && move != inMove && (Time.time - lastMoveTime) >= 0.5f && Time.time - lastHitTime > 0.5f)
        {
            if (move)
            {

                animator.CrossFade(moveHash, 0.1f);
            }
            else
                animator.CrossFade(stopHash, 0.1f);
            lastMoveTime = Time.time;
            inMove = move;
        }
    }
    private void OnShoot()
    {
        //if (character.IsAlive)
        //{
        //    var dir = character.Weapon.MuzzlePoint.position - transform.position;
        //    dir.y = 0f;

        //    dir = character.Movement.Rotation * dir;
        //    dir.Normalize();
        //    animator.SetFloat(shootDirXHash, dir.x);
        //    animator.SetFloat(shootDirYHash, dir.z);
        //    animator.Play(shootHash);
        //}
    }
    private void OnHurt(DamageStruct damage)
    {
        if (character.IsAlive)
        {
            var dir = damage.point - transform.position;
            dir.y = 0f;

            dir = Quaternion.Inverse(character.Movement.Rotation) * dir;
            dir.Normalize();
            animator.SetFloat(hitDirXHash, dir.x);
            animator.SetFloat(hitDirYHash, dir.z);
            animator.Play(hitHash);
            lastHitTime = Time.time;
        }
    }
}
