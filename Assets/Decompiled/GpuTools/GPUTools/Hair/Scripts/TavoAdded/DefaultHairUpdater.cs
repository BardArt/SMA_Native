using System;
using UnityEngine;

namespace GPUTools.Hair.Scripts.TavoAdded
{
	[RequireComponent(typeof(HairSettings))]
	public class DefaultHairUpdater : MonoBehaviour, IHairUpdaterTValle
	{
		private HairSettings m_HairSettings;

		public event Action<IHairUpdaterTValle> lateUpdated;

		public event Action<IHairUpdaterTValle> fixedUpdate;

		private void Awake()
		{
			m_HairSettings = GetComponent<HairSettings>();
		}

		public void Start()
		{
			m_HairSettings.StartHair();
		}

		public void FixedUpdate()
		{
			if (m_HairSettings.enabled)
			{
				m_HairSettings.FixedUpdateHair();
				this.fixedUpdate?.Invoke(this);
			}
		}

		public void LateUpdate()
		{
			if (m_HairSettings.enabled)
			{
				m_HairSettings.LateUpdateHair();
				this.lateUpdated?.Invoke(this);
			}
		}

		bool IHairUpdaterTValle.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}
