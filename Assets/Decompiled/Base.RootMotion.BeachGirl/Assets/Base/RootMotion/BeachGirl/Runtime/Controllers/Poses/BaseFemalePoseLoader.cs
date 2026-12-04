using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.ControllerPoses;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Poses
{
	public abstract class BaseFemalePoseLoader : FemaleAnimController
	{
		[Serializable]
		public class AtadurasJoints : IDisposable
		{
			private static Rigidbody m_dummy;

			public ConfigurableJoint hips;

			public ConfigurableJoint manoR;

			public ConfigurableJoint manoL;

			public ConfigurableJoint canillaR;

			public ConfigurableJoint canillaL;

			public ConfigurableJoint pieR;

			public ConfigurableJoint pieL;

			private bool isInvoking;

			private bool invokeAborted;

			public static Rigidbody dummy
			{
				get
				{
					if (m_dummy == null)
					{
						GameObject gameObject = new GameObject("dummy_AtadurasDePose");
						gameObject.transform.position = Vector3.forward * 1000f;
						m_dummy = gameObject.AddComponent<Rigidbody>();
						m_dummy.isKinematic = true;
					}
					return m_dummy;
				}
			}

			private void LoadInvoke(PuppetMaster puppet, Animator animator, ConfiguracionDePoscionSexual.Ataduras ataduras)
			{
				isInvoking = true;
				GlobalUpdater.instancia.Invokar(delegate
				{
					if (!invokeAborted)
					{
						SetConfig(hips, ataduras.hips);
						SetConfig(manoR, ataduras.manoR);
						SetConfig(manoL, ataduras.manoL);
						SetConfig(canillaR, ataduras.canillaR);
						SetConfig(canillaL, ataduras.canillaL);
						SetConfig(pieR, ataduras.pieR);
						SetConfig(pieL, ataduras.pieL);
						isInvoking = false;
					}
				}, ataduras.delay);
			}

			public void Load(PuppetMaster puppet, Animator animator, ConfiguracionDePoscionSexual.Ataduras ataduras)
			{
				invokeAborted = false;
				if (ataduras.hips != TipoDeAtadura.None)
				{
					Load(ref hips, puppet, animator, HumanBodyBones.Hips, ataduras.hips);
				}
				if (ataduras.manoR != TipoDeAtadura.None)
				{
					Load(ref manoR, puppet, animator, HumanBodyBones.RightHand, ataduras.manoR);
				}
				if (ataduras.manoL != TipoDeAtadura.None)
				{
					Load(ref manoL, puppet, animator, HumanBodyBones.LeftHand, ataduras.manoL);
				}
				if (ataduras.canillaR != TipoDeAtadura.None)
				{
					Load(ref canillaR, puppet, animator, HumanBodyBones.RightLowerLeg, ataduras.canillaR);
				}
				if (ataduras.canillaL != TipoDeAtadura.None)
				{
					Load(ref canillaL, puppet, animator, HumanBodyBones.LeftLowerLeg, ataduras.canillaL);
				}
				if (ataduras.pieR != TipoDeAtadura.None)
				{
					Load(ref pieR, puppet, animator, HumanBodyBones.RightFoot, ataduras.pieR);
				}
				if (ataduras.pieL != TipoDeAtadura.None)
				{
					Load(ref pieL, puppet, animator, HumanBodyBones.LeftFoot, ataduras.pieL);
				}
				LoadInvoke(puppet, animator, ataduras);
			}

			public void Load(ref ConfigurableJoint joint, PuppetMaster puppet, Animator animator, HumanBodyBones boneEnum, TipoDeAtadura tipo)
			{
				if (joint != null)
				{
					throw new InvalidOperationException();
				}
				Muscle muscle = puppet.GetMuscle(animator, boneEnum);
				joint = CrearJoint(muscle.rigidbody, tipo);
			}

			private static void SetConfig(ConfigurableJoint joint, TipoDeAtadura tipo)
			{
				if (!(joint == null))
				{
					switch (tipo)
					{
					case TipoDeAtadura._fixed:
						joint.xMotion = ConfigurableJointMotion.Locked;
						joint.yMotion = ConfigurableJointMotion.Locked;
						joint.zMotion = ConfigurableJointMotion.Locked;
						joint.angularXMotion = ConfigurableJointMotion.Locked;
						joint.angularYMotion = ConfigurableJointMotion.Locked;
						joint.angularZMotion = ConfigurableJointMotion.Locked;
						break;
					case TipoDeAtadura.fixedPosition:
						joint.xMotion = ConfigurableJointMotion.Locked;
						joint.yMotion = ConfigurableJointMotion.Locked;
						joint.zMotion = ConfigurableJointMotion.Locked;
						break;
					case TipoDeAtadura.fixedForward:
						joint.zMotion = ConfigurableJointMotion.Locked;
						break;
					case TipoDeAtadura.fixedUpwards:
						joint.yMotion = ConfigurableJointMotion.Locked;
						break;
					default:
						throw new ArgumentOutOfRangeException(tipo.ToString());
					}
					joint.connectedBody = null;
				}
			}

			private static ConfigurableJoint CrearJoint(Rigidbody owner, TipoDeAtadura tipo)
			{
				if (tipo == TipoDeAtadura.None)
				{
					throw new InvalidOperationException();
				}
				ConfigurableJoint configurableJoint = owner.gameObject.AddComponent<ConfigurableJoint>();
				configurableJoint.angularXMotion = ConfigurableJointMotion.Free;
				configurableJoint.angularYMotion = ConfigurableJointMotion.Free;
				configurableJoint.angularZMotion = ConfigurableJointMotion.Free;
				configurableJoint.xMotion = ConfigurableJointMotion.Free;
				configurableJoint.yMotion = ConfigurableJointMotion.Free;
				configurableJoint.zMotion = ConfigurableJointMotion.Free;
				configurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
				configurableJoint.connectedBody = dummy;
				return configurableJoint;
			}

			public void Clear()
			{
				invokeAborted = true;
				Clear(ref hips);
				Clear(ref manoR);
				Clear(ref manoL);
				Clear(ref canillaR);
				Clear(ref canillaL);
				Clear(ref pieR);
				Clear(ref pieL);
			}

			private void Clear(ref ConfigurableJoint joint)
			{
				if ((bool)joint)
				{
					UnityEngine.Object.Destroy(joint);
				}
				joint = null;
			}

			public void Dispose()
			{
				if ((bool)m_dummy)
				{
					UnityEngine.Object.Destroy(m_dummy.gameObject);
				}
			}
		}

		[Serializable]
		public class AtadurasConControllador
		{
			[SerializeField]
			[ReadOnlyUI]
			private List<TipoDeAtaduraDePuppet> m_atandoAnim = new List<TipoDeAtaduraDePuppet>();

			[SerializeField]
			[ReadOnlyUI]
			private List<TipoDeAtaduraDePuppet> m_ignorandoAnim = new List<TipoDeAtaduraDePuppet>();

			[SerializeField]
			[ReadOnlyUI]
			private List<TipoDeMuscleAlQueSePuedeAtar> m_atandoPuppet = new List<TipoDeMuscleAlQueSePuedeAtar>();

			private bool m_isInvokingToAnim;

			private bool invokeToAnimAborted;

			private bool m_isInvokingToPuppet;

			private bool invokeToPuppetAborted;

			public bool isInvokingToAnim => m_isInvokingToAnim;

			public bool isInvokingToPuppet => m_isInvokingToPuppet;

			public void Load(IAtadurasDePuppetAI controllador, ConfiguracionDePoscionSexual.AtadurasAAnimacionV2 ataduras)
			{
				invokeToAnimAborted = false;
				LoadInvoke(controllador, ataduras);
			}

			private void LoadInvoke(IAtadurasDePuppetAI controllador, ConfiguracionDePoscionSexual.AtadurasAAnimacionV2 ataduras)
			{
				m_isInvokingToAnim = true;
				GlobalUpdater.instancia.Invokar(delegate
				{
					if (!invokeToAnimAborted)
					{
						if (ataduras.hipsR.activar)
						{
							Load(controllador, ataduras.hipsR, TipoDeAtaduraDePuppet.caderaR);
						}
						if (ataduras.hipsL.activar)
						{
							Load(controllador, ataduras.hipsL, TipoDeAtaduraDePuppet.caderaL);
						}
						if (ataduras.manoR.activar)
						{
							Load(controllador, ataduras.manoR, TipoDeAtaduraDePuppet.manoR);
						}
						if (ataduras.manoL.activar)
						{
							Load(controllador, ataduras.manoL, TipoDeAtaduraDePuppet.manoL);
						}
						if (ataduras.pieR.activar)
						{
							Load(controllador, ataduras.pieR, TipoDeAtaduraDePuppet.pieR);
						}
						if (ataduras.pieL.activar)
						{
							Load(controllador, ataduras.pieL, TipoDeAtaduraDePuppet.pieL);
						}
						if (ataduras.rodillaR.activar)
						{
							Load(controllador, ataduras.rodillaR, TipoDeAtaduraDePuppet.rodillaR);
						}
						if (ataduras.rodillaL.activar)
						{
							Load(controllador, ataduras.rodillaL, TipoDeAtaduraDePuppet.rodillaL);
						}
						if (ataduras.hipsR.ignorar)
						{
							Ignorar(controllador, ataduras.hipsR, TipoDeAtaduraDePuppet.caderaR);
						}
						if (ataduras.hipsL.ignorar)
						{
							Ignorar(controllador, ataduras.hipsL, TipoDeAtaduraDePuppet.caderaL);
						}
						if (ataduras.manoR.ignorar)
						{
							Ignorar(controllador, ataduras.manoR, TipoDeAtaduraDePuppet.manoR);
						}
						if (ataduras.manoL.ignorar)
						{
							Ignorar(controllador, ataduras.manoL, TipoDeAtaduraDePuppet.manoL);
						}
						if (ataduras.pieR.ignorar)
						{
							Ignorar(controllador, ataduras.pieR, TipoDeAtaduraDePuppet.pieR);
						}
						if (ataduras.pieL.ignorar)
						{
							Ignorar(controllador, ataduras.pieL, TipoDeAtaduraDePuppet.pieL);
						}
						if (ataduras.rodillaR.ignorar)
						{
							Ignorar(controllador, ataduras.rodillaR, TipoDeAtaduraDePuppet.rodillaR);
						}
						if (ataduras.rodillaL.ignorar)
						{
							Ignorar(controllador, ataduras.rodillaL, TipoDeAtaduraDePuppet.rodillaL);
						}
						m_isInvokingToAnim = false;
					}
				}, ataduras.delay);
			}

			public void Load(IAtadurasDePuppetAI controllador, ConfiguracionDePoscionSexual.AtadurasAAnimacionV2.AtaduraAAnimacion ConfigAta, TipoDeAtaduraDePuppet tipo)
			{
				m_atandoAnim.Add(tipo);
				controllador.Forzar(tipo, ConfigAta.weight);
			}

			public void Ignorar(IAtadurasDePuppetAI controllador, ConfiguracionDePoscionSexual.AtadurasAAnimacionV2.AtaduraAAnimacion ConfigAta, TipoDeAtaduraDePuppet tipo)
			{
				m_ignorandoAnim.Add(tipo);
				controllador.Ignorar(tipo);
			}

			public void ClearToAnim(IAtadurasDePuppetAI controllador)
			{
				invokeToAnimAborted = true;
				for (int i = 0; i < m_atandoAnim.Count; i++)
				{
					controllador.DejarDeForzar(m_atandoAnim[i]);
				}
				for (int j = 0; j < m_ignorandoAnim.Count; j++)
				{
					controllador.DejarDeIgnorar(m_ignorandoAnim[j]);
				}
			}

			[Obsolete("hace conflicto con interacciones segundarias", true)]
			public void Load(IAtadurasDePuppetAI controllador, ConfiguracionDePoscionSexual.AtadurasAMuscles ataduras)
			{
				invokeToPuppetAborted = false;
				LoadInvoke(controllador, ataduras);
			}

			[Obsolete("hace conflicto con interacciones segundarias", true)]
			private void LoadInvoke(IAtadurasDePuppetAI controllador, ConfiguracionDePoscionSexual.AtadurasAMuscles ataduras)
			{
				m_isInvokingToPuppet = true;
				GlobalUpdater.instancia.Invokar(delegate
				{
					if (!invokeToPuppetAborted)
					{
						if (ataduras.manoL.activar)
						{
							Load(controllador, TipoDeMuscleAlQueSePuedeAtar.HandL, ataduras.manoL.target);
						}
						if (ataduras.manoR.activar)
						{
							Load(controllador, TipoDeMuscleAlQueSePuedeAtar.HandR, ataduras.manoR.target);
						}
						m_isInvokingToPuppet = false;
					}
				}, ataduras.delay);
			}

			[Obsolete("hace conflicto con interacciones segundarias", true)]
			public void Load(IAtadurasDePuppetAI controllador, TipoDeMuscleAlQueSePuedeAtar from, TipoDeMuscleAlQueSePuedeAtar to)
			{
				m_atandoPuppet.Add(from);
				controllador.Forzar(from, to);
			}

			[Obsolete("hace conflicto con interacciones segundarias", true)]
			public void ClearToPuppet(IAtadurasDePuppetAI controllador)
			{
				invokeToPuppetAborted = true;
				for (int i = 0; i < m_atandoPuppet.Count; i++)
				{
					controllador.DejarDeForzar(m_atandoPuppet[i]);
				}
			}
		}

		public class Pose
		{
			[SerializeField]
			[ReadOnlyUI]
			private BaseFemalePoseLoader m_owner;

			[SerializeField]
			[ReadOnlyUI]
			private ConfiguracionDePoscionSexual m_config;

			[SerializeField]
			[ReadOnlyUI]
			private AtadurasJoints m_ataduras = new AtadurasJoints();

			[SerializeField]
			[ReadOnlyUI]
			private AtadurasConControllador m_atadurasDeControllador = new AtadurasConControllador();

			public bool isEmpty => config == null;

			public TipoDePose pose
			{
				get
				{
					if (isEmpty)
					{
						return TipoDePose.dePieRigida;
					}
					return config.pose;
				}
			}

			public ConfiguracionDePoscionSexual config => m_config;

			public Pose(BaseFemalePoseLoader owner, PuppetMaster puppet, IAtadurasDePuppetAI AtadurasDePuppet, Animator animator, TipoDePose pose, bool puppetModoPorAnimatorState)
			{
				if (puppet == null)
				{
					throw new ArgumentNullException("puppet", "puppet null reference.");
				}
				if (owner == null)
				{
					throw new ArgumentNullException("owner", "owner null reference.");
				}
				if (AtadurasDePuppet == null)
				{
					throw new ArgumentNullException("controlladorDeAtaduras", "controlladorDeAtaduras null reference.");
				}
				ConfiguracionDePoscionSexual configuracionDePoscionSexual = Singleton<FemalePosesConfigs>.instance.GetConfig(pose);
				if (configuracionDePoscionSexual == null)
				{
					throw new ArgumentNullException("config", "config null reference.");
				}
				m_owner = owner;
				configuracionDePoscionSexual.AplicarOnFemale(puppet, owner, puppetModoPorAnimatorState);
				SetConfig(configuracionDePoscionSexual);
				m_ataduras.Load(puppet, animator, configuracionDePoscionSexual.ataduras);
				m_atadurasDeControllador.Load(AtadurasDePuppet, configuracionDePoscionSexual.atadurasAAnimacionV2);
			}

			public void OnPose(IAtadurasDePuppetAI atadurasDePuppet)
			{
			}

			protected void SetConfig(ConfiguracionDePoscionSexual c)
			{
				m_config = c;
			}

			public void ClearPose(IAtadurasDePuppetAI AtadurasDePuppet)
			{
				LiberarAtaduras(AtadurasDePuppet);
			}

			public void LiberarAtaduras(IAtadurasDePuppetAI AtadurasDePuppet)
			{
				m_ataduras.Clear();
				m_atadurasDeControllador.ClearToAnim(AtadurasDePuppet);
			}
		}

		[Obsolete("", true)]
		public class Position
		{
		}

		protected IFemaleChar m_FemaleChar;

		protected PuppetMaster m_PuppetMaster;

		protected IAtadurasDePuppetAI m_AtadurasDePuppet;

		[NonSerialized]
		protected Pose m_current;

		public Pose current
		{
			get
			{
				if (m_current == null || m_current.isEmpty)
				{
					return null;
				}
				return m_current;
			}
		}

		public override ICharacter character => m_FemaleChar;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_FemaleChar = GetComponent<IFemaleChar>();
			m_PuppetMaster = GetComponentInChildren<PuppetMaster>();
			m_AtadurasDePuppet = this.GetComponentEnRoot<IAtadurasDePuppetAI>();
			if (m_PuppetMaster == null)
			{
				throw new ArgumentNullException("m_PuppetMaster", "m_PuppetMaster null reference.");
			}
			if (m_AtadurasDePuppet == null)
			{
				throw new ArgumentNullException("m_AtadurasDePuppet", "m_AtadurasDePuppet null reference.");
			}
			SetManualStart();
			m_FemaleChar.stared += M_FemaleChar_stared;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		protected sealed override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}

		private void M_FemaleChar_stared(object obj)
		{
			ManualStart();
			OnFemaleCharStared();
		}

		protected virtual void OnFemaleCharStared()
		{
		}

		public override void LiberarAtaduras()
		{
			if (m_current != null)
			{
				m_current.LiberarAtaduras(m_AtadurasDePuppet);
			}
		}
	}
}
