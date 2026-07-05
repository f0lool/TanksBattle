using Dreamteck.Splines;
using System;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
    private bool hasCharacter;
    [SerializeField] private Character character;
    private bool hasSpline;
    private SplineComputer spline;
    
    [SerializeField] private SplineFollower.Wrap wrap = SplineFollower.Wrap.Loop;
    
    private bool followPath, waitRotate;
    private float movementScale = 1f;
    private float direction = 1f;
    private Vector3 distance;
    private float percent = 0f;
    [SerializeField] private bool useRotateDelay,useStopRotate = true;
    private float rotateDelayTime;
    private SplineSample currentSample;
    private bool isLooped;

    public event System.Action<SplineTrigger> OnTriggerEnter;
    public event System.Action OnPathFinish;

    private SplineSample CurrentSample
    {
        get => currentSample;
        set
        {
            float dot = 0f;
            if (currentSample != null)
            {
                distance = value.position - currentSample.position;

                Vector3 dir = distance.normalized;

                dot = Vector3.Dot(dir, character.Movement.Forward);
            }
            else
            {
                distance = value.position - character.Movement.Position;

                Vector3 dir = distance.normalized;

                dot = Vector3.Dot(dir, character.Movement.Forward);
            }
            currentSample = value;

            if (useStopRotate && (waitRotate = dot < 0.5f))
            {
                character.Movement.StopRotate();
                if(useRotateDelay)
                    rotateDelayTime = Time.time;
            }




        }
    }

    public void UpdateScaleSpeed(float scale) {
        character.Movement.SpeedScale = scale;
    }
    public void UpdateScaleAngular(float scale) {
        character.Movement.AngularScale = scale; 
    }

    public float Progress 
    { 
        get 
        {
            if (direction > 0)
                return percent;
            else
                return 1f - percent;
        } 
    }
    public bool OnPathEnd 
    { 
        get 
        {
            if (direction > 0)
                return (character.Movement.Position - spline.EvaluatePosition(1.0)).sqrMagnitude <= 0.04f;
            else
                return (character.Movement.Position - spline.EvaluatePosition(0.0)).sqrMagnitude <= 0.04f;
        } 
    }

    public SplineComputer Current => spline;

    public SplineFollower.Wrap Wrap { get => wrap; set => wrap = value; }

    public void SetCharacter(Character character)
    {
        hasCharacter = true;
        this.character = character;
    }
    public void Pause()
    {
        if(!enabled)
        enabled = false;
    }
    public void Resume()
    {
        if (enabled)
        {
            CurrentSample = CurrentSample;
            enabled = true;
        }
    }
    public void ChangeSpline(SplineComputer spline, bool useClosestSample = true)
    {

        if (spline == null) {
            hasSpline = false;
            enabled = false;
            return;
        }

        hasSpline = true;
        this.spline = spline;
        movementScale = 1f / spline.CalculateLength();
        direction = 1f;
        percent = 0f;


        if (useClosestSample && hasCharacter)
        {
            EvaluateClosest();
        }
        else
        {
           
            CurrentSample = spline.Evaluate(percent);
            followPath = true;

        }
        enabled = true;
    }
    public void ChangeDirection()
    {
        ChangeDirection(-direction);
    }
    public void ChangeDirection(float direction)
    {
        this.direction = direction;
        if(followPath)
            EvaluatePath();
        enabled = true;
    }
    public bool Follow()
    {
        if (hasSpline && hasCharacter && enabled && character.Movement.CanMove)
        {
            if (followPath)
            {

                Quaternion angle = direction > 0 ? CurrentSample.rotation : CurrentSample.rotation * Quaternion.AngleAxis(180f, Vector3.up);


                if (waitRotate)
                {
                    character.Movement.StopMove();
                    if (Time.time - rotateDelayTime >= 1.5f)
                    waitRotate = !character.Movement.RotateTo(angle);
 
                }
                else
                {


                    character.Movement.MoveTo(CurrentSample.position);
                    character.Movement.RotateTo(angle);

                    EvaluatePath();



                }
               return LoopPath();
            }
            else
            {
                if (waitRotate)
                {

                    character.Movement.StopMove();
                    if (Time.time - rotateDelayTime >= 1.5)
                        waitRotate = !character.Movement.RotateTo(currentSample.position);

                }
                else
                {


                    character.Movement.RotateTo(currentSample.position);
                    followPath = character.Movement.MoveTo(currentSample.position);

                }
            }
        }
        return false;
    }

    private void EvaluatePath()
    {
        float prev = percent;
        percent = Mathf.Clamp01(percent + direction * character.Movement.Speed * movementScale * Time.deltaTime);
        CurrentSample = spline.Evaluate(percent);
        CheckTriggers(prev, percent);
        followPath = true;
    }
    private void CheckTriggers(float start, float end)
    {
        var triggerGroups = spline.triggerGroups;
        for (int i = 0; i < triggerGroups.Length; i++)
        {
            var triggers = triggerGroups[i].triggers; 
            for (int j = 0; j < triggers.Length; j++)
            {
                if (triggers[j] != null && triggers[j].Check(start, end))
                {
                    OnTriggerEnter?.Invoke(triggers[j]);
                }
            }
        }

    }
    private void EvaluateClosest()
    {
        CurrentSample = GetClosestSample(character.Movement.Position);
        percent = (float)CurrentSample.percent;
        followPath = false;
    }
    private bool LoopPath()
    {
        if (((direction < 0 && percent <= 0f) || (direction > 0 && percent >= 1f)))
        {
            if (isLooped && wrap == SplineFollower.Wrap.PingPong)
            {
                direction = -direction;
            }
            else if (isLooped && wrap == SplineFollower.Wrap.Loop)
            {
                percent = percent - direction;
            }
            else
            {
                enabled = false;
                return true;
            }
            OnPathFinish?.Invoke();
            EvaluatePath();
            return true;
        }
        return false;
    }
    public Vector3 GetPosition(float percent) {
        return spline.Evaluate(percent).position;
    }
    public SplineSample GetClosestSample(Vector3 position)
    {
        var currentSample = spline.samples[0];
        if (spline.sampleCount > 1)
        {
            float dist = (spline.samples[0].position - position).sqrMagnitude;
            for (int i = 1; i < spline.sampleCount; i++)
            {
                float tmp = (spline.samples[i].position - position).sqrMagnitude;
                if (dist > tmp)
                {
                    dist = tmp;
                    currentSample = spline.samples[i];
                }
            }
        }
        return currentSample;
    }

    public void SetLoop(bool v) {
        isLooped = v;
    }
}
