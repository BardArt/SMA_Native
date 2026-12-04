using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.CustomEffectors;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones.Targets;
using RootMotion;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk
{
	public abstract class InteractionObjectV2Base : InteractionObject
	{
		public enum Estado
		{
			detenido,
			empezando,
			pausado,
			terminando
		}

		public delegate void UpdateHandler(IKSolverFullBodyBiped solver, InteractionEffector interactionEffector, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight);

		[Serializable]
		public class MultiplicadorCustom
		{
			public CustomBipedEffector applyToMask;

			[Tooltip("The curve type to multiply.")]
			public CurvaForCustomEffector.Type curve;

			[Tooltip("The multiplier of the curve's value.")]
			public float multiplier = 1f;

			public float outPower = 1f;

			public CurvaForCustomEffector.Type result;

			public bool active => applyToMask != CustomBipedEffector.None;

			public bool CanApplyTo(InteractionTargetTValle target)
			{
				return ((int)applyToMask).HasFlag((int)target.effectorType);
			}

			public float GetValue(CurvaForCustomEffector weightCurve, float timer)
			{
				return (weightCurve.GetValue(timer) * multiplier).OutPow(outPower);
			}
		}

		[Serializable]
		public class MultiplicadorNormal
		{
			public CustomBipedEffector applyToMask;

			[Tooltip("The curve type to multiply.")]
			public WeightCurve.Type curve;

			[Tooltip("The multiplier of the curve's value.")]
			public float multiplier = 1f;

			public float empezandoOutPower = 1f;

			public float terminandoInPower = 1f;

			public CurvaForCustomEffector.Type result;

			[Header("OBSOLETO: reemplazarlo con empezandoOutPower, terminandoInPower")]
			[Obsolete("", true)]
			public float outPower = 1f;

			public bool active => applyToMask != CustomBipedEffector.None;

			public float GetValue(WeightCurve weightCurve, float timer, Estado estado)
			{
				switch (estado)
				{
				case Estado.detenido:
				case Estado.pausado:
					return weightCurve.GetValue(timer) * multiplier;
				case Estado.empezando:
					return (weightCurve.GetValue(timer) * multiplier).OutPow(empezandoOutPower);
				case Estado.terminando:
					return (weightCurve.GetValue(timer) * multiplier).InPow(terminandoInPower);
				default:
					throw new ArgumentOutOfRangeException(estado.ToString());
				}
			}

			public bool CanApplyTo(InteractionTargetTValle target)
			{
				return ((int)applyToMask).HasFlag((int)target.effectorType);
			}

			public bool CanApplyTo(CustomBipedEffector customBipedEffector)
			{
				return ((int)applyToMask).HasFlag((int)customBipedEffector);
			}
		}

		[Serializable]
		public class CustomCurva
		{
			[Serializable]
			public enum Type
			{
				iterations
			}

			[Tooltip("The type of the curve (InteractionObject.WeightCurve.Type).")]
			public Type type;

			[Tooltip("The weight curve.")]
			public AnimationCurve curve;

			public bool ignorarIntTargetWeight;

			public float GetValue(float timer)
			{
				return curve.Evaluate(timer);
			}
		}

		[Serializable]
		public class LerpToCustomCurve
		{
			[Tooltip("The curve type to multiply.")]
			public WeightCurve.Type curve;

			public float inputMinValue;

			public float inputMaxValue = 1f;

			public float outputMinValue;

			public float outputMaxValue = 1f;

			[Tooltip("The resulting value will be applied to this channel.")]
			public CustomCurva.Type result;

			[Tooltip("0.5 and 3, equals 0.875.")]
			public float outPower = 1f;

			public bool ignorarIntTargetWeight;

			public bool ignorarInteractionEffectorWeight;

			public float GetValue(WeightCurve weightCurve, float timer)
			{
				float value = weightCurve.GetValue(timer);
				float num = Mathf.InverseLerp(inputMinValue, inputMaxValue, value);
				if (outPower > 0f)
				{
					num = num.OutPow(outPower);
				}
				return Mathf.Lerp(outputMinValue, outputMaxValue, num);
			}
		}

		[Serializable]
		public class MultiplierToCustomCurve
		{
			[Tooltip("The curve type to multiply.")]
			public WeightCurve.Type curve;

			[Tooltip("The multiplier of the curve's value.")]
			public float multiplier = 1f;

			[Tooltip("The resulting value will be applied to this channel.")]
			public CustomCurva.Type result;

			public bool ignorarIntTargetWeight;

			public bool ignorarInteractionEffectorWeight;

			public float GetValue(WeightCurve weightCurve, float timer)
			{
				float num = Mathf.Abs(multiplier);
				return weightCurve.GetValue(timer) * num;
			}
		}

		[Serializable]
		public class CurvaForCustomEffector
		{
			[Serializable]
			public enum Type
			{
				RotationWeight,
				[Tooltip("Por ahora solo las rodillas usan BendGoal")]
				BendGoal
			}

			public CustomBipedEffector applyToMask;

			[Tooltip("The curve type to multiply.")]
			public Type type;

			[Tooltip("The weight curve.")]
			public AnimationCurve curve;

			public bool active => applyToMask != CustomBipedEffector.None;

			public float GetValue(float timer)
			{
				return curve.Evaluate(timer);
			}

			public bool CanApplyTo(InteractionTargetTValle target)
			{
				return ((int)applyToMask).HasFlag((int)target.effectorType);
			}
		}

		[Serializable]
		public class MultiplierVersion2
		{
			public enum DefaultValueInfluence
			{
				ninguna,
				esOutputMinValue,
				esOutputMaxValue
			}

			[Tooltip("The curve type to multiply.")]
			public WeightCurve.Type curve;

			[Tooltip("The resulting value will be applied to this channel.")]
			public WeightCurve.Type result;

			[Tooltip("Zero or One to ignore, 0.5 and 3, equals 0.875.")]
			public float outPower = 1f;

			public float inputMinValue;

			public float inputMaxValue = 1f;

			public float outputMinValue;

			public float outputMaxValue = 1f;

			public DefaultValueInfluence defaultValueInfluence;

			public bool invertir;

			public bool ignorarInteractionEffectorWeight;

			public float GetValue(WeightCurve weightCurve, float timer, float defaultValue)
			{
				float value = weightCurve.GetValue(timer);
				float num = Mathf.InverseLerp(inputMinValue, inputMaxValue, value);
				if (outPower > 0f)
				{
					num = num.OutPow(outPower);
				}
				if (invertir)
				{
					num = 1f - num;
				}
				float a;
				float b;
				switch (defaultValueInfluence)
				{
				case DefaultValueInfluence.ninguna:
					a = outputMinValue;
					b = outputMaxValue;
					break;
				case DefaultValueInfluence.esOutputMinValue:
					a = defaultValue;
					b = outputMaxValue;
					break;
				case DefaultValueInfluence.esOutputMaxValue:
					a = outputMinValue;
					b = defaultValue;
					break;
				default:
					throw new ArgumentOutOfRangeException(defaultValueInfluence.ToString());
				}
				return Mathf.Lerp(a, b, num);
			}
		}

		[Header("V2 Config")]
		[Space]
		[Range(0f, 1f)]
		public float fixHandsInteractionTargetTwistWeight;

		[Tooltip("se buguea con bend goals  TODO")]
		public bool SetCustomPoseAsTargetsIfPosible;

		public List<MultiplierVersion2> multipliersV2;

		public CustomCurva[] customCurves;

		public MultiplierToCustomCurve[] multiplierToCustomCurve;

		public LerpToCustomCurve[] lerpToCustomCurve;

		[Space]
		[Range(0f, 1f)]
		[Tooltip("Solo para funciona interaction object de pies o pelvis")]
		public float highHeelPoseWeigth;

		[Range(0f, 1f)]
		[Tooltip("Solo para funciona interaction object de pies o pelvis")]
		public float highHeelToePoseWeigth = 1f;

		[Range(0f, 2f)]
		[Tooltip("Solo para funciona interaction object de pies o pelvis")]
		public float highHeelPoseHeightMod = 1f;

		[Tooltip("false para SIEMPRE aplicar Heigh, asi no este apoyando ningun pie")]
		public bool highHeelPoseHeightOnlyOnApoyando;

		public HumanBodyBones positionOffsetBoneSpace;

		public float defaultSpeedMod = 1f;

		public ValorModificable initialSpeedInMod;

		public ValorModificable speedInMod;

		public ValorModificable speedOutMod;

		[ReadOnlyUI]
		[SerializeField]
		private InteractionSystem m_currentSystem;

		[ReadOnlyUI]
		[SerializeField]
		private IAnimatorCharacter m_currentCharacter;

		private HashSet<InteractionEffector> m_currentEffectors = new HashSet<InteractionEffector>();

		[ReadOnlyUI]
		[SerializeField]
		protected Estado m_estado;

		public float lookAtVelocityMod = 1f;

		[SerializeField]
		private float m_lookAtPriorityV2 = 1f;

		private bool m_targetsValidChecked;

		protected InteractionTargetTValle[] m_customTargets;

		protected DiccionaryEnum<CustomBipedEffector, IIKCustomEffector> m_CustomEffectorOfType = new DiccionaryEnum<CustomBipedEffector, IIKCustomEffector>((CustomBipedEffector e) => (int)e);

		protected List<IIKCustomEffector> m_CustomEffector = new List<IIKCustomEffector>();

		[ReadOnlyUI]
		[SerializeField]
		private float m_length;

		[ReadOnlyUI]
		[SerializeField]
		private float m_FirstPauseTime;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_isInitiated;

		public bool interacting => m_currentSystem != null;

		public Estado estado => m_estado;

		public override Transform lookAtTarget
		{
			get
			{
				if (otherLookAtTarget != null)
				{
					return otherLookAtTarget;
				}
				return null;
			}
		}

		public float lookAtPriority => m_lookAtPriorityV2;

		public float firstPauseTime => m_FirstPauseTime;

		public bool isInitiated => m_isInitiated;

		public event Action<InteractionObjectV2Base> Initiating;

		public event Action<InteractionObjectV2Base> Initiated;

		public event Action<InteractionObjectV2Base, InteractionSystem> staring;

		public event Action<InteractionObjectV2Base, InteractionSystem> stared;

		public event Action<InteractionObjectV2Base, InteractionSystem> stoping;

		public event Action<InteractionObjectV2Base, InteractionSystem> stoped;

		public event Action<InteractionObjectV2Base, InteractionEffector> staringOnEffector;

		public event Action<InteractionObjectV2Base, InteractionEffector> staredOnEffector;

		public event Action<InteractionObjectV2Base, InteractionEffector> stopingOnEffector;

		public event Action<InteractionObjectV2Base, InteractionEffector> stopedOnEffector;

		public event UpdateHandler applying;

		public event UpdateHandler applyed;

		public override void Initiate()
		{
			initialSpeedInMod = new ValorModificable(defaultSpeedMod);
			speedInMod = new ValorModificable(defaultSpeedMod);
			speedOutMod = new ValorModificable(defaultSpeedMod);
			this.Initiating?.Invoke(this);
			base.Initiate();
			m_length = base.length;
			m_customTargets = (from t in base.targetsRoot.GetComponentsInChildren<InteractionTargetTValle>()
				where t.enabled
				select t).ToArray();
			m_FirstPauseTime = events.FirstOrDefault((InteractionEvent ev) => ev.pause)?.time ?? (-1f);
			m_isInitiated = true;
			this.Initiated?.Invoke(this);
			this.Initiating = null;
			this.Initiated = null;
		}

		public void OnStartInteraction(InteractionSystem interactionSystem, InteractionEffector effector)
		{
			if (interactionSystem == null)
			{
				throw new ArgumentNullException("interactionSystem", "interactionSystem null reference.");
			}
			if (effector == null)
			{
				throw new ArgumentNullException("efecctor", "efecctor null reference.");
			}
			if (m_currentEffectors.Contains(effector))
			{
				throw new InvalidOperationException("Efecttor : " + effector.effectorType.ToString() + " de systema: " + interactionSystem.name + ". se esta ejecutando dos veces sin haberse detenido.");
			}
			if (m_currentSystem != null && m_currentSystem != interactionSystem)
			{
				throw new InvalidOperationException(GetType().Name + " con nombre: " + base.name + " no se puede ejecutar en dos sytemas diferentes.");
			}
			m_estado = Estado.empezando;
			m_currentEffectors.Add(effector);
			this.staringOnEffector?.Invoke(this, effector);
			if (m_currentSystem == null)
			{
				this.staring?.Invoke(this, interactionSystem);
				m_CustomEffectorOfType.Clear();
				m_CustomEffector.Clear();
				if (interactionSystem.ik == null)
				{
					throw new InvalidOperationException("interaction system no esta inicializado");
				}
				interactionSystem.ik.GetComponentsInChildren(m_CustomEffector);
				for (int i = 0; i < m_CustomEffector.Count; i++)
				{
					IIKCustomEffector iIKCustomEffector = m_CustomEffector[i];
					for (int j = 0; j < iIKCustomEffector.effectorsTypes.Count; j++)
					{
						CustomBipedEffector key = iIKCustomEffector.effectorsTypes[j];
						if (!m_CustomEffectorOfType.ContainsKey(key))
						{
							m_CustomEffectorOfType.Add(key, iIKCustomEffector);
						}
					}
				}
				m_currentSystem = interactionSystem;
				m_currentCharacter = interactionSystem.GetComponentInParent<IAnimatorCharacter>();
				this.stared?.Invoke(this, interactionSystem);
				OnStartInteractionOnSystem(interactionSystem);
			}
			if (!m_targetsValidChecked)
			{
				m_targetsValidChecked = true;
				InteractionSystemV3 obj = interactionSystem as InteractionSystemV3;
				bool flag = obj?.doCheckInteractionObjects ?? false;
				int num = obj?.IK_layer ?? (-1);
				if (flag && num == 0)
				{
					if (m_customTargets.FirstOrDefault((InteractionTargetTValle t) => t.effectorType == CustomBipedEffector.codoDerecho) == null)
					{
						Debug.LogError(base.targetsRoot.name + " no contiene target " + CustomBipedEffector.codoDerecho, base.targetsRoot);
					}
					if (m_customTargets.FirstOrDefault((InteractionTargetTValle t) => t.effectorType == CustomBipedEffector.codoIzquierdo) == null)
					{
						Debug.LogError(base.targetsRoot.name + " no contiene target " + CustomBipedEffector.codoIzquierdo, base.targetsRoot);
					}
					if (m_customTargets.FirstOrDefault((InteractionTargetTValle t) => t.effectorType == CustomBipedEffector.rodillaDerecho) == null)
					{
						Debug.LogError(base.targetsRoot.name + " no contiene target " + CustomBipedEffector.rodillaDerecho, base.targetsRoot);
					}
					if (m_customTargets.FirstOrDefault((InteractionTargetTValle t) => t.effectorType == CustomBipedEffector.rodillaIzquierdo) == null)
					{
						Debug.LogError(base.targetsRoot.name + " no contiene target " + CustomBipedEffector.rodillaIzquierdo, base.targetsRoot);
					}
				}
			}
			this.staredOnEffector?.Invoke(this, effector);
			OnStartInteractionOnEffector(effector);
		}

		public InteractionTargetTValle[] GetCustomTargets()
		{
			return m_customTargets;
		}

		protected virtual void OnStartInteractionOnSystem(InteractionSystem interactionSystem)
		{
		}

		protected virtual void OnStartInteractionOnEffector(InteractionEffector efecctor)
		{
		}

		public void SetDefaultSpeedIfNotInteracting()
		{
			if (m_currentSystem == null)
			{
				initialSpeedInMod = new ValorModificable(defaultSpeedMod);
				speedInMod = new ValorModificable(defaultSpeedMod);
				speedOutMod = new ValorModificable(defaultSpeedMod);
			}
		}

		public void OnPausedInteraction(InteractionSystem interactionSystem, InteractionEffector efecctor)
		{
			m_estado = Estado.pausado;
		}

		public void OnResumedInteraction(InteractionSystem interactionSystem, InteractionEffector efecctor)
		{
			m_estado = Estado.terminando;
		}

		public void OnStopInteraction(InteractionSystem interactionSystem, IKSolverFullBodyBiped solver, InteractionEffector efecctor)
		{
			if (interactionSystem == null)
			{
				throw new ArgumentNullException("interactionSystem", "interactionSystem null reference.");
			}
			if (efecctor == null)
			{
				throw new ArgumentNullException("efecctor", "efecctor null reference.");
			}
			m_currentEffectors.Remove(efecctor);
			if (m_currentSystem != null && m_currentSystem != interactionSystem)
			{
				throw new InvalidOperationException(GetType().Name + " con nombre: " + base.name + " no se puede detener en dos sytemas diferentes.");
			}
			if (m_currentEffectors.Count == 0)
			{
				m_currentSystem = null;
				m_currentCharacter = null;
			}
			this.stopingOnEffector?.Invoke(this, efecctor);
			if (m_currentSystem == null)
			{
				initialSpeedInMod = new ValorModificable(defaultSpeedMod);
				speedInMod = new ValorModificable(defaultSpeedMod);
				speedOutMod = new ValorModificable(defaultSpeedMod);
				this.stoping?.Invoke(this, interactionSystem);
				m_CustomEffectorOfType.Clear();
				m_CustomEffector.Clear();
				this.stoped?.Invoke(this, interactionSystem);
				OnStopInteractionOnSystem(interactionSystem);
			}
			this.stopedOnEffector?.Invoke(this, efecctor);
			OnStopInteractionOnEffector(solver, efecctor);
			m_estado = Estado.detenido;
		}

		protected virtual void OnStopInteractionOnSystem(InteractionSystem interactionSystem)
		{
		}

		protected virtual void OnStopInteractionOnEffector(IKSolverFullBodyBiped solver, InteractionEffector efecctor)
		{
		}

		public virtual void Applying(IKSolverFullBodyBiped solver, InteractionEffector interactionEffector, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight)
		{
			this.applying?.Invoke(solver, interactionEffector, effector, target, timer, weight);
		}

		public override void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight)
		{
			base.Apply(solver, effector, target, timer, weight);
			for (int i = 0; i < customCurves.Length; i++)
			{
				float num = ((target == null || customCurves[i].ignorarIntTargetWeight) ? 1f : 1f);
				Apply(solver, effector, customCurves[i].type, customCurves[i].GetValue(timer), weight * num);
			}
			for (int j = 0; j < multiplierToCustomCurve.Length; j++)
			{
				int weightCurveIndex = GetWeightCurveIndex(multiplierToCustomCurve[j].curve);
				if (weightCurveIndex != -1)
				{
					float num2 = ((target == null || multiplierToCustomCurve[j].ignorarIntTargetWeight) ? 1f : 1f);
					Apply(solver, effector, multiplierToCustomCurve[j].result, multiplierToCustomCurve[j].GetValue(weightCurves[weightCurveIndex], timer), (multiplierToCustomCurve[j].ignorarInteractionEffectorWeight ? 1f : weight) * num2);
				}
				else if (!Warning.logged)
				{
					Warning.Log("InteractionObject Multiplier curve " + multiplierToCustomCurve[j].curve.ToString() + "does not exist.", base.transform);
				}
			}
			for (int k = 0; k < lerpToCustomCurve.Length; k++)
			{
				int weightCurveIndex2 = GetWeightCurveIndex(lerpToCustomCurve[k].curve);
				if (weightCurveIndex2 != -1)
				{
					float num3 = ((target == null || lerpToCustomCurve[k].ignorarIntTargetWeight) ? 1f : 1f);
					Apply(solver, effector, lerpToCustomCurve[k].result, lerpToCustomCurve[k].GetValue(weightCurves[weightCurveIndex2], timer), (lerpToCustomCurve[k].ignorarInteractionEffectorWeight ? 1f : weight) * num3);
				}
				else if (!Warning.logged)
				{
					Warning.Log("InteractionObject Multiplier curve " + lerpToCustomCurve[k].curve.ToString() + "does not exist.", base.transform);
				}
			}
		}

		protected void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, CustomCurva.Type type, float value, float weight)
		{
			if (type == CustomCurva.Type.iterations)
			{
				solver.iterations = Mathf.FloorToInt(Mathf.Lerp(solver.iterations, value, weight));
				return;
			}
			throw new ArgumentOutOfRangeException(type.ToString());
		}

		protected sealed override void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, WeightCurve.Type type, float value, float weight)
		{
			switch (type)
			{
			case WeightCurve.Type.PositionOffsetX:
				if (positionOffsetSpace != null || m_currentCharacter == null || !m_currentCharacter.bones.Contiene(positionOffsetBoneSpace))
				{
					Transform transform2 = ((positionOffsetSpace != null) ? positionOffsetSpace : solver.GetRoot());
					solver.GetEffector(effector).position += transform2.rotation * (Vector3.right * value * weight * transform2.lossyScale.Escala());
				}
				else
				{
					DatosDeBoneBase datosDeBoneBase2 = m_currentCharacter.bones.Obtener(positionOffsetBoneSpace);
					solver.GetEffector(effector).position += datosDeBoneBase2.currentWorldRotation * (Vector3.right * value * weight * datosDeBoneBase2.transform.lossyScale.Escala());
				}
				break;
			case WeightCurve.Type.PositionOffsetY:
				if (positionOffsetSpace != null || m_currentCharacter == null || !m_currentCharacter.bones.Contiene(positionOffsetBoneSpace))
				{
					Transform transform3 = ((positionOffsetSpace != null) ? positionOffsetSpace : solver.GetRoot());
					solver.GetEffector(effector).position += transform3.rotation * (Vector3.up * value * weight * transform3.lossyScale.Escala());
				}
				else
				{
					DatosDeBoneBase datosDeBoneBase3 = m_currentCharacter.bones.Obtener(positionOffsetBoneSpace);
					solver.GetEffector(effector).position += datosDeBoneBase3.currentWorldRotation * (Vector3.up * value * weight * datosDeBoneBase3.transform.lossyScale.Escala());
				}
				break;
			case WeightCurve.Type.PositionOffsetZ:
				if (positionOffsetSpace != null || m_currentCharacter == null || !m_currentCharacter.bones.Contiene(positionOffsetBoneSpace))
				{
					Transform transform = ((positionOffsetSpace != null) ? positionOffsetSpace : solver.GetRoot());
					solver.GetEffector(effector).position += transform.rotation * (Vector3.forward * value * weight * transform.lossyScale.Escala());
				}
				else
				{
					DatosDeBoneBase datosDeBoneBase = m_currentCharacter.bones.Obtener(positionOffsetBoneSpace);
					solver.GetEffector(effector).position += datosDeBoneBase.currentWorldRotation * (Vector3.forward * value * weight * datosDeBoneBase.transform.lossyScale.Escala());
				}
				break;
			case WeightCurve.Type.PositionWeight:
			case WeightCurve.Type.RotationWeight:
			case WeightCurve.Type.Pull:
			case WeightCurve.Type.Reach:
			case WeightCurve.Type.RotateBoneWeight:
			case WeightCurve.Type.Push:
			case WeightCurve.Type.PushParent:
			case WeightCurve.Type.PoserWeight:
				base.Apply(solver, effector, type, value, weight);
				break;
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			}
		}

		public virtual void Applyed(IKSolverFullBodyBiped solver, InteractionEffector interactionEffector, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight, bool stopedOnUpdate)
		{
			for (int i = 0; i < multipliersV2.Count; i++)
			{
				MultiplierVersion2 multiplierVersion = multipliersV2[i];
				if (multiplierVersion.curve == multiplierVersion.result && !Warning.logged)
				{
					Warning.Log("InteractionObject Multiplier 'Curve' " + multiplierVersion.curve.ToString() + "and 'Result' are the same.", base.transform);
				}
				int weightCurveIndex = GetWeightCurveIndex(multiplierVersion.curve);
				if (weightCurveIndex != -1)
				{
					float num = ((target == null) ? 1f : target.GetValue(multiplierVersion.result));
					float defaultValue = 0f;
					if (interactionEffector is InteractionEffectorV2 interactionEffectorV)
					{
						defaultValue = interactionEffectorV.GetDefaultValueDeWeightCurveType(multiplierVersion.result);
					}
					float value = multiplierVersion.GetValue(weightCurves[weightCurveIndex], timer, defaultValue);
					Apply(solver, effector, multiplierVersion.result, value, (multiplierVersion.ignorarInteractionEffectorWeight ? 1f : weight) * num);
				}
				else if (!Warning.logged)
				{
					Warning.Log("InteractionObject Multiplier curve " + multiplierVersion.curve.ToString() + "does not exist.", base.transform);
				}
			}
			this.applyed?.Invoke(solver, interactionEffector, effector, target, timer, weight);
		}

		public override float GetValue(WeightCurve.Type weightCurveType, InteractionTarget target, float timer)
		{
			switch (weightCurveType)
			{
			default:
				Debug.LogWarning("No se puede saber el valor por defecto de: " + weightCurveType.ToString() + ". puede causar resultados no deseados.", this);
				break;
			case WeightCurve.Type.PositionOffsetX:
			case WeightCurve.Type.PositionOffsetY:
			case WeightCurve.Type.PositionOffsetZ:
			case WeightCurve.Type.RotateBoneWeight:
			case WeightCurve.Type.PoserWeight:
				break;
			}
			float value = base.GetValue(weightCurveType, target, timer);
			if (value > 0f)
			{
				return value;
			}
			for (int i = 0; i < multipliersV2.Count; i++)
			{
				if (multipliersV2[i].result == weightCurveType)
				{
					int weightCurveIndex = GetWeightCurveIndex(multipliersV2[i].curve);
					if (weightCurveIndex != -1)
					{
						float num = ((target == null) ? 1f : target.GetValue(multipliersV2[i].result));
						float defaultValue = 0f;
						return multipliersV2[i].GetValue(weightCurves[weightCurveIndex], timer, defaultValue) * num;
					}
				}
			}
			return 0f;
		}

		protected bool ContieneCustomTarget(CustomBipedEffector effector, out InteractionTargetTValle customTarget)
		{
			for (int i = 0; i < m_customTargets.Length; i++)
			{
				InteractionTargetTValle interactionTargetTValle = m_customTargets[i];
				if (interactionTargetTValle.effectorType == effector)
				{
					customTarget = interactionTargetTValle;
					return true;
				}
			}
			customTarget = null;
			return false;
		}

		public bool CurveUsed(CustomCurva.Type type)
		{
			CustomCurva[] array = customCurves;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].type == type)
				{
					return true;
				}
			}
			MultiplierToCustomCurve[] array2 = multiplierToCustomCurve;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i].result == type)
				{
					return true;
				}
			}
			return false;
		}

		public override bool CurveUsed(WeightCurve.Type type)
		{
			if (base.CurveUsed(type))
			{
				return true;
			}
			foreach (MultiplierVersion2 item in multipliersV2)
			{
				if (item.result == type)
				{
					return true;
				}
			}
			return false;
		}

		protected void ApplyCustomTargets(IKSolverFullBodyBiped solverFBIK, float timer, float weight, IList<CurvaForCustomEffector> curvas, bool stoped)
		{
			for (int i = 0; i < m_customTargets.Length; i++)
			{
				InteractionTargetTValle interactionTargetTValle = m_customTargets[i];
				if (!(interactionTargetTValle == null))
				{
					m_CustomEffectorOfType.TryGetValue(interactionTargetTValle.effectorType, out var value);
					ApplyCurvasCustomTargets(solverFBIK, value, interactionTargetTValle, timer, weight, curvas, stoped);
				}
			}
		}

		protected void ApplyDefaultTypeMultiV2(IKSolverFullBodyBiped solverFBIK, float timer, float weight, IList<MultiplicadorNormal> multis, bool stoped)
		{
			for (int i = 0; i < multis.Count; i++)
			{
				MultiplicadorNormal multiplicadorNormal = multis[i];
				if (!multiplicadorNormal.active)
				{
					continue;
				}
				int weightCurveIndex = GetWeightCurveIndex(multiplicadorNormal.curve);
				if (weightCurveIndex != -1)
				{
					float num = 1f;
					bool flag = false;
					for (int j = 0; j < m_customTargets.Length; j++)
					{
						InteractionTargetTValle interactionTargetTValle = m_customTargets[j];
						if (!(interactionTargetTValle == null) && multiplicadorNormal.CanApplyTo(interactionTargetTValle))
						{
							m_CustomEffectorOfType.TryGetValue(interactionTargetTValle.effectorType, out var value);
							ApplyCustom(solverFBIK, value, interactionTargetTValle, interactionTargetTValle.effectorType, multiplicadorNormal.result, multiplicadorNormal.GetValue(weightCurves[weightCurveIndex], timer, m_estado), weight * num, stoped);
							flag = true;
						}
					}
					if (flag || !SetCustomPoseAsTargetsIfPosible)
					{
						continue;
					}
					IReadOnlyList<int> enumValoresInt = typeof(CustomBipedEffector).GetEnumValoresInt();
					for (int k = 0; k < enumValoresInt.Count; k++)
					{
						CustomBipedEffector customBipedEffector = (CustomBipedEffector)enumValoresInt[k];
						if (multiplicadorNormal.CanApplyTo(customBipedEffector))
						{
							m_CustomEffectorOfType.TryGetValue(customBipedEffector, out var value2);
							ApplyCustomNoExist(solverFBIK, value2, customBipedEffector, multiplicadorNormal.result, multiplicadorNormal.GetValue(weightCurves[weightCurveIndex], timer, m_estado), weight * num, stoped);
						}
					}
				}
				else if (!Warning.logged)
				{
					Warning.Log("InteractionObject Multiplier curve " + multiplicadorNormal.curve.ToString() + "does not exist.", base.transform);
				}
			}
		}

		[Obsolete("remplazado por v2", true)]
		protected void ApplyDefaultTypeMulti(IKSolverFullBodyBiped solverFBIK, float timer, float weight, IList<MultiplicadorNormal> multi, bool stoped)
		{
			for (int i = 0; i < m_customTargets.Length; i++)
			{
				InteractionTargetTValle interactionTargetTValle = m_customTargets[i];
				if (!(interactionTargetTValle == null))
				{
					m_CustomEffectorOfType.TryGetValue(interactionTargetTValle.effectorType, out var value);
					ApplyDefaultTypeMulti(solverFBIK, value, interactionTargetTValle, timer, weight, multi, stoped);
				}
			}
		}

		[Obsolete("remplazado por v2", true)]
		private void ApplyDefaultTypeMulti(IKSolverFullBodyBiped solverFBIK, IIKCustomEffector solver, InteractionTargetTValle target, float timer, float weight, IList<MultiplicadorNormal> multis, bool stoped)
		{
			for (int i = 0; i < multis.Count; i++)
			{
				MultiplicadorNormal multiplicadorNormal = multis[i];
				int weightCurveIndex = GetWeightCurveIndex(multiplicadorNormal.curve);
				if (weightCurveIndex != -1)
				{
					float num = 1f;
					if (multiplicadorNormal.active && multiplicadorNormal.CanApplyTo(target))
					{
						ApplyCustom(solverFBIK, solver, target, target.effectorType, multiplicadorNormal.result, multiplicadorNormal.GetValue(weightCurves[weightCurveIndex], timer, m_estado), weight * num, stoped);
					}
				}
				else if (!Warning.logged)
				{
					Warning.Log("InteractionObject Multiplier curve " + multiplicadorNormal.curve.ToString() + "does not exist.", base.transform);
				}
			}
		}

		protected void ApplyCustomTypeMulti(IKSolverFullBodyBiped solverFBIK, float timer, float weight, IList<MultiplicadorCustom> multi, IList<CurvaForCustomEffector> curvas, bool stoped)
		{
			for (int i = 0; i < m_customTargets.Length; i++)
			{
				InteractionTargetTValle interactionTargetTValle = m_customTargets[i];
				if (!(interactionTargetTValle == null))
				{
					m_CustomEffectorOfType.TryGetValue(interactionTargetTValle.effectorType, out var value);
					ApplyCustomTypeMulti(solverFBIK, value, interactionTargetTValle, timer, weight, curvas, multi, stoped);
				}
			}
		}

		private void ApplyCustomTypeMulti(IKSolverFullBodyBiped solverFBIK, IIKCustomEffector solver, InteractionTargetTValle target, float timer, float weight, IList<CurvaForCustomEffector> curvas, IList<MultiplicadorCustom> multis, bool stoped)
		{
			for (int i = 0; i < multis.Count; i++)
			{
				MultiplicadorCustom multiplicadorCustom = multis[i];
				int weightCurveIndex = GetWeightCurveIndex(curvas, multiplicadorCustom.curve);
				if (weightCurveIndex != -1)
				{
					float num = 1f;
					if (multiplicadorCustom.active && multiplicadorCustom.CanApplyTo(target))
					{
						ApplyCustom(solverFBIK, solver, target, target.effectorType, multiplicadorCustom.result, multiplicadorCustom.GetValue(curvas[weightCurveIndex], timer), weight * num, stoped);
					}
				}
				else if (!Warning.logged)
				{
					Warning.Log("InteractionObject Multiplier curve " + multiplicadorCustom.curve.ToString() + "does not exist.", base.transform);
				}
			}
		}

		private void ApplyCurvasCustomTargets(IKSolverFullBodyBiped solverFBIK, IIKCustomEffector solver, InteractionTargetTValle target, float timer, float weight, IList<CurvaForCustomEffector> curvas, bool stoped)
		{
			for (int i = 0; i < curvas.Count; i++)
			{
				float num = 1f;
				CurvaForCustomEffector curvaForCustomEffector = curvas[i];
				if (curvaForCustomEffector.active && curvaForCustomEffector.CanApplyTo(target))
				{
					ApplyCustom(solverFBIK, solver, target, target.effectorType, curvaForCustomEffector.type, curvaForCustomEffector.GetValue(timer), weight * num, stoped);
				}
			}
		}

		private void ApplyCustom(IKSolverFullBodyBiped solver, IIKCustomEffector customSolver, InteractionTargetTValle target, CustomBipedEffector effector, CurvaForCustomEffector.Type type, float value, float weight, bool stoped)
		{
			ApplyCustomToSolver(solver, target, effector, type, value, weight, stoped);
			if (customSolver != null)
			{
				ApplyCustomEffector(customSolver, target, effector, type, value, weight, stoped);
			}
		}

		private void ApplyCustomNoExist(IKSolverFullBodyBiped solver, IIKCustomEffector customSolver, CustomBipedEffector effector, CurvaForCustomEffector.Type type, float value, float weight, bool stoped)
		{
			ApplyCustomNoExistToSolver(solver, effector, type, value, weight, stoped);
			if (customSolver != null)
			{
				ApplyCustomNoExistToEffector(customSolver, effector, type, value, weight, stoped);
			}
		}

		private void ApplyCustomNoExistToSolver(IKSolverFullBodyBiped solver, CustomBipedEffector effector, CurvaForCustomEffector.Type type, float value, float weight, bool stoped)
		{
			switch (type)
			{
			case CurvaForCustomEffector.Type.BendGoal:
				switch (effector)
				{
				case CustomBipedEffector.codoIzquierdo:
				{
					IKConstraintBend bendConstraint4 = solver.GetBendConstraint(FullBodyBipedChain.LeftArm);
					bendConstraint4.weight = Mathf.Lerp(bendConstraint4.weight, value, weight);
					bendConstraint4.usarCurrentPoseWeight = Mathf.Lerp(0f, value, weight);
					break;
				}
				case CustomBipedEffector.codoDerecho:
				{
					IKConstraintBend bendConstraint3 = solver.GetBendConstraint(FullBodyBipedChain.RightArm);
					bendConstraint3.weight = Mathf.Lerp(bendConstraint3.weight, value, weight);
					bendConstraint3.usarCurrentPoseWeight = Mathf.Lerp(0f, value, weight);
					break;
				}
				case CustomBipedEffector.rodillaIzquierdo:
				{
					IKConstraintBend bendConstraint2 = solver.GetBendConstraint(FullBodyBipedChain.LeftLeg);
					bendConstraint2.weight = Mathf.Lerp(bendConstraint2.weight, value, weight);
					bendConstraint2.usarCurrentPoseWeight = Mathf.Lerp(0f, value, weight);
					break;
				}
				case CustomBipedEffector.rodillaDerecho:
				{
					IKConstraintBend bendConstraint = solver.GetBendConstraint(FullBodyBipedChain.RightLeg);
					bendConstraint.weight = Mathf.Lerp(bendConstraint.weight, value, weight);
					bendConstraint.usarCurrentPoseWeight = Mathf.Lerp(0f, value, weight);
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(effector.ToString());
				case CustomBipedEffector.None:
				case CustomBipedEffector.head:
				case CustomBipedEffector.cuello1:
				case CustomBipedEffector.cuello2:
				case CustomBipedEffector.hombroIzquierdo:
				case CustomBipedEffector.hombroDerecho:
				case CustomBipedEffector.toeIzquierdo:
				case CustomBipedEffector.toeDerecho:
					break;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			case CurvaForCustomEffector.Type.RotationWeight:
				break;
			}
		}

		private void ApplyCustomToSolver(IKSolverFullBodyBiped solver, InteractionTargetTValle target, CustomBipedEffector effector, CurvaForCustomEffector.Type type, float value, float weight, bool stoped)
		{
			float usaroverridenBendGoalPositionWeight = ((!target.esBendGoalV2) ? 0f : ((!target.esBendGoalAlwaysForced) ? ((1f - value) * weight) : weight));
			if (stoped)
			{
				usaroverridenBendGoalPositionWeight = 0f;
			}
			switch (type)
			{
			case CurvaForCustomEffector.Type.BendGoal:
				switch (target.effectorType)
				{
				case CustomBipedEffector.codoIzquierdo:
				{
					IKConstraintBend bendConstraint2 = solver.GetBendConstraint(FullBodyBipedChain.LeftArm);
					bendConstraint2.weight = Mathf.Lerp(bendConstraint2.weight, value, weight);
					bendConstraint2.usaroverridenBendGoalPositionWeight = usaroverridenBendGoalPositionWeight;
					if (bendConstraint2.usaroverridenBendGoalPositionWeight > 0f)
					{
						bendConstraint2.overridenBendGoalPosition = target.bendGoalV2Position;
					}
					bendConstraint2.bendGoal = (stoped ? null : target?.transform);
					break;
				}
				case CustomBipedEffector.codoDerecho:
				{
					IKConstraintBend bendConstraint3 = solver.GetBendConstraint(FullBodyBipedChain.RightArm);
					bendConstraint3.weight = Mathf.Lerp(bendConstraint3.weight, value, weight);
					bendConstraint3.usaroverridenBendGoalPositionWeight = usaroverridenBendGoalPositionWeight;
					if (bendConstraint3.usaroverridenBendGoalPositionWeight > 0f)
					{
						bendConstraint3.overridenBendGoalPosition = target.bendGoalV2Position;
					}
					bendConstraint3.bendGoal = (stoped ? null : target?.transform);
					break;
				}
				case CustomBipedEffector.rodillaIzquierdo:
				{
					IKConstraintBend bendConstraint4 = solver.GetBendConstraint(FullBodyBipedChain.LeftLeg);
					bendConstraint4.weight = Mathf.Lerp(bendConstraint4.weight, value, weight);
					bendConstraint4.usaroverridenBendGoalPositionWeight = usaroverridenBendGoalPositionWeight;
					if (bendConstraint4.usaroverridenBendGoalPositionWeight > 0f)
					{
						bendConstraint4.overridenBendGoalPosition = target.bendGoalV2Position;
					}
					bendConstraint4.bendGoal = (stoped ? null : target?.transform);
					break;
				}
				case CustomBipedEffector.rodillaDerecho:
				{
					IKConstraintBend bendConstraint = solver.GetBendConstraint(FullBodyBipedChain.RightLeg);
					bendConstraint.weight = Mathf.Lerp(bendConstraint.weight, value, weight);
					bendConstraint.usaroverridenBendGoalPositionWeight = usaroverridenBendGoalPositionWeight;
					if (bendConstraint.usaroverridenBendGoalPositionWeight > 0f)
					{
						bendConstraint.overridenBendGoalPosition = target.bendGoalV2Position;
					}
					bendConstraint.bendGoal = (stoped ? null : target?.transform);
					break;
				}
				default:
					throw new ArgumentOutOfRangeException(target.effectorType.ToString());
				case CustomBipedEffector.None:
				case CustomBipedEffector.head:
				case CustomBipedEffector.cuello1:
				case CustomBipedEffector.cuello2:
				case CustomBipedEffector.hombroIzquierdo:
				case CustomBipedEffector.hombroDerecho:
				case CustomBipedEffector.toeIzquierdo:
				case CustomBipedEffector.toeDerecho:
					break;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			case CurvaForCustomEffector.Type.RotationWeight:
				break;
			}
		}

		private void ApplyCustomNoExistToEffector(IIKCustomEffector solver, CustomBipedEffector effector, CurvaForCustomEffector.Type type, float value, float weight, bool stoped)
		{
			switch (type)
			{
			case CurvaForCustomEffector.Type.RotationWeight:
			{
				solver.SetRotationWeightOf(effector, Mathf.Lerp(solver.GetRotationWeightOf(effector), value, weight));
				Transform transform = null;
				switch (effector)
				{
				case CustomBipedEffector.head:
					transform = m_currentCharacter.bones.Obtener(HumanBodyBones.Head)?.transform;
					break;
				case CustomBipedEffector.cuello1:
					transform = m_currentCharacter.bones.Obtener(HumanBodyBones.Neck)?.transform;
					break;
				case CustomBipedEffector.hombroIzquierdo:
					transform = m_currentCharacter.bones.Obtener(HumanBodyBones.LeftShoulder)?.transform;
					break;
				case CustomBipedEffector.hombroDerecho:
					transform = m_currentCharacter.bones.Obtener(HumanBodyBones.RightShoulder)?.transform;
					break;
				case CustomBipedEffector.cuello2:
				case CustomBipedEffector.toeIzquierdo:
				case CustomBipedEffector.toeDerecho:
					Debug.LogError("TODO: aun no es compatible con " + effector);
					break;
				default:
					throw new ArgumentOutOfRangeException(effector.ToString());
				case CustomBipedEffector.None:
				case CustomBipedEffector.codoIzquierdo:
				case CustomBipedEffector.codoDerecho:
				case CustomBipedEffector.rodillaIzquierdo:
				case CustomBipedEffector.rodillaDerecho:
					break;
				}
				if (transform != null)
				{
					solver.SetRotationTargetOf(effector, transform.rotation);
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			case CurvaForCustomEffector.Type.BendGoal:
				break;
			}
		}

		private void ApplyCustomEffector(IIKCustomEffector solver, InteractionTargetTValle target, CustomBipedEffector effector, CurvaForCustomEffector.Type type, float value, float weight, bool stoped)
		{
			switch (type)
			{
			case CurvaForCustomEffector.Type.RotationWeight:
				solver.SetRotationWeightOf(effector, Mathf.Lerp(solver.GetRotationWeightOf(effector), value, weight));
				if (target != null)
				{
					solver.SetRotationTargetOf(effector, target.transform.rotation);
				}
				break;
			default:
				throw new ArgumentOutOfRangeException(type.ToString());
			case CurvaForCustomEffector.Type.BendGoal:
				break;
			}
		}

		private int GetWeightCurveIndex(IList<CurvaForCustomEffector> curvas, CurvaForCustomEffector.Type curvaType)
		{
			for (int i = 0; i < curvas.Count; i++)
			{
				if (curvas[i].type == curvaType)
				{
					return i;
				}
			}
			return -1;
		}
	}
}
