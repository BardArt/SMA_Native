using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[AddComponentMenu("")]
	public class SequencerCommandLiveCamera : SequencerCommand
	{
		private const float SmoothMoveCutoff = 0.05f;

		private Transform subject;

		private Transform angleTransform;

		private Transform cameraTransform;

		private bool isLocalTransform;

		private Quaternion targetRotation;

		private Vector3 targetPosition;

		private float duration;

		private float startTime;

		private float endTime;

		private Quaternion originalRotation;

		private Vector3 originalPosition;

		private bool isOriginal;

		public void Start()
		{
			string text = GetParameter(0, "Closeup");
			subject = GetSubject(1);
			duration = GetParameterAsFloat(2, 0f);
			if (string.Equals(text, "default"))
			{
				text = SequencerTools.GetDefaultCameraAngle(subject);
			}
			isOriginal = string.Equals(text, "original");
			angleTransform = (isOriginal ? Camera.main.transform : ((!(base.Sequencer.CameraAngles != null)) ? null : base.Sequencer.CameraAngles.transform.Find(text)));
			isLocalTransform = true;
			if (angleTransform == null)
			{
				isLocalTransform = false;
				GameObject gameObject = GameObject.Find(text);
				if (gameObject != null)
				{
					angleTransform = gameObject.transform;
				}
			}
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: Camera({1}, {2}, {3}s)", "Dialogue System", text, Tools.GetGameObjectName(subject), duration));
			}
			if (angleTransform == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Sequencer: Camera angle '{1}' wasn't found.", new object[2] { "Dialogue System", text }));
			}
			if (subject == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Sequencer: Camera subject '{1}' wasn't found.", new object[2]
				{
					"Dialogue System",
					GetParameter(1)
				}));
			}
			base.Sequencer.TakeCameraControl();
			if (isOriginal || (angleTransform != null && subject != null))
			{
				cameraTransform = base.Sequencer.SequencerCameraTransform;
				if (isOriginal)
				{
					targetRotation = base.Sequencer.OriginalCameraRotation;
					targetPosition = base.Sequencer.OriginalCameraPosition;
				}
				else if (isLocalTransform)
				{
					targetRotation = subject.rotation * angleTransform.localRotation;
					targetPosition = subject.position + subject.rotation * angleTransform.localPosition;
				}
				else
				{
					targetRotation = angleTransform.rotation;
					targetPosition = angleTransform.position;
				}
				if (duration > 0.05f)
				{
					startTime = DialogueTime.time;
					endTime = startTime + duration;
					originalRotation = cameraTransform.rotation;
					originalPosition = cameraTransform.position;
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
				if (isOriginal || (angleTransform != null && subject != null))
				{
					cameraTransform = base.Sequencer.SequencerCameraTransform;
					if (isOriginal)
					{
						targetRotation = base.Sequencer.OriginalCameraRotation;
						targetPosition = base.Sequencer.OriginalCameraPosition;
					}
					else if (isLocalTransform)
					{
						targetRotation = subject.rotation * angleTransform.localRotation;
						targetPosition = subject.position + subject.rotation * angleTransform.localPosition;
					}
					else
					{
						targetRotation = angleTransform.rotation;
						targetPosition = angleTransform.position;
					}
				}
				float t = (DialogueTime.time - startTime) / duration;
				cameraTransform.rotation = Quaternion.Lerp(originalRotation, targetRotation, t);
				cameraTransform.position = Vector3.Lerp(originalPosition, targetPosition, t);
			}
			else
			{
				Stop();
			}
		}

		public void OnDestroy()
		{
			if (angleTransform != null && subject != null)
			{
				cameraTransform.rotation = targetRotation;
				cameraTransform.position = targetPosition;
			}
		}
	}
}
