using System;
using Assets._ReusableScripts;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Ataduras.Controlladores
{
	[Obsolete("hace conflicto con interacciones segundarias", true)]
	public class AtadurasDePuppetHaciaMuscleController : ControllerColaDePrioridadBase<AtadurasDePuppetHaciaMuscleController.Stado, AtadurasDePuppetHaciaMuscleController.Orden, AtadurasDePuppetHaciaMuscleController.Colas, AtadurasDePuppetHaciaMuscleController, TipoDeMuscleAlQueSePuedeAtar>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public TipoDeMuscleAlQueSePuedeAtar to;

			public float springVelocityMod = 10f;

			public ConfigurableJoint joint;

			public Rigidbody kinematic;

			public Muscle fromMuscle;

			public Muscle toMuscle;

			public JointDrive drive = new JointDrive
			{
				maximumForce = float.MaxValue
			};

			public JointDrive angularDrive = new JointDrive
			{
				maximumForce = float.MaxValue
			};

			public bool lockOnSpringMax;

			public bool angularLockOnSpringMax;

			public TipoDeMuscleAlQueSePuedeAtar from => base.tipoId;

			public Orden(TipoDeMuscleAlQueSePuedeAtar Form, TipoDeMuscleAlQueSePuedeAtar To, bool lockOnSpringMax, bool angularLockOnSpringMax, Action<Orden> comenzadaCallBack, Action<Orden> terminadaCallBack)
				: base(Form, int.MaxValue, -1f, ControllerPrioridadConfig.prioridad, comenzadaCallBack, terminadaCallBack)
			{
				this.lockOnSpringMax = lockOnSpringMax;
				this.angularLockOnSpringMax = angularLockOnSpringMax;
				to = To;
			}

			protected override void OnStart(AtadurasDePuppetHaciaMuscleController dataUpdate)
			{
				Transform target = dataUpdate.ParseTipoIdToBone(from);
				Transform target2 = dataUpdate.ParseTipoIdToBone(to);
				fromMuscle = dataUpdate.m_PuppetMaster.GetMuscle(target);
				toMuscle = dataUpdate.m_PuppetMaster.GetMuscle(target2);
				kinematic = dataUpdate.transform.CreateChild("Atadura " + from.ToString() + " hacia " + to).gameObject.AddComponent<Rigidbody>();
				kinematic.isKinematic = true;
				Vector3 position = fromMuscle.rigidbody.transform.position;
				Quaternion rotation = fromMuscle.rigidbody.transform.rotation;
				SyncKinematicToBone(toMuscle.rigidbody, toMuscle.target);
				Vector3 position2 = fromMuscle.rigidbody.transform.position;
				Quaternion rotation2 = fromMuscle.rigidbody.transform.rotation;
				SyncKinematicToBone(fromMuscle.rigidbody, fromMuscle.target);
				SyncKinematicToBone(kinematic, toMuscle.target);
				joint = kinematic.gameObject.AddComponent<ConfigurableJoint>();
				joint.autoConfigureConnectedAnchor = true;
				joint.projectionMode = JointProjectionMode.PositionAndRotation;
				UpdateConnectedBody();
				toMuscle.rigidbody.transform.SetPositionAndRotation(position, rotation);
				fromMuscle.rigidbody.transform.SetPositionAndRotation(position2, rotation2);
			}

			protected override bool UpdateOrden(AtadurasDePuppetHaciaMuscleController dataUpdate, bool esPrimerUpdate)
			{
				if (!esPrimerUpdate)
				{
					SyncKinematicToBone(kinematic, toMuscle.rigidbody.transform);
				}
				bool num = CalculeDriver(ref drive, fromMuscle.rigidbody, joint, dataUpdate.maximoSping, springVelocityMod, dataUpdate.damperMod, base.estadoDeltaTime);
				bool flag = CalculeDriver(ref angularDrive, fromMuscle.rigidbody, joint, dataUpdate.maximoAngularSpring, springVelocityMod, dataUpdate.damperAngularMod, base.estadoDeltaTime);
				if (num)
				{
					if (lockOnSpringMax)
					{
						CambiarMotions(ConfigurableJointMotion.Locked);
					}
					else
					{
						CambiarMotions(ConfigurableJointMotion.Free);
					}
				}
				if (flag)
				{
					if (angularLockOnSpringMax)
					{
						CambiarAngularMotions(ConfigurableJointMotion.Locked);
					}
					else
					{
						CambiarAngularMotions(ConfigurableJointMotion.Free);
					}
				}
				UpdateDrivers();
				if (!esPrimerUpdate)
				{
					UpdateConnectedBody();
				}
				return true;
			}

			protected override void OnDetenidaPorUsuario(AtadurasDePuppetHaciaMuscleController dataUpdate)
			{
			}

			protected override bool OnTerminando(AtadurasDePuppetHaciaMuscleController dataUpdate, bool primerUpdate, Orden esperandoDetencion)
			{
				bool num = CalculeDisminucionDriver(ref drive, fromMuscle.rigidbody, joint, dataUpdate.maximoSping, springVelocityMod, dataUpdate.damperMod, base.estadoDeltaTime);
				bool flag = CalculeDisminucionDriver(ref angularDrive, fromMuscle.rigidbody, joint, dataUpdate.maximoAngularSpring, springVelocityMod, dataUpdate.damperAngularMod, base.estadoDeltaTime);
				if ((num && flag) || float.IsNaN(drive.positionSpring) || float.IsNaN(drive.positionDamper) || float.IsNaN(angularDrive.positionSpring) || float.IsNaN(angularDrive.positionDamper))
				{
					return true;
				}
				CambiarMotions(ConfigurableJointMotion.Free);
				CambiarAngularMotions(ConfigurableJointMotion.Free);
				SyncKinematicToBone(kinematic, toMuscle.rigidbody.transform);
				UpdateDrivers();
				return false;
			}

			protected override void OnTerminada(AtadurasDePuppetHaciaMuscleController dataUpdate, bool abruptamente)
			{
				if ((bool)kinematic?.gameObject)
				{
					UnityEngine.Object.Destroy(kinematic.gameObject);
				}
				joint = null;
				kinematic = null;
				fromMuscle = null;
				toMuscle = null;
			}

			private void UpdateConnectedBody()
			{
				if (fromMuscle.rigidbody.gameObject.activeInHierarchy && !fromMuscle.rigidbody.isKinematic)
				{
					if (joint.connectedBody != fromMuscle.rigidbody)
					{
						joint.connectedBody = fromMuscle.rigidbody;
					}
				}
				else
				{
					joint.connectedBody = null;
				}
			}

			public void CambiarMotions(ConfigurableJointMotion motion)
			{
				ConfigurableJoint configurableJoint = joint;
				ConfigurableJoint configurableJoint2 = joint;
				ConfigurableJointMotion configurableJointMotion = (joint.yMotion = motion);
				ConfigurableJointMotion xMotion = (configurableJoint2.zMotion = configurableJointMotion);
				configurableJoint.xMotion = xMotion;
			}

			public void CambiarAngularMotions(ConfigurableJointMotion motion)
			{
				ConfigurableJoint configurableJoint = joint;
				ConfigurableJoint configurableJoint2 = joint;
				ConfigurableJointMotion configurableJointMotion = (joint.angularYMotion = motion);
				ConfigurableJointMotion angularXMotion = (configurableJoint2.angularZMotion = configurableJointMotion);
				configurableJoint.angularXMotion = angularXMotion;
			}

			public static bool CalculeDisminucionDriver(ref JointDrive drive, Rigidbody rigid, ConfigurableJoint joint, float maximaRigidez, float velocityMod, float damperMod, float deltatime)
			{
				if (drive.positionSpring <= 0f)
				{
					return true;
				}
				float mass = rigid.mass;
				float num = drive.positionSpring / mass;
				if (num <= 0f)
				{
					return true;
				}
				float num2 = Mathf.Max(0.1f, num) * velocityMod;
				float num3 = Mathf.MoveTowards(num, 0f, num2 * deltatime);
				drive.positionSpring = num3 * mass;
				drive.positionDamper = drive.positionSpring * damperMod;
				return false;
			}

			public static bool CalculeDriver(ref JointDrive drive, Rigidbody rigid, ConfigurableJoint joint, float maximaRigidez, float velocityMod, float damperMod, float deltatime)
			{
				float mass = rigid.mass;
				float num = drive.positionSpring / mass;
				float num2 = Mathf.Max(0.1f, num) * velocityMod;
				float num3 = Mathf.MoveTowards(num, maximaRigidez, num2 * deltatime);
				drive.positionSpring = num3 * mass;
				drive.positionDamper = drive.positionSpring * damperMod;
				float num4 = maximaRigidez * mass;
				return drive.positionSpring >= num4;
			}

			public void UpdateDrivers()
			{
				ConfigurableJoint configurableJoint = joint;
				ConfigurableJoint configurableJoint2 = joint;
				JointDrive jointDrive = (joint.xDrive = drive);
				JointDrive zDrive = (configurableJoint2.yDrive = jointDrive);
				configurableJoint.zDrive = zDrive;
				ConfigurableJoint configurableJoint3 = joint;
				zDrive = (joint.angularXDrive = angularDrive);
				configurableJoint3.angularYZDrive = zDrive;
			}

			public static void SyncKinematicToBone(Rigidbody kinematic, Transform bone)
			{
				kinematic.transform.SetPositionAndRotation(bone.position, bone.rotation);
			}
		}

		public sealed class Colas : ColasBase
		{
		}

		public sealed class Stado : StadoBase
		{
		}

		public float damperMod;

		public float damperAngularMod;

		public float maximoSping = 500000000f;

		public float maximoAngularSpring = 5000000f;

		private IIKUpdater m_updater;

		private Animator m_Animator;

		private PuppetMaster m_PuppetMaster;

		protected override int cantidadDeEstados => typeof(TipoDeMuscleAlQueSePuedeAtar).GetEnumCount();

		public override int cantidadMaximaEnCola => 0;

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_updater = GetComponentInParent<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			m_Animator = this.GetComponentEnRoot<Animator>();
			if (m_Animator == null)
			{
				throw new ArgumentNullException("m_Animator", "m_Animator null reference.");
			}
			m_PuppetMaster = this.GetComponentEnRoot<PuppetMaster>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
		}

		protected sealed override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_updater.onAllIKsUpdated += m_updater_updated;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_updater.onAllIKsUpdated -= m_updater_updated;
			DetenerOrdenes();
		}

		private void m_updater_updated(IIKUpdater obj)
		{
			ActualizarControlladorManualmente(isFixedStep: false);
		}

		public bool Atar(TipoDeMuscleAlQueSePuedeAtar from, TipoDeMuscleAlQueSePuedeAtar to)
		{
			return Atar(from, to, null, null);
		}

		public bool Atar(TipoDeMuscleAlQueSePuedeAtar from, TipoDeMuscleAlQueSePuedeAtar to, Action<Orden> comenzadaCallBack, Action<Orden> terminadaCallBack)
		{
			bool puedePonerEnCola = false;
			if (!VerificarSiPuedeEjecutarse(out var ordenOcupandoSlot, out var librePorquePrioridadEsMayor, from, int.MaxValue, ControllerPrioridadConfig.prioridad, out var entraraACola, ref puedePonerEnCola, inclusive: true))
			{
				return false;
			}
			if (PuedeAcumularseORevivir(ordenOcupandoSlot, out var ordenAReusar, ControllerPrioridadConfig.prioridad, from, out var tipoDeReUsoDeOrden) && ordenAReusar.to == to)
			{
				AcumularseORevivir(ordenAReusar, -1f, int.MaxValue, tipoDeReUsoDeOrden, comenzadaCallBack, terminadaCallBack);
				return true;
			}
			if (entraraACola && !puedePonerEnCola)
			{
				return false;
			}
			Orden o = new Orden(from, to, lockOnSpringMax: false, angularLockOnSpringMax: false, comenzadaCallBack, terminadaCallBack);
			Procesar(ordenOcupandoSlot == null, librePorquePrioridadEsMayor, ControllerPrioridadConfig.prioridad, o, interrumpirOrdenAbrutamente: false);
			return true;
		}

		public bool Atado(TipoDeMuscleAlQueSePuedeAtar from)
		{
			return !TipoDeOrdenEstaLibre(from);
		}

		public bool Atado(HumanBodyBones humanBodyBones)
		{
			if (TryParseHumanBodyBonesToTipo(humanBodyBones, out var tipo))
			{
				return Atado(tipo);
			}
			return false;
		}

		public bool TryParseHumanBodyBonesToTipo(HumanBodyBones humanBodyBones, out TipoDeMuscleAlQueSePuedeAtar tipo)
		{
			switch (humanBodyBones)
			{
			case HumanBodyBones.LeftUpperArm:
				tipo = TipoDeMuscleAlQueSePuedeAtar.ArmL;
				break;
			case HumanBodyBones.RightUpperArm:
				tipo = TipoDeMuscleAlQueSePuedeAtar.ArmR;
				break;
			case HumanBodyBones.LeftLowerArm:
				tipo = TipoDeMuscleAlQueSePuedeAtar.ForeArmL;
				break;
			case HumanBodyBones.RightLowerArm:
				tipo = TipoDeMuscleAlQueSePuedeAtar.ForeArmR;
				break;
			case HumanBodyBones.LeftHand:
				tipo = TipoDeMuscleAlQueSePuedeAtar.HandL;
				break;
			case HumanBodyBones.RightHand:
				tipo = TipoDeMuscleAlQueSePuedeAtar.HandR;
				break;
			case HumanBodyBones.LeftUpperLeg:
				tipo = TipoDeMuscleAlQueSePuedeAtar.LegL;
				break;
			case HumanBodyBones.RightUpperLeg:
				tipo = TipoDeMuscleAlQueSePuedeAtar.LegR;
				break;
			case HumanBodyBones.LeftLowerLeg:
				tipo = TipoDeMuscleAlQueSePuedeAtar.CalfL;
				break;
			case HumanBodyBones.RightLowerLeg:
				tipo = TipoDeMuscleAlQueSePuedeAtar.CalfR;
				break;
			case HumanBodyBones.LeftFoot:
				tipo = TipoDeMuscleAlQueSePuedeAtar.FootL;
				break;
			case HumanBodyBones.RightFoot:
				tipo = TipoDeMuscleAlQueSePuedeAtar.FootR;
				break;
			case HumanBodyBones.Chest:
				tipo = TipoDeMuscleAlQueSePuedeAtar.Chest;
				break;
			case HumanBodyBones.Head:
				tipo = TipoDeMuscleAlQueSePuedeAtar.Head;
				break;
			case HumanBodyBones.Hips:
				tipo = TipoDeMuscleAlQueSePuedeAtar.Hips;
				break;
			case HumanBodyBones.Neck:
				tipo = TipoDeMuscleAlQueSePuedeAtar.Neck;
				break;
			case HumanBodyBones.LeftShoulder:
				tipo = TipoDeMuscleAlQueSePuedeAtar.ShoulderL;
				break;
			case HumanBodyBones.RightShoulder:
				tipo = TipoDeMuscleAlQueSePuedeAtar.ShoulderR;
				break;
			case HumanBodyBones.Spine:
				tipo = TipoDeMuscleAlQueSePuedeAtar.Spine;
				break;
			default:
				tipo = TipoDeMuscleAlQueSePuedeAtar.Hips;
				return false;
			}
			return true;
		}

		public HumanBodyBones ParseTipoIdToHumanBodyBones(TipoDeMuscleAlQueSePuedeAtar tipoId)
		{
			return tipoId switch
			{
				TipoDeMuscleAlQueSePuedeAtar.Hips => HumanBodyBones.Hips, 
				TipoDeMuscleAlQueSePuedeAtar.Spine => HumanBodyBones.Spine, 
				TipoDeMuscleAlQueSePuedeAtar.Head => HumanBodyBones.Head, 
				TipoDeMuscleAlQueSePuedeAtar.ArmL => HumanBodyBones.LeftUpperArm, 
				TipoDeMuscleAlQueSePuedeAtar.ArmR => HumanBodyBones.RightUpperArm, 
				TipoDeMuscleAlQueSePuedeAtar.HandL => HumanBodyBones.LeftHand, 
				TipoDeMuscleAlQueSePuedeAtar.HandR => HumanBodyBones.RightHand, 
				TipoDeMuscleAlQueSePuedeAtar.LegL => HumanBodyBones.LeftUpperLeg, 
				TipoDeMuscleAlQueSePuedeAtar.LegR => HumanBodyBones.RightUpperLeg, 
				TipoDeMuscleAlQueSePuedeAtar.FootL => HumanBodyBones.LeftFoot, 
				TipoDeMuscleAlQueSePuedeAtar.FootR => HumanBodyBones.RightFoot, 
				TipoDeMuscleAlQueSePuedeAtar.Tail => throw new NotImplementedException(), 
				TipoDeMuscleAlQueSePuedeAtar.Prop => throw new NotImplementedException(), 
				TipoDeMuscleAlQueSePuedeAtar.Neck => HumanBodyBones.Neck, 
				TipoDeMuscleAlQueSePuedeAtar.Chest => HumanBodyBones.Chest, 
				TipoDeMuscleAlQueSePuedeAtar.ForeArmL => HumanBodyBones.LeftLowerArm, 
				TipoDeMuscleAlQueSePuedeAtar.ForeArmR => HumanBodyBones.RightLowerArm, 
				TipoDeMuscleAlQueSePuedeAtar.CalfL => HumanBodyBones.LeftLowerLeg, 
				TipoDeMuscleAlQueSePuedeAtar.CalfR => HumanBodyBones.RightLowerLeg, 
				TipoDeMuscleAlQueSePuedeAtar.ShoulderL => HumanBodyBones.LeftShoulder, 
				TipoDeMuscleAlQueSePuedeAtar.ShoulderR => HumanBodyBones.RightShoulder, 
				_ => throw new ArgumentOutOfRangeException(tipoId.ToString()), 
			};
		}

		public Transform ParseTipoIdToBone(TipoDeMuscleAlQueSePuedeAtar tipoId)
		{
			HumanBodyBones humanBoneId = ParseTipoIdToHumanBodyBones(tipoId);
			return m_Animator.GetBoneTransform(humanBoneId);
		}

		public override TipoDeMuscleAlQueSePuedeAtar ParseIndexToTipoId(int index)
		{
			return (TipoDeMuscleAlQueSePuedeAtar)index;
		}

		public override int ParseTipoIdToindex(TipoDeMuscleAlQueSePuedeAtar tipoId)
		{
			return (int)tipoId;
		}

		protected override AtadurasDePuppetHaciaMuscleController ObtenerUpdateData()
		{
			return this;
		}
	}
}
