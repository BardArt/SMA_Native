using System;
using System.Collections.Generic;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores;
using Assets._ReusableScripts.CuchiCuchi.AI.Personalidades.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Characters.Memorias;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Globales;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.AI.Reactores.Emociones
{
	public class ReactorCambioDeConsentPorFotosConPartesExpuestas : ReactorACalculoDeEstimulo<ICalculoDeEstimuloVisual>
	{
		public const int maxCount = 12;

		private ConsentNecesario m_ConsentNecesario;

		private ConsentToHero m_ConsentToHero;

		private Personalidad m_Personalidad;

		private ConsentPorInteraciones m_ConsentPorInteraciones;

		private PiezasDeRopaLoader m_PiezasDeRopaLoader;

		[SerializeField]
		private SerializableEnumHashSetListSlow<RopaCubre> m_expuestasEnSession = new SerializableEnumHashSetListSlow<RopaCubre>();

		[SerializeField]
		private SerializableEnumHashSetListSlow<RopaCubre> m_cubiertasEnSession = new SerializableEnumHashSetListSlow<RopaCubre>();

		[SerializeField]
		private SerializableEnumHashSetListSlow<RopaCubre> m_lastExpuestas = new SerializableEnumHashSetListSlow<RopaCubre>();

		[SerializeField]
		private SerializableEnumHashSetListSlow<RopaCubre> m_lastCubiertas = new SerializableEnumHashSetListSlow<RopaCubre>();

		private HashSet<int> m_expuestasConBonus = new HashSet<int>();

		private HashSet<int> m_cubiertasConBonus = new HashSet<int>();

		private Character m_Char;

		private MemoriaDeCharacterGeneralTemporal m_tempMEM;

		public int currentCount => Mathf.Max(m_cubiertasConBonus.Count, m_expuestasConBonus.Count);

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ConsentToHero = this.GetComponentEnRoot<ConsentToHero>();
			if (m_ConsentToHero == null)
			{
				throw new ArgumentNullException("m_ConsentToHero", "m_ConsentToHero null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_ConsentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			m_ConsentPorInteraciones = this.GetComponentEnRoot<ConsentPorInteraciones>();
			if (m_ConsentPorInteraciones == null)
			{
				throw new ArgumentNullException("m_ConsentPorInteraciones", "m_ConsentPorInteraciones null reference.");
			}
			m_PiezasDeRopaLoader = this.GetComponentEnRoot<PiezasDeRopaLoader>();
			if (m_PiezasDeRopaLoader == null)
			{
				throw new ArgumentNullException("m_PiezasDeRopaLoader", "m_PiezasDeRopaLoader null reference.");
			}
			m_Char = this.GetComponentEnRoot<Character>();
			if (m_Char == null)
			{
				throw new ArgumentNullException("m_Char", "m_Char null reference.");
			}
			m_tempMEM = this.GetComponentEnRoot<MemoriaDeCharacterGeneralTemporal>();
			if (m_tempMEM == null)
			{
				throw new ArgumentNullException("m_tempMEM", "m_tempMEM null reference.");
			}
			Subscribe();
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (base.isStared)
			{
				Subscribe();
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Unsubscribe();
		}

		private void Subscribe()
		{
			m_PiezasDeRopaLoader.changed += M_PiezasDeRopaLoader_changed;
		}

		private void Unsubscribe()
		{
			if (m_PiezasDeRopaLoader != null)
			{
				m_PiezasDeRopaLoader.changed -= M_PiezasDeRopaLoader_changed;
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloVisual calculo)
		{
			if (calculo.tipo != TipoDeCalculoDeEstimulo.frame)
			{
				return false;
			}
			if (calculo.estimulo.tipoDeEstimuloVisual != TipoDeEstimuloVisual.fotografiada)
			{
				return false;
			}
			if (calculo.emocion.reaccion != ReaccionHumana.placer)
			{
				return false;
			}
			if (!YaAceptoFotografias() || !m_tempMEM.InitialOutfitWasLoaded())
			{
				return false;
			}
			return true;
		}

		private void M_PiezasDeRopaLoader_changed(RopaCubre last, RopaCubre nuevas, PiezasDeRopaLoader sender)
		{
			if (YaAceptoFotografias() && m_tempMEM.InitialOutfitWasLoaded())
			{
				PiezasDeRopaLoader.Comparar(last, nuevas, m_cubiertasEnSession, m_expuestasEnSession);
			}
		}

		private bool YaAceptoFotografias()
		{
			return MemoriaDeSMAModelosFemeninas.AceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, m_Char.ID_UnicoString);
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloVisual calculo)
		{
			if (m_ConsentPorInteraciones.alMaximo || m_ConsentToHero.valueAtMax)
			{
				return false;
			}
			MapaDePersonalidad personalidad = m_Personalidad.currentPersonalidad.personalidad;
			if (personalidad == null)
			{
				return false;
			}
			if (m_expuestasConBonus.Count >= 12 || m_cubiertasConBonus.Count >= 12)
			{
				return false;
			}
			if (m_expuestasEnSession.Count == 0 && m_cubiertasEnSession.Count == 0)
			{
				return false;
			}
			float valor = personalidad.CurrentMaxConsentPorInteraciones() / 2f / 12f;
			m_lastExpuestas.Clear();
			for (int i = 0; i < m_expuestasEnSession.Count; i++)
			{
				if (!m_cubiertasEnSession.Contains(m_expuestasEnSession[i]))
				{
					m_lastExpuestas.Add(m_expuestasEnSession[i]);
				}
			}
			m_lastCubiertas.Clear();
			for (int j = 0; j < m_cubiertasEnSession.Count; j++)
			{
				if (!m_expuestasEnSession.Contains(m_cubiertasEnSession[j]))
				{
					m_lastCubiertas.Add(m_cubiertasEnSession[j]);
				}
			}
			m_expuestasEnSession.Clear();
			m_cubiertasEnSession.Clear();
			bool result = false;
			for (int k = 0; k < m_lastExpuestas.Count; k++)
			{
				RopaCubre item = m_lastExpuestas[k];
				if (m_expuestasConBonus.Add((int)item))
				{
					m_ConsentPorInteraciones.Cambiar(valor, calculo);
					result = true;
				}
			}
			for (int l = 0; l < m_lastCubiertas.Count; l++)
			{
				RopaCubre item2 = m_lastCubiertas[l];
				if (m_cubiertasConBonus.Add((int)item2))
				{
					m_ConsentPorInteraciones.Cambiar(valor, calculo);
					result = true;
				}
			}
			return result;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloVisual calculo)
		{
			return 1f;
		}
	}
}
