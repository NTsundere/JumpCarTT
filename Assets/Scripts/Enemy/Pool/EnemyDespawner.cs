using System.Linq;

public class EnemyDespawner
{
    private readonly EnemyPool _pool;

    public EnemyDespawner(EnemyPool pool)
    {
        _pool = pool;
    }

    public void UpdateDespawn(float thresholdY)
    {
        foreach (var enemy in _pool.ActiveObjects.ToList())
        {
            if (enemy.Position.y < thresholdY)
            {
                _pool.Return(enemy);
            }
        }
    }
}