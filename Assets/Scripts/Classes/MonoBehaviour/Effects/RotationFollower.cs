using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotationFollower : MonoBehaviour
{
    [SerializeField] private Transform source;
	private bool hasSource;
	[SerializeField,Range(0f,1f)] private float weight = 1f;
	private Quaternion defaultRot;
	
	private void Awake()
	{
		if(hasSource = source != null)
		{
            defaultRot = transform.localRotation;

        }
    }
	public void SetSource(Transform source)
	{
		this.source = source;
		hasSource = true;

    }
	private void LateUpdate()
	{
		if (hasSource)
		{
			transform.localRotation = Quaternion.Slerp(defaultRot, source.localRotation, weight);
		}
	}
}
