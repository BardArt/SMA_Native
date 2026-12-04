using System;
using System.Collections;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Hands
{
	public class HandDamperChangeOnPenetrationBoca : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float armsDamperModAtPenetrating = 3f;

			public float handsDamperModAtPenetrating = 3f;

			public float handsMinPinAtPenetrating = 1f;

			public float armsMinPinAtPenetrating = 1f;

			public float armsInVelocity = 2f;

			public float armsOutVelocity = 2f;

			public float handsInVelocity = 5f;

			public float handsOutVelocity = 5f;
		}

		public bool isUsingFinger;

		public bool isPenetrating;

		public Config config = new Config();

		private PuppetMusclePropMods m_PuppetMusclePropMods;

		[SerializeField]
		private ModificadorDeFloat m_damperMinHand;

		[SerializeField]
		private ModificadorDeFloat m_damperMinForeArm;

		[SerializeField]
		private ModificadorDeFloat m_damperMinArm;

		[SerializeField]
		private ModificadorDeFloat m_pinMinHand;

		[SerializeField]
		private ModificadorDeFloat m_pinMinForeArm;

		[SerializeField]
		private ModificadorDeFloat m_pinMinArm;

		private HandControllerV2 m_handController;

		private FingerPhyscisController m_FingerPhyscisController;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.update1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			m_FingerPhyscisController = this.GetComponentEnRoot<FingerPhyscisController>();
			while (m_FingerPhyscisController == null)
			{
				yield return null;
				m_FingerPhyscisController = this.GetComponentEnRoot<FingerPhyscisController>();
			}
			if (m_FingerPhyscisController == null)
			{
				throw new ArgumentNullException("m_FingerPhyscisController", "m_FingerPhyscisController null reference.");
			}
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
			m_damperMinHand = propModificables3.valoresMinimos.muscleDamper.ObtenerModificadorNotNull(this);
			m_damperMinForeArm = propModificables2.valoresMinimos.muscleDamper.ObtenerModificadorNotNull(this);
			m_damperMinArm = propModificables.valoresMinimos.muscleDamper.ObtenerModificadorNotNull(this);
			m_pinMinHand = propModificables3.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			m_pinMinForeArm = propModificables2.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			m_pinMinArm = propModificables.valoresMinimos.pinWeight.ObtenerModificadorNotNull(this);
			while (!m_FingerPhyscisController.finger.isStared)
			{
				yield return null;
			}
			m_FingerPhyscisController.finger.stayed += Finger_stayed;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_damperMinHand?.TryRemoverDeOwner();
			m_damperMinForeArm?.TryRemoverDeOwner();
			m_damperMinArm?.TryRemoverDeOwner();
			m_pinMinHand?.TryRemoverDeOwner();
			m_pinMinForeArm?.TryRemoverDeOwner();
			m_pinMinArm?.TryRemoverDeOwner();
			if (m_FingerPhyscisController?.finger != null)
			{
				m_FingerPhyscisController.finger.stayed -= Finger_stayed;
			}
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
					num = (isPenetrating ? 1 : 0);
					if (num != 0)
					{
						num2 = config.armsDamperModAtPenetrating;
						goto IL_003a;
					}
				}
				else
				{
					num = 0;
				}
				num2 = 0f;
				goto IL_003a;
				IL_003a:
				float target = num2;
				float target2 = ((num != 0) ? config.handsDamperModAtPenetrating : 0f);
				float target3 = ((num != 0) ? config.armsMinPinAtPenetrating : 0f);
				float target4 = ((num != 0) ? config.handsMinPinAtPenetrating : 0f);
				float num3 = ((num != 0) ? config.armsInVelocity : config.armsOutVelocity);
				float num4 = ((num != 0) ? config.handsInVelocity : config.handsOutVelocity);
				m_damperMinArm.valor.valor = Mathf.MoveTowards(m_damperMinArm.valor.valor, target, Time.deltaTime * num3);
				m_damperMinForeArm.valor.valor = Mathf.MoveTowards(m_damperMinForeArm.valor.valor, target, Time.deltaTime * num3);
				m_damperMinHand.valor.valor = Mathf.MoveTowards(m_damperMinHand.valor.valor, target2, Time.deltaTime * num4);
				m_pinMinArm.valor.valor = Mathf.MoveTowards(m_pinMinArm.valor.valor, target3, Time.deltaTime * num3);
				m_pinMinForeArm.valor.valor = Mathf.MoveTowards(m_pinMinForeArm.valor.valor, target3, Time.deltaTime * num3);
				m_pinMinHand.valor.valor = Mathf.MoveTowards(m_pinMinHand.valor.valor, target4, Time.deltaTime * num4);
			}
			finally
			{
				isPenetrating = false;
			}
		}

		private void Finger_stayed(IPeneConPartes pene, BoneStretchedChain hole)
		{
			if (hole is IBocaHole)
			{
				isPenetrating = true;
			}
		}
	}
}
