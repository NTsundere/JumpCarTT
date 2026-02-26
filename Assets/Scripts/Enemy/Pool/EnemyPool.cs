using System.Collections.Generic;
using Platform;
using Zenject;

public class EnemyPool
{
    private readonly Stack<IPoolObject> _available = new();
    private readonly List<IPoolObject> _active = new();
    private readonly DiContainer _container;
    private readonly EnemyCarConfig _config;

    public EnemyPool(DiContainer container, EnemyCarConfig config)
    {
        _container = container;
        _config = config;
    }

    public IPoolObject Get()
    {
        IPoolObject obj;
        if (_available.Count > 0)
        {
            obj = _available.Pop();
        }
        else
        {
            obj = _container.InstantiatePrefabForComponent<IPoolObject>(_config.carPrefab);
        }
        _active.Add(obj);
        return obj;
    }

    public void Return(IPoolObject obj)
    {
        if (_active.Remove(obj))
        {
            obj.Deactivate();
            _available.Push(obj);
        }
    }

    public IReadOnlyList<IPoolObject> ActiveObjects => _active;
}