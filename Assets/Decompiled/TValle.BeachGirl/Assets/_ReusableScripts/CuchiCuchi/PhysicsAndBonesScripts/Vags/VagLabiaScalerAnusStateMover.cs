using System;
using Assets._ReusableScripts.Bones.V2;
using Assets._ReusableScripts.Bones.V2.Abstracts;
using Assets._ReusableScripts.Bones.V2.Modificadores;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags
{
	[RequireComponent(typeof(VagLabia))]
	public class VagLabiaScalerAnusStateMover : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Config
		{
			public float distanciaCalculadaMod = 1.6f;

			public float velocityScale = 1f;

			public float velocityPosition = 0.05f;
		}

		public Config config = new Config();

		public VagHoleJointAnusStateMover.Config configCalcule = new VagHoleJointAnusStateMover.Config
		{
			distanciaDeToleranciaLocalAhips = 0.002f,
			distanciaDeReservaLocalAhips = 0f
		};

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent1 = GlobalUpdater.UpdateType.fixedUpdate2;

		private VagHole m_VagHole;

		private VagLabia m_VagLabia;

		private AnusHole m_AnusHole;

		private Transform hips;

		private bool labiaStared;

		private Vector3 m_backPointOutInitialPositionFromVagRoot;

		private Vector3 m_initialLocalPosition;

		private SmoothFloats smooth = new SmoothFloats(15);

		private ModificadorDeFloat m_yScalaMod;

		public sealed override int updateEvent1Index => (int)m_UpdateEvent1;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_VagLabia = GetComponent<VagLabia>();
			m_VagHole = this.GetComponentEnRoot<VagHole>();
			m_AnusHole = this.GetComponentEnRoot<AnusHole>();
			Animator componentEnRoot = this.GetComponentEnRoot<Animator>();
			hips = componentEnRoot.GetBoneTransform(HumanBodyBones.Hips);
			if (m_AnusHole == null)
			{
				throw new ArgumentNullException("m_AnusHole", "m_AnusHole null reference.");
			}
			if (hips == null)
			{
				throw new ArgumentNullException("hips", "hips null reference.");
			}
			if (!m_VagLabia.isStared)
			{
				m_VagLabia.stared += M_VagLabia_stared;
			}
			else
			{
				M_VagLabia_stared(m_VagLabia);
			}
			m_initialLocalPosition = base.transform.localPosition;
		}

		private void M_VagLabia_stared(object obj)
		{
			labiaStared = true;
			m_backPointOutInitialPositionFromVagRoot = m_VagHole.vagRoot.InverseTransformPoint(m_VagLabia.backPoint.joint.transform.position);
			ModificableDeScalaLocalDeBone modificableDeScalaLocal = this.GetComponentNotNull<BaseBone, BoneHijo>().modificableDeScalaLocal;
			if (modificableDeScalaLocal == null)
			{
				throw new ArgumentNullException("modificableDeScala", "modificableDeScala null reference.");
			}
			m_yScalaMod = modificableDeScalaLocal.y.modificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_yScalaMod?.TryRemoverDeOwner();
			m_yScalaMod = null;
		}

		public sealed override void OnUpdateEvent1()
		{
			if (!labiaStared)
			{
				return;
			}
			ResolverScala(out var _, out var diferecnciaGlobal);
			Vector3 vector = Vector3.zero;
			try
			{
				if (!(diferecnciaGlobal <= 0f))
				{
					vector = base.transform.InverseTransformDirection(-base.transform.up * diferecnciaGlobal * 0.5f * config.distanciaCalculadaMod);
				}
			}
			finally
			{
				base.transform.localPosition = Vector3.MoveTowards(base.transform.localPosition, m_initialLocalPosition + vector, Time.fixedDeltaTime * config.velocityPosition);
			}
		}

		private void ResolverScala(out float yScaleResult, out float diferecnciaGlobal)
		{
			yScaleResult = 1f;
			Vector3 vector = m_VagHole.vagRoot.TransformPoint(m_backPointOutInitialPositionFromVagRoot);
			try
			{
				diferecnciaGlobal = VagHoleJointAnusStateMover.CalcularDiferenciaGlobal(configCalcule, m_AnusHole, vector, hips, smooth);
				if (!(diferecnciaGlobal <= 0f))
				{
					float magnitude = (vector - m_VagHole.clitBaseTransform.position).magnitude;
					float num = Mathf.Max(0f, magnitude - diferecnciaGlobal) / magnitude;
					if (!(num >= 1f))
					{
						num = Mathf.Clamp(num, 0.333f, 1f);
						yScaleResult = num;
					}
				}
			}
			finally
			{
				m_yScalaMod.valor.valor = Mathf.MoveTowards(m_yScalaMod.valor.valor, yScaleResult, Time.fixedDeltaTime * config.velocityScale);
			}
		}
	}
}
