using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIProjectileShopView : UIElement 
{
    private bool inAnim;
    [SerializeField] private UIDrag drag;
    [SerializeField] private float percentDragToSwap = 0.25f;
    [SerializeField] private UIButton buttonPrev, buttonNext;
    [SerializeField] private RawImage[] views;
    private float distance;
    private float offset;
    private int currentView = 0;
    private Tween tween;

    public System.Action<ProjectileDataHolder.ProjectileSlot> OnViewChange;
    public int SelectViewSlotId => ProjectileDataHolder.Default.GetCorrectIndex(currentView);

    private void Awake() {
        buttonPrev.AddListener(Prev);
        buttonNext.AddListener(Next);
        distance = views[0].rectTransform.sizeDelta.x;

        Offset = 0f;

    }

    public override void Show(bool animate = true) {
        base.Show(animate);
        RendererSystem.Default.Activate();
        currentView = ProjectileDataHolder.Default.SelectedSlotIndex;
        if (currentView == 2) {
            buttonNext.gameObject.SetActive(false);
        }
        if (currentView == 0) {
            buttonPrev.gameObject.SetActive(false);
        }
        UpdateView();
    }
    public void SetView(int id) {
        currentView = id;
        UpdateView();
    }
    private void UpdateView() {
        //for (int i = 0; i < RendererSystem.Default.Count; i++) {
        //    var ws = ProjectileDataHolder.Default[currentView + i - 1];
            
        //    //wm.Animator.enabled = false;
        //    //RendererSystem.Default[i].SetModel(wm.transform, ws);
        //    views[i].color = ws.IsSold ? (ws == ProjectileDataHolder.Default.Selected ? Color.white : Color.gray) : Color.black;

        //}
        OnViewChange?.Invoke(ProjectileDataHolder.Default[currentView]);
        ProjectileDataHolder.Default.SelectedSlotIndex = currentView;
    }
    public void UpdateColors() {
        for (int i = 0; i < RendererSystem.Default.Count; i++) {
            var ws = CharacterDataHolder.Default[currentView + i - 1];
            views[i].color = ws.IsSold ? (ws == CharacterDataHolder.Default.Selected ? Color.white : Color.gray) : Color.black;

        }

    }
    public override void Hide(bool animate = true) {
        base.Hide(animate);
        RendererSystem.Default.Deactivate();
    }

    public float Offset {
        get => offset;
        set {


            offset = value;
            //Debug.Log($"{offset} {value}");
            for (int i = 0; i < views.Length; i++) {
                Vector2 pos = views[i].rectTransform.localPosition;
                pos.x = offset + distance * (i - 1);
                views[i].rectTransform.localPosition = pos;
            }
        }
    }


    private void Next() {

        //MoveTo(-distance);
        MoveToRight();
    }
    private void Prev() {
        //MoveTo(distance);
        MoveToLeft();
    }

    private void MoveToLeft() {
        if(currentView == 1 || currentView == 2) {
            buttonNext.gameObject.SetActive(true);
            currentView--;
        } else {
            return;
        }

        if(currentView == 0) {
            buttonPrev.gameObject.SetActive(false);
        }

        UpdateView();
    }

    private void MoveToRight() {
        if (currentView == 0 || currentView == 1) {
            buttonPrev.gameObject.SetActive(true);
            currentView++;
        } else {
            return;
        }

        if (currentView == 2) {
            buttonNext.gameObject.SetActive(false);
        }

        UpdateView();
        
    }

    private void MoveTo(float target) {
        
            //inAnim = true;

            //float percent = Mathf.Abs(offset) / distance;

            //float start = Offset;
            //tween?.Kill();
            
            //tween = DOTween.To(() => percent,
            //    (v) => {
            //        // Debug.Log($"p {percent} s {start} t {target} v {v}");
            //        Offset = Mathf.Lerp(start, target, v);
            //    },
            //    1f, 0 * (1 - percent)).SetEase(Ease.Linear).OnComplete(() => {
            //        SwapTargets((int)Mathf.Sign(target));
            //        inAnim = false;
            //    });

        
    }
    private void SwapTargets(int sign) {
        if (sign < 0) {
            //var tmp = views[0];
            //for (int i = 0; i < views.Length - 1; i++)
            //{
            //    views[i] = views[i + 1];
            //}
            //views[views.Length - 1] = tmp;
            currentView++;
        } else {
            //var tmp = views[views.Length - 1];
            //for (int i = views.Length - 1; i > 0; i--)
            //{
            //    views[i] = views[i - 1];
            //}
            //views[0] = tmp;
            currentView--;
        }
        Offset = 0f;
        UpdateView();
    }
    private void LateUpdate() {
        if (!inAnim) {
            if (drag.Has && group.interactable) {
                Offset = drag.Delta.x;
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
