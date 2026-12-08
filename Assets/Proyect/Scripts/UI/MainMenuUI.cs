using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
    GameObject settings;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SoundSettings.Apply();

        var c = UIKit.CreateCanvas("MenuCanvas");
        UIKit.MakePanel(c.transform, "BG", Vector2.zero, Vector2.one, new Color(0.04f, 0.06f, 0.1f));
        UIKit.MakeLabel(c.transform, "Space Rescue", 90, TextAnchor.MiddleCenter, new Vector2(0.1f, 0.74f), new Vector2(0.9f, 0.92f));
        UIKit.MakeLabel(c.transform, "Sobrevive 10 minutos. Describe lo que ocurre a tu companero: el tiene el manual.", 32, TextAnchor.MiddleCenter, new Vector2(0.1f, 0.64f), new Vector2(0.9f, 0.72f));

        UIKit.MakeButton(c.transform, "Jugar", new Vector2(0.38f, 0.48f), new Vector2(0.62f, 0.56f), SceneLoader.LoadGame);
        UIKit.MakeButton(c.transform, "Ajustes", new Vector2(0.38f, 0.36f), new Vector2(0.62f, 0.44f), () => settings.SetActive(true));
        UIKit.MakeButton(c.transform, "Salir", new Vector2(0.38f, 0.24f), new Vector2(0.62f, 0.32f), Application.Quit);

        // Se crea la ultima para que quede por encima del menu
        settings = SettingsPanel.Build(c.transform, () => settings.SetActive(false));
        settings.SetActive(false);
    }
}