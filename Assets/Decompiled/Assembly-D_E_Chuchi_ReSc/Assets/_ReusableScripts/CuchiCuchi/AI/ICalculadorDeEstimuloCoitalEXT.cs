using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class ICalculadorDeEstimuloCoitalEXT
	{
		private class Comparer : IComparer<ICalculoDeEstimuloCoitalHole>
		{
			public Dictionary<ICalculoDeEstimuloCoitalHole, float> puntanjes = new Dictionary<ICalculoDeEstimuloCoitalHole, float>();

			public int Compare(ICalculoDeEstimuloCoitalHole x, ICalculoDeEstimuloCoitalHole y)
			{
				float num = puntanjes[x];
				float value = puntanjes[y];
				return -1 * num.CompareTo(value);
			}
		}

		private static Comparer m_Comparer = new Comparer();

		public static void GetEstado(this ICalculoDeEstimuloCoital calculo, int index, out UmbralBasico.Estado estado)
		{
			if (calculo.vaginal != null && calculo.anal != null && calculo.facial != null)
			{
				GetEstadoReference(calculo.vaginal, calculo.anal, calculo.facial, index, out estado);
			}
			else
			{
				if (calculo.vaginal == null && calculo.anal == null && calculo.facial == null)
				{
					estado = default(UmbralBasico.Estado);
					return;
				}
				if (calculo.vaginal == null && calculo.anal != null && calculo.facial != null)
				{
					GetEstadoReference(calculo.anal, calculo.facial, index, out estado);
				}
				else if (calculo.vaginal != null && calculo.anal == null && calculo.facial != null)
				{
					GetEstadoReference(calculo.vaginal, calculo.facial, index, out estado);
				}
				else if (calculo.vaginal != null && calculo.anal != null && calculo.facial == null)
				{
					GetEstadoReference(calculo.vaginal, calculo.anal, index, out estado);
				}
				else if (calculo.vaginal == null && calculo.anal == null && calculo.facial != null)
				{
					GetEstadoReference(calculo.facial, index, out estado);
				}
				else if (calculo.vaginal == null && calculo.anal != null && calculo.facial == null)
				{
					GetEstadoReference(calculo.anal, index, out estado);
				}
				else if (calculo.vaginal != null && calculo.anal == null && calculo.facial == null)
				{
					GetEstadoReference(calculo.vaginal, index, out estado);
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		public static void SetEstado(this ICalculoDeEstimuloCoital calculo, int index, ref UmbralBasico.Estado estado)
		{
			if (calculo.vaginal != null && calculo.anal != null && calculo.facial != null)
			{
				SetEstadoReference(calculo.vaginal, calculo.anal, calculo.facial, index, ref estado);
			}
			else
			{
				if (calculo.vaginal == null && calculo.anal == null && calculo.facial == null)
				{
					return;
				}
				if (calculo.vaginal == null && calculo.anal != null && calculo.facial != null)
				{
					SetEstadoReference(calculo.anal, calculo.facial, index, ref estado);
				}
				else if (calculo.vaginal != null && calculo.anal == null && calculo.facial != null)
				{
					SetEstadoReference(calculo.vaginal, calculo.facial, index, ref estado);
				}
				else if (calculo.vaginal != null && calculo.anal != null && calculo.facial == null)
				{
					SetEstadoReference(calculo.vaginal, calculo.anal, index, ref estado);
				}
				else if (calculo.vaginal == null && calculo.anal == null && calculo.facial != null)
				{
					SetEstadoReference(calculo.facial, index, ref estado);
				}
				else if (calculo.vaginal == null && calculo.anal != null && calculo.facial == null)
				{
					SetEstadoReference(calculo.anal, index, ref estado);
				}
				else if (calculo.vaginal != null && calculo.anal == null && calculo.facial == null)
				{
					SetEstadoReference(calculo.vaginal, index, ref estado);
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		private static void GetEstadoReference(ICalculoDeEstimuloCoitalHole primero, ICalculoDeEstimuloCoitalHole segundo, ICalculoDeEstimuloCoitalHole tercero, int index, out UmbralBasico.Estado estado)
		{
			if (index >= primero.cantidadDeEstados + segundo.cantidadDeEstados)
			{
				tercero.GetEstadoCopia(index - (primero.cantidadDeEstados + segundo.cantidadDeEstados), out estado);
			}
			else if (index >= primero.cantidadDeEstados)
			{
				segundo.GetEstadoCopia(index - primero.cantidadDeEstados, out estado);
			}
			else
			{
				primero.GetEstadoCopia(index, out estado);
			}
		}

		private static void GetEstadoReference(ICalculoDeEstimuloCoitalHole primero, ICalculoDeEstimuloCoitalHole segundo, int index, out UmbralBasico.Estado estado)
		{
			if (index >= primero.cantidadDeEstados)
			{
				segundo.GetEstadoCopia(index - primero.cantidadDeEstados, out estado);
			}
			else
			{
				primero.GetEstadoCopia(index, out estado);
			}
		}

		private static void GetEstadoReference(ICalculoDeEstimuloCoitalHole primero, int index, out UmbralBasico.Estado estado)
		{
			primero.GetEstadoCopia(index, out estado);
		}

		private static void SetEstadoReference(ICalculoDeEstimuloCoitalHole primero, ICalculoDeEstimuloCoitalHole segundo, ICalculoDeEstimuloCoitalHole tercero, int index, ref UmbralBasico.Estado estado)
		{
			if (index >= primero.cantidadDeEstados + segundo.cantidadDeEstados)
			{
				tercero.SobreEscribirEstado(index - (primero.cantidadDeEstados + segundo.cantidadDeEstados), ref estado);
			}
			else if (index >= primero.cantidadDeEstados)
			{
				segundo.SobreEscribirEstado(index - primero.cantidadDeEstados, ref estado);
			}
			else
			{
				primero.SobreEscribirEstado(index, ref estado);
			}
		}

		private static void SetEstadoReference(ICalculoDeEstimuloCoitalHole primero, ICalculoDeEstimuloCoitalHole segundo, int index, ref UmbralBasico.Estado estado)
		{
			if (index >= primero.cantidadDeEstados)
			{
				segundo.SobreEscribirEstado(index - primero.cantidadDeEstados, ref estado);
			}
			else
			{
				primero.SobreEscribirEstado(index, ref estado);
			}
		}

		private static void SetEstadoReference(ICalculoDeEstimuloCoitalHole primero, int index, ref UmbralBasico.Estado estado)
		{
			primero.SobreEscribirEstado(index, ref estado);
		}

		[Obsolete("", true)]
		public static ICalculoDeEstimuloCoitalHole GetMasFuerte(this ICalculadorDeEstimuloCoital calculador)
		{
			ICalculoDeEstimuloCoital calculos = calculador.GetCalculos();
			if (calculos == null)
			{
				return null;
			}
			float? mas = GetMas(calculos.anal);
			float? mas2 = GetMas(calculos.vaginal);
			float? mas3 = GetMas(calculos.facial);
			if (MayorQue(mas, mas2) && MayorQue(mas, mas3))
			{
				return calculos.anal;
			}
			if (MayorQue(mas2, mas3) && MayorQue(mas2, mas))
			{
				return calculos.vaginal;
			}
			if (MayorQue(mas3, mas) && MayorQue(mas3, mas2))
			{
				return calculos.facial;
			}
			throw new ArgumentOutOfRangeException("?????");
		}

		[Obsolete("deben almacenarse tdas los calculos a la vez, osea, oral, vag, anal y sus sub estados, profundidad, anchura, etc, si no la meoria ni interacciones en scena funciona bien", true)]
		public static void GetMasFuerte(this ICalculadorDeEstimuloCoital calculador, out ICalculoDeEstimuloCoitalHole masFuerte, List<ICalculoDeEstimuloCoitalHole> masFuerteAlMasDebil)
		{
			try
			{
				masFuerteAlMasDebil.Clear();
				ICalculoDeEstimuloCoital calculos = calculador.GetCalculos();
				if (calculos == null)
				{
					masFuerte = null;
					return;
				}
				float? mas = GetMas(calculos.anal);
				float? mas2 = GetMas(calculos.vaginal);
				float? mas3 = GetMas(calculos.facial);
				if (mas.HasValue)
				{
					masFuerteAlMasDebil.Add(calculos.anal);
					m_Comparer.puntanjes.Add(calculos.anal, mas.Value);
				}
				if (mas2.HasValue)
				{
					masFuerteAlMasDebil.Add(calculos.vaginal);
					m_Comparer.puntanjes.Add(calculos.vaginal, mas2.Value);
				}
				if (mas3.HasValue)
				{
					masFuerteAlMasDebil.Add(calculos.facial);
					m_Comparer.puntanjes.Add(calculos.facial, mas3.Value);
				}
				masFuerteAlMasDebil.Sort(m_Comparer);
				if (masFuerteAlMasDebil.Count > 0)
				{
					masFuerte = masFuerteAlMasDebil[0];
				}
				else
				{
					masFuerte = null;
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
			finally
			{
				m_Comparer.puntanjes.Clear();
			}
		}

		[Obsolete("deben almacenarse tdas los calculos a la vez, osea, oral, vag, anal y sus sub estados, profundidad, anchura, etc, si no la meoria ni interacciones en scena funciona bien", true)]
		private static float? GetMas(ICalculoDeEstimuloCoitalHole calc)
		{
			if (calc == null)
			{
				return null;
			}
			UmbralBasico.Estado masFuerte = default(UmbralBasico.Estado);
			calc.GetMasFuerte(out masFuerte);
			return masFuerte.estimulacionGeneradaEnFrame;
		}

		private static bool MayorQue(float? a, float? b)
		{
			if (!a.HasValue)
			{
				return false;
			}
			if (!b.HasValue)
			{
				return true;
			}
			return a.Value >= b.Value;
		}
	}
}
