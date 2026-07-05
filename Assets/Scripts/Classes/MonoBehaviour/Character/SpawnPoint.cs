using Dreamteck.Splines;
using System.Collections;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private GameObject tank;
    [SerializeField] private float cooldown;

    public void Spawn() {
        StartCoroutine(DelaySpawn());
    }

    private IEnumerator DelaySpawn() {
        yield return new WaitForSeconds(cooldown);
        tank.gameObject.SetActive(true);
        tank.GetComponent<Movement>().enabled = true;
        tank.GetComponent<Orientation>().enabled = true;
        tank.GetComponent<CharacterAI>().enabled = true;
    }
}
