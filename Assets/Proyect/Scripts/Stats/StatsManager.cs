using UnityEngine;

public class StatsManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static StatsManager Instance { get; private set; }
    public StatsConfig config;

    float[] values = new float[4];

    void Awake()
    {
        Instance = this;
        for (int i = 0; i < 4; i++) values[i] = config.startValue;
    }

    public float Get(StatType t) { return values[(int)t]; }
    public float Normalized(StatType t) { return Mathf.Clamp01(values[(int)t] / config.maxValue); }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying) return;
        float dt = Time.deltaTime;
        bool lowBasics = Get(StatType.Hunger) < config.lowThreshold || Get(StatType.Thirst) < config.lowThreshold;

        for (int i = 0; i < 4; i++)
        {
            var t = (StatType)i;
            float rate = config.decayPerSecond[i];
            if (t == StatType.Sanity && lowBasics) rate *= config.sanityLowStatMultiplier;
            if (EventManager.Instance != null) rate += EventManager.Instance.GetDrain(t);
            Modify(t, -rate * dt);
        }
    }

    //Suma o resta, si una estadistica llega a 0 pierdes la partida.
    public void Modify(StatType t, float delta)
    {
        int i = (int)t;
        values[i] = Mathf.Clamp(values[i] + delta, 0f, config.maxValue);
        if (values[i] <= 0f) GameManager.Instance.Lose(t);
    }

    public void Restore(StatType t, float amount)
    {
        if (GameManager.Instance.IsPlaying) Modify(t, amount);
    }
}
