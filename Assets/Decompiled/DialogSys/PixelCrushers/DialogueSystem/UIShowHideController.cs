using System;
using System.Collections;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class UIShowHideController
	{
		public enum TransitionMode
		{
			State,
			Trigger
		}

		public static float maxWaitDuration = 5f;

		public Component panel;

		private Animator animator;

		private bool lookedForAnimator;

		private TransitionMode transitionMode;

		private Coroutine animCoroutine;

		public UIShowHideController(GameObject go, Component panel, TransitionMode animationMode = TransitionMode.Trigger)
		{
			this.panel = panel;
			animator = ((go != null) ? go.GetComponent<Animator>() : null);
			if (animator == null && panel != null)
			{
				animator = panel.GetComponent<Animator>();
			}
			animCoroutine = null;
			transitionMode = animationMode;
		}

		public void Show(string showState, bool pauseAfterAnimation, Action callback, bool wait = true)
		{
			CancelCurrentAnim();
			switch (transitionMode)
			{
			case TransitionMode.State:
				animCoroutine = DialogueManager.Instance.StartCoroutine(WaitForAnimationState(showState, pauseAfterAnimation, panelActive: true, wait, callback));
				break;
			case TransitionMode.Trigger:
				animCoroutine = DialogueManager.Instance.StartCoroutine(WaitForAnimationTrigger(showState, pauseAfterAnimation, panelActive: true, wait, callback));
				break;
			}
		}

		public void Hide(string hideState, Action callback)
		{
			CancelCurrentAnim();
			switch (transitionMode)
			{
			case TransitionMode.State:
				animCoroutine = DialogueManager.Instance.StartCoroutine(WaitForAnimationState(hideState, pauseAfterAnimation: false, panelActive: false, wait: true, callback));
				break;
			case TransitionMode.Trigger:
				animCoroutine = DialogueManager.Instance.StartCoroutine(WaitForAnimationTrigger(hideState, pauseAfterAnimation: false, panelActive: false, wait: true, callback));
				break;
			}
		}

		private IEnumerator WaitForAnimationState(string stateName, bool pauseAfterAnimation, bool panelActive, bool wait, Action callback)
		{
			if (panel != null && !panel.gameObject.activeSelf)
			{
				panel.gameObject.SetActive(value: true);
				yield return null;
			}
			if (CanTriggerAnimation(stateName))
			{
				CheckAnimatorModeAndTimescale(stateName);
				animator.Play(stateName);
				if (wait)
				{
					yield return null;
					float length = animator.GetCurrentAnimatorStateInfo(0).length;
					if (Mathf.Approximately(0f, Time.timeScale))
					{
						float timeout = Time.realtimeSinceStartup + length;
						while (Time.realtimeSinceStartup < timeout)
						{
							yield return null;
						}
					}
					else
					{
						yield return new WaitForSeconds(length);
					}
				}
			}
			if (!panelActive)
			{
				Tools.SetGameObjectActive(panel, value: false);
			}
			if (pauseAfterAnimation)
			{
				Time.timeScale = 0f;
			}
			animCoroutine = null;
			callback?.Invoke();
		}

		private IEnumerator WaitForAnimationTrigger(string triggerName, bool pauseAfterAnimation, bool panelActive, bool wait, Action callback)
		{
			if (panelActive && panel != null && !panel.gameObject.activeSelf)
			{
				panel.gameObject.SetActive(value: true);
				yield return null;
			}
			if (CanTriggerAnimation(triggerName) && animator.gameObject.activeSelf)
			{
				CheckAnimatorModeAndTimescale(triggerName);
				float timeout = Time.realtimeSinceStartup + maxWaitDuration;
				int goalHashID = Animator.StringToHash(triggerName);
				int oldHashId = UITools.GetAnimatorNameHash(animator.GetCurrentAnimatorStateInfo(0));
				int currentHashID = oldHashId;
				animator.SetTrigger(triggerName);
				if (wait)
				{
					while (currentHashID != goalHashID && currentHashID == oldHashId && Time.realtimeSinceStartup < timeout)
					{
						yield return null;
						currentHashID = ((animator != null && animator.isActiveAndEnabled && animator.runtimeAnimatorController != null && animator.layerCount > 0) ? UITools.GetAnimatorNameHash(animator.GetCurrentAnimatorStateInfo(0)) : currentHashID);
					}
					if (currentHashID == goalHashID && Time.realtimeSinceStartup < timeout)
					{
						float length = animator.GetCurrentAnimatorStateInfo(0).length;
						if (Mathf.Approximately(0f, Time.timeScale))
						{
							timeout = Time.realtimeSinceStartup + length;
							while (Time.realtimeSinceStartup < timeout)
							{
								yield return null;
							}
						}
						else
						{
							yield return new WaitForSeconds(length);
						}
					}
				}
			}
			if (!panelActive)
			{
				Tools.SetGameObjectActive(panel, value: false);
			}
			if (pauseAfterAnimation)
			{
				Time.timeScale = 0f;
			}
			animCoroutine = null;
			callback?.Invoke();
		}

		private void CheckAnimatorModeAndTimescale(string triggerName)
		{
			if (Mathf.Approximately(0f, Time.timeScale) && animator.updateMode != AnimatorUpdateMode.UnscaledTime && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning("Dialogue System: Time is paused but animator mode isn't set to Unscaled Time; the animation triggered by " + triggerName + " won't play.", animator);
			}
		}

		private void CancelCurrentAnim()
		{
			if (animCoroutine != null)
			{
				DialogueManager.Instance.StopCoroutine(animCoroutine);
				animCoroutine = null;
			}
		}

		public void ClearTrigger(string triggerName)
		{
			if (HasAnimator() && !string.IsNullOrEmpty(triggerName) && animator.isActiveAndEnabled)
			{
				animator.ResetTrigger(triggerName);
			}
		}

		private bool CanTriggerAnimation(string stateName)
		{
			if (HasAnimator())
			{
				return !string.IsNullOrEmpty(stateName);
			}
			return false;
		}

		private bool HasAnimator()
		{
			if (animator == null && !lookedForAnimator)
			{
				lookedForAnimator = true;
				if (panel != null)
				{
					animator = panel.GetComponent<Animator>();
					if (animator == null)
					{
						animator = panel.GetComponentInChildren<Animator>();
					}
				}
			}
			if (animator != null && animator.isInitialized)
			{
				return animator.gameObject.activeSelf;
			}
			return false;
		}
	}
}
