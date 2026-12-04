using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.Splines;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables
{
	public abstract class PuntosGuiasRecorridoLinear : AplicableBehaviour
	{
		public delegate void OnWeigthChangedHandler(float last, float current, PuntosGuiasRecorridoLinear sender);

		[Serializable]
		public class Config
		{
			public float velocidad = 1f;

			public float tangetDistanceW = 1f;

			public float tangetDistanceMod = 0.333f;

			public float startEndDistanceMod = 0.333f;

			public Vector3 localForward = Vector3.up;

			public Vector3 localUp = Vector3.forward;
		}

		public Config config = new Config();

		public float recorridoWeigthTarget;

		public float minWeigth;

		[NonSerialized]
		public readonly float maxWeigth = 1f;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_start;

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_end;

		public List<Transform> puntos = new List<Transform>();

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentRecorridoWeigth;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_currentProyectedPoint;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_currentTangent;

		[ReadOnlyUI]
		[SerializeField]
		private Vector3 m_currentCrossTangent;

		private float m_lastWeigth;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_recorriendo;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_paused;

		[ReadOnlyUI]
		[SerializeField]
		private PuntosGuiasRecorridoCircular.Curvas m_Curvas;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_init;

		private ICharacter m_character;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_subiendo;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.beforeDynamicColliders;

		public Vector3 currentProyectedPoint => m_currentProyectedPoint;

		public Quaternion currentRotationFromTangnts => Quaternion.LookRotation(m_currentTangent, m_currentCrossTangent);

		public Vector3 currentTangent => m_currentTangent;

		public Vector3 currentCrossTangent => m_currentCrossTangent;

		public float currentRecorridoWeigth => m_currentRecorridoWeigth;

		public bool recorriendo => m_recorriendo;

		public bool paused => m_paused;

		public PuntosGuiasRecorridoCircular.Curvas curvas => m_Curvas;

		public bool init => m_init;

		public ICharacter character => m_character;

		public event OnWeigthChangedHandler weigthChanged;

		public event Action updatingCurvas;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetManualStart();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_character = this.GetComponentEnRoot<ICharacter>();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Clear();
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		public void Init(Config Config, params Transform[] ExtraPuntos)
		{
			if (!m_init)
			{
				if (!base.isAwaken)
				{
					ManualAwake();
				}
				if (Config != null)
				{
					config = Config;
				}
				if (ExtraPuntos != null && ExtraPuntos.Length != 0)
				{
					puntos.AddRange(ExtraPuntos);
				}
				if (puntos.Count < 2)
				{
					throw new InvalidOperationException();
				}
				m_start = puntos.First();
				m_end = puntos.Last();
				ReInitCurvas();
				Clear();
				GetTrayecto(m_currentRecorridoWeigth, m_Curvas, config.localForward, config.localUp, out m_currentProyectedPoint, out m_currentTangent, out m_currentCrossTangent);
				UpdateTargetTransform();
				m_init = true;
				ManualStart();
			}
		}

		public abstract void UpdateTargetTransform();

		public void ReInitCurvas()
		{
			m_Curvas = new PuntosGuiasRecorridoCircular.Curvas();
			int num = puntos.Count - 1;
			BezierCurve[] array = new BezierCurve[num];
			(Transform, Transform)[] points = new(Transform, Transform)[num];
			(float, float, int)[] distanceToindex = new(float, float, int)[num];
			DistanceToInterpolation[][] distanceToInterpolations = new DistanceToInterpolation[num][];
			m_Curvas.curvas = array;
			m_Curvas.distanceToindex = distanceToindex;
			m_Curvas.distanceToInterpolations = distanceToInterpolations;
			m_Curvas.points = points;
			(float, float, int)[] globalWeightToindex = new(float, float, int)[num];
			m_Curvas.globalWeightToindex = globalWeightToindex;
			UpdateCurvas();
		}

		private void UpdateCurvas()
		{
			this.updatingCurvas?.Invoke();
			Transform transform = null;
			Transform transform2 = puntos[0];
			float item = 0f;
			float num = 0f;
			m_Curvas.largo = 0f;
			for (int i = 1; i < puntos.Count; i++)
			{
				int num2 = i - 1;
				Transform transform3 = puntos[i];
				Vector3 vector = transform3.position - transform2.position;
				float magnitude = vector.magnitude;
				Vector3 vector2 = transform3.TransformDirection(config.localForward * Mathf.LerpUnclamped(1f, magnitude, config.tangetDistanceW) * config.tangetDistanceMod);
				vector2 = (-vector2 + -vector * config.startEndDistanceMod) / 2f;
				Vector3 vector3 = ((transform == null) ? Vector3.zero : transform.TransformDirection(config.localForward * Mathf.LerpUnclamped(1f, magnitude, config.tangetDistanceW) * config.tangetDistanceMod));
				vector3 = (vector3 + vector * config.startEndDistanceMod) / 2f;
				BezierCurve bezierCurve = BezierCurve.FromTangent(transform2.position, vector3, transform3.position, vector2);
				m_Curvas.curvas[num2] = bezierCurve;
				m_Curvas.points[num2] = (start: transform2, end: transform3);
				transform = transform2;
				transform2 = transform3;
				DistanceToInterpolation[] array = new DistanceToInterpolation[20];
				CurveUtility.CalculateCurveLengths(bezierCurve, array);
				num += array[^1].Distance;
				(float, float, int) tuple = (item, num, num2);
				item = num;
				m_Curvas.distanceToindex[num2] = tuple;
				m_Curvas.distanceToInterpolations[num2] = array;
			}
			m_Curvas.largo = num;
			for (int j = 0; j < m_Curvas.distanceToindex.Length; j++)
			{
				(float, float, int) tuple2 = m_Curvas.distanceToindex[j];
				(float, float, int) tuple3 = (Mathf.InverseLerp(0f, m_Curvas.largo, tuple2.Item1), Mathf.InverseLerp(0f, m_Curvas.largo, tuple2.Item2), j);
				m_Curvas.globalWeightToindex[j] = tuple3;
			}
		}

		public void StartRecorrido()
		{
			if (m_recorriendo && !m_paused)
			{
				throw new InvalidOperationException();
			}
			m_recorriendo = true;
			m_paused = false;
			base.enabled = true;
		}

		public void PauseRecorrido()
		{
			if (!m_recorriendo)
			{
				throw new InvalidOperationException();
			}
			m_paused = true;
		}

		public void StopRecorrido()
		{
			if (!m_recorriendo)
			{
				throw new InvalidOperationException();
			}
			m_recorriendo = false;
			m_paused = false;
		}

		public void UpdateTo(float W, bool updateTargetTransform)
		{
			recorridoWeigthTarget = Mathf.Clamp(W, minWeigth, 1f);
			m_currentRecorridoWeigth = recorridoWeigthTarget;
			UpdateCurvas();
			GetTrayecto(m_currentRecorridoWeigth, m_Curvas, config.localForward, config.localUp, out m_currentProyectedPoint, out m_currentTangent, out m_currentCrossTangent);
			if (updateTargetTransform)
			{
				UpdateTargetTransform();
			}
			CheckWeigthChanged();
		}

		public void Evaluate(float W, out Vector3 position, out Quaternion rotation)
		{
			W = Mathf.Clamp(W, minWeigth, 1f);
			GetTrayecto(W, m_Curvas, config.localForward, config.localUp, out position, out var proyectedRecorridoTangent, out var proyectedRecorridoCrossTangent);
			rotation = Quaternion.LookRotation(proyectedRecorridoTangent, proyectedRecorridoCrossTangent);
		}

		public void ResetRecorrido()
		{
			Clear();
		}

		public override void OnUpdateEvent2()
		{
			minWeigth = Mathf.Clamp(minWeigth, 0f, 1f);
			recorridoWeigthTarget = Mathf.Clamp(recorridoWeigthTarget, minWeigth, 1f);
			UpdateCurvas();
			if (m_paused)
			{
				GetTrayecto(m_currentRecorridoWeigth, m_Curvas, config.localForward, config.localUp, out m_currentProyectedPoint, out m_currentTangent, out m_currentCrossTangent);
				return;
			}
			try
			{
				if (!m_recorriendo)
				{
					m_currentRecorridoWeigth = Mathf.MoveTowards(m_currentRecorridoWeigth, recorridoWeigthTarget, Time.deltaTime * config.velocidad * 2f);
					GetTrayecto(m_currentRecorridoWeigth, m_Curvas, config.localForward, config.localUp, out m_currentProyectedPoint, out m_currentTangent, out m_currentCrossTangent);
					if (m_currentRecorridoWeigth == recorridoWeigthTarget || m_currentRecorridoWeigth.AlmostEqualV2(recorridoWeigthTarget))
					{
						base.enabled = false;
					}
				}
				else
				{
					m_currentRecorridoWeigth = Mathf.Clamp(m_currentRecorridoWeigth, minWeigth, 1f);
					if (m_subiendo)
					{
						recorridoWeigthTarget = 1f;
						if (m_currentRecorridoWeigth >= 1f || m_currentRecorridoWeigth.AlmostEqualV2(1f))
						{
							recorridoWeigthTarget = minWeigth;
							m_currentRecorridoWeigth = 1f;
							m_subiendo = false;
						}
					}
					else
					{
						recorridoWeigthTarget = 0f;
						if (m_currentRecorridoWeigth <= minWeigth || m_currentRecorridoWeigth.AlmostEqualV2(minWeigth))
						{
							recorridoWeigthTarget = 1f;
							m_currentRecorridoWeigth = minWeigth;
							m_subiendo = true;
						}
					}
					m_currentRecorridoWeigth = Mathf.MoveTowards(m_currentRecorridoWeigth, recorridoWeigthTarget, Time.deltaTime * config.velocidad);
					GetTrayecto(m_currentRecorridoWeigth, m_Curvas, config.localForward, config.localUp, out m_currentProyectedPoint, out m_currentTangent, out m_currentCrossTangent);
				}
				if (base.enabled)
				{
					UpdateTargetTransform();
				}
			}
			finally
			{
				CheckWeigthChanged();
			}
		}

		private void CheckWeigthChanged()
		{
			if (m_lastWeigth != m_currentRecorridoWeigth)
			{
				OnWeigthChanged(m_lastWeigth, m_currentRecorridoWeigth);
			}
			m_lastWeigth = m_currentRecorridoWeigth;
		}

		private void OnWeigthChanged(float last, float current)
		{
			this.weigthChanged?.Invoke(last, current, this);
		}

		private static void GetTrayecto(float w, PuntosGuiasRecorridoCircular.Curvas curvas, Vector3 localTangetVector, Vector3 localCrossTangetVector, out Vector3 proyectedRecorridoPoint, out Vector3 proyectedRecorridoTangent, out Vector3 proyectedRecorridoCrossTangent)
		{
			w = Mathf.Clamp01(w);
			int num = -1;
			float t = -1f;
			for (int i = 0; i < curvas.globalWeightToindex.Length; i++)
			{
				(float, float, int) tuple = curvas.globalWeightToindex[i];
				if (w >= tuple.Item1 && w <= tuple.Item2)
				{
					num = tuple.Item3;
					t = Mathf.InverseLerp(tuple.Item1, tuple.Item2, w);
					break;
				}
			}
			if (num < 0)
			{
				throw new InvalidOperationException();
			}
			BezierCurve curve = curvas.curvas[num];
			(Transform, Transform) tuple2 = curvas.points[num];
			proyectedRecorridoPoint = CurveUtility.EvaluatePosition(curve, t);
			proyectedRecorridoTangent = CurveUtility.EvaluateTangent(curve, t);
			proyectedRecorridoCrossTangent = Vector3.Slerp(tuple2.Item1.TransformDirection(localCrossTangetVector), tuple2.Item2.TransformDirection(localCrossTangetVector), t);
		}

		protected virtual void OnDrawGizmosSelected()
		{
		}

		protected virtual void Clear()
		{
			if (m_start == null)
			{
				m_currentProyectedPoint = Vector3.zero;
				m_currentTangent = Vector3.forward;
				m_currentCrossTangent = Vector3.up;
			}
			else
			{
				m_currentProyectedPoint = m_start.position;
				m_currentTangent = m_start.TransformDirection(config.localForward);
				m_currentCrossTangent = m_start.TransformDirection(config.localUp);
			}
			m_currentRecorridoWeigth = 0f;
			m_lastWeigth = 0f;
			m_recorriendo = false;
			m_paused = false;
			m_subiendo = true;
		}
	}
}
