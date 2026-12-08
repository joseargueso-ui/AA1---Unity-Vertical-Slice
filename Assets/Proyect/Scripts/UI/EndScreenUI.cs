using UnityEngine;

public class EndScreenUI : MonoBehaviour
{
    public static bool Showing;
    GameObject panel;
    UnityEngine.UI.Text title, detail;

    void Start()
    {
        Showing = false;
        var c = UIKit.CreateCanvas("EndCanvas", 100);
        panel = UIKit.MakePanel(c.transform, "End", Vector2.zero, Vector2.one, new Color(0, 0, 0, 0.85f)).gameObject;
        title = UIKit.MakeLabel(panel.transform, "", 100, TextAnchor.MiddleCenter, new Vector2(0.1f, 0.62f), new Vector2(0.9f, 0.82f));
        detail = UIKit.MakeLabel(panel.transform, "", 40, TextAnchor.MiddleCenter, new Vector2(0.1f, 0.50f), new Vector2(0.9f, 0.60f));
        UIKit.MakeButton(panel.transform, "Reintentar", new Vector2(0.38f, 0.38f), new Vector2(0.62f, 0.46f), SceneLoader.LoadGame);
        UIKit.MakeButton(panel.transform, "Menu principal", new Vector2(0.38f, 0.26f), new Vector2(0.62f, 0.34f), SceneLoader.BackToMenu);
        panel.SetActive(false);
    }

    void Update()
    {
        var gm = GameManager.Instance;
        if (Showing || gm == null) return;
        if (gm.State != GameState.Won && gm.State != GameState.Lost) return;

        Showing = true;
        PlayerController.InputBlocked = true;
        panel.SetActive(true);
        var audio = AudioManager.Instance;
        if (gm.State == GameState.Won)
        {
            title.text = "Victoria";
            detail.text = "Has sobrevivido hasta el rescate.";
            if (audio) audio.Play(audio.win);
        }
        else
        {
            title.text = "Derrota";
            detail.text = (gm.LostBy >= 0 ? StatsConfig.Names[gm.LostBy] : "Una estadistica") + " ha llegado a 0.";
            if (audio) audio.Play(audio.lose);
        }
    }
}