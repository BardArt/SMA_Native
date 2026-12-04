using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2
{
	public class UmbralBasico
	{
		public enum TipoDeCambio
		{
			unico,
			porSegundo
		}

		[Serializable]
		public struct Estado : IConvinableValue<Estado>, IEsConvinableValue<Estado>
		{
			public RangoEstado rango;

			[SerializeField]
			private float m_estimulacionGeneradaEnFrame;

			[SerializeField]
			private float m_estimulacionGeneradaTotal;

			[SerializeField]
			private float m_postModificador;

			public SpotScore spotScore;

			public RangoEstado spotRango;

			public float offsetMod;

			public bool actualizado => updateId.IsCurrent();

			public ForcedUpdateId updateId { get; private set; }

			public float estimulacionGeneradaEnFrame => m_estimulacionGeneradaEnFrame;

			public float estimulacionGeneradaTotal => m_estimulacionGeneradaTotal;

			public float postModificador => m_postModificador;

			public float severidadSinPost => GetSeveridad(m_estimulacionGeneradaEnFrame, spotScore);

			public float severidadConPost => GetSeveridad(m_estimulacionGeneradaEnFrame * m_postModificador, spotScore);

			public Estado(ForcedUpdateId id)
			{
				rango = RangoEstado.sinEstimulo;
				m_estimulacionGeneradaEnFrame = 0f;
				m_estimulacionGeneradaTotal = 0f;
				m_postModificador = 1f;
				updateId = id;
				offsetMod = 1f;
				spotScore = SpotScore.fuera;
				spotRango = RangoEstado.sinEstimulo;
			}

			public void SobreEscribirEstimulacionGeneradaEnFrame(float enFrame, float total, float postMod)
			{
				m_postModificador = postMod;
				m_estimulacionGeneradaTotal = total;
				m_estimulacionGeneradaEnFrame = enFrame;
			}

			public void SetEstimulacionGeneradaEnFrame(float nuevoValor)
			{
				m_estimulacionGeneradaEnFrame = nuevoValor;
			}

			public void SetEstimulacionGeneradaTotal(float nuevoValor)
			{
				m_estimulacionGeneradaTotal = nuevoValor;
			}

			public void SetPostModificador(float nuevoValor)
			{
				m_postModificador = Mathf.Clamp01(nuevoValor);
			}

			public void ModificarGenerado(float mod)
			{
				m_estimulacionGeneradaEnFrame *= mod;
				m_estimulacionGeneradaTotal *= mod;
			}

			public double GetPrioridadSinPost()
			{
				return GetPrioridad(m_estimulacionGeneradaEnFrame, spotScore, rango);
			}

			public double GetPrioridadConPost()
			{
				return GetPrioridad(m_estimulacionGeneradaEnFrame * m_postModificador, spotScore, rango);
			}

			private static float GetSeveridad(float generada, SpotScore spotScore)
			{
				float num = Mathf.Clamp(Time.deltaTime, 1f / 120f, 0.05f);
				generada = Mathf.Clamp(generada, 1E-05f, 100f);
				float num2 = Mathf.Clamp(generada / num, 0f, 11999.999f);
				float x = ((num2 >= 2f) ? (2f / 3f + Mathf.Lerp(0f, 1f / 3f, Mathf.InverseLerp(2f, 5f, num2).OutPow(2f))) : ((!((double)num2 >= 0.25)) ? Mathf.Lerp(0f, 1f / 3f, Mathf.InverseLerp(0f, 0.25f, num2).OutPow(2f)) : (1f / 3f + Mathf.Lerp(0f, 1f / 3f, Mathf.InverseLerp(0.25f, 2f, num2).OutPow(2f)))));
				float p = 1f;
				switch (spotScore)
				{
				case SpotScore.cercano:
					p = 1.1f;
					break;
				case SpotScore.casiEnSpot:
					p = 1.2f;
					break;
				case SpotScore.enSpot:
					p = 1.3f;
					break;
				default:
					throw new ArgumentOutOfRangeException(spotScore.ToString());
				case SpotScore.fuera:
					break;
				}
				x = x.OutPow(p);
				return Mathf.Clamp01(x);
			}

			private static double GetPrioridad(float generada, SpotScore spotScore, RangoEstado rango)
			{
				double num = ((generada <= 0f) ? 1E-08f : Mathf.Lerp(1f, 2f, (generada / 100f).InPow(3f)));
				switch (rango)
				{
				case RangoEstado.enRango:
					num *= 2.0;
					break;
				case RangoEstado.porDebajo:
				case RangoEstado.porEncima:
					num *= 1.5;
					break;
				default:
					throw new ArgumentOutOfRangeException(rango.ToString());
				case RangoEstado.sinEstimulo:
					break;
				}
				switch (spotScore)
				{
				case SpotScore.cercano:
					num *= 1.0499999523162842;
					break;
				case SpotScore.casiEnSpot:
					num *= 1.100000023841858;
					break;
				case SpotScore.enSpot:
					num *= 1.149999976158142;
					break;
				default:
					throw new ArgumentOutOfRangeException(spotScore.ToString());
				case SpotScore.fuera:
					break;
				}
				return num;
			}

			public string PrintStr()
			{
				return string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Empty + "\n actualizado: " + actualizado, " EstimulacionGenerada: ", m_estimulacionGeneradaEnFrame.ToString("0.0000")), " EstimulacionGeneradaTotal: ", m_estimulacionGeneradaTotal.ToString("0.0000")), " E.G/seg: ", (estimulacionGeneradaEnFrame / Time.deltaTime).ToString("0.0000")), " rango: ", rango.ToString()), " SpotScore: ", spotScore.ToString()), " offsetMod: ", offsetMod.ToString("0.0000"));
			}

			public bool Convinable(ref Estado other)
			{
				return true;
			}

			public void Convinar(ref Estado other)
			{
				updateId = ForcedUpdateId.Create(Mathf.Max(updateId.id, other.updateId.id));
				if (other.estimulacionGeneradaEnFrame > 0f)
				{
					return;
				}
				if (m_estimulacionGeneradaEnFrame > 0f)
				{
					rango = RangoEstado.enRango;
					offsetMod = 1f;
				}
				else
				{
					rango = RangoEstado.sinEstimulo;
					offsetMod = 0f;
				}
				SetEstimulacionGeneradaTotal(m_estimulacionGeneradaTotal + other.estimulacionGeneradaEnFrame);
				SetEstimulacionGeneradaEnFrame((m_estimulacionGeneradaEnFrame + other.estimulacionGeneradaEnFrame) / 2f);
				if (spotScore != SpotScore.enSpot)
				{
					switch (other.spotScore)
					{
					case SpotScore.casiEnSpot:
					case SpotScore.cercano:
						spotScore = (SpotScore)Mathf.Min((int)spotScore, (int)other.spotScore);
						break;
					case SpotScore.enSpot:
						spotScore = SpotScore.enSpot;
						break;
					default:
						throw new ArgumentOutOfRangeException(other.spotScore.ToString());
					case SpotScore.fuera:
						break;
					}
				}
				if (spotRango != RangoEstado.enRango)
				{
					switch (other.spotRango)
					{
					case RangoEstado.enRango:
					case RangoEstado.porDebajo:
					case RangoEstado.porEncima:
						spotRango = other.spotRango;
						break;
					default:
						throw new ArgumentOutOfRangeException(other.spotRango.ToString());
					case RangoEstado.sinEstimulo:
						break;
					}
				}
			}
		}

		[Serializable]
		public class Config
		{
			public SpotBonuses spotBonuses = SpotBonuses.@default;

			public bool zeroIsAValidCambio = true;

			public float minIntervalValue;

			public RangeValue intervalo;

			public float modPorIntervaloPorEncimaDeRango;

			public float modPorIntervaloPorDebajoDeRango;

			public RangeValueCaculeModConfig rangeValueCaculeModConfig = RangeValueCaculeModConfig.getDefault;
		}

		public enum RangoEstado
		{
			sinEstimulo,
			enRango,
			porDebajo,
			porEncima
		}

		public RangeValue intervalo;

		public ValorModificable estimulacionQueGenera;

		public Config config = new Config();

		public static Estado Calcular(float cambio, RangeValueV2 intervalo, float estimulacionQueGenera, SpotBonuses spotBonuses, float promedioMod = 0.5f, float modPorEncima = 0f, float modPorDebajo = 0f)
		{
			return Calcular(cambio, 0f, TipoDeCambio.unico, intervalo, estimulacionQueGenera, spotBonuses, promedioMod, modPorEncima, modPorDebajo);
		}

		public static Estado Calcular(float cambio, TipoDeCambio tipoDeCambio, RangeValueV2 intervalo, float estimulacionQueGenera, SpotBonuses spotBonuses, float? deltaTime = null, float promedioMod = 0.5f, float modPorEncima = 0f, float modPorDebajo = 0f)
		{
			float deltaTime2 = deltaTime ?? Time.deltaTime;
			return Calcular(cambio, deltaTime2, tipoDeCambio, intervalo, estimulacionQueGenera, spotBonuses, promedioMod, modPorEncima, modPorDebajo);
		}

		public static Estado Calcular(float cambio, float deltaTime, TipoDeCambio tipoDeCambio, RangeValueV2 intervalo, float estimulacionQueGenera, SpotBonuses spotBonuses, float promedioMod = 0.5f, float modPorEncima = 0f, float modPorDebajo = 0f)
		{
			try
			{
				Estado result = new Estado(ForcedUpdateId.current);
				if (cambio < 0f)
				{
					cambio = 0f;
				}
				float num = 0f;
				float num2 = 0f;
				result.spotRango = RangoEstado.sinEstimulo;
				result.rango = RangoEstado.sinEstimulo;
				if (intervalo.InRange(cambio))
				{
					num2 = 1f;
					result.rango = RangoEstado.enRango;
					num = intervalo.InverseLerpAlMedio(cambio, promedioMod, 1f, 1f);
					result.spotScore = CalculeSpot(num, 1f);
					if (intervalo.EnMedio(cambio, promedioMod))
					{
						result.spotRango = RangoEstado.enRango;
					}
					else if (intervalo.PorEncimaDelMedio(cambio, promedioMod))
					{
						result.spotRango = RangoEstado.porEncima;
					}
					else if (intervalo.PorDebajoDelMedio(cambio, promedioMod))
					{
						result.spotRango = RangoEstado.porDebajo;
					}
					else
					{
						result.spotRango = RangoEstado.enRango;
					}
				}
				else if (intervalo.PorEncima(cambio))
				{
					result.rango = RangoEstado.porEncima;
					num = modPorEncima;
					float max = intervalo.max;
					num2 = ((max != 0f) ? (cambio / max) : 0f);
				}
				else
				{
					if (!intervalo.PorDebajo(cambio))
					{
						throw new ArgumentOutOfRangeException();
					}
					result.rango = RangoEstado.porDebajo;
					num = modPorDebajo;
					float min = intervalo.min;
					num2 = ((min != 0f) ? (cambio / min) : 0f);
				}
				float num3 = 0f;
				result.offsetMod = num2;
				if (num > 0f)
				{
					float bonus = spotBonuses.GetBonus(result.spotScore);
					num3 = num * estimulacionQueGenera;
					num3 *= bonus;
					if (tipoDeCambio == TipoDeCambio.porSegundo)
					{
						if (deltaTime <= 0f)
						{
							Debug.LogError("Delta time es zero");
						}
						num3 *= deltaTime;
					}
				}
				result.SetEstimulacionGeneradaEnFrame(num3);
				result.SetEstimulacionGeneradaTotal(num3);
				return result;
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Error calculando UmbralBasico");
				throw ex;
			}
		}

		protected virtual bool PuedeGenerarEstimulo(float cambio)
		{
			return true;
		}

		protected virtual bool ValidarCambio(float cambio)
		{
			if (cambio < 0f)
			{
				return false;
			}
			if (ExtendedMonoBehaviour.AlmostEqual(cambio, 0f, 1E-05f) && !config.zeroIsAValidCambio)
			{
				return false;
			}
			return true;
		}

		private static SpotScore CalculeSpot(float modResult, float maxMod)
		{
			if (maxMod == 0f)
			{
				return SpotScore.fuera;
			}
			if (maxMod == modResult)
			{
				return SpotScore.enSpot;
			}
			float num = (1f - modResult / maxMod) * 100f;
			float num2 = 5f;
			if (num <= num2)
			{
				return SpotScore.enSpot;
			}
			float num3 = 10f;
			if (num <= num3)
			{
				return SpotScore.casiEnSpot;
			}
			float num4 = 15f;
			if (num <= num4)
			{
				return SpotScore.cercano;
			}
			return SpotScore.fuera;
		}
	}
}
