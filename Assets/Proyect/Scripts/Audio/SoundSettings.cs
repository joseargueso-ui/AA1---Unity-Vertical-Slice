using UnityEngine;

//Volumenes guardados del jugador (0 a 1).
public static class SoundSettings
{
    const string KMaster = "vol_master", KMusic = "vol_music", KSfx = "vol_sfx";

    public static float Master { get { return PlayerPrefs.GetFloat(KMaster, 1f); } }
    public static float Music { get { return PlayerPrefs.GetFloat(KMusic, 1f); } }
    public static float Sfx { get { return PlayerPrefs.GetFloat(KSfx, 1f); } }

    public static void SetMaster(float v)
    {
        v = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(KMaster, v);
        AudioListener.volume = v;          // afecta a todo el sonido del juego
    }
    public static void SetMusic(float v) { PlayerPrefs.SetFloat(KMusic, Mathf.Clamp01(v)); }
    public static void SetSfx(float v) { PlayerPrefs.SetFloat(KSfx, Mathf.Clamp01(v)); }

    public static void Apply() { AudioListener.volume = Master; }
    public static void Save() { PlayerPrefs.Save(); }
}