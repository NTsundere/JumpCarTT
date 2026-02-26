using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

namespace UI
{
    public class EndWindowPresenter : IInitializable, IDisposable
    {
        private readonly ScoreModel _scoreModel;
        private readonly IEndWindowView _endWindowView;
        private readonly ISceneLoader _sceneLoader;

        public EndWindowPresenter(ScoreModel scoreModel, IEndWindowView endWindowView, ISceneLoader sceneLoader)
        {
            _scoreModel = scoreModel;
            _endWindowView = endWindowView;
            _sceneLoader = sceneLoader;
        }

        public void Initialize()
        {
            UINotifications.GameEnded += ShowEndWindow;
            UINotifications.RestartButtonPressed += RestartLevel;
            
            _endWindowView.Hide();
        }

        public void Dispose()
        {
            UINotifications.GameEnded -= ShowEndWindow;
            UINotifications.RestartButtonPressed -= RestartLevel;
        }

        private void ShowEndWindow()
        {
            _endWindowView.Show().Forget();
        }

        private void RestartLevel()
        {
            _scoreModel.Reset();
            SceneManager.LoadScene(Scenes.Main);
        }
    }
}