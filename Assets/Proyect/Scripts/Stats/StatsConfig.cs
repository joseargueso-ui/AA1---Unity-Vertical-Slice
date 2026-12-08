using UnityEngine;

[CreateAssetMenu(menuName = "Project/Stats Config")]
public class StatsConfig : ScriptableObject
{
    public static readonly string[] Names = { "Hambre", "Sed", "Salud", "Cordura" };

    public float maxValue = 100f;
    public float startValue = 100f;
    public float lowThreshold = 25f;
    public float sanityLowStatMultiplier = 2f;
    public float wrongActionSanityPenalty = 5f;
    public float[] decayPerSecond = { 0.12f, 0.17f, 0f, 0.08f };
}
