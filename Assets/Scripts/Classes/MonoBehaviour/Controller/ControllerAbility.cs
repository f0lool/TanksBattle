using DG.Tweening;
using System;
using UnityEngine;

public class ControllerAbility : MonoBehaviour
{
    private bool inExecute;
    private LevelMaster level;
    [SerializeField] private GameObject shellPrefab;
    [SerializeField] private EffectDynamic effect;
    [SerializeField] private string sfx;
    [SerializeField] private AudioSource source;
    private Tween tween;

    public bool InExecute { get => inExecute; set => inExecute = value; }
    public int Count {
        get => AbilityDataHolder.Default[0].Count;
        set => AbilityDataHolder.Default[0].Count = value;
    }
    public void Init(LevelMaster level) {
        this.level = level;
    }

    public void Execute( Action onComplete = default) {
        if (!InExecute && level != null) {

            var controller = level.Controllers.Current as ControllerShooter;
            if (controller != null) {
                var raw = controller.RawTargets;
                if (raw.Length > 0) {
                    tween?.Kill();
                    var op = SoundHolder.Default.GetSoundPack(sfx);
                    var s = DOTween.Sequence();
                    {
                        
                        var ops = op.sounds[0];
                        source.clip = ops.clip;
                        source.volume = ops.volume;
                        source.Play();
                    }
                    s.Append(DOVirtual.DelayedCall(0.5f,() => {
                        var ops = op.sounds[1];
                        source.clip = ops.clip;
                        source.volume = ops.volume;
                        source.Play();
                    }));

                    s.Join(DOVirtual.DelayedCall(1.5f,() => {
                        var ops = op.sounds[2];
                        source.clip = ops.clip;
                        source.volume = ops.volume;
                        source.Play();
                    }));
                    for (int i = 0; i < raw.Length; i++) {
                        var r = raw[i];
                        if (r.Character.IsAlive) {
                            for (int j = 0; j < 3; j++) {
                                var shell = Instantiate(shellPrefab,level.transform);
                                // shells.Add(shell);
                                var rpos = UnityEngine.Random.onUnitSphere;
                                rpos.y = 0;
                                rpos.Normalize();
                                rpos = rpos * j * 3;
                                var pos2 = r.Character.transform.position + rpos;
                                var pos1 = pos2 + Vector3.one * 100f;
                                shell.transform.position = pos1;
                                var t = DOVirtual.Float(0f, 1f, 2f, (p) => {
                                    shell.transform.position = Vector3.Lerp(pos1, pos2, p);
                                });
                                t.OnComplete(() => {
                                    var p = PoolManager.Default.Pop(effect, pos2, Quaternion.identity);
                                    shell.gameObject.SetActive(false);
                                    r.Character.Kill();
                                });
                                t.SetDelay(j*0.15f);

                                s.Join(t);
                            }
                            //s.Append(DOVirtual.DelayedCall(0.5f,() => { }));
                            
                        }
                        s.OnComplete(() => { InExecute = false; onComplete?.Invoke(); });
                        tween = s;

                    }
                    InExecute = true;
                    Count--;
                }
            }
        }
    }
}
