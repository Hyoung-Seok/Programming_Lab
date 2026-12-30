using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : Singleton<T> 
{
    public static T Instance { get; private set; }

    protected virtual bool IsPersistent => true;

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = (T)this;
        
        if(IsPersistent)
            DontDestroyOnLoad(gameObject);
    }
}
