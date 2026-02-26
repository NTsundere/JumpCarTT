using System.Threading;
using Car;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;


public class CameraMover : MonoBehaviour
{
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _riseSpeed = 2f;
    [SerializeField] private float _desiredOffset = 5f;

    private Transform _target;
    private CancellationTokenSource _cancellationTokenSource;

    [Inject]
    private void Construct(CarJumper playerJumper)
    {
        _target = playerJumper.transform;
    }

    private void Start()
    {
        // Запускаем асинхронное слежение за игроком
        _cancellationTokenSource = new CancellationTokenSource();
        FollowPlayerAsync(_cancellationTokenSource.Token).Forget();
    }

    private void OnDestroy()
    {
        // Отменяем задачу при уничтожении объекта
        _cancellationTokenSource?.Cancel();
        _cancellationTokenSource?.Dispose();
    }

    private async UniTaskVoid FollowPlayerAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            // Ждём следующего кадра
            await UniTask.Yield(PlayerLoopTiming.Update, token);

            if (_target == null || _cameraTransform == null)
                continue;

            // Желаемая позиция камеры — игрок + смещение вверх
            float targetY = _target.position.y + _desiredOffset;

            // Не позволяем камере опускаться ниже текущей высоты
            targetY = Mathf.Max(targetY, _cameraTransform.position.y);

            // Плавно двигаем камеру к целевой высоте
            float newY = Mathf.MoveTowards(_cameraTransform.position.y, targetY, _riseSpeed * Time.deltaTime);

            // Применяем новую позицию (оставляем X и Z без изменений)
            _cameraTransform.position = new Vector3(
                _cameraTransform.position.x,
                newY,
                _cameraTransform.position.z
            );
        }
    }
}
