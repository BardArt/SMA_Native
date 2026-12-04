using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(VagHoleJoint))]
	public class VagHoleJointAnusStateMover : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float distanciaEntreVagYAnusMod = 1f;

			public float distanciaDeAperturaDeAnusMod = 1f;

			public float distanciaResultadoMod = 1f;

			public float distanciaDeReservaLocalAhips = 0.017f;

			public float distanciaDeToleranciaLocalAhips;
		}

		private bool m_esValid;

		public Config config = new Config();

		private VagHoleJoint m_VagHoleJoint;

		private AnusHole m_AnusHole;

		private Transform hips;

		private SmoothFloats smooth = new SmoothFloats(10);

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_VagHoleJoint = GetComponent<VagHoleJoint>();
			m_AnusHole = this.GetComponentEnRoot<AnusHole>();
			Animator componentEnRoot = this.GetComponentEnRoot<Animator>();
			if (componentEnRoot != null)
			{
				hips = componentEnRoot.GetBoneTransform(HumanBodyBones.Hips);
				if (m_AnusHole == null)
				{
					throw new ArgumentNullException("m_AnusHole", "m_AnusHole null reference.");
				}
				if (hips == null)
				{
					throw new ArgumentNullException("hips", "hips null reference.");
				}
				m_esValid = true;
			}
			else
			{
				m_esValid = false;
			}
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_esValid)
			{
				m_VagHoleJoint.updating += M_VagHoleJoint_updating;
			}
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_VagHoleJoint != null)
			{
				m_VagHoleJoint.updating -= M_VagHoleJoint_updating;
			}
		}

		private void M_VagHoleJoint_updating(VagHoleJoint sender, VagHoleJoint.UpdatingArg args)
		{
			if (m_esValid)
			{
				args.distanciaGlobalAgregada += CalcularDiferenciaGlobal(config, m_AnusHole, sender.posicionGlobalInicial, hips, smooth);
			}
		}

		public static float CalcularDiferenciaGlobal(Config config, AnusHole m_AnusHole, Vector3 posicionGlobalA, Transform hips, SmoothFloats smooth = null)
		{
			if (m_AnusHole.estadoDePuntos.actualLocal.maxLimpiaLocalHole <= 0.0001f)
			{
				return 0f;
			}
			float num = m_AnusHole.estadoDePuntos.globalActual.maxValue;
			if (smooth != null)
			{
				smooth.Add(num);
				num = smooth.suavizado;
			}
			Vector3 position = m_AnusHole.transform.position;
			float num2 = (posicionGlobalA - position).magnitude * config.distanciaEntreVagYAnusMod;
			float num3 = num * config.distanciaDeAperturaDeAnusMod * 0.5f;
			float z = hips.lossyScale.z;
			float num4 = z * config.distanciaDeReservaLocalAhips;
			float num5 = z * config.distanciaDeToleranciaLocalAhips;
			if (num2 + num5 >= num3 + num4)
			{
				return 0f;
			}
			return (num3 + num4 - (num2 + num5)) * config.distanciaResultadoMod;
		}
	}
}
