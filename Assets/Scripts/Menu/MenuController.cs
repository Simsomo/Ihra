using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Otvorenie Hracej scény
    public void LoadSampleScene()
    {
        SceneManager.LoadScene("SampleScene");
    }

    // Zatvorenie Hry
    public void QuitGame()
    {
        Application.Quit();
    }
}
