using System.Collections.Generic;
using Platform;
using UnityEngine;
using Zenject;

public class PlatformPool
{
    private readonly Stack<IPoolObject> _available = new();
    private readonly List<IPoolObject> _active = new();
    private readonly DiContainer _container;
    private readonly PlatformConfig _config;
    private readonly INumberGenerator _numberGenerator;
    
    private PlatformIdentity _identity;

    public PlatformPool(DiContainer container, PlatformConfig config, INumberGenerator numberGenerator)
    {
        _container = container;
        _config = config;
        _numberGenerator = numberGenerator;
    }

    public IPoolObject Get()
    {
        IPoolObject poolObject;
        if (_available.Count > 0)
        {
            poolObject = _available.Pop();
            var identity = (poolObject as MonoBehaviour)?.GetComponent<PlatformIdentity>();
            identity?.SetId(_numberGenerator.Next());
        }
        else
        {
            poolObject = _container.InstantiatePrefabForComponent<IPoolObject>(_config.platformPrefab);
            var identity = (poolObject as MonoBehaviour)?.GetComponent<PlatformIdentity>();
            identity?.SetId(_numberGenerator.Next());
        }

        _active.Add(poolObject);
        return poolObject;
    }


    public void Return(IPoolObject poolObject)
    {
        if (_active.Remove(poolObject))
        {
            poolObject.Deactivate();
            _available.Push(poolObject);
        }
    }

    public IReadOnlyList<IPoolObject> ActivePlatforms => _active;
}