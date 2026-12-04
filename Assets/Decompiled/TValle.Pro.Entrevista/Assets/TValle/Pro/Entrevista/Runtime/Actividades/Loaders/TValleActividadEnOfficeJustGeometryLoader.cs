using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Productos.Juegos.Reception.Scripts;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Oficinas;
using Assets.TValle.Pro.Entrevista.Runtime.Tiempo;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders
{
	public abstract class TValleActividadEnOfficeJustGeometryLoader<T_Actividad> : TValleActividadSavedWihtinTheSceneLoader<T_Actividad> where T_Actividad : TValleActividadSavedWithinTheScene
	{
		[SerializeReference]
		private OficinaManager.OficinaScenes m_officeScene;

		public override bool noReciclarScenas => false;

		protected abstract int officeLvl { get; }

		protected abstract EscenaDeRecepcionJuego mainSceneDeRecepcionJuego { get; }

		protected override SceneLoadOrder initialLoadOrder => SceneLoadOrder.Pre_Lighting_Post_Main;

		protected virtual EscenaDeRecepcionJuego[] preExtraScenes => null;

		protected virtual EscenaDeRecepcionJuego[] postExtraScenes => null;

		private void LoadOfficeData()
		{
			if (m_officeScene == null)
			{
				m_officeScene = Singleton<OficinaManager>.instance.GetOficinaData(officeLvl);
			}
		}

		protected override IEnumerator LoadingInitialScences()
		{
			LoadOfficeData();
			yield break;
		}

		protected override void GetPreSceneAssetReferencesToLoadOnLoadJob(List<AssetReference> preScenesToLoad, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		protected override void GetPreSceneBuildIndexToLoadOnLoadJob(List<int> BuildIndex, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			LoadOfficeData();
			onSceneLoadedCallback = null;
			if (preExtraScenes != null)
			{
				EscenaDeRecepcionJuego[] array = preExtraScenes;
				foreach (EscenaDeRecepcionJuego item in array)
				{
					BuildIndex.Add((int)item);
				}
			}
		}

		protected override AssetReference GetMainSceneAssetReference()
		{
			return null;
		}

		protected override int GetMainSceneBuildIndex()
		{
			return (int)mainSceneDeRecepcionJuego;
		}

		protected override void OnMainSceneLoaded(Scene scene, bool success)
		{
		}

		protected override AssetReference GetLightingAndGeometricsSceneAssetReferenceToLoadOnLoadJob(out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
			return null;
		}

		protected override int GetLightingAndGeometricsSceneBuildIndexToLoadOnLoadJob(out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			LoadOfficeData();
			onSceneLoadedCallback = null;
			ScenaTiempoDelDia tiempo = GetActividadTiempoDelDia();
			EscenaDeRecepcionJuego? escenaDeRecepcionJuego = m_officeScene.lightingAndGeometricsScenes.FirstOrDefault((OficinaManager.LightingAndGeometricsScenes par) => par.tiempoDelDia == tiempo)?.lightingAndGeometrics;
			if (!escenaDeRecepcionJuego.HasValue)
			{
				return -1;
			}
			return (int)escenaDeRecepcionJuego.Value;
		}

		protected virtual ScenaTiempoDelDia GetActividadTiempoDelDia()
		{
			return Singleton<SMAGameController>.instance.GetTiempoDelDia();
		}

		protected override void GetPostSceneAssetReferencesToLoadOnLoadJob(List<AssetReference> postScenesToLoad, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			onSceneLoadedCallback = null;
		}

		protected override void GetPostSceneBuildIndexToLoadOnLoadJob(List<int> BuildIndex, out OnSceneLoadedHandler onSceneLoadedCallback)
		{
			LoadOfficeData();
			onSceneLoadedCallback = null;
			if (postExtraScenes != null)
			{
				EscenaDeRecepcionJuego[] array = postExtraScenes;
				foreach (EscenaDeRecepcionJuego item in array)
				{
					BuildIndex.Add((int)item);
				}
			}
		}
	}
}
