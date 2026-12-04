using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace NodeEditorFramework.Utilities
{
	public static class GUIScaleUtility
	{
		private static bool compabilityMode;

		private static bool initiated;

		private static Func<Rect> GetTopRectDelegate;

		private static Func<Rect> topmostRectDelegate;

		private static List<List<Rect>> rectStackGroups;

		private static List<Matrix4x4> GUIMatrices;

		private static List<bool> adjustedGUILayout;

		private static FieldInfo currentGUILayoutCache;

		private static FieldInfo currentTopLevelGroup;

		public static Rect getTopRect => GetTopRectDelegate();

		public static Rect getTopRectScreenSpace => topmostRectDelegate();

		public static List<Rect> currentRectStack { get; private set; }

		public static Vector2 getCurrentScale => new Vector2(1f / GUI.matrix.GetColumn(0).magnitude, 1f / GUI.matrix.GetColumn(1).magnitude);

		public static void CheckInit()
		{
			if (!initiated)
			{
				Init();
			}
		}

		public static void Init()
		{
			Type type = Assembly.GetAssembly(typeof(GUI)).GetType("UnityEngine.GUIClip", throwOnError: true);
			PropertyInfo property = type.GetProperty("topmostRect", BindingFlags.Static | BindingFlags.Public);
			MethodInfo method = type.GetMethod("GetTopRect", BindingFlags.Static | BindingFlags.NonPublic);
			MethodInfo method2 = type.GetMethod("Clip", BindingFlags.Static | BindingFlags.Public, Type.DefaultBinder, new Type[1] { typeof(Rect) }, new ParameterModifier[0]);
			if (type == null || property == null || method == null || method2 == null)
			{
				Debug.LogWarning("GUIScaleUtility cannot run on this system! Compability mode enabled. For you that means you're not able to use the Node Editor inside more than one group:( Please PM me (Seneral @UnityForums) so I can figure out what causes this! Thanks!");
				Debug.LogWarning(((type == null) ? "GUIClipType is Null, " : "") + ((property == null) ? "topmostRect is Null, " : "") + ((method == null) ? "GetTopRect is Null, " : "") + ((method2 == null) ? "ClipRect is Null, " : ""));
				compabilityMode = true;
				initiated = true;
				return;
			}
			GetTopRectDelegate = (Func<Rect>)Delegate.CreateDelegate(typeof(Func<Rect>), method);
			topmostRectDelegate = (Func<Rect>)Delegate.CreateDelegate(typeof(Func<Rect>), property.GetGetMethod());
			currentRectStack = new List<Rect>();
			rectStackGroups = new List<List<Rect>>();
			GUIMatrices = new List<Matrix4x4>();
			adjustedGUILayout = new List<bool>();
			try
			{
				topmostRectDelegate();
			}
			catch (Exception ex)
			{
				Debug.LogWarning("GUIScaleUtility cannot run on this system! Compability mode enabled. For you that means you're not able to use the Node Editor inside more than one group:( Please PM me (Seneral @UnityForums) so I can figure out what causes this! Thanks!");
				Debug.Log(ex.Message);
				compabilityMode = true;
			}
			initiated = true;
		}

		public static Vector2 BeginScale(ref Rect rect, Vector2 zoomPivot, float zoom, bool adjustGUILayout)
		{
			Rect rect2;
			if (compabilityMode)
			{
				GUI.EndGroup();
				rect2 = rect;
			}
			else
			{
				BeginNoClip();
				rect2 = InnerToScreenRect(rect);
			}
			rect = ScaleRect(rect2, rect2.position + zoomPivot, new Vector2(zoom, zoom));
			GUI.BeginGroup(rect);
			rect.position = Vector2.zero;
			Vector2 vector = rect.center - rect2.size / 2f + zoomPivot;
			adjustedGUILayout.Add(adjustGUILayout);
			if (adjustGUILayout)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Space(rect.center.x - rect2.size.x + zoomPivot.x);
				GUILayout.BeginVertical();
				GUILayout.Space(rect.center.y - rect2.size.y + zoomPivot.y);
			}
			GUIMatrices.Add(GUI.matrix);
			GUIUtility.ScaleAroundPivot(new Vector2(1f / zoom, 1f / zoom), vector);
			return vector;
		}

		public static void EndScale()
		{
			if (GUIMatrices.Count == 0 || adjustedGUILayout.Count == 0)
			{
				throw new UnityException("GUIScaleUtility: You are ending more scale regions than you are beginning!");
			}
			GUI.matrix = GUIMatrices[GUIMatrices.Count - 1];
			GUIMatrices.RemoveAt(GUIMatrices.Count - 1);
			if (adjustedGUILayout[adjustedGUILayout.Count - 1])
			{
				GUILayout.EndVertical();
				GUILayout.EndHorizontal();
			}
			adjustedGUILayout.RemoveAt(adjustedGUILayout.Count - 1);
			GUI.EndGroup();
			if (compabilityMode)
			{
				if (!Application.isPlaying)
				{
					GUI.BeginClip(new Rect(0f, 23f, Screen.width, Screen.height - 23));
				}
				else
				{
					GUI.BeginClip(new Rect(0f, 0f, Screen.width, Screen.height));
				}
			}
			else
			{
				RestoreClips();
			}
		}

		public static void BeginNoClip()
		{
			List<Rect> list = new List<Rect>();
			Rect rect = getTopRect;
			while (rect != new Rect(-10000f, -10000f, 40000f, 40000f))
			{
				list.Add(rect);
				GUI.EndClip();
				rect = getTopRect;
			}
			list.Reverse();
			rectStackGroups.Add(list);
			currentRectStack.AddRange(list);
		}

		public static void MoveClipsUp(int count)
		{
			List<Rect> list = new List<Rect>();
			Rect rect = getTopRect;
			while (rect != new Rect(-10000f, -10000f, 40000f, 40000f) && count > 0)
			{
				list.Add(rect);
				GUI.EndClip();
				rect = getTopRect;
				count--;
			}
			list.Reverse();
			rectStackGroups.Add(list);
			currentRectStack.AddRange(list);
		}

		public static void RestoreClips()
		{
			if (rectStackGroups.Count == 0)
			{
				Debug.LogError("GUIClipHierarchy: BeginNoClip/MoveClipsUp - RestoreClips count not balanced!");
				return;
			}
			List<Rect> list = rectStackGroups[rectStackGroups.Count - 1];
			for (int i = 0; i < list.Count; i++)
			{
				GUI.BeginClip(list[i]);
				currentRectStack.RemoveAt(currentRectStack.Count - 1);
			}
			rectStackGroups.RemoveAt(rectStackGroups.Count - 1);
		}

		public static void BeginNewLayout()
		{
			if (!compabilityMode)
			{
				Rect rect = getTopRect;
				if (rect != new Rect(-10000f, -10000f, 40000f, 40000f))
				{
					GUILayout.BeginArea(new Rect(0f, 0f, rect.width, rect.height));
				}
				else
				{
					GUILayout.BeginArea(new Rect(0f, 0f, Screen.width, Screen.height));
				}
			}
		}

		public static void EndNewLayout()
		{
			if (!compabilityMode)
			{
				GUILayout.EndArea();
			}
		}

		public static void BeginIgnoreMatrix()
		{
			GUIMatrices.Add(GUI.matrix);
			GUI.matrix = Matrix4x4.identity;
		}

		public static void EndIgnoreMatrix()
		{
			if (GUIMatrices.Count == 0)
			{
				throw new UnityException("GUIScaleutility: You are ending more ignoreMatrices than you are beginning!");
			}
			GUI.matrix = GUIMatrices[GUIMatrices.Count - 1];
			GUIMatrices.RemoveAt(GUIMatrices.Count - 1);
		}

		public static Vector2 ScalePosition(Vector2 pos, Vector2 pivot, Vector2 scale)
		{
			return Vector2.Scale(pos - pivot, scale) + pivot;
		}

		public static Rect ScaleRect(Rect rect, Vector2 pivot, Vector2 scale)
		{
			rect.position = Vector2.Scale(rect.position - pivot, scale) + pivot;
			rect.size = Vector2.Scale(rect.size, scale);
			return rect;
		}

		public static Rect InnerToScreenRect(Rect innerRect)
		{
			if (rectStackGroups == null || rectStackGroups.Count == 0)
			{
				return innerRect;
			}
			List<Rect> list = rectStackGroups[rectStackGroups.Count - 1];
			for (int i = 0; i < list.Count; i++)
			{
				innerRect.position += list[i].position;
			}
			return innerRect;
		}

		public static Rect GUIToScreenRect(Rect guiRect)
		{
			guiRect.position += getTopRectScreenSpace.position;
			return guiRect;
		}
	}
}
