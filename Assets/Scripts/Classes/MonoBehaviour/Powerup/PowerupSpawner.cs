using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerupSpawner : MonoBehaviour
{
    [SerializeField] private PowerupType[] types;

    private void Start() {
       var p = PowerupDataHolder.Default.Get(types[Random.Range(0, types.Length)]);
      var obj = Instantiate(p.prefab,transform);
        obj.transform.localScale = transform.localScale;
    }
#if UNITY_EDITOR
    private void OnDrawGizmos() {
        if (!Application.isPlaying) {
            Gizmos.color = Color.yellow;
            Gizmos.DrawCube(transform.position, Vector3.one);
        }
    }
#endif
}
