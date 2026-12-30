using UnityEngine;

public class SceneStarter : MonoBehaviour
{
    private void Start()
    {
        SceneLoader.Instance.StartSceneLoad("Prototype");
    }
}
