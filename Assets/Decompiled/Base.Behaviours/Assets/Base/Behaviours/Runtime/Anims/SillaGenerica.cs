using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Anims
{
	public class SillaGenerica : AplicableCustomMonobehaviour, IRecostable
	{
		public enum Tipo
		{
			silla,
			camilla
		}

		public const float defaultEstatura = 1.816f;

		public const float defaultGotoDistance = 0.225f;

		[SerializeField]
		private float m_heightOffset;

		[SerializeField]
		private Tipo m_tipo;

		[Tooltip("Opcional")]
		[SerializeField]
		private Transform m_customPivot;

		[SerializeField]
		private Transform m_customGoto;

		[Tooltip("Opcional")]
		[SerializeField]
		private Transform m_customSuperficie;

		[Tooltip("Opcional")]
		[SerializeField]
		private Transform m_customEdge;

		[Tooltip("Opcional")]
		[SerializeField]
		private Transform m_customGround;

		[SerializeField]
		private Vector3 m_gotoLocalPosition;

		[SerializeField]
		private Vector3 m_superficieLocalPosition;

		[SerializeField]
		private Vector3 m_edgeLocalPosition;

		[SerializeField]
		private Vector3 m_groundLocalPosition;

		[SerializeField]
		private Vector3 m_edgeGroundLocalPosition;

		[SerializeField]
		private LayerMask m_groundLayers = 2048;

		private Vector3 m_gotoLocalDirection;

		private Vector3? m_forcedLocalIdlePosition;

		[NonSerialized]
		private bool m_initiated;

		[Header("Calcule config")]
		[SerializeField]
		private bool m_UsarBounds = true;

		[Obsolete("usar root")]
		public new object transform { get; }

		public Transform pivot
		{
			get
			{
				if (!(m_customPivot != null))
				{
					return base.transform;
				}
				return m_customPivot;
			}
		}

		public Vector3 gotoWorldPositon => pivot.TransformPoint(m_gotoLocalDirection);

		public float gotoWorldRadius => Vector3.Distance(gotoWorldPositon, groundWorldPositon);

		public Vector3 idleRootWorldPositon
		{
			get
			{
				if (!m_forcedLocalIdlePosition.HasValue)
				{
					return edgeGroundWorldPositon + pivot.forward * 0.15f;
				}
				return pivot.TransformPoint(m_forcedLocalIdlePosition.Value);
			}
		}

		public Vector3 edgeGroundWorldPositon => pivot.TransformPoint(m_edgeGroundLocalPosition);

		public Vector3 superficieWorldPositon => pivot.TransformPoint(m_superficieLocalPosition);

		public Vector3 edgeWorldPositon => pivot.TransformPoint(m_edgeLocalPosition);

		public Vector3 groundWorldPositon => pivot.TransformPoint(m_groundLocalPosition);

		public Quaternion worldRotation => pivot.rotation;

		public Vector3 worldForward => pivot.forward;

		public Vector3 worldUp => pivot.up;

		public float worldAltura => Vector3.Distance(superficieWorldPositon, groundWorldPositon);

		public virtual bool usaDinamicOffset => false;

		public virtual Vector3 dinamicOffset => Vector3.zero;

		public virtual float IsOnGotoPositionRadiusMod => 1f;

		public event Action<ICharacter> updatedGoto;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Init();
		}

		public void Init()
		{
			if (!m_initiated)
			{
				if (m_customGoto != null)
				{
					m_gotoLocalPosition = pivot.InverseTransformPoint(m_customGoto.position);
				}
				if (m_customSuperficie != null)
				{
					m_superficieLocalPosition = pivot.InverseTransformPoint(m_customSuperficie.position);
				}
				if (m_customEdge != null)
				{
					m_edgeLocalPosition = pivot.InverseTransformPoint(m_customEdge.position);
				}
				if (m_customGround != null)
				{
					m_groundLocalPosition = pivot.InverseTransformPoint(m_customGround.position);
				}
				if (m_gotoLocalPosition == Vector3.zero || ExtendedMonoBehaviour.AlmostEqual(m_gotoLocalPosition, pivot.position))
				{
					Debug.LogError("no se pudo calcular goto de silla");
				}
				if (m_superficieLocalPosition == Vector3.zero || ExtendedMonoBehaviour.AlmostEqual(m_superficieLocalPosition, pivot.position))
				{
					Debug.LogError("no se pudo calcular superficie de silla");
				}
				if (m_edgeLocalPosition == Vector3.zero || ExtendedMonoBehaviour.AlmostEqual(m_edgeLocalPosition, pivot.position))
				{
					Debug.LogError("no se pudo calcular el borde de silla");
				}
				UpdateGoto(1f);
				m_initiated = true;
			}
		}

		public void ForceLocalPivotPosition(Vector3? localPoint)
		{
			m_forcedLocalIdlePosition = localPoint;
		}

		public virtual void UpdateGoto(ICharacter sentador)
		{
			float mod = sentador.estatura / 1.816f;
			UpdateGoto(mod);
			this.updatedGoto?.Invoke(sentador);
		}

		public void UpdateGoto(float mod)
		{
			m_gotoLocalDirection = (m_gotoLocalPosition - m_groundLocalPosition) * mod * WorldAGotoDistanceMod();
		}

		private float WorldAGotoDistanceMod()
		{
			return m_tipo switch
			{
				Tipo.silla => 1f, 
				Tipo.camilla => 1.1f, 
				_ => throw new ArgumentOutOfRangeException(m_tipo.ToString()), 
			};
		}

		public bool IsOnGotoPosition(ICharacter sentador, float radiusMod = 1.5f)
		{
			float num = sentador.estatura / 1.816f * radiusMod * IsOnGotoPositionRadiusMod;
			float num2 = gotoWorldRadius * num;
			return Vector3.Distance(sentador.posicion, groundWorldPositon) < num2;
		}

		private void OnDrawGizmosSelected()
		{
			if (m_gotoLocalDirection == Vector3.zero)
			{
				UpdateGoto(1f);
			}
			Vector3 up = pivot.up;
			DebugExtension.DrawCircle(superficieWorldPositon, up, Color.cyan, 0.1125f);
			DebugExtension.DrawCircle(groundWorldPositon, up, Color.cyan, 0.1125f);
			Gizmos.DrawLine(superficieWorldPositon, groundWorldPositon);
			Gizmos.color = Color.red;
			Gizmos.DrawLine(edgeWorldPositon, superficieWorldPositon);
			Gizmos.DrawLine(edgeWorldPositon, edgeGroundWorldPositon);
			DebugExtension.DrawPoint(pivot.TransformPoint(m_gotoLocalPosition), 0.1f);
			DebugExtension.DrawCircle(idleRootWorldPositon, up, Color.cyan, 0.15f);
			DebugExtension.DrawCircle(gotoWorldPositon, up, Color.green, 0.225f);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Calcule Ground Altura",
				playTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			m_gotoLocalDirection = Vector3.zero;
			Transform transform = base.transform;
			Collider[] componentsInChildren = transform.GetComponentsInChildren<Collider>();
			Vector3 up = pivot.up;
			Vector3 forward = pivot.forward;
			if (m_customSuperficie == null)
			{
				List<RaycastHit> list = new List<RaycastHit>();
				Vector3 origin = ((!m_UsarBounds) ? (pivot.position + up * 2f) : (Enumerable.Aggregate(seed: new Bounds(pivot.position, Vector3.one * 0.01f), source: componentsInChildren.Select((Collider c) => c.bounds), func: delegate(Bounds a, Bounds b)
				{
					a.Encapsulate(b);
					return a;
				}).center + up * 2f));
				Ray ray = new Ray(origin, -up);
				Collider[] array = componentsInChildren;
				for (int num = 0; num < array.Length; num++)
				{
					if (array[num].Raycast(ray, out var hitInfo, 20f) && hitInfo.distance > 0f)
					{
						list.Add(hitInfo);
					}
				}
				if (list.Count > 0)
				{
					float num2 = float.MinValue;
					m_superficieLocalPosition = Vector3.zero;
					foreach (RaycastHit item in list)
					{
						if ((Math3d.ProjectPointOnLine(pivot.position, up, item.point) - pivot.position).magnitude > num2)
						{
							m_superficieLocalPosition = item.point;
						}
					}
					m_superficieLocalPosition.y += m_heightOffset;
					m_superficieLocalPosition = pivot.InverseTransformPoint(m_superficieLocalPosition);
				}
			}
			else
			{
				m_superficieLocalPosition = pivot.InverseTransformPoint(m_customSuperficie.position);
			}
			RaycastHit[] array2 = Physics.SphereCastAll(superficieWorldPositon + up * 2f, 0.005f, -up, 20f, m_groundLayers, QueryTriggerInteraction.Ignore);
			int num3 = 0;
			Vector3 zero = Vector3.zero;
			RaycastHit[] array3 = array2;
			for (int num = 0; num < array3.Length; num++)
			{
				RaycastHit raycastHit = array3[num];
				if (raycastHit.distance > 0f && !raycastHit.collider.transform.IsChildOf(transform))
				{
					num3++;
					zero += raycastHit.point;
				}
			}
			if (num3 > 0)
			{
				m_groundLocalPosition = zero / num3;
				m_groundLocalPosition = pivot.InverseTransformPoint(m_groundLocalPosition);
			}
			bool flag = true;
			Vector3 vector = forward * 0.001f;
			int num4 = 0;
			Vector3 position = Vector3.zero;
			while (flag)
			{
				flag = false;
				try
				{
					array3 = Physics.RaycastAll(superficieWorldPositon + up * 2f + vector * num4, -up, 20f, -1, QueryTriggerInteraction.Ignore);
					for (int num = 0; num < array3.Length; num++)
					{
						RaycastHit raycastHit2 = array3[num];
						if (raycastHit2.collider.transform.IsChildOf(transform))
						{
							position = raycastHit2.point;
							flag = true;
							break;
						}
					}
				}
				finally
				{
					num4++;
				}
			}
			m_edgeLocalPosition = pivot.InverseTransformPoint(position);
			Vector3 vector2 = Math3d.ProjectPointOnPlane(up, groundWorldPositon, edgeWorldPositon);
			Vector3 normalized = (vector2 - groundWorldPositon).normalized;
			m_gotoLocalPosition = vector2 + normalized * 0.225f;
			m_gotoLocalPosition = pivot.InverseTransformPoint(m_gotoLocalPosition);
			m_edgeGroundLocalPosition = pivot.InverseTransformPoint(vector2);
		}
	}
}
