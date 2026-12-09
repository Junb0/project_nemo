using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class StageInstaller : MonoInstaller
{
    [SerializeField] private PopupAgent mainPopupAgent;
    public override void InstallBindings()
    {
        Container.Bind<PopupAgent>().FromInstance(mainPopupAgent).AsSingle().NonLazy();
        Container.Bind<StageTimeManager>().AsSingle().NonLazy();
        Container.Bind<StageEnemySpawner>().AsSingle().NonLazy();
        Container.Bind<ToastMessage>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<NotReadyAdsPopupLitsenr>().AsSingle().NonLazy();
        Container.Bind<StageEnemySkillUse>().AsSingle().NonLazy();
        Container.Bind<StageWaveEnemySpawn>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<BossHP>().FromComponentInHierarchy().AsSingle().NonLazy();
        Container.Bind<NamoCreateManager>().FromComponentInHierarchy().AsSingle().NonLazy();
    }
}
