using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Bones.Runtime.PoseLoaderSaver.Jobs;
using Assets._ReusableScripts.Globales.Updater;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Jobs;

namespace Assets.Base.Bones.Runtime.PoseLoaderSaver
{
	public class LoadPosesFormLastFrameAndRestore : CustomUpdatedMonobehaviourBase
	{
		[SerializeField]
		private GlobalUpdater.UpdateType m_savingPoseLastFrameEvent;

		[SerializeField]
		private GlobalUpdater.UpdateType m_loadingPoseLastFrameEvent;

		[SerializeField]
		private GlobalUpdater.UpdateType m_restoringPoseCurrentFrameEvent;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_initiated;

		private TransformAccessArray m_targets;

		private NativeArray<float3> m_lastFrame_posicionesLocales;

		private NativeArray<quaternion> m_lastFrame_rotacionesLocales;

		private NativeArray<float3> m_lastFrame_scalasLocales;

		private NativeArray<float3> m_restoring_posicionesLocales;

		private NativeArray<quaternion> m_restoring_rotacionesLocales;

		private NativeArray<float3> m_restoring_scalasLocales;

		private bool m_firstUpdate = true;

		private JobPoseSaver m_saverJob;

		private JobPoseSaverAndThenLoad m_loaderFromLastFrameJob;

		private JobPoseLoader m_restoreJob;

		private JobHandle? m_saverHandler;

		private JobHandle? m_loaderFromLastFrameHandler;

		private JobHandle? m_restoreHandler;

		public override GlobalUpdater.UpdateType? updateEvent1 => m_savingPoseLastFrameEvent;

		public override GlobalUpdater.UpdateType? updateEvent2 => m_loadingPoseLastFrameEvent;

		public override GlobalUpdater.UpdateType? updateEvent3 => m_restoringPoseCurrentFrameEvent;

		public override int updateEvent1ExtraCalls => 1;

		public override int updateEvent2ExtraCalls => 1;

		public override int updateEvent3ExtraCalls => 1;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			SetInicializable();
			SetManualStart();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_firstUpdate = true;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_initiated)
			{
				m_targets.Dispose();
				m_lastFrame_posicionesLocales.Dispose();
				m_lastFrame_rotacionesLocales.Dispose();
				m_lastFrame_scalasLocales.Dispose();
				m_restoring_posicionesLocales.Dispose();
				m_restoring_rotacionesLocales.Dispose();
				m_restoring_scalasLocales.Dispose();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_lastFrame_posicionesLocales = new NativeArray<float3>(m_targets.length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_lastFrame_rotacionesLocales = new NativeArray<quaternion>(m_targets.length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_lastFrame_scalasLocales = new NativeArray<float3>(m_targets.length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_restoring_posicionesLocales = new NativeArray<float3>(m_targets.length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_restoring_rotacionesLocales = new NativeArray<quaternion>(m_targets.length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_restoring_scalasLocales = new NativeArray<float3>(m_targets.length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			m_saverJob = default(JobPoseSaver);
			m_saverJob.posicionesLocales = m_lastFrame_posicionesLocales;
			m_saverJob.rotacionesLocales = m_lastFrame_rotacionesLocales;
			m_saverJob.scalasLocales = m_lastFrame_scalasLocales;
			m_loaderFromLastFrameJob = default(JobPoseSaverAndThenLoad);
			m_loaderFromLastFrameJob.loading_posicionesLocales = m_lastFrame_posicionesLocales.AsReadOnly();
			m_loaderFromLastFrameJob.loading_rotacionesLocales = m_lastFrame_rotacionesLocales.AsReadOnly();
			m_loaderFromLastFrameJob.loading_scalasLocales = m_lastFrame_scalasLocales.AsReadOnly();
			m_loaderFromLastFrameJob.saving_posicionesLocales = m_restoring_posicionesLocales;
			m_loaderFromLastFrameJob.saving_rotacionesLocales = m_restoring_rotacionesLocales;
			m_loaderFromLastFrameJob.saving_scalasLocales = m_restoring_scalasLocales;
			m_restoreJob = default(JobPoseLoader);
			m_restoreJob.posicionesLocales = m_restoring_posicionesLocales.AsReadOnly();
			m_restoreJob.rotacionesLocales = m_restoring_rotacionesLocales.AsReadOnly();
			m_restoreJob.scalasLocales = m_restoring_scalasLocales.AsReadOnly();
		}

		public void Init(IReadOnlyList<Transform> targets, GlobalUpdater.UpdateType savingPoseLastFrameEvent, GlobalUpdater.UpdateType loadingPoseLastFrameEvent, GlobalUpdater.UpdateType restoringPoseCurrentFrameEvent)
		{
			if (m_initiated)
			{
				throw new InvalidOperationException();
			}
			if ((targets?.Count).GetValueOrDefault() == 0)
			{
				throw new InvalidOperationException();
			}
			m_savingPoseLastFrameEvent = savingPoseLastFrameEvent;
			m_loadingPoseLastFrameEvent = loadingPoseLastFrameEvent;
			m_restoringPoseCurrentFrameEvent = restoringPoseCurrentFrameEvent;
			m_targets = new TransformAccessArray(targets.ToArray());
			Initialize();
			ManualStart();
			m_initiated = true;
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
			m_firstUpdate = false;
			if (!IsCompleteEvent())
			{
				m_saverHandler = m_saverJob.Schedule(m_targets);
				return;
			}
			m_saverHandler.Value.Complete();
			m_saverHandler = null;
		}

		public override void OnUpdateEvent2()
		{
			if (!m_firstUpdate)
			{
				if (!IsCompleteEvent())
				{
					m_loaderFromLastFrameHandler = m_loaderFromLastFrameJob.Schedule(m_targets);
					return;
				}
				m_loaderFromLastFrameHandler.Value.Complete();
				m_loaderFromLastFrameHandler = null;
			}
		}

		public override void OnUpdateEvent3()
		{
			if (!m_firstUpdate)
			{
				if (!IsCompleteEvent())
				{
					m_restoreHandler = m_restoreJob.Schedule(m_targets);
					return;
				}
				m_restoreHandler.Value.Complete();
				m_restoreHandler = null;
			}
		}
	}
}
