using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public class FemaleHandPickHandlerDeInteraccionExterna : HandPickHandlerDeInteraccionExterna
	{
		[ReadOnlyUI]
		[SerializeField]
		private HandHitSkin m_CurrentHandUser;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			InitFingers();
		}

		protected override void OnAddedToUser(IInteraccionesDeCharacter character)
		{
			FemaleSkins componentEnRoot = character.character.GetComponentEnRoot<FemaleSkins>();
			switch (m_side)
			{
			case Side.L:
				m_CurrentHandUser = componentEnRoot.hitSkins.partes.manos.l;
				break;
			case Side.R:
				m_CurrentHandUser = componentEnRoot.hitSkins.partes.manos.r;
				break;
			default:
				throw new ArgumentOutOfRangeException(m_side.ToString());
			}
			SetUser(m_CurrentHandUser.boneTarget, m_CurrentHandUser.rigid, m_CurrentHandUser.credorDeColliders);
		}

		protected override void OnRemovingFromUser(IInteraccionesDeCharacter character)
		{
		}

		protected override void OnRemovedFromUser(IInteraccionesDeCharacter character)
		{
			ClearUser();
		}

		public override CreadorDeCollidersParaManos GetHandColliders()
		{
			return m_CurrentHandUser.credorDeColliders;
		}
	}
}
