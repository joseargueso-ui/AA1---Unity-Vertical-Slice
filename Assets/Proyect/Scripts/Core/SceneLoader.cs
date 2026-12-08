using UnityEngine;
using UnityEngine.SceneManagement;

/// Alternar entre menu principal y juego.
public static class SceneLoader
{
    public const string MenuScene = "MainMenu";
    public const string GameScene = "Game";

    public static void LoadGame() { Prepare(); SceneManager.LoadScene(GameScene); }
    public static void BackToMenu() { Prepare(); SceneManager.LoadScene(MenuScene); }

    static void Prepare()
    {
        Time.timeScale = 1f;
        PlayerController.InputBlocked = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}