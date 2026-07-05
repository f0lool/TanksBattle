using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ControllerCamera : ControllerBase
{
    [SerializeField] protected CameraObject cam;
	[SerializeField] protected CameraObject[] subCams;
	private int currentSubCam = -1;
    private bool hasCamera;
    [SerializeField] private bool teleport, waitCamera = true;
    public override void Init(LevelMaster levelMaster)
    {
        
        hasCamera = cam != null;
    }
    public override bool Appear()
    {
        if (base.Appear())
        {
            if (hasCamera)
            {
                if (teleport)
                    UIManager.Default.Transition.Execute(Teleport,null);
                else
                    cam.Select();
            }
            
            return true;
        }
        return false;
    }
    protected override bool HandleAppear()
    {
        if (!hasCamera || !waitCamera || CheckCam())
        {
            base.HandleAppear();
            return true;
        }
        return false;
    }
    
	private bool CheckCam()
	{
		Vector3 c0;
		if(currentSubCam >= 0 && subCams.Length > 0)		
			c0 = subCams[currentSubCam].Virtual.transform.position;		
		else
			c0 = cam.Virtual.transform.position;
		Vector3 c1 = CinemachineBrain.Default.transform.position;
		if ((c0 - c1).sqrMagnitude < 0.01f)
			return !NextCam();

        return false;
	}
	
	private bool NextCam()
	{
		currentSubCam++;
		if(currentSubCam >= subCams.Length || subCams.Length <= 0)
			return false;
		else
		{
			subCams[currentSubCam].Select();
			return true;
		}
		
	}
    protected virtual void Teleport()
    {
        CinemachineBrain.Default.SetBlendTimeWithTimer(0f,0.5f);
        cam.Select();
        Transform mc = CinemachineBrain.Default.transform;
        Transform tc = cam.Virtual.transform;
        mc.position = tc.position;
        mc.rotation = tc.rotation;

    }
}
