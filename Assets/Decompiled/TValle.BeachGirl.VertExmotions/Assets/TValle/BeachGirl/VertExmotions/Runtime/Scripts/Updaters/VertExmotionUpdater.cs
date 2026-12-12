using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Updater;
using Kalagaan;
using UnityEngine;

namespace Assets.TValle.BeachGirl.VertExmotions.Runtime.Scripts.Updaters
{
	[RequireComponent(typeof(VertExmotionBase))]
	public class VertExmotionUpdater : AplicableBehaviour
	{
		private VertExmotionBase m_VertExmotion;

		private Action m_OnBecameVisibleDelegate;

		private MeshCollider m_bakeTest;

		public override GlobalUpdater.UpdateType? updateEvent1 => GlobalUpdater.UpdateType.meshGeneralModsUpdate3;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_VertExmotion = GetComponent<VertExmotionBase>();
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
