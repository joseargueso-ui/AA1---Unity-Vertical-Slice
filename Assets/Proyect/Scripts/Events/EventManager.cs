using System;
using System.Collections.Generic;
using UnityEngine;

// Lanza eventos aleatorios, aplica su efecto sobre las estadisticas y los resuelve.
public class EventManager : MonoBehaviour
{
    public static EventManager Instance { get; private set; }

    public GameEventData[] pool;
    public Vector2 spawnInterval = new Vector2(25f, 40f);
    public int maxActive = 2;
    public float firstEventDelay = 15f;

    public event Action<GameEventData> EventStarted;
    public event Action<GameEventData, bool> EventEnded;   //resuelto por el jugador
    public static event Action<bool> ActionFeedback;       //accion correcta

    readonly Dictionary<GameEventData, float> active = new Dictionary<GameEventData, float>();
    float nextSpawn;

    void Awake() { Instance = this; nextSpawn = firstEventDelay; }

    public float GetDrain(StatType t)
    {
        float sum = 0f;
        foreach (var kv in active)
            foreach (var e in kv.Key.effects)
                if (e.stat == t)
                {
                    sum += e.drainPerSecond;
                }
        return sum;
    }

    void Update()
    {
        if (!GameManager.Instance.IsPlaying || pool == null || pool.Length == 0)
        {
            return;
        }
        float dt = Time.deltaTime;

        foreach (var ev in new List<GameEventData>(active.Keys))
        {
            active[ev] -= dt;
            if (active[ev] <= 0f)
            {
                Expire(ev);
            }
        }

        nextSpawn -= dt;
        if (nextSpawn <= 0f)
        {
            nextSpawn = UnityEngine.Random.Range(spawnInterval.x, spawnInterval.y);
            if (active.Count < maxActive)
            {
                SpawnRandom();
            }
        }
    }

    void SpawnRandom()
    {
        var candidates = new List<GameEventData>();
        float total = 0f;
        foreach (var e in pool)
        {
            if (!active.ContainsKey(e)) 
            { 
                candidates.Add(e); total += e.weight; 
            }
        }
        if (candidates.Count == 0)
        {
            return;
        }

        float r = UnityEngine.Random.value * total;
        foreach (var e in candidates)
        {
            r -= e.weight;
            if (r <= 0f) 
            { 
                Begin(e); return; 
            }
        }
        Begin(candidates[candidates.Count - 1]);
    }

    void Begin(GameEventData e)
    {
        active[e] = e.timeLimit;
        if (EventStarted != null)
        {
            EventStarted(e);
        }
    }

    void Expire(GameEventData e)
    {
        foreach (var fx in e.effects)
        {
            StatsManager.Instance.Modify(fx.stat, -e.timeoutPenalty);
        }
        active.Remove(e);
        if (EventEnded != null) 
        { 
            EventEnded(e, false); 
        }
    }

    //El jugador pulsa un boton de panel, si coincide con un evento activo, se resuelve.
    public void PerformAction(string actionId)
    {
        if (!GameManager.Instance.IsPlaying) 
        { 
            return; 
        }
        foreach (var ev in new List<GameEventData>(active.Keys))
        {
            if (ev.solutionActionId == actionId)
            {
                active.Remove(ev);
                if (EventEnded != null) EventEnded(ev, true);
                if (ActionFeedback != null) ActionFeedback(true);
                return;
            }
        }
        StatsManager.Instance.Modify(StatType.Sanity, -StatsManager.Instance.config.wrongActionSanityPenalty);
        if (ActionFeedback != null)
        {
            ActionFeedback(false);
        }

    }
}
