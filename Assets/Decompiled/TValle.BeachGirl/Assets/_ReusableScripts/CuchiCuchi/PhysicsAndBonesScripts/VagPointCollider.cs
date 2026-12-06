using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public class VagPointCollider : BodyPartCollider
	{
		[Serializable]
		public class Configuracion
		{
			[NonSerialized]
			[Obsolete("ahora se usa la profundidad de la vag", true)]
			public Vector3 center = new Vector3(0f, 0f, -0.05f);

			public int direction = 2;

			[NonSerialized]
			[Obsolete("ahora se usa la profundidad de la vag", true)]
			public float height = 0.1f;

			[Obsolete]
			[HideInInspector]
			public float radius = 0.008f;

			[Obsolete]
			[HideInInspector]
			public float offset = 1f;

			public PhysicsMaterial material;

			public AperuraConfig aperuraConfig;

			public float initialRadius = 0.008f;

			public float initialOffset = 1f;

			public float penetratedRadius = 0.008f;

			public float penetratedOffset = 1f;
		}

		[Serializable]
		public class AperuraConfig
		{
			[Range(0f, 90f)]
			public float angleV4 = 3.4f;

			public int direction = 2;

			public float largo = 0.012f;

			public float radius = 0.008f;

			public float colliderSecundarioAngleMod => angleV4 / 90f;
		}

		[SerializeField]
		protected GlobalUpdater.UpdateType m_UpdateEvent = GlobalUpdater.UpdateType.fixedUpdate1;

		private Vector3 m_localDirCentroHaciaAfuera;

		[ReadOnlyUI]
		[SerializeField]
		private Circular8BoneChain.Punto m_puntoEnum;

		private VagHole m_VagHole;

		private Transform m_coliderSegundarioTransform;

		private CapsuleCollider m_wallCollider;

		private CapsuleCollider m_apertureCollider;

		private HashSet<Collider> m_misColliders;

		private float m_magnitudInicial;

		public Configuracion configuracion = new Configuracion();

		public GlobalUpdater.UpdateType updateEvent
		{
			get
			{
				return m_UpdateEvent;
			}
			set
			{
				m_UpdateEvent = value;
			}
		}

		public sealed override int updateEvent1Index => (int)m_UpdateEvent;

		public Transform coliderSegundarioTransform => m_coliderSegundarioTransform;

		public Collider wallCollider => m_wallCollider;

		public Collider apertureCollider => m_apertureCollider;

		protected BoneStretchedChain.HoleConfig holeConfig => m_VagHole.holeConfig;

		protected override HashSet<Collider> misColliders => m_misColliders;

		public override float contactOffset => 0.001f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public void ActualizarAperturaDireccionPorDefecto(Vector3 worldDirection)
		{
			coliderSegundarioTransform.forward = worldDirection;
		}

		public void CrearColliders(VagHole vagHole, Circular8BoneChain.Punto p)
		{
			m_puntoEnum = p;
			m_VagHole = vagHole;
			CapsuleCollider componentNotNull = this.GetComponentNotNull<CapsuleCollider>();
			m_wallCollider = componentNotNull;
			ConfigurarCollider(vagHole.centroDePuntos.position);
		}

		public void InitColliders()
		{
			m_misColliders = new HashSet<Collider> { m_wallCollider };
			if (m_apertureCollider != null)
			{
				m_misColliders.Add(m_apertureCollider);
			}
			initColliders();
		}

		public void CrearColliderApertura(VagHole vagHole)
		{
			CrearTrasnformApertura();
			ConfigurarColliderApertura(m_apertureCollider = m_coliderSegundarioTransform.GetComponentNotNull<CapsuleCollider>());
		}

		public override void OnUpdateEvent1()
		{
			if ((bool)coliderSegundarioTransform)
			{
				AcualizarSegundarioScala();
			}
		}

		private float ObtenerMagnitudDeDireccionClitBaseA12()
		{
			Transform clitBaseTransform = m_VagHole.clitBaseTransform;
			return base.transform.InverseTransformPoint(clitBaseTransform.position).magnitude;
		}

		private float ObtenerMagnitudDeDireccionClitBaseACentro()
		{
			Transform clitBaseTransform = m_VagHole.clitBaseTransform;
			return m_VagHole.centroDePuntos.InverseTransformPoint(clitBaseTransform.position).magnitude;
		}

		private float ObtenerMagnitudDeDireccionPuntoACentro()
		{
			Transform centroDePuntos = m_VagHole.centroDePuntos;
			return base.transform.InverseTransformPoint(centroDePuntos.position).magnitude;
		}

		public void AcualizarSegundarioScala()
		{
			float num = ObtenerMagnitudDeDireccionClitBaseA12();
			float num2 = ObtenerMagnitudDeDireccionClitBaseACentro();
			float num3 = ObtenerMagnitudDeDireccionPuntoACentro();
			float num4 = num / m_magnitudInicial;
			if (num3 >= num2)
			{
				num4 = 0f;
			}
			if (!float.IsNaN(num4))
			{
				m_coliderSegundarioTransform.localScale = new Vector3(1f, 1f, num4);
			}
		}

		private void ConfigurarCollider(Vector3 wCentroDePuntos)
		{
			Vector3 direction = base.transform.position - wCentroDePuntos;
			m_localDirCentroHaciaAfuera = base.transform.InverseTransformDirection(direction).normalized;
			m_wallCollider.direction = configuracion.direction;
			m_wallCollider.sharedMaterial = configuracion.material;
			UpdateCollider(0f, smooth: false);
		}

		private Vector3 GetPenetratedLocalOffset()
		{
			return m_localDirCentroHaciaAfuera * configuracion.penetratedOffset * configuracion.penetratedRadius;
		}

		private Vector3 GetInitialLocalOffset()
		{
			return m_localDirCentroHaciaAfuera * configuracion.initialOffset * configuracion.initialRadius;
		}

		public Vector3 GetAddedLocalOffset()
		{
			return GetPenetratedLocalOffset() - m_localDirCentroHaciaAfuera * configuracion.penetratedRadius;
		}

		public Vector3 GetEdgeOfColliderWorldPosition()
		{
			Vector3 addedLocalOffset = GetAddedLocalOffset();
			return base.transform.TransformPoint(addedLocalOffset);
		}

		public void UpdateCollider(float penetrationAnchuraW, bool smooth)
		{
			Vector3 vector = new Vector3(0f, 0f, holeConfig.wallCollidersProfundidad * -0.5f);
			Vector3 vector2 = Vector3.Lerp(GetInitialLocalOffset(), GetPenetratedLocalOffset(), penetrationAnchuraW);
			if (smooth)
			{
				Vector3 vector3 = Vector3.Lerp(m_wallCollider.center - vector, vector2, Time.deltaTime * 5f);
				m_wallCollider.center = vector + vector3;
			}
			else
			{
				m_wallCollider.center = vector + vector2;
			}
			m_wallCollider.height = holeConfig.wallCollidersProfundidad;
			float num = Mathf.Lerp(configuracion.initialRadius, configuracion.penetratedRadius, penetrationAnchuraW);
			if (smooth)
			{
				m_wallCollider.radius = Mathf.Lerp(m_wallCollider.radius, num, Time.deltaTime * 5f);
			}
			else
			{
				m_wallCollider.radius = num;
			}
		}

		private void ConfigurarColliderApertura(CapsuleCollider collider)
		{
			m_coliderSegundarioTransform.localScale = Vector3.one;
			float magnitudInicial = ObtenerMagnitudDeDireccionClitBaseA12();
			float num = (m_magnitudInicial = magnitudInicial);
			collider.center = new Vector3(0f, 0f, num * 0.5f - configuracion.aperuraConfig.radius);
			collider.direction = configuracion.aperuraConfig.direction;
			collider.height = num;
			collider.radius = configuracion.aperuraConfig.radius;
			collider.sharedMaterial = configuracion.material;
		}

		private void CrearTrasnformApertura()
		{
			Transform transform = base.transform;
			Transform centroDePuntos = m_VagHole.centroDePuntos;
			Vector3 normalized = (transform.position - centroDePuntos.position).normalized;
			Vector3 worldOutHoleDirection = m_VagHole.worldOutHoleDirection;
			Vector3 normalized2 = Vector3.Slerp(normalized, worldOutHoleDirection, configuracion.aperuraConfig.colliderSecundarioAngleMod).normalized;
			float num = 1f;
			float num2 = 1f;
			Circular8BoneChain.Punto puntoEnum = m_puntoEnum;
			if (puntoEnum == Circular8BoneChain.Punto._130 || puntoEnum == Circular8BoneChain.Punto._1030)
			{
				num *= 1.5f;
				num2 *= 0.5f;
			}
			Transform transform2 = new GameObject(base.name + "_ColliderDeApertura").transform;
			transform2.gameObject.layer = base.gameObject.layer;
			transform2.parent = transform;
			transform2.position = transform.position - transform.forward * configuracion.aperuraConfig.radius * num2 + normalized2 * configuracion.aperuraConfig.radius * num;
			transform2.rotation = Quaternion.LookRotation(normalized2, worldOutHoleDirection);
			m_coliderSegundarioTransform = transform2;
		}
	}
}
