using System;
using System.Collections.Generic;
using Assets.FinalIk;
using Assets.TValle.BeachGirl.Runtime.IK;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt.Transformadores;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.LookAt
{
	[RequireComponent(typeof(LookAtIK))]
	[RequireComponent(typeof(LookAtIKUpdater))]
	[RequireComponent(typeof(IProveedorDeData))]
	[RequireComponent(typeof(PostSuavizadorDeRotacionesGenerico))]
	public sealed class LookAtIK_TargetTransformer : CustomMonobehaviour
	{
		public interface IProveedorDeTarget
		{
			bool TryObtener(LookAtTargetWieghtParCollection.EvaluadorDeRango evaluadorEnRango, Vector3 bodyForward, Vector3 posicionGlobalOrigen, float minDistance, out Vector3 targetPosition, out float velocityMod, out float w);
		}

		public interface IProveedorDeData
		{
			BoneState ObtenerLastBonePreIKEstado();

			BoneState ObtenerHeadPreIKEstado();

			BoneState ObtenerNeckPreIKEstado();

			BoneState ObtenerChestPreIKEstado();

			BoneState ObtenerSpinePreIKEstado();

			BoneState ObtenerLastBonePostIKEstado();

			BoneState ObtenerHeadPostIKEstado();

			BoneState ObtenerNeckPostIKEstado();

			BoneState ObtenerChestPostIKEstado();

			BoneState ObtenerSpinePostIKEstado();
		}

		[Serializable]
		public class AnguloMuertoHaciaAbajoConfig
		{
			[Serializable]
			public struct Angles
			{
				[Range(0f, 89.9f)]
				public float keepTrack;

				[Range(0f, 179.9f)]
				public float clamp;
			}

			public bool debugDraw;

			public bool activar = true;

			[Range(0f, 1f)]
			public float weight = 1f;

			public Angles angulosFrontales = new Angles
			{
				keepTrack = 15f,
				clamp = 10f
			};

			public Angles angulosTrasero = new Angles
			{
				keepTrack = 10f,
				clamp = 10f
			};

			[Range(0f, 1f)]
			public float consevarMagnitud = 0.5f;

			public OrientacionMod verticalMods = new OrientacionMod
			{
				power = 0.33f,
				weight = 1f
			};
		}

		[Serializable]
		public class AnguloMuertoHaciaAtrasConfig
		{
			public bool debugDraw;

			public bool activar = true;

			[Range(0f, 1f)]
			public float weight = 1f;

			[Range(0f, 89.9f)]
			public float anguloMuerto = 35f;

			public OrientacionMod verticalMods = new OrientacionMod
			{
				power = 3f,
				weight = 1f
			};
		}

		[Range(0f, 1f)]
		public float TransformerWeight = 1f;

		public bool debugDraw;

		private IProveedorDeTarget m_proveedorDeTarget;

		private IProveedorDeData m_proveedorDeData;

		private LookAtIK m_LookAt;

		private LookAtIKUpdater m_updater;

		private PostSuavizadorDeRotacionesGenerico m_suavizador;

		[ReadOnlyUI]
		[SerializeField]
		private float internalW;

		[Range(0f, 180f)]
		public float maxAngleToTarget = 90f;

		public float minDistanceTarget = 0.2f;

		[Range(0f, 1f)]
		public float headWeight;

		[Range(0f, 1f)]
		public float neckWeight;

		[Range(0f, 1f)]
		public float chestWeight = 1f;

		[Range(0f, 1f)]
		public float spineWeight = 1f;

		[NonSerialized]
		private float? m_lastTime;

		public AnguloMuertoHaciaAtrasConfig anguloMuertoHaciaAtrasConfig = new AnguloMuertoHaciaAtrasConfig();

		public AnguloMuertoHaciaAbajoConfig anguloMuertoHaciaAbajoConfig = new AnguloMuertoHaciaAbajoConfig();

		public float LookAtWeightChangeVelocity = 3f;

		private ICharacter m_Character;

		public LookAtEstadisticas estadisticasHaciaTarget;

		public LookAtEstadisticas estadisticasHead;

		private LookAtEstadisticas estadisticasHaciaTargetTransformado;

		[SerializeField]
		[ReadOnlyUI]
		private Vector3 m_lastProvidedTargetPosition;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastVelocityMod = 1f;

		[ReadOnlyUI]
		[SerializeField]
		private int m_lastVSide;

		[ReadOnlyUI]
		[SerializeField]
		private int m_lastHSide;

		[ReadOnlyUI]
		[SerializeField]
		private float m_lastAlguloMuertoHaciaAbajo;

		private List<ILookAtIKTargetTransformer> m_transformadores = new List<ILookAtIKTargetTransformer>();

		[ReadOnlyUI]
		[SerializeField]
		private float m_deltaTime;

		private LookAtTargetWieghtParCollection.EvaluadorDeRango evaluadorDeAnguloRango;

		public bool estaMirandoDerecha => m_lastVSide <= 0;

		public bool estaMirandoIzquierda => m_lastVSide >= 0;

		public float weight => internalW;

		public LookAtIK lookAtIK => m_LookAt;

		public Vector3 lastProvidedTargetPosition => m_lastProvidedTargetPosition;

		public Vector3 preUpdateHeadPosition { get; set; }

		public Quaternion preUpdateHeadRotation { get; set; }

		public Vector3 preUpdateSpinePosition { get; set; }

		public Quaternion preUpdateSpineRotation { get; set; }

		public Vector3 postUpdateHeadPosition { get; set; }

		public Quaternion postUpdateHeadRotation { get; set; }

		public Vector3 postUpdateSpinePosition { get; set; }

		public Quaternion postUpdateSpineRotation { get; set; }

		public event Action<LookAtIK_TargetTransformer> updating;

		public event Action<LookAtIK_TargetTransformer> updated;

		public event Action<LookAtIK_TargetTransformer> onCambioDeOrientacionHorizontal;

		private bool EstaEnAngle(Vector3 headPosition, Vector3 bodyForward, Vector3 posicionGlobal)
		{
			Vector3 to = posicionGlobal - headPosition;
			return Vector3.Angle(bodyForward, to) <= maxAngleToTarget;
		}

		protected override void AwakeUnityEvent()
		{
			evaluadorDeAnguloRango = EstaEnAngle;
			base.AwakeUnityEvent();
			m_Character = GetComponentInParent<ICharacter>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_LookAt = GetComponent<LookAtIK>();
			m_updater = GetComponent<LookAtIKUpdater>();
			m_suavizador = GetComponent<PostSuavizadorDeRotacionesGenerico>();
			m_proveedorDeTarget = GetComponentInParent<IProveedorDeTarget>();
			m_proveedorDeData = GetComponent<IProveedorDeData>();
			if (m_suavizador == null)
			{
				throw new ArgumentNullException("m_suavizador", "m_suavizador null reference.");
			}
			if (m_proveedorDeTarget == null)
			{
				throw new ArgumentNullException("m_proveedorDeTarget", "m_proveedorDeTarget null reference.");
			}
			if (m_proveedorDeData == null)
			{
				throw new ArgumentNullException("m_proveedorDeData", "m_proveedorDeData null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			GetComponentsInChildren(m_transformadores);
			m_transformadores.Sort((ILookAtIKTargetTransformer x, ILookAtIKTargetTransformer y) => x.order.CompareTo(y.order));
			m_updater.updating += OnUpdating;
			m_updater.updated += OnUpdated;
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_updater != null)
			{
				m_updater.updating -= OnUpdating;
				m_updater.updated -= OnUpdated;
			}
			internalW = 0f;
			m_lastTime = null;
			m_transformadores.Clear();
			m_suavizador.modificadorDeVelocidad.moded = 1f;
		}

		private void OnUpdating(LookAtIKUpdater obj)
		{
			Actualizar();
		}

		private static Vector3 ObtenerDirectionW(float headWeight, float neckWeight, float chestWeight, float spineWeight, Vector3 headDirection, Vector3 neckDirection, Vector3 chestDirection, Vector3 spineDirection)
		{
			Vector3 zero = Vector3.zero;
			headDirection = Vector3.Lerp(zero, headDirection, headWeight);
			neckDirection = Vector3.Lerp(zero, neckDirection, neckWeight);
			chestDirection = Vector3.Lerp(zero, chestDirection, chestWeight);
			spineDirection = Vector3.Lerp(zero, spineDirection, spineWeight);
			return (headDirection + neckDirection + chestDirection + spineDirection).normalized;
		}

		private void OnUpdated(LookAtIKUpdater obj)
		{
			BoneState boneState = m_proveedorDeData.ObtenerHeadPostIKEstado();
			BoneState boneState2 = m_proveedorDeData.ObtenerNeckPostIKEstado();
			BoneState boneState3 = m_proveedorDeData.ObtenerChestPostIKEstado();
			BoneState boneState4 = m_proveedorDeData.ObtenerSpinePostIKEstado();
			Vector3 vector = ObtenerDirectionW(headWeight, neckWeight, chestWeight, spineWeight, boneState.up, boneState2.up, boneState3.up, boneState4.up);
			Vector3 forward = ObtenerDirectionW(headWeight, neckWeight, chestWeight, spineWeight, boneState.forward, boneState2.forward, boneState3.forward, boneState4.forward);
			estadisticasHead.Actualizar(forward, vector, boneState.forward);
			postUpdateHeadPosition = boneState.position;
			postUpdateHeadRotation = Quaternion.LookRotation(boneState.forward, boneState.up);
			postUpdateSpinePosition = boneState3.position;
			postUpdateSpineRotation = Quaternion.LookRotation(forward, vector);
			this.updated?.Invoke(this);
		}

		private void Actualizar()
		{
			int lastVSide = m_lastVSide;
			if (!m_lastTime.HasValue)
			{
				m_deltaTime = Time.deltaTime;
			}
			else
			{
				m_deltaTime = Time.time - m_lastTime.Value;
			}
			float w = 0f;
			float velocityMod = 1f;
			BoneState boneState = m_proveedorDeData.ObtenerHeadPreIKEstado();
			BoneState boneState2 = m_proveedorDeData.ObtenerNeckPreIKEstado();
			BoneState boneState3 = m_proveedorDeData.ObtenerChestPreIKEstado();
			BoneState boneState4 = m_proveedorDeData.ObtenerSpinePreIKEstado();
			BoneState boneState5 = m_proveedorDeData.ObtenerLastBonePreIKEstado();
			Vector3 vector = ObtenerDirectionW(headWeight, neckWeight, chestWeight, spineWeight, boneState.up, boneState2.up, boneState3.up, boneState4.up);
			Vector3 vector2 = ObtenerDirectionW(headWeight, neckWeight, chestWeight, spineWeight, boneState.forward, boneState2.forward, boneState3.forward, boneState4.forward);
			Vector3 position = boneState5.position;
			Quaternion rotation = Quaternion.LookRotation(vector2, vector);
			_ = debugDraw;
			preUpdateHeadPosition = boneState.position;
			preUpdateHeadRotation = Quaternion.LookRotation(boneState.forward, boneState.up);
			preUpdateSpinePosition = boneState3.position;
			preUpdateSpineRotation = Quaternion.LookRotation(vector2, vector);
			this.updating?.Invoke(this);
			Vector3 vector3 = (m_lastProvidedTargetPosition = position + boneState.forward);
			try
			{
				if (!m_proveedorDeTarget.TryObtener(evaluadorDeAnguloRango, vector2, position, minDistanceTarget, out var targetPosition, out velocityMod, out w))
				{
					return;
				}
				m_lastProvidedTargetPosition = Vector3.Lerp(vector3, targetPosition, w * TransformerWeight);
				vector3 = targetPosition;
				estadisticasHaciaTargetTransformado.Actualizar(vector2, vector, targetPosition - position);
				_ = m_Character.escala;
				if (anguloMuertoHaciaAtrasConfig.activar)
				{
					targetPosition = AnguloMuertoHaciaAtras(ref m_lastVSide, targetPosition, anguloMuertoHaciaAtrasConfig.anguloMuerto, anguloMuertoHaciaAtrasConfig.weight, anguloMuertoHaciaAtrasConfig.verticalMods, estadisticasHaciaTargetTransformado, vector2, vector, position, anguloMuertoHaciaAtrasConfig.debugDraw);
				}
				estadisticasHaciaTargetTransformado.Actualizar(vector2, vector, targetPosition - position);
				if (anguloMuertoHaciaAbajoConfig.activar)
				{
					targetPosition = AnguloMuertoHaciaAbajo(ref m_lastHSide, ref m_lastAlguloMuertoHaciaAbajo, targetPosition, anguloMuertoHaciaAbajoConfig.angulosFrontales.keepTrack, anguloMuertoHaciaAbajoConfig.angulosTrasero.keepTrack, anguloMuertoHaciaAbajoConfig.weight, anguloMuertoHaciaAbajoConfig.consevarMagnitud, anguloMuertoHaciaAbajoConfig.verticalMods, estadisticasHaciaTargetTransformado, vector2, vector, position, anguloMuertoHaciaAbajoConfig.debugDraw);
				}
				for (int i = 0; i < m_transformadores.Count; i++)
				{
					ILookAtIKTargetTransformer lookAtIKTargetTransformer = m_transformadores[i];
					if (lookAtIKTargetTransformer.isActiveAndEnabled)
					{
						targetPosition = lookAtIKTargetTransformer.Transformar(position, rotation, targetPosition);
					}
				}
				estadisticasHaciaTargetTransformado.Actualizar(vector2, vector, targetPosition - position);
				m_LookAt.solver.IKPosition = targetPosition;
			}
			finally
			{
				_ = debugDraw;
				estadisticasHaciaTarget.Actualizar(vector2, vector, vector3 - position);
				internalW = Mathf.MoveTowards(internalW, w * TransformerWeight, m_deltaTime * LookAtWeightChangeVelocity);
				m_LookAt.solver.IKPositionWeight = internalW;
				m_lastTime = Time.time;
				m_lastVelocityMod = Mathf.MoveTowards(m_lastVelocityMod, velocityMod, m_deltaTime * LookAtWeightChangeVelocity * 0.5f);
				ref ValorModificable modificadorDeAceleracion = ref m_suavizador.modificadorDeAceleracion;
				float moded = (m_suavizador.modificadorDeVelocidad.moded = m_lastVelocityMod);
				modificadorDeAceleracion.moded = moded;
				if (!anguloMuertoHaciaAtrasConfig.activar)
				{
					m_lastVSide = ((!(estadisticasHaciaTargetTransformado.anguloHorizontal >= 0f)) ? 1 : (-1));
				}
				if (m_lastVSide != lastVSide)
				{
					this.onCambioDeOrientacionHorizontal?.Invoke(this);
				}
			}
		}

		private static Vector3 AnguloMuertoHaciaAbajo(ref int lastSide, ref float keepTrackAngle, Vector3 punto, float keepTrackAngleFrontal, float keepTrackAngleTrasero, float weight, float consevarMagnitud, OrientacionMod verticalMods, LookAtEstadisticas estadisticas, Vector3 forward, Vector3 up, Vector3 position, bool debugdraw)
		{
			if (lastSide == 0)
			{
				lastSide = 1;
			}
			if (lastSide == 1)
			{
				keepTrackAngle = keepTrackAngleTrasero;
			}
			else
			{
				keepTrackAngle = keepTrackAngleFrontal;
			}
			float anguloVerticalOnPlane = estadisticas.anguloVerticalOnPlane;
			float haciaAbajoAprox = estadisticas.haciaAbajoAprox;
			bool flag = haciaAbajoAprox == 0f;
			float t = Mathf.InverseLerp(0f, -90f, anguloVerticalOnPlane);
			t = Mathf.Lerp(90f, 0f, t);
			bool num = t >= 90f || flag || t > keepTrackAngle;
			bool flag2 = estadisticas.anguloHorizontalAbs <= 90f;
			if (num)
			{
				lastSide = ((!flag2) ? 1 : (-1));
				return punto;
			}
			Quaternion quaternion = Quaternion.LookRotation(forward, up);
			Quaternion quaternion2 = Quaternion.AngleAxis(keepTrackAngle * (float)lastSide, Vector3.right);
			Vector3 planeNormal = quaternion * quaternion2 * Vector3.forward;
			Vector3 copi = punto - position;
			Vector3 vector = Math3d.ProjectPointOnPlane(planeNormal, position, punto);
			Vector3 vec = vector - position;
			vector = position + vec.SetMagnitud(copi, consevarMagnitud);
			float num2 = verticalMods.weight * haciaAbajoAprox.InPow(verticalMods.power);
			int num3 = 1;
			return Vector3.Slerp(punto, vector, weight * (float)num3 * num2);
		}

		private static Vector3 AnguloMuertoHaciaAtras(ref int lastSide, Vector3 punto, float anguloMuerto, float weight, OrientacionMod verticalMods, LookAtEstadisticas estadisticas, Vector3 forward, Vector3 up, Vector3 position, bool debugdraw)
		{
			if (lastSide == 0)
			{
				lastSide = 1;
			}
			anguloMuerto = Mathf.Abs(anguloMuerto);
			float anguloHorizontal = estadisticas.anguloHorizontal;
			if (Mathf.Abs(anguloHorizontal) < 180f - anguloMuerto)
			{
				bool flag = anguloHorizontal >= 0f;
				lastSide = ((!flag) ? 1 : (-1));
				return punto;
			}
			Quaternion quaternion = Quaternion.LookRotation(forward, up);
			Quaternion quaternion2 = Quaternion.AngleAxis(anguloMuerto * (float)lastSide, Vector3.up);
			Vector3 vector = Math3d.ProjectPointOnPlane(quaternion * quaternion2 * Vector3.right, position, punto);
			Vector3 copi = punto - position;
			Vector3 vec = vector - position;
			vector = position + vec.SetMagnitud(copi, 0.5f);
			float num = 1f - Mathf.Clamp01(estadisticas.verticalMod.InPow(verticalMods.power) * verticalMods.weight * weight);
			return Vector3.Slerp(punto, vector, weight * num);
		}
	}
}
