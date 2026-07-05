using Dreamteck.Splines;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArenaPoint : MonoBehaviour
{
    [SerializeField] private CharacterHolder characterHolder;
    [SerializeField] private SplineComputer spline;

    public int AliveCount => characterHolder.AliveCount;
    public float AlivePercent => characterHolder.Percent;
    public SplineComputer Spline => spline;

}
