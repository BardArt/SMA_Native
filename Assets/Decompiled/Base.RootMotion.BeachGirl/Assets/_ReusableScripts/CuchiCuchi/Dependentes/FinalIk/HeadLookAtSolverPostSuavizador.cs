using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	[RequireComponent(typeof(HeadLookAtSolver))]
	public class HeadLookAtSolverPostSuavizador : CustomUpdatedMonobehaviourBase
	{
		private class Punto
		{
			public readonly Transform transform;

			public Quaternion? preUpdateRotation;

			public Quaternion? lastFrameGivenRotation;

			public Punto(Transform transform)
			{
				this.transform = transform;
			}

			public void SavePreUpdate()
			{
				preUpdateRotation = transform.localRotation;
			}

			public void Limitar(float maxDegreesDelta, bool smoothEnds, bool debug = false, float angleToSmoothEnd = 25f)
			{
				if (!lastFrameGivenRotation.HasValue || !preUpdateRotation.HasValue)
				{
					transform.localRotation = preUpdateRotation.Value;
					return;
				}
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

		private HeadLookAtSolver m_Solver;

		private bool validado;

		public bool debugPrint;

		private Punto puntoHead;

		public float headVelocityMod = 1f;

		public float degreesPerSecond = 40f;

		public ValorModificable modificadorDeVelocidad = new ValorModificable(1f);

		public bool smoothEnds = true;

		public float angleToSmoothTerminando = 6f;

		public bool normalizarConWieght;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Solver = GetComponent<HeadLookAtSolver>();
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Solver.onPostSolve += OnPostUpdate;
			m_Solver.onPreSolve += OnPreUpdate;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Solver.onPreSolve -= OnPreUpdate;
			m_Solver.onPostSolve -= OnPostUpdate;
			modificadorDeVelocidad.moded = 1f;
		}

		private void Validar()
		{
			puntoHead = new Punto(m_Solver.head);
			validado = true;
		}

		private void OnPreUpdate(HeadLookAtSolver solver)
		{
			if (!validado && m_Solver.IsValid())
			{
				Validar();
			}
			if (m_Solver.headWeight > 0f)
			{
				puntoHead.SavePreUpdate();
			}
		}

		private void OnPostUpdate(HeadLookAtSolver solvers)
		{
			if (validado)
			{
				if (m_Solver.headWeight > 0f)
				{
					puntoHead.Limitar(headVelocityMod * degreesPerSecond * Time.deltaTime * (normalizarConWieght ? m_Solver.headWeight : 1f) * modificadorDeVelocidad.total, smoothEnds, debugPrint, angleToSmoothTerminando);
				}
				if (m_Solver.headWeight > 0f)
				{
					puntoHead.SavePostUpdate();
				}
				modificadorDeVelocidad.moded = 1f;
			}
		}
	}
}
