using System;
using System.Collections;
using System.Linq;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet.Behaviours
{
	public sealed class TValleSemiPuppetBehaviour : BehaviourBase
	{
		[Serializable]
		public class MuscleState
		{
			public int fixedFrameID = -1;

			public float lastTimeHit;

			public float mappingBlendSpeedResult;

			public float regainUnMappingCoolDownResult;
		}

		[Serializable]
		public struct MuscleProps
		{
			[Tooltip("How much will collisions with muscles of this group unpin parent muscles?")]
			[Range(0f, 1f)]
			public float mapParents;

			[Tooltip("How much will collisions with muscles of this group unpin child muscles?")]
			[Range(0f, 1f)]
			public float mapChildren;

			[Tooltip("How much will collisions with muscles of this group unpin muscles of the same group?")]
			[Range(0f, 1f)]
			public float mapGroup;

			[Tooltip("If 1, muscles of this group will always be mapped to the ragdoll.")]
			[Range(0f, 1f)]
			public float minMappingWeight;

			[Tooltip("If 0, muscles of this group will not be mapped to the ragdoll pose even if they are unpinned.")]
			[Range(0f, 1f)]
			public float maxMappingWeight;

			[Tooltip("How fast will muscles of this group regain their pin weight (multiplier)?")]
			public float regainUnMappingSpeed;

			[Tooltip("Smaller value means more unpinning from collisions (multiplier).")]
			public float collisionResistance;
		}

		[Serializable]
		public class MuscleStateGroup
		{
			public Muscle.GroupCompleto[] groups;

			public Muscle.MuscleSide side;

			public MuscleState state;
		}

		[Serializable]
		public struct MusclePropsGroup
		{
			[HideInInspector]
			public string name;

			[Tooltip("Muscle groups to which those properties apply.")]
			public Muscle.GroupCompleto[] groups;

			public Muscle.MuscleSide side;

			[Tooltip("The muscle properties for those muscle groups.")]
			public MuscleProps props;
		}

		[Serializable]
		public struct CollisionResistanceMultiplier
		{
			public LayerMask layers;

			[Tooltip("Multiplier for the 'Collision Resistance' for these layers.")]
			public float multiplier;

			[Tooltip("Overrides 'Collision Threshold' for these layers.")]
			public float collisionThreshold;
		}

		[Serializable]
		public class MappingLossAndGainConfig
		{
			[Header("Gain Mapping (go to physics)")]
			public float maxDamageSpeed = 3f;

			[Header("Loose Mapping (go back to kinematics)")]
			public float mappingBlendSpeed = 0.1f;

			public float regainUnMappingCoolDown = 3f;
		}

		public MappingLossAndGainConfig whenHit = new MappingLossAndGainConfig();

		[Space]
		public MappingLossAndGainConfig whenCollided = new MappingLossAndGainConfig();

		[NonSerialized]
		[Obsolete("", true)]
		public float mappingBlendSpeed = 0.1f;

		[NonSerialized]
		[Obsolete("", true)]
		public float maxDamageSpeed = 3f;

		[NonSerialized]
		[Obsolete("", true)]
		public float regainUnMappingCoolDown = 3f;

		[Space]
		[Tooltip("An optimisation. Will only process up to this number of collisions per physics step.")]
		[Range(1f, 30f)]
		public int maxCollisions = 30;

		[ReadOnlyUI]
		[SerializeField]
		private int collisions;

		[Tooltip("Will unpin the muscles that collide with those layers.")]
		public LayerMask collisionLayers;

		[Tooltip("The collision impulse sqrMagnitude threshold under which collisions will be ignored.")]
		public float collisionThreshold;

		public Weight collisionResistance = new Weight(3f, "Smaller value means more unpinning from collisions so the characters get knocked out more easily. If using a curve, the value will be evaluated by each muscle's target velocity magnitude. This can be used to make collision resistance higher while the character moves or animates faster.");

		[Tooltip("Multiplies collision resistance for the specified layers.")]
		public CollisionResistanceMultiplier[] collisionResistanceMultipliers;

		[LargeHeader("Muscle States")]
		[Tooltip("Automatico")]
		public MuscleState defaultState;

		[Tooltip("Automatico")]
		public MuscleStateGroup[] groupStates;

		[LargeHeader("Muscle Group Properties")]
		[Tooltip("The default muscle properties. If there are no 'Group Overrides', this will be used for all muscles.")]
		public MuscleProps defaults;

		[Tooltip("Overriding default muscle properties for some muscle groups (for example making the feet stiffer or the hands looser).")]
		public MusclePropsGroup[] groupOverrides;

		[SerializeField]
		private float[] m_currentMapping;

		private GlobalUpdater.Corrutina m_BlendMappingCorrutina;

		protected override void OnInitiate()
		{
			whenHit = new MappingLossAndGainConfig
			{
				maxDamageSpeed = 3f,
				mappingBlendSpeed = 0.33333f,
				regainUnMappingCoolDown = 1.5f
			};
			whenCollided = new MappingLossAndGainConfig
			{
				maxDamageSpeed = 1f,
				mappingBlendSpeed = 1f,
				regainUnMappingCoolDown = 0.05f
			};
			base.OnInitiate();
			ConfiguracionGlobal.Layers layersStatic = ConfiguracionGlobal.layersStatic;
			collisionLayers = layersStatic.MaskForLayer(layersStatic.ragdoll);
			collisionLayers = (int)collisionLayers & ~(1 << layersStatic.ground);
			collisionLayers = (int)collisionLayers & ~(1 << layersStatic.wall);
			collisionLayers = (int)collisionLayers & ~(1 << layersStatic.glassWall);
			collisionLayers = (int)collisionLayers & ~(1 << layersStatic.superficieObstaculo);
			groupStates = groupOverrides.Select((MusclePropsGroup mpg) => new MuscleStateGroup
			{
				groups = mpg.groups,
				side = mpg.side,
				state = new MuscleState()
			}).ToArray();
		}

		protected override void OnDeactivate()
		{
			base.OnDeactivate();
			if (m_BlendMappingCorrutina != null && !m_BlendMappingCorrutina.finalizada)
			{
				m_BlendMappingCorrutina?.Stop();
			}
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				MuscleState state = GetState(muscle.grupo);
				ResetState(state);
			}
			if (GlobalUpdater.IsInScene && GlobalUpdater.instancia != null && puppetMaster != null)
			{
				m_BlendMappingCorrutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, puppetMaster, BlendMappingRutine(1f, 0.5f), BlendMappingRutineEnded);
			}
		}

		private void BlendMappingRutineEnded(MonoBehaviour owner, ManualCorrutina ended, Exception error)
		{
			if (error != null && puppetMaster != null)
			{
				float mappingWeightMlp = ((!base.isActiveAndEnabled) ? 1 : 0);
				Muscle[] muscles = puppetMaster.muscles;
				for (int i = 0; i < muscles.Length; i++)
				{
					muscles[i].state.mappingWeightMlp = mappingWeightMlp;
				}
			}
		}

		private IEnumerator BlendMappingRutine(float target, float speed)
		{
			bool finalizado = false;
			while (puppetMaster != null && !finalizado)
			{
				finalizado = true;
				Muscle[] muscles = puppetMaster.muscles;
				foreach (Muscle muscle in muscles)
				{
					muscle.state.mappingWeightMlp = Mathf.MoveTowards(muscle.state.mappingWeightMlp, target, Time.deltaTime * speed);
					finalizado &= muscle.state.mappingWeightMlp == target;
				}
				yield return null;
			}
		}

		protected override void OnActivate()
		{
			base.OnActivate();
			if (m_BlendMappingCorrutina != null && !m_BlendMappingCorrutina.finalizada)
			{
				m_BlendMappingCorrutina?.Stop();
			}
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				MuscleState state = GetState(muscle.grupo);
				ResetState(state);
			}
			m_BlendMappingCorrutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.update1, puppetMaster, BlendMappingRutine(0f, 1f), BlendMappingRutineEnded);
		}

		private void ResetState(MuscleState state)
		{
			state.fixedFrameID = -1;
			state.regainUnMappingCoolDownResult = 0f;
			state.lastTimeHit = 0f;
			state.mappingBlendSpeedResult = (whenHit.mappingBlendSpeed + whenCollided.mappingBlendSpeed) / 2f;
		}

		protected override void OnReadBehaviour()
		{
			_ = base.enabled;
		}

		protected override void OnLateUpdate()
		{
			if (puppetMaster.isAlive)
			{
				for (int i = 0; i < puppetMaster.muscles.Length; i++)
				{
					Muscle muscle = puppetMaster.muscles[i];
					MuscleProps props = GetProps(muscle.grupo);
					muscle.state.mappingWeightMlp = Mathf.Clamp(muscle.state.mappingWeightMlp, props.minMappingWeight, props.maxMappingWeight);
				}
			}
		}

		protected override void OnFixedUpdate()
		{
			collisions = 0;
			if (!puppetMaster.isActive)
			{
				return;
			}
			if (!puppetMaster.isAlive)
			{
				base.enabled = false;
				return;
			}
			for (int i = 0; i < puppetMaster.muscles.Length; i++)
			{
				Muscle muscle = puppetMaster.muscles[i];
				MuscleState state = GetState(muscle.grupo);
				if (!(Time.time - state.lastTimeHit < state.regainUnMappingCoolDownResult))
				{
					MuscleProps props = GetProps(muscle.grupo);
					float t = Mathf.Clamp01(muscle.state.mappingWeightMlp);
					t = Mathf.Lerp(0.1f, 1f, t);
					muscle.state.mappingWeightMlp = Mathf.MoveTowards(muscle.state.mappingWeightMlp, 0f, Time.deltaTime * state.mappingBlendSpeedResult * props.regainUnMappingSpeed * t);
				}
			}
		}

		protected override void OnMuscleHitBehaviour(MuscleHit hit)
		{
			if (!base.enabled || !puppetMaster.isActive || puppetMaster.isBlending)
			{
				return;
			}
			float layerThreshold = collisionThreshold;
			float impulse = GetImpulse(new Vector3(0f, 0f, hit.unPin), hit.muscleIndex, ref layerThreshold);
			float num = 1f;
			float num2 = layerThreshold * num;
			if (!(impulse <= num2))
			{
				MapFromCollisionOrHit(hit.muscleIndex, impulse, whenHit);
				if (hit.force.sqrMagnitude > 0f)
				{
					puppetMaster.muscles[hit.muscleIndex].rigidbody.AddForceAtPosition(hit.force, hit.position);
				}
			}
		}

		protected override void OnMuscleCollisionBehaviour(MuscleCollision m)
		{
			if (base.enabled && collisions <= maxCollisions && LayerMaskExtensions.Contains(collisionLayers, m.collision.gameObject.layer) && puppetMaster.isActive && !puppetMaster.isBlending)
			{
				float layerThreshold = collisionThreshold;
				float impulse = GetImpulse(m, ref layerThreshold);
				float num = 1f;
				float num2 = layerThreshold * num;
				if (!(impulse <= num2))
				{
					collisions++;
					MapFromCollisionOrHit(m.muscleIndex, impulse, whenCollided);
				}
			}
		}

		private void MapFromCollisionOrHit(int muscleIndex, float mapping, MappingLossAndGainConfig config)
		{
			if (muscleIndex < puppetMaster.muscles.Length)
			{
				MuscleProps props = GetProps(puppetMaster.muscles[muscleIndex].grupo);
				for (int i = 0; i < puppetMaster.muscles.Length; i++)
				{
					MapMuscle(i, mapping * GetFalloff(i, muscleIndex, props.mapParents, props.mapChildren, props.mapGroup), config.maxDamageSpeed);
				}
				MuscleState state = GetState(puppetMaster.muscles[muscleIndex].grupo);
				state.lastTimeHit = Time.time;
				int frameCount = FixedFrameCounter.frameCount;
				if (state.fixedFrameID == frameCount)
				{
					state.mappingBlendSpeedResult = (state.mappingBlendSpeedResult + config.mappingBlendSpeed) / 2f;
					state.regainUnMappingCoolDownResult = (state.regainUnMappingCoolDownResult + config.regainUnMappingCoolDown) / 2f;
				}
				else
				{
					state.mappingBlendSpeedResult = config.mappingBlendSpeed;
					state.regainUnMappingCoolDownResult = config.regainUnMappingCoolDown;
				}
				state.fixedFrameID = frameCount;
			}
		}

		private void MapMuscle(int muscleIndex, float mapping, float maxDamageSpeed)
		{
			if (!(mapping <= 0f) && !(puppetMaster.muscles[muscleIndex].state.immunity >= 1f))
			{
				MuscleProps props = GetProps(puppetMaster.muscles[muscleIndex].grupo);
				float num = 1f;
				float num2 = ((collisionResistance.mode == Weight.Mode.Float) ? collisionResistance.floatValue : collisionResistance.GetValue(puppetMaster.muscles[muscleIndex].targetVelocity.magnitude));
				float num3 = mapping / (props.collisionResistance * num2 * num);
				num3 *= 1f - puppetMaster.muscles[muscleIndex].state.immunity;
				float mappingWeightMlp = puppetMaster.muscles[muscleIndex].state.mappingWeightMlp;
				float t = 1f - Mathf.Clamp01(mappingWeightMlp);
				t = Mathf.Lerp(0.1f, 1f, t);
				float num4 = maxDamageSpeed * Time.fixedDeltaTime * t;
				num3 = Mathf.Clamp(num3, 0f - num4, num4);
				puppetMaster.muscles[muscleIndex].state.mappingWeightMlp += num3;
			}
		}

		private MuscleProps GetProps(Muscle.GroupCompleto group)
		{
			for (int i = 0; i < groupOverrides.Length; i++)
			{
				MusclePropsGroup musclePropsGroup = groupOverrides[i];
				for (int j = 0; j < musclePropsGroup.groups.Length; j++)
				{
					if (musclePropsGroup.groups[j] == group)
					{
						return musclePropsGroup.props;
					}
				}
			}
			return defaults;
		}

		private MuscleState GetState(Muscle.GroupCompleto group)
		{
			for (int i = 0; i < groupStates.Length; i++)
			{
				MuscleStateGroup muscleStateGroup = groupStates[i];
				for (int j = 0; j < muscleStateGroup.groups.Length; j++)
				{
					if (muscleStateGroup.groups[j] == group)
					{
						return muscleStateGroup.state;
					}
				}
			}
			return defaultState;
		}

		private float GetImpulse(MuscleCollision m, ref float layerThreshold)
		{
			float num = GetImpulse(m.collision.impulse, m.muscleIndex);
			CollisionResistanceMultiplier[] array = collisionResistanceMultipliers;
			for (int i = 0; i < array.Length; i++)
			{
				CollisionResistanceMultiplier collisionResistanceMultiplier = array[i];
				if (LayerMaskExtensions.Contains(collisionResistanceMultiplier.layers, m.collision.collider.gameObject.layer))
				{
					num = ((!(collisionResistanceMultiplier.multiplier <= 0f)) ? (num / collisionResistanceMultiplier.multiplier) : float.PositiveInfinity);
					layerThreshold = collisionResistanceMultiplier.collisionThreshold;
					break;
				}
			}
			return num;
		}

		private float GetImpulse(Vector3 impulse, int muscleIndex, ref float layerThreshold)
		{
			float num = GetImpulse(impulse, muscleIndex);
			CollisionResistanceMultiplier[] array = collisionResistanceMultipliers;
			int num2 = 0;
			if (num2 < array.Length)
			{
				CollisionResistanceMultiplier collisionResistanceMultiplier = array[num2];
				num = ((!(collisionResistanceMultiplier.multiplier <= 0f)) ? (num / collisionResistanceMultiplier.multiplier) : float.PositiveInfinity);
				layerThreshold = collisionResistanceMultiplier.collisionThreshold;
			}
			return num;
		}

		private float GetImpulse(Vector3 impulse, int muscleIndex)
		{
			return impulse.sqrMagnitude / puppetMaster.muscles[muscleIndex].rigidbody.mass * 0.3f;
		}

		private float GetFalloff(int i, int muscleIndex, float falloffParents, float falloffChildren, float falloffGroup)
		{
			float num = GetFalloff(i, muscleIndex, falloffParents, falloffChildren);
			Muscle muscle = puppetMaster.muscles[i];
			Muscle muscle2 = puppetMaster.muscles[muscleIndex];
			if (falloffGroup > 0f && i != muscleIndex && InGroup(muscle, muscle2))
			{
				num = Mathf.Max(num, falloffGroup);
			}
			return num;
		}

		private float GetFalloff(int i, int muscleIndex, float falloffParents, float falloffChildren)
		{
			if (i == muscleIndex)
			{
				return 1f;
			}
			bool num = puppetMaster.muscles[muscleIndex].childFlags[i];
			return Mathf.Pow(p: puppetMaster.muscles[muscleIndex].kinshipDegrees[i], f: num ? falloffChildren : falloffParents);
		}

		private bool InGroup(Muscle muscle1, Muscle muscle2)
		{
			MusclePropsGroup[] array = groupOverrides;
			for (int i = 0; i < array.Length; i++)
			{
				MusclePropsGroup musclePropsGroup = array[i];
				if (muscle1.side == musclePropsGroup.side && muscle2.side == musclePropsGroup.side && musclePropsGroup.groups.Contains(muscle1.grupo) && musclePropsGroup.groups.Contains(muscle2.grupo))
				{
					return true;
				}
			}
			return false;
		}

		public override void OnReactivate()
		{
		}
	}
}
