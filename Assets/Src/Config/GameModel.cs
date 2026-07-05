using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameModel {
    private static GameModel instance;
    public static GameModel Instance {
        get {
            if (instance == null) {
                instance = new GameModel();
            }
            return instance;
        }
    }

    public GameConfig Config;

    // Update is called once per frame
    public static void Clear() {
        if (instance != null) {
            instance.Config = null;
            instance = null;
        }
    }
}
