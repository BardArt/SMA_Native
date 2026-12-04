using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using Kalagaan;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts.Updaters
{
	[RequireComponent(typeof(VertExmotionBase))]
	public class VertExmotionUpdater : AplicableBehaviour
	{
		private VertExmotionBase m_VertExmotion;

		private SkinnedMeshRenderer m_skinned;

		private Transform m_dummy;

		private Transform m_rootBone;

		private Action m_OnBecameVisibleDelegate;

		private MeshCollider m_bakeTest;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshGeneralModsUpdate3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_VertExmotion = GetComponent<VertExmotionBase>();
			m_skinned = GetComponent<SkinnedMeshRenderer>();
			m_dummy = base.transform.CreateChild("DummyRootBone");
			RenderPipelineManager.beginCameraRendering += RenderPipelineManager_beginCameraRendering;
			RenderPipelineManager.beginContextRendering += RenderPipelineManager_beginContextRendering;
			MethodInfo methodInfo = typeof(VertExmotionBase).GetMember("OnBecameVisible", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).FirstOrDefault((MemberInfo m) => m is MethodInfo) as MethodInfo;
			try
			{
				m_OnBecameVisibleDelegate = (Action)methodInfo.CreateDelegate(typeof(Action), m_VertExmotion);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogException(new NotSupportedException(ex.Message, ex));
				m_OnBecameVisibleDelegate = null;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			RenderPipelineManager.beginCameraRendering -= RenderPipelineManager_beginCameraRendering;
			RenderPipelineManager.beginContextRendering -= RenderPipelineManager_beginContextRendering;
		}

		private void RenderPipelineManager_beginContextRendering(ScriptableRenderContext arg1, List<Camera> arg2)
		{
			if (Application.isPlaying)
			{
				m_rootBone = m_skinned.rootBone;
				m_dummy.SetPositionAndRotation(m_rootBone.position, m_rootBone.rotation);
				m_dummy.localScale = Vector3.one;
				m_skinned.rootBone = m_dummy;
			}
		}

		private void RenderPipelineManager_beginCameraRendering(ScriptableRenderContext arg1, Camera arg2)
		{
			if (Application.isPlaying)
			{
				m_skinned.rootBone = m_rootBone;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_VertExmotion != null)
			{
				m_VertExmotion.enabled = true;
			}
		}

		public override void OnUpdateEvent1()
		{
			if (m_VertExmotion.enabled)
			{
				m_VertExmotion.enabled = false;
				m_OnBecameVisibleDelegate?.Invoke();
			}
			try
			{
				m_VertExmotion.UpdateShaders();
			}
			catch (Exception)
			{
				throw;
			}
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			if (m_bakeTest == null)
			{
				m_bakeTest = base.transform.CreateChild("bakeTest").GetComponentNotNull<MeshCollider>();
				m_bakeTest.gameObject.layer = 31;
			}
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			m_VertExmotion.BakeMesh();
			stopwatch.Stop();
			UnityEngine.Debug.Log(stopwatch.Elapsed.TotalMilliseconds);
			stopwatch.Restart();
			m_bakeTest.sharedMesh = null;
			m_bakeTest.sharedMesh = m_VertExmotion.m_mesh;
			stopwatch.Stop();
			UnityEngine.Debug.Log(stopwatch.Elapsed.TotalMilliseconds);
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Test Bake",
				editorTimeVisible = false
			};
		}
	}
}
