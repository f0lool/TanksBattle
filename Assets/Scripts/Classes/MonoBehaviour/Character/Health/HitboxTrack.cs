using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;

public class HitboxTrack : Hitbox
{
    [SerializeField] private int trackId = 1;
    [SerializeField] private CharacterModel model;
    [SerializeField] private Movement movement;
    [SerializeField] private Vector2 force = new Vector2(4f, 6f), angular = new Vector2(60f, 360f);
    [SerializeField] private bool disableMove = true;
    private int wheelsLengthHalf;
    private bool isActive = true;
    private void Awake()
    {
        wheelsLengthHalf = model.Wheels.Length / 2;
    }
    public override bool Hurt(DamageStruct damage)
    {
        if (base.Hurt(damage))
        {
            if(isActive && disableMove)
            {
                int dir = trackId > 0 ? 1 : -1;
                Detach(trackId * wheelsLengthHalf,(1+ trackId)* wheelsLengthHalf);
                BreakTrack(trackId, dir);
                movement.DisableMovement(dir);
                isActive = false;
            }
            return true;
        }
        return false;
    }
    private void Detach(int from, int to)
    {
        bool hasRand = false;
        for (int i = from; i < to && i < model.Wheels.Length; i++)
        {
            if (!model.Wheels[i].detached)
            {
                if (!hasRand && Random.value >= 0.5f)
                {
                    hasRand = true;
                    model.Wheels[i].transform.localRotation = Random.rotation;
                    continue;
                }
                else
                    hasRand = false;

                model.Wheels[i].detached = true;
                model.Wheels[i].renderer.enabled = true;
                model.Wheels[i].transform.SetParent(health.transform.parent);
                Vector3 force = (
                    (model.Wheels[i].transform.position - health.transform.position).normalized + 
                    Vector3.up) * Random.Range(this.force.x, this.force.y);
                Vector3 angular = Random.onUnitSphere * Random.Range(this.angular.x, this.angular.y);
                PhysicHandler.Default.Add(model.Wheels[i].transform, force, angular, health.transform.position.y);
            }
        }
    }

    private void BreakTrack(int id, int dir)
    {
        if(model.Tracks.Length >= 2)
        {
            model.Tracks[id].transform.localRotation *= Quaternion.AngleAxis(30f*dir,Vector3.forward);
        }
    }
}
