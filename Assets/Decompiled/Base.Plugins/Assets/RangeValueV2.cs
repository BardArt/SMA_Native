using System;
using UnityEngine;

namespace Assets
{
	[Serializable]
	public struct RangeValueV2
	{
		private static readonly RangeValueV2 m_default = new RangeValueV2(0f, 1f);

		[SerializeField]
		private float m_min;

		[SerializeField]
		private float m_max;

		public static RangeValueV2 Default => m_default;

		public float min
		{
			get
			{
				if (m_min >= m_max)
				{
					m_min = m_max * 0.999f;
				}
				return m_min;
			}
		}

		public float max
		{
			get
			{
				if (m_max <= m_min)
				{
					m_max = m_min * 1.001f;
				}
				return m_max;
			}
		}

		public float largo => max - min;

		public float promedio => (min + max) / 2f;

		public PercentageRange percentage => new PercentageRange(m_min, m_max);

		public static RangeValueV2 JoinRanges(ref RangeValueV2 a, ref RangeValueV2 b)
		{
			return TryNew(Mathf.Min(a.min, b.min), Mathf.Max(a.max, b.max), 0.01f, 0.0001f);
		}

		public static RangeValueV2 JoinRanges(RangeValueV2 a, RangeValueV2 b)
		{
			return TryNew(Mathf.Min(a.min, b.min), Mathf.Max(a.max, b.max), 0.01f, 0.0001f);
		}

		public static RangeValueV2 OverlapRangesConPrioridad(ref RangeValueV2 lessPrioridad, ref RangeValueV2 greaterPrioridad)
		{
			if (greaterPrioridad.min <= lessPrioridad.min && greaterPrioridad.max >= lessPrioridad.max)
			{
				return TryNew(0f, 0f, 0.01f, 0.0001f);
			}
			if (greaterPrioridad.min > lessPrioridad.min && greaterPrioridad.min >= lessPrioridad.max)
			{
				return TryNew(lessPrioridad.min, Mathf.Lerp(lessPrioridad.max, greaterPrioridad.min, 0.75f));
			}
			if (lessPrioridad.min > greaterPrioridad.min && lessPrioridad.min >= greaterPrioridad.max)
			{
				return lessPrioridad;
			}
			if (greaterPrioridad.min > lessPrioridad.min && greaterPrioridad.max < lessPrioridad.max)
			{
				return TryNew(lessPrioridad.min, greaterPrioridad.max, 0.01f, 0.0001f);
			}
			if (lessPrioridad.max > greaterPrioridad.min)
			{
				return TryNew(lessPrioridad.min, greaterPrioridad.min, 0.01f, 0.0001f);
			}
			if (greaterPrioridad.max > lessPrioridad.min)
			{
				return TryNew(greaterPrioridad.max, lessPrioridad.max, 0.01f, 0.0001f);
			}
			throw new ArgumentOutOfRangeException("No se que condicion me falto");
		}

		public static RangeValueV2 SetMaxWithCeilAndKeepLength(ref RangeValueV2 rango, float ceil, float increaseLengthProportionallyW)
		{
			if (ceil <= 0f)
			{
				throw new InvalidOperationException();
			}
			if (rango.max >= ceil)
			{
				return rango;
			}
			float num = rango.largo;
			float num2 = Mathf.Lerp(num, ceil / rango.max * num, increaseLengthProportionallyW);
			return TryNew(ceil - num2, ceil);
		}

		public static RangeValueV2 SetMinWithCeilAndKeepLength(ref RangeValueV2 rango, float ceil, float increaseLengthProportionallyW)
		{
			if (ceil <= 0f)
			{
				throw new InvalidOperationException();
			}
			if (rango.min >= ceil)
			{
				return rango;
			}
			float num = rango.largo;
			float num2 = Mathf.Lerp(num, ceil / rango.max * num, increaseLengthProportionallyW);
			return TryNew(ceil, ceil + num2);
		}

		public static RangeValueV2 MaxValues(ref RangeValueV2 a, ref RangeValueV2 b)
		{
			return TryNew(Mathf.Max(a.m_min, b.m_min), Mathf.Max(a.m_max, b.m_max));
		}

		public static RangeValueV2 MaxItem(ref RangeValueV2 a, ref RangeValueV2 b)
		{
			if (a.m_max >= b.m_max)
			{
				return a;
			}
			return b;
		}

		public static RangeValueV2 Stack(ref RangeValueV2 @base, ref RangeValueV2 top)
		{
			return TryNew(@base.max, @base.max + top.largo);
		}

		public static RangeValueV2 TryNew(float min, float max, float mindistanceMod = 0.1f, float mindistance = 0.001f)
		{
			if (max < 0f)
			{
				max = 0f;
			}
			if (min < 0f)
			{
				min = 0f;
			}
			if (min > max - mindistance || min + min * mindistanceMod > max)
			{
				max = Mathf.Max(min + mindistance, min + min * mindistanceMod);
			}
			return new RangeValueV2(min, max);
		}

		public static RangeValueV2 TryNew_MaxFixed(float min, float max, float mindistanceMod = 0.1f, float mindistance = 0.001f)
		{
			if (max < 0f)
			{
				max = 0f;
			}
			if (min < 0f)
			{
				min = 0f;
			}
			if (min > max - mindistance || min + min * mindistanceMod > max)
			{
				min = Mathf.Min(max - mindistance, max - max * mindistanceMod);
			}
			if (min < 0f)
			{
				min = 0f;
			}
			return new RangeValueV2(min, max);
		}

		public static RangeValueV2 Scale(ref RangeValueV2 a, float escala)
		{
			return TryNew(a.m_min * escala, a.m_max * escala);
		}

		public RangeValueV2(float max)
		{
			if (max <= 0f)
			{
				throw new InvalidOperationException();
			}
			m_min = 0f;
			m_max = max;
		}

		public RangeValueV2(float min, float max)
		{
			if (min < 0f)
			{
				throw new InvalidOperationException();
			}
			if (max <= 0f)
			{
				throw new InvalidOperationException();
			}
			if (min == max || min > max)
			{
				throw new InvalidOperationException("OJO ESTO");
			}
			m_min = min;
			m_max = max;
		}

		public void Cap(float maxValue)
		{
			if (maxValue < 0f)
			{
				throw new InvalidOperationException();
			}
			if (m_min > maxValue)
			{
				m_min = maxValue;
			}
			if (m_max > maxValue)
			{
				m_max = maxValue;
			}
		}

		public void CapMax(float maxValue, float minDistance = 0f)
		{
			Cap(maxValue);
			float num = m_max - m_min;
			if (num < 0f)
			{
				Debug.LogError("Range Invalid values");
				return;
			}
			minDistance = ((minDistance < 0f) ? 0f : minDistance);
			if (num < minDistance)
			{
				m_max = m_min + minDistance;
			}
		}

		public void ClampMin(float minValor)
		{
			if (minValor < 0f)
			{
				throw new InvalidOperationException();
			}
			if (m_min < minValor)
			{
				m_min = minValor;
			}
		}

		public void ClampMax(float minValor)
		{
			if (minValor < 0f)
			{
				throw new InvalidOperationException();
			}
			if (m_max < minValor)
			{
				m_max = minValor;
			}
		}

		public bool PorDebajo(float value)
		{
			return value < min;
		}

		public bool PorEncima(float value)
		{
			return value > max;
		}

		public bool InRange(float value)
		{
			if (value <= max)
			{
				return value >= min;
			}
			return false;
		}

		public void Increase(float value, float cap = 0.0001f)
		{
			if (value != 1f)
			{
				if (value <= 0f)
				{
					throw new InvalidOperationException();
				}
				m_min *= value;
				m_max *= value;
				ClampMin(cap);
				ClampMax(cap);
			}
		}

		public void IncreaseMinAndKeepLenght(float value, float cap = 0.0001f)
		{
			if (value != 1f)
			{
				if (value <= 0f)
				{
					throw new InvalidOperationException();
				}
				float num = max - min;
				m_min *= value;
				m_max = m_min + num;
				ClampMin(cap);
				ClampMax(cap);
			}
		}

		public void IncreaseMaxAndKeepLenght(float value, float cap = 0.0001f)
		{
			if (value != 1f)
			{
				if (value <= 0f)
				{
					throw new InvalidOperationException();
				}
				float num = max - min;
				m_max *= value;
				m_min = m_max - num;
				ClampMin(cap);
				ClampMax(cap);
			}
		}

		public void MoveTowards(RangeValueV2 target, float maxDelta)
		{
			m_min = Mathf.MoveTowards(m_min, target.min, maxDelta);
			m_max = Mathf.MoveTowards(m_max, target.max, maxDelta);
		}

		public void Expandir(float value, float cap = 0.0001f)
		{
			if (value != 1f)
			{
				if (value <= 0f)
				{
					throw new InvalidOperationException();
				}
				float num = promedio;
				float num2 = max - num;
				m_min = num - num2 * value;
				m_max = num + num2 * value;
				if (m_min < 0f)
				{
					m_min = 0f;
				}
				ClampMin(cap);
				ClampMax(cap);
			}
		}

		public float Lerp(float t)
		{
			return Mathf.Lerp(min, max, t);
		}

		public static RangeValueV2 operator *(float d, RangeValueV2 a)
		{
			float num = a.promedio;
			float num2 = a.max - num;
			return new RangeValueV2(num - num2 * d, num + num2 * d);
		}

		public static RangeValueV2 operator *(RangeValueV2 a, float d)
		{
			float num = a.promedio;
			float num2 = a.max - num;
			return new RangeValueV2(num - num2 * d, num + num2 * d);
		}

		public bool EnMedio(float value, float medioMod)
		{
			medioMod = Mathf.Clamp01(medioMod);
			return Mathf.Approximately(Mathf.Lerp(min, max, medioMod), value);
		}

		public bool PorDebajoDelMedio(float value, float medioMod)
		{
			medioMod = Mathf.Clamp01(medioMod);
			float num = Mathf.Lerp(min, max, medioMod);
			return value < num;
		}

		public bool PorEncimaDelMedio(float value, float medioMod)
		{
			medioMod = Mathf.Clamp01(medioMod);
			float num = Mathf.Lerp(min, max, medioMod);
			return value > num;
		}

		public float InverseLerpAlMedio(float value, float medioMod, float entrandoOutPower, float saliendoInPower)
		{
			if (PorDebajo(value) || PorEncima(value))
			{
				return 0f;
			}
			medioMod = Mathf.Clamp01(medioMod);
			float num = Mathf.Lerp(min, max, medioMod);
			if (num == value)
			{
				return 1f;
			}
			if (value > num)
			{
				return 1f - Mathf.InverseLerp(num, max, value).InPow(saliendoInPower);
			}
			if (value < num)
			{
				return Mathf.InverseLerp(min, num, value).OutPow(entrandoOutPower);
			}
			throw new ArgumentOutOfRangeException();
		}

		public float InverseLerpAlMedio(float value, float minMedioMod, float maxMedioMod, float entrandoOutPower, float saliendoInPower)
		{
			if (PorDebajo(value) || PorEncima(value))
			{
				return 0f;
			}
			minMedioMod = Mathf.Clamp01(minMedioMod);
			maxMedioMod = Mathf.Clamp01(maxMedioMod);
			if (minMedioMod == maxMedioMod)
			{
				return InverseLerpAlMedio(value, minMedioMod, entrandoOutPower, saliendoInPower);
			}
			float num = ((minMedioMod < maxMedioMod) ? minMedioMod : maxMedioMod);
			float num2 = ((maxMedioMod > minMedioMod) ? maxMedioMod : minMedioMod);
			if (num == num2)
			{
				throw new InvalidOperationException();
			}
			num = Mathf.Lerp(min, max, num);
			num2 = Mathf.Lerp(min, max, num2);
			if (value >= num && value <= num2)
			{
				return 1f;
			}
			if (value > num2)
			{
				return 1f - Mathf.InverseLerp(num2, max, value).InPow(saliendoInPower);
			}
			if (value < num)
			{
				return Mathf.InverseLerp(min, num, value).OutPow(entrandoOutPower);
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
