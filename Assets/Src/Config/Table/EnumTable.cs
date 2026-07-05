using UnityEngine;
public static class EnumTable {
    //txtName
    public const string Audio = "audio";
    public const string Img = "img";
    public const string Language = "language";
    public const string PaymentTest = "paymentTest";
    public const string Prefab = "prefab";
    public const string Window = "window";
    public const string GoldLevel = "goldLevel";
    public const string BtnSkin = "btnSkin";
    public const string Ins = "ins";
    public const string Item = "item";
    //txtNameEnd
    //window
    public static class window {
        /// <summary>
        /// 提示窗
        /// </summary>
        public const string SCDialogNotify = "SCDialogNotify";

        /// <summary>
        /// 提示窗
        /// </summary>
        public const string SCTip = "SCTip";

        /// <summary>
        /// 网络请求中
        /// </summary>
        public const string SCDialogOnNet = "SCDialogOnNet";

        /// <summary>
        /// 货币商店
        /// </summary>
        public const string SCDialogShop = "SCDialogShop";

        /// <summary>
        /// 游戏主界面
        /// </summary>
        public const string LayerMain = "LayerMain";

        /// <summary>
        /// 游戏设置界面
        /// </summary>
        public const string NotifySettings = "NotifySettings";

        /// <summary>
        /// 游戏页面
        /// </summary>
        public const string LayerGame = "LayerGame";

        /// <summary>
        /// 暂停页面
        /// </summary>
        public const string LayerPause = "LayerPause";

        /// <summary>
        /// 复活页面
        /// </summary>
        public const string LayerRevive = "LayerRevive";

        /// <summary>
        /// 失败页面
        /// </summary>
        public const string LayerSettleLose = "LayerSettleLose";

        /// <summary>
        /// 胜利页面
        /// </summary>
        public const string LayerSettleWin = "LayerSettleWin";

        /// <summary>
        /// 获得实例，使用页面
        /// </summary>
        public const string NotifyAddInsList = "NotifyAddInsList";

    }
    //windowEnd

    //audio
    public static class audio {
        /// <summary>
        /// 飞金币声音
        /// </summary>
        public const string FlyCoinSound = "FlyCoinSound";

        /// <summary>
        /// 增加金币声音
        /// </summary>
        public const string Fx_CoinAdd = "fx_CoinAdd";

        /// <summary>
        /// 飞钻石声音
        /// </summary>
        public const string FlyGemsSound = "FlyGemsSound";

        /// <summary>
        /// 增加钻石声音
        /// </summary>
        public const string Fx_DiamondsAdd = "fx_DiamondsAdd";

        /// <summary>
        /// 默认按钮按下
        /// </summary>
        public const string DefaultBtnClicked = "DefaultBtnClicked";

        /// <summary>
        /// 默认按钮按下
        /// </summary>
        public const string BGM = "BGM";

    }
    //audioEnd

}