using System;
using RootMotion.FinalIK;
using UnityEngine;

namespace RootMotion.Dynamics
{
	[AddComponentMenu("Scripts/RootMotion.Dynamics/PuppetMaster/Behaviours/BehaviourBipedStagger")]
	public class BehaviourBipedStagger : BehaviourBase
	{
		[Serializable]
		public class Footstep
		{
			public Muscle pelvisMuscle;

			public IKEffector effector { get; private set; }

			public Transform thigh { get; private set; }

			public bool isStepping => stepProgress < 1f;

			public bool isLeft { get; private set; }

			public float stepProgress { get; private set; }

			public Footstep(IKEffector effector, Transform thigh, Muscle pelvisMuscle, bool isLeft)
			{
				this.effector = effector;
				this.thigh = thigh;
				this.pelvisMuscle = pelvisMuscle;
				this.isLeft = isLeft;
				Reset();
			}

			public void Reset()
			{
				stepProgress = 1f;
			}

			public void StartStep()
			{
				stepProgress = 0f;
			}

			public void Update(float deltaTime, float speed, Quaternion rotationOffset, float magnitude, AnimationCurve weightByProgress, float weight)
			{
				if (isStepping)
				{
					float num = weightByProgress.Evaluate(stepProgress) * weight;
					stepProgress = Mathf.MoveTowards(stepProgress, 1f, deltaTime * speed);
					Vector3 vector = effector.bone.position + Vector3.up * magnitude;
					vector = thigh.position + rotationOffset * (vector - thigh.position);
					effector.positionOffset += (vector - effector.bone.position) * num;
				}
			}
		}

		[LargeHeader("Balancers")]
		[Tooltip("The layers to stagger on.")]
		public LayerMask groundLayers;

		[Tooltip("Settings for the balancer. Balancers are using ankle muscles to try to keep the puppet balanced with no external forces.")]
		public SubBehaviourBalancer.Settings balancerSettings;

		[LargeHeader("Main Properties")]
		[Tooltip("Maximum duration for the staggering.")]
		public float maxDuration = 3f;

		[Tooltip("Time from losing balance to the 'On Finished' event.")]
		public float finishTime = 1f;

		[Tooltip("Muscle weight will be set to this value when balance is lost.")]
		public float unbalancedMuscleWeightMlp = 0.5f;

		[LargeHeader("Legs")]
		[Tooltip("Min angle of the COM (Center Of Mass) vector to start stepping.")]
		public float minAngle = 15f;

		[Tooltip("Max angle of the COM (Center Of Mass) vector, after which the puppet is considered to have hopelessly lost balance.")]
		public float maxAngle = 75f;

		[Tooltip("The height of footsteps.")]
		public float stepHeight = 0.1f;

		[Tooltip("Increase this value to make the puppet take larger steps when moving faster.")]
		public float stepRotationVFactor;

		[Tooltip("The general speed multiplier for staggering.")]
		public float speedMlp = 1f;

		[Tooltip("The speed of staggering evaluated by the angle of the COM vector. Lift the end of the curve to make staggering faster when the puppet is about to fall over.")]
		public AnimationCurve speedByAngle;

		[Tooltip("Weight curve for the footstep evaluated by normalized (0 - 1) progress of the step. Lift the start point of the curve to make footsteps have more punch at the start.")]
		public AnimationCurve weightByProgress;

		[Tooltip("Lift the last keyframe curve to increase step height when the puppet is staggering in forward direction. Lift the first keyframe to do the same in backward direction.")]
		public AnimationCurve stepHeightmlpByProneDot;

		[Tooltip("Lift the last keyframe to make the puppet lose balance more before starting to stagger in forward direction. Lift the first keyframe to do the same in backward direction.")]
		public AnimationCurve minAngleMlpByProneDot;

		[LargeHeader("Arms")]
		public Weight windmillWeight = new Weight(1f, "The general weight of arm windmill. If using a curve, the value is evaluated by the angle of the COM vector.");

		public Weight muscleWeight = new Weight(1f, "Muscle weight of the arms. If using a curve, the value is evaluated by the angle of the COM vector.");

		public Weight windmillSpeed = new Weight(12f, "The speed of the windmill. If using a curve, the value is evaluated by the angle of the COM vector.");

		public Weight windmillSpread = new Weight(0.8f, "The spread of the arm windmill. If using a curve, the value is evaluated by the angle of the COM vector.");

		public Weight windmillRadius = new Weight(0.5f, "The radius of the arm windmill. If using a curve, the value is evaluated by the angle of the COM vector.");

		[Tooltip("Overrides 'Maintain Relative Pos' value for the arms in the FullBodyBipedIK component.")]
		[Range(0f, 1f)]
		public float maintainArmRelativePos = 0.5f;

		[Tooltip("0 keeps the left and right arm in sync, 0.5 has the left arm pointing up while the right is pointing down.")]
		[Range(0f, 1f)]
		public float windmillSyncOffset = 0.3f;

		[Tooltip("Offset of the hand targets in character space.")]
		public Vector3 windmillOffset;

		[LargeHeader("Spine")]
		[Tooltip("Muscle weight multiplier for all spine bones.")]
		public float spineMuscleWeightMlp = 0.1f;

		[LargeHeader("Events")]
		[Tooltip("Called when the behaviour is activated.")]
		public PuppetEvent onActivate;

		[Tooltip("Called when the puppet has lost balance and stopped staggering.")]
		public PuppetEvent onLoseBalance;

		[Tooltip("Called when the behaviour is finished (after 'Finish Time' has passed from the 'On Lose Balance' event.")]
		public PuppetEvent onFinished;

		private FullBodyBipedIK ik;

		private Rigidbody[] rigidbodies = new Rigidbody[0];

		private SubBehaviourBalancer[] balancers = new SubBehaviourBalancer[0];

		private float weight = 1f;

		private Vector3 dirLeftSmooth;

		private Vector3 dirRightSmooth;

		private float lastTime;

		private Muscle pelvisMuscle;

		private float progress;

		private Vector3 pelvisForward;

		private Footstep[] footsteps = new Footstep[0];

		private int lastStepLegIndex = -1;

		private Vector3 dirSmooth;

		private bool isFinished;

		private bool balanceLost;

		private float finishTimer;

		private float windmillAngle;

		private Vector3 com;

		private Vector3 comV;

		private Vector3 dir;

		private Vector3 dirVel;

		private Vector3 dirHorVel;

		private float deltaTime;

		private float angle;

		private float angleVel;

		private float proneDot;

		private float mlp;

		private float timer;

		public bool forceFinish { get; private set; }

		public void Finish()
		{
			if (base.enabled)
			{
				forceFinish = true;
			}
		}

		protected override void OnInitiate()
		{
			ik = puppetMaster.targetRoot.GetComponentInChildren<FullBodyBipedIK>();
			if (ik == null)
			{
				Debug.LogError("No FullBodyBipedIK component found on the target hierarchy, can not initiate BehaviourBipedStagger.", base.transform);
				base.enabled = false;
				return;
			}
			if (ik.solver.iterations > 0)
			{
				Debug.LogWarning("BehaviourBipedStagger works best and fastest with FullBodyBipedIK solver iterations set to 0.", base.transform);
			}
			IKSolverFullBodyBiped solver = ik.solver;
			solver.OnPreUpdate = (IKSolver.UpdateDelegate)Delegate.Combine(solver.OnPreUpdate, new IKSolver.UpdateDelegate(Solve));
			Transform[] array = new Transform[0];
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (muscle.props.group == Muscle.Group.Foot)
				{
					Array.Resize(ref array, array.Length + 1);
					array[^1] = muscle.transform;
				}
			}
			if (array.Length == 0)
			{
				Debug.LogError("No 'Foot' muscles found, please assign a Group for each muscle in PuppetMaster.", base.transform);
				base.enabled = false;
				return;
			}
			rigidbodies = new Rigidbody[puppetMaster.muscles.Length];
			for (int j = 0; j < rigidbodies.Length; j++)
			{
				rigidbodies[j] = puppetMaster.muscles[j].rigidbody;
			}
			muscles = puppetMaster.muscles;
			foreach (Muscle muscle2 in muscles)
			{
				if (muscle2.props.group == Muscle.Group.Foot)
				{
					Array.Resize(ref balancers, balancers.Length + 1);
					balancers[balancers.Length - 1] = new SubBehaviourBalancer();
					balancers[balancers.Length - 1].Initiate(this, balancerSettings, muscle2.joint.connectedBody, rigidbodies, muscle2.joint, array, muscle2.joint.GetComponent<PressureSensor>());
					muscle2.transform.gameObject.AddComponent<PressureSensor>().layers = groundLayers;
				}
			}
			pelvisMuscle = puppetMaster.muscles[0];
			pelvisForward = Quaternion.Inverse(pelvisMuscle.target.rotation) * base.transform.forward;
			footsteps = new Footstep[2]
			{
				new Footstep(ik.solver.leftFootEffector, ik.references.leftThigh, pelvisMuscle, isLeft: true),
				new Footstep(ik.solver.rightFootEffector, ik.references.rightThigh, pelvisMuscle, isLeft: false)
			};
			ik.solver.leftLegMapping.maintainRotationWeight = 0f;
			ik.solver.rightLegMapping.maintainRotationWeight = 0f;
		}

		private void Solve()
		{
			if (base.enabled)
			{
				deltaTime = Time.time - lastTime;
				lastTime = Time.time;
				com = Vector3.zero;
				SubBehaviourBalancer[] array = balancers;
				foreach (SubBehaviourBalancer subBehaviourBalancer in array)
				{
					com += subBehaviourBalancer.com;
				}
				com /= (float)balancers.Length;
				comV = Vector3.zero;
				array = balancers;
				foreach (SubBehaviourBalancer subBehaviourBalancer2 in array)
				{
					comV += subBehaviourBalancer2.comV;
				}
				comV /= (float)balancers.Length;
				dir = Vector3.zero;
				array = balancers;
				foreach (SubBehaviourBalancer subBehaviourBalancer3 in array)
				{
					dir += subBehaviourBalancer3.dir;
				}
				dir /= (float)balancers.Length;
				dirVel = Vector3.zero;
				array = balancers;
				foreach (SubBehaviourBalancer subBehaviourBalancer4 in array)
				{
					dirVel += subBehaviourBalancer4.dirVel;
				}
				dirVel /= (float)balancers.Length;
				dirHorVel = new Vector3(dirVel.x, 0f, dirVel.z);
				angle = Vector3.Angle(dir, Vector3.up);
				angleVel = Vector3.Angle(dirVel, Vector3.up);
				proneDot = Vector3.Dot(pelvisMuscle.transform.rotation * pelvisForward, dirHorVel);
				mlp = stepHeightmlpByProneDot.Evaluate(proneDot);
				SolveLegs();
				SolveArms();
			}
		}

		private void SolveLegs()
		{
			if (!isFinished)
			{
				int nextStepLegIndex = GetNextStepLegIndex();
				if (nextStepLegIndex != -1)
				{
					footsteps[nextStepLegIndex].StartStep();
					lastStepLegIndex = nextStepLegIndex;
				}
			}
			if (isFinished || balanceLost)
			{
				weight = Mathf.MoveTowards(weight, 0f, Time.deltaTime * 5f);
			}
			Quaternion worldSpaceRotation = Quaternion.FromToRotation(dir + dirVel * stepRotationVFactor, Vector3.up);
			float speed = speedByAngle.Evaluate(angle) * speedMlp;
			Footstep[] array = footsteps;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Update(deltaTime, speed, RotationToAnimationSpace(worldSpaceRotation), stepHeight * mlp, weightByProgress, weight);
			}
		}

		private int GetNextStepLegIndex()
		{
			if (angleVel < minAngle * minAngleMlpByProneDot.Evaluate(proneDot) || angle > maxAngle || timer >= maxDuration || forceFinish)
			{
				lastStepLegIndex = -1;
				if ((!isFinished && angle > maxAngle) || timer >= maxDuration || forceFinish)
				{
					finishTimer += Time.deltaTime;
					if (!balanceLost && finishTimer > 0.1f)
					{
						balanceLost = true;
						Muscle[] muscles = puppetMaster.muscles;
						for (int i = 0; i < muscles.Length; i++)
						{
							muscles[i].state.muscleWeightMlp = unbalancedMuscleWeightMlp;
						}
						onLoseBalance.Trigger(puppetMaster);
						if (onLoseBalance.switchBehaviour)
						{
							return -1;
						}
					}
					if (finishTimer >= finishTime)
					{
						isFinished = true;
						finishTimer = 0f;
						onFinished.Trigger(puppetMaster);
						if (onFinished.switchBehaviour)
						{
							return -1;
						}
						base.enabled = false;
					}
					_ = balanceLost;
					return -1;
				}
				finishTimer = 0f;
				return -1;
			}
			finishTimer = 0f;
			if (!CanStep())
			{
				return -1;
			}
			if (lastStepLegIndex == -1)
			{
				Vector3 a = com + comV + dirVel;
				float num = Vector3.Distance(a, puppetMaster.GetMuscle(ik.references.leftFoot).transform.position);
				float num2 = Vector3.Distance(a, puppetMaster.GetMuscle(ik.references.rightFoot).transform.position);
				if (num < num2)
				{
					return 1;
				}
				return 0;
			}
			int num3 = lastStepLegIndex + 1;
			if (num3 > 1)
			{
				num3 = 0;
			}
			return num3;
		}

		private bool CanStep()
		{
			Footstep[] array = footsteps;
			foreach (Footstep footstep in array)
			{
				if (footstep.isStepping && (double)footstep.stepProgress < 0.8)
				{
					return false;
				}
			}
			return true;
		}

		private void SolveArms()
		{
			float value = muscleWeight.GetValue(angle);
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (muscle.props.group == Muscle.Group.Arm || muscle.props.group == Muscle.Group.Hand)
				{
					muscle.state.muscleWeightMlp = value;
				}
			}
			Vector3 vector = ik.solver.leftShoulderEffector.bone.position + ik.solver.leftShoulderEffector.positionOffset;
			Vector3 vector2 = ik.solver.rightShoulderEffector.bone.position + ik.solver.rightShoulderEffector.positionOffset;
			Vector3 normalized = (vector - vector2).normalized;
			Vector3 chestForward = Vector3.Cross(puppetMaster.targetRoot.up, normalized);
			float armLength = ik.solver.leftArmChain.nodes[0].length + ik.solver.leftArmChain.nodes[1].length;
			float armLength2 = ik.solver.rightArmChain.nodes[0].length + ik.solver.rightArmChain.nodes[1].length;
			windmillAngle += Time.deltaTime * windmillSpeed.GetValue(angle) * 57.29578f;
			if (windmillAngle > 360f)
			{
				windmillAngle -= 360f;
			}
			if (windmillAngle < -360f)
			{
				windmillAngle += 360f;
			}
			float value2 = windmillWeight.GetValue(angle);
			Vector3 armPositionWindmill = GetArmPositionWindmill(vector, normalized, chestForward, armLength, windmillAngle);
			Vector3 armPositionWindmill2 = GetArmPositionWindmill(vector2, -normalized, chestForward, armLength2, 0f - windmillAngle + windmillSyncOffset * 306f);
			ik.references.leftUpperArm.parent.rotation = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(ik.references.leftHand.position - ik.references.leftUpperArm.parent.position, armPositionWindmill - ik.references.leftUpperArm.parent.position), value2 * 0.25f) * ik.references.leftUpperArm.parent.rotation;
			ik.references.rightUpperArm.parent.rotation = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(ik.references.rightHand.position - ik.references.rightUpperArm.parent.position, armPositionWindmill2 - ik.references.rightUpperArm.parent.position), value2 * 0.25f) * ik.references.rightUpperArm.parent.rotation;
			ik.references.leftUpperArm.rotation = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(ik.references.leftHand.position - ik.references.leftUpperArm.position, armPositionWindmill - ik.references.leftUpperArm.position), value2) * ik.references.leftUpperArm.rotation;
			ik.references.rightUpperArm.rotation = Quaternion.Lerp(Quaternion.identity, Quaternion.FromToRotation(ik.references.rightHand.position - ik.references.rightUpperArm.position, armPositionWindmill2 - ik.references.rightUpperArm.position), value2) * ik.references.rightUpperArm.rotation;
			ik.solver.leftHandEffector.maintainRelativePositionWeight = Mathf.Max(maintainArmRelativePos - value2, 0f);
			ik.solver.rightHandEffector.maintainRelativePositionWeight = Mathf.Max(maintainArmRelativePos - value2, 0f);
		}

		private Vector3 GetArmPositionWindmill(Vector3 shoulderPosition, Vector3 shoulderDirection, Vector3 chestForward, float armLength, float windmillAngle)
		{
			Quaternion quaternion = Quaternion.LookRotation(chestForward, puppetMaster.targetRoot.up);
			Vector3 vector = shoulderDirection * armLength * windmillSpread.GetValue(angle);
			Vector3 vector2 = Quaternion.AngleAxis(windmillAngle, shoulderDirection) * chestForward * armLength * windmillRadius.GetValue(angle);
			return shoulderPosition + vector + vector2 + quaternion * windmillOffset;
		}

		protected override void OnActivate()
		{
			isFinished = false;
			balanceLost = false;
			finishTimer = 0f;
			weight = 0f;
			timer = 0f;
			forceFinish = false;
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				muscle.state.pinWeightMlp = 0f;
				muscle.state.muscleWeightMlp = 1f;
				if (muscle.props.group == Muscle.Group.Foot)
				{
					PressureSensor pressureSensor = muscle.transform.GetComponent<PressureSensor>();
					if (pressureSensor == null)
					{
						pressureSensor = muscle.transform.gameObject.AddComponent<PressureSensor>();
					}
					pressureSensor.layers = groundLayers;
				}
				else if (muscle.props.group == Muscle.Group.Spine || muscle.props.group == Muscle.Group.Head)
				{
					muscle.state.muscleWeightMlp = spineMuscleWeightMlp;
				}
			}
			onActivate.Trigger(puppetMaster);
		}

		public override void OnReactivate()
		{
		}

		protected override void OnDeactivate()
		{
			isFinished = false;
			balanceLost = false;
			finishTimer = 0f;
			timer = 0f;
			forceFinish = false;
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				muscle.state.muscleWeightMlp = 1f;
				muscle.state.mappingWeightMlp = 1f;
				if (muscle.props.group == Muscle.Group.Foot)
				{
					muscle.state.muscleDamperMlp = 1f;
					muscle.state.muscleDamperAdd = 0f;
					muscle.state.maxForceMlp = 1f;
					PressureSensor component = muscle.transform.GetComponent<PressureSensor>();
					if (component != null)
					{
						UnityEngine.Object.Destroy(component);
					}
				}
			}
			SubBehaviourBalancer[] array = balancers;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].joint.targetAngularVelocity = Vector3.zero;
			}
		}

		protected override void OnFixedUpdate()
		{
			if (!balanceLost)
			{
				weight = Mathf.MoveTowards(weight, 1f, Time.deltaTime * 5f);
			}
			timer += Time.deltaTime;
			Muscle[] muscles = puppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				muscle.state.mappingWeightMlp = Mathf.MoveTowards(muscle.state.mappingWeightMlp, 1f, Time.deltaTime * 5f);
				if (muscle.props.group == Muscle.Group.Foot)
				{
					muscle.state.muscleDamperMlp = 0f;
					muscle.state.muscleDamperAdd = muscle.props.muscleWeight * puppetMaster.muscleSpring * balancerSettings.damperForSpring;
					muscle.state.maxForceMlp = balancerSettings.maxForceMlp;
				}
			}
		}

		protected override void OnLateUpdate()
		{
		}

		protected override void OnMuscleHitBehaviour(MuscleHit hit)
		{
			_ = base.enabled;
		}

		protected override void OnMuscleCollisionBehaviour(MuscleCollision m)
		{
			_ = base.enabled;
		}

		private Vector3 PointToAnimationSpace(Vector3 worldSpacePosition)
		{
			Vector3 vector = Quaternion.Inverse(pelvisMuscle.transform.rotation) * (worldSpacePosition - pelvisMuscle.transform.position);
			return pelvisMuscle.target.position + pelvisMuscle.target.rotation * vector;
		}

		private Vector3 VectorToAnimationSpace(Vector3 worldSpaceV)
		{
			Vector3 vector = Quaternion.Inverse(pelvisMuscle.transform.rotation) * worldSpaceV;
			return pelvisMuscle.target.rotation * vector;
		}

		private Quaternion RotationToAnimationSpace(Quaternion worldSpaceRotation)
		{
			Quaternion quaternion = Quaternion.Inverse(pelvisMuscle.transform.rotation) * worldSpaceRotation;
			return pelvisMuscle.target.rotation * quaternion;
		}

		private static bool GetLineSphereCollision(Vector3 lineStart, Vector3 lineEnd, Vector3 sphereCenter, float sphereRadius)
		{
			Vector3 forward = lineEnd - lineStart;
			Vector3 vector = sphereCenter - lineStart;
			float num = vector.magnitude - sphereRadius;
			if (num > forward.magnitude)
			{
				return false;
			}
			Vector3 vector2 = Quaternion.Inverse(Quaternion.LookRotation(forward, vector)) * vector;
			if (vector2.z < 0f)
			{
				return num < 0f;
			}
			return vector2.y - sphereRadius < 0f;
		}
	}
}
