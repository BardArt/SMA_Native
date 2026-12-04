using System;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.Checkers.Abstracts
{
	public abstract class InteraccionChecker : CustomUpdatedMonobehaviourBase
	{
		[Serializable]
		public struct Checking
		{
			public bool player;

			public bool walls;

			public bool ground;

			public bool toRagdols;

			public static Checking SoloPlayer()
			{
				return new Checking
				{
					player = true,
					walls = false,
					ground = false,
					toRagdols = false
				};
			}

			[Obsolete("", true)]
			public static Checking TodosMenosPlayer()
			{
				return new Checking
				{
					player = false,
					walls = true,
					ground = true,
					toRagdols = true
				};
			}

			public int GetLayerMask(int defaults)
			{
				ConfiguracionGlobal instance = MapaSingleton<ConfiguracionGlobal>.instance;
				int num = defaults;
				if (player)
				{
					num |= instance.layers.layerMaskRagdolls;
					num |= instance.layers.layerMaskCharacters;
				}
				if (walls)
				{
					num |= instance.layers.layerMaskWalls;
				}
				if (ground)
				{
					num |= instance.layers.layerMaskGround;
				}
				if (toRagdols)
				{
					num |= instance.layers.layerMaskAgainstRagdolls;
				}
				return num;
			}
		}

		public bool checkOnPuedeEjecutarse = true;

		public Checking checking;

		public LayerMask extraLayerMask = 0;

		private IAnimatorCharacter m_currentCharacter;

		protected Interaccion m_Interaccion;

		private static Collider[] m_collidersTemp = new Collider[100];

		public IAnimatorCharacter currentCharacter => m_currentCharacter;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			checking = new Checking
			{
				player = false,
				walls = true,
				ground = true,
				toRagdols = true
			};
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Interaccion = GetComponentInParent<Interaccion>();
			if (m_Interaccion == null)
			{
				throw new ArgumentNullException("m_Interaccion", "m_Interaccion null reference.");
			}
			m_Interaccion.checkObstacles += Inter_onPuedeEjecutarse;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (!(m_Interaccion == null))
			{
				m_Interaccion.checkObstacles -= Inter_onPuedeEjecutarse;
			}
		}

		private void Inter_onPuedeEjecutarse(Interaccion.AbortingArgs args, object sender)
		{
			if (!checkOnPuedeEjecutarse)
			{
				return;
			}
			if (m_Interaccion != args.interaccion)
			{
				Debug.LogException(new InvalidOperationException(), this);
				return;
			}
			m_currentCharacter = args?.interaccion?.owner?.character as IAnimatorCharacter;
			if (m_currentCharacter == null)
			{
				m_currentCharacter = (args?.interaccion?.user as Component).GetComponentEnRoot<IAnimatorCharacter>();
			}
			if (m_currentCharacter == null)
			{
				Debug.LogException(new NullReferenceException("m_currentCharacter"), this);
			}
			else if (DoCheck())
			{
				args.Abort();
			}
		}

		public abstract bool DoCheck();

		public abstract bool DoCheck(out Transform obstacle, out Vector3 worldPosition);

		public bool DoCheck(IAnimatorCharacter onCharacter)
		{
			if (onCharacter == null)
			{
				throw new ArgumentNullException("onCharacter", "onCharacter null reference.");
			}
			m_currentCharacter = onCharacter;
			return DoCheck();
		}

		public bool DoCheck(IAnimatorCharacter onCharacter, out Transform obstacle, out Vector3 worldPosition)
		{
			if (onCharacter == null)
			{
				throw new ArgumentNullException("onCharacter", "onCharacter null reference.");
			}
			m_currentCharacter = onCharacter;
			return DoCheck(out obstacle, out worldPosition);
		}

		protected static void GetRadiusAndWorldCenter(Collider collider, out float radius, out Vector3 worldCenter)
		{
			Vector3 center;
			if (collider is BoxCollider)
			{
				BoxCollider boxCollider = (BoxCollider)collider;
				radius = boxCollider.size.Middle();
				center = boxCollider.center;
			}
			else if (collider is SphereCollider)
			{
				SphereCollider sphereCollider = (SphereCollider)collider;
				radius = sphereCollider.radius;
				center = sphereCollider.center;
			}
			else
			{
				if (!(collider is CapsuleCollider))
				{
					throw new ArgumentOutOfRangeException();
				}
				CapsuleCollider capsuleCollider = (CapsuleCollider)collider;
				radius = Mathf.Max(capsuleCollider.radius, capsuleCollider.height * 0.5f);
				center = capsuleCollider.center;
			}
			worldCenter = collider.transform.TransformPoint(center);
		}

		protected static float GetRadius(Collider collider)
		{
			if (collider is BoxCollider)
			{
				return ((BoxCollider)collider).size.Middle();
			}
			if (collider is SphereCollider)
			{
				return ((SphereCollider)collider).radius;
			}
			if (collider is CapsuleCollider)
			{
				CapsuleCollider capsuleCollider = (CapsuleCollider)collider;
				return Mathf.Max(capsuleCollider.radius, capsuleCollider.height * 0.5f);
			}
			throw new ArgumentOutOfRangeException();
		}

		protected static Vector3 GetWorldCenter(Collider collider)
		{
			Vector3 center;
			if (collider is BoxCollider)
			{
				center = ((BoxCollider)collider).center;
			}
			else if (collider is SphereCollider)
			{
				center = ((SphereCollider)collider).center;
			}
			else
			{
				if (!(collider is CapsuleCollider))
				{
					throw new ArgumentOutOfRangeException();
				}
				center = ((CapsuleCollider)collider).center;
			}
			return collider.transform.TransformPoint(center);
		}

		protected static bool CheckCollider(Collider collider, Transform pose, int layerMask, QueryTriggerInteraction queryTriggerInteraction, float sizeMod = 1f, bool debugDraw = false)
		{
			if (collider is CapsuleCollider)
			{
				return checkCollider((CapsuleCollider)collider, pose, layerMask, queryTriggerInteraction, sizeMod, debugDraw);
			}
			if (collider is BoxCollider)
			{
				return checkCollider((BoxCollider)collider, pose, layerMask, queryTriggerInteraction, sizeMod, debugDraw);
			}
			if (collider is SphereCollider)
			{
				return checkCollider((SphereCollider)collider, pose, layerMask, queryTriggerInteraction, sizeMod, debugDraw);
			}
			throw new ArgumentOutOfRangeException();
		}

		private static bool checkCollider(CapsuleCollider collider, Transform pose, int layerMask, QueryTriggerInteraction queryTriggerInteraction, float sizeMod = 1f, bool debugDraw = false)
		{
			Vector3 vector = collider.direction switch
			{
				0 => Vector3.right, 
				1 => Vector3.up, 
				2 => Vector3.forward, 
				_ => throw new ArgumentOutOfRangeException(collider.direction.ToString()), 
			};
			float num = collider.height / 2f - collider.radius;
			Vector3 position = collider.center + vector * num;
			Vector3 position2 = collider.center - vector * num;
			float num2 = pose.lossyScale.Escala();
			bool flag = Physics.CheckCapsule(pose.TransformPoint(position), pose.TransformPoint(position2), num2 * sizeMod * collider.radius, layerMask, queryTriggerInteraction);
			if (debugDraw)
			{
				if (!flag)
				{
					_ = Color.green;
				}
				else
				{
					_ = Color.red;
				}
			}
			return flag;
		}

		private static bool checkCollider(SphereCollider collider, Transform pose, int layerMask, QueryTriggerInteraction queryTriggerInteraction, float sizeMod = 1f, bool debugDraw = false)
		{
			float num = pose.lossyScale.Escala();
			bool flag = Physics.CheckSphere(pose.TransformPoint(collider.center), num * sizeMod * collider.radius, layerMask, queryTriggerInteraction);
			if (debugDraw)
			{
				if (!flag)
				{
					_ = Color.green;
				}
				else
				{
					_ = Color.red;
				}
			}
			return flag;
		}

		private static bool checkCollider(BoxCollider collider, Transform pose, int layerMask, QueryTriggerInteraction queryTriggerInteraction, float sizeMod = 1f, bool debugDraw = false)
		{
			Vector3 halfExtents = Vector3.Scale(pose.lossyScale, collider.size) * 0.5f * sizeMod;
			bool flag = Physics.CheckBox(pose.TransformPoint(collider.center), halfExtents, pose.rotation, layerMask, queryTriggerInteraction);
			if (debugDraw)
			{
				if (!flag)
				{
					_ = Color.green;
				}
				else
				{
					_ = Color.red;
				}
			}
			return flag;
		}

		protected static bool CheckCollider(Collider collider, Transform pose, int layerMask, QueryTriggerInteraction queryTriggerInteraction, Func<Collider, bool> colliderEsValido, out Collider hitted, float sizeMod = 1f, bool debugDraw = false)
		{
			if (collider is CapsuleCollider)
			{
				return checkCollider((CapsuleCollider)collider, pose, layerMask, queryTriggerInteraction, colliderEsValido, out hitted, sizeMod, debugDraw);
			}
			if (collider is BoxCollider)
			{
				return checkCollider((BoxCollider)collider, pose, layerMask, queryTriggerInteraction, colliderEsValido, out hitted, sizeMod, debugDraw);
			}
			if (collider is SphereCollider)
			{
				return checkCollider((SphereCollider)collider, pose, layerMask, queryTriggerInteraction, colliderEsValido, out hitted, sizeMod, debugDraw);
			}
			throw new ArgumentOutOfRangeException();
		}

		private static bool checkCollider(CapsuleCollider collider, Transform pose, int layerMask, QueryTriggerInteraction queryTriggerInteraction, Func<Collider, bool> colliderEsValido, out Collider hitted, float sizeMod = 1f, bool debugDraw = false)
		{
			hitted = null;
			int num = 0;
			try
			{
				Vector3 vector = collider.direction switch
				{
					0 => Vector3.right, 
					1 => Vector3.up, 
					2 => Vector3.forward, 
					_ => throw new ArgumentOutOfRangeException(collider.direction.ToString()), 
				};
				float num2 = collider.height / 2f - collider.radius;
				Vector3 position = collider.center + vector * num2;
				Vector3 position2 = collider.center - vector * num2;
				float num3 = pose.lossyScale.Escala();
				num = Physics.OverlapCapsuleNonAlloc(pose.TransformPoint(position), pose.TransformPoint(position2), num3 * sizeMod * collider.radius, m_collidersTemp, layerMask, queryTriggerInteraction);
				for (int i = 0; i < num; i++)
				{
					Collider collider2 = m_collidersTemp[i];
					if (colliderEsValido(collider2))
					{
						hitted = collider2;
						break;
					}
				}
				if (debugDraw)
				{
					if (!(hitted != null))
					{
						_ = Color.green;
					}
					else
					{
						_ = Color.red;
					}
				}
				return hitted != null;
			}
			finally
			{
				Array.Clear(m_collidersTemp, 0, num);
			}
		}

		private static bool checkCollider(SphereCollider collider, Transform pose, int layerMask, QueryTriggerInteraction queryTriggerInteraction, Func<Collider, bool> colliderEsValido, out Collider hitted, float sizeMod = 1f, bool debugDraw = false)
		{
			hitted = null;
			int num = 0;
			try
			{
				float num2 = pose.lossyScale.Escala();
				num = Physics.OverlapSphereNonAlloc(pose.TransformPoint(collider.center), num2 * sizeMod * collider.radius, m_collidersTemp, layerMask, queryTriggerInteraction);
				for (int i = 0; i < num; i++)
				{
					Collider collider2 = m_collidersTemp[i];
					if (colliderEsValido(collider2))
					{
						hitted = collider2;
						break;
					}
				}
				if (debugDraw)
				{
					if (!(hitted != null))
					{
						_ = Color.green;
					}
					else
					{
						_ = Color.red;
					}
				}
				return hitted != null;
			}
			finally
			{
				Array.Clear(m_collidersTemp, 0, num);
			}
		}

		private static bool checkCollider(BoxCollider collider, Transform pose, int layerMask, QueryTriggerInteraction queryTriggerInteraction, Func<Collider, bool> colliderEsValido, out Collider hitted, float sizeMod = 1f, bool debugDraw = false)
		{
			hitted = null;
			int num = 0;
			try
			{
				Vector3 halfExtents = Vector3.Scale(pose.lossyScale, collider.size) * 0.5f * sizeMod;
				num = Physics.OverlapBoxNonAlloc(pose.TransformPoint(collider.center), halfExtents, m_collidersTemp, pose.rotation, layerMask, queryTriggerInteraction);
				for (int i = 0; i < num; i++)
				{
					Collider collider2 = m_collidersTemp[i];
					if (colliderEsValido(collider2))
					{
						hitted = collider2;
						break;
					}
				}
				if (debugDraw)
				{
					if (!(hitted != null))
					{
						_ = Color.green;
					}
					else
					{
						_ = Color.red;
					}
				}
				return hitted != null;
			}
			finally
			{
				Array.Clear(m_collidersTemp, 0, num);
			}
		}
	}
}
