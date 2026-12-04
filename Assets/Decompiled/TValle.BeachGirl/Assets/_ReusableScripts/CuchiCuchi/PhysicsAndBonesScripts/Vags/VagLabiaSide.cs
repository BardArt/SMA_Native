using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.PhysicsScripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts.Vags
{
	public class VagLabiaSide : Linear7BoneChain<VagLabiaPoint>
	{
		[Serializable]
		public class Points
		{
			public VagLabiaPoint m_000;

			public VagLabiaPoint m_001;

			public VagLabiaPoint m_002;

			public VagLabiaPoint m_003;

			public VagLabiaPoint m_004;

			public VagLabiaPoint m_005;

			public VagLabiaPoint m_006;
		}

		[SerializeField]
		private ModificadorDeDriversDeJoint m_suavizadorGeneralDeSide;

		public VagLabia vagLabia;

		public VagLabiaBonesMap map;

		[SerializeField]
		private Side m_side;

		public VagLabiaPointColliders.Configuracion colliderConfig = new VagLabiaPointColliders.Configuracion();

		public VagLipPointToPointJoint.Configuraciones pointToPointJointConfig = new VagLipPointToPointJoint.Configuraciones();

		public VagLabiaPoint.VagLabiaPointConfiguracion vagLabiaPointConfiguracion = new VagLabiaPoint.VagLabiaPointConfiguracion();

		[NonSerialized]
		[Obsolete]
		public MaxMovementLimiter.Configuracion movementLimiterConfig = new MaxMovementLimiter.Configuracion();

		[ReadOnlyUI]
		[SerializeField]
		private Points m_point = new Points();

		private List<VagLipPointToPointJoint> m_pointToPointJoints = new List<VagLipPointToPointJoint>();

		private VagHole m_VagHole;

		public override VagLabiaPoint _000 => m_point.m_000;

		public override VagLabiaPoint _001 => m_point.m_001;

		public override VagLabiaPoint _002 => m_point.m_002;

		public override VagLabiaPoint _003 => m_point.m_003;

		public override VagLabiaPoint _004 => m_point.m_004;

		public override VagLabiaPoint _005 => m_point.m_005;

		public override VagLabiaPoint _006 => m_point.m_006;

		public Side side
		{
			get
			{
				return m_side;
			}
			set
			{
				m_side = value;
			}
		}

		public ModificadorDeDriversDeJoint suavizadorGeneralDeSide => m_suavizadorGeneralDeSide;

		protected override void StartUnityEvent()
		{
			m_VagHole = this.GetComponentEnRoot<VagHole>();
			m_suavizadorGeneralDeSide = new ModificadorDeDriversDeJoint("Mod de " + base.name + " side " + m_side);
			LoadPoints();
			base.StartUnityEvent();
			CrearPointToPointJoints();
		}

		private void CrearPointToPointJoints()
		{
			VagLabiaPoint backPoint = vagLabia.backPoint;
			AddPointToPointJoint(_000.otherBody, _001.otherBody, pointToPointJointConfig, 0);
			AddPointToPointJoint(_001.otherBody, _002.otherBody, pointToPointJointConfig, 1);
			AddPointToPointJoint(_002.otherBody, _003.otherBody, pointToPointJointConfig, 2);
			AddPointToPointJoint(_003.otherBody, _004.otherBody, pointToPointJointConfig, 3);
			AddPointToPointJoint(_004.otherBody, _005.otherBody, pointToPointJointConfig, 4);
			AddPointToPointJoint(_005.otherBody, _006.otherBody, pointToPointJointConfig, 5);
			AddPointToPointJoint(_006.otherBody, backPoint.otherBody, pointToPointJointConfig, 6);
		}

		public List<SphereCollider> ObtenerColliders()
		{
			List<SphereCollider> list = new List<SphereCollider>();
			foreach (VagLabiaPoint punto in base.puntos)
			{
				foreach (Collider collider in punto.vagLabiaPointColliders.colliders)
				{
					SphereCollider sphereCollider = collider as SphereCollider;
					if (sphereCollider != null)
					{
						list.Add(sphereCollider);
					}
				}
			}
			return list;
		}

		public sealed override void OnUpdateEvent2()
		{
		}

		public sealed override void OnUpdateEvent6()
		{
			float penetrationAnchuraW = ((!m_VagHole.isPenetrated) ? 0f : Mathf.InverseLerp(0.001f, 0.006f, vagLabia.GetMaxAnchuraLimpiaLocal()));
			for (int i = 0; i < base.puntos.Count; i++)
			{
				base.puntos[i].vagLabiaPointColliders.UpdateCollider(penetrationAnchuraW, smooth: true);
			}
		}

		private void AddPointToPointJoint(Rigidbody current, Rigidbody target, VagLipPointToPointJoint.Configuraciones pointToPointJointConfig, int index)
		{
			VagLipPointToPointJoint vagLipPointToPointJoint = current.gameObject.AddComponent<VagLipPointToPointJoint>();
			vagLipPointToPointJoint.SetManualStart();
			vagLipPointToPointJoint.SetConnectedBody(target, index, m_suavizadorGeneralDeSide);
			vagLipPointToPointJoint.configuraciones = pointToPointJointConfig;
			vagLipPointToPointJoint.ManualStart();
			m_pointToPointJoints.Add(vagLipPointToPointJoint);
		}

		public bool IsTouchedByAny()
		{
			throw new NotImplementedException();
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			FixPointToPointJoints();
		}

		public void FixPointToPointJoints()
		{
			foreach (VagLipPointToPointJoint pointToPointJoint in m_pointToPointJoints)
			{
				pointToPointJoint.UpdateFixers();
			}
		}

		[Obsolete]
		public void IgnoreSelfCollisions()
		{
			List<Collider> list = new List<Collider>();
			if (base.puntos != null && base.puntos.Count > 0)
			{
				foreach (VagLabiaPoint punto in base.puntos)
				{
					list.AddRange(punto.vagLabiaPointColliders.colliders);
				}
			}
			list.Colisionar(delegate(Collider a, Collider b)
			{
				Physics.IgnoreCollision(a, b);
			});
		}

		protected void LoadPoints()
		{
			if (map == null)
			{
				throw new ArgumentNullException("map", "map null reference.");
			}
			Transform transform = base.transform.FindDeepParent(map.vagRoot).FindDeepChild(map.vagLabiaRoot);
			if (transform != base.transform)
			{
				throw new InvalidOperationException();
			}
			LoadSidePoint(ref m_point.m_000, vagLabia, vagLabiaPointConfiguracion, side, map.inLabia._000, map.outLabia._000, transform, colliderConfig, startPoint: true, vagLabia.maximasAperturas._000);
			LoadSidePoint(ref m_point.m_001, vagLabia, vagLabiaPointConfiguracion, side, map.inLabia._001, map.outLabia._001, transform, colliderConfig, startPoint: true, vagLabia.maximasAperturas._001);
			LoadSidePoint(ref m_point.m_002, vagLabia, vagLabiaPointConfiguracion, side, map.inLabia._002, map.outLabia._002, transform, colliderConfig, startPoint: true, vagLabia.maximasAperturas._002);
			LoadSidePoint(ref m_point.m_003, vagLabia, vagLabiaPointConfiguracion, side, map.inLabia._003, map.outLabia._003, transform, colliderConfig, startPoint: true, vagLabia.maximasAperturas._003);
			LoadSidePoint(ref m_point.m_004, vagLabia, vagLabiaPointConfiguracion, side, map.inLabia._004, map.outLabia._004, transform, colliderConfig, startPoint: true, vagLabia.maximasAperturas._004);
			LoadSidePoint(ref m_point.m_005, vagLabia, vagLabiaPointConfiguracion, side, map.inLabia._005, map.outLabia._005, transform, colliderConfig, startPoint: true, vagLabia.maximasAperturas._005);
			LoadSidePoint(ref m_point.m_006, vagLabia, vagLabiaPointConfiguracion, side, map.inLabia._006, map.outLabia._006, transform, colliderConfig, startPoint: true, vagLabia.maximasAperturas._006);
		}

		public static void LoadSidePoint(ref VagLabiaPoint point, VagLabia vagLabia, VagLabiaPoint.VagLabiaPointConfiguracion vagLabiaPointConfiguracion, Side side, BoneNameIndexPar inLabiaPar, BoneNameIndexPar outLabiaPar, Transform labiaRoot, VagLabiaPointColliders.Configuracion colliderConfig, bool startPoint, float maxAperture = float.MaxValue)
		{
			Transform transform = labiaRoot.FindDeepChild(inLabiaPar.Get_FullName(side));
			if (transform == null)
			{
				throw new ArgumentNullException("inTrans", "inTrans null reference.");
			}
			Transform transform2 = labiaRoot.FindDeepChild(outLabiaPar.Get_FullName(side));
			if (transform2 == null)
			{
				throw new ArgumentNullException("outTrans", "outTrans null reference.");
			}
			LoadPoint(ref point, vagLabia, vagLabiaPointConfiguracion, transform, transform2, side, ChainPointStretcherJoint.ConfigTipo.vagLipsSide, colliderConfig, startPoint, maxAperture);
		}

		public static void LoadPoint(ref VagLabiaPoint point, VagLabia vagLabia, VagLabiaPoint.VagLabiaPointConfiguracion vagLabiaPointConfiguracion, Transform inLabia, Transform outLabia, Side side, ChainPointStretcherJoint.ConfigTipo configTipo, VagLabiaPointColliders.Configuracion colliderConfig, bool startPoint, float maxAperture = float.MaxValue)
		{
			if (inLabia == null)
			{
				throw new ArgumentNullException("inTrans", "inTrans null reference.");
			}
			if (outLabia == null)
			{
				throw new ArgumentNullException("outTrans", "outTrans null reference.");
			}
			if (vagLabia == null)
			{
				throw new ArgumentNullException("vagLabia", "vagLabia null reference.");
			}
			point = ChainPointStretcherJoint.Crear<VagLabiaPoint>(outLabia, inLabia, configTipo);
			point.SetManualStart();
			if (point == null)
			{
				throw new ArgumentNullException("point", "point null reference.");
			}
			point.vagLabia = vagLabia;
			point.colliderConfig = colliderConfig;
			point.vagLabiaPointConfiguracion = vagLabiaPointConfiguracion;
			point.side = side;
			point.maxLocalLimit = maxAperture;
			if (startPoint)
			{
				point.ManualStart();
			}
		}
	}
}
