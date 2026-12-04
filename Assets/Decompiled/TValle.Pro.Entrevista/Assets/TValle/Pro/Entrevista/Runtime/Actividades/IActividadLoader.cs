using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public interface IActividadLoader
	{
		GameObject gameObject { get; }

		Scene mainScene { get; }

		Scene lightingAndGeometricsScene { get; }

		IReadOnlyList<Scene> currentLoadedScenes { get; }

		IReadOnlyList<SceneInstance> currentLoadedSceneInstance { get; }

		bool noReciclarScenas { get; }

		Actividad ProduceActividad();

		IEnumerator DoLoad();

		IEnumerator DoUnLoad(IActividadLoader next = null);

		IEnumerator DoUnLoadLighting();

		void GetLightingAndGeometricsData(out bool isAsset, out bool isTradicional, out AssetReference ifAssetReference, out int ifTradicionalIndex);

		IEnumerator GetOrLoadLightingAndGeometricsPath(Action<string> result);
	}
}
