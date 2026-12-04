using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos
{
	public sealed class JobsGetter : AsyncSingleton<JobsGetter>
	{
		[SerializeField]
		private List<SMAJobMap> m_mapas = new List<SMAJobMap>();

		[SerializeField]
		[ReadOnlyUI]
		private List<SMAJobMap> m_moddingMapas = new List<SMAJobMap>();

		[SerializeField]
		private bool m_loadMods = true;

		private Dictionary<string, SMAJobMap> m_jobsDisponible = new Dictionary<string, SMAJobMap>();

		[SerializeField]
		private StringKeyTextureValueDictionary m_portraitDeJobsPreloaded = new StringKeyTextureValueDictionary();

		public IReadOnlyDictionary<string, Texture> portraitDeJobs => m_portraitDeJobsPreloaded;

		public IReadOnlyDictionary<string, SMAJobMap> jobsDisponibles => m_jobsDisponible;

		public IReadOnlyList<SMAJobMap> mapsEDITOR => m_mapas;

		protected override void InitSyncData(bool esEditorTime)
		{
		}

		protected override IEnumerator PreInitData()
		{
			yield return LoadMaps(m_mapas);
			_ = m_loadMods;
		}

		private IEnumerator LoadMaps(IReadOnlyList<SMAJobMap> mapas)
		{
			foreach (SMAJobMap mapa in mapas)
			{
				if (!mapa.TryInitID())
				{
					Debug.LogError("Map Id was invalid, Asset Instance ID: " + mapa.GetInstanceID(), mapa);
					continue;
				}
				if (!mapa.IsSMAJobMapValid())
				{
					Debug.LogError("Map was missing Assets, Map ID: " + mapa.displayId, mapa);
					continue;
				}
				if (m_jobsDisponible.ContainsKey(mapa.id))
				{
					Debug.LogError("Map id duplicated, Map ID: " + mapa.displayId, mapa);
					continue;
				}
				m_jobsDisponible.Add(mapa.id, mapa);
				AsyncOperationHandle<Texture> operrationPortraitLoading = Addressables.LoadAssetAsync<Texture>(mapa.portrait);
				if (!operrationPortraitLoading.IsDone)
				{
					yield return operrationPortraitLoading;
				}
				if (operrationPortraitLoading.Result == null)
				{
					Debug.LogError("cant load portrait for job : " + mapa.displayId, mapa);
				}
				else
				{
					m_portraitDeJobsPreloaded.Add(mapa.id, operrationPortraitLoading.Result);
				}
			}
		}

		public override void Aplicar2()
		{
			base.Aplicar2();
		}

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				playTimeVisible = false,
				confirmar = true,
				text = "agregar missing localizacion a job maps"
			};
		}
	}
}
