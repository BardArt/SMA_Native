using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	[RequireComponent(typeof(Rigidbody))]
	public abstract class Circular8BoneChain : BoneStretchedChain
	{
		public enum Punto
		{
			_12,
			_6,
			_3,
			_9,
			_130,
			_430,
			_1030,
			_730
		}

		public abstract CircularChainPointStretcherJoint _3 { get; }

		public abstract CircularChainPointStretcherJoint _9 { get; }

		public abstract CircularChainPointStretcherJoint _130 { get; }

		public abstract CircularChainPointStretcherJoint _430 { get; }

		public abstract CircularChainPointStretcherJoint _1030 { get; }

		public abstract CircularChainPointStretcherJoint _730 { get; }

		[Obsolete]
		public virtual FondoOfHole fondoOfHole => null;

		protected override void LoadPointsToSet(HashSet<CircularChainPointStretcherJoint> target)
		{
			base.LoadPointsToSet(target);
			m_pointsSet.Add(_3);
			m_pointsSet.Add(_9);
			m_pointsSet.Add(_130);
			m_pointsSet.Add(_430);
			m_pointsSet.Add(_1030);
			m_pointsSet.Add(_730);
		}

		public void ObtenerAperturaYProfundidad(Punto punto, out float apertura, out float profundidad)
		{
			CircularChainPointStretcherJoint point = ObtenerPunto(punto);
			ObtenerAperturaYProfundidad(point, out apertura, out profundidad);
		}

		public override Vector3 ObtenerCentroDePuntosLocal()
		{
			if (_12.transform.parent != centroDePuntos.parent || _12.otherBody.transform.parent != centroDePuntos.parent)
			{
				throw new NotSupportedException("este algoritmo se desarrollo teniendo en cuenta q los puntos tendrian el mismo padre, para amentar el rendimiento");
			}
			Vector3 localPosition = _12.otherBody.transform.localPosition;
			Vector3 localPosition2 = _6.otherBody.transform.localPosition;
			Vector3 localPosition3 = _3.otherBody.transform.localPosition;
			Vector3 localPosition4 = _9.otherBody.transform.localPosition;
			return (localPosition + localPosition2 + localPosition3 + localPosition4) / 4f;
		}

		public override void ObtenerAperturaEntreColliderDePuntos(out float max, out float min)
		{
			Transform obj = centroDePuntos;
			Vector3 point = obj.InverseTransformPoint(GetEdgeOfColliderWorldPosition(_12));
			Vector3 point2 = obj.InverseTransformPoint(GetEdgeOfColliderWorldPosition(_6));
			Vector3 point3 = obj.InverseTransformPoint(GetEdgeOfColliderWorldPosition(_3));
			Vector3 point4 = obj.InverseTransformPoint(GetEdgeOfColliderWorldPosition(_9));
			Vector3 planeNormal = obj.InverseTransformDirection(base.worldOutHoleDirection);
			Vector3 zero = Vector3.zero;
			point = Math3d.ProjectPointOnPlane(planeNormal, zero, point);
			point2 = Math3d.ProjectPointOnPlane(planeNormal, zero, point2);
			point3 = Math3d.ProjectPointOnPlane(planeNormal, zero, point3);
			point4 = Math3d.ProjectPointOnPlane(planeNormal, zero, point4);
			float a = Vector3.Distance(point, point2);
			float b = Vector3.Distance(point3, point4);
			max = Mathf.Max(a, b);
			min = Mathf.Min(a, b);
		}

		public override void ObtenerAperturaEntreColliderDePuntosUnidadesGlobales(out float max, out float min)
		{
			Vector3 edgeOfColliderWorldPosition = GetEdgeOfColliderWorldPosition(_12);
			Vector3 edgeOfColliderWorldPosition2 = GetEdgeOfColliderWorldPosition(_6);
			Vector3 edgeOfColliderWorldPosition3 = GetEdgeOfColliderWorldPosition(_3);
			Vector3 edgeOfColliderWorldPosition4 = GetEdgeOfColliderWorldPosition(_9);
			Vector3 planeNormal = base.worldOutHoleDirection;
			Vector3 position = centroDePuntos.position;
			edgeOfColliderWorldPosition = Math3d.ProjectPointOnPlane(planeNormal, position, edgeOfColliderWorldPosition);
			edgeOfColliderWorldPosition2 = Math3d.ProjectPointOnPlane(planeNormal, position, edgeOfColliderWorldPosition2);
			edgeOfColliderWorldPosition3 = Math3d.ProjectPointOnPlane(planeNormal, position, edgeOfColliderWorldPosition3);
			edgeOfColliderWorldPosition4 = Math3d.ProjectPointOnPlane(planeNormal, position, edgeOfColliderWorldPosition4);
			float a = Vector3.Distance(edgeOfColliderWorldPosition, edgeOfColliderWorldPosition2);
			float b = Vector3.Distance(edgeOfColliderWorldPosition3, edgeOfColliderWorldPosition4);
			max = Mathf.Max(a, b);
			min = Mathf.Min(a, b);
		}

		[Obsolete("re hacer pero con espacios locales")]
		public float DistanciaEntrePuntoYCentro(Punto punto)
		{
			return Vector3.Distance(ObtenerPunto(punto).otherBody.transform.position, centroDePuntos.position);
		}

		public float ObtenerApertura(Punto punto)
		{
			CircularChainPointStretcherJoint circularChainPointStretcherJoint = ObtenerPunto(punto);
			Vector3 vector = centroDePuntos.InverseTransformPoint(circularChainPointStretcherJoint.otherBody.transform.position);
			vector.z = 0f;
			return vector.magnitude;
		}

		public float ObtenerProfundidad(Punto punto)
		{
			CircularChainPointStretcherJoint circularChainPointStretcherJoint = ObtenerPunto(punto);
			return centroDePuntos.InverseTransformPoint(circularChainPointStretcherJoint.otherBody.transform.position).z;
		}

		public CircularChainPointStretcherJoint ObtenerPunto(Punto point)
		{
			return point switch
			{
				Punto._12 => _12, 
				Punto._6 => _6, 
				Punto._3 => _3, 
				Punto._9 => _9, 
				Punto._130 => _130, 
				Punto._430 => _430, 
				Punto._1030 => _1030, 
				Punto._730 => _730, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}

		public Punto ObtenerPuntoEnum(CircularChainPointStretcherJoint point)
		{
			if (_12 == point)
			{
				return Punto._12;
			}
			if (_1030 == point)
			{
				return Punto._1030;
			}
			if (_130 == point)
			{
				return Punto._130;
			}
			if (_3 == point)
			{
				return Punto._3;
			}
			if (_430 == point)
			{
				return Punto._430;
			}
			if (_6 == point)
			{
				return Punto._6;
			}
			if (_730 == point)
			{
				return Punto._730;
			}
			if (_9 == point)
			{
				return Punto._9;
			}
			throw new ArgumentOutOfRangeException();
		}

		public override int ObtenerPunto(CircularChainPointStretcherJoint point)
		{
			if (_1030 == point)
			{
				return 6;
			}
			if (_130 == point)
			{
				return 4;
			}
			if (_3 == point)
			{
				return 2;
			}
			if (_430 == point)
			{
				return 5;
			}
			if (_730 == point)
			{
				return 7;
			}
			if (_9 == point)
			{
				return 3;
			}
			return base.ObtenerPunto(point);
		}

		public override CircularChainPointStretcherJoint ObtenerPunto(int point)
		{
			return point switch
			{
				0 => _12, 
				1 => _6, 
				2 => _3, 
				3 => _9, 
				4 => _130, 
				5 => _430, 
				6 => _1030, 
				7 => _730, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
		}
	}
}
