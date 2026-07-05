using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KillCamera : CameraObject
{
    private bool isActive;
    [SerializeField] private float angular = 360f;
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private Transform point;
    [SerializeField] private Vector3 startCameraOffset, middleCameraOffset, endCameraOffset;
    private Sequence tween;

    public bool IsActive => isActive;

    private void Awake()
    {
        point.gameObject.SetActive(false);
    }
    public void Execute(Vector3 from, Vector3 to, System.Action finishAction)
    {
        if (!isActive)
        {
            enabled = isActive = true;
            particle.Play();
            point.gameObject.SetActive(true);
            CinemachineBrain.Default.SetBlendTime(0.15f);
            Select();
            point.position = from;
            point.rotation = Quaternion.LookRotation((to - from).normalized, Vector3.up);

            Vector3 camFrom = cam.transform.position = from + point.rotation * startCameraOffset;
            Vector3 camTo = to + point.rotation * endCameraOffset;
            Vector3 camMid = Vector3.Lerp(from, to, 0.5f) + point.rotation * middleCameraOffset;


            cam.transform.rotation = Quaternion.LookRotation((from - camFrom).normalized, Vector3.up);

            tween?.Kill();

            tween = DOTween.Sequence();
            tween.Append(DOTween.To(() => 0f,
                (v) =>
                {
                    point.position = Vector3.Lerp(from, to, v * 0.5f);
                    cam.transform.position = Vector3.Lerp(camFrom, camMid, v);
                    cam.transform.rotation = Quaternion.LookRotation((point.position - cam.transform.position).normalized, Vector3.up);
                },
                1f, GameData.Default.killCameraDuration * 0.5f).SetEase(Ease.Linear));
            tween.Append(DOTween.To(() => 0f,
                (v) =>
                {
                    point.position = Vector3.Lerp(from, to, v * 0.5f + 0.5f);
                    cam.transform.position = Vector3.Lerp(camMid, camTo, v);
                    cam.transform.rotation = Quaternion.LookRotation((point.position - cam.transform.position).normalized, Vector3.up);
                },
                1f, GameData.Default.killCameraDuration * 0.5f).SetEase(Ease.Linear));
            tween.SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    isActive = false;
                    CinemachineBrain.Default.DefaultBlendTime();
                    point.gameObject.SetActive(false);
                    particle.Stop(true);
                    finishAction?.Invoke();
                });
        }
    }
    private void LateUpdate()
    {
        if (isActive)
        {
            point.localRotation *= Quaternion.AngleAxis(angular * Time.deltaTime, Vector3.forward);
        }
        else
            enabled = false;
    }
}
