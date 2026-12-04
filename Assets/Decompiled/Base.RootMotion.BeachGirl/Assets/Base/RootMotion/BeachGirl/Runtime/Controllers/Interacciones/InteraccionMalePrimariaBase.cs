using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones
{
	public abstract class InteraccionMalePrimariaBase : Interaccion, IInteraccionPrimaria
	{
		[SerializeField]
		private int m_Tipo;

		[ReadOnlyUI]
		[SerializeField]
		private InteractionObject m_mainInteractionObject;

		[SerializeField]
		private Transform m_interactionRootBone;

		private CoroutineCapsule m_Coroutine;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_flagDontRestorePose;

		private Vector3 m_lastLossyEscaleOfTarget;

		public sealed override int Tipo => m_Tipo;

		public Transform interactionRootBone => m_interactionRootBone;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (m_interactionRootBone == null)
			{
				throw new ArgumentNullException("m_interactionRootBone", "m_interactionRootBone null reference.");
			}
			InteractionObject[] componentsInChildren = GetComponentsInChildren<InteractionObject>();
			m_mainInteractionObject = componentsInChildren.FirstOrDefault((InteractionObject i) => i.name.IndexOf("main", StringComparison.InvariantCultureIgnoreCase) >= 0);
			if (m_mainInteractionObject == null)
			{
				m_mainInteractionObject = componentsInChildren.First();
			}
			m_Coroutine = new CoroutineCapsule(this, new CoroutineCapsuleConfig
			{
				autoRestart = false
			});
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			m_Coroutine?.Destroy();
		}

		protected override bool OnPuedeEjecutarse()
		{
			if (base.owner?.character?.rootBoneTransform != null)
			{
				Vector3 lastLossyEscaleOfTarget = (m_interactionRootBone.localScale = base.owner.character.rootBoneTransform.lossyScale);
				m_lastLossyEscaleOfTarget = lastLossyEscaleOfTarget;
			}
			else
			{
				Vector3 lastLossyEscaleOfTarget = (m_interactionRootBone.localScale = Vector3.one);
				m_lastLossyEscaleOfTarget = lastLossyEscaleOfTarget;
			}
			return base.OnPuedeEjecutarse();
		}

		protected override void Comienza()
		{
			InteractionObject.InteractionEvent interactionEvent = null;
			InteractionObject.Message message = null;
			InteractionObject.InteractionEvent[] events = m_mainInteractionObject.events;
			foreach (InteractionObject.InteractionEvent interactionEvent2 in events)
			{
				if (!interactionEvent2.pause)
				{
					continue;
				}
				interactionEvent = interactionEvent2;
				InteractionObject.Message[] messages = interactionEvent2.messages;
				foreach (InteractionObject.Message message2 in messages)
				{
					if (message2.function == "Interaccion_onPause")
					{
						message = message2;
						break;
					}
				}
				break;
			}
			if (interactionEvent == null)
			{
				Debug.LogWarning("Interaccion: " + base.name + " no posee evento de pause.", this);
			}
			else if (message == null)
			{
				message = new InteractionObject.Message();
				message.function = "Interaccion_onPause";
				message.recipient = base.gameObject;
				List<InteractionObject.Message> list = ((interactionEvent?.messages == null) ? new List<InteractionObject.Message>() : new List<InteractionObject.Message>(interactionEvent.messages));
				list.Add(message);
				interactionEvent.messages = list.ToArray();
			}
			Vector3 lastLossyEscaleOfTarget = (m_interactionRootBone.localScale = base.owner.character.rootBoneTransform.lossyScale);
			m_lastLossyEscaleOfTarget = lastLossyEscaleOfTarget;
			m_Coroutine?.Start(ScaleChangeChecker());
		}

		private void Interaccion_onPause()
		{
		}

		protected override void DespuesDeDetenerse()
		{
			m_flagDontRestorePose = false;
		}

		public void FlagToDontRestorePoseOnStop()
		{
			m_flagDontRestorePose = true;
		}

		protected override void Termina()
		{
			if (m_Coroutine?.ejecutandose == true)
			{
				m_Coroutine.Stop();
			}
			if (m_interactionRootBone != null)
			{
				Vector3 lastLossyEscaleOfTarget = (m_interactionRootBone.localScale = Vector3.one);
				m_lastLossyEscaleOfTarget = lastLossyEscaleOfTarget;
			}
		}

		private IEnumerator ScaleChangeChecker()
		{
			WaitForSeconds wait = new WaitForSeconds(0.333f);
			while (true)
			{
				if (base.owner != null && base.owner.character != null)
				{
					Vector3 lossyScale = base.owner.character.rootBoneTransform.lossyScale;
					if (!ExtendedMonoBehaviour.AlmostEqual(m_lastLossyEscaleOfTarget, lossyScale))
					{
						InteraccionMalePrimariaBase interaccionMalePrimariaBase = this;
						Vector3 lastLossyEscaleOfTarget = (m_interactionRootBone.localScale = lossyScale);
						interaccionMalePrimariaBase.m_lastLossyEscaleOfTarget = lastLossyEscaleOfTarget;
						OnTargetScaleChanged();
					}
				}
				yield return wait;
			}
		}

		private void OnTargetScaleChanged()
		{
		}
	}
}
