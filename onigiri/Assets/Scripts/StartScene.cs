
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartSceneManager : MonoBehaviour
{
    // Switch to the cooking scene.
    public void StartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
