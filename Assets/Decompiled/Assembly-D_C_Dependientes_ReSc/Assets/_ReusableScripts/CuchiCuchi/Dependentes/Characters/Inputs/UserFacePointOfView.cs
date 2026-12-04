using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Inputs
{
	[RequireComponent(typeof(CharacterRotationMode))]
	public sealed class UserFacePointOfView : CustomUpdatedMonobehaviourBase
	{
		private CharacterRotationMode m_CharacterRotationMode;

		public override int updateEvent1Index => 0;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_CharacterRotationMode = GetComponent<CharacterRotationMode>();
		}

		public override void OnUpdateEvent1()
		{
			if (Singleton<PlayerInputProxy>.instance.characterMovement.facingPointOfView)
			{
				m_CharacterRotationMode.modo = CharacterRotationMode.Modo.bodyRotation;
			}
			else
			{
				m_CharacterRotationMode.modo = CharacterRotationMode.Modo.headRotation;
			}
		}
	}
}
