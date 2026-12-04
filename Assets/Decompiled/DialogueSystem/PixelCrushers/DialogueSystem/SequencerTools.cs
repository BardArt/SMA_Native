using System;
using UnityEngine;

namespace PixelCrushers.DialogueSystem
{
	public static class SequencerTools
	{
		public static Transform GetSubject(string specifier, Transform speaker, Transform listener, Transform defaultSubject = null)
		{
			if (string.IsNullOrEmpty(specifier))
			{
				return defaultSubject ?? speaker;
			}
			if (string.Compare(specifier, "speaker", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return speaker;
			}
			if (string.Compare(specifier, "listener", StringComparison.OrdinalIgnoreCase) == 0)
			{
				return listener;
			}
			GameObject gameObject = FindSpecifier(specifier);
			return (!(gameObject != null)) ? defaultSubject : gameObject.transform;
		}

		public static GameObject FindSpecifier(string specifier, bool onlyActiveInScene = false)
		{
			Transform registeredActorTransform = CharacterInfo.GetRegisteredActorTransform(specifier);
			if (registeredActorTransform != null)
			{
				return registeredActorTransform.gameObject;
			}
			GameObject gameObject = GameObject.Find(specifier);
			if (gameObject != null)
			{
				return gameObject;
			}
			if (onlyActiveInScene)
			{
				return null;
			}
			gameObject = Tools.GameObjectHardFind(specifier);
			if (gameObject != null)
			{
				return gameObject;
			}
			GameObject[] array = Resources.FindObjectsOfTypeAll(typeof(GameObject)) as GameObject[];
			foreach (GameObject gameObject2 in array)
			{
				if (string.Compare(specifier, gameObject2.name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return gameObject2;
				}
			}
			return null;
		}

		public static string GetDefaultCameraAngle(Transform subject)
		{
			DefaultCameraAngle defaultCameraAngle = ((!(subject != null)) ? null : subject.GetComponentInChildren<DefaultCameraAngle>());
			return (!(defaultCameraAngle != null)) ? "Closeup" : defaultCameraAngle.cameraAngle;
		}

		public static string GetParameter(string[] parameters, int i, string defaultValue = null)
		{
			return (parameters == null || i >= parameters.Length) ? defaultValue : parameters[i];
		}

		public static T GetParameterAs<T>(string[] parameters, int i, T defaultValue)
		{
			try
			{
				return (parameters == null || i >= parameters.Length) ? defaultValue : ((T)Convert.ChangeType(parameters[i], typeof(T)));
			}
			catch (Exception)
			{
				return defaultValue;
			}
		}

		public static float GetParameterAsFloat(string[] parameters, int i, float defaultValue = 0f)
		{
			return GetParameterAs(parameters, i, defaultValue);
		}

		public static int GetParameterAsInt(string[] parameters, int i, int defaultValue = 0)
		{
			return GetParameterAs(parameters, i, defaultValue);
		}

		public static bool GetParameterAsBool(string[] parameters, int i, bool defaultValue = false)
		{
			return GetParameterAs(parameters, i, defaultValue);
		}

		public static AudioSource GetAudioSource(Transform subject)
		{
			GameObject gameObject = ((!(subject != null)) ? DialogueManager.Instance.gameObject : subject.gameObject);
			AudioSource component = gameObject.GetComponent<AudioSource>();
			return (!(component != null)) ? gameObject.AddComponent<AudioSource>() : component;
		}

		public static bool IsAudioMuted()
		{
			return DialogueLua.GetVariable("Mute").AsBool;
		}
	}
}
