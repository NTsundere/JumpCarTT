using System.Linq;

public class PlatformDespawner
{
    private readonly PlatformPool _pool;

    public PlatformDespawner(PlatformPool pool)
    {
        _pool = pool;
    }

    public void UpdateDespawn(float thresholdY)
    {
        foreach (var platform in _pool.ActivePlatforms.ToList())
        {
            if (platform.Position.y < thresholdY)
            {
                _pool.Return(platform);
            }
        }
    }
}
