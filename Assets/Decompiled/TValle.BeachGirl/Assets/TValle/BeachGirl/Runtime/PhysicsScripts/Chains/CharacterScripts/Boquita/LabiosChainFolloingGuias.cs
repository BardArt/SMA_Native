using System;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	[RequireComponent(typeof(LabiosChain))]
	public class LabiosChainFolloingGuias : CustomUpdatedMonobehaviourBase
	{
		public bool updateLabioPoints = true;

		public bool updateLabioToLabioPoints = true;

		[NonSerialized]
		private bool alwaysUpdate = true;

		public Vector3 localRotationOffset;

		public Vector3 localFromBocaPositionOffset;

		private Vector3 m_lastLocalRotationOffset;

		private Vector3 m_LocalFromBocaPositionOffset;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_worldPositionOffset;

		public bool updateLabioToLabioPointsRelative = true;

		private BocaHole m_BocaHole;

		private LabiosChain m_LabiosChain;

		private CollecionDeGuiasSlaveChildOf m_guias;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.beforeFixedUpdates3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LabiosChain = GetComponent<LabiosChain>();
			m_BocaHole = GetComponentInChildren<BocaHole>();
			if (m_BocaHole == null)
			{
				throw new ArgumentNullException("m_BocaHole", "m_BocaHole null reference.");
			}
			if (!m_LabiosChain.isStared)
			{
				SetManualStart();
				m_LabiosChain.stared += M_LabiosChain_stared;
			}
		}

		private void M_LabiosChain_stared(object sender)
		{
			ManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_LabiosChain.jointsFixed += M_LabiosChain_jointsFixed;
			Animator bodyAnimator = this.GetRoot().bodyAnimator;
			Renderer renderer = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerRenderer(bodyAnimator, MapaSingleton<MapaSingletonDeMainSkins>.instance.body);
			m_guias = renderer.GetComponentInChildren<CollecionDeGuiasSlaveChildOf>();
			if (m_guias == null)
			{
				throw new ArgumentNullException("m_guias", "m_guias null reference.");
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_LabiosChain)
			{
				m_LabiosChain.jointsFixed -= M_LabiosChain_jointsFixed;
			}
		}

		public void UpdatePointsTarget()
		{
			bool force = alwaysUpdate || !ExtendedMonoBehaviour.AlmostEqual(m_lastLocalRotationOffset, localRotationOffset, 0.01f) || !ExtendedMonoBehaviour.AlmostEqual(m_LocalFromBocaPositionOffset, localFromBocaPositionOffset);
			m_lastLocalRotationOffset = localRotationOffset;
			m_LocalFromBocaPositionOffset = localFromBocaPositionOffset;
			m_worldPositionOffset = m_BocaHole.entradaTransform.TransformPoint(m_LocalFromBocaPositionOffset) - m_BocaHole.entradaTransform.position;
			if (updateLabioPoints)
			{
				MapaSingletonDeFemaleBones instance = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
				UpdatePointsTarget(instance.LabioOutUp, instance.LabioInUp, force);
				UpdatePointsTarget(instance.LabioOutUp_L, instance.LabioInUp_L, force);
				UpdatePointsTarget(instance.LabioOutSide_L, instance.LabioInSide_L, force);
				UpdatePointsTarget(instance.LabioOutDown_L, instance.LabioInDown_L, force);
				UpdatePointsTarget(instance.LabioOutDown, instance.LabioInDown, force);
				UpdatePointsTarget(instance.LabioOutDown_R, instance.LabioInDown_R, force);
				UpdatePointsTarget(instance.LabioOutSide_R, instance.LabioInSide_R, force);
				UpdatePointsTarget(instance.LabioOutUp_R, instance.LabioInUp_R, force);
			}
			if (updateLabioToLabioPoints && m_LabiosChain.usandoLabioToLabio)
			{
				for (int i = 0; i < m_LabiosChain.labioToLabios.Count; i++)
				{
					UpdateLabioToLabioTarget(m_LabiosChain.labioToLabios[i], force);
				}
			}
		}

		private void UpdatePointsTarget(string puntoName, string guiaName, bool force)
		{
			if (!m_guias.guiasPorNombreDeSlave.TryGetValue(guiaName, out var value))
			{
				throw new InvalidOperationException();
			}
			Transform transform = (Transform)value;
			if (!m_LabiosChain.indexDePuntoNombre.TryGetValue(puntoName, out var value2))
			{
				throw new InvalidOperationException();
			}
			m_LabiosChain.puntos[value2].SetTarget(transform.position + m_worldPositionOffset, transform.rotation, localRotationOffset);
		}

		private void UpdateLabioToLabioTarget(LabioToLabioJoint labioToLabio, bool force)
		{
			string key = labioToLabio.target.scalerBone.name;
			if (!m_guias.guiasPorNombreDeSlave.TryGetValue(key, out var value))
			{
				throw new InvalidOperationException();
			}
			Transform transform = (Transform)value;
			if (updateLabioToLabioPointsRelative)
			{
				string key2 = labioToLabio.self.scalerBone.name;
				if (!m_guias.guiasPorNombreDeSlave.TryGetValue(key2, out var value2))
				{
					throw new InvalidOperationException();
				}
				Transform transform2 = (Transform)value2;
				if (Application.isEditor && transform2 == transform)
				{
					throw new InvalidOperationException();
				}
				Vector3 position = transform2.InverseTransformPoint(transform.position);
				Vector3 vector = labioToLabio.jointTransform.TransformPoint(position);
				labioToLabio.SetTarget(vector + m_worldPositionOffset);
			}
			else
			{
				labioToLabio.SetTarget(transform.position + m_worldPositionOffset);
			}
		}

		private void M_LabiosChain_jointsFixed(LinearBoneChain<LabioPoint, LabioPoint.Configuracion> obj)
		{
			UpdatePointsTarget();
		}

		public override void OnUpdateEvent1()
		{
			UpdatePointsTarget();
		}
	}
}
