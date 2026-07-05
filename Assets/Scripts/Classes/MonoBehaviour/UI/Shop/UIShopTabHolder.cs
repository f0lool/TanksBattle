using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIShopTabHolder : UIButton
{
    private int id;
    [SerializeField] private VertexGradient active, deactive;
    [SerializeField] private TMP_Text header;
    [SerializeField] private Image background;
    [SerializeField] private Sprite selected, deselected;
    private bool isSelected;
    public event System.Action<int> OnSelect;
    public bool IsSelected {get => isSelected; protected set => isSelected = value; }

    public void Init(int id, bool isSelected) {

        this.id = id;
        header.SetText(SC.sc.language.Get(header.text));

        if (isSelected)
            Select();
    }
    public void Select() {
        IsSelected = true;
        header.colorGradient = active;
        background.sprite = selected;
    }
    public void Deselect() {
        IsSelected = false;
        header.colorGradient = deactive;
        background.sprite = deselected;
    }

    public override void Click() {
        if (!IsSelected) {
            OnSelect?.Invoke(id);
            Select();
        }
    }
}
