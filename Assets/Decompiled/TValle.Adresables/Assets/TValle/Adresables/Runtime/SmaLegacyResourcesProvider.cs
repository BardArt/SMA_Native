using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.Exceptions;
using UnityEngine.ResourceManagement.ResourceProviders;
using Object = UnityEngine.Object;

namespace Assets.TValle.Adresables.Runtime
{
    internal sealed class SmaLegacyResourcesProvider : ResourceProviderBase
    {
        private const string LegacyProviderId = "UnityEngine.ResourceManagement.ResourceProviders.LegacyResourcesProvider";

        public override string ProviderId => LegacyProviderId;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        private static void Register()
        {
            var providers = Addressables.ResourceManager.ResourceProviders;
            foreach (var provider in providers)
            {
                if (provider.ProviderId == LegacyProviderId)
                {
                    return;
                }
            }

            providers.Add(new SmaLegacyResourcesProvider());
        }

        public override void Provide(ProvideHandle Handle)
        {
            var location = Handle.Location;
            var path = Handle.ResourceManager.TransformInternalId(location);
            var type = Handle.Type.IsAssignableFrom(location.ResourceType) ? location.ResourceType : Handle.Type;
            var request = Resources.LoadAsync(path, type);

            void finish(Object asset)
            {
                Handle.Complete(asset, asset != null, asset == null ? new ResourceManagerException($"Resource '{path}' ({type.Name}) was not found.") : null);
            }

            Action<AsyncOperation> complete = _ => finish(request.asset);
            Handle.SetProgressCallback(() => request.progress);
            Handle.SetWaitForCompletionCallback(() =>
            {
                request.completed -= complete;
                finish(request.isDone ? request.asset : Resources.Load(path, type));
                return true;
            });
            request.completed += complete;
        }
    }
}
