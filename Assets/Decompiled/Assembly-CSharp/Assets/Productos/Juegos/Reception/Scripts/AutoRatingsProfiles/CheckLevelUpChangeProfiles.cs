using System;
using Assets.Productos.Juegos.Reception.Scripts.Genetica.Eventos;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.AutoRatingsProfiles
{
	[Obsolete("Now on, ther will be only a single pool", true)]
	[RequireComponent(typeof(PiscinasDeEventosDeEntrevista))]
	public class CheckLevelUpChangeProfiles : CustomMonobehaviour
	{
		private PiscinasDeEventosDeEntrevista m_PiscinasDeEventosDeEntrevista;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PiscinasDeEventosDeEntrevista = GetComponent<PiscinasDeEventosDeEntrevista>();
			m_PiscinasDeEventosDeEntrevista.leveledUp += M_PiscinasDeEventosDeEntrevista_leveledUp;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_PiscinasDeEventosDeEntrevista.leveledUp -= M_PiscinasDeEventosDeEntrevista_leveledUp;
		}

		private void M_PiscinasDeEventosDeEntrevista_leveledUp(int obj)
		{
			if (obj <= 0 || obj > 10 || !Singleton<AutoRatings>.IsInScene || !Singleton<AutoRatings>.instance.AutoRatingFaltantePorConfig(obj))
			{
				return;
			}
			Singleton<ModalWindow>.instance.MostrarBajaPrioridad(delegate
			{
				ConfirmacionMiembros dialog = Singleton<ModalWindow>.instance.MostrarConfirmacion();
				dialog.SetPreguntaText("You've just gained a level. Do you wish to configure the new group's AutoRating profile?");
				dialog.noMostrarOtraVezToggle.interactable = false;
				dialog.cancelar.onClick.AddListener(delegate
				{
					Singleton<ModalWindow>.instance.Clear(dialog);
				});
				dialog.aceptar.onClick.AddListener(delegate
				{
					Singleton<ModalWindow>.instance.Clear(dialog);
					Singleton<AutoRatings>.instance.OpenEditorDeGrupos();
				});
			});
		}
	}
}
