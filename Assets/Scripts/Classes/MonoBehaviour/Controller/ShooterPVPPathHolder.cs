using Dreamteck.Splines;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShooterPVPPathHolder : MonoBehaviour
{
    [System.Serializable]
    public struct PathSet {
        public SplineComputer idle,angry,escape;
    }
    public PathSet[] sets;

    public void UpdateCharacters(CharacterAI[] targets) {
        for (int i = 0; i < targets.Length && i < sets.Length; i++) {
            var s = sets[i];
            var ai = targets[i];
            ai.SetForceIdleEnd();
            ai.ReplacePath(s.idle, s.angry, s.escape);
            
        }
    }
}
