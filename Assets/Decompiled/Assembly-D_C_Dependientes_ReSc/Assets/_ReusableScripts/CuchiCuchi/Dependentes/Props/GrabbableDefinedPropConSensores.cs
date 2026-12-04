using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Props
{
	public class GrabbableDefinedPropConSensores : GrabbableDefinedProp, IGrabablePropConSensores, IGrabableProp
	{
		private (Transform sensorTransform, float sensorWorldRadius)[] m_sensoresData;

		[Header("Sensores")]
		[SerializeField]
		private EmulatedSphereTrigger[] m_sensores = new EmulatedSphereTrigger[0];

		[SerializeField]
		private bool m_sensoresLinked;

		public bool propEstaActivo
		{
			get
			{
				if (base.estado != GrabbablePropEstado.Grabbed)
				{
					return base.estado == GrabbablePropEstado.NotGrabbedButActivated;
				}
				return true;
			}
		}

		public IReadOnlyList<(Transform sensorTransform, float sensorWorldRadius)> sensorsData => m_sensoresData;

		public bool linkedSensors => m_sensoresLinked;

		public event Action<EmulatedSphereTrigger[], GrabbableDefinedPropConSensores> updatingSensoresData;

		public void UpdateSensorsData()
		{
			this.updatingSensoresData?.Invoke(m_sensores, this);
			if (m_sensoresData == null || m_sensoresData.Length != m_sensores.Length)
			{
				m_sensoresData = new(Transform, float)[m_sensores.Length];
			}
			float num = m_root.lossyScale.Escala();
			for (int i = 0; i < m_sensores.Length; i++)
			{
				EmulatedSphereTrigger emulatedSphereTrigger = m_sensores[i];
				m_sensoresData[i] = (sensorTransform: emulatedSphereTrigger.transform, sensorWorldRadius: emulatedSphereTrigger.radius * num);
			}
		}
	}
}
