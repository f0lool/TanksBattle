using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : Singleton<T>
{
    private static T instance;
    protected bool isOrigin;
    public static T Default { get => instance; }
    public static bool HasDefault { get; private set; }
    private void Awake()
    {
        OnAwake();
    }
    protected virtual void OnAwake()
    {
        Initialization();
    }
    private void Initialization()
    {
        // if (!HasDefault)
        // {
            instance = (T)this;
            HasDefault = true;
            isOrigin = true;
        //}
        // else
        // {
        //     DestroyImmediate(this);
        // }
    }

}
