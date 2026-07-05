using Dreamteck.Splines;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;

public class CharacterAI : MonoBehaviour {
    [SerializeField] private Character character;
    private Weapon weapon;
    [SerializeField] private bool hasTarget;
    [SerializeField] private Character target;
    private Vector3 targetPointOffset;
    [SerializeField] private Vector2 targetAimOffsetRange = new Vector2(0.5f, 2.5f);
    [SerializeField] private bool setRandomDirection;
    [SerializeField] private bool canStop = true;
    private bool forceIdleEnd;
    [SerializeField] private Vector2 timeToStop = new Vector2(3.0f, 8.0f);
    [SerializeField] private Vector2 timeToMove = new Vector2(2.0f, 4.0f);
    [SerializeField] private Vector2 timeToDefaultRandom = new Vector2(2.0f, 4.0f);
    private float nextTime, nextDefault, nextShoot;
    private bool isStopped = false;
    [SerializeField] private PathFollower pathFollower;
    [SerializeField] private SplineComputer idleSpline, angrySpline, escapeSpline;


    public event System.Action<CharacterAI> OnShoot;
    private SplineFollower.Wrap wrap;
#if UNITY_EDITOR
    public bool DEBUG_Wait;

#endif
    private Vector3 TargetPoint =>
        target.Invincible ?
        target.Movement.Orientation.Origin.position +
        targetPointOffset - target.Movement.Orientation.Forward * 2f :
        target.Movement.Orientation.Origin.position;
    public Character Character => character;
    public bool HasTarget => hasTarget;

    public PathFollower PathFollower { get => pathFollower;  }

    private void OnEnable() {
        character.OnDeath += OnDeath;
        weapon = character.Weapon;
        pathFollower.SetCharacter(character);
    }

    private void Awake() {
        character.OnDeath += OnDeath;
        weapon = character.Weapon;
        pathFollower.SetCharacter(character);
        wrap = pathFollower.Wrap;
        ChangePath(idleSpline);
        nextDefault = Time.time + Random.Range(timeToDefaultRandom.x, timeToDefaultRandom.y);
        nextTime = Time.time + Random.Range(timeToStop.x, timeToStop.y);
    }
    private void OnDestroy() {
        character.OnDeath -= OnDeath;
    }
    private void OnDeath(DamageStruct @struct) {
        enabled = false;
    }
    public void SetForceIdleEnd() {
        forceIdleEnd = true;
        pathFollower.Wrap = SplineFollower.Wrap.Default;
    }
    public void ClearTarget() {
        hasTarget = false;
        //target = null;
    }
    public void ReplacePath(SplineComputer idle, SplineComputer angry, SplineComputer escape) {
        idleSpline = idle; angrySpline = angry; escapeSpline = escape;
        SetIdle(true);
    }
    public void SetTarget(Character character) {
        if (target != character) {
            hasTarget = true;
            target = character;

            SetRandomTargetOffset();
            if (!forceIdleEnd || pathFollower.OnPathEnd) {
                ChangePath(angrySpline);
                if (forceIdleEnd) {
                    pathFollower.Wrap = wrap;
                    forceIdleEnd = false;
                }
            }
            nextShoot = Time.time + Random.Range(1f, 2f);
            nextTime = Time.time + Random.Range(timeToStop.x, timeToStop.y);
        }
    }
    public void SetIdle(bool snap) {
        ChangePath(idleSpline);
        pathFollower.SetLoop(true);
        nextDefault = Time.time + Random.Range(timeToDefaultRandom.x, timeToDefaultRandom.y);
        nextTime = Time.time + Random.Range(timeToStop.x, timeToStop.y);
        if (snap) {

            var pos = pathFollower.GetPosition(0);
            character.Movement.Body.position = pos;
            character.Movement.SetTargetPosition(pos);
        }
       
    }
    public void SetEscape() {
        hasTarget = false;
        setRandomDirection = false;
        character.Movement.Stop();
        pathFollower.ChangeSpline(escapeSpline);
        pathFollower.UpdateScaleSpeed(4f);
        pathFollower.UpdateScaleAngular(4f);
        pathFollower.SetLoop(false);
        isStopped = false;
        nextTime = Time.time + 100000;
    }
    private void ChangePath(SplineComputer spline) {
        if (spline != null) {
            pathFollower.UpdateScaleSpeed(1f);
            pathFollower.UpdateScaleAngular(1f);
            pathFollower.ChangeSpline(spline);
            pathFollower.SetLoop(true);
            if (setRandomDirection)
                pathFollower.ChangeDirection((Random.value >= 0.5f ? 1f : -1f));
        }
    }
    private bool CheckTarget() {
        if (!target.IsAlive && hasTarget) {
            hasTarget = false;
            return false;
        }
        return true;
    }
#if UNITY_EDITOR
    [ContextMenu("Reset Spline")]
    private void ResetSpline() {
        ChangePath(idleSpline);

    }
#endif
    private void LateUpdate() {
        if (character.enabled) {
            if (!isStopped) {
#if UNITY_EDITOR
                if (pathFollower.enabled && !DEBUG_Wait)
#else
            if (pathFollower.enabled)
#endif
                    pathFollower.Follow();
                if (Time.time >= nextTime && canStop && !forceIdleEnd) {
                    isStopped = true;
                    nextTime = Time.time + Random.Range(timeToMove.x, timeToMove.y);

                }
            } else {
                if (Time.time >= nextTime && canStop && !forceIdleEnd) {
                    isStopped = false;
                    nextTime = Time.time + Random.Range(timeToStop.x, timeToStop.y);

                }
            }
            if (hasTarget) {
                if (!CheckTarget()) {
                    ChangePath(idleSpline);
                } else {

                    if (forceIdleEnd && pathFollower.OnPathEnd && pathFollower.Current != angrySpline) {
                        pathFollower.ChangeSpline(angrySpline);

                            pathFollower.Wrap = wrap;
                            forceIdleEnd = false;
                    }


                    if (CheckOrientation()) {


                        if (Time.time >= nextShoot && weapon.ShootDirect(target, weapon.MuzzlePoint.position, TargetPoint)) {                          
                            SetRandomTargetOffset();
                            OnShoot?.Invoke(this);
                        }
                    }
                    if (weapon.Clip <= 0 && !weapon.InReload)
                        weapon.Reload();
                }

                character.Movement.Orientation.RotateTo(TargetPoint);
            } else {
                character.Movement.Orientation.RotateToDefault();
                if (Time.time >= nextDefault) {
                    nextDefault = Time.time + Random.Range(timeToDefaultRandom.x, timeToDefaultRandom.y);
                    if (character.Movement.Orientation.DefaultOffset != Vector2.zero)
                        character.Movement.Orientation.DefaultOffset = Vector2.zero;
                    else
                        character.Movement.Orientation.DefaultOffset = new Vector2(0f, Random.Range(-30f, 30f));
                }
            }

        }

    }
    private bool CheckOrientation() {
        Vector3 dir1 = TargetPoint - character.Movement.Orientation.Origin.position;
        dir1.y = 0f;
        dir1.Normalize();
        Vector3 dir2 = Quaternion.AngleAxis(character.Movement.Orientation.Angle.y, Vector3.up) * Vector3.forward;
        return Vector3.Dot(dir1, dir2) > 0.9f;
    }
    private Vector3 SetRandomTargetOffset() {
        if (target.Invincible)
            return targetPointOffset = Random.onUnitSphere * Random.Range(targetAimOffsetRange.x, targetAimOffsetRange.y);
        return targetPointOffset = Vector3.zero;
    }
    private void OnDrawGizmos() {
        if (character != null) {
            if (idleSpline != null) {
                Gizmos.color = Color.green;
                var p = idleSpline.EvaluatePosition(0.5f);
                Gizmos.DrawLine(character.transform.position, p);
                Gizmos.DrawWireSphere(p, 0.25f);
            }
            if (angrySpline != null) {
                Gizmos.color = Color.red;
                var p = angrySpline.EvaluatePosition(0.5f);
                Gizmos.DrawLine(character.transform.position, p);
                Gizmos.DrawWireSphere(p, 0.25f);
            }
            if (escapeSpline != null) {
                Gizmos.color = Color.magenta;
                var p = escapeSpline.EvaluatePosition(0.5f);
                Gizmos.DrawLine(character.transform.position, p);
                Gizmos.DrawWireSphere(p, 0.25f);
            }
        }
    }


}
