using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Globales.Updater;
using GPUTools.Hair.Scripts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Hair
{
	public class HairUpdater : AplicableBehaviour, IHairUpdaterTValle
	{
		private HairSettings m_HairSettings;

		[SerializeField]
		private GlobalUpdater.UpdateType m_ut = GlobalUpdater.UpdateType.lateUpdateAfterCameraController;

		[SerializeField]
		private GlobalUpdater.UpdateType m_fut = GlobalUpdater.UpdateType.fixedUpdateBeforeCollisions;

		public Vector3 blendShapesRotationOffset;

		public Transform blendShapesOffsetA;

		public int debugJoinTipo;

		[Header("Generacion de curve config")]
		[Range(0.1f, 10f)]
		public float curveInPower = 3f;

		[Range(0.1f, 10f)]
		public float curveOutPower = 5f;

		[Range(0f, 1f)]
		public float curveBreakPoint = 0.2f;

		[Range(0f, 1f)]
		public float curveMinValue;

		[Range(0f, 1f)]
		public float curveMaxValue = 0.999f;

		public bool inverseCurve;

		public override string aplicarButtonString => "Aplica Update Type";

		public override int updateEvent1Index => (int)m_ut;

		public override GlobalUpdater.UpdateType? updateEvent2 => m_fut;

		public event Action<IHairUpdaterTValle> lateUpdated;

		public event Action<IHairUpdaterTValle> fixedUpdate;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_HairSettings = GetComponentInParent<HairSettings>();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_HairSettings.StartHair();
		}

		public override void OnUpdateEvent1()
		{
			if (m_HairSettings.enabled)
			{
				m_HairSettings.LateUpdateHair();
				this.lateUpdated?.Invoke(this);
			}
		}

		public override void OnUpdateEvent2()
		{
			if (m_HairSettings.enabled)
			{
				m_HairSettings.FixedUpdateHair();
				this.fixedUpdate?.Invoke(this);
			}
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			ReSubscribeToGlobalUpdater();
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (!base.applicationQuit && base.isAwaken && base.isStared && hasFocus && Application.isPlaying)
			{
				m_HairSettings.ReStart();
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "ReStart Hair"
			};
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Toggle renderer"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			m_HairSettings.ReStart();
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			if (m_HairSettings.isActiveAndEnabled)
			{
				MeshRenderer meshRenderer = m_HairSettings.HairBuidCommand.hairRender.meshRenderer;
				meshRenderer.enabled = !meshRenderer.enabled;
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Set Curve To Power"
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			try
			{
				if (!Application.isPlaying)
				{
					m_HairSettings = GetComponent<HairSettings>();
				}
				if (Application.isPlaying && !m_HairSettings.isActiveAndEnabled)
				{
					return;
				}
				List<Keyframe> list = new List<Keyframe>();
				for (int i = 0; i < 20; i++)
				{
					float num = Mathf.InverseLerp(0f, 19f, i);
					float value = Mathf.Lerp(curveMinValue, curveMaxValue, num.InInOutOutPow(curveInPower, curveOutPower, curveBreakPoint));
					list.Add(new Keyframe(num, value));
				}
				if (inverseCurve)
				{
					for (int j = 0; j < 20; j++)
					{
						Keyframe keyframe = list[j];
						list[j] = new Keyframe(1f - keyframe.value, 1f - keyframe.time);
					}
				}
				AnimationCurve animationCurve = new AnimationCurve();
				for (int k = 0; k < 20; k++)
				{
					animationCurve.AddKey(list[k]);
				}
				for (int l = 0; l < 20; l++)
				{
					animationCurve.SmoothTangents(l, 0f);
				}
				m_HairSettings.PhysicsSettings.ElasticityCurve = animationCurve;
				if (Application.isPlaying)
				{
					m_HairSettings.ReStart();
				}
				else if (Application.isEditor)
				{
					TValleEditorTools.PrefabSetDirtyV2(this);
				}
			}
			finally
			{
				if (!Application.isPlaying)
				{
					m_HairSettings = null;
				}
			}
			TValleEditorTools.PrefabSetDirtyV2(this);
		}

		void IHairUpdaterTValle.Start()
		{
			throw new NotImplementedException();
		}

		void IHairUpdaterTValle.LateUpdate()
		{
			throw new NotImplementedException();
		}

		void IHairUpdaterTValle.FixedUpdate()
		{
			throw new NotImplementedException();
		}

		bool IHairUpdaterTValle.enabled
		{
			get
			{
				return base.enabled;
			}

			set
			{
				base.enabled = value;
			}
		}

	}
}
