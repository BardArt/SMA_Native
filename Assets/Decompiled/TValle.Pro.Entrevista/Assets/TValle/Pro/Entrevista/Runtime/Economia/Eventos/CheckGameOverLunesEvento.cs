using System;
using System.Linq;
using Assets.Productos.Juegos.Reception.Scripts.TimepoEventosDeJuego;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Tiempo;
using Assets._ReusableScripts.UI;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Eventos
{
	public class CheckGameOverLunesEvento : CustomMonobehaviour
	{
		public bool activado = true;

		[SerializeField]
		private ModificadorDeBool m_playerInputEnabled;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Singleton<HorariosNormalesDeEntrevistas>.instance.eventosDeEntrevistas.FirstOrDefault((EventoDiarioHorario e) => e.id == "MondayMorning").stared += Evento_stared;
			m_playerInputEnabled = Singleton<PlayerInputProxy>.instance.activoModificableOverallAND.ObtenerModificadorNotNull(this);
		}

		private void Evento_stared(Evento obj)
		{
			if (!activado)
			{
				Debug.Log("****Monday Check GameOver Event Not Activated", this);
				return;
			}
			try
			{
				if (CharacterWallet.Leer(Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid().ToString()) < 0f)
				{
					Singleton<GameOverPanel>.instance.ChangeState(show: true);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}
}
