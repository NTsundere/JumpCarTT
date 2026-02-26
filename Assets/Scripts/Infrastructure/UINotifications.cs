using System;
using UnityEngine;

public static class UINotifications
{
    public static event Action GameStarted;
    public static event Action PlatformPassed;
    public static event Action RestartButtonPressed;
    public static event Action GameEnded;
    public static event Action<int,int> ScoreChanged;

    public static void OnGameStarted()
    {
        GameStarted?.Invoke();
    }
    public static void OnGameEnded()
    {
        GameEnded?.Invoke();
    }

    public static void OnPlatformPassed()
    {
        PlatformPassed?.Invoke();
    }

    public static void OnRestartButtonPressed()
    {
        RestartButtonPressed?.Invoke();
    }


    public static void OnScoreChanged(int oldScore, int newScore)
    {
        ScoreChanged?.Invoke(oldScore, newScore);
    }
}
