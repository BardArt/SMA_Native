using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Assets
{
	public sealed class ConfiguracionGeneralDeGraficos : Singleton<ConfiguracionGeneralDeGraficos>, IConfiguracionDeUsuario
	{
		[Serializable]
		public struct DevData
		{
			public bool UsarTesselation;

			public bool DibujarCabello;

			public int maxQueuedFrames;

			public static DevData @default => new DevData
			{
				UsarTesselation = true,
				DibujarCabello = true,
				maxQueuedFrames = 2
			};
		}

		[Serializable]
		public struct UserData
		{
			public FullScreenMode FullScreenMode;

			public Vector3Int Resoulucion;

			public int RessScale;

			public Quality Quality;

			public HairQuality HairQuality;

			public bool fullBodyNormalRecalculation;

			public int vSyncCount;

			public bool volumetricFog;

			public bool antiAliasing;

			public bool ambientOcclusion;

			public bool bloom;

			public bool depthOfField;

			public bool motionBlur;

			public bool clorCorrection;

			public bool filmGrain;

			public static UserData @default => new UserData
			{
				FullScreenMode = FullScreenMode.ExclusiveFullScreen,
				Resoulucion = new Vector3Int(defaultScreenWidth, defaultScreenHeight, 60),
				RessScale = 100,
				HairQuality = HairQuality.Low,
				Quality = Quality.Low,
				fullBodyNormalRecalculation = true,
				vSyncCount = 1,
				volumetricFog = true,
				antiAliasing = false,
				ambientOcclusion = true,
				bloom = false,
				depthOfField = false,
				motionBlur = false,
				clorCorrection = true,
				filmGrain = true
			};

			public Resolution ResolutionUnity => new Resolution
			{
				width = Resoulucion.x,
				height = Resoulucion.y,
				refreshRate = Resoulucion.z
			};

			internal void NormalizePresets()
			{
				const int legacyHighQuality = 3;
				Quality = Quality == Quality.High || (int)Quality == legacyHighQuality ? Quality.High : Quality.Low;
				if ((uint)HairQuality > (uint)HairQuality.VeryHigh)
				{
					HairQuality = HairQuality.Low;
				}
			}
		}

		public enum HairQuality
		{
			Low,
			Medium,
			High,
			VeryHigh
		}

		public enum Quality
		{
			Low = 0,
			High = 1
		}

		[Serializable]
		public class TesselationConfig
		{
			public float phongSmoothing;

			public float amount;

			public float minCameraDistance;

			public float maxCameraDistance;

			[NonSerialized]
			[Obsolete]
			public float edgeLength;

			[NonSerialized]
			[Obsolete]
			public float dispalcement;

			[NonSerialized]
			[Obsolete]
			public float offset;

			[Obsolete("", true)]
			public void TurnOff(Material mat)
			{
			}

			[Obsolete("", true)]
			public void Apply(Material mat, float phongSmoothingMod = 1f)
			{
			}

			[Obsolete("", true)]
			public void TurnOff(IEnumerable<Material> mats)
			{
			}

			[Obsolete("", true)]
			public void Apply(IEnumerable<Material> mats)
			{
			}
		}

		public enum RenderPipeLine
		{
			buildIn,
			universal,
			hdrp
		}

		public const int defaultScreenWidth = 1920;

		public const int defaultScreenHeight = 1080;

		public bool UseDiskData = true;

		[SerializeField]
		private DevData m_devData = DevData.@default;

		[SerializeField]
		private UserData m_userData = UserData.@default;

		[SerializeField]
		[ReadOnlyUI]
		private RenderPipeLine m_RenderPipeLine;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_graphicsMultiThreaded;

		[SerializeField]
		[ReadOnlyUI]
		private RenderingThreadingMode m_renderingThreadingMode;

		private FullScreenMode? m_lastFullScreenMode;

		private HairQuality? m_LastGpuHairQuality;

		private Quality? m_LastQuality;

		private Vector3Int? m_lastresoulucion;

		private int? m_lastRessScale;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_existeiaSave;

		public TesselationConfig skinsTesselationConfig = new TesselationConfig
		{
			phongSmoothing = 0.5f,
			amount = 3f,
			minCameraDistance = 0.75f,
			maxCameraDistance = 2.5f
		};

		public ConfiguracionGeneralDeGraficos graficas => this;

		public ref UserData current => ref m_userData;

		public UserData fromDisk => FromDisk();

		public bool usarTesselation => m_devData.UsarTesselation;

		public bool dibujarCabello => m_devData.DibujarCabello;

		public FullScreenMode fullScreenMode
		{
			get
			{
				return m_userData.FullScreenMode;
			}
			set
			{
				m_userData.FullScreenMode = value;
			}
		}

		public Resolution resolution
		{
			get
			{
				return new Resolution
				{
					width = m_userData.Resoulucion.x,
					height = m_userData.Resoulucion.y,
					refreshRate = m_userData.Resoulucion.z
				};
			}
			set
			{
				m_userData.Resoulucion = new Vector3Int(value.width, value.height, value.refreshRate);
			}
		}

		public int ressScale
		{
			get
			{
				return m_userData.RessScale;
			}
			set
			{
				m_userData.RessScale = value;
			}
		}

		public HairQuality hairQuality
		{
			get
			{
				return m_userData.HairQuality;
			}
			set
			{
				m_userData.HairQuality = value;
			}
		}

		public Quality quality
		{
			get
			{
				return m_userData.Quality;
			}
			set
			{
				m_userData.Quality = value;
			}
		}

		public bool primeraVez => !m_existeiaSave;

		public event Action<ConfiguracionGeneralDeGraficos> onHairQualityChanged;

		public event Action<ConfiguracionGeneralDeGraficos> onSettedByUser;

		public event Action<ConfiguracionGeneralDeGraficos> onGettedByUser;

		void IConfiguracionDeUsuario.OnSetted()
		{
			ApplyQuality();
			this.onSettedByUser?.Invoke(this);
		}

		void IConfiguracionDeUsuario.OnGetted()
		{
			this.onGettedByUser?.Invoke(this);
		}

		private UserData FromDisk()
		{
			bool existeiaSave;
			return FromDisk(out existeiaSave);
		}

		private UserData FromDisk(out bool existeiaSave)
		{
			var data = ArchivosEnDisco.GetOrSaveJsonZipped(m_userData, GameFolders.Tipo.config, "Graphics", ".sav", out existeiaSave);
			data.NormalizePresets();
			return data;
		}

		protected override void InitData(bool esEditorTime)
		{
			if (esEditorTime)
			{
				return;
			}
			PlayerPrefs.SetInt("UnitySelectMonitor", 0);
			if (UseDiskData || !Application.isEditor)
			{
				UseDiskData = true;
				m_userData = FromDisk(out m_existeiaSave);
			}
			ApplyQuality();
			if ((bool)GraphicsSettings.currentRenderPipeline)
			{
				if (GraphicsSettings.currentRenderPipeline.GetType().ToString().Contains("HighDefinition"))
				{
					m_RenderPipeLine = RenderPipeLine.hdrp;
				}
				else
				{
					m_RenderPipeLine = RenderPipeLine.universal;
				}
			}
			else
			{
				m_RenderPipeLine = RenderPipeLine.buildIn;
			}
			m_renderingThreadingMode = SystemInfo.renderingThreadingMode;
			m_graphicsMultiThreaded = SystemInfo.graphicsMultiThreaded;
			Application.targetFrameRate = -1;
		}

		private void ApplyQuality()
		{
			m_userData.NormalizePresets();
			int level = (int)m_userData.Quality;
			if (m_LastQuality != m_userData.Quality || QualitySettings.GetQualityLevel() != level)
			{
				QualitySettings.SetQualityLevel(level, applyExpensiveChanges: true);
				m_LastQuality = m_userData.Quality;
			}
			m_userData.RessScale = Mathf.Clamp(m_userData.RessScale, 25, 100);
			QualitySettings.maxQueuedFrames = m_devData.maxQueuedFrames;
			QualitySettings.vSyncCount = Mathf.Clamp(m_userData.vSyncCount, 0, 3);
		}

		public void SaveToDisk()
		{
			string str = JsonUtility.ToJson(m_userData);
			string filePath = ArchivosEnDisco.ObtenerFilePath(GameFolders.Tipo.config, "Graphics", ".sav");
			byte[] byteArray = Zipiry.Zip(str);
			ArchivosEnDisco.GuardarADisco(filePath, byteArray);
		}

		private void Start()
		{
			DynamicResolutionHandler.SetDynamicResScaler(PerformDynamicRes, DynamicResScalePolicyType.ReturnsPercentage);
			SceneManager.activeSceneChanged += OnActiveSceneChanged;
			RenderPipelineManager.activeRenderPipelineCreated += ApplySceneLighting;
			ApplySceneLighting();
		}

		protected override void OnDestroyed(bool WasInitiated)
		{
			SceneManager.activeSceneChanged -= OnActiveSceneChanged;
			RenderPipelineManager.activeRenderPipelineCreated -= ApplySceneLighting;
			base.OnDestroyed(WasInitiated);
		}

		private void OnActiveSceneChanged(Scene PreviousScene, Scene NextScene)
		{
			ApplySceneLighting();
		}

		private void ApplySceneLighting()
		{
			var scene = SceneManager.GetActiveScene();
			foreach (var data in FindObjectsByType<ProbeVolumePerSceneData>())
			{
				if (data.isActiveAndEnabled && data.gameObject.scene == scene && data.bakingSet != null)
				{
					ProbeReferenceVolume.instance.SetActiveBakingSet(data.bakingSet);
					return;
				}
			}
		}

		private float PerformDynamicRes()
		{
			return m_userData.RessScale;
		}

		private void Update()
		{
			if (m_userData.Quality != m_LastQuality)
			{
				ApplyQuality();
			}
			if (!Application.isEditor)
			{
				if (!UseDiskData)
				{
					Debug.LogWarning("Cambiar UseDiskData a true antes de hacer build");
				}
				Vector3Int resoulucion = m_userData.Resoulucion;
				Vector3Int? lastresoulucion = m_lastresoulucion;
				if (!lastresoulucion.HasValue || resoulucion != lastresoulucion.GetValueOrDefault() || m_userData.FullScreenMode != m_lastFullScreenMode)
				{
					m_lastFullScreenMode = m_userData.FullScreenMode;
					m_lastresoulucion = m_userData.Resoulucion;
					Screen.SetResolution(m_userData.Resoulucion.x, m_userData.Resoulucion.y, m_userData.FullScreenMode, m_userData.Resoulucion.z);
				}
			}
			if (m_userData.RessScale != m_lastRessScale)
			{
				m_userData.RessScale = Mathf.Clamp(m_userData.RessScale, 25, 100);
				m_lastRessScale = m_userData.RessScale;
			}
			if (m_userData.HairQuality != m_LastGpuHairQuality)
			{
				m_LastGpuHairQuality = m_userData.HairQuality;
				this.onHairQualityChanged?.Invoke(this);
			}
		}

		public void ChangeVSyncState(bool state)
		{
			throw new NotSupportedException();
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "Set Graphic Jobs Config"
			};
		}
	}
}
