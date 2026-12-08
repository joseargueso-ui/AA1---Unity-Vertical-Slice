using UnityEngine;

//Efectos de sonido de interaccion y sonidos de eventos y alertas.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioClip interact, eventStart, eventResolved, wrongAction, win, lose;
    AudioSource src;

    void Awake()
    {
        Instance = this;
        src = gameObject.AddComponent<AudioSource>();
        src.spatialBlend = 0f;
        SoundSettings.Apply();
    }

    void Start()
    {
        if (EventManager.Instance != null)
        {
            EventManager.Instance.EventStarted += OnEventStarted;
            EventManager.Instance.EventEnded += OnEventEnded;
        }
        EventManager.ActionFeedback += OnFeedback;
    }

    void OnDestroy()
    {
        if (EventManager.Instance != null)
        {
            EventManager.Instance.EventStarted -= OnEventStarted;
            EventManager.Instance.EventEnded -= OnEventEnded;
        }
        EventManager.ActionFeedback -= OnFeedback;
    }

    void OnEventStarted(GameEventData e) { Play(eventStart); }
    void OnEventEnded(GameEventData e, bool resolved) { if (resolved) Play(eventResolved); }
    void OnFeedback(bool ok) { if (!ok) Play(wrongAction); }

    public void Play(AudioClip c) { if (c != null) src.PlayOneShot(c, SoundSettings.Sfx); }
}