using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class PlayerDamage : MonoBehaviour
{
    private bool isActive;
    private Character player;
    private float nextTimeToDamage = 0f;
    private float percent;
    private float timeScale = 1f;
    private bool inPause;
    private float pauseDelta;

    public bool IsActive => isActive;
    public float Percent => percent;
    public float TimeScale { get => timeScale; set => timeScale = Mathf.Max(0f, value); }
    public void SetCharacter(Character character)
    {
		if(player != null)
			 player.OnHurt -= OnHurt;
        player = character;
        player.Invincible = true;
        player.OnHurt += OnHurt;
    }
    private void OnDestroy()
    {
		if(player != null)
			player.OnHurt -= OnHurt;
    }
    private void OnHurt(DamageStruct damage)
    {
        if (isActive)
        {
			player.Invincible = true;
            Execute();
            
        }
    }
    public void Execute()
    {
        //if (!isActive)
        {
            nextTimeToDamage = Time.time + GameData.Default.baseTimeToDamagePlayer* timeScale;
            percent = 0f;
            enabled = isActive = true;
        }   
    }
    public void Stop()
    {
        if (isActive)
        {
            enabled = isActive = false;
            player.Invincible = true;
        }
    }
    private bool Check()
    {
        float d = nextTimeToDamage - Time.time;
        percent = 1f - (d / (GameData.Default.baseTimeToDamagePlayer * timeScale));
        return percent >= 1f;
    }
    public void Pause() {
        inPause = true;
        pauseDelta = nextTimeToDamage - Time.time;
    }
    public void Resume() {
        inPause = false;
    }
    private void LateUpdate()
    {
        if (isActive && player.IsAlive)
        {
            if (inPause) {
                nextTimeToDamage = Time.time + pauseDelta;
                return;
            }

            if (Check())
            {
                player.Invincible = false;
                //player.Hurt(new DamageStruct(GameData.Default.baseDamageToPlayer));
                //isActive = false;
                //Execute();
            }else
				  player.Invincible = true;
        }
        else
            enabled = isActive = false;
    }
}
