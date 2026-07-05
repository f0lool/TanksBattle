using UnityEngine;
using UnityEngine.TextCore.Text;

public class HelicopterAnimation : MonoBehaviour
{
    [SerializeField] private Character character;
    [SerializeField] private Animator animator;

    private void Awake() {
        if (character != null) {
            character.OnHurt += OnHurt;
        } else {
            enabled = false;
        }
    }
    private void OnDestroy() {
        if (character != null) {
            character.OnHurt -= OnHurt;
        }
    }

    private void OnHurt(DamageStruct damage) {
        if (character.IsAlive) {
            animator.SetTrigger("Hurt");
            
        }
    }
}
