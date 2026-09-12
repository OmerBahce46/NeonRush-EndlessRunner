using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene(1);
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan çıkıldı.");

        // Unity Editörü içindeyken Play modunu durdurur
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        // Bağımsız .exe oyununda pencereyi kapatır
        Application.Quit();
        #endif
    }
}