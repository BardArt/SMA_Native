using System.Collections.Generic;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones
{
	[RequireComponent(typeof(InteractionObjectV2Base))]
	public sealed class InteractionObjectV2EnableScripts : AplicableBehaviour
	{
		[SerializeField]
		[CoolArrayItem]
		private List<Behaviour> scripts = new List<Behaviour>();

		private InteractionObjectV2Base m_InteractionObjectV2;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteractionObjectV2 = GetComponent<InteractionObjectV2Base>();
			m_InteractionObjectV2.staring += M_InteractionObjectV2_staring;
			m_InteractionObjectV2.stoped += M_InteractionObjectV2_stoped;
		}

		public void Add(Behaviour script)
		{
			CustomUpdatedMonobehaviourBase customUpdatedMonobehaviourBase = script as CustomUpdatedMonobehaviourBase;
			if (customUpdatedMonobehaviourBase != null)
			{
				if (!customUpdatedMonobehaviourBase.isAwaken)
				{
					customUpdatedMonobehaviourBase.ManualAwake();
				}
				if (!customUpdatedMonobehaviourBase.initPendiente && !customUpdatedMonobehaviourBase.isStared)
				{
					customUpdatedMonobehaviourBase.ManualStart();
				}
			}
			scripts.Add(script);
			UpdateScriptsState();
		}

		public void Remove(Behaviour script)
		{
			scripts.Remove(script);
			UpdateScriptsState();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			UpdateScriptsState();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			UpdateScriptsState();
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			for (int i = 0; i < scripts.Count; i++)
			{
				scripts[i].enabled = false;
			}
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_InteractionObjectV2.stared -= M_InteractionObjectV2_staring;
			m_InteractionObjectV2.stoped -= M_InteractionObjectV2_stoped;
		}

		private void UpdateScriptsState()
		{
			for (int i = 0; i < scripts.Count; i++)
			{
				scripts[i].enabled = m_InteractionObjectV2.interacting;
			}
		}

		private void M_InteractionObjectV2_staring(InteractionObjectV2Base arg1, InteractionSystem arg2)
		{
			for (int i = 0; i < scripts.Count; i++)
			{
				scripts[i].enabled = true;
			}
		}

		private void M_InteractionObjectV2_stoped(InteractionObjectV2Base arg1, InteractionSystem arg2)
		{
			for (int i = 0; i < scripts.Count; i++)
			{
				scripts[i].enabled = false;
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Forzar Activacion",
				editorTimeVisible = false
			};
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Forzar Desactivacion",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			for (int i = 0; i < scripts.Count; i++)
			{
				scripts[i].enabled = true;
			}
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			for (int i = 0; i < scripts.Count; i++)
			{
				scripts[i].enabled = false;
			}
		}
	}
}
