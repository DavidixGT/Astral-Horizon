using UnityEngine;
using Zenject;
using Installers;
using Services.Resources;

namespace EHNEW
{
    public class EditorServiceInstaller : MonoInstaller<ServicesInstaller>
    {
        [SerializeField] private ResourceLocator _resourceLocator;
        public override void InstallBindings()
        {
            Container.Bind<IResourceLocator>().To<ResourceLocator>().FromInstance(_resourceLocator);
        }
    }
}

