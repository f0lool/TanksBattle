using Dreamteck.Splines;
using UnityEngine;


public class ControllerFollowPVP : ControllerFollow {
    [SerializeField] private SplineComputer[] allyPaths;
    private CharacterAI[] allyAi;
    public override void Init(LevelMaster levelMaster) {
        base.Init(levelMaster);
        var al = levelMaster.CharacterHolder.Allys;
        allyAi = new CharacterAI[al.Length];
        for (int i = 0; i < allyAi.Length; i++) {
            allyAi[i] = al[i].GetComponent < CharacterAI>();
        }
       
    }
    protected override bool HandleAppear() {
        if (base.HandleAppear()) {
            var allys = levelMaster.CharacterHolder.Allys;
            for (int i = 0; i < allyAi.Length && i < allyPaths.Length; i++) {
                var a = allyAi[i];
                var p = allyPaths[i];

                if (a.Character.IsAlive) {
                    a.PathFollower.ChangeSpline(p);
                    a.PathFollower.UpdateScaleSpeed(scaleSpeed*4f);
                   // a.PathFollower.UpdateScaleAngular(scaleSpeed * 4f);
                }
            }
            return true;
        }
        return false;
    }
    public override void Pause() {
        base.Pause();
        for (int i = 0; i < allyAi.Length; i++) {
            allyAi[i].enabled = false;
            allyAi[i].PathFollower.Pause();
        }
    }
    public override void Resume() {
        base.Resume();
        for (int i = 0; i < allyAi.Length; i++) {
            allyAi[i].enabled = true;
            allyAi[i].PathFollower.Resume();
        }
    }
    public override float Progress 
        { 
        get 
        {
            if (levelMaster.CharacterHolder.AliveCount <= 0)
                return 1;
            return base.Progress; 
        } 
    }
    protected override bool HandleProcess() {

        
        return base.HandleProcess();
    }
}
