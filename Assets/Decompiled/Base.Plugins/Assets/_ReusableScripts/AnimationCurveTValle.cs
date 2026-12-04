using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Assets._ReusableScripts
{
	public static class AnimationCurveTValle
	{
		private static IList<Keyframe> TEMP1 = new List<Keyframe>();

		public static AnimationCurve EaseInOut(float timeStart, float valueStart, float timeMiddle, float valueMiddle, float timeEnd, float valueEnd)
		{
			return Combinar(new Keyframe[2]
			{
				new Keyframe(timeStart, valueStart),
				new Keyframe(timeMiddle, valueMiddle)
			}, new Keyframe[2]
			{
				new Keyframe(timeMiddle, valueMiddle),
				new Keyframe(timeEnd, valueEnd)
			});
		}

		public static AnimationCurve Combinar(Keyframe[] a, Keyframe[] b)
		{
			Keyframe keyframe = a[^1];
			Keyframe keyframe2 = b[0];
			int num = ((keyframe.time == keyframe2.time) ? 1 : 0);
			List<Keyframe> list = new List<Keyframe>(a);
			for (int i = num; i < b.Length; i++)
			{
				list.Add(b[i]);
			}
			return new AnimationCurve(list.ToArray());
		}

		public static void SmoothAllTargentes(this AnimationCurve curve)
		{
			for (int i = 0; i < curve.length; i++)
			{
				curve.SmoothTangents(i, 0f);
			}
		}

		public static void SmoothOut(this IList<Keyframe> keyframe, float startDuration, float outPower)
		{
			float num = keyframe.Duracion();
			if (!(startDuration > num))
			{
				for (int i = 0; i < keyframe.Count; i++)
				{
					Keyframe value = keyframe[i];
					float x = 1f - Mathf.InverseLerp(startDuration, num, value.time);
					value.value *= x.OutPow(outPower);
					keyframe[i] = value;
				}
			}
		}

		public static void Normalizar(this AnimationCurve curve)
		{
			Keyframe[] keys = curve.keys;
			keys.Normalizar();
			curve.keys = keys;
		}

		public static void Normalizar(this IList<Keyframe> keyframe)
		{
			float num = keyframe.Duracion();
			for (int i = 0; i < keyframe.Count; i++)
			{
				Keyframe value = keyframe[i];
				value.time /= num;
				keyframe[i] = value;
			}
		}

		public static float Duracion(this IList<Keyframe> keyframe)
		{
			return keyframe[keyframe.Count - 1].time;
		}

		public static float Duracion(this AnimationCurve curve)
		{
			return curve[curve.length - 1].time;
		}

		public static float MaxAmplitudAbs(this AnimationCurve curve)
		{
			float num = 0f;
			for (int i = 0; i < curve.length; i++)
			{
				float num2 = Mathf.Abs(curve[i].value);
				if (num2 > num)
				{
					num = num2;
				}
			}
			return num;
		}

		public static float MaxAmplitudAbs(this IList<Keyframe> keyframe)
		{
			float num = 0f;
			for (int i = 0; i < keyframe.Count; i++)
			{
				float num2 = Mathf.Abs(keyframe[i].value);
				if (num2 > num)
				{
					num = num2;
				}
			}
			return num;
		}

		public static bool ContieneData(this AnimationCurve curve)
		{
			if (curve != null)
			{
				return curve.length > 0;
			}
			return false;
		}

		public static void AddTimeToAll(this AnimationCurve curve, float time)
		{
			Keyframe[] keys = curve.keys;
			foreach (Keyframe key in keys)
			{
				// The original IL updates a local copy.
				Keyframe keyframe = key;
				keyframe.time += time;
			}
			curve.keys = keys;
		}

		public static float GetCurveTimeForValue(this AnimationCurve curveToCheck, float value, int accuracy)
		{
			float time = curveToCheck.keys[0].time;
			float time2 = curveToCheck.keys[curveToCheck.length - 1].time;
			float num = time;
			float num2 = time2 - time;
			for (int i = 0; i < accuracy; i++)
			{
				float num3 = curveToCheck.Evaluate(num);
				float num4 = Mathf.Abs(value - num3);
				float num5 = num + num2;
				float num6 = curveToCheck.Evaluate(num5);
				if (Mathf.Abs(value - num6) < num4)
				{
					num = num5;
					num3 = num6;
				}
				num2 = Mathf.Abs(num2 * 0.5f) * ((Mathf.Abs(num3) > Mathf.Abs(value)) ? (-1f) : 1f);
			}
			return num;
		}

		public static AnimationCurve MoverHaciaAdelanteConInicialEnZero(this AnimationCurve original, float time, bool fixTimeRange, bool fixValueRange)
		{
			float time2 = original[0].time;
			float num = original.Duracion();
			if (time > num)
			{
				throw new NotSupportedException();
			}
			if (time == num)
			{
				AnimationCurve animationCurve = new AnimationCurve(original.keys);
				animationCurve.AddTimeToAll(time);
				return animationCurve;
			}
			Keyframe[] array = new Keyframe[original.length * 2];
			for (int i = 0; i < original.length; i++)
			{
				array[i] = original[i];
			}
			for (int j = 0; j < original.length; j++)
			{
				Keyframe keyframe = original[j];
				keyframe.time += num;
				array[j + original.length] = keyframe;
			}
			float num2 = original.Evaluate(time);
			for (int k = 0; k < array.Length; k++)
			{
				Keyframe keyframe2 = array[k];
				keyframe2.value -= num2;
				keyframe2.time -= time;
				array[k] = keyframe2;
			}
			Keyframe[] array2 = ((!fixTimeRange) ? array : array.FixDuracion(time2, num));
			if (fixValueRange)
			{
				float num3 = original.MaxAmplitudAbs();
				float num4 = array2.MaxAmplitudAbs();
				array2.Amplificar(num3 / num4);
			}
			return new AnimationCurve(array2);
		}

		public static Keyframe[] FixDuracion(this IList<Keyframe> keyframe, float startTime, float endTime)
		{
			try
			{
				for (int i = 0; i < keyframe.Count; i++)
				{
					Keyframe item = keyframe[i];
					if (item.time >= startTime && item.time <= endTime)
					{
						TEMP1.Add(item);
					}
				}
				return TEMP1.ToArray();
			}
			finally
			{
				TEMP1.Clear();
			}
		}

		public static void FixDuracion(this AnimationCurve original, float startTime, float endTime)
		{
			original.keys = original.keys.FixDuracion(startTime, endTime);
		}

		public static void Amplificar(this IList<Keyframe> keyframe, float mod)
		{
			for (int i = 0; i < keyframe.Count; i++)
			{
				Keyframe value = keyframe[i];
				value.value *= mod;
				keyframe[i] = value;
			}
		}
	}
}
