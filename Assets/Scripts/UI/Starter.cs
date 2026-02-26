using UnityEngine;
using UnityEngine.UI;

public class Starter : MonoBehaviour
{
    [SerializeField] private Image _startPanel;

    private void Awake()
    {
        _startPanel.gameObject.SetActive(true);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            _startPanel.gameObject.SetActive(false);

            UINotifications.OnGameStarted();
        }
    }
}
