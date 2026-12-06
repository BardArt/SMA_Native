using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Runtime.Guias;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.SystemasLocales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita
{
	public class LabioPointCollider : BodyPartCollider
	{
		[Serializable]
		public class Configuracion
		{
			public PhysicsMaterial material;

			public float radius = 0.0075f;

			[Obsolete]
			[HideInInspector]
			public float radiusMod = 1f;

			public float initialRadiusMod = 1f;

			public float penetratedRadiusMod = 1f;

			[ReadOnlyUI]
			[SerializeField]
			private float m_currentRadiusMod = 1f;

			public float currentRadiusMod => m_currentRadiusMod;

			public void UpdateRadiusMod(float penetrationAnchuraW, bool smooth)
			{
				float b = Mathf.Lerp(initialRadiusMod, penetratedRadiusMod, penetrationAnchuraW);
				if (smooth)
				{
					m_currentRadiusMod = Mathf.Lerp(m_currentRadiusMod, b, Time.deltaTime * 5f);
				}
				else
				{
					m_currentRadiusMod = b;
				}
			}
		}

		private SphereCollider m_collider;

		private HashSet<Collider> m_misColliders;

		public Configuracion configuracion = new Configuracion();

		[SerializeField]
		[ReadOnlyUI]
		private float m_escala;

		[SerializeField]
		[ReadOnlyUI]
		private string m_boneGuiaName;

		[SerializeField]
		[ReadOnlyUI]
		private string m_guiaNameForward;

		[SerializeField]
		[ReadOnlyUI]
		private string m_guiaNameEdge;

		[SerializeField]
		[ReadOnlyUI]
		private LabioPoint m_punto;

		private CollecionDeGuiasSlaveChildOf m_boneGuias;

		private SysLocSkinShapeVertexTransforms m_guias;

		private LabioPointColliderOverStretchFixer m_fixer;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.onAI2;

		public float escala => m_escala;

		protected override HashSet<Collider> misColliders => m_misColliders;

		public override float contactOffset => 0.001f;

		public SphereCollider main => m_collider;

		public LabioPoint punto => m_punto;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
			SetInicializable();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Animator bodyAnimator = this.GetRoot().bodyAnimator;
			Renderer renderer = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerRenderer(bodyAnimator, MapaSingleton<MapaSingletonDeMainSkins>.instance.body);
			m_boneGuias = renderer.GetComponentInChildren<CollecionDeGuiasSlaveChildOf>();
			m_guias = renderer.GetComponentInChildren<SysLocSkinShapeVertexTransforms>();
			if (m_boneGuias == null)
			{
				throw new ArgumentNullException("m_boneGuias", "m_boneGuias null reference.");
			}
			if (m_guias == null)
			{
				throw new ArgumentNullException("m_guias", "m_guias null reference.");
			}
			m_collider = this.GetComponentNotNull<SphereCollider>();
			if (configuracion.material != null)
			{
				m_collider.sharedMaterial = configuracion.material;
			}
			configuracion.UpdateRadiusMod(0f, smooth: false);
			m_collider.radius = configuracion.radius * configuracion.currentRadiusMod;
			m_misColliders = new HashSet<Collider> { m_collider };
			initColliders();
			m_fixer = this.GetComponentNotNull<LabioPointColliderOverStretchFixer>();
		}

		public void Init(string boneGuiaName, string guiaNameForward, string guiaNameEdge, LabioPoint Punto)
		{
			m_boneGuiaName = boneGuiaName;
			m_guiaNameForward = guiaNameForward;
			m_guiaNameEdge = guiaNameEdge;
			if (Punto == null)
			{
				throw new ArgumentNullException("Punto", "Punto null reference.");
			}
			m_punto = Punto;
			Initialize();
			ManualStart();
		}

		public override void OnUpdateEvent1()
		{
			if (m_guias.initiated)
			{
				if (!m_guias.transPorNombre.TryGetValue(m_guiaNameForward, out var value))
				{
					throw new InvalidOperationException();
				}
				if (!m_guias.transPorNombre.TryGetValue(m_guiaNameEdge, out var value2))
				{
					throw new InvalidOperationException();
				}
				Vector3 position = value.position;
				Vector3 forward = value2.position - position;
				Vector3 vector = Vector3.Cross(value.forward, value2.forward);
				Vector3 normalized = Vector3.Cross(forward.normalized, vector.normalized).normalized;
				Quaternion quaternion = Quaternion.LookRotation(forward, -normalized);
				quaternion *= Quaternion.AngleAxis(45f, -Vector3.right);
				Vector3 position2 = position + quaternion * Vector3.forward * forward.magnitude * 0.70710677f;
				Transform transform = m_collider.transform;
				Vector3 vector2 = transform.InverseTransformPoint(position2);
				Vector3 vector3 = transform.InverseTransformPoint(position);
				m_collider.center = vector2;
				m_collider.radius = (vector2 - vector3).magnitude * configuracion.currentRadiusMod;
				m_escala = transform.lossyScale.Escala();
			}
		}
	}
}
