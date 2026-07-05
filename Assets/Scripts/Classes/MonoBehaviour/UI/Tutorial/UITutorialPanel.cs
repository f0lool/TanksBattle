using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UITutorialPanel : UIPanel
{
    private bool isActive;
    private UIPanelStart startPanel;
    private UIPanelShop shopPanel;
    public override UIState State => UIState.Tutorial;

    protected override void OnLevelLoaded(LevelMaster level)
    {



        startPanel = UIManager.Default[UIState.Start] as UIPanelStart;
        shopPanel = UIManager.Default[UIState.Shop] as UIPanelShop;
        startPanel.OnShow += OnStartShow;
        shopPanel.OnShow += OnShopShow;
        shopPanel.View.OnSelectedChange += OnShopViewChange;
    }
    protected override void OnLevelPreLoad(bool has, LevelMaster level)
    {
        if (has)
        {
            if (isActive)
            {
                if (startPanel != null)
                {
                    startPanel.OnShow -= OnStartShow;
                }
                if (shopPanel != null)
                {
                    shopPanel.OnShow -= OnShopShow;
                    shopPanel.View.OnSelectedChange -= OnShopViewChange;
                }
            }
        }
    }
    private void OnStartShow()
    {

    }
    private void OnShopShow()
    {

    }
    private void OnShopViewChange(ShopDisplayInfo info)
    {

    }
}
