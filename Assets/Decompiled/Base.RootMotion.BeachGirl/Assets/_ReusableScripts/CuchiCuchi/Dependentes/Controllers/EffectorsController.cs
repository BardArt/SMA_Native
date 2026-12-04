using System;
using System.Collections.Generic;
using Assets.Base.RootMotion.BeachGirl.Runtime.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.FinalIK;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public class EffectorsController : ControllerColaDePrioridadBase<EffectorsController.Stado, EffectorsController.Orden, EffectorsController.Colas, EffectorsController, EffectorsController.Tipo>
	{
		public enum EffectorType
		{
			animator
		}

		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public Vector3 offset;

			public EffectorType effectorType;

			public AnimationCurve curve;

			[SerializeField]
			[ReadOnlyUI]
			private CoolDown m_isBlending = new CoolDown();

			[SerializeField]
			[ReadOnlyUI]
			private Vector3 m_BlendingFromOffset;

			private bool m_flagToBlend;

			private float m_flagToBlendTime;

			public Tipo tipo => base.tipoId;

			public bool isBlending
			{
				get
				{
					if (!m_flagToBlend)
					{
						return m_isBlending.isOn;
					}
					return true;
				}
			}

			public float blendingWeight
			{
				get
				{
					if (m_flagToBlend)
					{
						return 0f;
					}
					return Mathf.InverseLerp(0.1f, 1f, 1f - m_isBlending.mod);
				}
			}

			public Orden(Tipo id, int prioridad, float duracion, ControllerPrioridadConfig priConfig, Action<Orden> comenzadaCallBack, Action<Orden> terminadaCallBack)
				: base(id, prioridad, duracion, priConfig, comenzadaCallBack, terminadaCallBack)
			{
			}

			public void FlagAsBlending(float duracionDeBlending, Vector3 fromOffset)
			{
				if (duracionDeBlending <= 0f)
				{
					duracionDeBlending = base.duracion * 0.1f;
				}
				if (isBlending)
				{
					throw new NotSupportedException();
				}
				m_BlendingFromOffset = fromOffset;
				if (base.stared)
				{
					duracionDeBlending = Mathf.Min(duracionDeBlending, base.tiempoRestante);
					if (!(duracionDeBlending <= 0f))
					{
						m_isBlending.ApplyNext(duracionDeBlending);
					}
				}
				else
				{
					m_flagToBlendTime = duracionDeBlending;
					m_flagToBlend = true;
				}
			}

			public Vector3 ObtenerCurrentBlend()
			{
				if (!isBlending)
				{
					throw new InvalidOperationException();
				}
				if (m_BlendingFromOffset.sqrMagnitude == 0f)
				{
					Debug.LogError("Blending es zero");
				}
				return Vector3.Lerp(m_BlendingFromOffset, offset, blendingWeight);
			}

			private void ObtenerOffsetYEvaluacion(EffectorsController dataUpdate, out Vector3 Offset, out float Evaluacion)
			{
				float time = base.currentTimeMod;
				AnimationCurve animationCurve = ((curve == null) ? dataUpdate.m_curve : curve);
				Evaluacion = animationCurve.Evaluate(time);
				Evaluacion = Mathf.Clamp(Evaluacion, -1f, 1f);
				if (isBlending)
				{
					Offset = ObtenerCurrentBlend();
				}
				else
				{
					Offset = offset;
				}
			}

			protected override void OnDetenidaPorUsuario(EffectorsController dataUpdate)
			{
				if (effectorType == EffectorType.animator)
				{
					SetTarget(dataUpdate.m_animatorEffector, Vector3.zero, dataUpdate);
					return;
				}
				throw new ArgumentOutOfRangeException();
			}

			protected override bool UpdateOrden(EffectorsController dataUpdate, bool esPrimerUpdate)
			{
				if (esPrimerUpdate && m_flagToBlend)
				{
					m_isBlending.ApplyNext(m_flagToBlendTime);
					m_flagToBlend = false;
				}
				if (Termino())
				{
					if (effectorType == EffectorType.animator)
					{
						SetTarget(dataUpdate.m_animatorEffector, Vector3.zero, dataUpdate);
						return false;
					}
					throw new ArgumentOutOfRangeException();
				}
				ObtenerOffsetYEvaluacion(dataUpdate, out var Offset, out var Evaluacion);
				Offset *= Evaluacion;
				if (effectorType == EffectorType.animator)
				{
					SetTarget(dataUpdate.m_animatorEffector, Offset, dataUpdate);
					DisminuirPrioridadAcumulativaDelta(0.2f);
					return true;
				}
				throw new ArgumentOutOfRangeException();
			}

			private void SetTarget(LocalEffectorOffset effector, Vector3 nuevoOffset, EffectorsController dataUpdate)
			{
				if (dataUpdate.debugDraw)
				{
					dataUpdate.ObtenerBoneDeTipo(tipo);
					effector.transform.TransformDirection(nuevoOffset);
				}
				switch (tipo)
				{
				case Tipo.body:
					effector.bodyOffset = nuevoOffset;
					break;
				case Tipo.leftShoulder:
					effector.leftShoulderOffset = nuevoOffset;
					break;
				case Tipo.rightShoulder:
					effector.rightShoulderOffset = nuevoOffset;
					break;
				case Tipo.leftThigh:
					effector.leftThighOffset = nuevoOffset;
					break;
				case Tipo.rightThigh:
					effector.rightThighOffset = nuevoOffset;
					break;
				case Tipo.leftHand:
					effector.leftHandOffset = nuevoOffset;
					break;
				case Tipo.rightHand:
					effector.rightHandOffset = nuevoOffset;
					break;
				case Tipo.leftFoot:
					effector.leftFootOffset = nuevoOffset;
					break;
				case Tipo.rightFoot:
					effector.rightFootOffset = nuevoOffset;
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}

			public Keyframe CurrentKey(AnimationCurve defaultcurve)
			{
				if (defaultcurve == null)
				{
					throw new ArgumentNullException("defaultcurve", "defaultcurve null reference.");
				}
				AnimationCurve animationCurve = ((curve == null) ? defaultcurve : curve);
				if (!base.stared)
				{
					return animationCurve[0];
				}
				float time = (Time.time - base.startTime) / base.duracion;
				float value = animationCurve.Evaluate(time);
				return new Keyframe(time, value);
			}

			public Keyframe CurrentKey(AnimationCurve defaultcurve, out Keyframe beforeCurrentKey)
			{
				Keyframe result = CurrentKey(defaultcurve);
				AnimationCurve animationCurve = ((curve == null) ? defaultcurve : curve);
				for (int num = animationCurve.length - 1; num >= 0; num--)
				{
					Keyframe keyframe = animationCurve[num];
					if (keyframe.time <= result.time)
					{
						beforeCurrentKey = keyframe;
						return result;
					}
				}
				beforeCurrentKey = animationCurve[0];
				return result;
			}

			protected override void OnTerminada(EffectorsController dataUpdate, bool abruptamente)
			{
			}

			protected override bool OnTerminando(EffectorsController dataUpdate, bool primerUpdate, Orden ordenEsperandoDetencion)
			{
				return true;
			}

			protected override void OnStart(EffectorsController dataUpdate)
			{
			}
		}

		[Serializable]
		public class DebugCurvaGenerada
		{
			public bool debugConvinacionDeCurvas;

			public AnimationCurve debugCurvaOriginal;

			public AnimationCurve debugCurvaConvinada;
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		public enum Tipo
		{
			body,
			leftShoulder,
			rightShoulder,
			leftThigh,
			rightThigh,
			leftHand,
			rightHand,
			leftFoot,
			rightFoot
		}

		public bool debugLog;

		public bool debugDraw;

		public bool permitirCombinaciones = true;

		private LocalEffectorOffset m_animatorEffector;

		[Obsolete("", true)]
		private LocalEffectorOffset m_pelvisEffector;

		[SerializeField]
		private AnimationCurve m_curve;

		[SerializeField]
		private DebugCurvaGenerada m_DebugCurvaGenerada;

		private AnimatorCharacter m_AnimatorCharacter;

		public Transform animatorTransform => m_animatorEffector.transform;

		protected override GlobalUpdater.UpdateType? updateTypeAutomatico => GlobalUpdater.UpdateType.update3;

		protected override int cantidadDeEstados => 9;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			Animator componentInChildren = (m_AnimatorCharacter = GetComponentInParent<AnimatorCharacter>()).GetComponentInChildren<Animator>();
			IIKUpdater componentEnRoot = this.GetComponentEnRoot<IIKUpdater>();
			IReadOnlyList<Component> readOnlyList = componentEnRoot.SortedIKsDeLayer(0);
			if (componentEnRoot.CantidadDePasadasDeIK(0) < 2)
			{
				Debug.LogWarning("seria bueno tener mas de una pasada de ik:", readOnlyList[0]);
			}
			m_animatorEffector = componentInChildren.transform.CreateChild("EffectorDe_" + GetType().Name).gameObject.AddComponent<LocalEffectorOffset>();
			m_animatorEffector.Init(IKLayerFlag.primero, IKOrderFlag.primero, IKPassOrderFlag.ultimo);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				Component component = readOnlyList[i];
				((FullBodyBipedIK)component).solver.leftHandEffector.maintainRelativePositionWeight = 0.2f;
				((FullBodyBipedIK)component).solver.rightHandEffector.maintainRelativePositionWeight = 0.2f;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if ((bool)m_animatorEffector)
			{
				UnityEngine.Object.Destroy(m_animatorEffector.gameObject);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_animatorEffector.weight = 0f;
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_animatorEffector.weight = 1f;
		}

		public bool TryMove(Tipo tipo, Vector3 worldOffset, float duracion, int prioridad, AnimationCurve curve = null, Tipo? tipo2 = null)
		{
			return TryMoveComplete(tipo, worldOffset, duracion, EffectorType.animator, prioridad, ControllerPrioridadConfig.prioridad, prioridadInclusive: false, null, null, isWorldOffset: true, curve, convinable: true, tipo2);
		}

		public bool TryMove(Tipo tipo, Vector3 worldOffset, float duracion, int prioridad, bool prioridadInclusive, AnimationCurve curve = null, bool convinable = true, Tipo? tipo2 = null)
		{
			return TryMoveComplete(tipo, worldOffset, duracion, EffectorType.animator, prioridad, ControllerPrioridadConfig.prioridad, prioridadInclusive, null, null, isWorldOffset: true, curve, convinable, tipo2);
		}

		public bool TryMoveComplete(Tipo tipo, Vector3 offset, float duracion, EffectorType effectorType, int prioridad, ControllerPrioridadConfig priConfig, bool prioridadInclusive, Action<Orden> comenzadaCallBack, Action<Orden> terminadaCallBack, bool isWorldOffset = true, AnimationCurve curve = null, bool convinable = true, Tipo? tipo2 = null)
		{
			if (debugLog)
			{
				Debug.Log("//Mode de Tipo: " + tipo.ToString() + ", TryMove().");
			}
			if (offset == Vector3.zero)
			{
				throw new InvalidOperationException("controllador de efector, orden con offset zero");
			}
			if (OrdenAnuladaPorPrioridadBaja(priConfig, tipo, out var ocupando))
			{
				if (debugLog)
				{
					Debug.Log("Mode de Tipo: " + tipo.ToString() + ", anulado por PrioridadBaja");
				}
				return false;
			}
			bool librePorPrioridad = false;
			if (OrdenAnuladaPorPrioridadMenor(priConfig, prioridad, tipo, prioridadInclusive, out ocupando, out librePorPrioridad))
			{
				if (debugLog)
				{
					Debug.Log("Mode de Tipo: " + tipo.ToString() + ", anulado por PrioridadMenor");
				}
				return false;
			}
			if (priConfig == ControllerPrioridadConfig.interrumpir && !TipoDeOrdenEstaLibre(tipo, out ocupando))
			{
				librePorPrioridad = true;
			}
			bool num = permitirCombinaciones && convinable && librePorPrioridad && ocupando.stared;
			bool flag = false;
			float num2 = 0f;
			if (num)
			{
				AnimationCurve debugCurvaOriginal = curve;
				Keyframe currentKey = ocupando.CurrentKey(m_curve);
				curve = ConvinarV3((curve == null) ? m_curve : curve, currentKey, out var duracionAñadida);
				num2 = duracion * duracionAñadida;
				duracion += num2;
				if (m_DebugCurvaGenerada.debugConvinacionDeCurvas)
				{
					m_DebugCurvaGenerada.debugCurvaConvinada = curve;
					m_DebugCurvaGenerada.debugCurvaOriginal = debugCurvaOriginal;
				}
				flag = true;
				if (debugLog)
				{
					Debug.Log("Convinacion de Curvas: ORIGINAL: t:" + currentKey.time + " v:" + currentKey.value + " NUEVA: t:" + curve[0].time + " v:" + curve[0].value);
				}
			}
			Orden orden = new Orden(tipo, prioridad, duracion, priConfig, comenzadaCallBack, terminadaCallBack);
			orden.offset = ObtenerEffector(effectorType).transform.InverseTransformDirection(offset);
			orden.effectorType = effectorType;
			orden.curve = curve;
			if (flag)
			{
				Vector3 vector;
				if (ocupando.isBlending)
				{
					if (debugLog)
					{
						Debug.Log("FROM as Blending");
					}
					vector = ocupando.ObtenerCurrentBlend();
				}
				else
				{
					vector = ocupando.offset;
				}
				orden.FlagAsBlending(num2, vector);
				if (debugLog)
				{
					Debug.Log("SET Blending Offsets: CURRENT*1000: " + (orden.ObtenerCurrentBlend() * 1000f).ToString() + " FROM*1000: " + (vector * 1000f).ToString() + " TARGET*1000: " + (orden.offset * 1000f).ToString());
				}
			}
			if (ocupando != null && ocupando.tipo != orden.tipo)
			{
				throw new InvalidOperationException();
			}
			Procesar(ocupando == null, librePorPrioridad, priConfig, orden, interrumpirOrdenAbrutamente: true, debugLog);
			if (debugLog)
			{
				Debug.Log("//Mode de Tipo: " + tipo.ToString() + ", PROCESADO.");
			}
			if (tipo2.HasValue)
			{
				bool flag2 = TryMoveComplete(tipo2.Value, offset, duracion, effectorType, prioridad, priConfig, prioridadInclusive, comenzadaCallBack, terminadaCallBack, isWorldOffset, curve, convinable);
				if (debugLog && !flag2)
				{
					Debug.Log("Tipo2:" + tipo2.Value.ToString() + " no pudo Moverse.");
				}
			}
			return true;
		}

		[Obsolete]
		public void Move(Tipo tipo, Vector3 offset, float time, EffectorType effectorType, int prioridad, ControllerPrioridadConfig priConfig, bool prioridadInclusive, bool isWorldOffset = true, AnimationCurve curve = null, Tipo? tipo2 = null)
		{
		}

		public static AnimationCurve ConvinarV3(AnimationCurve basica, Keyframe currentKey, out float duracionAñadida)
		{
			AnimationCurve animationCurve = new AnimationCurve();
			animationCurve.AddKey(new Keyframe(0f, currentKey.value));
			Keyframe primeraKey = basica[0];
			float time = basica[basica.length - 1].time;
			duracionAñadida = CalcularTiempoAnumentar(currentKey, primeraKey);
			for (int i = 0; i < basica.length; i++)
			{
				Keyframe keyframe = basica[i];
				float num = keyframe.value;
				if (i == 0)
				{
					num = Mathf.Clamp(Mathf.Lerp(num, currentKey.value, 0.55f), -1f, 1f);
				}
				animationCurve.AddKey(TiempoComprimido(keyframe.time, time, time + duracionAñadida), num);
			}
			for (int j = 0; j < animationCurve.length; j++)
			{
				animationCurve.SmoothTangents(j, 0f);
			}
			return animationCurve;
		}

		public static AnimationCurve ConvinarV2(AnimationCurve target, Keyframe currentKey, out float duracionMod)
		{
			AnimationCurve animationCurve = new AnimationCurve();
			animationCurve.AddKey(new Keyframe(0f, currentKey.value));
			float time = target[target.length - 1].time;
			Keyframe keyframe = target[0];
			int num = 0;
			Keyframe keyframe2 = target[1];
			float num2 = keyframe.value - currentKey.value;
			float num3 = keyframe2.value - currentKey.value;
			bool flag = (num2 <= currentKey.value && num3 <= currentKey.value) || (num2 >= currentKey.value && num3 >= currentKey.value);
			if (!flag || (flag && Mathf.Abs(num2) > Mathf.Abs(num3)))
			{
				num = 1;
			}
			Keyframe primeraKey = target[num];
			float num4 = time - primeraKey.time;
			float num5 = CalcularTiempoAnumentar(currentKey, primeraKey);
			float num6 = time - (num4 + num5);
			duracionMod = Mathf.InverseLerp(0f, time, time - num6);
			for (int i = num; i < target.length; i++)
			{
				Keyframe keyframe3 = target[i];
				animationCurve.AddKey(keyframe3.time - num6, keyframe3.value);
			}
			for (int j = 0; j < animationCurve.length; j++)
			{
				animationCurve.SmoothTangents(j, 0f);
			}
			return animationCurve;
		}

		public Transform ObtenerBoneDeTipo(Tipo tipo)
		{
			return tipo switch
			{
				Tipo.body => m_AnimatorCharacter.bones.hips.transform, 
				Tipo.leftShoulder => m_AnimatorCharacter.bones.armsL.transform, 
				Tipo.rightShoulder => m_AnimatorCharacter.bones.armsR.transform, 
				Tipo.leftThigh => m_AnimatorCharacter.bones.legL.transform, 
				Tipo.rightThigh => m_AnimatorCharacter.bones.legR.transform, 
				Tipo.leftHand => m_AnimatorCharacter.bones.handL.transform, 
				Tipo.rightHand => m_AnimatorCharacter.bones.handR.transform, 
				Tipo.leftFoot => m_AnimatorCharacter.bones.footL.transform, 
				Tipo.rightFoot => m_AnimatorCharacter.bones.footR.transform, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		private static float CalcularTiempoAnumentar(Keyframe key, Keyframe primeraKey)
		{
			return Mathf.Abs(key.value - primeraKey.value) * 0.75f;
		}

		private static Keyframe TiempoComprimido(Keyframe original, float duracionOriginal, float nuevaDuracion)
		{
			float num = nuevaDuracion - duracionOriginal;
			return new Keyframe((duracionOriginal * original.time + num) / nuevaDuracion, original.value);
		}

		private static float TiempoComprimido(float time, float duracionOriginal, float nuevaDuracion)
		{
			float num = nuevaDuracion - duracionOriginal;
			return (duracionOriginal * time + num) / nuevaDuracion;
		}

		public static AnimationCurve Convinar(AnimationCurve target, Keyframe key)
		{
			int num = -1;
			float num2 = float.MaxValue;
			Vector2 b = new Vector2(key.time, key.value);
			for (int i = 0; i < target.length; i++)
			{
				Keyframe keyframe = target[i];
				float num3 = Vector2.Distance(new Vector2(keyframe.time, keyframe.value), b);
				float num4 = keyframe.time - key.time;
				if (num3 < num2 && num4 > 0f)
				{
					num2 = num3;
					num = i;
				}
			}
			AnimationCurve animationCurve = new AnimationCurve();
			animationCurve.AddKey(new Keyframe(0f, key.value));
			for (int j = num; j < target.length; j++)
			{
				animationCurve.AddKey(target[j]);
			}
			animationCurve.SmoothTangents(0, 1f);
			return animationCurve;
		}

		public TValleEffectorOffsetInteremedio ObtenerEffector(EffectorType effectorType)
		{
			if (effectorType == EffectorType.animator)
			{
				return m_animatorEffector;
			}
			throw new ArgumentOutOfRangeException(effectorType.ToString());
		}

		public override Tipo ParseIndexToTipoId(int index)
		{
			return (Tipo)index;
		}

		public override int ParseTipoIdToindex(Tipo id)
		{
			return (int)id;
		}

		protected override EffectorsController ObtenerUpdateData()
		{
			return this;
		}

		public static FullBodyBipedEffector ParceTipoAFullBodyBipedEffector(Tipo tipo)
		{
			return tipo switch
			{
				Tipo.body => FullBodyBipedEffector.Body, 
				Tipo.leftShoulder => FullBodyBipedEffector.LeftShoulder, 
				Tipo.rightShoulder => FullBodyBipedEffector.RightShoulder, 
				Tipo.leftThigh => FullBodyBipedEffector.LeftThigh, 
				Tipo.rightThigh => FullBodyBipedEffector.RightThigh, 
				Tipo.leftHand => FullBodyBipedEffector.LeftHand, 
				Tipo.rightHand => FullBodyBipedEffector.RightHand, 
				Tipo.leftFoot => FullBodyBipedEffector.LeftFoot, 
				Tipo.rightFoot => FullBodyBipedEffector.RightFoot, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}
	}
}
