using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

//Mini-libreria para construir la UI por codigo (no hay que cablear nada a mano).
//Sustituye por tus propios prefabs de Prefabs/UI cuando tengas el arte final.
public static class UIKit
{
    static Font font;
    public static Font DefaultFont
    {
        get { if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); return font; }
    }

    public static Canvas CreateCanvas(string name, int order = 0)
    {
        var go = new GameObject(name);
        var c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = order;
        var s = go.AddComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920, 1080);
        go.AddComponent<GraphicRaycaster>();
        EnsureEventSystem();
        return c;
    }

    static void EnsureEventSystem()
    {
        if (EventSystem.current != null)
        {
            return;
        }
        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<InputSystemUIInputModule>();
    }

    public static RectTransform MakePanel(Transform parent, string name, Vector2 aMin, Vector2 aMax, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        go.GetComponent<Image>().color = color;
        return rt;
    }

    public static Image MakeIcon(Transform parent, Sprite sprite, Vector2 aMin, Vector2 aMax, Color fallback)
    {
        var rt = MakePanel(parent, "Icon", aMin, aMax, sprite != null ? Color.white : fallback);
        var img = rt.GetComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        return img;
    }

    public static Text MakeLabel(Transform parent, string text, int size, TextAnchor anchor, Vector2 aMin, Vector2 aMax)
    {
        var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        var t = go.GetComponent<Text>();
        t.font = DefaultFont; t.text = text; t.fontSize = size; t.alignment = anchor;
        t.color = Color.white; t.raycastTarget = false;
        return t;
    }

    public static Button MakeButton(Transform parent, string text, Vector2 aMin, Vector2 aMax, UnityAction onClick)
    {
        var rt = MakePanel(parent, "Btn " + text, aMin, aMax, new Color(0.15f, 0.35f, 0.5f, 1f));
        var b = rt.gameObject.AddComponent<Button>();
        b.targetGraphic = rt.GetComponent<Image>();
        b.onClick.AddListener(onClick);
        MakeLabel(rt, text, 28, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one);
        return b;
    }

    public static InputField MakeInput(Transform parent, string placeholder, Vector2 aMin, Vector2 aMax)
    {
        var bg = MakePanel(parent, "Input", aMin, aMax, new Color(1f, 1f, 1f, 0.92f));
        var text = MakeLabel(bg, "", 28, TextAnchor.MiddleLeft, new Vector2(0.03f, 0f), new Vector2(0.97f, 1f));
        text.color = Color.black;
        var ph = MakeLabel(bg, placeholder, 28, TextAnchor.MiddleLeft, new Vector2(0.03f, 0f), new Vector2(0.97f, 1f));
        ph.color = Color.gray;
        var f = bg.gameObject.AddComponent<InputField>();
        f.textComponent = text;
        f.placeholder = ph;
        return f;
    }
    public static Slider MakeSlider(Transform parent, Vector2 aMin, Vector2 aMax, float value, UnityAction<float> onChange)
    {
        var clear = new Color(0, 0, 0, 0);
        var root = MakePanel(parent, "Slider", aMin, aMax, clear);

        MakePanel(root, "Background", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), new Color(0.2f, 0.2f, 0.25f, 1f)).GetComponent<Image>().raycastTarget = false;

        var fillArea = MakePanel(root, "Fill Area", new Vector2(0f, 0.35f), new Vector2(1f, 0.65f), clear);
        fillArea.GetComponent<Image>().raycastTarget = false;
        var fill = MakePanel(fillArea, "Fill", Vector2.zero, Vector2.one, new Color(0.3f, 0.65f, 0.9f, 1f));
        fill.GetComponent<Image>().raycastTarget = false;

        var handleArea = MakePanel(root, "Handle Slide Area", Vector2.zero, Vector2.one, clear);
        handleArea.GetComponent<Image>().raycastTarget = false;
        var handle = MakePanel(handleArea, "Handle", Vector2.zero, Vector2.one, Color.white);
        handle.sizeDelta = new Vector2(30f, 0f);

        var s = root.gameObject.AddComponent<Slider>();
        s.fillRect = fill;
        s.handleRect = handle;
        s.targetGraphic = handle.GetComponent<Image>();
        s.direction = Slider.Direction.LeftToRight;
        s.minValue = 0f; s.maxValue = 1f;
        s.value = value;
        s.onValueChanged.AddListener(onChange);
        return s;
    }
}