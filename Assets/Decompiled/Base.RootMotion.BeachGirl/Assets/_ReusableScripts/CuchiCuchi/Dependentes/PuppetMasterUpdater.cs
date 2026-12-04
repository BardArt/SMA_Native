using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using RootMotion.Dynamics.TavoRootMotion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes
{
	[RequireComponent(typeof(PuppetMaster))]
	public class PuppetMasterUpdater : AplicableBehaviour, IPuppetUpdater, IJustPuppetEvents
	{
		[SerializeField]
		protected GlobalUpdater.UpdateType fixedUpdateOrder = GlobalUpdater.UpdateType.fixedUpdateOnPupetMaster;

		[SerializeField]
		protected GlobalUpdater.UpdateType updateOrder = GlobalUpdater.UpdateType.updateOnPupetMaster;

		[SerializeField]
		protected GlobalUpdater.UpdateType lateUpdateOrder = GlobalUpdater.UpdateType.lateUpdateOnPupetMaster;

		public bool update = true;

		public bool fixedUpdate = true;

		public bool lateUpdate = true;

		public bool debug;

		private PuppetMaster m_PuppetMaster;

		public override int updateEvent1Index => (int)updateOrder;

		public override int updateEvent2Index => (int)fixedUpdateOrder;

		public override int updateEvent3Index => (int)lateUpdateOrder;

		public PuppetMaster puppet => m_PuppetMaster;

		public override string aplicarButtonString => "Re-asignar bones a musculos";

		protected override bool soloEnRunTime => false;

		public event Action beforeFixedUpdate;

		public event Action afterFixedUpdate;

		public event Action beforeUpdate;

		public event Action afterUpdate;

		public event Action beforeLateUpdate;

		public event Action afterLateUpdate;

		private event Action<PuppetMasterUpdater, PuppetMaster> justFixedUpdating;

		private event Action<PuppetMasterUpdater, PuppetMaster> justFixedUpdated;

		private event Action<PuppetMasterUpdater, PuppetMaster> justYieldFixedUpdating;

		private event Action<PuppetMasterUpdater, PuppetMaster> justYieldFixedUpdated;

		private event Action<PuppetMasterUpdater, PuppetMaster> justUpdating;

		private event Action<PuppetMasterUpdater, PuppetMaster> justUpdated;

		private event Action<PuppetMasterUpdater, PuppetMaster> justLateUpdating;

		private event Action<PuppetMasterUpdater, PuppetMaster> justLateUpdated;

		event Action<PuppetMasterUpdater, PuppetMaster> IJustPuppetEvents.justFixedUpdating
		{
			add
			{
				justFixedUpdating += value;
			}
			remove
			{
				justFixedUpdating -= value;
			}
		}

		event Action<PuppetMasterUpdater, PuppetMaster> IJustPuppetEvents.justFixedUpdated
		{
			add
			{
				justFixedUpdated += value;
			}
			remove
			{
				justFixedUpdated -= value;
			}
		}

		event Action<PuppetMasterUpdater, PuppetMaster> IJustPuppetEvents.justUpdating
		{
			add
			{
				justUpdating += value;
			}
			remove
			{
				justUpdating -= value;
			}
		}

		event Action<PuppetMasterUpdater, PuppetMaster> IJustPuppetEvents.justUpdated
		{
			add
			{
				justUpdated += value;
			}
			remove
			{
				justUpdated -= value;
			}
		}

		event Action<PuppetMasterUpdater, PuppetMaster> IJustPuppetEvents.justLateUpdating
		{
			add
			{
				justLateUpdating += value;
			}
			remove
			{
				justLateUpdating -= value;
			}
		}

		event Action<PuppetMasterUpdater, PuppetMaster> IJustPuppetEvents.justLateUpdated
		{
			add
			{
				justLateUpdated += value;
			}
			remove
			{
				justLateUpdated -= value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_PuppetMaster = GetComponent<PuppetMaster>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			ConfigurableJoint[] componentsInChildren = GetComponentsInChildren<ConfigurableJoint>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].projectionMode = JointProjectionMode.PositionAndRotation;
			}
		}

		public override void OnUpdateEvent1()
		{
			if (m_PuppetMaster.enabled && update)
			{
				this.beforeUpdate?.Invoke();
				if (debug)
				{
					MonoBehaviour.print("PuppetMaster Updating");
				}
				this.justUpdating?.Invoke(this, m_PuppetMaster);
				m_PuppetMaster.UpdatePuppet();
				this.justUpdated?.Invoke(this, m_PuppetMaster);
				this.afterUpdate?.Invoke();
			}
		}

		public override void OnUpdateEvent2()
		{
			if (m_PuppetMaster.enabled && fixedUpdate)
			{
				this.beforeFixedUpdate?.Invoke();
				if (debug)
				{
					MonoBehaviour.print("PuppetMaster FixedUpdating");
				}
				this.justFixedUpdating?.Invoke(this, m_PuppetMaster);
				m_PuppetMaster.FixedUpdatePuppet();
				this.justFixedUpdated?.Invoke(this, m_PuppetMaster);
				this.afterFixedUpdate?.Invoke();
			}
		}

		public override void OnUpdateEvent3()
		{
			if (m_PuppetMaster.enabled && lateUpdate)
			{
				this.beforeLateUpdate?.Invoke();
				if (debug)
				{
					MonoBehaviour.print("PuppetMaster LateUpdating");
				}
				this.justLateUpdating?.Invoke(this, m_PuppetMaster);
				m_PuppetMaster.LateUpdatePuppet();
				this.justLateUpdated?.Invoke(this, m_PuppetMaster);
				if (debug)
				{
					MonoBehaviour.print("PuppetMaster LateUpdated");
				}
				this.afterLateUpdate?.Invoke();
			}
		}

		public void ReAsignarBonesAMusculos()
		{
			PuppetMaster component = GetComponent<PuppetMaster>();
			component.targetAnimator = null;
			component.targetRoot = null;
			Muscle[] muscles = component.muscles;
			Animator componentInChildren = base.transform.parent.GetComponentInChildren<Animator>();
			Muscle[] array = muscles;
			foreach (Muscle muscle in array)
			{
				muscle.target = componentInChildren.transform.FindDeepChild(muscle.joint.name);
				if (muscle.target == null)
				{
					Debug.LogError("No se encontro bone con nombre " + muscle.joint.name, this);
				}
			}
		}

		public void AlinearMusculos()
		{
			if (Application.isPlaying)
			{
				throw new NotSupportedException();
			}
			Muscle[] muscles = GetComponent<PuppetMaster>().muscles;
			foreach (Muscle muscle in muscles)
			{
				muscle.joint.transform.SetPositionAndRotation(muscle.target.position, muscle.target.rotation);
			}
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			ReAsignarBonesAMusculos();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				playTimeVisible = false,
				text = "Re-AlinearMusculos"
			};
		}

		protected override void OnAplicar2()
		{
			AlinearMusculos();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "Update Muscles Colliders"
			};
		}

		protected override void OnAplicar3()
		{
			if (m_PuppetMaster == null)
			{
				return;
			}
			Muscle[] muscles = m_PuppetMaster.muscles;
			foreach (Muscle muscle in muscles)
			{
				IMuscleCollidersUpdater component = muscle.rigidbody.GetComponent<IMuscleCollidersUpdater>();
				if (component != null)
				{
					component.UpdateColliders();
				}
				else
				{
					muscle.UpdateColliders();
				}
			}
			m_PuppetMaster.UpdateInternalCollisons();
		}

		void IPuppetUpdater.Update()
		{
		}

		void IPuppetUpdater.FixedUpdate()
		{
		}

		void IPuppetUpdater.LateUpdate()
		{
		}
	}
}
