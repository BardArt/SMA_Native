using Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts;
using Assets._ReusableScripts.PhysicsScripts;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	[RequireComponent(typeof(Animator))]
	public class PuppetCollidersToConvexAdder : AplicableBehaviour
	{
		[SerializeField]
		[ReadOnlyUI]
		private PuppetColliderToConvex m_HipsCollider;

		private PuppetMaster m_puppet;

		private Animator m_Animator;

		[SerializeField]
		private int m_Layer;

		public GenericReconfigurableJoint.Configuracion jointConfig = new GenericReconfigurableJoint.Configuracion
		{
			jointAnglesAdmin = new JointAnglesAdmin.Configuracion
			{
				highAngularXLimit = 45f,
				lowAngularXLimit = -45f,
				angularYLimit = 45f,
				angularZLimit = -45f
			},
			jointAxisAdmin = new JointAxisAdmin.Configuracion
			{
				localUpAxis = Vector3.left
			},
			jointBodyAdmin = new JointBodyAdmin.Configuracion
			{
				isInverted = true,
				ownRigidIsKinematic = true,
				solverIterations = 12,
				solverVelocityIterations = 2,
				useGravity = false
			},
			jointDistancesAdmin = new JointDistancesAdmin.Configuracion
			{
				invertirConnectedAnchorPorAnchor = true
			},
			jointDrivesAdminV2 = new JointDrivesAdminV2.Configuracion
			{
				isInverted = true,
				xAngularDrive = new JointDriveConfiguration(65f, 0f),
				yzAngularDrive = new JointDriveConfiguration(65f, 0f),
				xDrive = new JointDriveConfiguration(3000f, 0f),
				yDrive = new JointDriveConfiguration(3000f, 0f),
				zDrive = new JointDriveConfiguration(3000f, 0f)
			},
			jointMotionsAdmin = new JointMotionsAdmin.Configuracion
			{
				angularXMotion = ConfigurableJointMotion.Limited,
				angularYMotion = ConfigurableJointMotion.Limited,
				angularZMotion = ConfigurableJointMotion.Limited,
				xMotion = ConfigurableJointMotion.Limited,
				yMotion = ConfigurableJointMotion.Limited,
				zMotion = ConfigurableJointMotion.Limited
			}
		};

		public PuppetColliderToConvex hipsCollider => m_HipsCollider;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Animator = GetComponent<Animator>();
			m_puppet = base.transform.parent.GetComponentInChildren<PuppetMaster>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			Transform parent = m_Animator.transform.CreateChild("ConvexColliders_Root");
			AddColliders(parent);
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			m_HipsCollider.Aplicar();
		}

		private void AddColliders(Transform parent)
		{
			AddHipsColliders(parent);
		}

		private void AddHipsColliders(Transform parent)
		{
			PuppetMaster puppet = m_puppet;
			Muscle muscle = GetMuscle(m_Animator, puppet, HumanBodyBones.Hips);
			Transform transform = parent.CreateChild(muscle.name + "_ConvexCollider");
			m_HipsCollider = transform.gameObject.AddComponent<PuppetColliderToConvex>();
			m_HipsCollider.Init(m_Layer, puppet, muscle, jointConfig);
		}

		public static Muscle GetMuscle(Animator anim, PuppetMaster puppet, HumanBodyBones bone)
		{
			Transform boneTransform = anim.GetBoneTransform(bone);
			Muscle[] muscles = puppet.muscles;
			foreach (Muscle muscle in muscles)
			{
				if (muscle.target == boneTransform)
				{
					return muscle;
				}
			}
			return null;
		}
	}
}
