using UnityEngine;

namespace TPSShooter {
  public static class SaveLoad {
    private const string WeaponTagKey = "Weapon";
    private const string TouchpadSensitivityKey = "TouchS";
    private const string TouchpadAimingSensitivityKey = "TouchAS";
    private const string IsAutoShootKey = "AutoShot";

    public static string WeaponTag {
      // get { return PlayerPrefs.GetString(WeaponTagKey, ""); }
      get { return SC.sc.localStorage.GetObject<string>(WeaponTagKey, "default", true); }
      // set { PlayerPrefs.SetString(WeaponTagKey, value); }
      set { SC.sc.localStorage.SetObject(WeaponTagKey, value, true); }
    }

    public static float TouchpadSensitivity {
      // get { return PlayerPrefs.GetFloat(TouchpadSensitivityKey, 30); }
      get { return SC.sc.localStorage.GetObject<float>(TouchpadSensitivityKey, 30, true); }
      // set { PlayerPrefs.SetFloat(TouchpadSensitivityKey, value); }
      set { SC.sc.localStorage.SetObject(TouchpadSensitivityKey, value, true); }
    }

    public static float TouchpadAimingSensitivity {
      // get { return PlayerPrefs.GetFloat(TouchpadAimingSensitivityKey, 14); }
      // set { PlayerPrefs.SetFloat(TouchpadAimingSensitivityKey, value); }
      get { return SC.sc.localStorage.GetObject<float>(TouchpadAimingSensitivityKey, 14, true); }
      set { SC.sc.localStorage.SetObject(TouchpadAimingSensitivityKey, value, true); }
    }

    public static bool IsAutoShoot {
      // get { return PlayerPrefs.GetInt(IsAutoShootKey, 0) == 1; }
      // set { PlayerPrefs.SetInt(IsAutoShootKey, (value == true) ? 1 : 0); }
      get { return SC.sc.localStorage.GetObject<int>(IsAutoShootKey, 0, true) == 1; }
      set { SC.sc.localStorage.SetObject(IsAutoShootKey, value ? 1 : 0, true); }
    }
  }
}
