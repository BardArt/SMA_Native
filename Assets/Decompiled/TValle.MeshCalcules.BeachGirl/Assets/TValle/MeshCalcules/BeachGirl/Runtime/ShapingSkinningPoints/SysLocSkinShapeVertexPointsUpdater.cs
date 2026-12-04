using System;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.SystemasLocales;
using Assets._ReusableScripts.Globales.Updater;
using Unity.Jobs;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ShapingSkinningPoints
{
	[RequireComponent(typeof(SysLocSkinShapeVertexTransforms))]
	public class SysLocSkinShapeVertexPointsUpdater : CustomUpdatedMonobehaviourBase
	{
		public GlobalUpdater.UpdateType UpdateEvent = GlobalUpdater.UpdateType.afterAnimationConstraints;

		private SysLocSkinShapeVertexTransforms m_SysLocal;

		private JobHandle? m_jobHandle;

		public override GlobalUpdater.UpdateType? updateEvent1 => UpdateEvent;

		public override int updateEvent1ExtraCalls => 1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SysLocal = GetComponent<SysLocSkinShapeVertexTransforms>();
		}

		private bool IsCompleteEvent()
		{
			int num = GlobalUpdater.CurrentUserCallCount(base.updaterUser);
			return num switch
			{
				1 => false, 
				2 => true, 
				_ => throw new ArgumentOutOfRangeException(num.ToString()), 
			};
		}

		public override void OnUpdateEvent1()
		{
			if (!IsCompleteEvent())
			{
				m_jobHandle = m_SysLocal.SkinShapePoints();
				m_jobHandle = m_SysLocal.SkinShapeTransforms(m_jobHandle.Value);
			}
			else
			{
				m_jobHandle.Value.Complete();
				m_jobHandle = null;
			}
		}
	}
}
