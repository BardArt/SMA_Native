using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace NodeEditorFramework.Utilities
{
	public static class RTEditorGUI
	{
		private static int activeFloatField = -1;

		private static float activeFloatFieldLastValue = 0f;

		private static string activeFloatFieldString = "";

		private static GUIStyle seperator;

		private static Material lineMaterial;

		private static Texture2D lineTexture;

		public static string TextField(GUIContent label, string text)
		{
			GUILayout.BeginHorizontal();
			GUILayout.Label(label, (label != GUIContent.none) ? GUILayout.ExpandWidth(expand: true) : GUILayout.ExpandWidth(expand: false));
			text = GUILayout.TextField(text);
			GUILayout.EndHorizontal();
			return text;
		}

		public static float Slider(float value, float minValue, float maxValue, params GUILayoutOption[] sliderOptions)
		{
			return Slider(GUIContent.none, value, minValue, maxValue, sliderOptions);
		}

		public static float Slider(GUIContent label, float value, float minValue, float maxValue, params GUILayoutOption[] sliderOptions)
		{
			GUILayout.BeginHorizontal();
			if (label != GUIContent.none)
			{
				GUILayout.Label(label, GUILayout.ExpandWidth(expand: true));
			}
			value = GUILayout.HorizontalSlider(value, minValue, maxValue, sliderOptions);
			value = Mathf.Min(maxValue, Mathf.Max(minValue, FloatField(value)));
			GUILayout.EndHorizontal();
			return value;
		}

		public static int IntSlider(GUIContent label, int value, int minValue, int maxValue, params GUILayoutOption[] sliderOptions)
		{
			return (int)Slider(label, value, minValue, maxValue, sliderOptions);
		}

		public static int IntSlider(int value, int minValue, int maxValue, params GUILayoutOption[] sliderOptions)
		{
			return (int)Slider(GUIContent.none, value, minValue, maxValue, sliderOptions);
		}

		public static float FloatField(GUIContent label, float value, params GUILayoutOption[] fieldOptions)
		{
			GUILayout.BeginHorizontal();
			if (label != GUIContent.none)
			{
				GUILayout.Label(label, GUILayout.ExpandWidth(expand: true));
			}
			value = FloatField(value, fieldOptions);
			GUILayout.EndHorizontal();
			return value;
		}

		public static float FloatField(float value, params GUILayoutOption[] fieldOptions)
		{
			if (fieldOptions.Length == 0)
			{
				fieldOptions = new GUILayoutOption[2]
				{
					GUILayout.ExpandWidth(expand: false),
					GUILayout.MinWidth(50f)
				};
			}
			Rect rect = GUILayoutUtility.GetRect(new GUIContent(value.ToString()), GUI.skin.label, fieldOptions);
			int num = GUIUtility.GetControlID("FloatField".GetHashCode(), FocusType.Keyboard, rect) + 1;
			if (num == 0)
			{
				return value;
			}
			bool flag = activeFloatField == num;
			bool flag2 = num == GUIUtility.keyboardControl;
			if (flag2 && flag && activeFloatFieldLastValue != value)
			{
				activeFloatFieldLastValue = value;
				activeFloatFieldString = value.ToString();
			}
			string text = (flag ? activeFloatFieldString : value.ToString());
			string text2 = GUI.TextField(rect, text);
			if (flag)
			{
				activeFloatFieldString = text2;
			}
			bool flag3 = true;
			if (text2 == "")
			{
				value = (activeFloatFieldLastValue = 0f);
			}
			else if (text2 != value.ToString())
			{
				flag3 = float.TryParse(text2, out var result);
				if (flag3)
				{
					value = (activeFloatFieldLastValue = result);
				}
			}
			if (flag2 && !flag)
			{
				activeFloatField = num;
				activeFloatFieldString = text2;
				activeFloatFieldLastValue = value;
			}
			else if (!flag2 && flag)
			{
				activeFloatField = -1;
				if (!flag3)
				{
					value = text2.ForceParse();
				}
			}
			return value;
		}

		public static float ForceParse(this string str)
		{
			if (float.TryParse(str, out var result))
			{
				return result;
			}
			bool flag = false;
			List<char> list = new List<char>(str);
			for (int i = 0; i < list.Count; i++)
			{
				if (CharUnicodeInfo.GetUnicodeCategory(str[i]) != UnicodeCategory.DecimalDigitNumber)
				{
					list.RemoveRange(i, list.Count - i);
					break;
				}
				if (str[i] == '.')
				{
					if (flag)
					{
						list.RemoveRange(i, list.Count - i);
						break;
					}
					flag = true;
				}
			}
			if (list.Count == 0)
			{
				return 0f;
			}
			str = new string(list.ToArray());
			if (!float.TryParse(str, out result))
			{
				Debug.LogError("Could not parse " + str);
			}
			return result;
		}

		public static T ObjectField<T>(T obj, bool allowSceneObjects) where T : UnityEngine.Object
		{
			return ObjectField(GUIContent.none, obj, allowSceneObjects);
		}

		public static T ObjectField<T>(GUIContent label, T obj, bool allowSceneObjects) where T : UnityEngine.Object
		{
			throw new NotImplementedException();
		}

		public static Enum EnumPopup(GUIContent label, Enum selected)
		{
			label.text = label.text + ": " + selected.ToString();
			GUILayout.Label(label);
			return selected;
		}

		public static Enum EnumPopup(string label, Enum selected)
		{
			GUILayout.Label(label + ": " + selected.ToString());
			return selected;
		}

		public static Enum EnumPopup(Enum selected)
		{
			GUILayout.Label(selected.ToString());
			return selected;
		}

		public static int Popup(GUIContent label, int selected, string[] displayedOptions)
		{
			GUILayout.BeginHorizontal();
			label.text = label.text + ": " + selected;
			GUILayout.Label(label);
			GUILayout.EndHorizontal();
			return selected;
		}

		public static int Popup(string label, int selected, string[] displayedOptions)
		{
			GUILayout.Label(label + ": " + selected);
			return selected;
		}

		public static int Popup(int selected, string[] displayedOptions)
		{
			GUILayout.Label(selected.ToString());
			return selected;
		}

		public static void Seperator()
		{
			setupSeperator();
			GUILayout.Box(GUIContent.none, seperator, GUILayout.Height(1f));
		}

		public static void Seperator(Rect rect)
		{
			setupSeperator();
			GUI.Box(new Rect(rect.x, rect.y, rect.width, 1f), GUIContent.none, seperator);
		}

		private static void setupSeperator()
		{
			if (seperator == null)
			{
				seperator = new GUIStyle();
				seperator.normal.background = ColorToTex(1, new Color(0.6f, 0.6f, 0.6f));
				seperator.stretchWidth = true;
				seperator.margin = new RectOffset(0, 0, 7, 7);
			}
		}

		private static void SetupLineMat(Texture tex, Color col)
		{
			if (lineMaterial == null)
			{
				lineMaterial = new Material(Shader.Find("Hidden/LineShader"));
			}
			if (tex == null)
			{
				tex = ((lineTexture != null) ? lineTexture : (lineTexture = ResourceManager.LoadTexture("Textures/AALine.png")));
			}
			lineMaterial.SetTexture("_LineTexture", tex);
			lineMaterial.SetColor("_LineColor", col);
			lineMaterial.SetPass(0);
		}

		public static void DrawBezier(Vector2 startPos, Vector2 endPos, Vector2 startTan, Vector2 endTan, Color col)
		{
			if (Event.current.type == EventType.Repaint)
			{
				_ = Application.isPlaying;
				GL.Begin(1);
				GL.Color(col);
				int num = CalculateBezierSegmentCount(startPos, endPos, startTan, endTan);
				Vector2 vector = startPos;
				for (int i = 1; i <= num; i++)
				{
					Vector2 bezierPoint = GetBezierPoint((float)i / (float)num, startPos, endPos, startTan, endTan);
					GL.Vertex(vector);
					GL.Vertex(bezierPoint);
					vector = bezierPoint;
				}
				GL.Vertex(vector);
				GL.Vertex(endPos);
				GL.End();
				GL.Color(Color.white);
			}
		}

		public static void DrawBezier(Vector2 startPos, Vector2 endPos, Vector2 startTan, Vector2 endTan, Color col, Texture2D tex, float width)
		{
			if (Event.current.type != EventType.Repaint)
			{
				return;
			}
			_ = Application.isPlaying;
			if (width == 1f)
			{
				DrawBezier(startPos, endPos, startTan, endTan, col);
				return;
			}
			SetupLineMat(tex, col);
			GL.Begin(5);
			GL.Color(Color.white);
			int num = CalculateBezierSegmentCount(startPos, endPos, startTan, endTan);
			Vector2 point = startPos;
			for (int i = 1; i <= num; i++)
			{
				Vector2 bezierPoint = GetBezierPoint((float)i / (float)num, startPos, endPos, startTan, endTan);
				DrawLineSegment(point, new Vector2(bezierPoint.y - point.y, point.x - bezierPoint.x).normalized * width / 2f);
				point = bezierPoint;
			}
			DrawLineSegment(point, new Vector2(endTan.y, 0f - endTan.x).normalized * width / 2f);
			GL.End();
			GL.Color(Color.white);
		}

		public static int CalculateBezierSegmentCount(Vector2 startPos, Vector2 endPos, Vector2 startTan, Vector2 endTan)
		{
			float num = Vector2.Angle(startTan - startPos, endPos - startPos) * Vector2.Angle(endTan - endPos, startPos - endPos) * (endTan.magnitude + startTan.magnitude);
			num = 2f + Mathf.Pow(num / 400f, 0.125f);
			float f = 1f + (startPos - endPos).magnitude;
			f = Mathf.Pow(f, 0.25f);
			return 4 + (int)(num * f);
		}

		public static Vector2 GetBezierPoint(float t, Vector2 startPos, Vector2 endPos, Vector2 startTan, Vector2 endTan)
		{
			return startPos * Mathf.Pow(1f - t, 3f) + startTan * 3f * Mathf.Pow(1f - t, 2f) * t + endTan * 3f * (1f - t) * Mathf.Pow(t, 2f) + endPos * Mathf.Pow(t, 3f);
		}

		private static void DrawLineSegment(Vector2 point, Vector2 perpendicular)
		{
			Vector2 vector = new Vector2(perpendicular.y, 0f - perpendicular.x) * 2f;
			GL.TexCoord2(0f, 0f);
			GL.Vertex(point - vector - perpendicular);
			GL.TexCoord2(0f, 1f);
			GL.Vertex(point - vector + perpendicular);
		}

		public static void DrawLine(Vector2 startPos, Vector2 endPos, Color col, Texture2D tex, float width)
		{
			if (Event.current.type == EventType.Repaint)
			{
				if (width <= 1f)
				{
					GL.Begin(1);
					GL.Color(col);
					GL.Vertex(startPos);
					GL.Vertex(endPos);
					GL.End();
					GL.Color(Color.white);
				}
				else
				{
					SetupLineMat(tex, col);
					GL.Begin(5);
					GL.Color(Color.white);
					Vector2 perpendicular = new Vector2((endPos - startPos).y, 0f - (endPos - startPos).x).normalized * width / 2f;
					DrawLineSegment(startPos, perpendicular);
					DrawLineSegment(endPos, perpendicular);
					GL.End();
				}
			}
		}

		public static Texture2D ColorToTex(int pxSize, Color col)
		{
			Texture2D texture2D = new Texture2D(pxSize, pxSize);
			for (int i = 0; i < pxSize; i++)
			{
				for (int j = 0; j < pxSize; j++)
				{
					texture2D.SetPixel(i, j, col);
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D Tint(Texture2D tex, Color color)
		{
			Texture2D texture2D = UnityEngine.Object.Instantiate(tex);
			for (int i = 0; i < tex.width; i++)
			{
				for (int j = 0; j < tex.height; j++)
				{
					texture2D.SetPixel(i, j, tex.GetPixel(i, j) * color);
				}
			}
			texture2D.Apply();
			return texture2D;
		}

		public static Texture2D RotateTextureCCW(Texture2D tex, int quarterSteps)
		{
			if (tex == null)
			{
				return null;
			}
			tex = UnityEngine.Object.Instantiate(tex);
			int width = tex.width;
			int height = tex.height;
			Color[] pixels = tex.GetPixels();
			Color[] array = new Color[width * height];
			for (int i = 0; i < quarterSteps; i++)
			{
				for (int j = 0; j < width; j++)
				{
					for (int k = 0; k < height; k++)
					{
						array[j * width + k] = pixels[(width - k - 1) * width + j];
					}
				}
				array.CopyTo(pixels, 0);
			}
			tex.SetPixels(pixels);
			tex.Apply();
			return tex;
		}
	}
}
