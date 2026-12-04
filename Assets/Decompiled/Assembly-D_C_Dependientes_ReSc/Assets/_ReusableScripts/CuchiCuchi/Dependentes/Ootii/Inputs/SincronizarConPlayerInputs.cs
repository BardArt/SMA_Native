using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using com.ootii.Input;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii.Inputs
{
	public class SincronizarConPlayerInputs : CustomUpdatedMonobehaviourBase
	{
		public bool sincronizarMovement = true;

		public bool sincronizarView = true;

		private TvalleUnityInputSource m_UnityInputSource;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_UnityInputSource = GetComponent<TvalleUnityInputSource>();
			if (m_UnityInputSource == null)
			{
				throw new ArgumentNullException("m_UnityInputSource", "m_UnityInputSource null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			if (sincronizarMovement)
			{
				m_UnityInputSource.IsMovementEnabled = Singleton<PlayerInputProxy>.instance.movementActivado;
			}
			if (sincronizarView)
			{
				m_UnityInputSource.IsViewEnabled = Singleton<PlayerInputProxy>.instance.viewActivado;
			}
			ConfiguracionGeneralDeInputs.Axis2D viewMovement = Singleton<ConfiguracionGeneralDeInputs>.instance.viewMovement;
			float num = (viewMovement.active ? viewMovement.sensivilidadGeneral : 0f);
			num *= (float)((!viewMovement.inverted) ? 1 : (-1));
			m_UnityInputSource.ViewXMod = num * viewMovement.sensivilidadX;
			m_UnityInputSource.ViewYMod = num * viewMovement.sensivilidadY;
		}
	}
}
