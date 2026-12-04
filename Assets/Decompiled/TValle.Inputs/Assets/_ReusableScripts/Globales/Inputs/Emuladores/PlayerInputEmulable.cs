using System;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Inputs.Emuladores
{
	[RequireComponent(typeof(PlayerInputProxy))]
	public class PlayerInputEmulable : CustomUpdatedMonobehaviourBase, IEmulableMovementInputs
	{
		[SerializeField]
		private ModificableDeFloat m_xValorPromedio = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeFloat m_zValorPromedio = new ModificableDeFloat(0f);

		[SerializeField]
		private ModificableDeBool m_isGoingFaster = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: false);

		private PlayerInputProxy m_PlayerInputProxy;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		public ModificableDeFloat xValorPromedio => m_xValorPromedio;

		public ModificableDeFloat yValorPromedio
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		public ModificableDeFloat zValorPromedio => m_zValorPromedio;

		public ModificableDeBool isGoingFaster => m_isGoingFaster;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PlayerInputProxy = GetComponent<PlayerInputProxy>();
			if (m_PlayerInputProxy == null)
			{
				throw new ArgumentNullException("m_PlayerInputProxy", "m_PlayerInputProxy null reference.");
			}
		}

		public override void OnUpdateEvent1()
		{
			m_PlayerInputProxy.characterMovement.emulatedXAxis = Mathf.Clamp(xValorPromedio.PromediarSinValor(), -1f, 1f);
			m_PlayerInputProxy.characterMovement.emulatedYAxis = Mathf.Clamp(zValorPromedio.PromediarSinValor(), -1f, 1f);
			m_PlayerInputProxy.characterMovement.emulatedGoingFaster = isGoingFaster.Or(valor: false);
		}
	}
}
