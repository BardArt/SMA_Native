using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using PixelCrushers.DialogueSystem.SequencerCommands;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public class Sequencer : MonoBehaviour
	{
		private const string DefaultCameraAnglesResourceName = "Default Camera Angles";

		private const float InstantThreshold = 0.001f;

		public bool disableInternalSequencerCommands;

		public bool useOldParser;

		private bool hasCameraControl;

		private Camera originalCamera;

		private Vector3 originalCameraPosition = Vector3.zero;

		private Quaternion originalCameraRotation = Quaternion.identity;

		private float originalOrthographicSize = 16f;

		private Transform speaker;

		private Transform listener;

		private List<QueuedSequencerCommand> queuedCommands = new List<QueuedSequencerCommand>();

		private List<SequencerCommand> activeCommands = new List<SequencerCommand>();

		private bool informParticipants;

		private bool closeWhenFinished;

		private Camera sequencerCameraSource;

		private Camera sequencerCamera;

		private GameObject alternateSequencerCameraObject;

		private GameObject cameraAngles;

		private bool isUsingMainCamera;

		private bool isPlaying;

		private static Dictionary<string, Type> cachedComponentTypes = new Dictionary<string, Type>();

		private SequenceParser parser = new SequenceParser();

		private static DisplaySettings.SubtitleSettings.ContinueButtonMode savedContinueButtonMode = DisplaySettings.SubtitleSettings.ContinueButtonMode.Always;

		public bool IsPlaying => isPlaying;

		public GameObject CameraAngles => cameraAngles;

		public Camera SequencerCamera => sequencerCamera;

		public Transform SequencerCameraTransform => (!(alternateSequencerCameraObject != null)) ? sequencerCamera.transform : alternateSequencerCameraObject.transform;

		public Transform Speaker => speaker;

		public Transform Listener => listener;

		public Vector3 OriginalCameraPosition => originalCameraPosition;

		public Quaternion OriginalCameraRotation => originalCameraRotation;

		public float OriginalOrthographicSize => originalOrthographicSize;

		public float SubtitleEndTime { get; set; }

		public string entrytag { get; set; }

		public string entrytaglocal => (!Localization.IsDefaultLanguage) ? (entrytag + "_" + Localization.Language) : entrytag;

		public event Action FinishedSequenceHandler;

		public static void Message(string message)
		{
			DialogueManager.Instance.SendMessage("OnSequencerMessage", message, SendMessageOptions.DontRequireReceiver);
		}

		public void UseCamera(Camera sequencerCamera, GameObject cameraAngles)
		{
			UseCamera(sequencerCamera, null, cameraAngles);
		}

		public void UseCamera(Camera sequencerCamera, GameObject alternateSequencerCameraObject, GameObject cameraAngles)
		{
			originalCamera = Camera.main;
			sequencerCameraSource = sequencerCamera;
			this.alternateSequencerCameraObject = alternateSequencerCameraObject;
			this.cameraAngles = cameraAngles;
			GetCamera();
			GetCameraAngles();
		}

		private void GetCameraAngles()
		{
			if (cameraAngles == null)
			{
				cameraAngles = DialogueManager.LoadAsset("Default Camera Angles") as GameObject;
			}
		}

		private void GetCamera()
		{
			if (sequencerCamera == null)
			{
				if (alternateSequencerCameraObject != null)
				{
					isUsingMainCamera = true;
					sequencerCamera = alternateSequencerCameraObject.GetComponent<Camera>();
				}
				else if (sequencerCameraSource != null)
				{
					GameObject gameObject = sequencerCameraSource.gameObject;
					GameObject gameObject2 = UnityEngine.Object.Instantiate(gameObject, gameObject.transform.position, gameObject.transform.rotation);
					sequencerCamera = gameObject2.GetComponent<Camera>();
					if (sequencerCamera != null)
					{
						sequencerCamera.transform.parent = base.transform;
						sequencerCamera.gameObject.SetActive(value: false);
						isUsingMainCamera = false;
					}
					else
					{
						UnityEngine.Object.Destroy(gameObject2);
					}
				}
				if (sequencerCamera == null)
				{
					sequencerCamera = Camera.main;
					isUsingMainCamera = true;
				}
				if (sequencerCamera == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning("Dialogue System: No MainCamera found in scene. Creating one for the Sequencer Camera.", this);
					}
					GameObject gameObject3 = new GameObject("Sequencer Camera", typeof(Camera), typeof(AudioListener));
					sequencerCamera = gameObject3.GetComponent<Camera>();
					isUsingMainCamera = true;
				}
			}
			if (Camera.main == null && sequencerCamera != null)
			{
				sequencerCamera.tag = "MainCamera";
				isUsingMainCamera = true;
			}
		}

		private void DestroyCamera()
		{
			if (sequencerCamera != null && !isUsingMainCamera)
			{
				sequencerCamera.gameObject.SetActive(value: false);
				UnityEngine.Object.Destroy(sequencerCamera.gameObject, 1f);
				sequencerCamera = null;
			}
		}

		private IEnumerator RestoreCamera()
		{
			yield return null;
			yield return null;
			ReleaseCameraControl();
		}

		public void SwitchCamera(Camera newCamera)
		{
			if (sequencerCamera != null && !isUsingMainCamera)
			{
				UnityEngine.Object.Destroy(sequencerCamera.gameObject, 1f);
			}
			ReleaseCameraControl();
			hasCameraControl = false;
			originalCamera = null;
			originalCameraPosition = Vector3.zero;
			originalCameraRotation = Quaternion.identity;
			originalOrthographicSize = 16f;
			sequencerCameraSource = null;
			sequencerCamera = null;
			alternateSequencerCameraObject = null;
			isUsingMainCamera = false;
			UseCamera(newCamera, cameraAngles);
			TakeCameraControl();
		}

		public void TakeCameraControl()
		{
			if (hasCameraControl)
			{
				return;
			}
			hasCameraControl = true;
			if (alternateSequencerCameraObject != null)
			{
				originalCamera = sequencerCamera;
				originalCameraPosition = alternateSequencerCameraObject.transform.position;
				originalCameraRotation = alternateSequencerCameraObject.transform.rotation;
				return;
			}
			originalCamera = Camera.main;
			if (Camera.main != null)
			{
				originalCameraPosition = Camera.main.transform.position;
				originalCameraRotation = Camera.main.transform.rotation;
				originalCamera.gameObject.SetActive(value: false);
			}
			originalOrthographicSize = sequencerCamera.orthographicSize;
			sequencerCamera.gameObject.SetActive(value: true);
		}

		private void ReleaseCameraControl()
		{
			if (hasCameraControl)
			{
				hasCameraControl = false;
				if (alternateSequencerCameraObject != null)
				{
					alternateSequencerCameraObject.transform.position = originalCameraPosition;
					alternateSequencerCameraObject.transform.rotation = originalCameraRotation;
					return;
				}
				sequencerCamera.transform.position = originalCameraPosition;
				sequencerCamera.transform.rotation = originalCameraRotation;
				sequencerCamera.orthographicSize = originalOrthographicSize;
				sequencerCamera.gameObject.SetActive(value: false);
				originalCamera.gameObject.SetActive(value: true);
			}
		}

		public void Open()
		{
			entrytag = string.Empty;
			GetCamera();
			hasCameraControl = false;
			GetCameraAngles();
		}

		public void Close()
		{
			if (this.FinishedSequenceHandler != null)
			{
				this.FinishedSequenceHandler();
			}
			this.FinishedSequenceHandler = null;
			Stop();
			StartCoroutine(RestoreCamera());
			UnityEngine.Object.Destroy(this, 1f);
		}

		public void OnDestroy()
		{
			DestroyCamera();
		}

		public void Update()
		{
			if (isPlaying)
			{
				CheckQueuedCommands();
				CheckActiveCommands();
				if (queuedCommands.Count == 0 && activeCommands.Count == 0)
				{
					FinishSequence();
				}
			}
		}

		private void FinishSequence()
		{
			isPlaying = false;
			if (this.FinishedSequenceHandler != null)
			{
				this.FinishedSequenceHandler();
			}
			if (informParticipants)
			{
				InformParticipants("OnSequenceEnd");
			}
			if (closeWhenFinished)
			{
				this.FinishedSequenceHandler = null;
				Close();
			}
		}

		public void SetParticipants(Transform speaker, Transform listener)
		{
			this.speaker = speaker;
			this.listener = listener;
		}

		private void InformParticipants(string message)
		{
			if (speaker != null)
			{
				speaker.BroadcastMessage(message, speaker, SendMessageOptions.DontRequireReceiver);
				if (listener != null && listener != speaker)
				{
					listener.BroadcastMessage(message, speaker, SendMessageOptions.DontRequireReceiver);
				}
			}
			if (DialogueManager.Instance.transform != speaker && DialogueManager.Instance.transform != listener)
			{
				DialogueManager.Instance.BroadcastMessage(message, speaker, SendMessageOptions.DontRequireReceiver);
			}
		}

		public void PlaySequence(string sequence)
		{
			isPlaying = true;
			if (string.IsNullOrEmpty(sequence))
			{
				return;
			}
			sequence = FormattedText.ParseCode(sequence);
			if (!string.IsNullOrEmpty(entrytag) && sequence.Contains("entrytag"))
			{
				sequence = sequence.Replace("entrytaglocal", entrytaglocal).Replace("entrytag", entrytag);
			}
			if (!useOldParser)
			{
				List<QueuedSequencerCommand> list = parser.Parse(sequence);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						PlayCommand(list[i]);
					}
				}
				return;
			}
			string[] array = Regex.Split(sequence, "\\s*;\\s*");
			string[] array2 = array;
			foreach (string text in array2)
			{
				string text2 = null;
				if (text.Contains("->Message("))
				{
					string text3 = text.Substring(text.IndexOf("->Message("));
					text2 = text3.Substring("->Message(".Length, text3.Length - ("->Message(".Length + 1));
					text2.Trim();
				}
				string[] array3 = Regex.Split(text, "\\s*\\(|\\)|\\s*\\@");
				string[] array4 = array3[0].Split((char[])null);
				if (1 > array4.Length || array4.Length > 2)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequence syntax error: {1}", new object[2] { "Dialogue System", text }));
					}
					continue;
				}
				bool required = string.Compare(array4[0], "required", StringComparison.OrdinalIgnoreCase) == 0;
				string commandName = array4[^1].Trim();
				string[] args = ((array3.Length < 2) ? null : Regex.Split(array3[1], "\\s*,\\s*"));
				float result = 0f;
				string text4 = null;
				if (array3.Length >= 4)
				{
					if (string.Equals(array3[3].Trim(), "Message", StringComparison.OrdinalIgnoreCase))
					{
						if (array3.Length < 5)
						{
							if (DialogueDebug.LogWarnings)
							{
								Debug.LogWarning(string.Format("{0}: Sequence syntax error in @Message((): {1}", new object[2] { "Dialogue System", text }));
							}
							continue;
						}
						text4 = array3[4].Trim();
						result = ((!string.IsNullOrEmpty(text4)) ? 31536000f : 0f);
					}
					else
					{
						float.TryParse(array3[3], out result);
					}
				}
				PlayCommand(commandName, required, result, text4, text2, args);
			}
		}

		public void PlaySequence(string sequence, bool informParticipants, bool destroyWhenDone)
		{
			closeWhenFinished = destroyWhenDone;
			this.informParticipants = informParticipants;
			if (informParticipants)
			{
				InformParticipants("OnSequenceStart");
			}
			PlaySequence(sequence);
		}

		public void PlaySequence(string sequence, Transform speaker, Transform listener, bool informParticipants, bool destroyWhenDone)
		{
			SetParticipants(speaker, listener);
			PlaySequence(sequence, informParticipants, destroyWhenDone);
		}

		public void PlaySequence(string sequence, Transform speaker, Transform listener, bool informParticipants, bool destroyWhenDone, bool delayOneFrame)
		{
			if (delayOneFrame)
			{
				StartCoroutine(PlaySequenceAfterOneFrame(sequence, speaker, listener, informParticipants, destroyWhenDone));
			}
			else
			{
				PlaySequence(sequence, speaker, listener, informParticipants, destroyWhenDone);
			}
		}

		public IEnumerator PlaySequenceAfterOneFrame(string sequence, Transform speaker, Transform listener, bool informParticipants, bool destroyWhenDone)
		{
			yield return null;
			PlaySequence(sequence, speaker, listener, informParticipants, destroyWhenDone);
		}

		public void PlayCommand(string commandName, bool required, float time, string message, string endMessage, params string[] args)
		{
			PlayCommand(null, commandName, required, time, message, endMessage, args);
		}

		public void PlayCommand(QueuedSequencerCommand commandRecord)
		{
			if (commandRecord != null)
			{
				PlayCommand(commandRecord, commandRecord.command, commandRecord.required, commandRecord.startTime, commandRecord.messageToWaitFor, commandRecord.endMessage, commandRecord.parameters);
			}
		}

		public void PlayCommand(QueuedSequencerCommand commandRecord, string commandName, bool required, float time, string message, string endMessage, params string[] args)
		{
			if (DialogueDebug.LogInfo && args != null)
			{
				if (string.IsNullOrEmpty(message) && string.IsNullOrEmpty(endMessage))
				{
					Debug.Log(string.Format("{0}: Sequencer.Play( {1}{2}({3})@{4} )", "Dialogue System", (!required) ? string.Empty : "required ", commandName, string.Join(", ", args), time));
				}
				else if (string.IsNullOrEmpty(endMessage))
				{
					Debug.Log(string.Format("{0}: Sequencer.Play( {1}{2}({3})@Message({4}) )", "Dialogue System", (!required) ? string.Empty : "required ", commandName, string.Join(", ", args), message));
				}
				else if (string.IsNullOrEmpty(message))
				{
					Debug.Log(string.Format("{0}: Sequencer.Play( {1}{2}({3})->Message({4}) )", "Dialogue System", (!required) ? string.Empty : "required ", commandName, string.Join(", ", args), endMessage));
				}
				else
				{
					Debug.Log(string.Format("{0}: Sequencer.Play( {1}{2}({3})@Message({4})->Message({5}) )", "Dialogue System", (!required) ? string.Empty : "required ", commandName, string.Join(", ", args), message, endMessage));
				}
			}
			isPlaying = true;
			if (time <= 0.001f && !IsTimePaused() && string.IsNullOrEmpty(message))
			{
				ActivateCommand(commandName, endMessage, args);
			}
			else if (commandRecord != null)
			{
				commandRecord.startTime += DialogueTime.time;
				queuedCommands.Add(commandRecord);
			}
			else
			{
				queuedCommands.Add(new QueuedSequencerCommand(commandName, args, DialogueTime.time + time, message, endMessage, required));
			}
		}

		private bool IsTimePaused()
		{
			return DialogueTime.IsPaused;
		}

		private void ActivateCommand(string commandName, string endMessage, string[] args)
		{
			float duration = 0f;
			if (string.IsNullOrEmpty(commandName))
			{
				return;
			}
			if (HandleCommandInternally(commandName, args, out duration))
			{
				if (!string.IsNullOrEmpty(endMessage))
				{
					StartCoroutine(SendTimedSequencerMessage(endMessage, duration));
				}
				return;
			}
			Type type = FindSequencerCommandType(commandName);
			SequencerCommand sequencerCommand = (((object)type != null) ? (base.gameObject.AddComponent(type) as SequencerCommand) : null);
			if (sequencerCommand != null)
			{
				sequencerCommand.Initialize(this, endMessage, args);
				activeCommands.Add(sequencerCommand);
			}
			else if (DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Can't find any built-in sequencer command named {1}() or a sequencer command component named SequencerCommand{1}()", new object[2] { "Dialogue System", commandName }));
			}
		}

		private Type FindSequencerCommandType(string commandName)
		{
			if (cachedComponentTypes.ContainsKey(commandName))
			{
				return cachedComponentTypes[commandName];
			}
			Type type = FindSequencerCommandType(commandName, "DialogueSystem");
			if ((object)type == null)
			{
				type = FindSequencerCommandType(commandName, "Assembly-CSharp");
				if ((object)type == null)
				{
					type = FindSequencerCommandType(commandName, "Assembly-CSharp-firstpass");
				}
			}
			if ((object)type != null)
			{
				cachedComponentTypes.Add(commandName, type);
			}
			return type;
		}

		private Type FindSequencerCommandType(string commandName, string assemblyName)
		{
			Type type = FindSequencerCommandType("PixelCrushers.DialogueSystem.SequencerCommands.", commandName, assemblyName);
			if ((object)type != null)
			{
				return type;
			}
			type = FindSequencerCommandType("PixelCrushers.DialogueSystem.", commandName, assemblyName);
			if ((object)type != null)
			{
				return type;
			}
			return FindSequencerCommandType(string.Empty, commandName, assemblyName);
		}

		private Type FindSequencerCommandType(string namespacePrefix, string commandName, string assemblyName)
		{
			string typeName = string.Format("{0}SequencerCommand{1},{2}", new object[3] { namespacePrefix, commandName, assemblyName });
			return Type.GetType(typeName, throwOnError: false);
		}

		private IEnumerator SendTimedSequencerMessage(string endMessage, float delay)
		{
			yield return StartCoroutine(DialogueTime.WaitForSeconds(delay));
			Message(endMessage);
		}

		private void ActivateCommand(QueuedSequencerCommand queuedCommand)
		{
			ActivateCommand(queuedCommand.command, queuedCommand.endMessage, queuedCommand.parameters);
		}

		private void CheckQueuedCommands()
		{
			if (queuedCommands.Count <= 0 || IsTimePaused())
			{
				return;
			}
			float now = DialogueTime.time;
			try
			{
				foreach (QueuedSequencerCommand queuedCommand in queuedCommands)
				{
					if (now >= queuedCommand.startTime)
					{
						ActivateCommand(queuedCommand.command, queuedCommand.endMessage, queuedCommand.parameters);
					}
				}
			}
			catch (InvalidOperationException)
			{
			}
			queuedCommands.RemoveAll((QueuedSequencerCommand queuedCommand) => now >= queuedCommand.startTime);
		}

		public void OnSequencerMessage(string message)
		{
			try
			{
				if (queuedCommands.Count <= 0 || IsTimePaused() || string.IsNullOrEmpty(message))
				{
					return;
				}
				int count = queuedCommands.Count;
				for (int num = count - 1; num >= 0; num--)
				{
					QueuedSequencerCommand queuedSequencerCommand = queuedCommands[num];
					if (string.Equals(message, queuedSequencerCommand.messageToWaitFor))
					{
						ActivateCommand(queuedSequencerCommand.command, queuedSequencerCommand.endMessage, queuedSequencerCommand.parameters);
					}
				}
				queuedCommands.RemoveAll((QueuedSequencerCommand queuedCommand) => string.Equals(message, queuedCommand.messageToWaitFor));
			}
			catch (Exception ex)
			{
				if (!(ex is InvalidOperationException) && !(ex is ArgumentOutOfRangeException))
				{
					throw;
				}
			}
		}

		private void CheckActiveCommands()
		{
			if (activeCommands.Count <= 0)
			{
				return;
			}
			List<SequencerCommand> done = activeCommands.FindAll((SequencerCommand command) => !command.IsPlaying);
			if (done.Count <= 0)
			{
				return;
			}
			foreach (SequencerCommand item in done)
			{
				if (item != null)
				{
					if (!string.IsNullOrEmpty(item.endMessage))
					{
						Message(item.endMessage);
					}
					UnityEngine.Object.Destroy(item);
				}
			}
			activeCommands.RemoveAll((SequencerCommand command) => done.Contains(command));
		}

		public void Stop()
		{
			StopQueued();
			StopActive();
		}

		public void StopQueued()
		{
			foreach (QueuedSequencerCommand queuedCommand in queuedCommands)
			{
				if (queuedCommand.required)
				{
					ActivateCommand(queuedCommand.command, queuedCommand.endMessage, queuedCommand.parameters);
				}
			}
			queuedCommands.Clear();
		}

		public void StopActive()
		{
			foreach (SequencerCommand activeCommand in activeCommands)
			{
				if (activeCommand != null)
				{
					if (!string.IsNullOrEmpty(activeCommand.endMessage))
					{
						Message(activeCommand.endMessage);
					}
					UnityEngine.Object.Destroy(activeCommand, 0.1f);
				}
			}
			activeCommands.Clear();
		}

		private bool HandleCommandInternally(string commandName, string[] args, out float duration)
		{
			duration = 0f;
			if (disableInternalSequencerCommands)
			{
				return false;
			}
			if (string.Equals(commandName, "None") || string.IsNullOrEmpty(commandName))
			{
				return true;
			}
			if (string.Equals(commandName, "Camera"))
			{
				return TryHandleCameraInternally(commandName, args);
			}
			if (string.Equals(commandName, "Animation"))
			{
				return HandleAnimationInternally(commandName, args, out duration);
			}
			if (string.Equals(commandName, "AnimatorController"))
			{
				return HandleAnimatorControllerInternally(commandName, args);
			}
			if (string.Equals(commandName, "AnimatorLayer"))
			{
				return TryHandleAnimatorLayerInternally(commandName, args);
			}
			if (string.Equals(commandName, "AnimatorBool"))
			{
				return HandleAnimatorBoolInternally(commandName, args);
			}
			if (string.Equals(commandName, "AnimatorInt"))
			{
				return HandleAnimatorIntInternally(commandName, args);
			}
			if (string.Equals(commandName, "AnimatorFloat"))
			{
				return TryHandleAnimatorFloatInternally(commandName, args);
			}
			if (string.Equals(commandName, "AnimatorTrigger"))
			{
				return HandleAnimatorTriggerInternally(commandName, args);
			}
			if (string.Equals(commandName, "AnimatorPlay"))
			{
				return HandleAnimatorPlayInternally(commandName, args);
			}
			if (string.Equals(commandName, "Audio"))
			{
				return HandleAudioInternally(commandName, args);
			}
			if (string.Equals(commandName, "MoveTo"))
			{
				return TryHandleMoveToInternally(commandName, args);
			}
			if (string.Equals(commandName, "LookAt"))
			{
				return TryHandleLookAtInternally(commandName, args);
			}
			if (string.Equals(commandName, "SendMessage"))
			{
				return HandleSendMessageInternally(commandName, args);
			}
			if (string.Equals(commandName, "SetActive"))
			{
				return HandleSetActiveInternally(commandName, args);
			}
			if (string.Equals(commandName, "SetEnabled"))
			{
				return HandleSetEnabledInternally(commandName, args);
			}
			if (string.Equals(commandName, "SetPortrait"))
			{
				return HandleSetPortraitInternally(commandName, args);
			}
			if (string.Equals(commandName, "SetContinueMode"))
			{
				return HandleSetContinueModeInternally(commandName, args);
			}
			if (string.Equals(commandName, "Continue"))
			{
				return HandleContinueInternally();
			}
			if (string.Equals(commandName, "SetVariable"))
			{
				return HandleSetVariableInternally(commandName, args);
			}
			if (string.Equals(commandName, "ShowAlert"))
			{
				return HandleShowAlertInternally(commandName, args);
			}
			if (string.Equals(commandName, "UpdateTracker"))
			{
				return HandleUpdateTrackerInternally();
			}
			return false;
		}

		private bool TryHandleCameraInternally(string commandName, string[] args)
		{
			float parameterAsFloat = SequencerTools.GetParameterAsFloat(args, 2, 0f);
			if (parameterAsFloat < 0.001f)
			{
				string text = SequencerTools.GetParameter(args, 0, "default");
				Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 1), speaker, listener);
				if (string.Equals(text, "default"))
				{
					text = SequencerTools.GetDefaultCameraAngle(subject);
				}
				bool flag = string.Equals(text, "original");
				Transform transform = (flag ? originalCamera.transform : ((!(cameraAngles != null)) ? null : cameraAngles.transform.Find(text)));
				bool flag2 = true;
				if (transform == null)
				{
					flag2 = false;
					GameObject gameObject = GameObject.Find(text);
					if (gameObject != null)
					{
						transform = gameObject.transform;
					}
				}
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: Camera({1}, {2}, {3}s)", "Dialogue System", text, Tools.GetObjectName(subject), parameterAsFloat));
				}
				if (transform == null && DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: Camera angle '{1}' wasn't found.", new object[2] { "Dialogue System", text }));
				}
				if (subject == null && DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: Camera subject '{1}' wasn't found.", new object[2]
					{
						"Dialogue System",
						SequencerTools.GetParameter(args, 1)
					}));
				}
				TakeCameraControl();
				if (flag)
				{
					SequencerCameraTransform.rotation = OriginalCameraRotation;
					SequencerCameraTransform.position = OriginalCameraPosition;
				}
				else if (transform != null && subject != null)
				{
					Transform sequencerCameraTransform = SequencerCameraTransform;
					if (flag2)
					{
						sequencerCameraTransform.rotation = subject.rotation * transform.localRotation;
						sequencerCameraTransform.position = subject.position + subject.rotation * transform.localPosition;
					}
					else
					{
						sequencerCameraTransform.rotation = transform.rotation;
						sequencerCameraTransform.position = transform.position;
					}
				}
				return true;
			}
			return false;
		}

		private bool HandleAnimationInternally(string commandName, string[] args, out float duration)
		{
			duration = 0f;
			if (args != null && args.Length > 2)
			{
				return false;
			}
			string parameter = SequencerTools.GetParameter(args, 0);
			Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 1), speaker, listener);
			Animation animation = ((!(subject == null)) ? subject.GetComponent<Animation>() : null);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: Animation({1}, {2})", new object[3]
				{
					"Dialogue System",
					parameter,
					Tools.GetObjectName(subject)
				}));
			}
			if (subject == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: Animation() command: subject is null.", new object[1] { "Dialogue System" }));
				}
			}
			else if (animation == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: Animation() command: no Animation component found on {1}.", new object[2] { "Dialogue System", subject.name }));
				}
			}
			else if (string.IsNullOrEmpty(parameter))
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: Animation() command: Animation name is blank.", new object[1] { "Dialogue System" }));
				}
			}
			else
			{
				animation.CrossFade(parameter);
				duration = animation[parameter].length;
			}
			return true;
		}

		private bool HandleAnimatorControllerInternally(string commandName, string[] args)
		{
			string parameter = SequencerTools.GetParameter(args, 0);
			Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 1), speaker, listener);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: AnimatorController({1}, {2})", new object[3]
				{
					"Dialogue System",
					parameter,
					Tools.GetObjectName(subject)
				}));
			}
			RuntimeAnimatorController runtimeAnimatorController = null;
			try
			{
				runtimeAnimatorController = UnityEngine.Object.Instantiate(DialogueManager.LoadAsset(parameter)) as RuntimeAnimatorController;
			}
			catch (Exception)
			{
			}
			if (subject == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorController() command: subject is null.", new object[1] { "Dialogue System" }));
				}
			}
			else if (runtimeAnimatorController == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorController() command: failed to load animator controller '{1}'.", new object[2] { "Dialogue System", parameter }));
				}
			}
			else
			{
				Animator componentInChildren = subject.GetComponentInChildren<Animator>();
				if (componentInChildren == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorController() command: No Animator component found on {1}.", new object[2] { "Dialogue System", subject.name }));
					}
				}
				else
				{
					componentInChildren.runtimeAnimatorController = runtimeAnimatorController;
				}
			}
			return true;
		}

		private bool TryHandleAnimatorLayerInternally(string commandName, string[] args)
		{
			float parameterAsFloat = SequencerTools.GetParameterAsFloat(args, 3, 0f);
			if (parameterAsFloat < 0.001f)
			{
				int parameterAsInt = SequencerTools.GetParameterAsInt(args, 0, 1);
				float parameterAsFloat2 = SequencerTools.GetParameterAsFloat(args, 1, 1f);
				Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 2), speaker, listener);
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: AnimatorLayer({1}, {2}, {3})", "Dialogue System", parameterAsInt, parameterAsFloat2, Tools.GetObjectName(subject)));
				}
				if (subject == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorLayer() command: subject is null.", new object[1] { "Dialogue System" }));
					}
				}
				else
				{
					Animator componentInChildren = subject.GetComponentInChildren<Animator>();
					if (componentInChildren == null)
					{
						if (DialogueDebug.LogWarnings)
						{
							Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorLayer(): No Animator component found on {1}.", new object[2] { "Dialogue System", subject.name }));
						}
					}
					else
					{
						componentInChildren.SetLayerWeight(parameterAsInt, parameterAsFloat2);
					}
				}
				return true;
			}
			return false;
		}

		private bool HandleAnimatorBoolInternally(string commandName, string[] args)
		{
			string parameter = SequencerTools.GetParameter(args, 0);
			bool parameterAsBool = SequencerTools.GetParameterAsBool(args, 1, defaultValue: true);
			Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 2), speaker, listener);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: AnimatorBool({1}, {2}, {3})", "Dialogue System", parameter, parameterAsBool, Tools.GetObjectName(subject)));
			}
			if (subject == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorBool() command: subject is null.", new object[1] { "Dialogue System" }));
				}
			}
			else if (string.IsNullOrEmpty(parameter))
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorBool() command: animator parameter name is blank.", new object[1] { "Dialogue System" }));
				}
			}
			else
			{
				Animator componentInChildren = subject.GetComponentInChildren<Animator>();
				if (componentInChildren == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: No Animator component found on {1}.", new object[2] { "Dialogue System", subject.name }));
					}
				}
				else
				{
					componentInChildren.SetBool(parameter, parameterAsBool);
				}
			}
			return true;
		}

		private bool HandleAnimatorIntInternally(string commandName, string[] args)
		{
			string parameter = SequencerTools.GetParameter(args, 0);
			int parameterAsInt = SequencerTools.GetParameterAsInt(args, 1, 1);
			Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 2), speaker, listener);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: AnimatorInt({1}, {2}, {3})", "Dialogue System", parameter, parameterAsInt, Tools.GetObjectName(subject)));
			}
			if (subject == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorInt() command: subject is null.", new object[1] { "Dialogue System" }));
				}
			}
			else if (string.IsNullOrEmpty(parameter))
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorInt() command: animator parameter name is blank.", new object[1] { "Dialogue System" }));
				}
			}
			else
			{
				Animator componentInChildren = subject.GetComponentInChildren<Animator>();
				if (componentInChildren == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: No Animator component found on {1}.", new object[2] { "Dialogue System", subject.name }));
					}
				}
				else
				{
					componentInChildren.SetInteger(parameter, parameterAsInt);
				}
			}
			return true;
		}

		private bool TryHandleAnimatorFloatInternally(string commandName, string[] args)
		{
			float parameterAsFloat = SequencerTools.GetParameterAsFloat(args, 3, 0f);
			if (parameterAsFloat < 0.001f)
			{
				string parameter = SequencerTools.GetParameter(args, 0);
				float parameterAsFloat2 = SequencerTools.GetParameterAsFloat(args, 1, 1f);
				Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 2), speaker, listener);
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: AnimatorFloat({1}, {2}, {3})", "Dialogue System", parameter, parameterAsFloat2, Tools.GetObjectName(subject)));
				}
				if (subject == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorFloat() command: subject is null.", new object[1] { "Dialogue System" }));
					}
				}
				else if (string.IsNullOrEmpty(parameter))
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorFloat() command: animator parameter name is blank.", new object[1] { "Dialogue System" }));
					}
				}
				else
				{
					Animator componentInChildren = subject.GetComponentInChildren<Animator>();
					if (componentInChildren == null)
					{
						if (DialogueDebug.LogWarnings)
						{
							Debug.LogWarning(string.Format("{0}: Sequencer: No Animator component found on {1}.", new object[2] { "Dialogue System", subject.name }));
						}
					}
					else
					{
						componentInChildren.SetFloat(parameter, parameterAsFloat2);
					}
				}
				return true;
			}
			return false;
		}

		private bool HandleAnimatorTriggerInternally(string commandName, string[] args)
		{
			string parameter = SequencerTools.GetParameter(args, 0);
			Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 1), speaker, listener);
			Animator animator = ((!(subject != null)) ? null : subject.GetComponentInChildren<Animator>());
			if (animator == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.Log(string.Format("{0}: Sequencer: AnimatorTrigger({1}, {2}): No Animator found on {2}", new object[3]
					{
						"Dialogue System",
						parameter,
						(!(subject != null)) ? SequencerTools.GetParameter(args, 1) : subject.name
					}));
				}
			}
			else if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: AnimatorTrigger({1}, {2})", new object[3] { "Dialogue System", parameter, subject }));
			}
			if (animator != null)
			{
				animator.SetTrigger(parameter);
			}
			return true;
		}

		private bool HandleAnimatorPlayInternally(string commandName, string[] args)
		{
			string parameter = SequencerTools.GetParameter(args, 0);
			Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 1), speaker, listener);
			float parameterAsFloat = SequencerTools.GetParameterAsFloat(args, 2, 0f);
			int parameterAsInt = SequencerTools.GetParameterAsInt(args, 3, -1);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: AnimatorPlay({1}, {2}, fade={3}, layer={4})", "Dialogue System", parameter, Tools.GetObjectName(subject), parameterAsFloat, parameterAsInt));
			}
			if (subject == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorPlay() command: subject is null.", new object[1] { "Dialogue System" }));
				}
			}
			else if (string.IsNullOrEmpty(parameter))
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: AnimatorPlay() command: state name is blank.", new object[1] { "Dialogue System" }));
				}
			}
			else
			{
				Animator componentInChildren = subject.GetComponentInChildren<Animator>();
				if (componentInChildren == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: No Animator component found on {1}.", new object[2] { "Dialogue System", subject.name }));
					}
				}
				else if (Tools.ApproximatelyZero(parameterAsFloat))
				{
					componentInChildren.Play(parameter, parameterAsInt);
				}
				else
				{
					componentInChildren.CrossFade(parameter, parameterAsFloat, parameterAsInt);
				}
			}
			return true;
		}

		private bool HandleAudioInternally(string commandName, string[] args)
		{
			string parameter = SequencerTools.GetParameter(args, 0);
			Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 1), speaker, listener);
			if (SequencerTools.IsAudioMuted())
			{
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: Audio({1}, {2}): skipping; audio is muted", new object[3] { "Dialogue System", parameter, subject }));
				}
				return true;
			}
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: Audio({1}, {2})", new object[3] { "Dialogue System", parameter, subject }));
			}
			AudioClip audioClip = DialogueManager.LoadAsset(parameter) as AudioClip;
			if (audioClip == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Sequencer: Audio() command: clip '{1}' could not be found or loaded.", new object[2] { "Dialogue System", parameter }));
			}
			if (audioClip != null)
			{
				AudioSource audioSource = SequencerTools.GetAudioSource(subject);
				if (audioSource == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: Audio() command: can't find or add AudioSource to {1}.", new object[2] { "Dialogue System", subject.name }));
					}
				}
				else
				{
					audioSource.clip = audioClip;
					audioSource.Play();
				}
			}
			return true;
		}

		private bool TryHandleMoveToInternally(string commandName, string[] args)
		{
			float parameterAsFloat = SequencerTools.GetParameterAsFloat(args, 2, 0f);
			if (parameterAsFloat < 0.001f)
			{
				Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 0), speaker, listener);
				Transform subject2 = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 1), speaker, listener);
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: MoveTo({1}, {2}, {3})", "Dialogue System", subject, subject2, parameterAsFloat));
				}
				if (subject2 == null && DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: MoveTo() command: subject is null.", new object[1] { "Dialogue System" }));
				}
				if (subject == null && DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: MoveTo() command: target is null.", new object[1] { "Dialogue System" }));
				}
				if (subject2 != null && subject != null)
				{
					subject2.position = subject.position;
					subject2.rotation = subject.rotation;
				}
				return true;
			}
			return false;
		}

		private bool TryHandleLookAtInternally(string commandName, string[] args)
		{
			float parameterAsFloat = SequencerTools.GetParameterAsFloat(args, 2, 0f);
			bool yAxisOnly = string.Compare(SequencerTools.GetParameter(args, 3), "allAxes", StringComparison.OrdinalIgnoreCase) != 0;
			if (parameterAsFloat < 0.001f)
			{
				if (args == null || (args.Length == 1 && string.IsNullOrEmpty(args[0])))
				{
					if (speaker != null && listener != null)
					{
						if (DialogueDebug.LogInfo)
						{
							Debug.Log(string.Format("{0}: Sequencer: LookAt() [speaker<->listener]", new object[1] { "Dialogue System" }));
						}
						DoLookAt(speaker, listener.position, yAxisOnly);
						DoLookAt(listener, speaker.position, yAxisOnly);
					}
				}
				else
				{
					Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 0), speaker, listener);
					Transform subject2 = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 1), speaker, listener);
					if (DialogueDebug.LogInfo)
					{
						Debug.Log(string.Format("{0}: Sequencer: LookAt({1}, {2}, {3})", "Dialogue System", subject, subject2, parameterAsFloat));
					}
					if (subject2 == null && DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: LookAt() command: subject is null.", new object[1] { "Dialogue System" }));
					}
					if (subject == null && DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: LookAt() command: target is null.", new object[1] { "Dialogue System" }));
					}
					if (subject2 != subject && subject2 != null && subject != null)
					{
						DoLookAt(subject2, subject.position, yAxisOnly);
					}
				}
				return true;
			}
			return false;
		}

		private void DoLookAt(Transform subject, Vector3 position, bool yAxisOnly)
		{
			if (yAxisOnly)
			{
				subject.LookAt(new Vector3(position.x, subject.position.y, position.z));
			}
			else
			{
				subject.LookAt(position);
			}
		}

		private bool HandleSendMessageInternally(string commandName, string[] args)
		{
			string parameter = SequencerTools.GetParameter(args, 0);
			string parameter2 = SequencerTools.GetParameter(args, 1);
			string parameter3 = SequencerTools.GetParameter(args, 2);
			bool flag = string.Equals(parameter3, "everyone", StringComparison.OrdinalIgnoreCase);
			Transform transform = ((!flag) ? SequencerTools.GetSubject(SequencerTools.GetParameter(args, 2), speaker, listener) : DialogueManager.Instance.transform);
			bool flag2 = string.Equals(SequencerTools.GetParameter(args, 3), "broadcast", StringComparison.OrdinalIgnoreCase);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: SendMessage({1}, {2}, {3}, {4})", "Dialogue System", parameter, parameter2, transform, SequencerTools.GetParameter(args, 3)));
			}
			if (transform == null && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Sequencer: SendMessage() command: subject is null.", new object[1] { "Dialogue System" }));
			}
			if (string.IsNullOrEmpty(parameter) && DialogueDebug.LogWarnings)
			{
				Debug.LogWarning(string.Format("{0}: Sequencer: SendMessage() command: message is blank.", new object[1] { "Dialogue System" }));
			}
			if (transform != null && !string.IsNullOrEmpty(parameter))
			{
				if (flag)
				{
					Tools.SendMessageToEveryone(parameter, parameter2);
				}
				else if (flag2)
				{
					transform.BroadcastMessage(parameter, parameter2, SendMessageOptions.DontRequireReceiver);
				}
				else
				{
					transform.SendMessage(parameter, parameter2, SendMessageOptions.DontRequireReceiver);
				}
			}
			return true;
		}

		private bool HandleSetActiveInternally(string commandName, string[] args)
		{
			GameObject gameObject = SequencerTools.FindSpecifier(SequencerTools.GetParameter(args, 0));
			string parameter = SequencerTools.GetParameter(args, 1);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: SetActive({1}, {2})", new object[3] { "Dialogue System", gameObject, parameter }));
			}
			if (gameObject == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: SetActive() command: subject '{1}' is null.", new object[2]
					{
						"Dialogue System",
						(args.Length <= 0) ? string.Empty : args[0]
					}));
				}
			}
			else if (gameObject == speaker || gameObject == listener)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: SetActive() command: subject '{1}' cannot be speaker or listener.", new object[2]
					{
						"Dialogue System",
						(args.Length <= 0) ? string.Empty : args[0]
					}));
				}
			}
			else
			{
				bool active = true;
				if (!string.IsNullOrEmpty(parameter))
				{
					if (string.Equals(parameter.ToLower(), "false"))
					{
						active = false;
					}
					else if (string.Equals(parameter.ToLower(), "flip"))
					{
						active = !gameObject.activeSelf;
					}
				}
				gameObject.SetActive(active);
			}
			return true;
		}

		private bool HandleSetEnabledInternally(string commandName, string[] args)
		{
			string parameter = SequencerTools.GetParameter(args, 0);
			string parameter2 = SequencerTools.GetParameter(args, 1);
			Transform subject = SequencerTools.GetSubject(SequencerTools.GetParameter(args, 2), speaker, listener);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: SetEnabled({1}, {2}, {3})", "Dialogue System", parameter, parameter2, subject));
			}
			if (subject == null)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: SetEnabled() command: subject is null.", new object[1] { "Dialogue System" }));
				}
			}
			else
			{
				Component component = subject.GetComponent(parameter);
				if (component == null)
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: SetEnabled() command: component '{1}' not found on {2}.", new object[3] { "Dialogue System", parameter, subject.name }));
					}
				}
				else
				{
					Toggle state = Toggle.True;
					if (!string.IsNullOrEmpty(parameter2))
					{
						if (string.Equals(parameter2.ToLower(), "false"))
						{
							state = Toggle.False;
						}
						else if (string.Equals(parameter2.ToLower(), "flip"))
						{
							state = Toggle.Flip;
						}
					}
					Tools.SetComponentEnabled(component, state);
				}
			}
			return true;
		}

		private bool HandleSetPortraitInternally(string commandName, string[] args)
		{
			string parameter = SequencerTools.GetParameter(args, 0);
			string parameter2 = SequencerTools.GetParameter(args, 1);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: SetPortrait({1}, {2})", new object[3] { "Dialogue System", parameter, parameter2 }));
			}
			Actor actor = DialogueManager.MasterDatabase.GetActor(parameter);
			bool flag = string.Equals(parameter2, "default");
			bool flag2 = parameter2?.StartsWith("pic=") ?? false;
			Texture2D texture2D = null;
			if (flag)
			{
				texture2D = null;
			}
			else if (flag2)
			{
				string text = parameter2.Substring("pic=".Length);
				if (!int.TryParse(text, out var result))
				{
					if (DialogueLua.DoesVariableExist(text))
					{
						result = DialogueLua.GetVariable(text).AsInt;
					}
					else
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: SetPortrait() command: pic variable '{1}' not found.", new object[2] { "Dialogue System", text }));
					}
				}
				texture2D = actor.GetPortraitTexture(result);
			}
			else
			{
				texture2D = DialogueManager.LoadAsset(parameter2) as Texture2D;
			}
			if (DialogueDebug.LogWarnings)
			{
				if (actor == null)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: SetPortrait() command: actor '{1}' not found.", new object[2] { "Dialogue System", parameter }));
				}
				if (texture2D == null && !flag)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: SetPortrait() command: texture '{1}' not found.", new object[2] { "Dialogue System", parameter2 }));
				}
			}
			if (actor != null)
			{
				if (flag)
				{
					DialogueLua.SetActorField(parameter, "Current Portrait", string.Empty);
				}
				else if (texture2D != null)
				{
					DialogueLua.SetActorField(parameter, "Current Portrait", parameter2);
				}
				DialogueManager.Instance.SetActorPortraitTexture(parameter, texture2D);
			}
			return true;
		}

		private bool HandleSetContinueModeInternally(string commandName, string[] args)
		{
			if (args == null || args.Length < 1)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: SetContinueMode(true|false|original) requires a true/false/original parameter", new object[1] { "Dialogue System" }));
				}
				return true;
			}
			string parameter = SequencerTools.GetParameter(args, 0);
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: SetContinueMode({1})", new object[2] { "Dialogue System", parameter }));
			}
			if (DialogueManager.Instance == null || DialogueManager.DisplaySettings == null || DialogueManager.DisplaySettings.subtitleSettings == null)
			{
				return true;
			}
			if (string.Equals(parameter, "true", StringComparison.OrdinalIgnoreCase))
			{
				savedContinueButtonMode = DialogueManager.DisplaySettings.subtitleSettings.continueButton;
				DialogueManager.DisplaySettings.subtitleSettings.continueButton = DisplaySettings.SubtitleSettings.ContinueButtonMode.Always;
			}
			else if (string.Equals(parameter, "false", StringComparison.OrdinalIgnoreCase))
			{
				savedContinueButtonMode = DialogueManager.DisplaySettings.subtitleSettings.continueButton;
				DialogueManager.DisplaySettings.subtitleSettings.continueButton = DisplaySettings.SubtitleSettings.ContinueButtonMode.Never;
			}
			else
			{
				if (!string.Equals(parameter, "original", StringComparison.OrdinalIgnoreCase))
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Sequencer: SetContinueMode(true|false|original) requires a true/false/original parameter", new object[1] { "Dialogue System" }));
					}
					return true;
				}
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: SetContinueMode({1}): Restoring original mode {2}", new object[3] { "Dialogue System", parameter, savedContinueButtonMode }));
				}
				DialogueManager.DisplaySettings.subtitleSettings.continueButton = savedContinueButtonMode;
			}
			if (DialogueManager.ConversationView != null)
			{
				DialogueManager.ConversationView.SetupContinueButton();
			}
			return true;
		}

		private bool HandleContinueInternally()
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: Sequencer: Continue()", new object[1] { "Dialogue System" }));
			}
			DialogueManager.Instance.BroadcastMessage("OnConversationContinueAll", SendMessageOptions.DontRequireReceiver);
			return true;
		}

		private bool HandleSetVariableInternally(string commandName, string[] args)
		{
			if (args == null || args.Length < 2)
			{
				if (DialogueDebug.LogWarnings)
				{
					Debug.LogWarning(string.Format("{0}: Sequencer: SetVariable(variableName, value) requires two parameters", new object[1] { "Dialogue System" }));
				}
			}
			else
			{
				string parameter = SequencerTools.GetParameter(args, 0);
				string parameter2 = SequencerTools.GetParameter(args, 1);
				if (DialogueDebug.LogInfo)
				{
					Debug.Log(string.Format("{0}: Sequencer: SetVariable({1}, {2})", new object[3] { "Dialogue System", parameter, parameter2 }));
				}
				float result2;
				if (bool.TryParse(parameter2, out var result))
				{
					DialogueLua.SetVariable(parameter, result);
				}
				else if (float.TryParse(parameter2, out result2))
				{
					DialogueLua.SetVariable(parameter, result2);
				}
				else
				{
					DialogueLua.SetVariable(parameter, parameter2);
				}
			}
			return true;
		}

		private bool HandleShowAlertInternally(string commandName, string[] args)
		{
			bool flag = args.Length > 0 && !string.IsNullOrEmpty(args[0]);
			float num = ((!flag) ? 0f : SequencerTools.GetParameterAsFloat(args, 0, 0f));
			if (DialogueDebug.LogInfo)
			{
				if (flag)
				{
					Debug.Log(string.Format("{0}: Sequencer: ShowAlert({1})", new object[2] { "Dialogue System", num }));
				}
				else
				{
					Debug.Log(string.Format("{0}: Sequencer: ShowAlert()", new object[1] { "Dialogue System" }));
				}
			}
			try
			{
				string asString = Lua.Run("return Variable['Alert']").AsString;
				if (!string.IsNullOrEmpty(asString))
				{
					Lua.Run("Variable['Alert'] = ''");
					if (flag)
					{
						DialogueManager.ShowAlert(asString, num);
					}
					else
					{
						DialogueManager.ShowAlert(asString);
					}
				}
			}
			catch (Exception)
			{
			}
			return true;
		}

		private bool HandleUpdateTrackerInternally()
		{
			Debug.Log(string.Format("{0}: Sequencer: UpdateTracker()", new object[1] { "Dialogue System" }));
			DialogueManager.SendUpdateTracker();
			return true;
		}
	}
}
