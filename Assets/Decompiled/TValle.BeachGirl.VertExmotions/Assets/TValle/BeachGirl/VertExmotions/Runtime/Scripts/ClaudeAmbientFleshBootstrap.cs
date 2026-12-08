using UnityEngine;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts
{
	public sealed class ClaudeAmbientFleshBootstrap : MonoBehaviour
	{
		private const float ScanInterval = 1.5f;

		private static ClaudeAmbientFleshBootstrap s_instance;

		private float m_nextScan;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Boot()
		{
			if (!(s_instance != null))
			{
				GameObject gameObject = new GameObject("ClaudeAmbientFleshBootstrap");
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				s_instance = gameObject.AddComponent<ClaudeAmbientFleshBootstrap>();
			}
		}

		public static void RequestScan()
		{
			if (s_instance != null)
			{
				s_instance.m_nextScan = 0f;
			}
		}

		private void Update()
		{
			if (Time.unscaledTime < m_nextScan)
			{
				return;
			}
			m_nextScan = Time.unscaledTime + ScanInterval;
			if (ClaudeAmbientFleshSensors.ClaudeAmbientEnabled)
			{
				ClaudeAmbientFleshSensors.AttachAll();
			}
		}
	}
}
