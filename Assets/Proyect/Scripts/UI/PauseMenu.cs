using UnityEngine;
using UnityEngine.InputSystem;

// Menu de pausa con la tecla Q 
public class PauseMenu : MonoBehaviour
{
    GameObject panel, settings;
    bool paused;

    void Start()
    {
        var c = UIKit.CreateCanvas("PauseCanvas", 50);
        panel = UIKit.MakePanel(c.transform, "Pause", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.75f)).gameObject;
        UIKit.MakeLabel(panel.transform, "PAUSA", 80, TextAnchor.MiddleCenter, new Vector2(0.2f, 0.68f), new Vector2(0.8f, 0.82f));
        UIKit.MakeLabel(panel.transform, "Pulsa Q para reanudar", 28, TextAnchor.MiddleCenter, new Vector2(0.2f, 0.62f), new Vector2(0.8f, 0.68f));

        UIKit.MakeButton(panel.transform, "Reanudar", new Vector2(0.38f, 0.50f), new Vector2(0.62f, 0.58f), () => Set(false));
        UIKit.MakeButton(panel.transform, "Ajustes de sonido", new Vector2(0.38f, 0.38f), new Vector2(0.62f, 0.46f), () => settings.SetActive(true));
        UIKit.MakeButton(panel.transform, "Salir sin guardar", new Vector2(0.38f, 0.26f), new Vector2(0.62f, 0.34f), SceneLoader.BackToMenu);

        //Se crea la ultima para que quede por encima del menu de pausa
        settings = SettingsPanel.Build(c.transform, () => settings.SetActive(false));
        settings.SetActive(false);
        panel.SetActive(false);
    }

    void Update()
    {
        if (EndScreenUI.Showing) return;
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.qKey.wasPressedThisFrame && !settings.activeSelf) Set(!paused);
    }

    void Set(bool p)
    {
        paused = p;
        panel.SetActive(p);
        PlayerController.InputBlocked = p;     //libera el cursor
        Time.timeScale = p ? 0f : 1f;          //detiene el juego
    }
}