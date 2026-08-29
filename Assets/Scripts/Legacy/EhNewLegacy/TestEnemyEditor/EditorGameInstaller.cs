using UnityEngine;
using Zenject;
using GameDatabase;
using ShipEditor.Model;
using ShipEditor;
using Services.Resources;
using Services.Localization;
using CommonComponents.Signals;

namespace EHNEW.Test
{
public class EditorGameInstaller : MonoInstaller
{
    [SerializeField] private ResourceLocator _resourceLocator;
    public override void InstallBindings()
    {
        BindSignals();
        Container.BindInterfacesTo<GameDatabase.Database>().AsSingle().NonLazy();
        Container.Bind<IResourceLocator>().To<ResourceLocator>().FromInstance(_resourceLocator);
        Container.Bind<ILocalization>().To<LocalizationManager>().AsSingle();
    }
    public void BindSignals()
        {

            Container.BindSignal<LocalizationChangedSignal>();
            Container.BindTrigger<LocalizationChangedSignal.Trigger>();
        }
}
}