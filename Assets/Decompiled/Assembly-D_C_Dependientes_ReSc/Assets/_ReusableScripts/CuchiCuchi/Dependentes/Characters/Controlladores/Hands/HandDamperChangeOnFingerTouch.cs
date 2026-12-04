using System;
using Assets.TValle.BeachGirl.Runtime.Skins;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.PhysicsScripts;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public class HandDamperChangeOnFingerTouch : CustomUpdatedMonobehaviourBase, ISkinOnCollisionStayListiner
	{
		[Serializable]
		public class Config
		{
			public float armsDamperModAtTouching = 5f;

			public float handsDamperModAtTouching = 10f;

			public float armsInVelocity = 5f;

			public float armsOutVelocity = 5f;

			public float handsInVelocity = 10f;

			public float handsOutVelocity = 10f;
		}

		public bool isUsingFinger;

		public bool isTouching;

		public Config config = new Config();

		private PuppetMusclePropMods m_PuppetMusclePropMods;

		[SerializeField]
		private ModificadorDeFloat m_damperModHand;

		[SerializeField]
		private ModificadorDeFloat m_damperModForeArm;

		[SerializeField]
		private ModificadorDeFloat m_damperModArm;

		private HandControllerV2 m_handController;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_handController = this.GetComponentEnRoot<HandControllerV2>();
			if (m_handController == null)
			{
				throw new ArgumentNullException("m_handController", "m_handController null reference.");
			}
			PuppetMaster componentEnRoot = this.GetComponentEnRoot<PuppetMaster>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("puppet", "puppet null reference.");
			}
			m_PuppetMusclePropMods = this.GetComponentEnRoot<PuppetMusclePropMods>();
			if (m_PuppetMusclePropMods == null)
			{
				throw new ArgumentNullException("m_PuppetMusclePropMods", "m_PuppetMusclePropMods null reference.");
			}
			PuppetMusclePropMods.PropModificables propModificables = m_PuppetMusclePropMods.Obtener(componentEnRoot.GetMuscle(HumanBodyBones.RightUpperArm));
			PuppetMusclePropMods.PropModificables propModificables2 = m_PuppetMusclePropMods.Obtener(componentEnRoot.GetMuscle(HumanBodyBones.RightLowerArm));
			PuppetMusclePropMods.PropModificables propModificables3 = m_PuppetMusclePropMods.Obtener(componentEnRoot.GetMuscle(HumanBodyBones.RightHand));
			m_damperModHand = propModificables3.modificables.muscleDamper.ObtenerModificadorNotNull(this);
			m_damperModForeArm = propModificables2.modificables.muscleDamper.ObtenerModificadorNotNull(this);
			m_damperModArm = propModificables.modificables.muscleDamper.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_damperModHand?.TryRemoverDeOwner();
			m_damperModForeArm?.TryRemoverDeOwner();
			m_damperModArm?.TryRemoverDeOwner();
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				isUsingFinger = m_handController.tipoDePose == HandTipoDePose.finger;
				int num;
				float num2;
				if (isUsingFinger)
				{
					num = (isTouching ? 1 : 0);
					if (num != 0)
					{
						num2 = config.armsDamperModAtTouching;
						goto IL_003a;
					}
				}
				else
				{
					num = 0;
				}
				num2 = 1f;
				goto IL_003a;
				IL_003a:
				float target = num2;
				float target2 = ((num != 0) ? config.handsDamperModAtTouching : 1f);
				float num3 = ((num != 0) ? config.armsInVelocity : config.armsOutVelocity);
				float num4 = ((num != 0) ? config.handsInVelocity : config.handsOutVelocity);
				m_damperModArm.valor.valor = Mathf.MoveTowards(m_damperModArm.valor.valor, target, Time.deltaTime * num3);
				m_damperModForeArm.valor.valor = Mathf.MoveTowards(m_damperModForeArm.valor.valor, target, Time.deltaTime * num3);
				m_damperModHand.valor.valor = Mathf.MoveTowards(m_damperModHand.valor.valor, target2, Time.deltaTime * num4);
			}
			finally
			{
				isTouching = false;
			}
		}

		void ISkinOnCollisionStayListiner.OnStay(ColisionBasicaV2 collision, Skin sender)
		{
			isTouching = true;
		}
	}
}
