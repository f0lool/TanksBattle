using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCannonView : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private Transform attachPoint;
    [SerializeField] private float FOVFactor = 33.5f;
    private bool hasModel;
    private CannonObject cannon;
    public void SetVisibility(bool visible)
    {
        if(hasModel)
            cannon.SetVisibility(visible);
        enabled = visible;
        if(visible)
        UpdatePosition();
    }

    public void PlayEffect()
    {
        if (hasModel)
            cannon.PlayEffect();
    }
    private void Start()
    {
        AttachCannon(CharacterDataHolder.Default.SpawnCannonSelected());
        CharacterDataHolder.Default.OnSelectChange += OnCharacterDataChange;
        if (hasModel)
            cannon.SetVisibility(false);
        enabled = false;
    }
    private void OnDestroy()
    {
        CharacterDataHolder.Default.OnSelectChange -= OnCharacterDataChange;

    }
    private void OnCharacterDataChange(CharacterDataHolder.CharacterSlot slot)
    {
        AttachCannon(slot.SpawnCannon());
        if (hasModel)
            cannon.SetVisibility(false);
    }
    public void AttachCannon(CannonObject cannon)
    {
        var tmp = this.cannon;
        this.cannon = cannon;
        this.cannon.transform.SetParent(attachPoint);

        this.cannon.transform.localPosition = Vector3.zero;
        this.cannon.transform.localRotation = Quaternion.identity;

        if (tmp != null)
            Destroy(tmp.gameObject);
        hasModel = true;
        UpdatePosition();
    }
    private void UpdatePosition()
    {
        // Vector3 pos = attachPoint.transform.localPosition;
        // pos.z = (1 / cam.fieldOfView) * FOVFactor;
        // attachPoint.transform.localPosition = pos;
    }
    private void LateUpdate()
    {
        UpdatePosition();
    }
}
