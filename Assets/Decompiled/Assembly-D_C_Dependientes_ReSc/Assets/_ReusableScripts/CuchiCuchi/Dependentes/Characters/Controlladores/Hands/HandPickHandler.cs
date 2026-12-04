using System;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public sealed class HandPickHandler : HandPickHandlerBase
	{
		private PuppetExtraColliders m_PuppetExtraColliders;

		[Header("Male")]
		[SerializeReference]
		private Muscle m_targetMuscle;

		public Muscle targetMuscle => m_targetMuscle;

		private CreadorDeCollidersParaManos colliders => m_side switch
		{
			Side.L => m_PuppetExtraColliders.CreadorDeCollidersParaManosL, 
			Side.R => m_PuppetExtraColliders.CreadorDeCollidersParaManosR, 
			_ => throw new ArgumentOutOfRangeException(m_side.ToString()), 
		};

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuppetExtraColliders = this.GetComponentEnRoot<PuppetExtraColliders>();
			if (m_PuppetExtraColliders == null)
			{
				throw new ArgumentNullException("m_PuppetExtraColliders", "m_PuppetExtraColliders null reference.");
			}
			m_PuppetExtraColliders.stared += M_PuppetExtraColliders_stared;
		}

		private void M_PuppetExtraColliders_stared(object sender)
		{
			m_targetMuscle = m_PuppetExtraColliders.pupet.GetMuscle(m_side, Muscle.GroupCompleto.Hand);
			Transform interactionHand = m_targetMuscle.transform;
			Rigidbody rigidbody = m_targetMuscle.rigidbody;
			InitFingers();
			SetUser(interactionHand, rigidbody, colliders);
		}

		public override CreadorDeCollidersParaManos GetHandColliders()
		{
			return colliders;
		}
	}
}
