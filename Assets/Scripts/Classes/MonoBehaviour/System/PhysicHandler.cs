using System.Collections;
using System.Collections.Generic;
using System.IO.Ports;
using UnityEngine;

public class SimplePhysic
{
    private Transform transform;
    private Vector3 momentum;
    private Vector3 gravity;
    private Vector3 angular;
    private float gravityScale;
    private float floorY;
    private int bounceCount;
    public SimplePhysic(Transform transform, Vector3 momentum, Vector3 angular, float gravityScale,float floorY = 0f)
    {
        this.transform = transform;
        this.momentum = momentum;
        this.angular = angular;
        this.gravityScale = gravityScale;
        this.floorY = floorY;
    }
    public void Simulate()
    {
        gravity += Physics.gravity * gravityScale * Time.deltaTime;
        momentum = Vector3.MoveTowards(momentum, Vector3.zero, 2f* Time.deltaTime);
        angular = Vector3.MoveTowards(angular, Vector3.zero, Time.deltaTime);
        transform.rotation = transform.rotation * Quaternion.Euler(Time.deltaTime * angular);
        transform.position = transform.position + (momentum+ gravity) * Time.deltaTime;

        Vector3 pos = transform.position;
        if (pos.y <= floorY)
        {
            if (bounceCount < GameData.Default.maxBounceCount)
            {
                pos.y = floorY + 0.05f;
                bounceCount++;
                momentum.y = -(gravity.y + momentum.y) * 0.75f;
                gravity = Vector3.zero;
                transform.position = pos;
            }
            else
            {
                momentum.y = gravity.y = 0;
                gravityScale = 0f;
                pos.y = floorY;
                transform.position = pos;
            }
        }
    }
    public bool Check()
    {
        return momentum.sqrMagnitude <= 0.01f;
    }
    public void Clear()
    {
        momentum = Vector2.zero;
        gravityScale = 0f;
        transform.gameObject.SetActive(false);
    }
}

public class PhysicHandler : Singleton<PhysicHandler>
{
    private LinkedList<SimplePhysic> physics = new LinkedList<SimplePhysic>();
    protected override void OnAwake()
    {
        base.OnAwake();
        LevelManager.Default.OnLevelPreLoad += OnLevelPreLoad;
    }

    private void OnDestroy()
    {
        LevelManager.Default.OnLevelPreLoad -= OnLevelPreLoad;
    }
    private void OnLevelPreLoad(bool has,LevelMaster level)
    {
        if (has)
        {
            Clear();
        }
    }
    public void Add(Transform transform,Vector3 force,Vector3 angular,float floorY)
    {
        SimplePhysic sp = new SimplePhysic(transform,
            force, angular, GameData.Default.gravityScale, floorY);
        physics.AddLast(sp);
        enabled = true;
    }
    private void LateUpdate()
    {
        if (physics.Count > 0)
        {
            var iter = physics.First;
            while (iter != null)
            {
                var sp = iter.Value;
                sp.Simulate();
                if (sp.Check())
                {
                    var tmp = iter;
                    iter = iter.Next;
                    physics.Remove(tmp);
                    //sp.Clear();
                }
                else
                    iter = iter.Next;
            }
        }
        else
            enabled = false;
    }
    public void Clear()
    {
        physics.Clear();
    }
}
