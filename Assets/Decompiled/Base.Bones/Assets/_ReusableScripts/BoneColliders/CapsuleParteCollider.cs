using System;
using Assets.Base.Bones.Runtime.BoneColliders;
using UnityEngine;

namespace Assets._ReusableScripts.BoneColliders
{
	public class CapsuleParteCollider : CapsuleParteColliderBase<CapsuleCollider>
	{
		[SerializeField]
		private bool m_constantCalculeCapsulePuntos;

		private Vector3 m_worldpoint0;

		private Vector3 m_worldcenter;

		private Vector3 m_worldpoint1;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultRadius;

		[ReadOnlyUI]
		[SerializeField]
		private float m_defaultHeigth;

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

		public override float height => base.boneCollider.height;

		public static T Crear<T>(MonoBehaviour skin, Transform targetBone, float largo, float ancho, Transform parent, Mode mode = Mode.zAxis) where T : CapsuleParteCollider
		{
			T val = BoneColliderGeneric<CapsuleCollider>.Crear<T>(skin, targetBone, parent);
			CapsuleCollider capsuleCollider = val.boneCollider;
			Vector3 zero = Vector3.zero;
			Vector3 vector;
			switch (mode)
			{
			case Mode.zAxis:
				vector = Vector3.forward * largo;
				capsuleCollider.direction = 2;
				break;
			case Mode.yAxis:
				vector = Vector3.up * largo;
				capsuleCollider.direction = 1;
				break;
			default:
				throw new ArgumentOutOfRangeException(mode.ToString());
			}
			Vector3 vector2 = vector - zero;
			float defaultRadius = (capsuleCollider.radius = ancho / 2f);
			val.m_defaultRadius = defaultRadius;
			capsuleCollider.center = vector / 2f - vector2.normalized * (capsuleCollider.radius * 0.5f);
			defaultRadius = (capsuleCollider.height = vector.magnitude + capsuleCollider.radius);
			val.m_defaultHeigth = defaultRadius;
			val.CalculeCapsulePuntos();
			return val;
		}

		public static T Crear<T>(MonoBehaviour owner, Transform targetBone, Transform endBone, float ancho, Transform parent, Vector3 localForward, bool isNub = false) where T : CapsuleParteCollider
		{
			if (endBone == null)
			{
				throw new ArgumentNullException("endBone", "endBone null reference.");
			}
			T val = BoneColliderGeneric<CapsuleCollider>.Crear<T>(owner, targetBone, parent);
			CapsuleCollider capsuleCollider = val.boneCollider;
			capsuleCollider.direction = GetDirection(localForward);
			Vector3 vector = val.transform.InverseTransformPoint(endBone.position);
			if (!isNub)
			{
				capsuleCollider.center = vector / 2f;
				float defaultRadius = (capsuleCollider.radius = ancho / 2f);
				val.m_defaultRadius = defaultRadius;
				defaultRadius = (capsuleCollider.height = vector.magnitude + ancho);
				val.m_defaultHeigth = defaultRadius;
			}
			else
			{
				float defaultRadius = (capsuleCollider.radius = ancho / 2f);
				val.m_defaultRadius = defaultRadius;
				capsuleCollider.center = vector / 2f - vector.normalized * (capsuleCollider.radius * 0.5f);
				defaultRadius = (capsuleCollider.height = vector.magnitude + capsuleCollider.radius);
				val.m_defaultHeigth = defaultRadius;
			}
			val.CalculeCapsulePuntos();
			return val;
		}

		public static T CrearConColliderHijo<T>(MonoBehaviour owner, Transform targetBone, Transform endBone, float ancho, Transform parent) where T : CapsuleParteCollider
		{
			if (endBone == null)
			{
				throw new ArgumentNullException("endBone", "endBone null reference.");
			}
			T val = BoneColliderGeneric<CapsuleCollider>.Crear<T>(owner, targetBone, parent, crearHijoParaElCollider: true);
			CapsuleCollider capsuleCollider = val.boneCollider;
			capsuleCollider.transform.LookAt(endBone);
			capsuleCollider.direction = 2;
			Vector3 vector = capsuleCollider.transform.InverseTransformPoint(endBone.position);
			capsuleCollider.center = vector / 2f;
			float defaultRadius = (capsuleCollider.radius = ancho / 2f);
			val.m_defaultRadius = defaultRadius;
			defaultRadius = (capsuleCollider.height = vector.magnitude + ancho);
			val.m_defaultHeigth = defaultRadius;
			val.CalculeCapsulePuntos();
			return val;
		}

		public static T Crear<T>(MonoBehaviour owner, Transform targetBone, float largo, float ancho, Transform parent, Vector3 localFordward) where T : CapsuleParteCollider
		{
			T val = BoneColliderGeneric<CapsuleCollider>.Crear<T>(owner, targetBone, parent);
			CapsuleCollider capsuleCollider = val.boneCollider;
			capsuleCollider.direction = GetDirection(localFordward);
			Vector3 vector = localFordward.normalized * largo;
			float defaultRadius = (capsuleCollider.radius = ancho / 2f);
			val.m_defaultRadius = defaultRadius;
			capsuleCollider.center = vector / 2f - vector.normalized * (capsuleCollider.radius * 0.5f);
			defaultRadius = (capsuleCollider.height = vector.magnitude + capsuleCollider.radius);
			val.m_defaultHeigth = defaultRadius;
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
			Vector3 vector = base.boneCollider.direction switch
			{
				0 => Vector3.right, 
				1 => Vector3.up, 
				2 => Vector3.forward, 
				_ => throw new ArgumentOutOfRangeException(base.boneCollider.direction.ToString()), 
			};
			Vector3 center = base.boneCollider.center;
			float num = base.boneCollider.height / 2f - base.boneCollider.radius;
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
			base.boneCollider.height = m_defaultHeigth * mod.y;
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
