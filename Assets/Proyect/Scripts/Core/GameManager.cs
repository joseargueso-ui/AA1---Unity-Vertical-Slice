using UnityEngine;

public enum GameState { Countdown, Playing, Won, Lost }

//Los estados de la partida cuenta atras, victoria (sobrevivir) y derrota (una estadistica a 0).
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public float matchDuration = 600f;   //10 minutos dura la partida
    public float startDelay = 4f;

    public GameState State { get; private set; }
    public float TimeLeft { get; private set; }
    public int LostBy { get; private set; }

    float countdown;

    public bool IsPlaying { get { return State == GameState.Playing; } }

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        State = GameState.Countdown;
        TimeLeft = matchDuration;
        countdown = startDelay;
        LostBy = -1;
    }

    void Update()
    {
        if (State == GameState.Countdown)
        {
            countdown -= Time.deltaTime;
            if (countdown <= 0f) State = GameState.Playing;
        }
        else if (State == GameState.Playing)
        {
            TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
            if (TimeLeft <= 0f) State = GameState.Won;
        }
    }

    public void Lose(StatType cause)
    {
        if (State != GameState.Playing) 
        { 
            return; 
        }
        LostBy = (int)cause;
        State = GameState.Lost;
    }
}
