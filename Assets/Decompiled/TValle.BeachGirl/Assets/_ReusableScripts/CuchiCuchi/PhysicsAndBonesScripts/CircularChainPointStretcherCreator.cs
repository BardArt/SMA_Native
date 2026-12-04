using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(Rigidbody))]
	public class CircularChainPointStretcherCreator : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public class Configuracion
		{
			public Transform center;

			public float distance = 0.016f;

			public Vector3 up = Vector3.forward;

			public float upOffset;

			public bool overrideOutDirection;

			public Vector3 overridingOutDirection;

			public Configuracion Copy()
			{
				return (Configuracion)MemberwiseClone();
			}
		}

		public Configuracion configuracion = new Configuracion();

		private Transform m_ChainPointStretcherTransform;

		private Rigidbody m_Rigidbody;

		[ReadOnlyUI]
		public CircularChainPointStretcherJoint chainPointStretcherJoint;

		public ChainPointStretcherJoint.ConfigTipo configTipo;

		public ChainPointStretcherJoint.Configuraciones configuraciones = new ChainPointStretcherJoint.Configuraciones();

		public CircularChainPointStretcherJoint.DriveFixConfiguracion driveFixConfiguracion = new CircularChainPointStretcherJoint.DriveFixConfiguracion();

		public void CrearPunto(Transform stretchBase)
		{
			m_Rigidbody = GetComponent<Rigidbody>();
			m_Rigidbody.useGravity = false;
			if (configuracion.distance == 0f)
			{
				configuracion.distance = Vector3.Distance(stretchBase.position, base.transform.position);
			}
			else if (configuracion.distance < 0f)
			{
				configuracion.distance *= -1f;
			}
			m_ChainPointStretcherTransform = stretchBase;
			Rigidbody rigidbody = m_ChainPointStretcherTransform.gameObject.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
			m_ChainPointStretcherTransform.gameObject.AddComponent<ConfigurableJoint>().connectedBody = m_Rigidbody;
			chainPointStretcherJoint = m_ChainPointStretcherTransform.gameObject.AddComponent<CircularChainPointStretcherJoint>();
			chainPointStretcherJoint.configTipo = configTipo;
			chainPointStretcherJoint.configuraciones = configuraciones;
			chainPointStretcherJoint.driveFixConfiguracion = driveFixConfiguracion;
		}

		public void CrearPuntoCreandoStretchBase(Transform pointParent, float upOffset)
		{
			configuracion.up = configuracion.up.normalized;
			m_Rigidbody = GetComponent<Rigidbody>();
			m_Rigidbody.useGravity = false;
			if (configuracion.distance == 0f)
			{
				configuracion.distance = Vector3.Distance(configuracion.center.position, base.transform.position);
			}
			else if (configuracion.distance < 0f)
			{
				configuracion.distance *= -1f;
			}
			float num = configuracion.upOffset + upOffset;
			Vector3 direction2;
			Vector3 direction;
			if (!configuracion.overrideOutDirection)
			{
				direction = -(configuracion.center.position - base.transform.position).normalized;
				direction *= configuracion.distance;
				direction2 = base.transform.InverseTransformDirection(direction);
			}
			else
			{
				direction2 = configuracion.overridingOutDirection.normalized * configuracion.distance;
			}
			direction2 += configuracion.up * num;
			direction = base.transform.TransformDirection(direction2);
			Vector3 position = base.transform.position + direction;
			Quaternion rotation = Quaternion.LookRotation(-direction, base.transform.rotation * configuracion.up);
			m_ChainPointStretcherTransform = new GameObject(base.name + "_ChainPointStretcher").transform;
			m_ChainPointStretcherTransform.gameObject.layer = base.gameObject.layer;
			m_ChainPointStretcherTransform.parent = pointParent;
			m_ChainPointStretcherTransform.position = position;
			m_ChainPointStretcherTransform.rotation = rotation;
			Rigidbody rigidbody = m_ChainPointStretcherTransform.gameObject.AddComponent<Rigidbody>();
			rigidbody.isKinematic = true;
			rigidbody.useGravity = false;
			m_ChainPointStretcherTransform.gameObject.AddComponent<ConfigurableJoint>().connectedBody = m_Rigidbody;
			chainPointStretcherJoint = m_ChainPointStretcherTransform.gameObject.AddComponent<CircularChainPointStretcherJoint>();
			chainPointStretcherJoint.configTipo = configTipo;
			chainPointStretcherJoint.configuraciones = configuraciones;
			chainPointStretcherJoint.driveFixConfiguracion = driveFixConfiguracion;
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
