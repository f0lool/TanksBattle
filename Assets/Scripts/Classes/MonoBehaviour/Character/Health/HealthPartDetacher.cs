using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class HealthPartDetacher : HealthAction
{
    [SerializeField] private CharacterModel model;
    [SerializeField] private Vector2 force = new Vector2(4f,6f), angular = new Vector2(60f,360f);
    private int maxCount, currentCount;
    private int lastId;
    private void Awake()
    {
        currentCount = maxCount = model.Parts.Length;
    }
    private void Detach(int count)
    {
        for (int i = 0; i < count; i++)
        {
            if (lastId < model.Parts.Length)
            {

                if (!model.Parts[lastId].detached)
                {
                    model.Parts[lastId].detached = true;
                    model.Parts[lastId].renderer.enabled = true;
                    model.Parts[lastId].transform.SetParent(health.transform.parent);
                    Vector3 force = ((model.Parts[lastId].transform.position - health.transform.position).normalized + Vector3.up * 0.5f) * Random.Range(this.force.x, this.force.y);
                    Vector3 angular = Random.onUnitSphere * Random.Range(this.angular.x, this.angular.y);
                    PhysicHandler.Default.Add(model.Parts[lastId].transform, force, angular,health.transform.position.y);
                    model.Parts[lastId].transform.gameObject.AddComponent<Rigidbody>();
                    currentCount--;
                }
                lastId++;
            }
        }
    }
    protected override void OnHurt(DamageStruct damage)
    {
        if (currentCount > 0)
        {
            int count = Mathf.RoundToInt(maxCount * damage.amount / health.MaxHealth);
            if (count > 0)
            {
                Detach(count);
            }
        }
    }
    protected override void OnDeath(DamageStruct damage)
    {
        int count = currentCount;
        if (count > 0)
        {
            Detach(count);
        }
    }
}
