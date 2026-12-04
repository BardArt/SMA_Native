using System;
using UnityEngine;

namespace Assets._ReusableScripts.PhysicsScripts
{
	[RequireComponent(typeof(Rigidbody))]
	public class ManualCollisionBody : AplicableBehaviour
	{
		[Serializable]
		public class Configuracion
		{
			public float otherMassAfectacionOnVel;

			public float accMod = 1f;

			public float velMod = 1f;

			public float registrarVelocidadesPorEncimaDe;

			public bool aplicarDepenetrationVelocity = true;

			public float depenetrationVelocity = 1E-06f;

			public bool applyContactOffSet;

			public float contactOffSet = 0.005f;

			public bool forzarLocalPose;

			[Header("Reemplazada por forzarLocalPose")]
			public bool forzarLocalPosicion;
		}

		public Configuracion configuracion = new Configuracion();

		private Vector3 m_localPosicionForzada;

		private Quaternion m_localRotationForzada;

		private Rigidbody m_Rigidbody;

		private Vector3 m_afterFixedUpdatePosition;

		private Collider[] m_coliders;

		public Vector3 afterFixedUpdatePosition => m_afterFixedUpdatePosition;

		public override int updateEvent1Index => 15;

		public Rigidbody rigid => m_Rigidbody;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (configuracion.forzarLocalPosicion)
			{
				configuracion.forzarLocalPose = true;
			}
			m_Rigidbody = GetComponent<Rigidbody>();
			m_localPosicionForzada = base.transform.localPosition;
			m_localRotationForzada = base.transform.localRotation;
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_coliders = m_Rigidbody.GetComponentsInChildren<Collider>();
			SetRigidConfig();
		}

		public override void OnUpdateEvent1()
		{
			m_afterFixedUpdatePosition = base.transform.position;
			if (configuracion.forzarLocalPose)
			{
				if (!ExtendedMonoBehaviour.AlmostEqual(m_localPosicionForzada, m_Rigidbody.transform.localPosition))
				{
					m_Rigidbody.transform.localPosition = m_localPosicionForzada;
				}
				if (!ExtendedMonoBehaviour.AlmostEqual(m_localRotationForzada, m_Rigidbody.transform.localRotation, 0.01f))
				{
					m_Rigidbody.transform.localRotation = m_localRotationForzada;
				}
			}
		}

		public void SetRigidConfig()
		{
			if (configuracion.aplicarDepenetrationVelocity && m_Rigidbody.maxDepenetrationVelocity != configuracion.depenetrationVelocity)
			{
				m_Rigidbody.maxDepenetrationVelocity = configuracion.depenetrationVelocity;
			}
			m_Rigidbody.useGravity = false;
			Collider[] coliders = m_coliders;
			for (int i = 0; i < coliders.Length; i++)
			{
				coliders[i].contactOffset = configuracion.contactOffSet;
			}
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Aplicar atributos al rigidody",
				editorTimeVisible = false
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			SetRigidConfig();
		}
	}
}
