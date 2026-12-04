using System;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas
{
	[RequireComponent(typeof(LuzIntensidadModificable))]
	public sealed class SpotLightDeEntrevista : CustomUpdatedMonobehaviourBase
	{
		public float rotationVelocity = 50f;

		private ModificadorDeFloat m_intensidadMod;

		private Quaternion m_defaultRotation;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforeAnimationConstraints;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_defaultRotation = base.transform.rotation;
		}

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
			m_intensidadMod.valor.valor = current.indoorPrimariaIntensity;
			if (current.spotMode == ConfiguracionDeLucesDeScena.ModoDeLuz.statica)
			{
				base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, m_defaultRotation, Time.deltaTime * rotationVelocity);
				return;
			}
			AnimatorCharacter animatorCharacter = TargetChar.current as AnimatorCharacter;
			if (!(animatorCharacter == null))
			{
				Transform transform = current.spotModeFolloing switch
				{
					ConfiguracionDeLucesDeScena.ModoDeSeguimiento.face => animatorCharacter.bones.head.transform, 
					ConfiguracionDeLucesDeScena.ModoDeSeguimiento.chest => animatorCharacter.bones.chest.transform, 
					ConfiguracionDeLucesDeScena.ModoDeSeguimiento.hips => animatorCharacter.bones.hips.transform, 
					_ => throw new ArgumentOutOfRangeException(current.spotModeFolloing.ToString()), 
				};
				base.transform.rotation = Quaternion.RotateTowards(base.transform.rotation, Quaternion.LookRotation(transform.position - base.transform.position), Time.deltaTime * rotationVelocity);
			}
		}
	}
}
