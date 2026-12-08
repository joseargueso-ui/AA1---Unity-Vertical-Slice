using System;
using UnityEngine;

public static class SettingsPanel
{
    public static GameObject Build(Transform parent, Action onBack)
    {
        var panel = UIKit.MakePanel(parent, "Settings", Vector2.zero, Vector2.one, new Color(0.04f, 0.06f, 0.1f, 1f)).gameObject;
        UIKit.MakeLabel(panel.transform, "Ajustes", 80, TextAnchor.MiddleCenter, new Vector2(0.2f, 0.78f), new Vector2(0.8f, 0.92f));

        AddRow(panel.transform, "Volumen general", 0.64f, SoundSettings.Master, SoundSettings.SetMaster);
        AddRow(panel.transform, "Musica", 0.52f, SoundSettings.Music, SoundSettings.SetMusic);
        AddRow(panel.transform, "Efectos de sonido", 0.40f, SoundSettings.Sfx, SoundSettings.SetSfx);

        UIKit.MakeButton(panel.transform, "Volver", new Vector2(0.38f, 0.18f), new Vector2(0.62f, 0.26f), () =>
        {
            SoundSettings.Save();
            onBack();
        });
        return panel;
    }

    static void AddRow(Transform parent, string label, float top, float value, Action<float> setter)
    {
        float bot = top - 0.08f;
        UIKit.MakeLabel(parent, label, 34, TextAnchor.MiddleLeft, new Vector2(0.15f, bot), new Vector2(0.38f, top));
        var pct = UIKit.MakeLabel(parent, Mathf.RoundToInt(value * 100f) + "%", 34, TextAnchor.MiddleRight, new Vector2(0.78f, bot), new Vector2(0.86f, top));
        UIKit.MakeSlider(parent, new Vector2(0.40f, bot), new Vector2(0.76f, top), value, v =>
        {
            setter(v);
            pct.text = Mathf.RoundToInt(v * 100f) + "%";
        });
    }
}