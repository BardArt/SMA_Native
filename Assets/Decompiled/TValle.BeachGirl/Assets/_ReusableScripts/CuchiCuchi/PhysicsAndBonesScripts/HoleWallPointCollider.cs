using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	public class HoleWallPointCollider : BodyPartCollider
	{
		[Serializable]
		public class Configuracion
		{
			public int direction = 2;

			[Obsolete]
			[HideInInspector]
			public float radius = 0.006f;

			[Obsolete]
			[HideInInspector]
			public float offset = 1f;

			public PhysicsMaterial material;

			public float initialRadius = 0.006f;

			public float initialOffset = 1f;

			public float penetratedRadius = 0.006f;

			public float penetratedOffset = 1f;
		}

		private BoneStretchedChain m_Hole;

		private CapsuleCollider m_wallCollider;

		private HashSet<Collider> m_misColliders;

		private Vector3 m_localDirCentroHaciaAfuera;

		private float m_magnitudInicial;

		public Configuracion configuracion = new Configuracion();

		public Collider wallCollider => m_wallCollider;

		protected BoneStretchedChain.HoleConfig holeConfig => m_Hole.holeConfig;

		protected override HashSet<Collider> misColliders => m_misColliders;

		public override float contactOffset => 0.001f;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}

		public void CrearColliders(BoneStretchedChain hole, Vector3 localPlane, int puntoID)
		{
			m_Hole = hole;
			CapsuleCollider componentNotNull = this.GetComponentNotNull<CapsuleCollider>();
			m_wallCollider = componentNotNull;
			Vector3 wCentroDePuntos = Math3d.ProjectPointOnPlane(base.transform.TransformDirection(localPlane), base.transform.position, hole.centroDePuntos.position);
			ConfigurarColliderW(wCentroDePuntos);
		}

		public void CrearColliders(BoneStretchedChain hole, int puntoID, Vector3 localDirCentroHaciaAfuera)
		{
			m_Hole = hole;
			CapsuleCollider componentNotNull = this.GetComponentNotNull<CapsuleCollider>();
			m_wallCollider = componentNotNull;
			m_localDirCentroHaciaAfuera = localDirCentroHaciaAfuera;
			ConfigurarColliderL();
		}

		public void InitColliders()
		{
			m_misColliders = new HashSet<Collider> { m_wallCollider };
			initColliders();
		}

		private void ConfigurarColliderW(Vector3 wCentroDePuntos)
		{
			Vector3 direction = base.transform.position - wCentroDePuntos;
			m_localDirCentroHaciaAfuera = base.transform.InverseTransformDirection(direction).normalized;
			ConfigurarColliderL();
		}

		private void ConfigurarColliderL()
		{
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
	}
}
