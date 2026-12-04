using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores
{
	public abstract class AlteradorPorcentaje : Alterador
	{
		private List<float> m_temp2 = new List<float>();

		private List<float> m_tempDeZeroAUnoDefaultMods = new List<float>();

		private static List<float> m_temp = new List<float>();

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		protected static float Clamp100(float v)
		{
			return MathF.Min(MathF.Max(v, 0f), 100f);
		}

		protected AlteradorPorcentaje(string name, HolderDeAlteradores holder)
			: base(name, holder)
		{
		}

		public abstract void ChangeValues(IList<float> valores);

		public abstract void ChangeValuesUnclamped(IList<float> valores);

		public abstract void GetValues(IList<float> result);

		public abstract void GetModificadoresPorDefecto(IList<float> deZeroAUnoModsResult);

		public abstract float GetModificadorPorDefecto(int valorIndex);

		public abstract void ChangeValues(int valorIndex, float valor);

		public sealed override void ModificarInOut(IList<float> deZeroAUnoMods, float power)
		{
			try
			{
				GetModificadoresPorDefecto(m_tempDeZeroAUnoDefaultMods);
				if (m_tempDeZeroAUnoDefaultMods.Count != cantidadDeModificadores)
				{
					throw new InvalidOperationException();
				}
				int num = Mathf.Min(cantidadDeModificadores, deZeroAUnoMods.Count);
				for (int i = 0; i < num; i++)
				{
					float num2 = Mathf.Clamp01(m_tempDeZeroAUnoDefaultMods[i]);
					float item;
					if (num2 == 0f)
					{
						item = deZeroAUnoMods[i].InPow(power);
					}
					else if (num2 == 1f)
					{
						item = deZeroAUnoMods[i].OutPow(power);
					}
					else
					{
						float num3 = Mathf.Clamp01(deZeroAUnoMods[i]);
						if (num3 > num2)
						{
							float num4 = num3 - num2;
							float num5 = 1f / (1f - num2);
							item = (num4 * num5).InPow(power) / num5 + num2;
						}
						else if (num3 < num2)
						{
							float num6 = 1f / num2;
							item = (num3 * num6).OutPow(power) / num6;
						}
						else
						{
							item = num3;
						}
					}
					m_temp2.Add(item);
				}
				Modificar(m_temp2);
			}
			finally
			{
				m_tempDeZeroAUnoDefaultMods.Clear();
				m_temp2.Clear();
			}
		}

		public sealed override void Modificar(IList<float> deZeroAUnoMods)
		{
			try
			{
				int num = Mathf.Min(cantidadDeModificadores, deZeroAUnoMods.Count);
				for (int i = 0; i < num; i++)
				{
					float mod = deZeroAUnoMods[i];
					float item = LerpModificador(mod, i);
					m_temp.Add(item);
				}
				ChangeValues(m_temp);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public sealed override void ModificarInOut(int valorIndex, float deZeroAUnoMod, float power)
		{
			if (valorIndex < 0 || valorIndex >= cantidadDeModificadores)
			{
				throw new InvalidOperationException();
			}
			float num = Mathf.Clamp01(GetModificadorPorDefecto(valorIndex));
			float deZeroAUnoMod2;
			if (num == 0f)
			{
				deZeroAUnoMod2 = deZeroAUnoMod.InPow(power);
			}
			else if (num == 1f)
			{
				deZeroAUnoMod2 = deZeroAUnoMod.OutPow(power);
			}
			else
			{
				float num2 = Mathf.Clamp01(deZeroAUnoMod);
				if (num2 > num)
				{
					float num3 = num2 - num;
					float num4 = 1f / (1f - num);
					deZeroAUnoMod2 = (num3 * num4).InPow(power) / num4 + num;
				}
				else if (num2 < num)
				{
					float num5 = 1f / num;
					deZeroAUnoMod2 = (num2 * num5).OutPow(power) / num5;
				}
				else
				{
					deZeroAUnoMod2 = num2;
				}
			}
			Modificar(valorIndex, deZeroAUnoMod2);
		}

		public sealed override void Modificar(int valorIndex, float deZeroAUnoMod)
		{
			float valor = LerpModificador(deZeroAUnoMod, valorIndex);
			ChangeValues(valorIndex, valor);
		}

		public sealed override void AddionarValorUnclamped(IList<float> puntos)
		{
			try
			{
				GetValues(m_temp);
				int b = Mathf.Min(cantidadDeModificadores, puntos.Count);
				b = Mathf.Min(m_temp.Count, b);
				for (int i = 0; i < b; i++)
				{
					float num = m_temp[i];
					float num2 = puntos[i];
					m_temp[i] = num + num2;
				}
				ChangeValuesUnclamped(m_temp);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public sealed override void ModificarValores(IList<float> deZeroA100Valores)
		{
			try
			{
				int num = Mathf.Min(cantidadDeModificadores, deZeroA100Valores.Count);
				for (int i = 0; i < num; i++)
				{
					float item = Mathf.Clamp(deZeroA100Valores[i], 0f, 100f);
					m_temp.Add(item);
				}
				ChangeValues(m_temp);
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public sealed override void ExportarModificadores(IList<float> deZeroAUnoMods)
		{
			try
			{
				GetValues(m_temp);
				int num = Mathf.Min(cantidadDeModificadores, m_temp.Count);
				for (int i = 0; i < num; i++)
				{
					float item = InverseLerpModificador(m_temp[i], i);
					deZeroAUnoMods.Add(item);
				}
			}
			finally
			{
				m_temp.Clear();
			}
		}

		public sealed override void ExportarValores(IList<float> deZeroA100Valores)
		{
			try
			{
				GetValues(m_temp);
				int num = Mathf.Min(cantidadDeModificadores, m_temp.Count);
				for (int i = 0; i < num; i++)
				{
					deZeroA100Valores.Add(m_temp[i]);
				}
			}
			finally
			{
				m_temp.Clear();
			}
		}

		protected virtual float LerpModificador(float mod, int index)
		{
			return Mathf.Clamp01(mod) * 100f;
		}

		protected virtual float InverseLerpModificador(float valor, int index)
		{
			return Mathf.Clamp01(valor / 100f);
		}

		protected static float ConvertirPorcentageAMod(float porcentaje)
		{
			if (porcentaje == 50f)
			{
				return 0f;
			}
			if (porcentaje < 50f)
			{
				return Mathf.InverseLerp(50f, 0f, porcentaje);
			}
			return Mathf.InverseLerp(50f, 100f, porcentaje);
		}

		protected static float ConvertirPorcentageAModPolarizado(float porcentaje)
		{
			if (porcentaje == 50f)
			{
				return 0f;
			}
			if (porcentaje < 50f)
			{
				return 0f - Mathf.InverseLerp(50f, 0f, porcentaje);
			}
			return Mathf.InverseLerp(50f, 100f, porcentaje);
		}

		protected override void Destroyed(bool quitting)
		{
		}
	}
}
