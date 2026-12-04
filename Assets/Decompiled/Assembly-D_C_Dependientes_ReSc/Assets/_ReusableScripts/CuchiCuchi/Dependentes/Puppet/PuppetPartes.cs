using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	public class PuppetPartes : CustomUpdatedMonobehaviourBase, IPuppetConPartes, IComponentStartable
	{
		[Serializable]
		public class PartesDePuppetWraper : PartesDePuppet<PuppetPart>
		{
		}

		public bool estimulables = true;

		public bool estimulablesHands = true;

		public bool administrarMateriales;

		private PuppetMaster m_puppet;

		private Animator m_animator;

		[ReadOnlyUI]
		[SerializeField]
		private PartesDePuppetWraper m_Partes = new PartesDePuppetWraper();

		private PartesDePuppet<IPuppetParte> m_PartesBase = new PartesDePuppet<IPuppetParte>();

		private static Dictionary<PuppetParte, HumanBodyBones> partesDelPupet = new Dictionary<PuppetParte, HumanBodyBones>
		{
			{
				PuppetParte.cadera,
				HumanBodyBones.Hips
			},
			{
				PuppetParte.spine1,
				HumanBodyBones.Spine
			},
			{
				PuppetParte.spine2,
				HumanBodyBones.Chest
			},
			{
				PuppetParte.head,
				HumanBodyBones.Head
			},
			{
				PuppetParte.brazoL,
				HumanBodyBones.LeftUpperArm
			},
			{
				PuppetParte.brazoR,
				HumanBodyBones.RightUpperArm
			},
			{
				PuppetParte.anteBrazoL,
				HumanBodyBones.LeftLowerArm
			},
			{
				PuppetParte.anteBrazoR,
				HumanBodyBones.RightLowerArm
			},
			{
				PuppetParte.manoL,
				HumanBodyBones.LeftHand
			},
			{
				PuppetParte.manoR,
				HumanBodyBones.RightHand
			},
			{
				PuppetParte.piernaL,
				HumanBodyBones.LeftUpperLeg
			},
			{
				PuppetParte.piernaR,
				HumanBodyBones.RightUpperLeg
			},
			{
				PuppetParte.canillaL,
				HumanBodyBones.LeftLowerLeg
			},
			{
				PuppetParte.canillaR,
				HumanBodyBones.RightLowerLeg
			},
			{
				PuppetParte.pieL,
				HumanBodyBones.LeftFoot
			},
			{
				PuppetParte.pieR,
				HumanBodyBones.RightFoot
			},
			{
				PuppetParte.neck,
				HumanBodyBones.Neck
			},
			{
				PuppetParte.hombroL,
				HumanBodyBones.LeftShoulder
			},
			{
				PuppetParte.hombroR,
				HumanBodyBones.RightShoulder
			}
		};

		public PartesDePuppet<PuppetPart> partes => m_Partes;

		public PartesDePuppet<IPuppetParte> partesDePuppet => m_PartesBase;

		public event Action afterPartsCreated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_puppet = GetComponentInChildren<PuppetMaster>();
			m_animator = GetComponentInChildren<Animator>();
			if (m_animator == null)
			{
				throw new ArgumentNullException("m_animator", "m_animator null reference.");
			}
			if (m_puppet == null)
			{
				throw new ArgumentNullException("m_puppet", "m_puppet null reference.");
			}
			SetManualStart();
			PuppetMaster puppet = m_puppet;
			puppet.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Combine(puppet.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPuppetInit));
		}

		private void OnPuppetInit()
		{
			if (estimulables && this.GetComponentEnRoot<MaleChar>() != null)
			{
				throw new NotSupportedException("Seguro se necesita el overhead?");
			}
			PuppetMaster puppet = m_puppet;
			puppet.OnPostInitiate = (PuppetMaster.UpdateDelegate)Delegate.Remove(puppet.OnPostInitiate, new PuppetMaster.UpdateDelegate(OnPuppetInit));
			m_PartesBase.cadera = (m_Partes.cadera = CreatePart(PuppetParte.cadera, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.spine1 = (m_Partes.spine1 = CreatePart(PuppetParte.spine1, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.spine2 = (m_Partes.spine2 = CreatePart(PuppetParte.spine2, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.head = (m_Partes.head = CreatePart(PuppetParte.head, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.brazoL = (m_Partes.brazoL = CreatePart(PuppetParte.brazoL, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.brazoR = (m_Partes.brazoR = CreatePart(PuppetParte.brazoR, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.anteBrazoL = (m_Partes.anteBrazoL = CreatePart(PuppetParte.anteBrazoL, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.anteBrazoR = (m_Partes.anteBrazoR = CreatePart(PuppetParte.anteBrazoR, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.manoL = (m_Partes.manoL = CreatePart(PuppetParte.manoL, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.manoR = (m_Partes.manoR = CreatePart(PuppetParte.manoR, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.piernaL = (m_Partes.piernaL = CreatePart(PuppetParte.piernaL, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.piernaR = (m_Partes.piernaR = CreatePart(PuppetParte.piernaR, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.canillaL = (m_Partes.canillaL = CreatePart(PuppetParte.canillaL, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.canillaR = (m_Partes.canillaR = CreatePart(PuppetParte.canillaR, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.pieL = (m_Partes.pieL = CreatePart(PuppetParte.pieL, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.pieR = (m_Partes.pieR = CreatePart(PuppetParte.pieR, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.neck = (m_Partes.neck = CreatePart(PuppetParte.neck, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.hombroL = (m_Partes.hombroL = CreatePart(PuppetParte.hombroL, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			m_PartesBase.hombroR = (m_Partes.hombroR = CreatePart(PuppetParte.hombroR, m_puppet, m_animator, delegate(PuppetPart p)
			{
				m_Partes.list.Add(p);
				m_PartesBase.list.Add(p);
			}));
			InitPart(m_Partes.cadera, PuppetParte.cadera, Side.none, estimulables);
			InitPart(m_Partes.spine1, PuppetParte.spine1, Side.none, estimulables);
			InitPart(m_Partes.spine2, PuppetParte.spine2, Side.none, estimulables);
			InitPart(m_Partes.head, PuppetParte.head, Side.none, estimulables);
			InitPart(m_Partes.brazoL, PuppetParte.brazoL, Side.L, estimulables);
			InitPart(m_Partes.brazoR, PuppetParte.brazoR, Side.R, estimulables);
			InitPart(m_Partes.anteBrazoL, PuppetParte.anteBrazoL, Side.L, estimulables);
			InitPart(m_Partes.anteBrazoR, PuppetParte.anteBrazoR, Side.R, estimulables);
			InitPart(m_Partes.manoL, PuppetParte.manoL, Side.L, estimulablesHands);
			InitPart(m_Partes.manoR, PuppetParte.manoR, Side.R, estimulablesHands);
			InitPart(m_Partes.piernaL, PuppetParte.piernaL, Side.L, estimulables);
			InitPart(m_Partes.piernaR, PuppetParte.piernaR, Side.R, estimulables);
			InitPart(m_Partes.canillaL, PuppetParte.canillaL, Side.L, estimulables);
			InitPart(m_Partes.canillaR, PuppetParte.canillaR, Side.R, estimulables);
			InitPart(m_Partes.pieL, PuppetParte.pieL, Side.L, estimulables);
			InitPart(m_Partes.pieR, PuppetParte.pieR, Side.R, estimulables);
			InitPart(m_Partes.neck, PuppetParte.neck, Side.none, estimulables);
			InitPart(m_Partes.hombroL, PuppetParte.hombroL, Side.L, estimulables);
			InitPart(m_Partes.hombroR, PuppetParte.hombroR, Side.R, estimulables);
			this.afterPartsCreated?.Invoke();
			ManualStart();
		}

		private static PuppetPart CreatePart(PuppetParte p, PuppetMaster puppet, Animator animator, Action<PuppetPart> onCreated)
		{
			Muscle muscle = puppet.GetMuscle(animator, partesDelPupet[p]);
			if (muscle == null)
			{
				return null;
			}
			PuppetPart componentNotNull = muscle.rigidbody.GetComponentNotNull<PuppetPart>();
			onCreated?.Invoke(componentNotNull);
			return componentNotNull;
		}

		private void InitPart(PuppetPart part, PuppetParte p, Side side, bool estimulable)
		{
			if (!(part == null))
			{
				Muscle muscle = m_puppet.GetMuscle(m_animator, partesDelPupet[p]);
				part.Init(p, muscle, side, administrarMateriales, estimulable);
			}
		}
	}
}
