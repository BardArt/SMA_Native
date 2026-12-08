using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets
{
	public abstract class ExtendedMonoBehaviour : MonoBehaviour
	{
		public static void ModificarAnchoYLargoDeCollider(SphereCollider collider, float defaultRadius, float anchoMod)
		{
			collider.radius = defaultRadius * anchoMod;
		}

		public static void ModificarAnchoYLargoDeCollider(CapsuleCollider collider, float defaultHeight, float defaultRadius, float anchoMod, float largoMod)
		{
			collider.radius = defaultRadius * anchoMod;
			collider.height = defaultHeight * largoMod;
		}

		public static void ModificarAnchoYLargoDeCollider(BoxCollider collider, Vector3 defaultSize, float anchoMod, float largoMod, Vector3 boneForward)
		{
			Vector3 vector = new Vector3(Mathf.Lerp(anchoMod, 1f, boneForward.x), Mathf.Lerp(anchoMod, 1f, boneForward.y), Mathf.Lerp(anchoMod, 1f, boneForward.z));
			Vector3 vector2 = new Vector3(Mathf.Lerp(1f, largoMod, boneForward.x), Mathf.Lerp(1f, largoMod, boneForward.y), Mathf.Lerp(1f, largoMod, boneForward.z));
			collider.size = new Vector3(vector.x * defaultSize.x * vector2.x, vector.y * defaultSize.y * vector2.y, vector.z * defaultSize.z * vector2.z);
		}

		public static void FiltrarOverlapEnRigidbody<T>(Collider[] cols, HashSet<T> result, int? length = null) where T : class
		{
			FiltrarHits(cols, result, (Collider c) => (c.attachedRigidbody == null) ? null : c.attachedRigidbody.GetComponent<T>(), length);
		}

		public static int GetCapsuleDirection(Vector3 localUpAxis, Vector3 localRightAxis)
		{
			Vector3 normalized = Vector3.Cross(localRightAxis.normalized, localUpAxis.normalized).normalized;
			if (Vector3.Angle(normalized, Vector3.forward) < 3f)
			{
				return 2;
			}
			if (Vector3.Angle(normalized, Vector3.up) < 3f)
			{
				return 1;
			}
			if (Vector3.Angle(normalized, Vector3.right) < 3f)
			{
				return 0;
			}
			throw new ArgumentOutOfRangeException("Cant calcule capsule direction");
		}

		public static void FiltrarHitsEnRigidbody<T>(RaycastHit[] hits, Dictionary<T, RaycastHit> result, int? length = null, bool ignoreDistanceOfZero = true) where T : class
		{
			FiltrarHits(hits, result, delegate(RaycastHit r)
			{
				if (r.rigidbody == null)
				{
					return (T)null;
				}
				return (ignoreDistanceOfZero && r.distance == 0f) ? null : r.rigidbody.GetComponent<T>();
			}, length);
		}

		public static bool VectorIsNAN(ref Vector3 vec)
		{
			if (!float.IsNaN(vec.x) && !float.IsNaN(vec.y))
			{
				return float.IsNaN(vec.z);
			}
			return true;
		}

		private static void FiltrarHits<T>(RaycastHit[] hits, Dictionary<T, RaycastHit> result, Func<RaycastHit, T> seleccionador, int? length = null) where T : class
		{
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			int num = ((!length.HasValue) ? hits.Length : length.Value);
			for (int i = 0; i < num; i++)
			{
				RaycastHit raycastHit = hits[i];
				T val = seleccionador(raycastHit);
				if (val != null)
				{
					if (!result.ContainsKey(val))
					{
						result.Add(val, raycastHit);
					}
					else if (result[val].distance > raycastHit.distance)
					{
						result[val] = raycastHit;
					}
				}
			}
		}

		public static float Volumen(CapsuleCollider collider)
		{
			float radius = collider.radius;
			float height = collider.height;
			float num = MathF.PI * Mathf.Pow(radius, 2f) * (1.3333334f * radius + height);
			Vector3 lossyScale = collider.transform.lossyScale;
			return num * lossyScale.x * lossyScale.y * lossyScale.z;
		}

		public static float Volumen(BoxCollider collider)
		{
			float num = collider.size.x * collider.size.y * collider.size.z;
			Vector3 lossyScale = collider.transform.lossyScale;
			return num * lossyScale.x * lossyScale.y * lossyScale.z;
		}

		public static float Volumen(SphereCollider collider)
		{
			float num = 1.3333334f * (MathF.PI * Mathf.Pow(collider.radius, 3f));
			Vector3 lossyScale = collider.transform.lossyScale;
			return num * lossyScale.x * lossyScale.y * lossyScale.z;
		}

		public static bool IsProc()
		{
			return UnityEngine.Random.value < 0.5f;
		}

		public static bool IsProc(float chance, float mod = 1f)
		{
			chance *= mod;
			if (chance >= 100f)
			{
				return true;
			}
			if (chance <= 0f)
			{
				return false;
			}
			return UnityEngine.Random.value * 100f < chance;
		}

		private static void FiltrarHits<T>(Collider[] cols, HashSet<T> result, Func<Collider, T> seleccionador, int? length = null) where T : class
		{
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			int num = ((!length.HasValue) ? cols.Length : length.Value);
			for (int i = 0; i < num; i++)
			{
				Collider arg = cols[i];
				T val = seleccionador(arg);
				if (val != null)
				{
					result.Add(val);
				}
			}
		}

		public void InstantiateChildrenOfType<T>(List<T> instanciados, Predicate<T> shouldInstantiate = null, Transform instanciadosParent = null) where T : Component
		{
			base.transform.InstantiateChildrenOfType(instanciados, shouldInstantiate, instanciadosParent);
		}

		public static void IgnorarCollisiones<T>(IList<T> targets, Func<T, IList<Collider>> a, IList<Collider> bs, bool ignorar = true)
		{
			foreach (T target in targets)
			{
				IgnorarCollisiones(a(target), bs, ignorar);
			}
		}

		public static void IgnorarCollisionesV2<T>(IReadOnlyList<T> targets, Func<T, IReadOnlyList<Collider>> a, IReadOnlyList<Collider> bs, bool ignorar = true)
		{
			foreach (T target in targets)
			{
				IgnorarCollisionesV2(a(target), bs, ignorar);
			}
		}

		public static void IgnorarCollisionesV2(IReadOnlyList<Collider> targets, bool ignorar = true)
		{
			try
			{
				targets.ColisionarReadOnly(delegate(Collider a, Collider b)
				{
					if ((bool)a && (bool)b)
					{
						Physics.IgnoreCollision(a, b, ignorar);
					}
				});
			}
			catch (Exception)
			{
				throw;
			}
		}

		public static void IgnorarCollisiones<T>(IList<T> targets, Func<T, IList<Collider>> a, Collider b, bool ignorar = true)
		{
			foreach (T target in targets)
			{
				IgnorarCollisiones(b, a(target), ignorar);
			}
		}

		public static void IgnorarCollisiones<T>(T target, Func<T, Collider> a, IList<Collider> bs, bool ignorar = true)
		{
			foreach (Collider b in bs)
			{
				try
				{
					Physics.IgnoreCollision(a(target), b, ignorar);
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		public static void IgnorarCollisiones(Collider a, IList<Collider> bs, bool ignorar = true)
		{
			foreach (Collider b in bs)
			{
				try
				{
					Physics.IgnoreCollision(a, b, ignorar);
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		public static void IgnorarCollisionesV2(Collider a, IReadOnlyList<Collider> bs, bool ignorar = true)
		{
			foreach (Collider b in bs)
			{
				try
				{
					if ((bool)a && (bool)b)
					{
						Physics.IgnoreCollision(a, b, ignorar);
					}
				}
				catch (Exception)
				{
					throw;
				}
			}
		}

		public static void IgnorarCollisiones(IList<Collider> ass, IList<Collider> bs, bool ignorar = true)
		{
			foreach (Collider item in ass)
			{
				IgnorarCollisiones(item, bs, ignorar);
			}
		}

		public static void IgnorarCollisionesV2(IReadOnlyList<Collider> ass, IReadOnlyList<Collider> bs, bool ignorar = true)
		{
			foreach (Collider item in ass)
			{
				IgnorarCollisionesV2(item, bs, ignorar);
			}
		}

		public static void CollideListItems<T>(IList<T> list, Action<T, T> collisionHandler)
		{
			list.Colisionar(collisionHandler);
		}

		[Obsolete("usar transform.CreateChild")]
		public Transform CrearHijo(string nombre = null)
		{
			string text = ((nombre == null) ? (base.name + "_hijo") : nombre);
			return CrearTransform(base.transform, text);
		}

		[Obsolete("usar transform.CreateChild")]
		public static Transform CrearTransform(Transform parent, string name)
		{
			return CreateGameObject(parent, name);
		}

		public static Transform CreateGameObject(Transform parent, string name)
		{
			return parent.CreateChild(name);
		}

		protected static T CreateGameObjectWithComponent<T>(Transform parent, string name) where T : Component
		{
			return CreateGameObject(parent, name).gameObject.AddComponent<T>();
		}

		public static Vector3 ClampEurleAnglesToNegatives(Vector3 eu)
		{
			return new Vector3(ClampAngleToNegative(eu.x), ClampAngleToNegative(eu.y), ClampAngleToNegative(eu.z));
		}

		public static float ClampAngleToNegative(float angle)
		{
			if (angle > 179.99f && angle < 180.99f)
			{
				return 0f;
			}
			if (angle > 180f)
			{
				return (180f - angle) * -1f;
			}
			return angle;
		}

		public static Vector3 ConvertEurleAnglesToNegatives(Vector3 eu)
		{
			return new Vector3(ConvertAngleToNegative(eu.x), ConvertAngleToNegative(eu.y), ConvertAngleToNegative(eu.z));
		}

		public static float ConvertAngleToNegative(float angle)
		{
			if (angle > 179.99f && angle < 180.99f)
			{
				return 0f;
			}
			if (angle > 180f)
			{
				return angle - 360f;
			}
			return angle;
		}

		public static LayerMask GetLayerMaskFromLayer(int GOLayer)
		{
			int num = 0;
			for (int i = 0; i < 32; i++)
			{
				if (!Physics.GetIgnoreLayerCollision(GOLayer, i))
				{
					num |= 1 << i;
				}
			}
			return num;
		}

		public static LayerMask GetLayerMaskFromLayer(IReadOnlyList<int> GOLayers)
		{
			int num = 0;
			for (int i = 0; i < GOLayers.Count; i++)
			{
				int layer = GOLayers[i];
				for (int j = 0; j < 32; j++)
				{
					if (!Physics.GetIgnoreLayerCollision(layer, j))
					{
						num |= 1 << j;
					}
				}
			}
			return num;
		}

		public static bool AlmostEqual(float v1, float v2, float precision = 0.001f)
		{
			float num = v1 - v2;
			if (((num < 0f) ? (num * -1f) : num) > precision)
			{
				return false;
			}
			return true;
		}

		public static bool AlmostEqual(Vector3 v1, Vector3 v2, float precision = 0.001f)
		{
			return MathfExtension.AlmostEqual(v1, v2, precision);
		}

		public static bool AlmostEqual(Quaternion q1, Quaternion q2, float maxAngleDegrees = 0.1f)
		{
			return MathfExtension.AlmostEqual(q1, q2, maxAngleDegrees);
		}

		public static MeshCollider CopyCollider(GameObject toAdd, MeshCollider source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source", "source null reference.");
			}
			if (toAdd == null)
			{
				throw new ArgumentNullException("toAdd", "toAdd null reference.");
			}
			MeshCollider result = toAdd.AddComponent<MeshCollider>();
			CopyCollider(result, source);
			return result;
		}

		public static T CopyCollider<T>(GameObject toAdd, T source, float widthMod = 1f) where T : Collider
		{
			if (source == null)
			{
				throw new ArgumentNullException("source", "source null reference.");
			}
			if (toAdd == null)
			{
				throw new ArgumentNullException("toAdd", "toAdd null reference.");
			}
			T result;
			if (source is CapsuleCollider)
			{
				result = toAdd.AddComponent<CapsuleCollider>() as T;
			}
			else if (source is BoxCollider)
			{
				result = toAdd.AddComponent<BoxCollider>() as T;
			}
			else if (source is SphereCollider)
			{
				result = toAdd.AddComponent<SphereCollider>() as T;
			}
			else
			{
				if (!(source is MeshCollider))
				{
					throw new ArgumentOutOfRangeException();
				}
				result = toAdd.AddComponent<MeshCollider>() as T;
			}
			CopyCollider(result, source, widthMod);
			return result;
		}

		public static bool CalculateBounds(Transform t, ref Bounds encapsulated)
		{
			bool flag = false;
			Renderer component = t.GetComponent<Renderer>();
			if (component != null)
			{
				CalculateBounds(component, ref encapsulated);
				if (!(component is ParticleSystemRenderer))
				{
					flag = true;
				}
			}
			foreach (Transform item in t)
			{
				Renderer component2 = item.GetComponent<Renderer>();
				if (component2 != null)
				{
					CalculateBounds(component2, ref encapsulated);
					if (!(component2 is ParticleSystemRenderer))
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				foreach (Transform item2 in t)
				{
					if (CalculateBounds(item2, ref encapsulated))
					{
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		public static void CalculateBounds(Renderer renderer, ref Bounds encapsulated)
		{
			if (!(renderer is ParticleSystemRenderer))
			{
				Bounds bounds = renderer.bounds;
				if (bounds.size == Vector3.zero && bounds.center != renderer.transform.position)
				{
					bounds = TransformBounds(renderer.transform.localToWorldMatrix, bounds);
				}
				else if (renderer is LineRenderer)
				{
					bounds = new Bounds(bounds.center, bounds.size * 0.25f);
				}
				if (encapsulated.center == Vector3.zero && encapsulated.size == Vector3.zero)
				{
					encapsulated = bounds;
					return;
				}
				encapsulated.Encapsulate(bounds.min);
				encapsulated.Encapsulate(bounds.max);
			}
		}

		public static Bounds TransformBounds(Matrix4x4 matrix, Bounds bounds)
		{
			Vector3 center = matrix.MultiplyPoint(bounds.center);
			Vector3 extents = bounds.extents;
			Vector3 vector = matrix.MultiplyVector(new Vector3(extents.x, 0f, 0f));
			Vector3 vector2 = matrix.MultiplyVector(new Vector3(0f, extents.y, 0f));
			Vector3 vector3 = matrix.MultiplyVector(new Vector3(0f, 0f, extents.z));
			extents.x = Mathf.Abs(vector.x) + Mathf.Abs(vector2.x) + Mathf.Abs(vector3.x);
			extents.y = Mathf.Abs(vector.y) + Mathf.Abs(vector2.y) + Mathf.Abs(vector3.y);
			extents.z = Mathf.Abs(vector.z) + Mathf.Abs(vector2.z) + Mathf.Abs(vector3.z);
			return new Bounds
			{
				center = center,
				extents = extents
			};
		}

		public static void SetBoxColliderAtributos(BoxCollider collider, float largo, float ancho, Vector3 localForward, bool debugDraw = false)
		{
			localForward = localForward.normalized;
			float num = largo + ancho * 0.5f;
			Vector3 vector = -localForward * (ancho * 0.25f);
			Vector3 vector2 = vector + localForward * num;
			collider.center = (vector + vector2) / 2f;
			collider.size = Vector3.one * ancho + localForward * (largo - ancho * 0.5f);
		}

		public static void PointToPointCollider(BoxCollider collider, Transform start, Transform end, float ancho, bool isNub, bool debugDraw = false)
		{
			if (end == null)
			{
				throw new ArgumentNullException("end", "end null reference.");
			}
			if (start == null)
			{
				throw new ArgumentNullException("start", "start null reference.");
			}
			if (collider == null)
			{
				throw new ArgumentNullException("collider", "collider null reference.");
			}
			PointToPointCollider(collider, start.position, end.position, ancho, isNub, debugDraw);
		}

		public static void PointToPointCollider(BoxCollider collider, Transform start, Vector3 end, float ancho, bool isNub, bool debugDraw = false)
		{
			if (start == null)
			{
				throw new ArgumentNullException("start", "start null reference.");
			}
			if (collider == null)
			{
				throw new ArgumentNullException("collider", "collider null reference.");
			}
			PointToPointCollider(collider, start.position, end, ancho, isNub, debugDraw);
		}

		public static void PointToPointCollider(BoxCollider collider, Vector3 start, Vector3 end, float ancho, bool isNub, bool debugDraw = false)
		{
			float largo = ((!isNub) ? Vector3.Distance(start, end) : (Vector3.Distance(start, end) - ancho * 0.25f));
			collider.transform.LookAt(end);
			Vector3 forward = Vector3.forward;
			SetBoxColliderAtributos(collider, largo, ancho, forward, debugDraw);
		}

		public static void CopyCollider(MeshCollider result, MeshCollider source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source", "source null reference.");
			}
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			if (source.sharedMaterial != null)
			{
				result.sharedMaterial = source.sharedMaterial;
			}
			else
			{
				result.sharedMaterial = null;
			}
			result.isTrigger = source.isTrigger;
			result.contactOffset = source.contactOffset;
			result.convex = source.convex;
			result.cookingOptions = source.cookingOptions;
			result.sharedMesh = source.sharedMesh;
		}

		public static void CopyCollider(Collider result, Collider source, float widthMod = 1f)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source", "source null reference.");
			}
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			if (result == source)
			{
				throw new InvalidOperationException();
			}
			if (source.sharedMaterial != null)
			{
				result.sharedMaterial = source.sharedMaterial;
			}
			else
			{
				result.sharedMaterial = null;
			}
			result.isTrigger = source.isTrigger;
			result.contactOffset = source.contactOffset;
			if (source is CapsuleCollider && result is CapsuleCollider)
			{
				CopyCollider((CapsuleCollider)result, (CapsuleCollider)source, widthMod);
				return;
			}
			if (source is BoxCollider && result is BoxCollider)
			{
				CopyCollider((BoxCollider)result, (BoxCollider)source, widthMod);
				return;
			}
			if (source is SphereCollider && result is SphereCollider)
			{
				CopyCollider((SphereCollider)result, (SphereCollider)source, widthMod);
				return;
			}
			if (source is MeshCollider && result is MeshCollider)
			{
				CopyCollider((MeshCollider)result, (MeshCollider)source, widthMod);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}

		public static void CopyCollider(BoxCollider result, BoxCollider source, float widthMod = 1f)
		{
			result.size = source.size;
			if (widthMod != 1f)
			{
				Vector3 size = result.size;
				size.x *= widthMod;
				result.size = size;
			}
			result.center = source.center;
		}

		public static void CopyCollider(SphereCollider result, SphereCollider source, float widthMod = 1f)
		{
			result.radius = source.radius * widthMod;
			result.center = source.center;
		}

		public static void CopyCollider(CapsuleCollider result, CapsuleCollider source, float widthMod = 1f)
		{
			result.radius = source.radius * widthMod;
			result.center = source.center;
			result.height = source.height;
			result.direction = source.direction;
		}

		public static void CopyCollider(MeshCollider result, MeshCollider source, float widthMod = 1f)
		{
			if (widthMod != 1f)
			{
				throw new NotSupportedException();
			}
			result.sharedMesh = source.sharedMesh;
		}

		public static bool TryGetHitFormCollider(Collider collider, Vector3 punto, Vector3 direction, bool castBothDirections, out RaycastHit hit, float distanceAdd = 0f, float distanceMod = 1f, bool debug = false, float addedDistanceOnFail = 1f)
		{
			bool queriesHitBackfaces = Physics.queriesHitBackfaces;
			bool flag = collider is MeshCollider mc && !mc.convex;
			bool changedBackfaces = flag != queriesHitBackfaces;
			if (changedBackfaces)
			{
				Physics.queriesHitBackfaces = flag;
			}
			castBothDirections = castBothDirections && !flag;
			try
			{
				if (direction.sqrMagnitude == 0f)
				{
					Debug.LogError("Direccion Es Zero");
				}
				direction = direction.normalized;
				float contactOffset = collider.contactOffset;
				if (distanceAdd == 0f)
				{
					distanceAdd = contactOffset;
				}
				float b = (contactOffset + distanceAdd) * 1.01f;
				float num = Mathf.Max(0.002f, b);
				for (int i = 0; i < 4; i++)
				{
					float num2 = num * distanceMod;
					num2 += num2 * ((float)i * addedDistanceOnFail);
					if (num2 == 0f)
					{
						Debug.LogError("Distance Es Zero");
					}
					Vector3 vector = direction * num2;
					Vector3 origin = punto - vector * 0.5f;
					Ray ray = new Ray(origin, direction);
					bool flag3 = collider.Raycast(ray, out hit, num2);
					if (debug)
					{
					}
					if (flag3)
					{
						return true;
					}
					if (castBothDirections)
					{
						vector = -vector;
						origin = punto - vector * 0.5f;
						ray = new Ray(origin, -direction);
						flag3 = collider.Raycast(ray, out hit, num2);
						if (debug)
						{
						}
						if (flag3)
						{
							return true;
						}
					}
				}
				hit = default(RaycastHit);
				return false;
			}
			finally
			{
				if (changedBackfaces)
				{
					Physics.queriesHitBackfaces = queriesHitBackfaces;
				}
			}
		}

		[Obsolete("", true)]
		public static bool ColliderCast(ContactPoint contact, out RaycastHit hit)
		{
			bool isNormalInverted;
			Ray r;
			float distance;
			return ColliderCast(contact.thisCollider, contact.point, contact.normal, out hit, out isNormalInverted, out r, out distance);
		}

		[Obsolete("", true)]
		public static bool ColliderCast(Collider col, Vector3 punto, Vector3 normal, out RaycastHit hit, float distanceMod = 1f, bool debug = false)
		{
			bool isNormalInverted;
			Ray r;
			float distance;
			return ColliderCast(col, punto, normal, out hit, out isNormalInverted, out r, out distance, distanceMod, debug);
		}

		[Obsolete("", true)]
		public static bool ColliderCast(Collider col, Vector3 punto, Vector3 normal, out RaycastHit hit, out bool isNormalInverted, out Ray r, out float distance, float distanceMod = 1f, bool debug = false)
		{
			float min = Mathf.Max(0.003f, col.contactOffset);
			distance = Mathf.Clamp(col.bounds.extents.magnitude * 0.333f, min, col.contactOffset + 0.01f) * distanceMod;
			if (normal == Vector3.zero)
			{
				normal = punto - col.bounds.center;
			}
			normal = normal.normalized;
			isNormalInverted = false;
			Vector3 origin = punto + normal * distance * 0.5f;
			r = new Ray(origin, -normal);
			bool flag = false;
			flag = col.Raycast(r, out hit, distance) && hit.collider != null;
			if (!flag)
			{
				origin = punto + -normal * distance * 0.5f;
				r = new Ray(origin, normal);
				flag = col.Raycast(r, out hit, distance) && hit.collider != null;
				if (flag)
				{
					isNormalInverted = true;
				}
			}
			return flag;
		}
	}
}
