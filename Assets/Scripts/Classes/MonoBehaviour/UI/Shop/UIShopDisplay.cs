using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct ShopDisplayStatInfo {
    public string name;
    public float current;
    public float next;
}
[System.Serializable]
public struct ShopDisplayInfo {
    public int id;
    public Sprite icon;
    public bool isSold, isSelected;
    public GameObject prefab;
    public CameraRenderer.ViewData view;
    public long cost,upgCost;
    public string name,desc;
    public int level;
    public List<ShopDisplayStatInfo> stats;
    public int count;
    public bool isMaxLevel;
    internal float uiScale;
}

public class UIShopDisplay : MonoBehaviour {

    private bool inAnim;

    [SerializeField] private UIDrag drag;
    [SerializeField] private float percentDragToSwap = 0.25f;
    [SerializeField] private UIButton buttonPrev, buttonNext;
    [SerializeField] private UIShopDisplayHolder[] holders;

    public event System.Action OnMove;

    private int selected;
    private List<ShopDisplayInfo> infos;
    private float distance;
    private float offset;
    private Tween tween;

    public event System.Action<ShopDisplayInfo> OnSelectedChange;
    public float Offset {
        get => offset;
        set {
            offset = value;
            for (int i = 0; i < holders.Length; i++) {
                Vector2 pos = holders[i].transform.localPosition;
                pos.x = offset + distance * (i - 1);
                holders[i].transform.localPosition = pos;
            }
        }
    }

    public int Selected { get => selected; protected set => selected = value; }

    public void Init() {
        buttonPrev.AddListener(Prev);
        buttonNext.AddListener(Next);
        distance = (holders[0].transform as RectTransform).rect.width;
        Offset = 0f;
        //Debug.LogWarning(Offset + " " + distance);

    }


    public void SetView(int id) {
        Selected = id;
        UpdateView();
    }

    public void ReplaceData(List<ShopDisplayInfo> infos, bool clearSelection) {

        if (clearSelection)
            Selected = 0;

        UpdateData(infos);

    }
    public void UpdateData(List<ShopDisplayInfo> infos) {


        this.infos = infos;
        UpdateView();
        Offset = 0f;

    }


    private void UpdateView() {

        for (int i = 0; i < holders.Length; i++) {
            var h = holders[i];
            var inf = infos[(int)Mathf.Repeat(Selected + i - 1, infos.Count)];
            h.Set(i, inf);
        }
        if(infos.Count <= 1) {
            buttonNext.gameObject.SetActive(false);
            buttonPrev.gameObject.SetActive(false);
        }else {
            buttonNext.gameObject.SetActive(true);
            buttonPrev.gameObject.SetActive(true);
        }
    }

    private void Next() {

        MoveTo(-distance);
    }
    private void Prev() {
        MoveTo(distance);
    }
    private void MoveTo(float target) {
        OnMove?.Invoke();
        if (!inAnim) {
            inAnim = true;
            float percent = Mathf.Abs(offset) / distance;
            float start = Offset;
            tween?.Kill();
            tween = DOTween.To(() => percent,
                (v) => {
                    Offset = Mathf.Lerp(start, target, v);
                },
                1f, 0.5f * (1 - percent)).SetEase(Ease.Linear).OnComplete(() => {
                    SwapTargets((int)Mathf.Sign(target));
                    inAnim = false;
                });

        }
    }
    private void SwapTargets(int sign) {
        if (sign < 0) {
            Selected++;
        } else {
            Selected--;
        }
        if (Selected < 0)
            Selected = infos.Count - 1;
        if(Selected >= infos.Count)
            Selected = 0;
        OnSelectedChange?.Invoke(infos[Selected]);
        Offset = 0f;
        UpdateView();
    }
    private void LateUpdate() {
        if (!inAnim) {
            if (drag.Has && infos.Count > 1) {
                OnMove?.Invoke();

                Offset = drag.Delta.x;
               // Debug.LogWarning(Offset + " " + distance);

                float percent = Mathf.Abs(offset) / distance;
                if (percent > percentDragToSwap) {
                    drag.Has = false;
                    if ((int)Mathf.Sign(Offset) > 0)
                        Prev();
                    else
                        Next();
                }
            } else {
                Offset = Mathf.MoveTowards(Offset, 0f, distance * Time.deltaTime);
            }
        }
    }
}
