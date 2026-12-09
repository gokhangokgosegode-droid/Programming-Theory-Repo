using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuUIHandler : MonoBehaviour
{
    public void StartNew()
    {
        SceneManager.LoadScene("MainScene"); // Build listesinde 1 numaralı sahneye (MainScene) geçer
    }

    public void BackToMenu() 
    {
        SceneManager.LoadScene("TitleScene"); // Build listesinde 0 numaralı sahneye (TitleScene) geçer
    }
}
