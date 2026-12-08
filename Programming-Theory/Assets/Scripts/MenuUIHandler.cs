using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUIHandler : MonoBehaviour
{
    public void StartNew()
    {
        SceneManager.LoadScene("MainScene"); // Build listesinde 1 numaralı sahneye (MainScene) geçer
    }
}
