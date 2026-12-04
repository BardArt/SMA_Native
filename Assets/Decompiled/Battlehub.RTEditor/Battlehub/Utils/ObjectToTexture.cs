using System;
using UnityEngine;

namespace Battlehub.Utils
{
	public class ObjectToTexture : MonoBehaviour
	{
		public Camera Camera;

		[HideInInspector]
		public int objectImageLayer;

		public bool DestroyScripts = true;

		public int snapshotTextureWidth = 128;

		public int snapshotTextureHeight = 128;

		public Vector3 defaultPosition = new Vector3(0f, 0f, 0f);

		public Vector3 defaultRotation = new Vector3(26f, 135f, -24f);

		public Vector3 defaultScale = new Vector3(1f, 1f, 1f);

		private void Awake()
		{
			if (Camera == null)
			{
				Camera = GetComponent<Camera>();
			}
			Camera.enabled = false;
		}

		private void SetLayerRecursively(GameObject o, int layer)
		{
			Transform[] componentsInChildren = o.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = layer;
			}
		}

		public Texture2D TakeObjectSnapshot(GameObject prefab, GameObject fallback)
		{
			return TakeObjectSnapshot(prefab, fallback, defaultPosition, Quaternion.Euler(defaultRotation), defaultScale);
		}

		public Texture2D TakeObjectSnapshot(GameObject prefab, GameObject fallback, Vector3 position)
		{
			return TakeObjectSnapshot(prefab, fallback, position, Quaternion.Euler(defaultRotation), defaultScale);
		}

		public Texture2D TakeObjectSnapshot(GameObject prefab, GameObject fallback, Vector3 position, Quaternion rotation, Vector3 scale)
		{
			if (Camera == null)
			{
				throw new InvalidOperationException("Object Image Camera must be set");
			}
			if (objectImageLayer < 0 || objectImageLayer > 31)
			{
				throw new InvalidOperationException("Object Image Layer must specify a valid layer between 0 and 31");
			}
			bool activeSelf = prefab.activeSelf;
			prefab.SetActive(value: false);
			GameObject gameObject = UnityEngine.Object.Instantiate(prefab, position, rotation * Quaternion.Inverse(prefab.transform.rotation));
			if (DestroyScripts)
			{
				MonoBehaviour[] componentsInChildren = gameObject.GetComponentsInChildren<MonoBehaviour>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (!(componentsInChildren[i] == null) && !componentsInChildren[i].GetType().FullName.StartsWith("UnityEngine"))
					{
						UnityEngine.Object.DestroyImmediate(componentsInChildren[i]);
					}
				}
			}
			prefab.SetActive(activeSelf);
			Renderer[] array = gameObject.GetComponentsInChildren<Renderer>(includeInactive: false);
			if (array.Length == 0 && fallback != null)
			{
				UnityEngine.Object.DestroyImmediate(gameObject);
				gameObject = UnityEngine.Object.Instantiate(fallback, position, rotation);
				array = new Renderer[1] { fallback.GetComponentInChildren<Renderer>(includeInactive: false) };
			}
			Texture2D texture2D = null;
			if (array.Length != 0)
			{
				Bounds bounds = gameObject.CalculateBounds();
				float num = Camera.fieldOfView * (MathF.PI / 180f);
				float num2 = Mathf.Max(bounds.extents.y, bounds.extents.x, bounds.extents.z);
				float num3 = Mathf.Abs(num2 / Mathf.Sin(num / 2f));
				gameObject.SetActive(value: true);
				for (int j = 0; j < array.Length; j++)
				{
					array[j].gameObject.SetActive(value: true);
				}
				position += bounds.center;
				Camera.transform.position = position - num3 * Camera.transform.forward;
				Camera.orthographicSize = num2;
				SetLayerRecursively(gameObject, objectImageLayer);
				Camera.targetTexture = RenderTexture.GetTemporary(snapshotTextureWidth, snapshotTextureHeight, 24);
				Camera.enabled = true;
				Camera.Render();
				Camera.enabled = false;
				RenderTexture active = RenderTexture.active;
				RenderTexture.active = Camera.targetTexture;
				texture2D = new Texture2D(Camera.targetTexture.width, Camera.targetTexture.height);
				texture2D.ReadPixels(new Rect(0f, 0f, Camera.targetTexture.width, Camera.targetTexture.height), 0, 0);
				texture2D.Apply();
				RenderTexture.active = active;
				RenderTexture.ReleaseTemporary(Camera.targetTexture);
			}
			UnityEngine.Object.DestroyImmediate(gameObject);
			return texture2D;
		}
	}
}
