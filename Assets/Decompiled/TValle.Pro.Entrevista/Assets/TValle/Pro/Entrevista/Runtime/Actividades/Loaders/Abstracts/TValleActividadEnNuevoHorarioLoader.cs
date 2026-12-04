using System.Collections;
using Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Tiempo;
using Assets._ReusableScripts;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades.Loaders.Abstracts
{
	public abstract class TValleActividadEnNuevoHorarioLoader<T_Actividad> : TValleActividadEnOfficeLoader<T_Actividad>, ITValleActividadEnNuevoHorarioLoader, IActividadLoader where T_Actividad : TValleActividadSavedWithinTheScene
	{
		public bool flagDontChangeTime;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_dateChanged;

		bool ITValleActividadEnNuevoHorarioLoader.flagDontChangeTime
		{
			set
			{
				flagDontChangeTime = value;
			}
		}

		protected override IEnumerator LoadingInitialScences()
		{
			if (!flagDontChangeTime)
			{
				Singleton<HorariosNormalesDeEntrevistas>.instance.AvanzarTiempoHastaSiguienteEntrevista();
				while (Singleton<TiempoDeJuego>.instance.navegandoEnElTiempo)
				{
					yield return null;
				}
				m_dateChanged = true;
			}
			flagDontChangeTime = false;
			yield return base.LoadingInitialScences();
		}

		protected override ScenaTiempoDelDia GetActividadTiempoDelDia()
		{
			if (m_dateChanged)
			{
				return base.GetActividadTiempoDelDia();
			}
			Singleton<HorariosNormalesDeEntrevistas>.instance.SiguienteEntrevista(out var nextDateTime);
			return SMAGameController.GetTiempoDelDia(nextDateTime);
		}

		GameObject IActividadLoader.gameObject => base.gameObject;
	}
}
