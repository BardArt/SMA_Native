using UnityEngine;

namespace Assets
{
	public class FixedFrameCounter : MonoBehaviour
	{
		private static bool m_init;

		private static FixedFrameCounter m_instance;

		[ReadOnlyUI]
		public bool puedeContar = true;

		[ReadOnlyUI]
		public int count = -1;

		private bool destroyingCopy;

		public static int frameCount
		{
			get
			{
				if (m_init)
				{
					return m_instance.count;
				}
				return -1;
			}
		}

		public static FixedFrameCounter instance => m_instance;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			m_instance = null;
		}

		private void Awake()
		{
			if (m_instance != null)
			{
				destroyingCopy = true;
				base.enabled = false;
				Object.Destroy(this);
			}
			else
			{
				m_instance = this;
				m_init = true;
			}
		}

		private void OnDestroy()
		{
			if (!destroyingCopy)
			{
				m_instance = null;
				m_init = false;
			}
		}

		private void FixedUpdate()
		{
			if (puedeContar)
			{
				count++;
			}
		}
	}
}
