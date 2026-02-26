using System;
using UnityEngine;

public class ScoreModel : IDisposable
{
    private int _currentScore;
    private int _bestScore;

    public int CurrentScore => _currentScore;
    public int BestScore => _bestScore;

    public ScoreModel()
    {
        _bestScore = PlayerPrefs.GetInt("BestScore", 0);
        UINotifications.PlatformPassed += AddScore; // переименовал для ясности
        UINotifications.GameEnded += SaveBestScore;
    }

    public void Dispose()
    {
        UINotifications.PlatformPassed -= AddScore;
        UINotifications.GameEnded -= SaveBestScore;
    }

    private void AddScore()
    {
        _currentScore++;
        if (_currentScore > _bestScore)
            _bestScore = _currentScore;

        UINotifications.OnScoreChanged(_currentScore - 1, _currentScore);
    }

    private void SaveBestScore()
    {
        PlayerPrefs.SetInt("BestScore", _bestScore);
        PlayerPrefs.Save();
    }

    public void Reset()
    {
        _currentScore = 0;
        UINotifications.OnScoreChanged(0, 0);
    }
}