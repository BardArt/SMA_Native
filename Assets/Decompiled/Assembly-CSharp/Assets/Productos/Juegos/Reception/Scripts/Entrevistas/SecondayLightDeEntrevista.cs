using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	[RequireComponent(typeof(LuzIntensidadModificable))]
	public sealed class SecondayLightDeEntrevista : CustomUpdatedMonobehaviourBase
	{
		private ModificadorDeFloat m_intensidadMod;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforeAnimationConstraints;

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			LuzIntensidadModificable component = GetComponent<LuzIntensidadModificable>();
			m_intensidadMod = component.modificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_intensidadMod?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			ConfiguracionDeLucesDeScena.User_Data current = Singleton<ConfiguracionDeLucesDeScena>.instance.current;
			m_intensidadMod.valor.valor = current.indoorSecondaryIntensity;
		}
	}
}
