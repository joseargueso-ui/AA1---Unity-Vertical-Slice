using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GameHUD : MonoBehaviour
{
    [Tooltip("Orden: Hambre, Sed, Salud, Cordura (Art/Sprites/Icons)")]
    public Sprite[] icons = new Sprite[4];

    static readonly Color[] Colors =
    {
        new Color(1f, 0.6f, 0.2f), new Color(0.3f, 0.7f, 1f), new Color(0.9f, 0.25f, 0.25f), new Color(0.7f, 0.45f, 1f)
    };

    RectTransform[] fills = new RectTransform[4];
    Image[] fillImgs = new Image[4];
    Text timer, prompt, center, eventsText;
    readonly List<GameEventData> active = new List<GameEventData>();

    void Start()
    {
        var c = UIKit.CreateCanvas("HUDCanvas", 10);
        for (int i = 0; i < 4; i++)
        {
            float top = 0.97f - 0.07f * i;
            float bot = top - 0.055f;
            UIKit.MakeIcon(c.transform, icons[i], new Vector2(0.015f, bot), new Vector2(0.04f, top), Colors[i]);
            UIKit.MakeLabel(c.transform, StatsConfig.Names[i], 26, TextAnchor.MiddleLeft, new Vector2(0.045f, bot), new Vector2(0.11f, top));
            var bg = UIKit.MakePanel(c.transform, "Bar" + i, new Vector2(0.11f, bot + 0.012f), new Vector2(0.30f, top - 0.012f), new Color(0, 0, 0, 0.6f));
            fills[i] = UIKit.MakePanel(bg, "Fill", Vector2.zero, Vector2.one, Colors[i]);
            fillImgs[i] = fills[i].GetComponent<Image>();
        }

        timer = UIKit.MakeLabel(c.transform, "", 48, TextAnchor.MiddleCenter, new Vector2(0.4f, 0.93f), new Vector2(0.6f, 0.99f));
        eventsText = UIKit.MakeLabel(c.transform, "", 30, TextAnchor.UpperLeft, new Vector2(0.66f, 0.55f), new Vector2(0.99f, 0.97f));
        prompt = UIKit.MakeLabel(c.transform, "", 36, TextAnchor.MiddleCenter, new Vector2(0.3f, 0.12f), new Vector2(0.7f, 0.18f));
        center = UIKit.MakeLabel(c.transform, "", 60, TextAnchor.MiddleCenter, new Vector2(0.2f, 0.62f), new Vector2(0.8f, 0.72f));
        UIKit.MakePanel(c.transform, "Crosshair", new Vector2(0.4985f, 0.4955f), new Vector2(0.5015f, 0.5045f), new Color(1, 1, 1, 0.8f));

        EventManager.Instance.EventStarted += OnStarted;
        EventManager.Instance.EventEnded += OnEnded;
        PlayerInteraction.PromptChanged += OnPrompt;
        Refresh();
    }

    void OnDestroy()
    {
        if (EventManager.Instance != null)
        {
            EventManager.Instance.EventStarted -= OnStarted;
            EventManager.Instance.EventEnded -= OnEnded;
        }
        PlayerInteraction.PromptChanged -= OnPrompt;
    }

    void OnStarted(GameEventData e) { active.Add(e); Refresh(); }
    void OnEnded(GameEventData e, bool resolved) { active.Remove(e); Refresh(); }
    void OnPrompt(string p) { if (prompt) prompt.text = p; }

    void Refresh()
    {
        if (active.Count == 0) 
        { 
            eventsText.text = ""; return; 
        }
        var sb = new System.Text.StringBuilder("<b>ANOMALIAS</b>\n");
        foreach (var e in active) sb.Append("! ").Append(e.symptom).Append("\n\n");
        eventsText.text = sb.ToString();
    }

    void Update()
    {
        var sm = StatsManager.Instance;
        var gm = GameManager.Instance;
        if (sm == null || gm == null)
        {
            return;
        }

        for (int i = 0; i < 4; i++)
        {
            float v = sm.Normalized((StatType)i);
            fills[i].anchorMax = new Vector2(v, 1f);
            fillImgs[i].color = v < 0.25f ? Color.Lerp(Color.red, Colors[i], Mathf.PingPong(Time.time * 2f, 1f) * 0.5f) : Colors[i];
        }

        int t = Mathf.CeilToInt(gm.TimeLeft);
        timer.text = (t / 60).ToString("00") + ":" + (t % 60).ToString("00");
        center.text = gm.State == GameState.Countdown ? "Preparando la nave" : "";
    }
}