using Platform;
using UnityEngine;

public class PlatformSpawner
{
    private readonly PlatformPool _pool;
    private readonly PlatformConfig _config;
    private readonly EnemyCarSpawner _enemySpawner;
    private float _lastSpawnY;

    public PlatformSpawner(PlatformPool pool, PlatformConfig config, EnemyCarSpawner enemySpawner)
    {
        _pool = pool;
        _config = config;
        _enemySpawner = enemySpawner;
        _lastSpawnY = float.MinValue;
    }

    public void SpawnPlatformAt(Vector3 position)
    {
        var platform = _pool.Get();
        platform.Activate(position);
        _enemySpawner.TrySpawnEnemyOnPlatform(platform);

        if (position.y > _lastSpawnY)
            _lastSpawnY = position.y;
    }

    public void SpawnPlatformsUpTo(float highestY)
    {
        float buffer = 10f;
        float targetY = highestY + buffer;

        while (_lastSpawnY < targetY)
        {
            float y = _lastSpawnY + _config.fixedYStep;
            Vector3 spawnPos = new Vector3(0, y, 0);
            var platform = _pool.Get();
            platform.Activate(spawnPos);
            _enemySpawner.TrySpawnEnemyOnPlatform(platform);
            _lastSpawnY = y;
        }
    }

    public void Reset()
    {
        _lastSpawnY = float.MinValue;
    }
}