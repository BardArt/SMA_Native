using System;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers
{
	public sealed class AtadurasDePuppetController : ControllerColaDePrioridadBase<AtadurasDePuppetController.Stado, AtadurasDePuppetController.Orden, AtadurasDePuppetController.Colas, AtadurasDePuppetController, TipoDeAtaduraDePuppet>
	{
		[Serializable]
		public sealed class Orden : OrdenBaseDeControllador
		{
			public float weigth;

			[Obsolete("", true)]
			public float springVelocityMod = 10f;

			public Rigidbody kinematic;

			public ConfigurableJoint joint;

			public Transform bone;

			public Muscle musculo;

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

			private float m_currentPositionSpringVelocity;

			private float m_currentRotationSpringVelocity;

			[SerializeReference]
			public Muscle atarAMuscle;

			private bool m_atadoAMusculoEnLY0PS0;

			private Vector3 m_savedLocalPosLY0PS0 = Vector3.zero;

			private Quaternion m_savedLocalRotLY0PS0 = Quaternion.identity;

			public Orden(float Weigth, TipoDeAtaduraDePuppet tipoId, bool lockOnSpringMax, bool angularLockOnSpringMax, Action<Orden> comenzadaCallBack, Action<Orden> terminadaCallBack, Muscle AtarA = null)
				: base(tipoId, comenzadaCallBack, terminadaCallBack)
			{
				this.lockOnSpringMax = lockOnSpringMax;
				this.angularLockOnSpringMax = angularLockOnSpringMax;
				weigth = Weigth;
				atarAMuscle = AtarA;
			}

			protected override void OnStart(AtadurasDePuppetController dataUpdate)
			{
				bone = dataUpdate.ParseTipoIdToBone(base.tipoId);
				musculo = dataUpdate.m_PuppetMaster.GetMuscle(bone);
				SyncKinematicToBone(musculo.rigidbody, bone);
				if (atarAMuscle != null)
				{
					SyncKinematicToBone(atarAMuscle.rigidbody, atarAMuscle.target);
				}
				kinematic = dataUpdate.transform.CreateChild("Atadura_" + base.tipoId).gameObject.AddComponent<Rigidbody>();
				kinematic.isKinematic = true;
				if (atarAMuscle == null || !m_atadoAMusculoEnLY0PS0)
				{
					SyncKinematicToBone(kinematic, bone);
				}
				else
				{
					SyncKinematicToBone(m_savedLocalPosLY0PS0, m_savedLocalRotLY0PS0, kinematic, atarAMuscle);
				}
				joint = kinematic.gameObject.AddComponent<ConfigurableJoint>();
				joint.autoConfigureConnectedAnchor = false;
				joint.connectedAnchor = Vector3.zero;
				joint.projectionMode = JointProjectionMode.PositionAndRotation;
				dataUpdate.afterFirstPassOfFirstLayer += DataUpdate_afterFirstPassOfFirstLayer;
			}

			protected override bool UpdateOrden(AtadurasDePuppetController dataUpdate, bool esPrimerUpdate)
			{
				if (!esPrimerUpdate)
				{
					if (atarAMuscle == null || !m_atadoAMusculoEnLY0PS0)
					{
						SyncKinematicToBone(kinematic, bone);
					}
					else
					{
						SyncKinematicToBone(m_savedLocalPosLY0PS0, m_savedLocalRotLY0PS0, kinematic, atarAMuscle);
					}
				}
				bool num = CalculeDriverV2(ref drive, ref m_currentPositionSpringVelocity, weigth, musculo.rigidbody, joint, dataUpdate.maximoSping, dataUpdate.inTime, dataUpdate.damperMod, base.estadoDeltaTime);
				bool flag = CalculeDriverV2(ref angularDrive, ref m_currentRotationSpringVelocity, weigth, musculo.rigidbody, joint, dataUpdate.maximoAngularSpring, dataUpdate.inTime, dataUpdate.damperAngularMod, base.estadoDeltaTime);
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
				UpdateConnectedBody();
				return true;
			}

			protected override void OnDetenidaPorUsuario(AtadurasDePuppetController dataUpdate)
			{
			}

			protected override bool OnTerminando(AtadurasDePuppetController dataUpdate, bool primerUpdate, Orden esperandoDetencion)
			{
				bool num = CalculeDisminucionDriverV2(ref drive, ref m_currentPositionSpringVelocity, weigth, musculo.rigidbody, joint, dataUpdate.maximoSping, dataUpdate.outTime, dataUpdate.damperMod, base.estadoDeltaTime);
				bool flag = CalculeDisminucionDriverV2(ref angularDrive, ref m_currentRotationSpringVelocity, weigth, musculo.rigidbody, joint, dataUpdate.maximoAngularSpring, dataUpdate.outTime, dataUpdate.damperAngularMod, base.estadoDeltaTime);
				if (num && flag)
				{
					return true;
				}
				CambiarMotions(ConfigurableJointMotion.Free);
				CambiarAngularMotions(ConfigurableJointMotion.Free);
				if (atarAMuscle == null || !m_atadoAMusculoEnLY0PS0)
				{
					SyncKinematicToBone(kinematic, bone);
				}
				else
				{
					SyncKinematicToBone(m_savedLocalPosLY0PS0, m_savedLocalRotLY0PS0, kinematic, atarAMuscle);
				}
				UpdateDrivers();
				return false;
			}

			protected override void OnTerminada(AtadurasDePuppetController dataUpdate, bool abruptamente)
			{
				if ((bool)kinematic.gameObject)
				{
					UnityEngine.Object.Destroy(kinematic.gameObject);
				}
				bone = null;
				musculo = null;
				joint = null;
				kinematic = null;
				dataUpdate.afterFirstPassOfFirstLayer -= DataUpdate_afterFirstPassOfFirstLayer;
			}

			private void UpdateConnectedBody()
			{
				if (musculo.rigidbody.gameObject.activeInHierarchy && !musculo.rigidbody.isKinematic)
				{
					if (joint.connectedBody != musculo.rigidbody)
					{
						joint.connectedBody = musculo.rigidbody;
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

			private void DataUpdate_afterFirstPassOfFirstLayer(AtadurasDePuppetController obj)
			{
				m_atadoAMusculoEnLY0PS0 = atarAMuscle != null && atarAMuscle.target != null;
				if (!m_atadoAMusculoEnLY0PS0)
				{
					m_savedLocalPosLY0PS0 = Vector3.zero;
					m_savedLocalRotLY0PS0 = Quaternion.identity;
				}
				else
				{
					Transform target = atarAMuscle.target;
					m_savedLocalPosLY0PS0 = target.InverseTransformPoint(bone.position);
					m_savedLocalRotLY0PS0 = Quaternion.Inverse(target.rotation) * bone.rotation;
				}
			}

			public static void SyncKinematicToBone(Vector3 localPos, Quaternion localRot, Rigidbody kinematic, Muscle atarAMuscle)
			{
				Transform transform = atarAMuscle.rigidbody.transform;
				Vector3 position = transform.TransformPoint(localPos);
				Quaternion rotation = transform.rotation * localRot;
				kinematic.transform.SetPositionAndRotation(position, rotation);
			}

			public static void SyncKinematicToBone(Rigidbody kinematic, Transform bone)
			{
				kinematic.transform.SetPositionAndRotation(bone.position, bone.rotation);
			}

			public static bool CalculeDisminucionDriverV2(ref JointDrive drive, ref float currentVelocity, float weigth, Rigidbody rigid, ConfigurableJoint joint, float maximaRigidez, float Time, float damperMod, float deltatime)
			{
				if (drive.positionSpring <= 1E-05f)
				{
					return true;
				}
				float positionSpring = Mathf.SmoothDamp(drive.positionSpring, 0f, ref currentVelocity, Time, float.PositiveInfinity, deltatime);
				drive.positionSpring = positionSpring;
				drive.positionDamper = drive.positionSpring * damperMod;
				return false;
			}

			public static bool CalculeDriverV2(ref JointDrive drive, ref float currentVelocity, float weigth, Rigidbody rigid, ConfigurableJoint joint, float maximaRigidez, float Time, float damperMod, float deltatime)
			{
				maximaRigidez *= weigth * rigid.mass;
				float positionSpring = Mathf.SmoothDamp(drive.positionSpring, maximaRigidez, ref currentVelocity, Time, float.PositiveInfinity, deltatime);
				drive.positionSpring = positionSpring;
				drive.positionDamper = drive.positionSpring * damperMod;
				return drive.positionSpring >= maximaRigidez;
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

		public float maximoSping = 10000000f;

		public float maximoAngularSpring = 1000000f;

		[Tooltip("tiempo para q driver sea maximo")]
		public float inTime = 1.25f;

		[Tooltip("tiempo para q driver sea zero, al terminar")]
		public float outTime = 2f;

		private IIKUpdater m_updater;

		private Animator m_Animator;

		private PuppetMaster m_PuppetMaster;

		protected override int cantidadDeEstados => typeof(TipoDeAtaduraDePuppet).GetEnumCount();

		private event Action<AtadurasDePuppetController> afterFirstPassOfFirstLayer;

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
			m_updater.onSingleIKUpdatedPass3 += M_updater_onSingleIKUpdatedPass3;
		}

		protected sealed override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_updater != null)
			{
				m_updater.onAllIKsUpdated -= m_updater_updated;
				m_updater.onSingleIKUpdatedPass3 += M_updater_onSingleIKUpdatedPass3;
			}
			DetenerOrdenes();
		}

		private void m_updater_updated(IIKUpdater obj)
		{
			ActualizarControlladorManualmente(isFixedStep: false);
		}

		private void M_updater_onSingleIKUpdatedPass3(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (IKEventData.layer == 0 && PassEventData.index == 0)
			{
				this.afterFirstPassOfFirstLayer?.Invoke(this);
			}
		}

		public void Apoyar(TipoDeAtaduraDePuppet tipo, float weigth, Muscle AtarA = null)
		{
			Apoyar(tipo, weigth, null, null, AtarA);
		}

		public void Apoyar(TipoDeAtaduraDePuppet tipo, float weigth, Action<Orden> comenzadaCallBack, Action<Orden> terminadaCallBack, Muscle AtarA = null)
		{
			Orden revivida;
			if (OrdenAnuladaPorPrioridadBaja(ControllerPrioridadConfig.baja, tipo, out var ocupando))
			{
				ocupando.weigth = weigth;
				ocupando.atarAMuscle = AtarA;
			}
			else if (base.currentStado.TryDejarDeDetenerPrimerOrden(tipo, out revivida))
			{
				revivida.weigth = weigth;
				revivida.atarAMuscle = AtarA;
				ResusarOrden(revivida, -1f, -1, comenzadaCallBack, terminadaCallBack);
			}
			else
			{
				Orden nuevaOrden = new Orden(weigth, tipo, lockOnSpringMax: false, angularLockOnSpringMax: false, comenzadaCallBack, terminadaCallBack, AtarA);
				Inyectar(nuevaOrden, interrumpirOrdenAbrutamente: true);
			}
		}

		public bool Apoyando(TipoDeAtaduraDePuppet tipo)
		{
			return !TipoDeOrdenEstaLibre(tipo);
		}

		public bool Apoyando(HumanBodyBones humanBodyBones)
		{
			if (TryParseHumanBodyBonesToTipo(humanBodyBones, out var tipo))
			{
				return Apoyando(tipo);
			}
			return false;
		}

		public bool TryParseHumanBodyBonesToTipo(HumanBodyBones humanBodyBones, out TipoDeAtaduraDePuppet tipo)
		{
			switch (humanBodyBones)
			{
			case HumanBodyBones.LeftUpperArm:
				tipo = TipoDeAtaduraDePuppet.hombroL;
				break;
			case HumanBodyBones.RightUpperArm:
				tipo = TipoDeAtaduraDePuppet.hombroR;
				break;
			case HumanBodyBones.LeftLowerArm:
				tipo = TipoDeAtaduraDePuppet.codoL;
				break;
			case HumanBodyBones.RightLowerArm:
				tipo = TipoDeAtaduraDePuppet.codoR;
				break;
			case HumanBodyBones.LeftHand:
				tipo = TipoDeAtaduraDePuppet.manoL;
				break;
			case HumanBodyBones.RightHand:
				tipo = TipoDeAtaduraDePuppet.manoR;
				break;
			case HumanBodyBones.LeftUpperLeg:
				tipo = TipoDeAtaduraDePuppet.caderaL;
				break;
			case HumanBodyBones.RightUpperLeg:
				tipo = TipoDeAtaduraDePuppet.caderaR;
				break;
			case HumanBodyBones.LeftLowerLeg:
				tipo = TipoDeAtaduraDePuppet.rodillaL;
				break;
			case HumanBodyBones.RightLowerLeg:
				tipo = TipoDeAtaduraDePuppet.rodillaR;
				break;
			case HumanBodyBones.LeftFoot:
				tipo = TipoDeAtaduraDePuppet.pieL;
				break;
			case HumanBodyBones.RightFoot:
				tipo = TipoDeAtaduraDePuppet.pieR;
				break;
			default:
				tipo = TipoDeAtaduraDePuppet.hombroL;
				return false;
			}
			return true;
		}

		public HumanBodyBones ParseTipoIdToHumanBodyBones(TipoDeAtaduraDePuppet tipoId)
		{
			return tipoId switch
			{
				TipoDeAtaduraDePuppet.hombroL => HumanBodyBones.LeftUpperArm, 
				TipoDeAtaduraDePuppet.hombroR => HumanBodyBones.RightUpperArm, 
				TipoDeAtaduraDePuppet.codoL => HumanBodyBones.LeftLowerArm, 
				TipoDeAtaduraDePuppet.codoR => HumanBodyBones.RightLowerArm, 
				TipoDeAtaduraDePuppet.manoL => HumanBodyBones.LeftHand, 
				TipoDeAtaduraDePuppet.manoR => HumanBodyBones.RightHand, 
				TipoDeAtaduraDePuppet.caderaL => HumanBodyBones.LeftUpperLeg, 
				TipoDeAtaduraDePuppet.caderaR => HumanBodyBones.RightUpperLeg, 
				TipoDeAtaduraDePuppet.rodillaL => HumanBodyBones.LeftLowerLeg, 
				TipoDeAtaduraDePuppet.rodillaR => HumanBodyBones.RightLowerLeg, 
				TipoDeAtaduraDePuppet.pieL => HumanBodyBones.LeftFoot, 
				TipoDeAtaduraDePuppet.pieR => HumanBodyBones.RightFoot, 
				_ => throw new ArgumentOutOfRangeException(tipoId.ToString()), 
			};
		}

		public Transform ParseTipoIdToBone(TipoDeAtaduraDePuppet tipoId)
		{
			HumanBodyBones humanBoneId = ParseTipoIdToHumanBodyBones(tipoId);
			return m_Animator.GetBoneTransform(humanBoneId);
		}

		public override TipoDeAtaduraDePuppet ParseIndexToTipoId(int index)
		{
			return (TipoDeAtaduraDePuppet)index;
		}

		public override int ParseTipoIdToindex(TipoDeAtaduraDePuppet tipoId)
		{
			return (int)tipoId;
		}

		protected override AtadurasDePuppetController ObtenerUpdateData()
		{
			return this;
		}

		public bool CanCreateAtaduras()
		{
			if (m_PuppetMaster.isActiveAndEnabled && !m_PuppetMaster.isBlending && m_PuppetMaster.state == PuppetMaster.State.Alive)
			{
				return m_PuppetMaster.mode == PuppetMaster.Mode.Active;
			}
			return false;
		}

		public static FullBodyBipedEffector TipoAEffector(TipoDeAtaduraDePuppet tipo, out bool esExtencion)
		{
			esExtencion = false;
			switch (tipo)
			{
			case TipoDeAtaduraDePuppet.hombroL:
				return FullBodyBipedEffector.LeftShoulder;
			case TipoDeAtaduraDePuppet.hombroR:
				return FullBodyBipedEffector.RightShoulder;
			case TipoDeAtaduraDePuppet.codoL:
				esExtencion = true;
				return FullBodyBipedEffector.LeftHand;
			case TipoDeAtaduraDePuppet.manoL:
				return FullBodyBipedEffector.LeftHand;
			case TipoDeAtaduraDePuppet.codoR:
				esExtencion = true;
				return FullBodyBipedEffector.RightHand;
			case TipoDeAtaduraDePuppet.manoR:
				return FullBodyBipedEffector.RightHand;
			case TipoDeAtaduraDePuppet.caderaL:
				return FullBodyBipedEffector.LeftThigh;
			case TipoDeAtaduraDePuppet.caderaR:
				return FullBodyBipedEffector.RightThigh;
			case TipoDeAtaduraDePuppet.rodillaL:
				esExtencion = true;
				return FullBodyBipedEffector.LeftFoot;
			case TipoDeAtaduraDePuppet.pieL:
				return FullBodyBipedEffector.LeftFoot;
			case TipoDeAtaduraDePuppet.rodillaR:
				esExtencion = true;
				return FullBodyBipedEffector.RightFoot;
			case TipoDeAtaduraDePuppet.pieR:
				return FullBodyBipedEffector.RightFoot;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}
	}
}
