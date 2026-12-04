using System;
using System.Diagnostics;
using Assets.MeshCalcules.ImplementacionLayer.LocalSkining_NormalRecalcules;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.TUpdaters.Runtime
{
	[RequireComponent(typeof(VertexGroupNormalChanger))]
	public class VertexGroupNormalChangerUpdater : CustomUpdatedMonobehaviourBase
	{
		private VertexGroupNormalChanger m_target;

		[SerializeField]
		private bool m_getAllTimes;

		[SerializeField]
		private float m_updatePosesTimeMS;

		[SerializeField]
		private float m_scheduleTimeMS;

		[SerializeField]
		private float m_completeTimeMS;

		private static float updatePosesTimeMS;

		private static float scheduleTimeMS;

		private static float completeTimeMS;

		private static Stopwatch updatePosesWatch;

		private static Stopwatch scheduleWatch;

		private static Stopwatch completeWatch;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshVertexGroupModsUpdate1;

		public override GlobalUpdater.UpdateType? updateEvent2 => GlobalUpdater.UpdateType.meshVertexGroupModsUpdate2;

		public override int updateEvent2ExtraCalls => 2;

		public override GlobalUpdater.UpdateType? updateEvent3 => GlobalUpdater.UpdateType.meshVertexGroupModsUpdate3;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_target = GetComponent<VertexGroupNormalChanger>();
		}

		public override void OnUpdateEvent1()
		{
			m_target.UpdatePoses();
		}

		public override void OnUpdateEvent2()
		{
			int num = GlobalUpdater.CurrentUserCallCount(base.updaterUser);
			switch (num)
			{
			case 1:
				m_target.DoSkin();
				break;
			case 2:
				m_target.RecalculateNormalsAndInyect();
				break;
			case 3:
				m_target.DoOverrideVertices();
				break;
			default:
				throw new ArgumentOutOfRangeException(num.ToString());
			}
		}

		public override void OnUpdateEvent3()
		{
			m_target.CompleteAll();
		}

		private static void StartTest(ref Stopwatch Watch)
		{
			if (Watch == null)
			{
				Watch = new Stopwatch();
			}
			Watch.Start();
		}

		private static void EndTest(Stopwatch Watch, ref float result)
		{
			Watch.Stop();
			result += (float)Watch.Elapsed.TotalMilliseconds;
			Watch.Reset();
		}

		private static void ClearTest(ref float result, ref float report)
		{
			report = result;
			result = 0f;
		}
	}
}
