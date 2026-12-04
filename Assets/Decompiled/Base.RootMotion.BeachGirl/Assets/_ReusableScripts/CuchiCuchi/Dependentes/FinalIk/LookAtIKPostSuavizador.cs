using System;
using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[RequireComponent(typeof(LookAtIK))]
	[Obsolete("", true)]
	public class LookAtIKPostSuavizador : CustomUpdatedMonobehaviourBase
	{
		private class Punto
		{
			public readonly AnimationCurve curve;

			public readonly float curveTime;

			public readonly Transform transform;

			public Quaternion? preUpdateRotation;

			public Quaternion? lastFrameGivenRotation;

			public Punto(Transform transform, float curveTime, AnimationCurve curve)
			{
				this.transform = transform;
				this.curveTime = curveTime;
				this.curve = curve;
			}

			public void SavePreUpdate()
			{
				preUpdateRotation = transform.localRotation;
			}

			public void Limitar(float maxDegreesDelta, bool usarCurva, bool smoothEnds, bool debug = false, float angleToSmoothEnd = 25f)
			{
				usarCurva = usarCurva && curve != null;
				if (!lastFrameGivenRotation.HasValue || !preUpdateRotation.HasValue)
				{
					transform.localRotation = preUpdateRotation.Value;
					return;
				}
				maxDegreesDelta = ((curveTime >= 1f || !usarCurva) ? maxDegreesDelta : (curve.Evaluate(curveTime) * maxDegreesDelta));
				float num = 1f;
				Quaternion localRotation = transform.localRotation;
				Quaternion quaternion = preUpdateRotation.Value * lastFrameGivenRotation.Value;
				if (debug)
				{
					MonoBehaviour.print(Quaternion.Angle(localRotation, quaternion));
				}
				if (smoothEnds)
				{
					float num2 = Quaternion.Angle(localRotation, quaternion);
					if (num2 <= angleToSmoothEnd)
					{
						num = Mathf.Clamp01(num2 / angleToSmoothEnd);
					}
				}
				Quaternion localRotation2 = Quaternion.RotateTowards(quaternion, transform.localRotation, maxDegreesDelta * num);
				transform.localRotation = localRotation2;
			}

			public void SavePostUpdate()
			{
				lastFrameGivenRotation = Quaternion.Inverse(preUpdateRotation.Value) * transform.localRotation;
			}

			public void Clear()
			{
				lastFrameGivenRotation = null;
				preUpdateRotation = null;
			}
		}

		private LookAtIK m_LookAt;

		private bool validado;

		public bool debugPrint;

		private List<Punto> puntosSpine = new List<Punto>();

		private Punto puntoHead;

		public float bodyVelocityMod = 1f;

		public float headVelocityMod = 1f;

		public float degreesPerSecond = 120f;

		public ValorModificable modificadorDeVelocidad = new ValorModificable(1f);

		public bool smoothEnds = true;

		public float angleToSmoothTerminando = 20f;

		public bool normalizarConWieght;

		public bool normalizarConCurva;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_LookAt = GetComponent<LookAtIK>();
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			IKSolver iKSolver = m_LookAt.GetIKSolver();
			iKSolver.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(iKSolver.OnPostUpdate, new IKSolver.UpdateDelegate(OnPostUpdate));
			IKSolver iKSolver2 = m_LookAt.GetIKSolver();
			iKSolver2.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(iKSolver2.OnPreUpdate, new IKSolver.UpdateDelegate(OnPreUpdate));
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			IKSolver iKSolver = m_LookAt.GetIKSolver();
			iKSolver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(iKSolver.OnPreUpdate, new IKSolver.UpdateDelegate(OnPreUpdate));
			IKSolver iKSolver2 = m_LookAt.GetIKSolver();
			iKSolver2.OnPostUpdate = (IKSolver.UpdateDelegate)Delegate.Remove(iKSolver2.OnPostUpdate, new IKSolver.UpdateDelegate(OnPostUpdate));
			modificadorDeVelocidad.moded = 1f;
		}

		private void Validar()
		{
			IKSolverLookAt.LookAtBone[] spine = m_LookAt.solver.spine;
			for (int i = 1; i < spine.Length; i++)
			{
				IKSolverLookAt.LookAtBone lookAtBone = spine[i - 1];
				if (spine[i].transform.parent != lookAtBone.transform)
				{
					throw new InvalidOperationException();
				}
			}
			if (m_LookAt.solver.head.transform.parent != spine[^1].transform)
			{
				throw new InvalidOperationException();
			}
			float num = 1f / (float)(spine.Length - 1);
			for (int j = 0; j < spine.Length; j++)
			{
				puntosSpine.Add(new Punto(spine[j].transform, num * (float)j, m_LookAt.solver.spineWeightCurve));
			}
			puntoHead = new Punto(m_LookAt.solver.head.transform, 1f, m_LookAt.solver.spineWeightCurve);
			validado = true;
		}

		private void OnPreUpdate()
		{
			if (!m_LookAt.fixTransforms)
			{
				throw new InvalidOperationException();
			}
			if (!validado && m_LookAt.solver.IsValid())
			{
				Validar();
			}
			if (m_LookAt.solver.bodyWeight > 0f)
			{
				for (int i = 0; i < puntosSpine.Count; i++)
				{
					puntosSpine[i].SavePreUpdate();
				}
			}
			if (m_LookAt.solver.headWeight > 0f)
			{
				puntoHead.SavePreUpdate();
			}
		}

		private void OnPostUpdate()
		{
			if (!validado)
			{
				return;
			}
			if (m_LookAt.solver.bodyWeight > 0f)
			{
				for (int i = 0; i < puntosSpine.Count; i++)
				{
					puntosSpine[i].Limitar(bodyVelocityMod * degreesPerSecond * Time.deltaTime * (normalizarConWieght ? m_LookAt.solver.bodyWeight : 1f) * modificadorDeVelocidad.total, normalizarConCurva, smoothEnds, debugPrint, angleToSmoothTerminando);
				}
			}
			if (m_LookAt.solver.headWeight > 0f)
			{
				puntoHead.Limitar(headVelocityMod * degreesPerSecond * Time.deltaTime * (normalizarConWieght ? m_LookAt.solver.headWeight : 1f) * modificadorDeVelocidad.total, normalizarConCurva, smoothEnds, debugPrint, angleToSmoothTerminando);
			}
			if (m_LookAt.solver.bodyWeight > 0f)
			{
				for (int j = 0; j < puntosSpine.Count; j++)
				{
					puntosSpine[j].SavePostUpdate();
				}
			}
			if (m_LookAt.solver.headWeight > 0f)
			{
				puntoHead.SavePostUpdate();
			}
			modificadorDeVelocidad.moded = 1f;
		}
	}
}
