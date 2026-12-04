using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using com.ootii.Input;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ootii.Inputs
{
	public class UnityInputSourceEmulable : CustomUpdatedMonobehaviourBase, IEmulableMovementInputs
	{
		private TvalleUnityInputSource m_UnityInputSource;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public ModificableDeFloat xValorPromedio => Singleton<PlayerInputProxy>.instance.emulables.xValorPromedio;

		public ModificableDeFloat yValorPromedio
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public ModificableDeFloat zValorPromedio => Singleton<PlayerInputProxy>.instance.emulables.zValorPromedio;

		public ModificableDeBool isGoingFaster => Singleton<PlayerInputProxy>.instance.emulables.isGoingFaster;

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
			m_UnityInputSource.emulatedXMovement = Mathf.Clamp(xValorPromedio.PromediarSinValor(), -1f, 1f);
			m_UnityInputSource.emulatedYMovement = Mathf.Clamp(zValorPromedio.PromediarSinValor(), -1f, 1f);
			m_UnityInputSource.emulatedIsGoingFaster = isGoingFaster.Or(valor: false);
		}
	}
}
