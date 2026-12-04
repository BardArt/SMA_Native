using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandLookAt : SequencerCommand
	{
		private const float SmoothMoveCutoff = 0.05f;

		private Transform target;

		private Transform subject;

		private float duration;

		private float startTime;

		private float endTime;

		private Quaternion originalRotation;

		private Quaternion targetRotation;

		private Vector3 targetPosition;

		public void Start()
		{
			target = GetSubject(0, base.Sequencer.Listener);
			subject = GetSubject(1);
			duration = GetParameterAsFloat(2, 0f);
			bool flag = string.Compare(GetParameter(3), "allAxes", StringComparison.OrdinalIgnoreCase) != 0;
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: LookAt({1}, {2}, {3})", "Dialogue System", target, subject, duration));
			}
			if (target == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Sequencer: Target '{1}' wasn't found.", new object[2]
				{
					"Dialogue System",
					GetParameter(0)
				}));
			}
			if (subject == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Sequencer: Subject '{1}' wasn't found.", new object[2]
				{
					"Dialogue System",
					GetParameter(1)
				}));
			}
			if (subject != null && target != null && subject != target)
			{
				if (duration > 0.05f)
				{
					startTime = DialogueTime.time;
					endTime = startTime + duration;
					originalRotation = subject.rotation;
					targetPosition = ((!flag) ? target.position : new Vector3(target.position.x, subject.position.y, target.position.z));
					targetRotation = Quaternion.LookRotation(targetPosition - subject.position, Vector3.up);
				}
				else
				{
					Stop();
				}
			}
			else
			{
				Stop();
			}
		}

		public void Update()
		{
			if (DialogueTime.time < endTime)
			{
				float t = (DialogueTime.time - startTime) / duration;
				subject.rotation = Quaternion.Lerp(originalRotation, targetRotation, t);
			}
			else
			{
				Stop();
			}
		}

		public void OnDestroy()
		{
			if (subject != null && target != null)
			{
				subject.LookAt(targetPosition);
			}
		}
	}
}
