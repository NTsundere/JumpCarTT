using TMPro;
using UnityEngine;

namespace UI
{
    public class ScoreView : MonoBehaviour, IScoreView
    {
        [SerializeField] private TMP_Text _scoreText;

        private void Start()
        {
            UINotifications.ScoreChanged += SetValue;
        }

        private void OnDestroy()
        {
            UINotifications.ScoreChanged -= SetValue;
        }

        public void Show()
        {
            _scoreText.gameObject.SetActive(true);
        }

        public void Hide()
        {
            _scoreText.gameObject.SetActive(false);
        }

        public void SetValue(int oldValue, int newValue) 
        {
            _scoreText.text = newValue.ToString();
        }
    }
}