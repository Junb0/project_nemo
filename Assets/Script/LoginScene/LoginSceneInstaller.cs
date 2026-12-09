using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LoginSceneInstaller : MonoInstaller
{
    [SerializeField] private PopupAgent loginPopupAgent;

    public override void InstallBindings()
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = System.Globalization.CultureInfo.InvariantCulture;
        // Container.Bind<InitBackEnd>().FromComponentInNewPrefabResource("InitBackEnd").AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<SaveDataManager>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<PlayerDataManager>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<BackEndManager>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<BackEndCoherencyChecker>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<BackEndSaveWaiter>().AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<DatabaseLoader>().AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<AutoSaver>().AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<ItemTimerTaskContainer>().AsSingle().NonLazy();
        Container.Bind<PurchaseFactory>().AsSingle().NonLazy();

        Container.Bind<SceneLoadingSystem>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<PopupAgent>().FromInstance(loginPopupAgent).AsSingle().NonLazy();

        Container.Bind<AppleLogin>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
}
