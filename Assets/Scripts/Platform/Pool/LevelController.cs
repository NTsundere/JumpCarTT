using Car;
using Platform;
using UnityEngine;
using Zenject;

public class LevelController : MonoBehaviour
{
    [SerializeField] private float _despawnThresholdOffset = 15f;

    private PlatformSpawner _spawner;
    private PlatformDespawner _despawner;
    private EnemyDespawner _enemyDespawner; 
    private Transform _player;
    private PlatformConfig _config;

    [Inject]
    private void Construct(PlatformSpawner spawner, PlatformDespawner despawner, 
        EnemyDespawner enemyDespawner, CarJumper carJumper, PlatformConfig config)
    {
        _spawner = spawner;
        _despawner = despawner;
        _enemyDespawner = enemyDespawner;
        _player = carJumper.transform;
        _config = config;
    }

    private void Start()
    {
        Vector3 startPos = new Vector3(0, _player.position.y - 1, 0);
        _spawner.SpawnPlatformAt(startPos);

        for (int i = 1; i <= _config.initialPlatformsAbove; i++)
        {
            float y = startPos.y + i * _config.fixedYStep;
            _spawner.SpawnPlatformAt(new Vector3(0, y, 0));
        }
    }

    private void Update()
    {
        _spawner.SpawnPlatformsUpTo(_player.position.y);
        float threshold = _player.position.y - _despawnThresholdOffset;
        _despawner.UpdateDespawn(threshold);
        _enemyDespawner.UpdateDespawn(threshold); // деспаун врагов
    }
}