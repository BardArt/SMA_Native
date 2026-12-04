using System;
using System.Collections;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using Assets._ReusableScripts;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Trabajos
{
	public class JobActivityLoader : CustomMonobehaviour, IActividadLoader
	{
		[ReadOnlyUI]
		[SerializeField]
		private SMAJobMap m_jobMap;

		private ISMAJob m_job;

		private Guid m_male;

		private Guid m_female;

		private int m_Lvl;

		private Action<ISMAJob> m_onJobInit;

		[ReadOnlyUI]
		[SerializeField]
		private JobActivity m_JobActivity;

		public ISMAJob job => m_job;

		public SMAJobMap jobMap => m_jobMap;

		public Guid male => m_male;

		public Guid female => m_female;

		public Scene mainScene => m_job.mainScene;

		public Scene lightingAndGeometricsScene => m_job.lightingAndGeometricsScene;

		public IReadOnlyList<Scene> currentLoadedScenes
		{
			get
			{
				if (lightingAndGeometricsScene.isLoaded)
				{
					return new Scene[2] { mainScene, lightingAndGeometricsScene };
				}
				return new Scene[1] { mainScene };
			}
		}

		public IReadOnlyList<SceneInstance> currentLoadedSceneInstance => Array.Empty<SceneInstance>();

		public bool noReciclarScenas => true;

		public void SetData(SMAJobMap JobMap, int Lvl, Guid Male, Guid Female, Action<ISMAJob> onJobInit)
		{
			if (m_JobActivity != null)
			{
				throw new InvalidOperationException();
			}
			m_jobMap = JobMap;
			m_male = Male;
			m_female = Female;
			m_onJobInit = onJobInit;
			m_Lvl = Lvl;
		}

		public IEnumerator DoLoad()
		{
			Type type = Type.GetType(jobMap.mainLogic);
			if (type == null)
			{
				Singleton<ModalWindow>.instance.AcumularErrores("Could not load custom modding script of type " + jobMap.mainLogic);
				Debug.LogError("No se pudo cargar script de tipo: " + jobMap.mainLogic);
				throw new InvalidOperationException("Could not load custom modding script of type " + jobMap.mainLogic);
			}
			if (!typeof(ISMAJob).IsAssignableFrom(type))
			{
				Debug.LogError("Type : " + type.Name + " no implementa " + typeof(ISMAJob).Name);
				throw new InvalidOperationException("Type : " + type.Name + " does not implement " + typeof(ISMAJob).Name);
			}
			m_job = base.gameObject.AddComponent(type) as ISMAJob;
			if (m_job == null)
			{
				throw new ArgumentNullException("mainLogic", "mainLogic null reference.");
			}
			m_job.Init(AsyncSingleton<JobsManager>.instance, jobMap, m_Lvl, male, female, Singleton<TiempoDeJuego>.instance.now);
			yield return m_job.Load();
		}

		public Actividad ProduceActividad()
		{
			m_JobActivity = base.gameObject.GetComponentNotNull<JobActivity>();
			m_JobActivity.SetData(m_jobMap, m_job, m_male, m_female, m_onJobInit);
			m_JobActivity.OnLoadedByLoader();
			return m_JobActivity;
		}

		public IEnumerator DoUnLoad(IActividadLoader next = null)
		{
			yield return m_job.UnLoad();
		}

		public IEnumerator DoUnLoadLighting()
		{
			throw new NotSupportedException("Job Scenes Must Completely unload");
		}

		public void GetLightingAndGeometricsData(out bool isAsset, out bool isTradicional, out AssetReference ifAssetReference, out int ifTradicionalIndex)
		{
			throw new NotSupportedException("Job Scenes Must Completely unload");
		}

		public IEnumerator GetOrLoadLightingAndGeometricsPath(Action<string> result)
		{
			throw new NotSupportedException("Job Scenes Must Completely unload");
		}

		GameObject IActividadLoader.gameObject => base.gameObject;
	}
}
