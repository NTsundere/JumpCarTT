using Zenject;

namespace StateMachine
{
    public interface IGameStateMachine
    {
        void Enter<TState>() where  TState : IEnterState;
        void Enter<TState, TPayload>(TPayload payload) where TState : IEnterState<TPayload>;
    }

    public class GameStateMachine : IGameStateMachine, ITickable
    {
        private readonly IStateResolver _stateResolver;
        private IExitState _currentState;

        public GameStateMachine(IStateResolver stateResolver)
        {
            _stateResolver = stateResolver;
        }
        
        public void Tick()
        {
            if (_currentState is ITickable tickable)
            {
                tickable.Tick();
            }
        }
        
        public void Enter<TState>() where  TState : IEnterState
        {
            _currentState?.Exit();
            var state = _stateResolver.Resolve<TState>();
            
            state.Enter();
            
            _currentState = state;
        }

        public void Enter<TState, TPayload>(TPayload payload) where TState : IEnterState<TPayload>
        {
            _currentState?.Exit();
            var state = _stateResolver.Resolve<TState>();
            
            state.Enter<TPayload>(payload);
            
            _currentState = state;
        }
    }

    public interface IStateResolver
    {
        TState Resolve<TState>();
    }

    public class StateResolver : IStateResolver
    {
        private readonly DiContainer _diContainer;

        public StateResolver(DiContainer diContainer)
        {
            _diContainer = diContainer;
        }
        
        public TState Resolve<TState>() =>
            _diContainer.Resolve<TState>();
    }

    public interface IExitState
    {
        void Exit();
    }

    public interface IEnterState : IExitState
    {
        void Enter();
    }

    public interface IEnterState<in TPayload> : IExitState
    {
        void Enter<TPaylod>(TPayload payload);
    }
}