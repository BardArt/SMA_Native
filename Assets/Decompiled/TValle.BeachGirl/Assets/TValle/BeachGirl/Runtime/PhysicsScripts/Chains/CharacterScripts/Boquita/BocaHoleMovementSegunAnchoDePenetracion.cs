using System;
using Assets.TValle.BeachGirl.Runtime.Constraints.Bocas;
using Assets.TValle.SystemasConstraints.RunTime.ChildOfConstraints.Implementation.Constraints;
using Assets._ReusableScripts.CuchiCuchi.ConstraintsScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	[RequireComponent(typeof(AperturaDeBocaSegunAnchoDePenetracion))]
	public class BocaHoleMovementSegunAnchoDePenetracion : CustomMonobehaviour
	{
		private AperturaDeBocaSegunAnchoDePenetracion m_AperturaDeBocaSegunAnchoDePenetracion;

		private LabiosJawConstraintsAdder m_LabiosJawConstraintsAdder;

		private BocaHole m_hole;

		[SerializeField]
		[ReadOnlyUI]
		private float m_currentWeight;

		private float m_defaultWeight;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_AperturaDeBocaSegunAnchoDePenetracion = GetComponent<AperturaDeBocaSegunAnchoDePenetracion>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_hole = GetComponentInChildren<BocaHole>();
			if (m_hole == null)
			{
				throw new ArgumentNullException("m_hole", "m_hole null reference.");
			}
			m_LabiosJawConstraintsAdder = this.GetComponentEnRoot<LabiosJawConstraintsAdder>();
			if (m_LabiosJawConstraintsAdder == null)
			{
				throw new ArgumentNullException("m_LabiosJawConstraintsAdder", "m_LabiosJawConstraintsAdder null reference.");
			}
			if (!m_LabiosJawConstraintsAdder.areConstraintsAdded)
			{
				m_LabiosJawConstraintsAdder.constraintsAdded += M_LabiosJawConstraintsAdder_constraintsAdded;
			}
			else
			{
				M_LabiosJawConstraintsAdder_constraintsAdded(m_LabiosJawConstraintsAdder);
			}
		}

		private void M_LabiosJawConstraintsAdder_constraintsAdded(ConstraintsAdder obj)
		{
			m_defaultWeight = m_LabiosJawConstraintsAdder.inner.config.weight;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_AperturaDeBocaSegunAnchoDePenetracion.updated += M_AperturaDeBocaSegunAnchoDePenetracion_updated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if ((bool)m_AperturaDeBocaSegunAnchoDePenetracion)
			{
				m_AperturaDeBocaSegunAnchoDePenetracion.updated -= M_AperturaDeBocaSegunAnchoDePenetracion_updated;
			}
		}

		private void M_AperturaDeBocaSegunAnchoDePenetracion_updated(AperturaDeBocaSegunAnchoDePenetracion obj)
		{
			if (m_LabiosJawConstraintsAdder.areConstraintsAdded && m_hole.isStared)
			{
				ChildOfMainUserForSkeletonProxyBone inner = m_LabiosJawConstraintsAdder.inner;
				float weight = inner.config.weight;
				float maxLimpiaLocalHole = m_hole.estadoDePuntos.actualLocal.maxLimpiaLocalHole;
				float x = m_AperturaDeBocaSegunAnchoDePenetracion.controladorDeJaw.controlladorAngles.x;
				float currentJawAngleFromWalls = m_AperturaDeBocaSegunAnchoDePenetracion.currentJawAngleFromWalls;
				float num = 0f;
				if (currentJawAngleFromWalls > 0f)
				{
					num = maxLimpiaLocalHole * x / currentJawAngleFromWalls;
				}
				float value = 0f;
				if (num > 0f)
				{
					value = maxLimpiaLocalHole * 0.5f / num;
				}
				value = Mathf.Clamp(value, m_defaultWeight, 1f);
				m_currentWeight = (inner.config.weight = value);
				if (weight != inner.config.weight)
				{
					inner.flagUpdateConfig = true;
				}
			}
		}
	}
}
