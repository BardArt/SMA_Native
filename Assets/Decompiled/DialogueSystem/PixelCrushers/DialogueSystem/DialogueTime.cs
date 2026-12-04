using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public static class DialogueTime
	{
		public enum TimeMode
		{
			Realtime,
			Gameplay,
			Custom
		}

		private static float m_customTime;

		private static bool m_isPaused;

		private static float realtimeWhenPaused;

		private static float totalRealtimePaused;

		public static TimeMode Mode { get; set; }

		public static float time
		{
			get
			{
				return Mode switch
				{
					TimeMode.Gameplay => Time.time, 
					TimeMode.Custom => m_customTime, 
					_ => ((!m_isPaused) ? Time.realtimeSinceStartup : realtimeWhenPaused) - totalRealtimePaused, 
				};
			}
			set
			{
				m_customTime = value;
			}
		}

		public static bool IsPaused
		{
			get
			{
				return Mode switch
				{
					TimeMode.Gameplay => Tools.ApproximatelyZero(Time.timeScale), 
					_ => m_isPaused, 
				};
			}
			set
			{
				switch (Mode)
				{
				case TimeMode.Realtime:
					if (!m_isPaused && value)
					{
						realtimeWhenPaused = Time.realtimeSinceStartup;
					}
					else if (m_isPaused && !value)
					{
						totalRealtimePaused += Time.realtimeSinceStartup - realtimeWhenPaused;
					}
					break;
				case TimeMode.Gameplay:
					Time.timeScale = ((!m_isPaused) ? 1 : 0);
					break;
				}
				m_isPaused = value;
			}
		}

		static DialogueTime()
		{
			Mode = TimeMode.Realtime;
		}

		public static IEnumerator WaitForSeconds(float seconds)
		{
			float start = time;
			while (time < start + seconds)
			{
				yield return null;
			}
		}
	}
}
