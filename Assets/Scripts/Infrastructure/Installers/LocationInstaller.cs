using Car;
using Platform;
using UnityEngine;
using Zenject;

public class LocationInstaller : MonoInstaller
{
    [SerializeField] private GameObject _playerCarPrefab;
    [SerializeField] private Transform _startPoint;
    
    [SerializeField] private PlatformSpecialConfig _specialConfig;
    [SerializeField] private CarConfig _carConfig;
    [SerializeField] private PlatformConfig _config;
    [SerializeField] private EnemyCarConfig _enemyConfig;

    public override void InstallBindings()
    {
        BindPlatformSystem();
        BindCar();
    }

    private void BindPlatformSystem()
    {
        Container.BindInstance(_config);
        Container.BindInstance(_specialConfig);
        Container.BindInstance(_enemyConfig);
        Container.BindInstance(_carConfig);

        Container.Bind<INumberGenerator>().To<PlatformNumberGenerator>().AsSingle();
        Container.Bind<IPlatformSpecialResolver>().To<PlatformSpecialResolver>().AsSingle();
        
        Container.Bind<PlatformPool>().AsSingle();
        Container.Bind<EnemyPool>().AsSingle();               
        Container.Bind<EnemyCarSpawner>().AsSingle();        
        Container.Bind<EnemyDespawner>().AsSingle(); 
        Container.Bind<PlatformSpawner>().AsSingle();
        Container.Bind<PlatformDespawner>().AsSingle();
        Container.Bind<LevelController>().FromComponentInHierarchy().AsSingle();

    }

    private void BindCar()
    {
        CarJumper carJumper =  Container
            .InstantiatePrefabForComponent<CarJumper>(
                _playerCarPrefab, 
                _startPoint.position,
                Quaternion.identity, 
                null);

        Container.Bind<CarJumper>().FromInstance(carJumper).AsSingle();
    }
}
