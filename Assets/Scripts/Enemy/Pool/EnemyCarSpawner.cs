using Platform;
using UnityEngine;

public class EnemyCarSpawner
{
    private readonly EnemyPool _pool;
    private readonly EnemyCarConfig _config;

    public EnemyCarSpawner(EnemyPool pool, EnemyCarConfig config)
    {
        _pool = pool;
        _config = config;
    }

    public void TrySpawnEnemyOnPlatform(IPoolObject platform)
    {
        var identity = (platform as MonoBehaviour)?.GetComponent<PlatformIdentity>();
        if (identity != null && identity.Id == 1)
        {
            return;
        }

        if (Random.value > _config.spawnChance)
            return;

        float xOffset = Random.Range(-_config.horizontalSpread, _config.horizontalSpread);
        Vector3 spawnPos = new Vector3(
            platform.Position.x + xOffset,
            platform.Position.y + _config.yOffsetAbovePlatform,
            platform.Position.z
        );

        var enemy = _pool.Get();
        enemy.Activate(spawnPos);
    }
}