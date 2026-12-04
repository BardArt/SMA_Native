using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;
using UnityEngine.Splines;

namespace Assets._ReusableScripts.CuchiCuchi.Interactables
{
	public abstract class PuntosGuiasRecorridoCircular : AplicableBehaviour
	{
		public delegate void OnWeigthChangedHandler(float last, float current, PuntosGuiasRecorridoCircular sender);

		[Serializable]
		public class Curvas
		{
			public (Transform start, Transform end)[] points;

			public BezierCurve[] curvas;

			public DistanceToInterpolation[][] distanceToInterpolations;

			public (float startDistance, float endDistance, int index)[] distanceToindex;

			public (float startW, float endW, int index)[] globalWeightToindex;

			public float largo;

			public int GetCurveIndex(float worldLargo, out float startDistance, out float endDistance)
			{
				for (int i = 0; i < distanceToindex.Length; i++)
				{
					(float, float, int) tuple = distanceToindex[i];
					if (worldLargo >= tuple.Item1 && worldLargo <= tuple.Item2)
					{
						(startDistance, endDistance, _) = tuple;
						return i;
					}
				}
				startDistance = 0f;
				endDistance = 0f;
				return -1;
			}

			public float GetWorldWeight(float worldLargo)
			{
				float startDistance;
				float endDistance;
				int curveIndex = GetCurveIndex(worldLargo, out startDistance, out endDistance);
				if (curveIndex < 0)
				{
					return 1f;
				}
				float t = Mathf.InverseLerp(startDistance, endDistance, worldLargo);
				var (a, b, _) = globalWeightToindex[curveIndex];
				return Mathf.Lerp(a, b, t);
			}
		}

		[Serializable]
		public class Config
		{
			public float velocidad = 1f;

			public float tangetDistanceW = 1f;

			public float tangetDistanceMod = 0.333f;

			public Vector3 localForward = Vector3.up;

			public Vector3 localUp = Vector3.forward;

			public Vector3 localStartTan = new Vector3(-0.5f, 1f, 0f);

			public Vector3 locaEndTan = new Vector3(0.5f, -1f, 0f);
		}

		[Serializable]
		public class ConfigVelocityByTangentChange
		{
			public float step = 0.075f;

			public float angleToMinVelMod = 180f;

			public float angleInPower = 3f;

			public float minVelMod = 0.01f;

			public float acceleration = 0.333f;

			public float deAcceleration = 2.25f;
		}

		public Config config = new Config();

		public ConfigVelocityByTangentChange configVelocityByTangentChange = new ConfigVelocityByTangentChange();

		[SerializeField]
		[ReadOnlyUI]
		private Transform m_start;

		public List<Transform> puntos = new List<Transform>();

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentRecorridoWeigth;

		[ReadOnlyUI]
		[SerializeField]
		private float m_velModByTangets;

		[ReadOnlyUI]
		[SerializeField]
		private float m_currentRecorridoVelModByTangets;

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
		private Curvas m_Curvas;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_init;

		private ICharacter m_character;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.beforeDynamicColliders;

		public Vector3 currentProyectedPoint => m_currentProyectedPoint;

		public Quaternion currentRotationFromTangnts => Quaternion.LookRotation(m_currentTangent, m_currentCrossTangent);

		public Vector3 currentTangent => m_currentTangent;

		public Vector3 currentCrossTangent => m_currentCrossTangent;

		public float currentRecorridoWeigth => m_currentRecorridoWeigth;

		public bool recorriendo => m_recorriendo;

		public bool paused => m_paused;

		public Transform start => m_start;

		public Curvas curvas => m_Curvas;

		public bool init => m_init;

		public ICharacter character => m_character;

		public event OnWeigthChangedHandler weigthChanged;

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
				if (puntos.Last() != m_start)
				{
					puntos.Add(m_start);
				}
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
			m_Curvas = new Curvas();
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
			Transform transform = puntos[0];
			float item = 0f;
			float num = 0f;
			m_Curvas.largo = 0f;
			for (int i = 1; i < puntos.Count; i++)
			{
				int num2 = i - 1;
				Transform transform2 = puntos[i];
				float b = Vector3.Distance(transform2.position, transform.position);
				BezierCurve bezierCurve = BezierCurve.FromTangent(transform.position, transform.TransformDirection(config.localStartTan * Mathf.LerpUnclamped(1f, b, config.tangetDistanceW) * config.tangetDistanceMod), transform2.position, transform2.TransformDirection(config.locaEndTan * Mathf.LerpUnclamped(1f, b, config.tangetDistanceW) * config.tangetDistanceMod));
				m_Curvas.curvas[num2] = bezierCurve;
				m_Curvas.points[num2] = (start: transform, end: transform2);
				transform = transform2;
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
			W = Mathf.Clamp(W, 0f, 1f);
			m_currentRecorridoWeigth = W;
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
			W = Mathf.Clamp(W, 0f, 1f);
			GetTrayecto(W, m_Curvas, config.localForward, config.localUp, out position, out var proyectedRecorridoTangent, out var proyectedRecorridoCrossTangent);
			rotation = Quaternion.LookRotation(proyectedRecorridoTangent, proyectedRecorridoCrossTangent);
		}

		public void ResetRecorrido()
		{
			Clear();
		}

		public override void OnUpdateEvent2()
		{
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
					GetTrayecto(m_currentRecorridoWeigth, m_Curvas, config.localForward, config.localUp, out m_currentProyectedPoint, out m_currentTangent, out m_currentCrossTangent);
					base.enabled = false;
				}
				else
				{
					float value = m_currentRecorridoWeigth + configVelocityByTangentChange.step;
					Clamp01(ref value);
					GetTrayectoTangent(value, m_Curvas, out var proyectedRecorridoTangent);
					float value2 = Vector3.Angle(proyectedRecorridoTangent, m_currentTangent);
					float t = Mathf.InverseLerp(0f, configVelocityByTangentChange.angleToMinVelMod, value2).OutPow(configVelocityByTangentChange.angleInPower);
					m_velModByTangets = Mathf.Lerp(1f, configVelocityByTangentChange.minVelMod, t);
					m_currentRecorridoWeigth += Time.deltaTime * config.velocidad * m_currentRecorridoVelModByTangets;
					Clamp01(ref m_currentRecorridoWeigth);
					GetTrayecto(m_currentRecorridoWeigth, m_Curvas, config.localForward, config.localUp, out m_currentProyectedPoint, out m_currentTangent, out m_currentCrossTangent);
					if (m_velModByTangets < m_currentRecorridoVelModByTangets)
					{
						m_currentRecorridoVelModByTangets = Mathf.MoveTowards(m_currentRecorridoVelModByTangets, m_velModByTangets, Time.deltaTime * configVelocityByTangentChange.deAcceleration * config.velocidad);
					}
					else
					{
						m_currentRecorridoVelModByTangets = Mathf.MoveTowards(m_currentRecorridoVelModByTangets, m_velModByTangets, Time.deltaTime * configVelocityByTangentChange.acceleration * config.velocidad);
					}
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

		private static void Clamp01(ref float value)
		{
			if (value >= 1f)
			{
				value = Mathf.Clamp(value - 1f, 0f, 1f);
			}
		}

		private static void GetTrayectoTangent(float w, Curvas curvas, out Vector3 proyectedRecorridoTangent)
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
			_ = ref curvas.points[num];
			proyectedRecorridoTangent = CurveUtility.EvaluateTangent(curve, t);
		}

		private static void GetTrayecto(float w, Curvas curvas, Vector3 localTangetVector, Vector3 localCrossTangetVector, out Vector3 proyectedRecorridoPoint, out Vector3 proyectedRecorridoTangent, out Vector3 proyectedRecorridoCrossTangent)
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

		public Vector3 FindFarthestPointFrom(Vector3 form, out float worldWeight)
		{
			worldWeight = 0f;
			if (m_Curvas?.curvas == null)
			{
				return form;
			}
			Vector3 result = form;
			float num = float.MinValue;
			for (int i = 0; i < m_Curvas.curvas.Length; i++)
			{
				BezierCurve curve = m_Curvas.curvas[i];
				(float, float, int) tuple = m_Curvas.globalWeightToindex[i];
				for (int j = 0; j <= 8; j++)
				{
					float t = (float)j / 8f;
					Vector3 vector = CurveUtility.EvaluatePosition(curve, t);
					float sqrMagnitude = (form - vector).sqrMagnitude;
					if (sqrMagnitude > num)
					{
						num = sqrMagnitude;
						result = vector;
						worldWeight = Mathf.Lerp(tuple.Item1, tuple.Item2, t);
					}
				}
			}
			return result;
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
		}
	}
}
