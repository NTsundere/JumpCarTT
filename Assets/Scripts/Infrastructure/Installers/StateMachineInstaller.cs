using StateMachine;
using UnityEngine;
using Zenject;

namespace Infrastructure.Installers
{
    public class StateMachineInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            BindStates();
            BindResolver();
            BindStateMachine();
        }

        private void BindStateMachine()
        {
            Container.BindInterfacesAndSelfTo<GameStateMachine>().AsSingle();
        }

        private void BindResolver()
        {
            Container.BindInterfacesAndSelfTo<StateResolver>().AsSingle();
        }

        private void BindStates()
        {
            Container.BindInterfacesAndSelfTo<LoadSceneState>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoadDataState>().AsSingle();
            Container.BindInterfacesAndSelfTo<LoadLevelState>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameCycleState>().AsSingle();
        }
    }

    internal class LoadDataState : IEnterState
    {
        private readonly IGameStateMachine _gameStateMachine;

        public LoadDataState(IGameStateMachine gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        }
        
        public void Enter()
        {
            Debug.Log("[Вход] Загрузка данных....");
            _gameStateMachine.Enter<LoadLevelState>();
        }

        public void Exit()
        {
            Debug.Log("[Выход] Загрузка данных....");
        }
    }

    internal class LoadLevelState : IEnterState
    {
        private readonly IGameStateMachine _gameStateMachine;

        public LoadLevelState(IGameStateMachine gameStateMachine)
        {
            _gameStateMachine = gameStateMachine;
        }

        public void Enter()
        {
            Debug.Log("[Вход] Загрузка уровня....");
            _gameStateMachine.Enter<GameCycleState>();
        }

        public void Exit()
        {
            Debug.Log("[Выход] Загруза уровня....");
        }
    }

    internal class GameCycleState : IEnterState, ITickable
    {
        public void Tick()
        {
        }

        public void Enter()
        {
            Debug.Log("Начало игрового цикла");
        }

        public void Exit()
        {
            
        }
    }

    public class LoadSceneState : IEnterState<string>
    {
        private readonly IGameStateMachine _gameStateMachine;
        private readonly ISceneLoader _sceneLoader;

        public LoadSceneState(IGameStateMachine gameStateMachine, ISceneLoader sceneLoader)
        {
            _gameStateMachine = gameStateMachine;
            _sceneLoader = sceneLoader;
        }
        
        public void Enter<TPaylod>(string sceneName)
        {
            _sceneLoader.LoadScene(sceneName, ChangeState);
        }

        private void ChangeState()
        {
            _gameStateMachine.Enter<LoadDataState>();
        }

        public void Exit()
        {
            
        }
    }
}