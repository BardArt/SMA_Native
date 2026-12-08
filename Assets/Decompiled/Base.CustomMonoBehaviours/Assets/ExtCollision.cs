using System;
using System.Collections.Generic;
using TValleCustomClases;
using UnityEngine;

namespace Assets
{
	public static class ExtCollision
	{
		private static ContactPoint[] s_contactBuffer = new ContactPoint[64];

		private static int FillContacts(Collision collision)
		{
			int contactCount = collision.contactCount;
			if (contactCount <= 0)
			{
				return 0;
			}
			if (contactCount > s_contactBuffer.Length)
			{
				s_contactBuffer = new ContactPoint[Mathf.NextPowerOfTwo(contactCount)];
			}
			return collision.GetContacts(s_contactBuffer);
		}

		public static bool TryPromediarContactosRapido(this Collision collision, bool promediarContactos, out Vector3 punto, out Vector3 normal)
		{
			int count = collision.contactCount;
			if (count <= 0)
			{
				punto = Vector3.zero;
				normal = Vector3.zero;
				return false;
			}
			if (!promediarContactos || count == 1)
			{
				ContactPoint contact = collision.GetContact(0);
				punto = contact.point;
				normal = contact.normal;
				if (!normal.sqrMagnitude.AlmostEqualV2(1f))
				{
					normal = normal.normalized;
				}
				return true;
			}
			int n = FillContacts(collision);
			punto = Vector3.zero;
			normal = Vector3.zero;
			for (int i = 0; i < n; i++)
			{
				normal += s_contactBuffer[i].normal;
				punto += s_contactBuffer[i].point;
			}
			normal = normal.normalized;
			punto /= (float)n;
			return true;
		}
		public static float EnergiaTransferidaEnCollision(this Collision collision, Vector3 velocidadAntesDeCollision)
		{
			Rigidbody rigidbody = collision.rigidbody;
			if (rigidbody == null)
			{
				throw new InvalidOperationException();
			}
			float mass = rigidbody.mass;
			Vector3 vector = velocidadAntesDeCollision + collision.relativeVelocity;
			Vector3 velocity = rigidbody.linearVelocity;
			float num = Energia(vector.sqrMagnitude, mass);
			float num2 = Energia(velocity.sqrMagnitude, mass);
			if (num2 >= num)
			{
				return 0f;
			}
			return num - num2;
		}

		public static float EnergiaTransferidaEnCollision(this Rigidbody otherRigid, Vector3 velocidadAntesDeCollision, Vector3 relativeVelocity, float overridedMass)
		{
			if (otherRigid == null)
			{
				throw new InvalidOperationException();
			}
			Vector3 vector = velocidadAntesDeCollision + relativeVelocity;
			Vector3 velocity = otherRigid.linearVelocity;
			float num = Energia(vector.sqrMagnitude, overridedMass);
			float num2 = Energia(velocity.sqrMagnitude, overridedMass);
			if (num2 >= num)
			{
				return 0f;
			}
			return num - num2;
		}

		public static float EnergiaTransferidaEnCollision(this Rigidbody otherRigid, Vector3 velocidadAntesDeCollision, Vector3 relativeVelocity)
		{
			return otherRigid.EnergiaTransferidaEnCollision(velocidadAntesDeCollision, relativeVelocity, otherRigid.mass);
		}

		private static float Energia(float sqrVelocidad, float masa)
		{
			return 0.5f * masa * sqrVelocidad;
		}

		public static bool PromediarContactos(this Collision collision, bool isdebg, out Vector3 punto, out Vector3 normal, out Vector3 primerpunto, out Vector3 primernormal, out int Count)
		{
			primernormal = (primerpunto = (normal = (punto = Vector3.zero)));
			Count = collision.contactCount;
			if (collision.AreContatctsBug())
			{
				return false;
			}
			for (int i = 0; i < Count; i++)
			{
				ContactPoint contact = collision.GetContact(i);
				normal += contact.normal;
				punto += contact.point;
				if (i == 0)
				{
					primernormal = normal;
					primerpunto = punto;
				}
			}
			if (Count > 1)
			{
				normal = normal.normalized;
				punto /= (float)Count;
			}
			return true;
		}

		public static bool TryCastCollision(this Collision collision, bool promediarContactos, bool castearDosDirecciones, out RaycastHit hit, Collider thisCollider = null, Vector3? direction = null, Vector3? point = null, bool isdebug = false)
		{
			if (collision.AreContatctsBug())
			{
				hit = default(RaycastHit);
				return false;
			}
			ContactPoint contact = collision.GetContact(0);
			if (thisCollider == null)
			{
				thisCollider = contact.thisCollider;
			}
			Vector3 normal;
			Vector3 punto;
			if (!promediarContactos || collision.contactCount == 1)
			{
				normal = contact.normal;
				punto = contact.point;
				if (!normal.sqrMagnitude.AlmostEqualV2(1f))
				{
					normal = normal.normalized;
				}
			}
			else
			{
				collision.PromediarContactos(out punto, out normal);
			}
			Vector3 direction2 = ((!direction.HasValue) ? normal : direction.Value);
			Vector3 punto2 = ((!point.HasValue) ? punto : point.Value);
			if (direction2.sqrMagnitude == 0f)
			{
				hit = default(RaycastHit);
				Debug.LogError("direccion de casteo de collision es de largo zero", thisCollider);
				return false;
			}
			return ExtendedMonoBehaviour.TryGetHitFormCollider(thisCollider, punto2, direction2, castearDosDirecciones, out hit, collision.collider.contactOffset, 1f, isdebug);
		}

		[Obsolete("", true)]
		public static bool ObtenerPuntoYNormalDeCollision(this Collision collision, Collider thisCollider, bool isdebug, bool promediarContactos, out Vector3 punto, out Vector3 normal, out bool isNormalInverted, out RaycastHit hit)
		{
			normal = (punto = Vector3.zero);
			hit = default(RaycastHit);
			isNormalInverted = false;
			if (collision.AreContatctsBug())
			{
				return false;
			}
			bool queriesHitBackfaces = Physics.queriesHitBackfaces;
			Physics.queriesHitBackfaces = false;
			ContactPoint contact = collision.GetContact(0);
			if (thisCollider == null)
			{
				thisCollider = contact.thisCollider;
			}
			if (!promediarContactos || collision.contactCount == 1)
			{
				normal = contact.normal;
				punto = contact.point;
				if (normal.sqrMagnitude != 1f)
				{
					normal = normal.normalized;
				}
			}
			else
			{
				collision.PromediarContactos(out punto, out normal);
			}
			Ray r;
			float distance;
			bool num = ExtendedMonoBehaviour.ColliderCast(thisCollider, punto, normal, out hit, out isNormalInverted, out r, out distance, 1f, isdebug);
			if (num)
			{
				normal = hit.normal;
				punto = hit.point;
			}
			Physics.queriesHitBackfaces = queriesHitBackfaces;
			return num;
		}

		[Obsolete("", true)]
		public static bool ObtenerPuntoYNormalDeCollision(this Collision collision, bool isdebug, bool promediarContactos, out Vector3 punto, out Vector3 normal, out bool isNormalInverted, out RaycastHit hit)
		{
			return collision.ObtenerPuntoYNormalDeCollision(null, isdebug, promediarContactos, out punto, out normal, out isNormalInverted, out hit);
		}

		[Obsolete("", true)]
		public static bool ObtenerPuntoYNormalDeCollisionV2(this Collision collision, IList<Collider> owns, bool isdebug, out Vector3 punto, out Vector3 normal, out bool isNormalInverted, out RaycastHit hit)
		{
			isNormalInverted = false;
			bool queriesHitBackfaces = Physics.queriesHitBackfaces;
			Physics.queriesHitBackfaces = false;
			normal = (punto = Vector3.zero);
			Vector3 center = collision.collider.bounds.center;
			bool flag = false;
			hit = default(RaycastHit);
			for (int i = 0; i < owns.Count; i++)
			{
				Collider collider = owns[i];
				if (!collider.enabled || !collider.gameObject.activeInHierarchy)
				{
					continue;
				}
				Vector3 center2 = collider.bounds.center;
				Vector3 vector = center2 - center;
				float magnitude = vector.magnitude;
				Ray ray = new Ray(center, vector);
				flag = collider.Raycast(ray, out hit, magnitude) && hit.collider != null;
				if (!flag)
				{
					ray = new Ray(center2, -vector);
					flag = collider.Raycast(ray, out hit, magnitude) && hit.collider != null;
					if (flag)
					{
						isNormalInverted = true;
					}
				}
				if (flag)
				{
					break;
				}
			}
			if (flag)
			{
				punto = hit.point;
				normal = hit.normal;
			}
			Physics.queriesHitBackfaces = queriesHitBackfaces;
			return flag;
		}

		[Obsolete("", true)]
		public static void PormediarContactos(ContactPoint[] contactos, out Vector3 punto, out Vector3 normal)
		{
			if (contactos == null || contactos.Length == 0)
			{
				throw new InvalidOperationException();
			}
			normal = (punto = Vector3.zero);
			for (int i = 0; i < contactos.Length; i++)
			{
				ContactPoint contactPoint = contactos[i];
				normal += contactPoint.normal;
				punto += contactPoint.point;
			}
			normal /= (float)contactos.Length;
			punto /= (float)contactos.Length;
			if (normal.sqrMagnitude != 1f)
			{
				normal = normal.normalized;
			}
		}

		public static void PromediarContactos(this Collision collision, out Vector3 punto, out Vector3 normal)
		{
			int count = collision.contactCount;
			if (count == 0)
			{
				throw new InvalidOperationException();
			}
			if (count == 1)
			{
				ContactPoint contact = collision.GetContact(0);
				punto = contact.point;
				normal = contact.normal.normalized;
				return;
			}
			int n = FillContacts(collision);
			normal = (punto = Vector3.zero);
			for (int i = 0; i < n; i++)
			{
				normal += s_contactBuffer[i].normal;
				punto += s_contactBuffer[i].point;
			}
			normal = normal.normalized;
			punto /= (float)n;
		}

		public static bool TryPromediarContactosSoloPara(this Collision collision, out Vector3 punto, out Vector3 normal, Collider soloPara)
		{
			int count = collision.contactCount;
			if (count == 0)
			{
				throw new InvalidOperationException();
			}
			normal = (punto = Vector3.zero);
			int num = 0;
			if (count == 1)
			{
				ContactPoint contact = collision.GetContact(0);
				if (contact.thisCollider != soloPara)
				{
					return false;
				}
				normal = contact.normal.normalized;
				punto = contact.point;
				return true;
			}
			int n = FillContacts(collision);
			for (int i = 0; i < n; i++)
			{
				ContactPoint contact = s_contactBuffer[i];
				if (!(contact.thisCollider != soloPara))
				{
					num++;
					normal += contact.normal;
					punto += contact.point;
				}
			}
			if (num == 0)
			{
				return false;
			}
			normal = normal.normalized;
			punto /= (float)num;
			return true;
		}

		public static void PromediarPuntoYNormalDeCollision(this Collision collision, out Vector3 punto, out Vector3 normal)
		{
			collision.PromediarContactos(out punto, out normal);
		}

		public static Vector3 PromediarPuntoDeCollision(this Collision collision, Vector3 defaultPuntoDeCollision)
		{
			if (collision.AreContatctsBug())
			{
				return defaultPuntoDeCollision;
			}
			Vector3 zero = Vector3.zero;
			for (int i = 0; i < collision.contactCount; i++)
			{
				zero += collision.GetContact(i).point;
			}
			return zero / collision.contactCount;
		}

		[Obsolete]
		public static bool ObtenerIndiceDeTrianguloDelPromedioDeContactosV2(this Collision collision, MeshCollider collider, bool isdebug, out int triangleIndex)
		{
			triangleIndex = -1;
			Rigidbody attachedRigidbody = collider.attachedRigidbody;
			if (attachedRigidbody == null || collision.rigidbody == null || collision.rigidbody == attachedRigidbody)
			{
				throw new InvalidOperationException();
			}
			Vector3 position = collision.rigidbody.transform.position;
			Vector3 vector = position - attachedRigidbody.transform.position;
			float magnitude = vector.magnitude;
			vector = vector.normalized;
			Ray ray = new Ray(position, -vector);
			RaycastHit hitInfo;
			bool flag = collider.Raycast(ray, out hitInfo, magnitude);
			if (!flag)
			{
				ray = new Ray(position - vector * magnitude, vector);
				flag = collider.Raycast(ray, out hitInfo, magnitude);
			}
			if (!flag)
			{
				return false;
			}
			triangleIndex = hitInfo.triangleIndex;
			return triangleIndex >= 0;
		}

		[Obsolete]
		public static bool ObtenerIndiceDeTrianguloDelPromedioDeContactos(this Collision collision, MeshCollider collider, bool isdebug, out int triangleIndex)
		{
			triangleIndex = -1;
			if (!collision.PromediarContactos(isdebug, out var punto, out var normal, out var primerpunto, out var primernormal, out var Count))
			{
				return false;
			}
			Ray ray = new Ray(punto + normal * 0.1f, -normal);
			RaycastHit hitInfo;
			bool flag = collider.Raycast(ray, out hitInfo, 0.2f);
			if (!flag)
			{
				ray = new Ray(punto + -normal * 0.1f, normal);
				flag = collider.Raycast(ray, out hitInfo, 0.2f);
				if (!flag && Count > 1)
				{
					punto = primerpunto;
					normal = primernormal;
					ray = new Ray(punto + normal * 0.1f, -normal);
					flag = collider.Raycast(ray, out hitInfo, 0.2f);
					if (!flag)
					{
						ray = new Ray(punto + -normal * 0.1f, normal);
						flag = collider.Raycast(ray, out hitInfo, 0.2f);
					}
				}
			}
			if (!flag)
			{
				return false;
			}
			triangleIndex = hitInfo.triangleIndex;
			return triangleIndex >= 0;
		}
	}
}
