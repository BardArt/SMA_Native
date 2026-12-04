using System;
using System.Collections.Generic;
using UnityEngine;

namespace TValleCustomClases
{
	public static class BoundsCalcule
	{
		public static Bounds LocalBounds(this List<Collider> colliders, Transform reference)
		{
			if (colliders.Count == 0)
			{
				throw new InvalidOperationException();
			}
			Bounds result = default(Bounds);
			for (int i = 0; i < colliders.Count; i++)
			{
				if (tryGetColliderLocalbounds(colliders[i], out var bounds, reference))
				{
					result.Encapsulate(bounds);
				}
			}
			return result;
		}

		public static Bounds LocalBounds(this BoxCollider collider, Transform reference)
		{
			Transform transform = collider.transform;
			Vector3 position = transform.position;
			Vector3 position2 = reference.position;
			Vector3 direction = position - position2;
			Vector3 vector = reference.InverseTransformDirection(direction);
			Quaternion quaternion = Quaternion.Inverse(reference.rotation) * transform.rotation;
			Vector3 lossyScale = transform.lossyScale;
			return new Bounds(Vector3.Scale(collider.center, lossyScale) + vector, quaternion * Vector3.Scale(collider.size, lossyScale));
		}

		public static Bounds LocalBounds(this SphereCollider collider, Transform reference)
		{
			Transform transform = collider.transform;
			Vector3 position = transform.position;
			Vector3 position2 = reference.position;
			Vector3 direction = position - position2;
			Vector3 vector = reference.InverseTransformDirection(direction);
			Quaternion quaternion = Quaternion.Inverse(reference.rotation) * transform.rotation;
			float num = collider.radius * 2f;
			Vector3 a = new Vector3(num, num, num);
			Vector3 lossyScale = transform.lossyScale;
			return new Bounds(Vector3.Scale(collider.center, lossyScale) + vector, quaternion * Vector3.Scale(a, lossyScale));
		}

		public static Bounds LocalBounds(this CapsuleCollider collider, Transform reference)
		{
			Transform transform = collider.transform;
			Vector3 position = transform.position;
			Vector3 position2 = reference.position;
			Vector3 direction = position - position2;
			Vector3 vector = reference.InverseTransformDirection(direction);
			Quaternion quaternion = Quaternion.Inverse(reference.rotation) * transform.rotation;
			float num = collider.radius * 2f;
			float height = collider.height;
			Vector3 a = collider.direction switch
			{
				0 => new Vector3(height, num, num), 
				1 => new Vector3(num, height, num), 
				2 => new Vector3(num, num, height), 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			Vector3 lossyScale = transform.lossyScale;
			return new Bounds(Vector3.Scale(collider.center, lossyScale) + vector, quaternion * Vector3.Scale(a, lossyScale));
		}

		private static bool tryGetColliderLocalbounds(Collider collider, out Bounds bounds, Transform reference)
		{
			BoxCollider boxCollider = collider as BoxCollider;
			if (boxCollider != null)
			{
				bounds = boxCollider.LocalBounds(reference);
				return true;
			}
			SphereCollider sphereCollider = collider as SphereCollider;
			if (sphereCollider != null)
			{
				bounds = sphereCollider.LocalBounds(reference);
				return true;
			}
			CapsuleCollider capsuleCollider = collider as CapsuleCollider;
			if (capsuleCollider != null)
			{
				bounds = capsuleCollider.LocalBounds(reference);
				return true;
			}
			bounds = default(Bounds);
			return false;
		}
	}
}
