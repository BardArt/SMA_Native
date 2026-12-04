using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Mapas;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Auras;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias
{
	public static class AgenciasHelper
	{
		[SerializeField]
		public class Respuesta : IRespuesta, IClearable
		{
			[SerializeField]
			private List<Agencia.Requerimiento> m_requerimientosActivados = new List<Agencia.Requerimiento>();

			[SerializeField]
			private List<Agencia.AntiRequerimiento> m_antiRequerimientosActivados = new List<Agencia.AntiRequerimiento>();

			[SerializeField]
			private List<BonusRespuesta> m_bonusesActivados = new List<BonusRespuesta>();

			[SerializeField]
			private List<BonusRespuesta> m_antiBonusesActivados = new List<BonusRespuesta>();

			[SerializeField]
			private Character m_modelo;

			[SerializeField]
			private Agencia m_agencia;

			[SerializeField]
			private bool m_esAceptada;

			public IReadOnlyList<Agencia.Requerimiento> requerimientosActivados => m_requerimientosActivados;

			public IReadOnlyList<Agencia.AntiRequerimiento> antiRequerimientosActivados => m_antiRequerimientosActivados;

			public IReadOnlyList<BonusRespuesta> bonusesActivados => m_bonusesActivados;

			public IReadOnlyList<BonusRespuesta> antiBonusesActivados => m_antiBonusesActivados;

			public Character modelo => m_modelo;

			public Agencia agencia => m_agencia;

			public bool esAceptada => m_esAceptada;

			public bool esValida
			{
				get
				{
					if (m_modelo != null)
					{
						return m_agencia != null;
					}
					return false;
				}
			}

			List<Agencia.Requerimiento> IRespuesta.requerimientosActivados => m_requerimientosActivados;

			List<Agencia.AntiRequerimiento> IRespuesta.antiRequerimientosActivados => m_antiRequerimientosActivados;

			List<BonusRespuesta> IRespuesta.bonusesActivados => m_bonusesActivados;

			List<BonusRespuesta> IRespuesta.antiBonusesActivados => m_antiBonusesActivados;

			public void Clear()
			{
				m_modelo = null;
				m_agencia = null;
				m_requerimientosActivados.Clear();
				m_antiRequerimientosActivados.Clear();
				m_bonusesActivados.Clear();
				m_antiBonusesActivados.Clear();
			}

			void IRespuesta.Poblar(Character modelo, Agencia agencia, bool esAceptada)
			{
				if (agencia == null)
				{
					throw new ArgumentNullException("agencia", "agencia null reference.");
				}
				if (modelo == null)
				{
					throw new ArgumentNullException("modelo", "modelo null reference.");
				}
				m_modelo = modelo;
				m_agencia = agencia;
				m_esAceptada = esAceptada;
			}
		}

		private interface IRespuesta : IClearable
		{
			List<Agencia.Requerimiento> requerimientosActivados { get; }

			List<Agencia.AntiRequerimiento> antiRequerimientosActivados { get; }

			List<BonusRespuesta> bonusesActivados { get; }

			List<BonusRespuesta> antiBonusesActivados { get; }

			void Poblar(Character modelo, Agencia agencia, bool esAceptada);
		}

		[Serializable]
		public struct BonusRespuesta : IParRespuesta<Agencia.Bonus>
		{
			public Agencia.Bonus bonus;

			public bool estaDesblokeado;

			Agencia.Bonus IParRespuesta<Agencia.Bonus>.requerimiento
			{
				get
				{
					return bonus;
				}
				set
				{
					bonus = value;
				}
			}

			bool IParRespuesta<Agencia.Bonus>.estaDesblokeado
			{
				get
				{
					return estaDesblokeado;
				}
				set
				{
					estaDesblokeado = value;
				}
			}
		}

		private interface IParRespuesta<T> where T : Agencia.RequerimientoBase
		{
			T requerimiento { get; set; }

			bool estaDesblokeado { get; set; }
		}

		public const float earnings = 10000f;

		private static List<ParteDelCuerpoHumano> m_Temp = new List<ParteDelCuerpoHumano>();

		private static List<(TraitHumano, float)> m_traitsConW_Temp = new List<(TraitHumano, float)>();

		public static void ModeloEsAceptadaPorAgencia(Character modelo, Agencia agencia, IJsonMemoryNode memoriaDeAgencia, ref Respuesta respuesta)
		{
			if (agencia == null)
			{
				throw new ArgumentNullException("agencia", "agencia null reference.");
			}
			if (modelo == null)
			{
				throw new ArgumentNullException("modelo", "modelo null reference.");
			}
			InterpretadorDeFemales componentInChildren = modelo.GetComponentInChildren<InterpretadorDeFemales>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("interpretacion", "interpretacion null reference.");
			}
			if (respuesta == null)
			{
				respuesta = new Respuesta();
			}
			IRespuesta respuesta2 = respuesta;
			respuesta2.Clear();
			componentInChildren.Interpretar();
			object interpretacion = componentInChildren.interpretacion;
			RequerimientosSonCumplido(agencia.requerimientos, interpretacion, respuesta2.requerimientosActivados);
			RequerimientosSonCumplido(agencia.antiRequerimientos, interpretacion, respuesta2.antiRequerimientosActivados);
			RequerimientosSonCumplido(agencia.bonuses, interpretacion, respuesta2.bonusesActivados, memoriaDeAgencia);
			RequerimientosSonCumplido(agencia.antiBonuses, interpretacion, respuesta2.antiBonusesActivados, memoriaDeAgencia);
			bool esAceptada = agencia.requerimientos.ScrambledAndCountEquals(respuesta2.requerimientosActivados, (Agencia.Requerimiento req) => req.rutaV2) && respuesta2.antiRequerimientosActivados.Count == 0;
			respuesta2.Poblar(modelo, agencia, esAceptada);
		}

		private static void RequerimientosSonCumplido<T>(IReadOnlyList<T> requerimientos, object interpretacion, IList<T> resultado) where T : Agencia.RequerimientoBase
		{
			for (int i = 0; i < requerimientos.Count; i++)
			{
				T val = requerimientos[i];
				if (RequerimientoCumplido(val, interpretacion))
				{
					resultado.Add(val);
				}
			}
		}

		private static void RequerimientosSonCumplido<T, T_par>(IReadOnlyList<T> requerimientos, object interpretacion, IList<T_par> resultado, IJsonMemoryNode memoriaDeAgencia) where T : Agencia.RequerimientoBase where T_par : IParRespuesta<T>, new()
		{
			for (int i = 0; i < requerimientos.Count; i++)
			{
				T val = requerimientos[i];
				if (RequerimientoCumplido(val, interpretacion))
				{
					bool estaDesblokeado = memoriaDeAgencia?.FindChildNotNull<IJsonMemoryNode>(val.rutaV2).FindDataBool("EsUnlocked", defaultValue: false) ?? false;
					resultado.Add(new T_par
					{
						requerimiento = val,
						estaDesblokeado = estaDesblokeado
					});
				}
			}
		}

		private static bool RequerimientoCumplido(Agencia.RequerimientoBase req, object interpretacion)
		{
			if (req == null || string.IsNullOrWhiteSpace(req.rutaV2))
			{
				return false;
			}
			int num = Convert.ToInt32(interpretacion.GetValueNestedOptimizado(BindingFlags.Instance | BindingFlags.Public, req.rutaSeparada));
			int valorPrimario = req.valorPrimario;
			int valorSegundario = req.valorSegundario;
			int valorTerciario = req.valorTerciario;
			if (valorPrimario != num && (!req.usarValorSegundario || valorSegundario != num))
			{
				if (req.usarValorTerciario)
				{
					return valorTerciario == num;
				}
				return false;
			}
			return true;
		}

		public static void ModeloQuiereIrAgencia(Character modelo, Agencia agencia, out Agencia.AI.Par parTarget, out ParteDelCuerpoHumano estimuladaTarget, out float ConsentActual, out float ConsentOffsetParaParTargetModificado, out float ConsentNecesarioParaParTargetModificado, out float ConsentOffsetParaParTargetNoModificado, out float ConsentNecesarioParaParTargetNoModificado, out bool EsConsentidoIrAAgenciaModificado, out bool EsConsentidoIrAAgenciaNoModificado)
		{
			Personalidad componentInChildren = modelo.GetComponentInChildren<Personalidad>();
			ConsentNecesario componentInChildren2 = modelo.GetComponentInChildren<ConsentNecesario>();
			ConcentToHeroMinimoDeFemale componentInChildren3 = modelo.GetComponentInChildren<ConcentToHeroMinimoDeFemale>();
			float num = Mathf.Lerp(1f, 0.75f, componentInChildren.sumicion);
			float num2 = Mathf.Lerp(1f, 0.75f, componentInChildren.optimismo);
			float num3 = Mathf.Lerp(1f, 0.75f, componentInChildren.GetTraitScore(TraitHumano.gustoPorDinero).GetWeigthDeScore());
			if (agencia.aI.equivalentes.Count == 0)
			{
				throw new InvalidOperationException("Agencia: " + agencia.ID + " no AI");
			}
			estimuladaTarget = ParteDelCuerpoHumano.pecho;
			parTarget = null;
			ConsentOffsetParaParTargetNoModificado = float.MaxValue;
			ConsentNecesarioParaParTargetNoModificado = 0f;
			ConsentActual = componentInChildren2.consentActual;
			for (int i = 0; i < agencia.aI.equivalentes.Count; i++)
			{
				Agencia.AI.Par par = agencia.aI.equivalentes[i];
				try
				{
					List<ParteDelCuerpoHumano> list;
					if (par.estimuladas.Count > 0)
					{
						list = par.estimuladas;
					}
					else
					{
						list = m_Temp;
						list.Add(ParteConMenosConsentNesesaria(componentInChildren2, par.tipoDeEstimulo, DireccionDeEstimulo.recibida, par.estimulante, par.tag));
					}
					for (int j = 0; j < list.Count; j++)
					{
						ParteDelCuerpoHumano parteDelCuerpoHumano = list[j];
						componentInChildren2.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, par.tipoDeEstimulo, DireccionDeEstimulo.recibida, parteDelCuerpoHumano, par.estimulante, out var offsetMod, out var necesario, 1f, null, null, par.tag);
						if (offsetMod <= ConsentOffsetParaParTargetNoModificado)
						{
							estimuladaTarget = parteDelCuerpoHumano;
							parTarget = par;
							ConsentOffsetParaParTargetNoModificado = offsetMod;
							ConsentNecesarioParaParTargetNoModificado = necesario;
						}
					}
				}
				finally
				{
					m_Temp.Clear();
				}
			}
			if (parTarget == null)
			{
				throw new InvalidOperationException("Agencia: " + agencia.ID + " no AI parTarget");
			}
			EsConsentidoIrAAgenciaNoModificado = ConsentOffsetParaParTargetNoModificado >= 1f;
			float num4 = ObtenerModAConsentPorTipoDePersonaje(parTarget.tipoDePersonaje, componentInChildren, componentInChildren3);
			float consentRequeridoMod = num * num2 * num4 * num3;
			EsConsentidoIrAAgenciaModificado = componentInChildren2.EsConsentidoConJerarquia(ConsentNecesario.Contextos.buff, parTarget.tipoDeEstimulo, DireccionDeEstimulo.recibida, estimuladaTarget, parTarget.estimulante, out ConsentOffsetParaParTargetModificado, out ConsentNecesarioParaParTargetModificado, consentRequeridoMod, null, null, parTarget.tag);
		}

		public static ParteDelCuerpoHumano ParteConMenosConsentNesesaria(Character modelo, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, string tag = null)
		{
			return ParteConMenosConsentNesesaria(modelo.GetComponentInChildren<ConsentNecesario>(), tipo, direccion, estimulante, tag);
		}

		public static ParteDelCuerpoHumano ParteConMenosConsentNesesaria(ConsentNecesario consentNecesario, TipoDeEstimulo tipo, DireccionDeEstimulo direccion, ParteQuePuedeEstimular estimulante, string tag = null)
		{
			ParteDelCuerpoHumano result = ParteDelCuerpoHumano.pecho;
			float num = float.MaxValue;
			foreach (ParteDelCuerpoHumano item in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
			{
				if (item.EsFemenina())
				{
					float num2 = consentNecesario.ParaConJerarquia(ConsentNecesario.Contextos.buff, tipo, direccion, item, estimulante, null, null, tag);
					if (num2 < num)
					{
						num = num2;
						result = item;
					}
				}
			}
			return result;
		}

		private static float ObtenerModAConsentPorTipoDePersonaje(TipoDePersonaje tipoDePersonaje, Personalidad personalidad, ConcentToHeroMinimoDeFemale consentAura)
		{
			float num;
			if (tipoDePersonaje == TipoDePersonaje.mainCharacter)
			{
				num = consentAura.porGustoWeigth;
			}
			else
			{
				try
				{
					ObtenerTraitDeTipoDePersonaje(tipoDePersonaje, m_traitsConW_Temp);
					num = 0f;
					for (int i = 0; i < m_traitsConW_Temp.Count; i++)
					{
						(TraitHumano, float) tuple = m_traitsConW_Temp[i];
						float weigthDeScore = personalidad.GetTraitScore(tuple.Item1).GetWeigthDeScore();
						num += weigthDeScore * tuple.Item2;
					}
				}
				finally
				{
					m_traitsConW_Temp.Clear();
				}
			}
			return Mathf.Lerp(1f, 0.01f, num);
		}

		private static void ObtenerTraitDeTipoDePersonaje(TipoDePersonaje tipoDePersonaje, IList<(TraitHumano, float)> resultado)
		{
			switch (tipoDePersonaje)
			{
			case TipoDePersonaje.mainCharacter:
				throw new InvalidOperationException();
			case TipoDePersonaje.maleSegundaryHandsomeModel:
				resultado.Add((TraitHumano.gustoPorMusculosos, 0.5f));
				resultado.Add((TraitHumano.gustoPorJovenes, 0.5f));
				break;
			case TipoDePersonaje.maleSegundaryPornStart:
				resultado.Add((TraitHumano.gustoPorMusculosos, 0.5f));
				resultado.Add((TraitHumano.gustoPorPervertidos, 0.5f));
				break;
			case TipoDePersonaje.maleSegundaryCreepy:
				resultado.Add((TraitHumano.gustoPorAutistas, 0.3f));
				resultado.Add((TraitHumano.gustoPorPervertidos, 0.5f));
				resultado.Add((TraitHumano.gustoPorTimidos, 0.2f));
				break;
			case TipoDePersonaje.maleSegundaryStranger:
				resultado.Add((TraitHumano.gustoPorNormales, 0.3f));
				resultado.Add((TraitHumano.gustoPorPervertidos, 0.25f));
				resultado.Add((TraitHumano.gustoPorTimidos, 0.25f));
				resultado.Add((TraitHumano.gustoPorPatanes, 0.2f));
				break;
			case TipoDePersonaje.maleSegundaryOld:
				resultado.Add((TraitHumano.gustoPorViejos, 0.75f));
				resultado.Add((TraitHumano.gustoPorPervertidos, 0.25f));
				break;
			case TipoDePersonaje.femaleSegundary:
				resultado.Add((TraitHumano.gustoPorMujeres, 1f));
				break;
			case TipoDePersonaje.maleSegundaryNormal:
				resultado.Add((TraitHumano.gustoPorNormales, 1f));
				break;
			case TipoDePersonaje.maleSegundaryBadGuy:
				resultado.Add((TraitHumano.gustoPorPatanes, 0.7f));
				resultado.Add((TraitHumano.gustoPorMusculosos, 0.15f));
				resultado.Add((TraitHumano.gustoPorPervertidos, 0.15f));
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDePersonaje.ToString());
			}
		}
	}
}
