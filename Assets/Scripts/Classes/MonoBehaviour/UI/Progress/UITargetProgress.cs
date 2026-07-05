using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITargetProgress : UIElement
{
    [SerializeField] private LayoutGroup layout;
    [SerializeField] private UITargetHolder elementPrefab;
    [SerializeField] private UIText number;

    private CharacterHolder characterHolder;
    private List<UITargetHolder> elements = new List<UITargetHolder>();
    //public override void Show(bool animate = true)
    //{
    //    base.Show(animate);
    //    for (int i = 0; i < elements.Count; i++)
    //        elements[i].Stop();
    //}

    public void SetTargets(CharacterHolder characterHolder) {
        if (this.characterHolder != null)
            return;

        this.characterHolder = characterHolder;
        if (this.characterHolder.Count > 0)
        {
            this.characterHolder.OnAliveChange += OnTargetAliveChange;


            if (this.characterHolder.Count >= GameData.Default.characterCountToChangeTargetUI)
            {
                number.gameObject.SetActive(true);
                layout.gameObject.SetActive(false);
                number.SetText(this.characterHolder.Count.ToString());
            }
            else
            {
                number.gameObject.SetActive(false);
                layout.gameObject.SetActive(true);

              

                int i = 0;
                for (; i < this.elements.Count && i < characterHolder.Count; i++)
                {
                    this.elements[i].gameObject.SetActive(true);
                    this.elements[i].Restore();
                }
                for (; i < characterHolder.Count; i++)
                {
                    var element = Instantiate(elementPrefab, layout.transform);
                    element.Restore();
                    this.elements.Add(element);
                }

                for (; i < this.elements.Count; i++)
                    this.elements[i].gameObject.SetActive(false);
            }
        }
        else
        {
            Hide(false);
        }
    }
    public void ClearTargets()
    {
        if (characterHolder != null && characterHolder.Count > 0)
            characterHolder.OnAliveChange -= OnTargetAliveChange;
    }

    private void OnTargetAliveChange(int count)
    {
        if (layout.gameObject.activeSelf)
        {
            for (int i = characterHolder.Count - 1; i >= count; i--)
            {
                elements[i].Mark();
            }
        }
        else
        {
            number.SetText(count.ToString());

        }
    }
}