using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public static class ICalculoHelpler
	{
		private static Comparison<ICalculoDeInteracionEstimulanteConEstado> comparison = (ICalculoDeInteracionEstimulanteConEstado a, ICalculoDeInteracionEstimulanteConEstado b) => b.estimuloGeneradoEnFrame.CompareTo(a.estimuloGeneradoEnFrame);

		public static bool EstimuloInvertidoEsValidoOrDefault(this ICalculoDeInteracionEstimulante calc)
		{
			if (calc.estimuloBasico.tieneCopiaInvertida)
			{
				return calc.EstimuloInvertidoEsValido();
			}
			return true;
		}

		public static bool EstimuloInvertidoEsValido(this ICalculoDeInteracionEstimulante calc)
		{
			if (calc == null || calc.estimuloBasico == null || calc.estimuloInvertidoBasico == null)
			{
				return false;
			}
			if (calc.estimuloBasico.tieneCopiaInvertida)
			{
				return calc.estimuloInvertidoBasico.esCopiaInvertida;
			}
			return false;
		}

		public static void SortMasFuerteAlMasDebil(this List<ICalculoDeInteracionEstimulanteConEstado> calculos)
		{
			calculos.Sort(comparison);
		}

		public static TipoDeEstimuloCoitalSegundaria ObtenerTipoDeEstimuloCoitalSegundaria(this ICalculoDeEstimulo calculo, int estadoIndex)
		{
			if (!(calculo is ICalculoDeEstimuloCoitalHoleConSubTipoSegundario calculoDeEstimuloCoitalHoleConSubTipoSegundario))
			{
				return TipoDeEstimuloCoitalSegundaria.None;
			}
			return calculoDeEstimuloCoitalHoleConSubTipoSegundario.GetTipoDeEstimuloCoitalSegundariaDeIndex(estadoIndex);
		}

		public static ICharacterUnico GetCharacter(this ICalculoDeInteracionEstimulante calculo)
		{
			if (calculo == null)
			{
				return null;
			}
			IInteracionEstimulanteBasicaPertenecibleDeCharacter estimuloBasico = calculo.estimuloBasico;
			if (estimuloBasico == null)
			{
				return null;
			}
			if (!(estimuloBasico.GetRealEstimulante is IPertenecibleDeCharacter obj))
			{
				return estimuloBasico.GetRealEstimulante as ICharacterUnico;
			}
			try
			{
				return (Character)obj.GetRootOwner();
			}
			catch (Exception ex)
			{
				Debug.LogError("TODO: Para ahorrar tiempo no se implemento icharacter sino character directamente");
				throw ex;
			}
		}

		[Obsolete("es (int)DireccionDeEstimulo", true)]
		public static int ObtenerDireccionParaDialogos(this DireccionDeEstimulo direccion)
		{
			if (direccion != DireccionDeEstimulo.recibida)
			{
				return 2;
			}
			return 1;
		}

		[Obsolete("", true)]
		public static int ObtenerDireccionParaDialogos(this ICalculoDeEstimulo calculo)
		{
			if (!(calculo is ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante))
			{
				return 0;
			}
			if (calculoDeInteracionEstimulante.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return 2;
			}
			return 1;
		}

		public static int ObtenerDireccionParaDialogosV2(this ICalculoDeEstimulo calculo)
		{
			if (!(calculo is ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante))
			{
				return -1;
			}
			return (int)calculoDeInteracionEstimulante.estimuloBasico.tipo;
		}

		public static ParteDelCuerpoHumano PartePrincipalEstimulada(this ICalculoDeInteracionEstimulante calculo, bool usarInvertido)
		{
			if (usarInvertido)
			{
				return calculo.PartePrincipalEstimulada(calculo.estimuloInvertidoBasico);
			}
			return calculo.PartePrincipalEstimulada(calculo.estimuloBasico);
		}

		public static ParteDelCuerpoHumano PartePrincipalEstimulada(this ICalculoDeEstimulo calculo, InteracionEstimulanteBasica estimulo)
		{
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.concentToHero:
			case ReaccionHumana.placer:
			case ReaccionHumana.arousal:
			case ReaccionHumana.decepcion:
				return estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor);
			case ReaccionHumana.dolor:
				return estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor);
			case ReaccionHumana.rabia:
			case ReaccionHumana.miedo:
				return estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor);
			case ReaccionHumana.desHielo:
				return estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed);
			default:
				throw new ArgumentOutOfRangeException(calculo.emocion.reaccion.ToString());
			}
		}

		public static PrioridadDeParteDelCuerpoHumanoContexto PrioridadContexto(this ICalculoDeEstimulo calculo)
		{
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.concentToHero:
			case ReaccionHumana.placer:
			case ReaccionHumana.arousal:
			case ReaccionHumana.decepcion:
				return PrioridadDeParteDelCuerpoHumanoContexto.erogenoMayor;
			case ReaccionHumana.dolor:
				return PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor;
			case ReaccionHumana.rabia:
			case ReaccionHumana.miedo:
				return PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor;
			case ReaccionHumana.desHielo:
				return PrioridadDeParteDelCuerpoHumanoContexto.@fixed;
			default:
				throw new ArgumentOutOfRangeException(calculo.emocion.reaccion.ToString());
			}
		}

		public static void GetPenetracionEstado(this ICalculoDeEstimuloCoitalHole calculo, out UmbralBasico.Estado penetracion)
		{
			calculo.GetEstados(out penetracion, out var _, out var _, out var _, out var _);
		}

		public static void GetProfundidadEstado(this ICalculoDeEstimuloCoitalHole calculo, out UmbralBasico.Estado profundidad)
		{
			calculo.GetEstados(out var _, out var _, out var _, out profundidad, out var _);
		}

		public static void GetAnchuraEstado(this ICalculoDeEstimuloCoitalHole calculo, out UmbralBasico.Estado anchura)
		{
			calculo.GetEstados(out var _, out var _, out var _, out var _, out anchura);
		}

		[Obsolete("", true)]
		public static UmbralBasico.Estado GetMasFuerte(this ICalculoDeEstimuloCoitalHole calculo)
		{
			UmbralBasico.Estado penetracion = calculo.penetracion;
			UmbralBasico.Estado profundidad = calculo.profundidad;
			UmbralBasico.Estado anchura = calculo.anchura;
			UmbralBasico.Estado apertura = calculo.apertura;
			UmbralBasico.Estado movimiento = calculo.movimiento;
			if (penetracion.estimulacionGeneradaEnFrame >= profundidad.estimulacionGeneradaEnFrame && penetracion.estimulacionGeneradaEnFrame >= anchura.estimulacionGeneradaEnFrame && penetracion.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame && penetracion.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				return penetracion;
			}
			if (profundidad.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && profundidad.estimulacionGeneradaEnFrame >= anchura.estimulacionGeneradaEnFrame && profundidad.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame && profundidad.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				return profundidad;
			}
			if (anchura.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && anchura.estimulacionGeneradaEnFrame >= profundidad.estimulacionGeneradaEnFrame && anchura.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame && anchura.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				return anchura;
			}
			if (apertura.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && apertura.estimulacionGeneradaEnFrame >= profundidad.estimulacionGeneradaEnFrame && apertura.estimulacionGeneradaEnFrame >= anchura.estimulacionGeneradaEnFrame && apertura.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				return apertura;
			}
			if (movimiento.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && movimiento.estimulacionGeneradaEnFrame >= profundidad.estimulacionGeneradaEnFrame && movimiento.estimulacionGeneradaEnFrame >= anchura.estimulacionGeneradaEnFrame && movimiento.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame)
			{
				return movimiento;
			}
			throw new ArgumentOutOfRangeException("???????");
		}

		[Obsolete("", true)]
		public static void GetMasFuerte(this ICalculoDeEstimuloCoitalHole calculo, out UmbralBasico.Estado masFuerte)
		{
			UmbralBasico.Estado penetracion = default(UmbralBasico.Estado);
			UmbralBasico.Estado profundidad = default(UmbralBasico.Estado);
			UmbralBasico.Estado anchura = default(UmbralBasico.Estado);
			UmbralBasico.Estado apertura = default(UmbralBasico.Estado);
			UmbralBasico.Estado movimiento = default(UmbralBasico.Estado);
			calculo.GetEstados(out penetracion, out apertura, out movimiento, out profundidad, out anchura);
			if (penetracion.estimulacionGeneradaEnFrame >= profundidad.estimulacionGeneradaEnFrame && penetracion.estimulacionGeneradaEnFrame >= anchura.estimulacionGeneradaEnFrame && penetracion.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame && penetracion.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				masFuerte = penetracion;
				return;
			}
			if (profundidad.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && profundidad.estimulacionGeneradaEnFrame >= anchura.estimulacionGeneradaEnFrame && profundidad.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame && profundidad.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				masFuerte = profundidad;
				return;
			}
			if (anchura.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && anchura.estimulacionGeneradaEnFrame >= profundidad.estimulacionGeneradaEnFrame && anchura.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame && anchura.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				masFuerte = anchura;
				return;
			}
			if (apertura.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && apertura.estimulacionGeneradaEnFrame >= profundidad.estimulacionGeneradaEnFrame && apertura.estimulacionGeneradaEnFrame >= anchura.estimulacionGeneradaEnFrame && apertura.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				masFuerte = apertura;
				return;
			}
			if (movimiento.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && movimiento.estimulacionGeneradaEnFrame >= profundidad.estimulacionGeneradaEnFrame && movimiento.estimulacionGeneradaEnFrame >= anchura.estimulacionGeneradaEnFrame && movimiento.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame)
			{
				masFuerte = movimiento;
				return;
			}
			throw new ArgumentOutOfRangeException("???????");
		}

		[Obsolete("", true)]
		public static void GetMasFuerteSinAnchuraNiProfundidad(this ICalculoDeEstimuloCoitalHole calculo, out UmbralBasico.Estado masFuerte)
		{
			UmbralBasico.Estado penetracion = default(UmbralBasico.Estado);
			UmbralBasico.Estado profundidad = default(UmbralBasico.Estado);
			UmbralBasico.Estado anchura = default(UmbralBasico.Estado);
			UmbralBasico.Estado apertura = default(UmbralBasico.Estado);
			UmbralBasico.Estado movimiento = default(UmbralBasico.Estado);
			calculo.GetEstados(out penetracion, out apertura, out movimiento, out profundidad, out anchura);
			if (penetracion.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame && penetracion.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				masFuerte = penetracion;
				return;
			}
			if (apertura.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && apertura.estimulacionGeneradaEnFrame >= movimiento.estimulacionGeneradaEnFrame)
			{
				masFuerte = apertura;
				return;
			}
			if (movimiento.estimulacionGeneradaEnFrame >= penetracion.estimulacionGeneradaEnFrame && movimiento.estimulacionGeneradaEnFrame >= apertura.estimulacionGeneradaEnFrame)
			{
				masFuerte = movimiento;
				return;
			}
			throw new ArgumentOutOfRangeException("???????");
		}

		public static double PrioridadVisual(this ICalculoDeEstimuloVisual calculo, EmocionesHumanasBase emos, EstimuloVisual estimulo, UmbralBasico.Estado? estado, ParteQuePuedeEstimular? estimulanteParte, double mod = 1.0, double adding = 0.0)
		{
			double num = estimulo?.tipoDeEstimuloVisual.Prioridad() ?? 1f;
			mod *= (double)((!estimulanteParte.HasValue || estimulanteParte.Value != ParteQuePuedeEstimular.semen || estimulo.tipo != DireccionDeEstimulo.dada) ? 1 : 1000);
			return calculo.Prioridad(emos, estimulo, estado, estimulanteParte, num * mod, adding);
		}

		public static double PrioridadTactil(this ICalculoDeEstimuloTactil calculo, EmocionesHumanasBase emos, EstimuloTactil estimulo, UmbralBasico.Estado? estado, ParteQuePuedeEstimular? estimulanteParte, double mod = 1.0, double adding = 0.0)
		{
			double num = estimulo?.tipoDeEstimuloTactil.Prioridad() ?? 1f;
			return calculo.Prioridad(emos, estimulo, estado, estimulanteParte, num * mod, adding);
		}

		public static double PrioridadCoital(this ICalculoDeEstimuloCoitalHole calculo, EmocionesHumanasBase emos, EstimuloPenetrante estimulo, UmbralBasico.Estado? penetracion, UmbralBasico.Estado? apertura, UmbralBasico.Estado? movimiento, UmbralBasico.Estado? profundidad, UmbralBasico.Estado? anchura, ParteQuePuedeEstimular? estimulanteParte, double mod = 1.0, double adding = 0.0)
		{
			mod *= (double)((calculo.emocion.reaccion.EsPositiva() || emos == null) ? 1f : Mathf.Lerp(0.1f, 1f, emos.ObtenerEmocion(calculo.emocion.reaccion)?.value.mod.OutPow(2f) ?? 1f));
			double num = estimulo?.tipoDeEstimuloCoital.Prioridad() ?? 1f;
			double num2 = ((!penetracion.HasValue) ? 1.0 : penetracion.Value.GetPrioridadSinPost());
			double num3 = ((!apertura.HasValue) ? 1.0 : apertura.Value.GetPrioridadSinPost());
			double num4 = ((!movimiento.HasValue) ? 1.0 : movimiento.Value.GetPrioridadSinPost());
			double num5 = ((!profundidad.HasValue) ? 1.0 : profundidad.Value.GetPrioridadSinPost());
			double num6 = ((!anchura.HasValue) ? 1.0 : anchura.Value.GetPrioridadSinPost());
			mod *= PorEmoCercaAMAx(calculo, emos);
			return calculo.Prioridad(estimulo, num2 + num3 + num4 + num5 + num6, estimulanteParte, num * mod, adding);
		}

		public static double PrioridadCoitalSimple(this ICalculoDeEstimulo calculo, EmocionesHumanasBase emos, EstimuloPenetrante estimulo, UmbralBasico.Estado? single, ParteQuePuedeEstimular? estimulanteParte, double mod = 1.0, double adding = 0.0)
		{
			mod *= (double)((calculo.emocion.reaccion.EsPositiva() || emos == null) ? 1f : Mathf.Lerp(0.1f, 1f, emos.ObtenerEmocion(calculo.emocion.reaccion)?.value.mod.OutPow(2f) ?? 1f));
			double num = estimulo?.tipoDeEstimuloCoital.Prioridad() ?? 1f;
			double estadoPrioridadSinPost = ((!single.HasValue) ? 1.0 : single.Value.GetPrioridadSinPost());
			mod *= PorEmoCercaAMAx(calculo, emos);
			return calculo.Prioridad(estimulo, estadoPrioridadSinPost, estimulanteParte, num * mod, adding);
		}

		private static double PorEmoCercaAMAx(ICalculoDeEstimulo calculo, EmocionesHumanasBase emos)
		{
			double num = 1.0;
			if (emos != null)
			{
				num *= (double)Mathf.Lerp(1f, 100f, emos.ObtenerEmocion(calculo.emocion.reaccion)?.value.mod.InPow(12f) ?? 0f);
			}
			return num;
		}

		public static double Prioridad(this ICalculoDeEstimulo calculo, EmocionesHumanasBase emos, InteracionEstimulanteBasica estimulo, UmbralBasico.Estado? estado, ParteQuePuedeEstimular? estimulanteParte, double mod = 1.0, double adding = 0.0)
		{
			mod *= PorEmoCercaAMAx(calculo, emos);
			double estadoPrioridadSinPost = ((!estado.HasValue) ? 1.0 : estado.Value.GetPrioridadSinPost());
			return calculo.Prioridad(estimulo, estadoPrioridadSinPost, estimulanteParte, mod, adding);
		}

		public static double Prioridad(this ICalculoDeEstimulo calculo, InteracionEstimulanteBasica estimulo, double estadoPrioridadSinPost, ParteQuePuedeEstimular? estimulanteParte, double mod = 1.0, double adding = 0.0)
		{
			double num = estimulo?.prioridad ?? 1.0;
			double num2 = ((!estimulanteParte.HasValue) ? 1.0 : estimulanteParte.Value.Prioridad());
			return adding + num * estadoPrioridadSinPost * num2 * mod;
		}
	}
}
