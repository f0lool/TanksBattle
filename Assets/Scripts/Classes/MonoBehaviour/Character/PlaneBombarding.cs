using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneBombarding : MonoBehaviour
{
    [SerializeField] private CharacterAI characterAI;
    [SerializeField] private Movement movement;
    [SerializeField] private PlaneBomb bomb;
    [SerializeField] private Vector2 time;
    [SerializeField] private Transform point;
    private float nextTime;
    

    private void LateUpdate() {
        if(characterAI.Character.IsAlive && characterAI.enabled) {


            if (Time.time >= nextTime) {
               var b = PoolManager.Default.Pop(bomb, point.position, transform.rotation) as PlaneBomb;
                b.SetDirection(movement.Body.velocity.normalized);
                nextTime = Time.time + Random.Range(time.x,time.y);
            }

        } else {
            nextTime = Time.time + Random.Range(time.x, time.y);
        }
    }

}
