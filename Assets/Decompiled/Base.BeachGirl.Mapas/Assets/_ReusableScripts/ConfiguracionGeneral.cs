using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts
{
	public sealed class ConfiguracionGeneral : Singleton<ConfiguracionGeneral>
	{
		public static class Config
		{
			[Serializable]
			public class Physics : IActualizable
			{
				[Flags]
				public enum BakingOptions
				{
					None = 0,
					InflateConvexMesh = 1,
					CookForFasterSimulation = 2,
					EnableMeshCleaning = 4,
					WeldColocatedVertices = 8
				}

				public BakingOptions bakingOptions;

				public void Actualizar()
				{
				}
			}

			[Serializable]
			public class GamePlay : IActualizable
			{
				[Serializable]
				public class Female : IActualizable
				{
					[Obsolete("", true)]
					public float painMod = 1f;

					[Obsolete("", true)]
					public float rageMod = 1f;

					public float placerMod = 1f;

					public float arousalMod = 1f;

					public float decepcionMod = 1f;

					public float heroConcentAuraAdicional;

					public void Actualizar()
					{
					}
				}

				public void Actualizar()
				{
				}
			}

			[Serializable]
			[Obsolete]
			public class DynamicFixedTimeStep
			{
				[NonSerialized]
				public bool use;

				public int maxFpsToUse = 144;
			}

			public interface IActualizable
			{
				void Actualizar();
			}

			public interface IInitiable
			{
				void Init(ConfiguracionGeneral owner);
			}

			[Serializable]
			public abstract class Input
			{
				public bool active = true;

				public bool inverted;
			}
		}

		[Serializable]
		public class Sensivilidad
		{
			[SerializeField]
			[Range(0f, 10f)]
			private float m_mod = 0.5f;

			[SerializeField]
			[Range(0f, 9999999f)]
			private float m_valor = 1000f;

			public float valor
			{
				get
				{
					return Mathf.Abs(m_valor);
				}
				set
				{
					m_valor = Mathf.Abs(value);
				}
			}

			public float mod
			{
				get
				{
					return Mathf.Clamp01(m_mod);
				}
				set
				{
					m_mod = Mathf.Clamp01(value);
				}
			}

			public float total => m_valor * m_mod;

			public Sensivilidad()
			{
			}

			public Sensivilidad(float valor)
			{
				this.valor = valor;
			}

			public Sensivilidad(float valor, float mod)
			{
				this.valor = valor;
				this.mod = mod;
			}
		}

		public float barkingVerbosidadMod = 1f;

		public bool bakeColliders = true;

		public AnimationCurve curvaDefaultDeRespiracion;

		[NonSerialized]
		[Obsolete]
		public Config.DynamicFixedTimeStep dynamicFixedTimeStep;

		public Config.GamePlay.Female femaleGamePlay = new Config.GamePlay.Female();

		public Config.Physics physics;

		[Obsolete("", true)]
		public ConfiguracionGeneralDeMouse.Config.Mouse mouse => Singleton<ConfiguracionGeneralDeMouse>.instance.mouse;

		[Obsolete("", true)]
		public ConfiguracionGeneralDeInputs inputs => Singleton<ConfiguracionGeneralDeInputs>.instance;

		public ConfiguracionGlobal.Layers layers => MapaSingleton<ConfiguracionGlobal>.instance.layers;

		[Obsolete("", true)]
		public ConfiguracionGeneralDeGraficos graficas => Singleton<ConfiguracionGeneralDeGraficos>.instance;

		[Obsolete("", true)]
		public ConfiguracionGeneralDeIdioma.Config.Idioma idioma => Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma;

		protected override void InitData(bool esEditorTime)
		{
		}

		private void OnEnable()
		{
			SceneManager.sceneLoaded += OnLevelFinishedLoading;
		}

		private void OnDisable()
		{
			SceneManager.sceneLoaded -= OnLevelFinishedLoading;
		}

		private void Update()
		{
			femaleGamePlay.Actualizar();
			physics.Actualizar();
		}

		public void ChangeVSyncState(bool state)
		{
			Singleton<ConfiguracionGeneralDeGraficos>.instance.ChangeVSyncState(state);
		}

		private void OnLevelFinishedLoading(Scene scene, LoadSceneMode mode)
		{
		}
	}
}
