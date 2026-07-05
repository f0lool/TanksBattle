using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaneBomb : PoolObject
{
    private Vector3 direction;
    [SerializeField] private float speed = 10f;
   [SerializeField] private EffectDynamic explosion;
    [SerializeField] private string audioName;
    public void SetDirection(Vector3 direction) {
        this.direction = direction;
    }
    private bool Cast() {
        return Physics.Raycast(transform.position, transform.forward, 1f,2);
    }
    private void LateUpdate() {
        if (transform.position.y < 0f || Cast()) {
            PoolManager.Default.Pop(explosion,transform.position,Quaternion.identity);
           var sourse = SoundHolder.Default.PlayFromSoundPack(audioName);
            if (sourse != null) {
                sourse.transform.position = transform.position;
                sourse.spatialBlend = 1f;
            }
            PoolManager.Default.Push(this);
        } else {
            var dir = (direction*0.25f + Vector3.down);
            transform.position = transform.position + dir * speed * Time.deltaTime;
            transform.rotation = Quaternion.LookRotation(dir.normalized, transform.up);
        }
    }
}
