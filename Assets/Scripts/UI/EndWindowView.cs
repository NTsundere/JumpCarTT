using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UI
{
    public class EndWindowView : MonoBehaviour, IEndWindowView
    {
        [SerializeField] private TMP_Text _scoreText;
        [SerializeField] private TMP_Text _bestScoreText;
        [SerializeField] private Button _restartButton;

        private ScoreModel _scoreModel;

        private bool _alreadyShowed = false; 

        [Inject]
        private void Construct(ScoreModel scoreModel)
        {
            _scoreModel = scoreModel;
        }

        private void Start()
        {
            _alreadyShowed = false;
            
            _restartButton.onClick.AddListener(OnRestartClick);
        }

        private void OnDestroy()
        {
            _alreadyShowed = false;
            
            _restartButton.onClick.RemoveAllListeners();
        }

        private void OnRestartClick()
        {
            UINotifications.OnRestartButtonPressed();
        }

        public async UniTaskVoid Show()
        {
            if (_alreadyShowed == false)
            {
                gameObject.SetActive(true);
                _scoreText.text = _scoreModel.CurrentScore.ToString();
                _bestScoreText.text = _scoreModel.BestScore.ToString();

                Vector3 defaultWindowScale = gameObject.transform.localScale;
                gameObject.transform.localScale = Vector3.zero;
                await gameObject.transform.DOScale(defaultWindowScale, 0.6f).SetEase(Ease.InOutBack);
                gameObject.transform.localPosition = defaultWindowScale;

                _alreadyShowed = true;
            }
        }

        public void Hide()
        {
            _alreadyShowed = false;
            gameObject.SetActive(false);
        }
    }
}