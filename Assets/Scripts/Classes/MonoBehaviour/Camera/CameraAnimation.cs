using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraAnimation : MonoBehaviour
{

    private CameraObject cameraObject;
    //private CameraRotation cameraRotation;
    //[SerializeField] private float recoil = -4.5f;
    //private bool inRecoil;
    [Header("Recoil")]
    [SerializeField] private float recoilZoomScale = -0.075f;
    [SerializeField] private float recoilRoll = 10f;
    [SerializeField] private AnimationCurve recoilVerticalCurve;
    [SerializeField] private AnimationCurve recoilRollCurve;
    [SerializeField] private float recoilDurationScale = 1.0f;
    //private bool inHurt;
    [Header("Hurt")]
    [SerializeField] private Vector2 hurtAngle = new Vector2(5f,10f);
    [SerializeField] private AnimationCurve hurtVerticalCurve;
    [SerializeField] private AnimationCurve hurtRollCurve;
    [SerializeField] private float hurtDuration = 0.75f;
    private Quaternion rotation = Quaternion.identity;
    private int dir = -1;
    private Tween markAnim;

    public Quaternion Rotation { get => rotation; }

    public void SetCamera(CameraObject cameraObject)
    {
        this.cameraObject = cameraObject;
    }
    //public void SetCameraRotation(CameraRotation cameraRotation)
    //{
    //    this.cameraRotation = cameraRotation;
    //}
    public void Hurt()
    {
       // if (!inHurt)
        {
            //inHurt = true;
            dir = -dir;
            markAnim?.Kill();

            float rV = Random.Range(hurtAngle.x, hurtAngle.y);
            float rR = Random.Range(hurtAngle.x, hurtAngle.y);
            markAnim = DOTween.To(() => 0f,
                (v) => {
                    float tV = hurtVerticalCurve.Evaluate(v);
                    float tR = hurtRollCurve.Evaluate(v);


                    Quaternion vert = Quaternion.AngleAxis(rV * tV, Vector3.right);
                    Quaternion roll = Quaternion.AngleAxis(rR * dir * tV, Vector3.forward);
                    rotation = roll * vert;


                },
                1f, hurtDuration).SetEase(Ease.Linear, 0.25f);//.OnComplete(() => { inHurt = false;});

        }
    }
    public void Recoil()
    {
       // if (!inRecoil)
        {
            float recoil = recoilZoomScale * cameraObject.Virtual.m_Lens.FieldOfView;

            //cameraRotation.IsActive = false;
           // inRecoil = true;
            dir = -dir;
            markAnim?.Kill();
            markAnim = DOTween.To(() => 0f,
                (v) => {
                    float tV = recoilVerticalCurve.Evaluate(v);
                    float tR = recoilRollCurve.Evaluate(v);
                    Quaternion vert = Quaternion.AngleAxis(recoil * tV, Vector3.right);
                    Quaternion roll = Quaternion.AngleAxis(recoilRoll * dir * tV, Vector3.forward);
                    rotation = roll * vert;


                },
                1f, GameData.Default.scopeReturnDelay * recoilDurationScale).SetEase(Ease.Linear, 0.25f);//.OnComplete(() => { inRecoil = false;});

        }
    }
}
