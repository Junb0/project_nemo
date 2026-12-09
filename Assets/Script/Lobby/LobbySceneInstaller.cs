using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using UnityEngine.SceneManagement;

public class LobbySceneInstaller : MonoInstaller
{
    [SerializeField] private PopupAgent mainPopupAgent;
    public override void InstallBindings()
    {
        Container.Bind<PopupAgent>().FromInstance(mainPopupAgent).AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<DeckPowerCounter>().AsSingle().NonLazy();
        BindStageProgress();

        Container.BindInterfacesAndSelfTo<LobbyAutoSaver>().AsSingle().NonLazy();

        Container.Bind<ToastMessage>().FromComponentInHierarchy().AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<NotReadyAdsPopupLitsenr>().AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<GameEndPopupSystem>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<IAPRewardPopupListner>().AsSingle().NonLazy();

        Container.Bind<NemoPeiceChangeHandler>().AsSingle().NonLazy();


        Container.Bind<QuickWorldButton>().FromComponentInHierarchy().AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<ItemTimerTaskStarer>().AsSingle().NonLazy();
    }

    public void BindStageProgress()
    {
        Container.Bind<StageProgressRewardFactory>().AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<StageCompressionSystem>().AsSingle().NonLazy();
    }
}
