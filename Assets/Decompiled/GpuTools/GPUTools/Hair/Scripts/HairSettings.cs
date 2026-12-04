using System;
using GPUTools.Common.Scripts.Tools;
using GPUTools.Hair.Scripts.Runtime.Commands;
using GPUTools.Hair.Scripts.Runtime.Data;
using GPUTools.Hair.Scripts.Runtime.Render;
using GPUTools.Hair.Scripts.Settings;
using GPUTools.Hair.Scripts.TavoAdded;
using UnityEngine;

namespace GPUTools.Hair.Scripts
{
	public class HairSettings : MonoBehaviour
	{
		public HairStandsSettings StandsSettings = new HairStandsSettings();

		public HairPhysicsSettings PhysicsSettings = new HairPhysicsSettings();

		public HairRenderSettings RenderSettings = new HairRenderSettings();

		public HairLODSettings LODSettings = new HairLODSettings();

		public HairShadowSettings ShadowSettings = new HairShadowSettings();

		public bool alwaysDraw;

		public RuntimeData RuntimeData { get; private set; }

		public BuildRuntimeHair HairBuidCommand { get; private set; }

		public FloatSmoother DeltaTime { get; private set; }

		public bool isStared { get; private set; }

		[Obsolete("usar HairBuidCommand.hairRender", true)]
		public HairRender hairRender => base.transform.parent.GetComponentInChildren<HairRender>();

		[Obsolete("", true)]
		public Renderer hairRenderer
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		public event Action<HairSettings> hairBuilded;

		public event Action<HairSettings> stared;

		public event Action<HairSettings> reStared;

		private void Start_()
		{
			if (ValidateImpl())
			{
				DeltaTime = new FloatSmoother(20);
				RuntimeData = new RuntimeData();
				HairBuidCommand = new BuildRuntimeHair(this);
				HairBuidCommand.alwaysDraw = alwaysDraw;
				HairBuidCommand.Build();
				this.hairBuilded?.Invoke(this);
			}
		}

		public void ReStart()
		{
			if (base.isActiveAndEnabled && ValidateImpl())
			{
				if (HairBuidCommand != null)
				{
					HairBuidCommand.Dispose();
				}
				Start_();
				HairBuidCommand.buildStaticSpheres.ResetCache();
				HairBuidCommand.buildStaticLineSpheres.ResetCache();
				OnRestart();
			}
		}

		private void FixedUpdate_()
		{
			if (HairBuidCommand != null)
			{
				HairBuidCommand.FixedDispatch();
			}
		}

		private void LateUpdate_()
		{
			if (HairBuidCommand != null)
			{
				DeltaTime.AddValue(Time.deltaTime);
				StandsSettings.Provider.Dispatch();
				HairBuidCommand.Dispatch();
			}
		}

		public void UpdateSettings()
		{
			if (HairBuidCommand != null && Application.isPlaying)
			{
				HairBuidCommand.UpdateSettings();
			}
		}

		public void OnDestroy()
		{
			if (HairBuidCommand != null)
			{
				HairBuidCommand.Dispose();
			}
		}

		private bool ValidateImpl()
		{
			if (StandsSettings.Validate() && PhysicsSettings.Validate() && RenderSettings.Validate() && LODSettings.Validate())
			{
				return ShadowSettings.Validate();
			}
			return false;
		}

		private void OnDrawGizmos()
		{
			StandsSettings.DrawGizmos();
			PhysicsSettings.DrawGizmos();
			RenderSettings.DrawGizmos();
			LODSettings.DrawGizmos();
			ShadowSettings.DrawGizmos();
		}

		private void Awake()
		{
			if (GetComponent<IHairUpdaterTValle>() == null)
			{
				base.gameObject.AddComponent<DefaultHairUpdater>();
			}
		}

		public void StartHair()
		{
			if (isStared)
			{
				throw new InvalidOperationException();
			}
			Start_();
			isStared = true;
			this.stared?.Invoke(this);
			this.stared = null;
		}

		private void OnRestart()
		{
			this.reStared?.Invoke(this);
		}

		public void FixedUpdateHair()
		{
			FixedUpdate_();
		}

		public void LateUpdateHair()
		{
			LateUpdate_();
		}
	}
}
