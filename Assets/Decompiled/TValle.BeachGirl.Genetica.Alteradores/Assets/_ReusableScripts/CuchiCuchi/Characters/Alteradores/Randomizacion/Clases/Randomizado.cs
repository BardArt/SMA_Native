using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Mapas.Singletones;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Randomizacion.Clases
{
	public static class Randomizado
	{
		public struct OutMiddleIn
		{
			public float Out;

			public float forcedMiddle;

			public float In;

			public OutMiddleIn(float Out, float In)
			{
				this.In = In;
				forcedMiddle = -1f;
				this.Out = Out;
			}

			public OutMiddleIn(float Out, float forcedMiddle, float In)
			{
				this.In = In;
				this.forcedMiddle = forcedMiddle;
				this.Out = Out;
			}
		}

		[Serializable]
		public struct ModificadorDataSimple
		{
			public float inPowerAbove;

			public float outPowerBelow;

			public float modificador;

			public float clampMin;

			public float clampMax;

			public static ModificadorDataSimple @default => new ModificadorDataSimple
			{
				inPowerAbove = 1f,
				outPowerBelow = 1f,
				modificador = 1f,
				clampMin = 0f,
				clampMax = 1f
			};

			public float Modificar(float current, float MinMod, float MaxMod, float defaultValue)
			{
				float b = current.OutInPow01(MinMod, MaxMod, inPowerAbove, outPowerBelow, defaultValue);
				return Mathf.Clamp(Mathf.Lerp(defaultValue, b, modificador), clampMin, clampMax);
			}
		}

		[Serializable]
		public struct ModificadorDataAvanzado
		{
			public float modificador;

			public OutMiddleIn powerA;

			public OutMiddleIn powerB;

			public OutMiddleIn powerC;

			public Vector2 clampA;

			public Vector2 clampB;

			public Vector2 clampC;

			public static ModificadorDataAvanzado @default => new ModificadorDataAvanzado
			{
				powerA = new OutMiddleIn(0f, 0f),
				powerB = new OutMiddleIn(0f, 0f),
				powerC = new OutMiddleIn(0f, 0f),
				modificador = 1f,
				clampA = new Vector2(-1f, -1f),
				clampB = new Vector2(-1f, -1f),
				clampC = new Vector2(-1f, -1f)
			};

			public float Modificar(float current, float MinMod, float MaxMod, float defaultMiddle)
			{
				Vector2? vector = ClampToUse(current) switch
				{
					1 => clampA, 
					2 => clampB, 
					3 => clampC, 
					_ => null, 
				};
				if (vector.HasValue)
				{
					Vector2 value = vector.Value;
					current = MathfExtension.ClampAngle2(current * 360f, value.x * 360f, value.y * 360f) / 360f;
				}
				OutMiddleIn? outMiddleIn = PowerToUse(current) switch
				{
					1 => powerA, 
					2 => powerB, 
					3 => powerC, 
					_ => null, 
				};
				if (outMiddleIn.HasValue)
				{
					OutMiddleIn value2 = outMiddleIn.Value;
					if (value2.forcedMiddle >= 0f)
					{
						defaultMiddle = value2.forcedMiddle;
					}
					if (vector.HasValue)
					{
						Vector2 value3 = vector.Value;
						float num = Mathf.Abs(value3.x - value3.y);
						current = current.OutInPow01Clamped(value3.x - num * UnityEngine.Random.Range(-0.333f, 0.333f), value3.y + num * UnityEngine.Random.Range(-0.333f, 0.333f), value2.In, value2.Out, defaultMiddle);
						current = Mathf.Clamp(current, MinMod, MaxMod);
					}
					else
					{
						current = current.OutInPow01(MinMod, MaxMod, value2.In, value2.Out, defaultMiddle);
					}
					current = Mathf.Lerp(defaultMiddle, current, modificador);
				}
				return current;
			}

			private int ClampToUse(float value)
			{
				float num = (clampA.x + clampA.y) / 2f;
				float num2 = (clampB.x + clampB.y) / 2f;
				float num3 = (clampC.x + clampC.y) / 2f;
				float num4 = Mathf.Abs(Mathf.DeltaAngle(num * 360f, value * 360f) / 360f) - Mathf.Abs(clampA.x - clampA.y);
				float num5 = Mathf.Abs(Mathf.DeltaAngle(num2 * 360f, value * 360f) / 360f) - Mathf.Abs(clampB.x - clampB.y);
				float num6 = Mathf.Abs(Mathf.DeltaAngle(num3 * 360f, value * 360f) / 360f) - Mathf.Abs(clampC.x - clampC.y);
				if (num >= 0f && num4 <= num5 && num4 <= num6)
				{
					return 1;
				}
				if (num2 >= 0f && num5 <= num4 && num5 <= num6)
				{
					return 2;
				}
				if (num3 >= 0f && num6 <= num4 && num6 <= num5)
				{
					return 3;
				}
				return 0;
			}

			private int PowerToUse(float value)
			{
				bool flag = powerA.In > 0f && powerA.Out > 0f;
				bool flag2 = powerB.In > 0f && powerB.Out > 0f;
				bool flag3 = powerC.In > 0f && powerC.Out > 0f;
				if (flag && value >= clampA.x && value <= clampA.y)
				{
					return 1;
				}
				if (flag2 && value >= clampB.x && value <= clampB.y)
				{
					return 2;
				}
				if (flag3 && value >= clampC.x && value <= clampC.y)
				{
					return 3;
				}
				if (flag)
				{
					return 1;
				}
				if (flag2)
				{
					return 2;
				}
				if (flag3)
				{
					return 3;
				}
				Debug.LogError("Siempre deberia haber un power modificador valido");
				return 0;
			}
		}

		[Serializable]
		public struct DataAvanzada
		{
			public string alteradorName;

			public int modIndex;

			public OutMiddleIn powerA;

			public OutMiddleIn powerB;

			public OutMiddleIn powerC;

			[Range(0f, 1f)]
			public float modificador;

			[Range(0f, 1f)]
			public Vector2 clampA;

			[Range(0f, 1f)]
			public Vector2 clampB;

			[Range(0f, 1f)]
			public Vector2 clampC;

			public DataAvanzada(string alteradorName, int modIndex, float inPowToMiddle, float outPowToMiddle, float modificador = 1f)
			{
				this.alteradorName = alteradorName;
				this.modIndex = modIndex;
				powerA = new OutMiddleIn(outPowToMiddle, inPowToMiddle);
				this.modificador = modificador;
				powerB = new OutMiddleIn(0f, 0f);
				powerC = new OutMiddleIn(0f, 0f);
				clampA = new Vector2(-1f, -1f);
				clampB = new Vector2(-1f, -1f);
				clampC = new Vector2(-1f, -1f);
			}

			public DataAvanzada(string alteradorName, int modIndex, float forcedMiddle, float inPowToMiddle, float outPowToMiddle, float modificador)
			{
				this.alteradorName = alteradorName;
				this.modIndex = modIndex;
				powerA = new OutMiddleIn(outPowToMiddle, forcedMiddle, inPowToMiddle);
				this.modificador = modificador;
				powerB = new OutMiddleIn(0f, 0f);
				powerC = new OutMiddleIn(0f, 0f);
				clampA = new Vector2(-1f, -1f);
				clampB = new Vector2(-1f, -1f);
				clampC = new Vector2(-1f, -1f);
			}

			public DataAvanzada(string alteradorName, int modIndex, OutMiddleIn powerA)
			{
				this.alteradorName = alteradorName;
				this.modIndex = modIndex;
				modificador = 1f;
				this.powerA = powerA;
				powerB = new OutMiddleIn(0f, 0f);
				powerC = new OutMiddleIn(0f, 0f);
				clampA = new Vector2(-1f, -1f);
				clampB = new Vector2(-1f, -1f);
				clampC = new Vector2(-1f, -1f);
			}

			public DataAvanzada(string alteradorName, int modIndex, OutMiddleIn powerA, Vector2 clampA)
			{
				this.alteradorName = alteradorName;
				this.modIndex = modIndex;
				modificador = 1f;
				this.powerA = powerA;
				powerB = new OutMiddleIn(0f, 0f);
				powerC = new OutMiddleIn(0f, 0f);
				this.clampA = clampA;
				clampB = new Vector2(-1f, -1f);
				clampC = new Vector2(-1f, -1f);
			}

			public DataAvanzada(string alteradorName, int modIndex, OutMiddleIn powerA, OutMiddleIn powerB, Vector2 clampA, Vector2 clampB)
			{
				this.alteradorName = alteradorName;
				this.modIndex = modIndex;
				modificador = 1f;
				this.powerA = powerA;
				this.powerB = powerB;
				powerC = new OutMiddleIn(0f, 0f);
				this.clampA = clampA;
				this.clampB = clampB;
				clampC = new Vector2(-1f, -1f);
			}
		}

		[Serializable]
		public struct DataSimple
		{
			public string alteradorName;

			public int modIndex;

			public float? middleValue;

			public float inPowToMiddle;

			public float outPowToMiddle;

			[Range(0f, 1f)]
			public float modificador;

			[Range(0f, 1f)]
			public float clampMin;

			[Range(0f, 1f)]
			public float clampMax;

			public DataSimple(string alteradorName, int modIndex, float? middleValue, float inPowToMiddle, float outPowToMiddle)
			{
				this.alteradorName = alteradorName;
				this.modIndex = modIndex;
				this.middleValue = middleValue;
				this.inPowToMiddle = inPowToMiddle;
				this.outPowToMiddle = outPowToMiddle;
				modificador = 1f;
				clampMin = 0f;
				clampMax = 1f;
			}

			public DataSimple(string alteradorName, int modIndex, float? middleValue, float inPowToMiddle, float outPowToMiddle, float modificador)
			{
				this.alteradorName = alteradorName;
				this.modIndex = modIndex;
				this.middleValue = middleValue;
				this.inPowToMiddle = inPowToMiddle;
				this.outPowToMiddle = outPowToMiddle;
				this.modificador = Mathf.Clamp01(modificador);
				clampMin = 0f;
				clampMax = 1f;
			}

			public DataSimple(string alteradorName, int modIndex, float? middleValue, float inPowToMiddle, float outPowToMiddle, float modificador, float clampMin, float clampMax)
			{
				this.alteradorName = alteradorName;
				this.modIndex = modIndex;
				this.middleValue = middleValue;
				this.inPowToMiddle = inPowToMiddle;
				this.outPowToMiddle = outPowToMiddle;
				this.modificador = Mathf.Clamp01(modificador);
				this.clampMin = clampMin;
				this.clampMax = clampMax;
			}

			public DataSimple(string alteradorName, int modIndex, float? middleValue, float inPowToMiddle, float outPowToMiddle, float clampMin, float clampMax)
			{
				this.alteradorName = alteradorName;
				this.modIndex = modIndex;
				this.middleValue = middleValue;
				this.inPowToMiddle = inPowToMiddle;
				this.outPowToMiddle = outPowToMiddle;
				modificador = 1f;
				this.clampMin = clampMin;
				this.clampMax = clampMax;
			}
		}

		public abstract class ModificadorBaseAvanzado
		{
			[Header("Data:")]
			[SerializeField]
			private ModificadorDataAvanzado m_data = ModificadorDataAvanzado.@default;

			[ReadOnlyUI]
			[SerializeField]
			private float m_lastValueEntrante;

			[ReadOnlyUI]
			[SerializeField]
			private float m_lastValueResult;

			public void SetPowers(float inPower, float outPower)
			{
				m_data.powerA.In = inPower;
				m_data.powerA.Out = outPower;
			}

			public void SetPowers(OutMiddleIn powerA, OutMiddleIn powerB, OutMiddleIn powerC)
			{
				m_data.powerA = powerA;
				m_data.powerB = powerB;
				m_data.powerC = powerC;
			}

			public void SetModificador(float mod)
			{
				m_data.modificador = Mathf.Clamp01(mod);
			}

			public void SetMinMaxClamp(Vector2 clampA, Vector2 clampB, Vector2 clampC)
			{
				SetMinMaxClamp(ref m_data.clampA, clampA);
				SetMinMaxClamp(ref m_data.clampB, clampB);
				SetMinMaxClamp(ref m_data.clampC, clampC);
			}

			private void SetMinMaxClamp(ref Vector2 rangeTarget, Vector2 rangeUser)
			{
				SetMinMaxClamp(ref rangeTarget, rangeUser.x, rangeUser.y);
			}

			private void SetMinMaxClamp(ref Vector2 range, float min, float max)
			{
				range.x = min;
				range.y = max;
			}

			private void SetPowers(ref OutMiddleIn target, OutMiddleIn user)
			{
				target = user;
			}

			public float Modificar(float current, float MinMod, float MaxMod, float defaultMiddle)
			{
				if (MinMod < 0f || MinMod > 1f)
				{
					throw new InvalidOperationException();
				}
				if (MaxMod < 0f || MaxMod > 1f)
				{
					throw new InvalidOperationException();
				}
				if (MinMod >= MaxMod)
				{
					throw new InvalidOperationException();
				}
				m_lastValueEntrante = Mathf.Lerp(MinMod, MaxMod, current);
				m_lastValueResult = m_data.Modificar(current, MinMod, MaxMod, defaultMiddle);
				return m_lastValueResult;
			}
		}

		public abstract class ModificadorBaseSimple
		{
			[Header("Data:")]
			[SerializeField]
			private ModificadorDataSimple m_data = ModificadorDataSimple.@default;

			[ReadOnlyUI]
			[SerializeField]
			private float m_lastValueEntrante;

			[ReadOnlyUI]
			[SerializeField]
			private float m_lastValueResult;

			[Obsolete("", true)]
			public void SetDefaultValue(float value)
			{
			}

			public void SetPowers(float inPower, float outPower)
			{
				m_data.inPowerAbove = inPower;
				m_data.outPowerBelow = outPower;
			}

			public void SetModificador(float mod)
			{
				m_data.modificador = Mathf.Clamp01(mod);
			}

			public void SetMinMaxClamp(float min, float max)
			{
				if (min < 0f || min > 1f)
				{
					throw new InvalidOperationException();
				}
				if (max < 0f || max > 1f)
				{
					throw new InvalidOperationException();
				}
				if (min >= max)
				{
					throw new InvalidOperationException();
				}
				m_data.clampMin = min;
				m_data.clampMax = max;
			}

			public float Modificar(float current, float MinMod, float MaxMod, float defaultValue)
			{
				if (defaultValue < 0f || defaultValue > 1f)
				{
					throw new InvalidOperationException();
				}
				if (MinMod < 0f || MinMod > 1f)
				{
					throw new InvalidOperationException();
				}
				if (MaxMod < 0f || MaxMod > 1f)
				{
					throw new InvalidOperationException();
				}
				if (MinMod >= MaxMod)
				{
					throw new InvalidOperationException();
				}
				m_lastValueEntrante = Mathf.Lerp(MinMod, MaxMod, current);
				m_lastValueResult = m_data.Modificar(current, MinMod, MaxMod, defaultValue);
				return m_lastValueResult;
			}
		}

		[Serializable]
		public class ModificadorAvanzadoParaNombre : ModificadorBaseAvanzado
		{
			[Header("Para:")]
			[SerializeField]
			private string m_name;

			public string name => m_name;

			public void SetName(string n)
			{
				m_name = n;
			}
		}

		[Serializable]
		public class ModificadorSimpleParaNombre : ModificadorBaseSimple
		{
			[Header("Para:")]
			[SerializeField]
			private string m_name;

			public string name => m_name;

			public void SetName(string n)
			{
				m_name = n;
			}
		}

		[Serializable]
		public class ModificadorAvanzadoParaNombreIndex : ModificadorAvanzadoParaNombre
		{
			[SerializeField]
			private int m_index;

			public int index => m_index;

			public void SetIndex(int i)
			{
				m_index = i;
			}
		}

		[Serializable]
		public class ModificadorSimpleParaNombreIndex : ModificadorSimpleParaNombre
		{
			[SerializeField]
			private int m_index;

			public int index => m_index;

			public void SetIndex(int i)
			{
				m_index = i;
			}
		}

		public static void ModificarRandomizadoDeAparienciaV2(IReadOnlyDictionary<string, ModificadoresDeAlterador> apariencia, MapaDeAlteracionesAparienciaFemeninaBase mapaDefault)
		{
			if (!ConfiguracionGlobal.nerfRandomGeneratorDeApariencia)
			{
				return;
			}
			mapaDefault.PrepareAlteradoresDicc();
			MapasDeModificacionDeRandomizadoDeAparienciaFemenina instance = MapaSingleton<MapasDeModificacionDeRandomizadoDeAparienciaFemenina>.instance;
			if (instance.activado)
			{
				for (int i = 0; i < instance.mapas.Count; i++)
				{
					instance.mapas[i].ApplyTo(apariencia, mapaDefault.preparedAlteradoresDicc);
				}
			}
		}

		public static void ModificarRandomizadoDePersonalidadV2(IReadOnlyDictionary<string, ModificadoresDeAlterador> personalidad, MapaDeAlteracionesPersonalidadFemeninaBase mapaDefault)
		{
			if (ConfiguracionGlobal.nerfRandomGeneratorDePersonalidad)
			{
				mapaDefault.PrepareAlteradoresDicc();
				MapasDeModificacionDeRandomizadoDePersonalidadFemenina instance = MapaSingleton<MapasDeModificacionDeRandomizadoDePersonalidadFemenina>.instance;
				for (int i = 0; i < instance.mapas.Count; i++)
				{
					instance.mapas[i].ApplyTo(personalidad, mapaDefault.preparedAlteradoresDicc);
				}
			}
		}
	}
}
