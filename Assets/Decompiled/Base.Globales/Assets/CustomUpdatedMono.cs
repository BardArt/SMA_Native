using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets
{
	public abstract class CustomUpdatedMono : CustomMonobehaviourBase, IInicializable, IComponentStartable
	{
		private GlobalUpdater.UpdateSlotsIndex m_updateSlotsIndex;

		private GlobalUpdater.User m_User;

		public virtual GlobalUpdater.UpdateType? updateEvent1
		{
			get
			{
				if (updateEvent1Index < 0)
				{
					return null;
				}
				return (GlobalUpdater.UpdateType)updateEvent1Index;
			}
		}

		public virtual GlobalUpdater.UpdateType? updateEvent2
		{
			get
			{
				if (updateEvent2Index < 0)
				{
					return null;
				}
				return (GlobalUpdater.UpdateType)updateEvent2Index;
			}
		}

		public virtual GlobalUpdater.UpdateType? updateEvent3
		{
			get
			{
				if (updateEvent3Index < 0)
				{
					return null;
				}
				return (GlobalUpdater.UpdateType)updateEvent3Index;
			}
		}

		public virtual GlobalUpdater.UpdateType? updateEvent4
		{
			get
			{
				if (updateEvent4Index < 0)
				{
					return null;
				}
				return (GlobalUpdater.UpdateType)updateEvent4Index;
			}
		}

		public virtual GlobalUpdater.UpdateType? updateEvent5
		{
			get
			{
				if (updateEvent5Index < 0)
				{
					return null;
				}
				return (GlobalUpdater.UpdateType)updateEvent5Index;
			}
		}

		public virtual GlobalUpdater.UpdateType? updateEvent6
		{
			get
			{
				if (updateEvent6Index < 0)
				{
					return null;
				}
				return (GlobalUpdater.UpdateType)updateEvent6Index;
			}
		}

		public virtual int updateEvent1Index => -1;

		public virtual int updateEvent2Index => -1;

		public virtual int updateEvent3Index => -1;

		public virtual int updateEvent4Index => -1;

		public virtual int updateEvent5Index => -1;

		public virtual int updateEvent6Index => -1;

		public virtual int updateEvent1ExtraCalls => 0;

		public virtual int updateEvent2ExtraCalls => 0;

		public virtual int updateEvent3ExtraCalls => 0;

		public virtual int updateEvent4ExtraCalls => 0;

		public virtual int updateEvent5ExtraCalls => 0;

		public virtual int updateEvent6ExtraCalls => 0;

		public GlobalUpdater.UpdateSlotsIndex updateSlotsIndex => m_updateSlotsIndex;

		public Object unityObj => this;

		protected GlobalUpdater.User updaterUser => m_User;

		public bool profilePerformance => customUpdatedConfig.profilePerformance;

		public bool habilitado => base.isActiveAndEnabled;

		protected sealed override void OnAwakeInternal()
		{
			m_User = new GlobalUpdater.User(this);
		}

		protected override void AfterStartUnityEvent()
		{
			base.AfterStartUnityEvent();
			InitSlots();
			if (m_updateSlotsIndex.containsIndex)
			{
				GlobalUpdater.Add(m_User);
			}
		}

		private void InitSlots()
		{
			if (m_updateSlotsIndex == null)
			{
				m_updateSlotsIndex = new GlobalUpdater.UpdateSlotsIndex();
				m_updateSlotsIndex.UpdateType1 = (int)((!updateEvent1.HasValue) ? ((GlobalUpdater.UpdateType)(-1)) : updateEvent1.Value);
				m_updateSlotsIndex.UpdateType2 = (int)((!updateEvent2.HasValue) ? ((GlobalUpdater.UpdateType)(-1)) : updateEvent2.Value);
				m_updateSlotsIndex.UpdateType3 = (int)((!updateEvent3.HasValue) ? ((GlobalUpdater.UpdateType)(-1)) : updateEvent3.Value);
				m_updateSlotsIndex.UpdateType4 = (int)((!updateEvent4.HasValue) ? ((GlobalUpdater.UpdateType)(-1)) : updateEvent4.Value);
				m_updateSlotsIndex.UpdateType5 = (int)((!updateEvent5.HasValue) ? ((GlobalUpdater.UpdateType)(-1)) : updateEvent5.Value);
				m_updateSlotsIndex.UpdateType6 = (int)((!updateEvent6.HasValue) ? ((GlobalUpdater.UpdateType)(-1)) : updateEvent6.Value);
				m_updateSlotsIndex.UpdateType1ExtraCalls = updateEvent1ExtraCalls;
				m_updateSlotsIndex.UpdateType2ExtraCalls = updateEvent2ExtraCalls;
				m_updateSlotsIndex.UpdateType3ExtraCalls = updateEvent3ExtraCalls;
				m_updateSlotsIndex.UpdateType4ExtraCalls = updateEvent4ExtraCalls;
				m_updateSlotsIndex.UpdateType5ExtraCalls = updateEvent5ExtraCalls;
				m_updateSlotsIndex.UpdateType6ExtraCalls = updateEvent6ExtraCalls;
				m_updateSlotsIndex.Bind();
			}
		}

		protected void ReSubscribeToGlobalUpdater()
		{
			if (Application.isPlaying && base.isStared)
			{
				if (m_updateSlotsIndex != null && m_updateSlotsIndex.containsIndex)
				{
					GlobalUpdater.Remove(m_User);
				}
				m_updateSlotsIndex = null;
				InitSlots();
				if (m_updateSlotsIndex.containsIndex)
				{
					GlobalUpdater.Add(m_User);
				}
			}
		}

		protected override void OnEnableUnityEvent()
		{
			if (base.isStared)
			{
				InitSlots();
				if (m_updateSlotsIndex.containsIndex)
				{
					GlobalUpdater.Add(m_User);
				}
			}
			base.OnEnableUnityEvent();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			if (!base.applicationQuit && m_updateSlotsIndex != null && m_updateSlotsIndex.containsIndex)
			{
				GlobalUpdater.Remove(m_User);
			}
			base.OnDisableUnityEvent(quitting);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			if (!base.applicationQuit)
			{
				GlobalUpdater.Remove(m_User);
			}
			base.OnDestroyUnityEvent(quitting);
		}

		public abstract void OnUpdateEvent1();

		public abstract void OnUpdateEvent2();

		public abstract void OnUpdateEvent3();

		public abstract void OnUpdateEvent4();

		public abstract void OnUpdateEvent5();

		public abstract void OnUpdateEvent6();
	}
}
