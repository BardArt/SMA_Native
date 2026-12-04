using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public abstract class CustomUpdatedMonobehaviour : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		[Tooltip("si hay repetidos solo contaran como si fueran uno solo, no se puede cambiar en runtime. Max 6")]
		private GlobalUpdater.UpdateType[] m_updateTypesSlots = new GlobalUpdater.UpdateType[0];

		public sealed override GlobalUpdater.UpdateType? updateEvent1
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

		public sealed override GlobalUpdater.UpdateType? updateEvent2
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

		public sealed override GlobalUpdater.UpdateType? updateEvent3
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

		public sealed override GlobalUpdater.UpdateType? updateEvent4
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

		public sealed override GlobalUpdater.UpdateType? updateEvent5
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

		public sealed override GlobalUpdater.UpdateType? updateEvent6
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

		public sealed override int updateEvent1Index
		{
			get
			{
				if (m_updateTypesSlots == null || m_updateTypesSlots.Length == 0)
				{
					return base.updateEvent1Index;
				}
				return (int)m_updateTypesSlots[0];
			}
		}

		public sealed override int updateEvent2Index
		{
			get
			{
				if (m_updateTypesSlots == null || m_updateTypesSlots.Length <= 1)
				{
					return base.updateEvent2Index;
				}
				return (int)m_updateTypesSlots[1];
			}
		}

		public sealed override int updateEvent3Index
		{
			get
			{
				if (m_updateTypesSlots == null || m_updateTypesSlots.Length <= 2)
				{
					return base.updateEvent3Index;
				}
				return (int)m_updateTypesSlots[2];
			}
		}

		public sealed override int updateEvent4Index
		{
			get
			{
				if (m_updateTypesSlots == null || m_updateTypesSlots.Length <= 3)
				{
					return base.updateEvent4Index;
				}
				return (int)m_updateTypesSlots[3];
			}
		}

		public sealed override int updateEvent5Index
		{
			get
			{
				if (m_updateTypesSlots == null || m_updateTypesSlots.Length <= 4)
				{
					return base.updateEvent5Index;
				}
				return (int)m_updateTypesSlots[4];
			}
		}

		public sealed override int updateEvent6Index
		{
			get
			{
				if (m_updateTypesSlots == null || m_updateTypesSlots.Length <= 5)
				{
					return base.updateEvent6Index;
				}
				return (int)m_updateTypesSlots[5];
			}
		}
	}
}
