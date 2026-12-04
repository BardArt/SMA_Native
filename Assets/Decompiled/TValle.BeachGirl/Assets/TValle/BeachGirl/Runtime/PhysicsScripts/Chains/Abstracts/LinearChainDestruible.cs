using System;
using System.Collections.Generic;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.Abstracts
{
	public abstract class LinearChainDestruible<Tpoint, Tconfig> : AplicableBehaviour, ILinearChain where Tpoint : RecalculableJoint<Tconfig> where Tconfig : RecalculableJointBase.JointConfiguracion
	{
		public Tconfig puntosConfig;

		private Dictionary<int, Tpoint> m_puntos = new Dictionary<int, Tpoint>();

		[NonSerialized]
		private List<Tpoint> m_puntosList = new List<Tpoint>();

		public abstract int cantidadDePuntos { get; }

		EstadoDeCadena ILinearChain.estado => EstadoDeCadena.activa;

		public IReadOnlyList<RecalculableJointBase> puntosExcluyendoRootList => m_puntosList;

		protected sealed override void AfterStartUnityEvent()
		{
			base.AfterStartUnityEvent();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		protected virtual void LoadPuntos()
		{
			for (int i = 0; i < cantidadDePuntos; i++)
			{
				Tpoint val = LoadPunto(i);
				CustomizarPunto(val, i);
				m_puntos.Add(i, val);
				m_puntosList.Add(val);
				val.SetManualStart();
			}
		}

		protected virtual Tpoint LoadPunto(int index)
		{
			Transform jointTransformOfPoint = GetJointTransformOfPoint(index);
			Transform targetBodyTransformOfPoint = GetTargetBodyTransformOfPoint(index);
			if (jointTransformOfPoint == null)
			{
				throw new ArgumentNullException("JointTransform", "JointTransform null reference.");
			}
			if (targetBodyTransformOfPoint == null)
			{
				throw new ArgumentNullException("TargetTransform", "TargetTransform null reference.");
			}
			Transform charBoneTargetTransformOfPoint = GetCharBoneTargetTransformOfPoint(index);
			Tpoint point = GetPoint(index, jointTransformOfPoint, targetBodyTransformOfPoint);
			point.scalerBone = charBoneTargetTransformOfPoint;
			return point;
		}

		protected virtual Tpoint GetPoint(int index, Transform jointTransform, Transform targetTransform)
		{
			Tpoint val = jointTransform.gameObject.AddComponent<Tpoint>();
			Tconfig configuracion = puntosConfig;
			val.configuracion = configuracion;
			val.jointTransform = jointTransform;
			val.targetBodyTransform = targetTransform;
			return val;
		}

		protected abstract Transform GetJointTransformOfPoint(int index);

		protected abstract Transform GetTargetBodyTransformOfPoint(int index);

		protected abstract Transform GetCharBoneTargetTransformOfPoint(int index);

		protected virtual void CustomizarPunto(Tpoint punto, int index)
		{
		}

		protected void StartPoints()
		{
			for (int i = 0; i < m_puntosList.Count; i++)
			{
				m_puntosList[i].ManualStart();
			}
			for (int j = 0; j < m_puntosList.Count; j++)
			{
				Tpoint point = m_puntosList[j];
				AfterStartPoint(point);
			}
		}

		protected virtual void AfterStartPoint(Tpoint point)
		{
		}

		public virtual void FixEnOrdenAsc()
		{
			for (int i = 0; i < m_puntosList.Count; i++)
			{
				m_puntosList[i].FixAdmins();
			}
		}

		public virtual void KillForces()
		{
			for (int i = 0; i < m_puntosList.Count; i++)
			{
				m_puntosList[i].KillForces();
			}
		}
	}
}
