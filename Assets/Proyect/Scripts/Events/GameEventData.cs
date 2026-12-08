using System;
using UnityEngine;

[Serializable]
public struct StatEffect
{
    public StatType stat;
    public float drainPerSecond;
}

[CreateAssetMenu(menuName = "Project/Game Event")]
public class GameEventData : ScriptableObject
{
    public string id;
    public string displayName;
    [TextArea] public string symptom;
    public string solutionActionId;
    public StatEffect[] effects;
    public float timeLimit = 60f;
    public float timeoutPenalty = 10f;
    public float weight = 1f;
}