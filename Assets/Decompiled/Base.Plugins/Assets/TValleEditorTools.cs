using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets
{
	public static class TValleEditorTools
	{
		public static void Destroy(UnityEngine.Object obj)
		{
			if (!(obj == null))
			{
				UnityEngine.Object.Destroy(obj);
			}
		}

		public static List<TMapa> CargarTodosLosMapasDeTipo<TMapa>() where TMapa : ScriptableObject
		{
			if (Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			if (!Application.isEditor)
			{
				throw new InvalidOperationException();
			}
			return new List<TMapa>();
		}

		public static void SaveUndo(UnityEngine.Object obj)
		{
		}

		public static void SaveUndo(UnityEngine.Object[] objs, string name)
		{
		}

		public static void PrefabSetDirtyV2(UnityEngine.Object obj)
		{
		}

		public static void SetDirty(ScriptableObject obj)
		{
		}

		public static void SetDirty(UnityEngine.Object obj)
		{
		}

		[Obsolete("", true)]
		public static void PrefabSetDirty(UnityEngine.Object obj)
		{
		}

		public static bool IsPersistent(UnityEngine.Object obj)
		{
			if (obj == null)
			{
				return false;
			}
			Component component = obj as Component;
			if (component != null)
			{
				return !component.gameObject.scene.IsValid();
			}
			GameObject gameObject = obj as GameObject;
			if (gameObject != null)
			{
				return !gameObject.scene.IsValid();
			}
			return false;
		}

		public static string Ruta(UnityEngine.Object obj)
		{
			return null;
		}

		private static string RutaEnScena(Transform target)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Insert(0, target.name);
			Transform transform = target;
			while (transform.parent != null)
			{
				transform = transform.parent;
				stringBuilder.Insert(0, '.');
				stringBuilder.Insert(0, transform.name);
			}
			return stringBuilder.ToString();
		}
	}
}
