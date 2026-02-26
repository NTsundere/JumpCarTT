using TMPro;
using UnityEngine;
using Zenject;

namespace Platform
{
    public class PlatformVisuals : MonoBehaviour
    {
        [SerializeField] private TMP_Text _numberText;
        [SerializeField] private TMP_Text _specialText;
        [SerializeField] private SpriteRenderer _spriteRenderer;

        private IPlatformSpecialResolver _specialResolver;
        private PlatformIdentity _identity;
        private ParticleSystem _particleSystem;
        private Color _baseColor;
        private bool _isPassed;

        public bool IsPassed => _isPassed;

        [Inject]
        public void Construct(IPlatformSpecialResolver specialResolver)
        {
            _specialResolver = specialResolver;
        }

        private void Awake()
        {
            _identity = GetComponent<PlatformIdentity>();
            _particleSystem = GetComponent<ParticleSystem>();
        }

        public void Refresh()
        {
            if (_identity == null || _identity.Id == 0 || _specialResolver == null) return;

            int id = _identity.Id;
            _numberText.text = id.ToString();

            string special = _specialResolver.GetSpecialText(id);
            _specialText.text = special;
            _specialText.gameObject.SetActive(!string.IsNullOrEmpty(special));

            _baseColor = _specialResolver.GetBaseColor(id);
            _spriteRenderer.color = _baseColor;
            _isPassed = false;
        }

        public void MarkPassed()
        {
            if (_isPassed) return;
            _isPassed = true;
            _spriteRenderer.color = _specialResolver.GetPassedColor();
            _particleSystem.Play();
        }
    }
}