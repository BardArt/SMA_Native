using System;
using System.Collections.Generic;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.AutoSex;
using Assets.TValle.BeachGirl.Sexual;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Scenas;
using Assets._ReusableScripts.Respiracion;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai
{
	public class AutoSexRangosDeToleranciaCalculador : CustomMonobehaviour, IAutoSexRangesGetter
	{
		private DolorPorPenetracion m_DolorPorPenetracion;

		private PlacerPorPenetraciones m_PlacerPorPenetraciones;

		private DolorPorToques m_DolorPorToques;

		private DolorPorGolpes m_DolorPorGolpes;

		private PlacerPorToques m_PlacerPorToques;

		private RespiracionEngine m_RespiracionEngine;

		private ConsentNecesario m_ConsentNecesario;

		private IBocaHole m_IBocaHole;

		private IVagHole m_IVagHole;

		private IAnusHole m_IAnusHole;

		private static List<ParteDelCuerpoHumano> m_PArtesTactilesTEMP = new List<ParteDelCuerpoHumano>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DolorPorPenetracion = this.GetComponentEnRoot<DolorPorPenetracion>();
			m_PlacerPorPenetraciones = this.GetComponentEnRoot<PlacerPorPenetraciones>();
			m_DolorPorToques = this.GetComponentEnRoot<DolorPorToques>();
			m_DolorPorGolpes = this.GetComponentEnRoot<DolorPorGolpes>();
			m_PlacerPorToques = this.GetComponentEnRoot<PlacerPorToques>();
			if (m_DolorPorPenetracion == null)
			{
				throw new ArgumentNullException("m_DolorPorPenetracion", "m_DolorPorPenetracion null reference.");
			}
			if (m_PlacerPorPenetraciones == null)
			{
				throw new ArgumentNullException("m_PlacerPorPenetraciones", "m_PlacerPorPenetraciones null reference.");
			}
			if (m_DolorPorToques == null)
			{
				throw new ArgumentNullException("m_DolorPorToques", "m_DolorPorToques null reference.");
			}
			if (m_DolorPorGolpes == null)
			{
				throw new ArgumentNullException("m_DolorPorGolpes", "m_Dom_DolorPorGolpeslorPorToques null reference.");
			}
			if (m_PlacerPorToques == null)
			{
				throw new ArgumentNullException("m_PlacerPorToques", "m_PlacerPorToques null reference.");
			}
			m_RespiracionEngine = this.GetComponentEnRoot<RespiracionEngine>();
			if (m_RespiracionEngine == null)
			{
				throw new ArgumentNullException("m_RespiracionEngine", "m_RespiracionEngine null reference.");
			}
			m_ConsentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
			m_IVagHole = this.GetComponentEnRoot<IVagHole>();
			if (m_IVagHole == null)
			{
				throw new ArgumentNullException("m_IVagHole", "m_IVagHole null reference.");
			}
			m_IAnusHole = this.GetComponentEnRoot<IAnusHole>();
			if (m_IAnusHole == null)
			{
				throw new ArgumentNullException("m_IAnusHole", "m_IAnusHole null reference.");
			}
		}

		public bool EsMuyApretado(float anchoDePenetratorGlobal, FemalePenetracionTipo estimulado, ParteQuePuedeEstimular estimulante, out float offsetMod)
		{
			IHole hole = estimulado switch
			{
				FemalePenetracionTipo.anus => m_IAnusHole, 
				FemalePenetracionTipo.vag => m_IVagHole, 
				FemalePenetracionTipo.facial => m_IBocaHole, 
				_ => throw new ArgumentOutOfRangeException(estimulado.ToString()), 
			};
			EmocionesFemeninasValues emocionesValoresMods = default(EmocionesFemeninasValues);
			InteraccionesEnScena.CoitalRecibidaParser(estimulado.ParseAParteDelCuerpoHumano(), estimulante, SensitiveFemaleHoleType.walls, out var interationReceivedType, out var sensitiveBodyPart, out var triggeringBodyPart);
			offsetMod = MathfExtension.InverseLerpUnclamped(0f, m_DolorPorPenetracion.ObtenerRangoDeAnchura_Completo(interationReceivedType, triggeringBodyPart, (SensitiveFemaleHoleWalls)sensitiveBodyPart, ref emocionesValoresMods).min, anchoDePenetratorGlobal / hole.worldScaleReal);
			return offsetMod >= 1f;
		}

		public bool EsMuyApretado(float anchoDePenetratorGlobal, ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante, out float offsetMod)
		{
			return EsMuyApretado(anchoDePenetratorGlobal, estimulado switch
			{
				ParteDelCuerpoHumano.bocaInterno => FemalePenetracionTipo.facial, 
				ParteDelCuerpoHumano.vag => FemalePenetracionTipo.vag, 
				ParteDelCuerpoHumano.ano => FemalePenetracionTipo.anus, 
				_ => throw new ArgumentOutOfRangeException(estimulado.ToString()), 
			}, estimulante, out offsetMod);
		}

		public RangeValueV2 GetRangeDeProfuncidadDeAutoSex(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante)
		{
			return estimulado switch
			{
				ParteDelCuerpoHumano.bocaInterno => ProfundidadToleranciaGetterFacial(estimulado, estimulante), 
				ParteDelCuerpoHumano.vag => ProfundidadToleranciaGetterVaginal(estimulado, estimulante), 
				ParteDelCuerpoHumano.ano => ProfundidadToleranciaGetterAnal(estimulado, estimulante), 
				_ => throw new ArgumentOutOfRangeException(estimulado.ToString()), 
			};
		}

		public RangeValueV2 GetRangeDeVelocidadDeAutoSex(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante)
		{
			return estimulado switch
			{
				ParteDelCuerpoHumano.bocaInterno => VelocidadToleranciaFacial(estimulado, estimulante), 
				ParteDelCuerpoHumano.vag => VelocidadToleranciaVag(estimulado, estimulante), 
				ParteDelCuerpoHumano.ano => VelocidadToleranciaAnal(estimulado, estimulante), 
				_ => throw new ArgumentOutOfRangeException(estimulado.ToString()), 
			};
		}

		public bool EsConsentido(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante, out float offsetModTactil, out float offsetModPenetracion)
		{
			return estimulado switch
			{
				ParteDelCuerpoHumano.bocaInterno => EsConsentidoFacial(estimulante, out offsetModTactil, out offsetModPenetracion), 
				ParteDelCuerpoHumano.vag => EsConsentidoVaginal(estimulante, out offsetModTactil, out offsetModPenetracion), 
				ParteDelCuerpoHumano.ano => EsConsentidoAnal(estimulante, out offsetModTactil, out offsetModPenetracion), 
				_ => throw new ArgumentOutOfRangeException(estimulado.ToString()), 
			};
		}

		private bool EsConsentidoFacial(ParteQuePuedeEstimular estimulante, out float offsetModTactil, out float offsetModPenetracion)
		{
			try
			{
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.labios);
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.bocaInterno);
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.lengua);
				EsConsentidoGetter(m_ConsentNecesario, estimulante, m_PArtesTactilesTEMP, ParteDelCuerpoHumano.bocaInterno, out offsetModTactil, out offsetModPenetracion);
				return offsetModTactil >= 1f && offsetModPenetracion >= 1f;
			}
			finally
			{
				m_PArtesTactilesTEMP.Clear();
			}
		}

		private bool EsConsentidoVaginal(ParteQuePuedeEstimular estimulante, out float offsetModTactil, out float offsetModPenetracion)
		{
			try
			{
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.labiosVaginales);
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.vag);
				EsConsentidoGetter(m_ConsentNecesario, estimulante, m_PArtesTactilesTEMP, ParteDelCuerpoHumano.vag, out offsetModTactil, out offsetModPenetracion);
				return offsetModTactil >= 1f && offsetModPenetracion >= 1f;
			}
			finally
			{
				m_PArtesTactilesTEMP.Clear();
			}
		}

		private bool EsConsentidoAnal(ParteQuePuedeEstimular estimulante, out float offsetModTactil, out float offsetModPenetracion)
		{
			try
			{
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.nalgas);
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.ano);
				EsConsentidoGetter(m_ConsentNecesario, estimulante, m_PArtesTactilesTEMP, ParteDelCuerpoHumano.ano, out offsetModTactil, out offsetModPenetracion);
				return offsetModTactil >= 1f && offsetModPenetracion >= 1f;
			}
			finally
			{
				m_PArtesTactilesTEMP.Clear();
			}
		}

		private RangeValueV2 VelocidadToleranciaFacial(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante)
		{
			try
			{
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.labios);
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.bocaInterno);
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.lengua);
				FemalePenetracionTipo tipoDePenetracio = FemalePenetracionTipo.facial;
				return VelocidadToleranciaGetter(m_IBocaHole.worldScaleReal, estimulante, m_PArtesTactilesTEMP, tipoDePenetracio, m_DolorPorToques, m_DolorPorGolpes, m_DolorPorPenetracion, m_PlacerPorToques, m_PlacerPorPenetraciones);
			}
			finally
			{
				m_PArtesTactilesTEMP.Clear();
			}
		}

		private RangeValueV2 VelocidadToleranciaVag(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante)
		{
			try
			{
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.labiosVaginales);
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.vag);
				return VelocidadToleranciaGetter(m_IVagHole.worldScaleReal, estimulante, m_PArtesTactilesTEMP, FemalePenetracionTipo.vag, m_DolorPorToques, m_DolorPorGolpes, m_DolorPorPenetracion, m_PlacerPorToques, m_PlacerPorPenetraciones);
			}
			finally
			{
				m_PArtesTactilesTEMP.Clear();
			}
		}

		private RangeValueV2 VelocidadToleranciaAnal(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante)
		{
			try
			{
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.nalgas);
				m_PArtesTactilesTEMP.Add(ParteDelCuerpoHumano.ano);
				return VelocidadToleranciaGetter(m_IAnusHole.worldScaleReal, estimulante, m_PArtesTactilesTEMP, FemalePenetracionTipo.anus, m_DolorPorToques, m_DolorPorGolpes, m_DolorPorPenetracion, m_PlacerPorToques, m_PlacerPorPenetraciones);
			}
			finally
			{
				m_PArtesTactilesTEMP.Clear();
			}
		}

		private RangeValueV2 ProfundidadToleranciaGetterFacial(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante)
		{
			return ProfundidadToleranciaGetter(m_IBocaHole, estimulante, FemalePenetracionTipo.facial, m_DolorPorPenetracion, m_PlacerPorPenetraciones, IgnoraHardPointsResistencia(FemalePenetracionTipo.facial, m_RespiracionEngine));
		}

		private RangeValueV2 ProfundidadToleranciaGetterVaginal(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante)
		{
			return ProfundidadToleranciaGetter(m_IVagHole, estimulante, FemalePenetracionTipo.vag, m_DolorPorPenetracion, m_PlacerPorPenetraciones, IgnoraHardPointsResistencia(FemalePenetracionTipo.vag, m_RespiracionEngine));
		}

		private RangeValueV2 ProfundidadToleranciaGetterAnal(ParteDelCuerpoHumano estimulado, ParteQuePuedeEstimular estimulante)
		{
			return ProfundidadToleranciaGetter(m_IAnusHole, estimulante, FemalePenetracionTipo.anus, m_DolorPorPenetracion, m_PlacerPorPenetraciones, IgnoraHardPointsResistencia(FemalePenetracionTipo.anus, m_RespiracionEngine));
		}

		private static void EsConsentidoGetter(ConsentNecesario consentNecesario, ParteQuePuedeEstimular estimulante, IReadOnlyList<ParteDelCuerpoHumano> partesTactiles, ParteDelCuerpoHumano parteCoital, out float offsetModTactil, out float offsetModPenetracion)
		{
			if (partesTactiles.Count == 0)
			{
				throw new NotSupportedException("siempre se necesita una parte tactil para añadir a tolerancias");
			}
			consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.coital, DireccionDeEstimulo.recibida, parteCoital, estimulante, out offsetModPenetracion, out var _);
			consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, partesTactiles[0], estimulante, out offsetModTactil, out var _);
			for (int i = 1; i < partesTactiles.Count; i++)
			{
				ParteDelCuerpoHumano estimulada = partesTactiles[i];
				consentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.tactil, DireccionDeEstimulo.recibida, estimulada, estimulante, out var offsetMod, out var _);
				offsetModTactil = Mathf.Min(offsetMod, offsetModTactil);
			}
		}

		private static RangeValueV2 VelocidadToleranciaGetter(float holeScale, ParteQuePuedeEstimular estimulante, IReadOnlyList<ParteDelCuerpoHumano> partesTactiles, FemalePenetracionTipo tipoDePenetracio, DolorPorToques dolorPorToques, DolorPorGolpes dolorPorGolpes, DolorPorPenetracion dolorPorPenetracion, PlacerPorToques placerPorToques, PlacerPorPenetraciones placerPorPenetraciones)
		{
			EmocionesFemeninasValues emocionesValoresMods = default(EmocionesFemeninasValues);
			if (partesTactiles.Count == 0)
			{
				throw new NotSupportedException("siempre se necesita una parte tactil para añadir a tolerancias");
			}
			dolorPorToques.SimularGlobal(estimulante, partesTactiles[0], 1f, out var intervalo, out var minGenerado, out var maxGenerado, out var maxEmoValue, out var tipoDeCambio, null);
			for (int i = 1; i < partesTactiles.Count; i++)
			{
				dolorPorToques.SimularGlobal(estimulante, partesTactiles[i], 1f, out var intervalo2, out minGenerado, out maxGenerado, out maxEmoValue, out tipoDeCambio, null);
				intervalo = RangeValueV2.JoinRanges(ref intervalo, ref intervalo2);
			}
			dolorPorToques.SimularGlobal(estimulante, partesTactiles[0], 1f, out var intervalo3, out minGenerado, out maxGenerado, out maxEmoValue, out tipoDeCambio, null);
			for (int j = 1; j < partesTactiles.Count; j++)
			{
				dolorPorGolpes.SimularGlobal(estimulante, partesTactiles[j], 1f, out var intervalo4, out minGenerado, out maxGenerado, out maxEmoValue, out tipoDeCambio, null);
				intervalo3 = RangeValueV2.JoinRanges(ref intervalo3, ref intervalo4);
			}
			RangeValueV2 a = RangeValueV2.TryNew(Mathf.Min(intervalo.min, intervalo3.min), Mathf.Max(intervalo.max, intervalo3.max));
			a = RangeValueV2.Scale(ref a, 1f / holeScale);
			dolorPorPenetracion.SimularPenetracion(tipoDePenetracio, 1f, out var intervalo5, ref emocionesValoresMods);
			RangeValueV2 greaterPrioridad = RangeValueV2.JoinRanges(ref a, ref intervalo5);
			placerPorToques.SimularGlobal(estimulante, partesTactiles[0], 1f, out var intervalo6, out minGenerado, out maxGenerado, out maxEmoValue, out tipoDeCambio, null);
			for (int k = 1; k < partesTactiles.Count; k++)
			{
				placerPorToques.SimularGlobal(estimulante, partesTactiles[k], 1f, out var intervalo7, out minGenerado, out maxGenerado, out maxEmoValue, out tipoDeCambio, null);
				intervalo6 = RangeValueV2.JoinRanges(ref intervalo6, ref intervalo7);
			}
			intervalo6 = RangeValueV2.Scale(ref intervalo6, 1f / holeScale);
			placerPorPenetraciones.SimularPenetracion(tipoDePenetracio, 1f, out var intervalo8, ref emocionesValoresMods);
			RangeValueV2 lessPrioridad = RangeValueV2.JoinRanges(ref intervalo6, ref intervalo8);
			return RangeValueV2.OverlapRangesConPrioridad(ref lessPrioridad, ref greaterPrioridad);
		}

		private static bool IgnoraHardPointsResistencia(FemalePenetracionTipo tipoDePenetracio, RespiracionEngine respiracionEngine)
		{
			switch (tipoDePenetracio)
			{
			case FemalePenetracionTipo.anus:
			case FemalePenetracionTipo.vag:
				return false;
			case FemalePenetracionTipo.facial:
				return IgnoraHardPointsResistencia(respiracionEngine);
			default:
				throw new ArgumentOutOfRangeException(tipoDePenetracio.ToString());
			}
		}

		private static bool IgnoraHardPointsResistencia(RespiracionEngine respiracionEngine)
		{
			switch (respiracionEngine.cansancioEstado)
			{
			case CanzancioEstado.canzado:
			case CanzancioEstado.estaDescanzandose:
				return true;
			case CanzancioEstado.descanzado:
			case CanzancioEstado.estaCanzandonse:
				return false;
			default:
				throw new ArgumentOutOfRangeException(respiracionEngine.cansancioEstado.ToString());
			}
		}

		private static RangeValueV2 ProfundidadToleranciaGetter(IHole hole, ParteQuePuedeEstimular estimulante, FemalePenetracionTipo tipoDePenetracio, DolorPorPenetracion dolorPorPenetracion, PlacerPorPenetraciones placerPorPenetraciones, bool ignoraHardPointsResistencia)
		{
			EmocionesFemeninasValues emocionesValoresMods = default(EmocionesFemeninasValues);
			InteraccionesEnScena.CoitalRecibidaParser(tipoDePenetracio.ParseAParteDelCuerpoHumano(), estimulante, SensitiveFemaleHoleType.bottom, out var interationReceivedType, out var sensitiveBodyPart, out var triggeringBodyPart);
			RangeValueV2 lessPrioridad = placerPorPenetraciones.ObtenerRangoDeProfundidad_Completo(interationReceivedType, triggeringBodyPart, (SensitiveFemaleHoleBottom)sensitiveBodyPart, ref emocionesValoresMods, incluirHardPoints: true);
			RangeValueV2 greaterPrioridad = dolorPorPenetracion.ObtenerRangoDeProfundidad_Completo(interationReceivedType, triggeringBodyPart, (SensitiveFemaleHoleBottom)sensitiveBodyPart, ref emocionesValoresMods, incluirHardPoints: true);
			RangeValueV2 result = RangeValueV2.OverlapRangesConPrioridad(ref lessPrioridad, ref greaterPrioridad);
			float num = float.MaxValue;
			for (int i = 0; i < hole.hardPointsList.Count; i++)
			{
				HoleVirtualHardPoint holeVirtualHardPoint = hole.hardPointsList[i];
				if (ignoraHardPointsResistencia || !(holeVirtualHardPoint.resistenciaMod <= 0f))
				{
					float localRadiusFromInternals = holeVirtualHardPoint.GetLocalRadiusFromInternals();
					float num2 = holeVirtualHardPoint.GetProfundidadLocalFromInternals() - localRadiusFromInternals * 1.2f;
					if (num2 > 0f && num2 < num)
					{
						num = num2;
					}
				}
			}
			result.CapMax(num, 0.01f);
			return result;
		}
	}
}
