using System.Collections;
using System.Collections.Generic;
using TPSShooter;
using UnityEngine;

public class ControllerShooterPVP : ControllerShooter {
    [SerializeField] private ShooterPVPPathHolder path;

    [SerializeField, Range(0f, 1f)] private float minHealthPercent;
    private CharacterAI[] allyAi;
    private Dictionary<Character,float> health = new Dictionary<Character, float>();
    private float nextFight;
    private int currentCount;
    public override float Progress 
        { 
        get 
        {
            if (player.IsAlive) {
                bool alive = false;
                for (int i = 0; i < characterHolder.Count; i++) {
                    var c = characterHolder[i];
                    if ((c.IsAlive && c.Percent > minHealthPercent) ) {
                        alive = true;
                        break;
                    }

                }
                if(minHealthPercent > 0)
                return (alive && (currentCount == levelMaster.CharacterHolder.AliveCount)) ? 0f : 1f;
                else
                    return alive ? 0f : 1f; ;
            } else
                return -1;
        } 
    }
    public override bool Appear() {
        if (base.Appear()) {
            currentCount = levelMaster.CharacterHolder.AliveCount;
            levelMaster.PlayerDamage.enabled = false;
            player.Invincible = false;
            InAlarm = false;
            path.UpdateCharacters(affectTargets);
            //inAlarm = true;
            for (int i = 0; i < characterHolder.Count; i++) {
                var c = characterHolder[i];
                c.Invincible = false;
                health[c] = c.Health;
                c.healthInject = HealthInject;
                //OnCharacterShoot(affectTargets[i]);

            }
            for (int i = 0; i < allyAi.Length; i++) {
                //OnCharacterAllyShoot(allyAi[i]);
            }
            nextFight = Time.time + 2f;
            return true;
        }
        return false;
    }
    public override bool Hide() {
        if (base.Hide()) {
            for (int i = 0; i < characterHolder.Count; i++) {
                var c = characterHolder[i];
                var a = affectTargets[i];
                a.ClearTarget();
                if (a.Character.IsAlive)
                a.SetEscape();
                c.healthInject = null;
            }
            for (int i = 0; i < allyAi.Length; i++) {
                allyAi[i].ClearTarget();
            }
            return true;
        } else
            return false;
    }
    public override bool KillCameraCheck() {
        return false;
    }
    public override void Init(LevelMaster levelMaster) {
        characterHolder = levelMaster.CharacterHolder;
        affectTargets = new CharacterAI[characterHolder.Count];
        for (int i = 0; i < characterHolder.Count; i++) {
            var ai = characterHolder[i].GetComponent<CharacterAI>();
            ai.OnShoot += OnCharacterShoot;
            affectTargets[i] = ai;
        }
        var al = levelMaster.CharacterHolder.Allys;
        allyAi = new CharacterAI[al.Length];
        for (int i = 0; i < allyAi.Length; i++) {
            var ai =  al[i].GetComponent<CharacterAI>();
            ai.OnShoot += OnCharacterAllyShoot;
            allyAi[i] = ai;
        }
        base.Init(levelMaster);
        
    }
    
    protected override void OnDestroy() {

        base.OnDestroy();

        if (characterHolder != null)
        for (int i = 0; i < characterHolder.Count; i++) {
            var a = characterHolder[i];
            affectTargets[i].OnShoot -= OnCharacterShoot;
            if (a != null) {
                a.healthInject = null;
            }
        }
    }
    protected override bool HandleProcess() {
        if(!InAlarm && Time.time >= nextFight) {
            for (int i = 0; i < affectTargets.Length; i++) {
                OnCharacterShoot(affectTargets[i]);
            }
            for (int i = 0; i < allyAi.Length; i++) {
                OnCharacterAllyShoot(allyAi[i]);
            }
            InAlarm = true;
           
        }
        CheckTarget();
        return base.HandleProcess();
    }
    private void CheckTarget() {
        for (int i = 0; i < characterHolder.Count; i++) {
            var a = affectTargets[i];
            var health = this.health[a.Character];
            var p = a.Character.Percent;
            if (a != null && a.Character.IsAlive && ((p <= minHealthPercent && a.HasTarget) || (minHealthPercent > 0 && currentCount != levelMaster.CharacterHolder.AliveCount && a.HasTarget))) {
                a.SetEscape();
                a.ClearTarget();
                a.Character.Invincible = true;
            }
        }
    }

    private float HealthInject(float health,float maxHealth, float damage) 
        {

        return health - damage;
    }


    private void OnCharacterShoot(CharacterAI a) {

        var r = UnityEngine.Random.Range(0, allyAi.Length + 1);
        var s = r;
        if (r >= allyAi.Length) {
            a.Character.Weapon.DamageScale = 1f;
            a.SetTarget(player);
        } else {
            do {
                if (allyAi[r].Character.IsAlive) {
                    a.Character.Weapon.DamageScale = 1.25f;
                    a.SetTarget(allyAi[r].Character);
                    return;
                } else {
                    r++;
                    if (r >= allyAi.Length)
                        r = 0;
                }
            } while (r != s);
            a.Character.Weapon.DamageScale = 1f;
            a.SetTarget(player);
        }
           
    }
    private void OnCharacterAllyShoot(CharacterAI a) {

        var r = UnityEngine.Random.Range(0, affectTargets.Length);
        var s = r;
       // Debug.Log(name + " " + affectTargets[r] .name+ " "+ (affectTargets[r].Character.IsAlive) + " " + (affectTargets[r].Character.Percent > minHealthPercent));
        do {
            if (affectTargets[r].Character.IsAlive && !affectTargets[r].Character.Invincible) {
                a.SetTarget(affectTargets[r].Character);
                return;
            } else {
                r++;
                if (r >= affectTargets.Length)
                    r = 0;
            }
        } while (r != s);
        a.ClearTarget();
    }
    public override void Pause() {
        base.Pause();
        for (int i = 0; i < allyAi.Length; i++) {
            allyAi[i].Character.LastHit = true;
            allyAi[i].enabled = false;
            allyAi[i].PathFollower.Pause();
        }
    }
    public override void Resume() {
        base.Resume();
        for (int i = 0; i < allyAi.Length; i++) {
            allyAi[i].Character.LastHit = false;
            allyAi[i].enabled = true;
            allyAi[i].PathFollower.Resume();
        }

    }
}
