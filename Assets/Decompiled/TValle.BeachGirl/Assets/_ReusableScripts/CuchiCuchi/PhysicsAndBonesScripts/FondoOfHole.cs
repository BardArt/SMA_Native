using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[Obsolete("", true)]
	public class FondoOfHole : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Configuracion
		{
			public LayerMask penisLayer = -1;

			[NonSerialized]
			[Obsolete]
			public PhysicsMaterial material;

			[NonSerialized]
			[Obsolete]
			public float maxDepenetrationVelocity = 1E+32f;
		}

		public const float anchoFondo = 0.005f;

		public Configuracion configuracion = new Configuracion();

		[ReadOnlyUI]
		[SerializeField]
		private Circular8BoneChain m_hole;

		[ReadOnlyUI]
		[SerializeField]
		private float m_extraSize;

		private Collider[] m_resultTemp = new Collider[100];

		private HashSet<PenisPart> m_filtrados = new HashSet<PenisPart>();

		private SphereCollider m_Trigger;

		public void Arrancar(Circular8BoneChain hole, float extraSize = 0f)
		{
			m_hole = hole;
			m_extraSize = extraSize;
			float aperturaLocalInternals = m_hole.estadoDePuntos.iniciales.aperturaLocalInternals;
			m_Trigger = base.gameObject.AddComponent<SphereCollider>();
			m_Trigger.isTrigger = true;
			m_Trigger.radius = aperturaLocalInternals * 0.5f;
		}

		public void CheckPartesEnFondo()
		{
			int num = 0;
			try
			{
				float maxValue = m_hole.estadoDePuntos.globalActual.maxValue;
				num = Physics.OverlapBoxNonAlloc(base.transform.position, new Vector3((maxValue + m_extraSize) * 0.5f, (maxValue + m_extraSize) * 0.5f, 0.0025f), m_resultTemp, base.transform.rotation, configuracion.penisLayer, QueryTriggerInteraction.Ignore);
				ExtendedMonoBehaviour.FiltrarOverlapEnRigidbody(m_resultTemp, m_filtrados, num);
			}
			finally
			{
				Array.Clear(m_resultTemp, 0, num);
				m_filtrados.Clear();
			}
		}
	}
}
