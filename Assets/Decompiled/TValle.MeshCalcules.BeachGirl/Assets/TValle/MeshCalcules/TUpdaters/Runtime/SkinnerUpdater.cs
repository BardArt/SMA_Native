using Assets.Scripts.MeshCalcules.AbstractLayer.Skinning;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.TUpdaters.Runtime
{
	[RequireComponent(typeof(ISkinnerJobed))]
	public class SkinnerUpdater : CustomUpdatedMonobehaviourBase
	{
		private ISkinnerJobed m_Skinner;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshGeneralModsUpdate1;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.meshGeneralModsUpdate2;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_Skinner = GetComponent<ISkinnerJobed>();
		}

		public override void OnUpdateEvent1()
		{
			if (m_Skinner.initiated)
			{
				m_Skinner.UpdatePoses();
			}
		}

		public override void OnUpdateEvent2()
		{
			if (m_Skinner.initiated)
			{
				m_Skinner.Skin();
			}
		}
	}
}
