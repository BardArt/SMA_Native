using System;
using Assets._ReusableScripts.BoneColliders;
using UnityEngine;

namespace Assets.Base.Bones.Runtime.BoneColliders
{
	public class ComposedCapsuleParteCollider : CapsuleParteColliderBase<SphereCollider>
	{
		[SerializeField]
		private bool m_constantCalculeCapsulePuntos;

		private Vector3 m_worldpoint0;

		private Vector3 m_worldcenter;

		private Vector3 m_worldpoint1;

		[SerializeField]
		[ReadOnlyUI]
		private int m_direction;

		[SerializeField]
		[ReadOnlyUI]
		private float m_height;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRadius;

		public bool constantCalculeCapsulePuntos
		{
			get
			{
				return m_constantCalculeCapsulePuntos;
			}
			set
			{
				m_constantCalculeCapsulePuntos = value;
				if (value)
				{
					CalculeCapsulePuntos();
				}
			}
		}

		public override Vector3 worldpoint0 => m_worldpoint0;

		public override Vector3 worldcenter => m_worldcenter;

		public override Vector3 worldpoint1 => m_worldpoint1;

		public override float radius => base.boneCollider.radius;

		public override float height => m_height;

		public static T Crear<T>(MonoBehaviour skin, Transform targetBone, float largo, float ancho, Transform parent) where T : ComposedCapsuleParteCollider
		{
			T val = BoneColliderGeneric<SphereCollider>.Crear<T>(skin, targetBone, parent);
			SphereCollider sphereCollider = val.boneCollider;
			val.m_direction = 2;
			Vector3 zero = Vector3.zero;
			Vector3 vector = new Vector3(0f, 0f, largo);
			Vector3 vector2 = vector - zero;
			float defaultRadius = (sphereCollider.radius = ancho / 2f);
			val.m_defaultRadius = defaultRadius;
			sphereCollider.center = vector / 2f - vector2.normalized * (sphereCollider.radius * 0.5f);
			val.m_height = vector.magnitude + sphereCollider.radius;
			val.CalculeCapsulePuntos();
			return val;
		}

		public static T Crear<T>(MonoBehaviour owner, Transform targetBone, Transform endBone, float ancho, Transform parent, Vector3 localForward, bool isNub = false) where T : ComposedCapsuleParteCollider
		{
			if (endBone == null)
			{
				throw new ArgumentNullException("endBone", "endBone null reference.");
			}
			T val = BoneColliderGeneric<SphereCollider>.Crear<T>(owner, targetBone, parent);
			SphereCollider sphereCollider = val.boneCollider;
			val.m_direction = GetDirection(localForward);
			Vector3 vector = val.transform.InverseTransformPoint(endBone.position);
			if (!isNub)
			{
				sphereCollider.center = vector / 2f;
				float defaultRadius = (sphereCollider.radius = ancho / 2f);
				val.m_defaultRadius = defaultRadius;
				val.m_height = vector.magnitude + ancho;
			}
			else
			{
				float defaultRadius = (sphereCollider.radius = ancho / 2f);
				val.m_defaultRadius = defaultRadius;
				sphereCollider.center = vector / 2f - vector.normalized * (sphereCollider.radius * 0.5f);
				val.m_height = vector.magnitude + sphereCollider.radius;
			}
			val.CalculeCapsulePuntos();
			return val;
		}

		public static T CrearConColliderHijo<T>(MonoBehaviour owner, Transform targetBone, Transform endBone, float ancho, Transform parent) where T : ComposedCapsuleParteCollider
		{
			if (endBone == null)
			{
				throw new ArgumentNullException("endBone", "endBone null reference.");
			}
			T val = BoneColliderGeneric<SphereCollider>.Crear<T>(owner, targetBone, parent, crearHijoParaElCollider: true);
			SphereCollider sphereCollider = val.boneCollider;
			sphereCollider.transform.LookAt(endBone);
			val.m_direction = 2;
			Vector3 vector = sphereCollider.transform.InverseTransformPoint(endBone.position);
			sphereCollider.center = vector / 2f;
			float defaultRadius = (sphereCollider.radius = ancho / 2f);
			val.m_defaultRadius = defaultRadius;
			val.m_height = vector.magnitude + ancho;
			val.CalculeCapsulePuntos();
			return val;
		}

		public static T Crear<T>(MonoBehaviour owner, Transform targetBone, float largo, float ancho, Transform parent, Vector3 localFordward) where T : ComposedCapsuleParteCollider
		{
			T val = BoneColliderGeneric<SphereCollider>.Crear<T>(owner, targetBone, parent);
			SphereCollider sphereCollider = val.boneCollider;
			val.m_direction = GetDirection(localFordward);
			Vector3 vector = localFordward.normalized * largo;
			float defaultRadius = (sphereCollider.radius = ancho / 2f);
			val.m_defaultRadius = defaultRadius;
			sphereCollider.center = vector / 2f - vector.normalized * (sphereCollider.radius * 0.5f);
			val.m_height = vector.magnitude + sphereCollider.radius;
			val.CalculeCapsulePuntos();
			return val;
		}

		private static int GetDirection(Vector3 localFordward)
		{
			if (localFordward == Vector3.right || localFordward == -Vector3.right)
			{
				return 0;
			}
			if (localFordward == Vector3.up || localFordward == -Vector3.up)
			{
				return 1;
			}
			if (localFordward == Vector3.forward || localFordward == -Vector3.forward)
			{
				return 2;
			}
			throw new NotImplementedException();
		}

		public void CalculeCapsulePuntos()
		{
			Vector3 vector = m_direction switch
			{
				0 => Vector3.right, 
				1 => Vector3.up, 
				2 => Vector3.forward, 
				_ => throw new ArgumentOutOfRangeException(m_direction.ToString()), 
			};
			Vector3 center = base.boneCollider.center;
			float num = m_height / 2f - base.boneCollider.radius;
			Vector3 position = center + vector * num;
			Vector3 position2 = center - vector * num;
			Transform transform = base.boneCollider.transform;
			m_worldcenter = transform.TransformPoint(center);
			m_worldpoint0 = transform.TransformPoint(position);
			m_worldpoint1 = transform.TransformPoint(position2);
		}

		protected override void SizeModChanged(Vector3 mod)
		{
			base.boneCollider.radius = m_defaultRadius * mod.x;
		}

		protected sealed override void Followed()
		{
			if (m_constantCalculeCapsulePuntos)
			{
				CalculeCapsulePuntos();
			}
		}
	}
}
