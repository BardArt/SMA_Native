using System;
using System.Collections;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.Globales.Updater;
using RootMotion.Dynamics;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Puppet
{
	[RequireComponent(typeof(ICharacterRoot))]
	public abstract class IKBeforePhysicsBase : CustomUpdatedMonobehaviourBase, IIKUpdater, IUserFullBodyBipedIK, IPhysicsIKJustUpdater
	{
		public bool debug;

		public bool fixTargetTransforms = true;

		public bool fixEffectorTargets = true;

		public const bool animatedPhysics = false;

		public const bool puedeAdministrarElAnimator = false;

		private bool m_lastAnimatedPhysics;

		[ReadOnlyUI]
		[SerializeField]
		private GlobalUpdater.UpdateType m_fixTargetTransforms_UpdateEvent;

		[ReadOnlyUI]
		[SerializeField]
		private GlobalUpdater.UpdateType m_IK_UpdateEvent;

		private ICharacterRoot m_root;

		private UpdateAutoId m_id;

		protected PuppetMasterUpdater m_puppetMasterUpdater;

		protected PuppetMaster m_puppetMaster;

		[SerializeField]
		[ReadOnlyUI]
		protected List<Poser> posers = new List<Poser>();

		private CoroutineCapsule updatingList;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_esPhysicsIK;

		[NonSerialized]
		private int currentIkID;

		[NonSerialized]
		private int currentIkLayer;

		[NonSerialized]
		private int currentIkIndexEnLayer;

		[NonSerialized]
		private int currentPassIndex;

		public sealed override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.lateUpdateActor;

		public sealed override GlobalUpdater.UpdateType? updateEvent2 => m_fixTargetTransforms_UpdateEvent;

		public sealed override GlobalUpdater.UpdateType? updateEvent3 => m_IK_UpdateEvent;

		public abstract FullBodyBipedIK userFullBodyBipedIK { get; }

		FullBodyBipedIK IUserFullBodyBipedIK.IK => userFullBodyBipedIK;

		public abstract int cantidadDeIKs { get; }

		public abstract int cantidadDeLayers { get; }

		public bool esPhysicsIK => m_esPhysicsIK;

		public int cantidadDeIKsActivos
		{
			get
			{
				int num = 0;
				IReadOnlyList<FullBodyBipedIK> readOnlyList = ObtenerAllFullBodyBipedIKSortedNonAlloc();
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					if (readOnlyList[i].solver.IKPositionWeight > 0f)
					{
						num++;
					}
				}
				return num;
			}
		}

		public bool physicsIKEnabled
		{
			get
			{
				if (m_puppetMaster == null)
				{
					return false;
				}
				switch (m_puppetMaster.mode)
				{
				case PuppetMaster.Mode.Active:
				case PuppetMaster.Mode.Kinematic:
					return true;
				case PuppetMaster.Mode.Disabled:
					return false;
				default:
					throw new ArgumentOutOfRangeException(m_puppetMaster.mode.ToString());
				}
			}
			set
			{
				if (m_puppetMaster == null)
				{
					return;
				}
				switch (m_puppetMaster.mode)
				{
				case PuppetMaster.Mode.Active:
				case PuppetMaster.Mode.Kinematic:
					if (!value)
					{
						m_puppetMaster.mode = PuppetMaster.Mode.Disabled;
					}
					break;
				case PuppetMaster.Mode.Disabled:
					if (value)
					{
						m_puppetMaster.mode = PuppetMaster.Mode.Kinematic;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(m_puppetMaster.mode.ToString());
				}
			}
		}

		public bool ikEnabled
		{
			get
			{
				IReadOnlyList<FullBodyBipedIK> readOnlyList = ObtenerAllFullBodyBipedIKSortedNonAlloc();
				if (readOnlyList == null)
				{
					return false;
				}
				for (int i = 0; i < readOnlyList.Count; i++)
				{
					if (readOnlyList[i].solver.IKPositionWeight > 0f)
					{
						return true;
					}
				}
				return false;
			}
			set
			{
				IReadOnlyList<FullBodyBipedIK> readOnlyList = ObtenerAllFullBodyBipedIKSortedNonAlloc();
				if (readOnlyList == null)
				{
					return;
				}
				if (value)
				{
					for (int i = 0; i < readOnlyList.Count; i++)
					{
						if (readOnlyList[i].solver.IKPositionWeight <= 0f)
						{
							readOnlyList[i].solver.IKPositionWeight = 1f;
						}
					}
				}
				else
				{
					for (int j = 0; j < readOnlyList.Count; j++)
					{
						readOnlyList[j].solver.IKPositionWeight = 0f;
					}
				}
			}
		}

		public IReadOnlyList<Component> sortedIKs => ObtenerAllFullBodyBipedIKSortedNonAlloc();

		public event Action<IIKUpdater> onFixingTransforms;

		public event Action<IIKUpdater> onFixedTransforms;

		[Obsolete("", true)]
		public event Action<IIKUpdater> iKsFixedTransforms;

		public event Action<IIKUpdater> onAllIKsUpdating;

		public event Action<IIKUpdater> onAllIKsUpdated;

		public event Action<IIKUpdater> onPhysicsIKUpdating;

		public event Action<IIKUpdater> onPhysicsIKUpdated;

		public event IIKUpdateEventoHandler onSingleIKUpdating;

		public event IIKUpdateEventoHandler onSingleIKUpdated;

		public event IIKPassEventoHandler onSingleIKUpdatingJustPass0;

		public event IIKPassEventoHandler onSingleIKUpdatingJustPass1;

		public event IIKPassEventoHandler onSingleIKUpdatingJustPass2;

		public event IIKPassEventoHandler onSingleIKUpdatingJustPass3;

		public event IIKPassEventoHandler onSingleIKUpdatingPass1;

		public event IIKPassEventoHandler onSingleIKUpdatingPass2;

		public event IIKPassEventoHandler onSingleIKUpdatingPass3;

		public event IIKPassEventoHandler onSingleIKUpdatedPass1;

		public event IIKPassEventoHandler onSingleIKUpdatedPass2;

		public event IIKPassEventoHandler onSingleIKUpdatedPass3;

		public event IIKPassEventoHandler onSingleIKUpdatedPostPasses;

		[Obsolete]
		public event Action<IIKUpdater> lookAtIKsBodyUpdating;

		[Obsolete]
		public event Action<IIKUpdater> lookAtIKsBodyUpdated;

		[Obsolete]
		public event Action<IIKUpdater> lookAtIKsHeadUpdating;

		[Obsolete]
		public event Action<IIKUpdater> lookAtIKsHeadUpdated;

		public event Action<IPhysicsIKJustUpdater> physicsIKJustUpdating;

		public event Action<IPhysicsIKJustUpdater> physicsIKJustUpdated;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_root = GetComponent<ICharacterRoot>();
			if (m_root == null)
			{
				throw new ArgumentNullException("m_root", "m_root null reference.");
			}
			m_puppetMaster = GetComponentInChildren<PuppetMaster>();
			if ((bool)m_puppetMaster)
			{
				m_puppetMasterUpdater = m_puppetMaster.GetComponentNotNull<PuppetMasterUpdater>();
			}
			m_esPhysicsIK = m_puppetMaster != null;
			IReadOnlyList<FullBodyBipedIK> readOnlyList = ObtenerAllFullBodyBipedIKSortedNonAlloc();
			if (readOnlyList == null)
			{
				return;
			}
			foreach (FullBodyBipedIK item in readOnlyList)
			{
				item.InitiateComponent();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			IReadOnlyList<FullBodyBipedIK> readOnlyList = ObtenerAllFullBodyBipedIKSortedNonAlloc();
			if (userFullBodyBipedIK != null && !((IList)readOnlyList).Contains(userFullBodyBipedIK))
			{
				throw new InvalidOperationException("la lista de iks debe contener user iks");
			}
			updatingList = new CoroutineCapsule(this);
			updatingList.Start(UpdateListAuto(UnityEngine.Random.Range(10f, 12.2f)));
			UpdateLists();
			UsarPuppet();
			if (m_puppetMaster != null)
			{
				m_puppetMaster.fixTargetTransforms = false;
			}
			m_lastAnimatedPhysics = false;
			UpdateIKUpdaterMetodo(m_lastAnimatedPhysics);
		}

		protected void UsarPuppet()
		{
			if (m_puppetMasterUpdater != null)
			{
				m_puppetMasterUpdater.beforeLateUpdate += M_puppetMasterUpdater_beforeLateUpdate;
				m_puppetMasterUpdater.afterLateUpdate += M_puppetMasterUpdater_afterLateUpdate;
			}
		}

		public sealed override void OnUpdateEvent1()
		{
			if (m_puppetMaster != null)
			{
				m_puppetMaster.fixTargetTransforms = false;
			}
			if (m_lastAnimatedPhysics)
			{
				m_lastAnimatedPhysics = false;
				UpdateIKUpdaterMetodo(m_lastAnimatedPhysics);
			}
		}

		public sealed override void OnUpdateEvent2()
		{
			IReadOnlyList<FullBodyBipedIK> readOnlyList = ObtenerAllFullBodyBipedIKSortedNonAlloc();
			if (readOnlyList != null)
			{
				for (int i = 1; i < readOnlyList.Count; i++)
				{
					readOnlyList[i].fixTransforms = false;
				}
				readOnlyList[0].fixTransforms = fixTargetTransforms;
			}
			if (fixTargetTransforms)
			{
				FixIkTransforms();
			}
			if (m_puppetMaster != null && m_puppetMaster.isActive)
			{
				m_puppetMaster.fixTargetTransforms = fixTargetTransforms;
				m_puppetMaster.FixTargetTransformsTValle();
				m_puppetMaster.fixTargetTransforms = false;
			}
		}

		public override void OnUpdateEvent3()
		{
			UpdateIks();
		}

		private void M_puppetMasterUpdater_beforeLateUpdate()
		{
			if (base.isActiveAndEnabled)
			{
				this.onPhysicsIKUpdating?.Invoke(this);
				this.physicsIKJustUpdating?.Invoke(this);
			}
		}

		private void M_puppetMasterUpdater_afterLateUpdate()
		{
			if (base.isActiveAndEnabled)
			{
				this.physicsIKJustUpdated?.Invoke(this);
				this.onPhysicsIKUpdated?.Invoke(this);
			}
		}

		private void UpdateIKUpdaterMetodo(bool animatedPhysics)
		{
			if (animatedPhysics)
			{
				m_IK_UpdateEvent = GlobalUpdater.UpdateType.fixedUpdateOnFinalIK;
				m_fixTargetTransforms_UpdateEvent = GlobalUpdater.UpdateType.fixedFixBonesTransforms;
			}
			else
			{
				m_IK_UpdateEvent = GlobalUpdater.UpdateType.lateUpdateOnFinalIK;
				m_fixTargetTransforms_UpdateEvent = GlobalUpdater.UpdateType.fixBonesTransforms;
			}
			ReSubscribeToGlobalUpdater();
		}

		private IEnumerator UpdateListAuto(float time)
		{
			yield return new WaitForSeconds(time * 0.2f);
			UpdateLists();
			WaitForSeconds y = new WaitForSeconds(time);
			while (true)
			{
				yield return y;
				UpdateLists();
			}
		}

		public void UpdateLists()
		{
			posers.Clear();
			m_root.GetComponentsInChildren(includeInactive: true, posers);
		}

		public abstract void SwitchLayerIks(int layer);

		public abstract FullBodyBipedIK ObtenerFullBodyBipedIKDeID(int ID);

		[Obsolete("", true)]
		public abstract FullBodyBipedIK ObtenerFullBodyBipedIKLayer(int layer);

		public abstract IReadOnlyList<Component> SortedIKsDeLayer(int layer);

		public abstract int LayerDeIK(Component IK);

		public int InvertLayerDeIK(Component IK)
		{
			int num = LayerDeIK(IK);
			if (num < 0)
			{
				return num;
			}
			return cantidadDeLayers - 1 - num;
		}

		public abstract int IndexEnLayerDeIK(Component IK, out bool ultimoDeLayer);

		protected abstract IReadOnlyList<FullBodyBipedIK> ObtenerAllFullBodyBipedIKSortedNonAlloc();

		public abstract int IDDeIK(Component IK);

		[Obsolete("", true)]
		public int InvertIDDeIK(Component IK)
		{
			int num = IDDeIK(IK);
			if (num < 0)
			{
				return num;
			}
			return cantidadDeIKs - 1 - num;
		}

		public abstract int CantidadDePasadasDeIK(int ID);

		public int CantidadDePasadasDeIK(Component IK)
		{
			return CantidadDePasadasDeIK(IDDeIK(IK));
		}

		public Component IKDeID(int ID)
		{
			return ObtenerFullBodyBipedIKDeID(ID);
		}

		[Obsolete("", true)]
		public Component IKDeLayer(int layer)
		{
			return ObtenerFullBodyBipedIKLayer(layer);
		}

		protected void FixIkTransforms()
		{
			if (!base.isActiveAndEnabled)
			{
				return;
			}
			_ = customUpdatedConfig.profilePerformance;
			this.onFixingTransforms?.Invoke(this);
			if (posers != null)
			{
				for (int i = 0; i < posers.Count; i++)
				{
					Poser poser = posers[i];
					if (poser.fixTransforms)
					{
						poser.FixTransformsTValle();
					}
				}
			}
			IReadOnlyList<FullBodyBipedIK> readOnlyList = ObtenerAllFullBodyBipedIKSortedNonAlloc();
			if (readOnlyList != null)
			{
				for (int j = 0; j < readOnlyList.Count; j++)
				{
					FullBodyBipedIK fullBodyBipedIK = readOnlyList[j];
					if (fullBodyBipedIK.fixTransforms)
					{
						fullBodyBipedIK.solver.FixTransforms();
					}
				}
			}
			this.onFixedTransforms?.Invoke(this);
			_ = customUpdatedConfig.profilePerformance;
		}

		public int CurrentPassIndexDeIK(int id)
		{
			if (currentIkID == id)
			{
				return currentPassIndex;
			}
			return -1;
		}

		public int CurrentPassIndexDeIK(Component IK)
		{
			return CurrentPassIndexDeIK(IDDeIK(IK));
		}

		protected void UpdateIks()
		{
			if (!base.enabled || m_id == UpdateAutoId.current)
			{
				return;
			}
			m_id = UpdateAutoId.current;
			_ = customUpdatedConfig.profilePerformance;
			if (this.onAllIKsUpdating != null)
			{
				this.onAllIKsUpdating(this);
			}
			IReadOnlyList<FullBodyBipedIK> readOnlyList = ObtenerAllFullBodyBipedIKSortedNonAlloc();
			for (int i = 0; i < cantidadDeIKs; i++)
			{
				FullBodyBipedIK fullBodyBipedIK = readOnlyList[i];
				if (fullBodyBipedIK == null || !fullBodyBipedIK.gameObject.activeInHierarchy)
				{
					continue;
				}
				currentIkID = IDDeIK(fullBodyBipedIK);
				currentIkLayer = LayerDeIK(fullBodyBipedIK);
				currentIkIndexEnLayer = IndexEnLayerDeIK(fullBodyBipedIK, out var ultimoDeLayer);
				if (fullBodyBipedIK.enabled)
				{
					fullBodyBipedIK.enabled = false;
				}
				int num = CantidadDePasadasDeIK(currentIkID);
				if (num <= 0)
				{
					Debug.LogWarning("IK no pasa ninguna vez.", fullBodyBipedIK);
					continue;
				}
				_ = customUpdatedConfig.profilePerformance;
				if (fixEffectorTargets)
				{
					for (int j = 0; j < fullBodyBipedIK.solver.effectors.Length; j++)
					{
						IKEffector obj = fullBodyBipedIK.solver.effectors[j];
						obj.position = obj.bone.position;
						obj.rotation = obj.bone.rotation;
					}
				}
				bool esUltimoLayer = currentIkLayer + 1 == cantidadDeLayers;
				IKEventData IKEventData = new IKEventData(currentIkID, currentIkLayer, currentIkIndexEnLayer, ultimoDeLayer, esUltimoLayer);
				this.onSingleIKUpdating?.Invoke(this, fullBodyBipedIK, ref IKEventData);
				for (currentPassIndex = 0; currentPassIndex < num; currentPassIndex++)
				{
					_ = customUpdatedConfig.profilePerformance;
					bool esUltimo = currentPassIndex + 1 == num;
					IKPassEventData PassEventData = new IKPassEventData(currentPassIndex, esUltimo);
					this.onSingleIKUpdatingJustPass0?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					this.onSingleIKUpdatingJustPass1?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					this.onSingleIKUpdatingJustPass2?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					this.onSingleIKUpdatingJustPass3?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					this.onSingleIKUpdatingPass1?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					this.onSingleIKUpdatingPass2?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					this.onSingleIKUpdatingPass3?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					fullBodyBipedIK.solver.Update();
					this.onSingleIKUpdatedPass1?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					this.onSingleIKUpdatedPass2?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					this.onSingleIKUpdatedPass3?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					this.onSingleIKUpdatedPostPasses?.Invoke(this, fullBodyBipedIK, ref IKEventData, ref PassEventData);
					_ = customUpdatedConfig.profilePerformance;
				}
				currentPassIndex = -1;
				this.onSingleIKUpdated?.Invoke(this, fullBodyBipedIK, ref IKEventData);
				_ = customUpdatedConfig.profilePerformance;
			}
			currentIkID = -1;
			currentIkLayer = -1;
			currentIkIndexEnLayer = -1;
			_ = customUpdatedConfig.profilePerformance;
			for (int k = 0; k < posers.Count; k++)
			{
				Poser poser = posers[k];
				if (!(poser == null) && poser.gameObject.activeInHierarchy)
				{
					if (poser.enabled)
					{
						poser.enabled = false;
					}
					poser.UpdateSolverTValle();
				}
			}
			_ = customUpdatedConfig.profilePerformance;
			if (this.onAllIKsUpdated != null)
			{
				this.onAllIKsUpdated(this);
			}
			_ = customUpdatedConfig.profilePerformance;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			_ = m_puppetMaster != null;
			if ((bool)m_puppetMasterUpdater)
			{
				m_puppetMasterUpdater.beforeLateUpdate -= M_puppetMasterUpdater_beforeLateUpdate;
				m_puppetMasterUpdater.afterLateUpdate -= M_puppetMasterUpdater_afterLateUpdate;
			}
		}

		public bool IKEstaActivo(int index)
		{
			return ObtenerFullBodyBipedIKDeID(index).solver.IKPositionWeight > 0f;
		}
	}
}
