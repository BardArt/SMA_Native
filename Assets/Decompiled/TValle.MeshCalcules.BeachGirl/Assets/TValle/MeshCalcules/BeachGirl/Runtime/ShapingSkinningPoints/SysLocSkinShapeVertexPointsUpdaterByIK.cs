using System;
using Assets.TValle.MeshCalcules.ShapingSkinningPoints.Runtime.VertexPoints.SkinningShaping.SystemasLocales;
using Unity.Jobs;
using UnityEngine;

namespace Assets.TValle.MeshCalcules.BeachGirl.Runtime.ShapingSkinningPoints
{
	[RequireComponent(typeof(SysLocSkinShapeVertexTransforms))]
	public class SysLocSkinShapeVertexPointsUpdaterByIK : CustomMonobehaviour
	{
		[Obsolete("", true)]
		[HideInInspector]
		public IKPass paraIK;

		[Obsolete("", true)]
		[HideInInspector]
		public IKPass paraPass;

		public IKLayer iKLayer;

		public IKOrder iKOrder;

		public IKPassOrder iKPassOrder;

		private SysLocSkinShapeVertexTransforms m_SysLocal;

		private JobHandle? m_jobHandle;

		private IIKUpdater m_IKUpdater;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_SysLocal = GetComponent<SysLocSkinShapeVertexTransforms>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_IKUpdater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_IKUpdater == null)
			{
				throw new ArgumentNullException("m_IKUpdater", "m_IKUpdater null reference.");
			}
			Subscribe();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Subscribe();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			UnSubscribe();
		}

		private void Subscribe()
		{
			m_IKUpdater.onSingleIKUpdatingJustPass0 += M_IKUpdater_onSingleIKUpdatingJustPass1;
			m_IKUpdater.onSingleIKUpdatingJustPass1 += M_IKUpdater_onSingleIKUpdatingJustPass2;
		}

		private void UnSubscribe()
		{
			if (m_IKUpdater != null)
			{
				m_IKUpdater.onSingleIKUpdatingJustPass0 -= M_IKUpdater_onSingleIKUpdatingJustPass1;
				m_IKUpdater.onSingleIKUpdatingJustPass1 -= M_IKUpdater_onSingleIKUpdatingJustPass2;
			}
		}

		private void M_IKUpdater_onSingleIKUpdatingJustPass1(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (iKLayer.EsParaCurrentPass(iKOrder, ref IKEventData) && iKPassOrder.EsParaCurrentPassOrder(ref PassEventData))
			{
				Schedule();
			}
		}

		private void M_IKUpdater_onSingleIKUpdatingJustPass2(IIKUpdater updater, Component IK, ref IKEventData IKEventData, ref IKPassEventData PassEventData)
		{
			if (iKLayer.EsParaCurrentPass(iKOrder, ref IKEventData) && iKPassOrder.EsParaCurrentPassOrder(ref PassEventData))
			{
				Complete();
			}
		}

		private void Schedule()
		{
			if (m_jobHandle.HasValue)
			{
				Debug.LogError("debe completarse el job, antes de Schedule uno nuevo", this);
				return;
			}
			m_jobHandle = m_SysLocal.SkinShapePoints();
			m_jobHandle = m_SysLocal.SkinShapeTransforms(m_jobHandle.Value);
		}

		private void Complete()
		{
			m_jobHandle.Value.Complete();
			m_jobHandle = null;
		}
	}
}
