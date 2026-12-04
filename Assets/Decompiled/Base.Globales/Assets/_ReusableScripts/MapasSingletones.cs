using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public class MapasSingletones : GlobalSingletonV2<MapasSingletones>
	{
		[SerializeField]
		private List<MapaSingleton> m_mapas = new List<MapaSingleton>();

		private HashSet<MapaSingleton> m_initiated = new HashSet<MapaSingleton>();

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		private static void OnJuegoLanzado()
		{
			SingletonV2<MapasSingletones>.Iniciar();
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SingletonV2<MapasSingletones>.Finalizar();
		}

		public void AddMapa(MapaSingleton mapa)
		{
			if (SingletonV2<MapasSingletones>.init)
			{
				throw new NotSupportedException("no se pueden añadir mapas despues q el singleton ha iniciado");
			}
			m_mapas.Add(mapa);
		}

		public void AddMapas(params MapaSingleton[] mapas)
		{
			if (SingletonV2<MapasSingletones>.init)
			{
				throw new NotSupportedException("no se pueden añadir mapas despues q el singleton ha iniciado");
			}
			m_mapas.AddRange(mapas);
		}

		protected override void BeforeInitData()
		{
		}

		protected override void InitData(bool esEditorTime)
		{
			if (esEditorTime)
			{
				OnAplicar2();
				return;
			}
			foreach (MapaSingleton mapa in m_mapas)
			{
				InitSingle(mapa);
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (instanciaEsRepetida)
			{
				return;
			}
			foreach (MapaSingleton mapa in m_mapas)
			{
				FinalizeSingle(mapa);
			}
		}

		private void InitSingle(MapaSingleton single)
		{
			try
			{
				((IMapaSingleton)single).OnLanzado();
				m_initiated.Add(single);
			}
			catch (NullReferenceException ex)
			{
				Debug.LogError("Mapa Es Null " + (single?.name ?? "N/D"), this);
				throw ex;
			}
			catch (InvalidCastException ex2)
			{
				Debug.LogException(ex2, single);
				throw ex2;
			}
			catch (Exception ex3)
			{
				Debug.LogException(ex3, single);
				throw ex3;
			}
		}

		private void FinalizeSingle(MapaSingleton single)
		{
			try
			{
				((IMapaSingleton)single).OnFinalizado();
				m_initiated.Add(single);
			}
			catch (NullReferenceException ex)
			{
				Debug.LogError("Mapa Es Null " + (single?.name ?? "N/D"), this);
				throw ex;
			}
			catch (InvalidCastException ex2)
			{
				Debug.LogException(ex2, single);
				throw ex2;
			}
			catch (Exception ex3)
			{
				Debug.LogException(ex3, single);
				throw ex3;
			}
		}

		public void ForceInit<T_target>() where T_target : MapaSingleton
		{
			MapaSingleton mapaSingleton = m_mapas.FirstOrDefault((MapaSingleton m) => m is T_target);
			if (mapaSingleton != null && !m_initiated.Contains(mapaSingleton))
			{
				InitSingle(mapaSingleton);
			}
		}

		protected override void OnAwake()
		{
		}

		protected override void OnGlobalizado()
		{
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				playTimeVisible = false,
				text = "Cargar Mapas Singletones \n usar refresh o reimport si no los quiere cargar"
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			m_mapas = null;
			m_mapas = MapaSingleton.CargarTodosLosSingletones();
		}
	}
}
