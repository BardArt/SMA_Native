using System;
using System.Collections;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PixelCrushers.DialogueSystem
{
	public static class Tools
	{
		public static int maxHardFindRecursion = 256;

		private static CursorLockMode previousLockMode = CursorLockMode.Locked;

		public static string loadedLevelName => SceneManager.GetActiveScene().name;

		public static bool IsPrefab(GameObject go)
		{
			if (go == null)
			{
				return false;
			}
			if (go.activeInHierarchy)
			{
				return false;
			}
			if (go.transform.parent != null && go.transform.parent.gameObject.activeSelf)
			{
				return false;
			}
			GameObject[] array = UnityEngine.Object.FindObjectsOfType<GameObject>();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == go)
				{
					return false;
				}
			}
			return true;
		}

		public static byte HexToByte(string hex)
		{
			return byte.Parse(hex, NumberStyles.HexNumber);
		}

		public static bool IsNumber(object o)
		{
			return o is int || o is float || o is double;
		}

		public static int StringToInt(string s)
		{
			int result = 0;
			int.TryParse(s, out result);
			return result;
		}

		public static float StringToFloat(string s)
		{
			float result = 0f;
			float.TryParse(s, out result);
			return result;
		}

		public static bool StringToBool(string s)
		{
			return string.Compare(s, "True", StringComparison.OrdinalIgnoreCase) == 0;
		}

		public static bool IsStringNullOrEmptyOrWhitespace(string s)
		{
			return string.IsNullOrEmpty(s) || string.IsNullOrEmpty(s.Trim());
		}

		public static string GetObjectName(UnityEngine.Object o)
		{
			return (!(o != null)) ? "null" : o.name;
		}

		public static string GetGameObjectName(Component c)
		{
			return (!(c == null)) ? c.name : string.Empty;
		}

		public static string GetFullName(GameObject go)
		{
			string text = string.Empty;
			if (go != null)
			{
				text = go.name;
				Transform parent = go.transform.parent;
				while (parent != null)
				{
					text = parent.name + '.' + text;
					parent = parent.parent;
				}
			}
			return text;
		}

		public static Transform Select(params Transform[] args)
		{
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] != null)
				{
					return args[i];
				}
			}
			return null;
		}

		public static MonoBehaviour Select(params MonoBehaviour[] args)
		{
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] != null)
				{
					return args[i];
				}
			}
			return null;
		}

		public static void SendMessageToEveryone(string message)
		{
			GameObject[] array = UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
			foreach (GameObject gameObject in array)
			{
				gameObject.SendMessage(message, SendMessageOptions.DontRequireReceiver);
			}
		}

		public static void SendMessageToEveryone(string message, string arg)
		{
			GameObject[] array = UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
			foreach (GameObject gameObject in array)
			{
				gameObject.SendMessage(message, arg, SendMessageOptions.DontRequireReceiver);
			}
		}

		public static IEnumerator SendMessageToEveryoneAsync(string message, int gameObjectsPerFrame)
		{
			GameObject[] gameObjects = UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
			int count = 0;
			foreach (GameObject go in gameObjects)
			{
				go.SendMessage(message, SendMessageOptions.DontRequireReceiver);
				count++;
				if (count >= gameObjectsPerFrame)
				{
					count = 0;
					yield return null;
				}
			}
		}

		public static void SetGameObjectActive(Component component, bool value)
		{
			if (component != null)
			{
				component.gameObject.SetActive(value);
			}
		}

		public static bool ApproximatelyZero(float x)
		{
			return x < 0.0001f;
		}

		public static Color WebColor(string colorCode)
		{
			byte r = (byte)((colorCode.Length > 2) ? HexToByte(colorCode.Substring(1, 2)) : 0);
			byte g = (byte)((colorCode.Length > 4) ? HexToByte(colorCode.Substring(3, 2)) : 0);
			byte b = (byte)((colorCode.Length > 6) ? HexToByte(colorCode.Substring(5, 2)) : 0);
			return new Color32(r, g, b, byte.MaxValue);
		}

		public static string ToWebColor(Color color)
		{
			return $"#{(int)(255f * color.r):x2}{(int)(255f * color.g):x2}{(int)(255f * color.b):x2}{(int)(255f * color.a):x2}";
		}

		public static string StripRichTextCodes(string s)
		{
			if (!s.Contains("<"))
			{
				return s;
			}
			return Regex.Replace(s, "<b>|</b>|<i>|</i>|<color=[#]\\w+>|</color>", string.Empty);
		}

		public static bool IsClipInAnimations(Animation animation, string clipName)
		{
			if (animation != null)
			{
				foreach (AnimationState item in animation)
				{
					if (string.Equals(item.name, clipName))
					{
						return true;
					}
				}
			}
			return false;
		}

		public static GameObject GameObjectHardFind(string str)
		{
			GameObject gameObject = null;
			GameObject[] array = UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
			foreach (GameObject gameObject2 in array)
			{
				if (gameObject2.transform.parent == null)
				{
					gameObject = GameObjectHardFind(gameObject2, str, 0, 0);
					if (gameObject != null)
					{
						break;
					}
				}
			}
			return gameObject;
		}

		public static GameObject GameObjectHardFind(string str, string tag)
		{
			GameObject gameObject = null;
			GameObject[] array = GameObject.FindGameObjectsWithTag(tag);
			foreach (GameObject item in array)
			{
				gameObject = GameObjectHardFind(item, str, 0, 0);
				if (gameObject != null)
				{
					break;
				}
			}
			return gameObject;
		}

		private static GameObject GameObjectHardFind(GameObject item, string str, int index, int recursionDepth)
		{
			if (recursionDepth > maxHardFindRecursion)
			{
				return null;
			}
			if (index == 0 && item.name == str)
			{
				return item;
			}
			if (index < item.transform.childCount)
			{
				GameObject gameObject = GameObjectHardFind(item.transform.GetChild(index).gameObject, str, 0, recursionDepth + 1);
				if (gameObject == null)
				{
					return GameObjectHardFind(item, str, ++index, recursionDepth + 1);
				}
				return gameObject;
			}
			return null;
		}

		public static T GetComponentAnywhere<T>(GameObject gameObject) where T : Component
		{
			if (!gameObject)
			{
				return (T)null;
			}
			T componentInChildren = gameObject.GetComponentInChildren<T>();
			if ((bool)componentInChildren)
			{
				return componentInChildren;
			}
			Transform parent = gameObject.transform.parent;
			while (!componentInChildren && (bool)parent)
			{
				componentInChildren = parent.GetComponentInChildren<T>();
				parent = parent.parent;
			}
			return componentInChildren;
		}

		public static float GetGameObjectHeight(GameObject gameObject)
		{
			CharacterController component = gameObject.GetComponent<CharacterController>();
			if (component != null)
			{
				return component.height;
			}
			CapsuleCollider component2 = gameObject.GetComponent<CapsuleCollider>();
			if (component2 != null)
			{
				return component2.height;
			}
			BoxCollider component3 = gameObject.GetComponent<BoxCollider>();
			if (component3 != null)
			{
				return component3.center.y + component3.size.y;
			}
			SphereCollider component4 = gameObject.GetComponent<SphereCollider>();
			if (component4 != null)
			{
				return component4.center.y + component4.radius;
			}
			return 0f;
		}

		public static void SetComponentEnabled(Component component, Toggle state)
		{
			if (component == null)
			{
				return;
			}
			bool flag;
			if (component is Renderer)
			{
				Renderer renderer = component as Renderer;
				flag = (renderer.enabled = ToggleTools.GetNewValue(renderer.enabled, state));
			}
			else if (component is Collider)
			{
				Collider collider = component as Collider;
				flag = (collider.enabled = ToggleTools.GetNewValue(collider.enabled, state));
			}
			else if (component is Animation)
			{
				Animation animation = component as Animation;
				flag = (animation.enabled = ToggleTools.GetNewValue(animation.enabled, state));
			}
			else if (component is Animator)
			{
				Animator animator = component as Animator;
				flag = (animator.enabled = ToggleTools.GetNewValue(animator.enabled, state));
			}
			else if (component is AudioSource)
			{
				AudioSource audioSource = component as AudioSource;
				flag = (audioSource.enabled = ToggleTools.GetNewValue(audioSource.enabled, state));
			}
			else
			{
				if (!(component is Behaviour))
				{
					if (DialogueDebug.LogWarnings)
					{
						Debug.LogWarning(string.Format("{0}: Don't know how to enable/disable {1}.{2}", new object[3]
						{
							"Dialogue System",
							component.name,
							component.GetType().Name
						}));
					}
					return;
				}
				Behaviour behaviour = component as Behaviour;
				flag = (behaviour.enabled = ToggleTools.GetNewValue(behaviour.enabled, state));
			}
			if (DialogueDebug.LogInfo)
			{
				Debug.Log(string.Format("{0}: {1}.{2}.enabled = {3}", "Dialogue System", component.name, component.GetType().Name, flag));
			}
		}

		public static bool IsCursorActive()
		{
			return IsCursorVisible() && !IsCursorLocked();
		}

		public static void SetCursorActive(bool value)
		{
			ShowCursor(value);
			LockCursor(!value);
		}

		public static bool IsCursorVisible()
		{
			return Cursor.visible;
		}

		public static bool IsCursorLocked()
		{
			return Cursor.lockState != CursorLockMode.None;
		}

		public static void ShowCursor(bool value)
		{
			Cursor.visible = value;
		}

		public static void LockCursor(bool value)
		{
			if (!value && IsCursorLocked())
			{
				previousLockMode = Cursor.lockState;
			}
			Cursor.lockState = (value ? previousLockMode : CursorLockMode.None);
		}

		public static void LoadLevel(int index)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log("Dialogue System: Loading level #" + index);
			}
			SceneManager.LoadScene(index);
		}

		public static void LoadLevel(string name)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log("Dialogue System: Loading level " + name);
			}
			SceneManager.LoadScene(name);
		}

		public static AsyncOperation LoadLevelAsync(string name)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log("Dialogue System: Asynchronously loading level " + name);
			}
			return SceneManager.LoadSceneAsync(name);
		}

		public static AsyncOperation LoadLevelAsync(int index)
		{
			if (DialogueDebug.LogInfo)
			{
				Debug.Log("Dialogue System: Asynchronously loading level " + index);
			}
			return SceneManager.LoadSceneAsync(index);
		}
	}
}
