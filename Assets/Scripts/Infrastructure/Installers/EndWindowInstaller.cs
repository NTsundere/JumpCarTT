using UnityEngine;
using Zenject;

namespace UI
{
    public class EndWindowInstaller : MonoInstaller
    {
        [SerializeField] private EndWindowView _viewPrefab;
        [SerializeField] private Transform _uiParent;
        
        public override void InstallBindings()
        {
            Container.Bind<ScoreModel>().AsSingle();
            Container.Bind<IScoreView>().To<ScoreView>().AsSingle();
            
            Container.Bind<IEndWindowView>()
                .FromComponentInNewPrefab(_viewPrefab)
                .UnderTransform(_uiParent)
                .AsSingle()
                .NonLazy();
            
            Container.BindInterfacesAndSelfTo<EndWindowPresenter>().AsSingle().NonLazy();
    }
}
}
