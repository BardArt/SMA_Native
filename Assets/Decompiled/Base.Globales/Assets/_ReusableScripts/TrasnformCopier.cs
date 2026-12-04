using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public class TrasnformCopier : BaseTrasnFormCopiador
	{
		[SerializeField]
		protected GlobalUpdater.UpdateType m_Event1 = GlobalUpdater.UpdateType.beforeDynamicColliders;

		[SerializeField]
		protected int m_Event1Index;

		[SerializeField]
		protected bool m_useEvent2 = true;

		[SerializeField]
		protected GlobalUpdater.UpdateType m_Event2 = GlobalUpdater.UpdateType.fixedUpdateAfterPupetMaster;

		[SerializeField]
		protected int m_Event2Index;

		public override int updateEvent1Index => (int)m_Event1;

		public override int updateEvent1ExtraCalls => m_Event1Index;

		public override int updateEvent2Index
		{
			get
			{
				if (!m_useEvent2)
				{
					return -1;
				}
				return (int)m_Event2;
			}
		}

		public override int updateEvent2ExtraCalls => m_Event2Index;

		public sealed override void OnUpdateEvent1()
		{
			if (GlobalUpdater.CurrentUserCallCount(base.updaterUser) - 1 == m_Event1Index)
			{
				Follow();
			}
		}

		public sealed override void OnUpdateEvent2()
		{
			if (GlobalUpdater.CurrentUserCallCount(base.updaterUser) - 1 == m_Event2Index)
			{
				Follow();
			}
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			ReSubscribeToGlobalUpdater();
		}

		public void Init(bool copyScale, Transform self, Transform target, GlobalUpdater.UpdateType event1, int eventIndex = 0, bool useEvent2 = false, Vector3? rotationOffset = null, Vector3? positionOffset = null, Vector3? scaleMod = null)
		{
			m_useEvent2 = useEvent2;
			m_Event1 = event1;
			m_Event1Index = eventIndex;
			Init(copyScale, self, target, rotationOffset, positionOffset, scaleMod);
		}

		public void Init(bool copyScale, Transform self, Transform target, GlobalUpdater.UpdateType event1, GlobalUpdater.UpdateType event2, int eventIndex1 = 0, int eventIndex2 = 0, Vector3? rotationOffset = null)
		{
			m_Event2 = event2;
			m_Event2Index = eventIndex2;
			Init(copyScale, self, target, event1, eventIndex1, useEvent2: true, rotationOffset);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Actualizar eventos"
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			ReSubscribeToGlobalUpdater();
		}
	}
}
