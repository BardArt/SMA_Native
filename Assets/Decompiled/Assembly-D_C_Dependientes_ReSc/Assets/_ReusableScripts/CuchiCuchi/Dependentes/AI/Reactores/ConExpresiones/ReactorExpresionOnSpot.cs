using System;
using Assets.Base.BeachGirl.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Globales;
using Assets.TValle.BeachGirl.Runtime.Sonidos.Characters.Mapas;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Characters.Controlladores.Sonido.Expresiones;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.ConExpresiones
{
	public sealed class ReactorExpresionOnSpot : ReactorExpresionBase<ICalculoDeEstimuloConEstado>
	{
		[Header("On Spot Config")]
		public float coolDownDeExpresionesConSonidoPlacer = 4f;

		public float coolDownDeExpresionesConSonidoDolor = 4f;

		public AnimationCurve coolDownModPlacerVsCantidadDePlacerV2 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(100f, 0f));

		public AnimationCurve coolDownModDolorVsCantidadDeDolorV2 = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(100f, 0.2f));

		[Range(0f, 100f)]
		public float probabilidadDeExpresionConSonidoSiEsRespetuosa = 50f;

		public float placerParaValidoEnSpot;

		public float placerParaValidoCasiEnSpot = 50f;

		public float placerParaValidoCercano = 75f;

		public float placerParaValidoFuera = 95f;

		public float severidadEnDolorParaSerValido = 0.9f;

		private float m_lastExpresionesConSonidoPlacerTime = float.MinValue;

		private float m_lastExpresionesConSonidoDolorTime = float.MinValue;

		private IBocaHole m_IBocaHole;

		private EmocionesFemeninas m_emos;

		private CharacterPitchDeExpulsiones m_CharacterPitchDeExpulsiones;

		private ControlladorDeExpresionesVerbalesConSonido m_ControlladorDeExpresionesVerbalesConSonido;

		[SerializeField]
		[ReadOnlyUI]
		private ExpresionVerbalData m_ultimoPlacer;

		[SerializeField]
		[ReadOnlyUI]
		private ExpresionVerbalData m_penultimoPlacer;

		[SerializeField]
		[ReadOnlyUI]
		private ExpresionVerbalData m_ultimoDolor;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
			m_CharacterPitchDeExpulsiones = this.GetComponentEnRoot<CharacterPitchDeExpulsiones>();
			if (m_CharacterPitchDeExpulsiones == null)
			{
				throw new ArgumentNullException("m_CharacterPitchDeExpulsiones", "m_CharacterPitchDeExpulsiones null reference.");
			}
			m_ControlladorDeExpresionesVerbalesConSonido = this.GetComponentEnRoot<ControlladorDeExpresionesVerbalesConSonido>();
			if (m_ControlladorDeExpresionesVerbalesConSonido == null)
			{
				throw new ArgumentNullException("m_ControlladorDeExpresionesVerbalesConSonido", "m_ControlladorDeExpresionesVerbalesConSonido null reference.");
			}
			m_emos = this.GetComponentEnRoot<EmocionesFemeninas>();
			if (m_emos == null)
			{
				throw new ArgumentNullException("m_emos", "m_emos null reference.");
			}
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloConEstado calculo)
		{
			ReaccionHumana reaccion = calculo.emocion.reaccion;
			if (reaccion != ReaccionHumana.placer && reaccion != ReaccionHumana.dolor)
			{
				return false;
			}
			if (calculo is ICalculoDeInteracionEstimulanteConEstado calculoDeInteracionEstimulanteConEstado)
			{
				TipoDeEstimulo tipoDeEstimulo = calculoDeInteracionEstimulanteConEstado.estimuloBasico.tipoDeEstimulo;
				if (tipoDeEstimulo != TipoDeEstimulo.tactil && tipoDeEstimulo != TipoDeEstimulo.coital)
				{
					return false;
				}
				if (reaccion == ReaccionHumana.dolor && calculoDeInteracionEstimulanteConEstado.estimuloBasico.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor).EsBrazos() && m_FemaleCharacterIdleable.enAutoInteraccionCoitalHands)
				{
					return false;
				}
			}
			float total = calculo.emocion.value.total;
			if (total >= 100f && reaccion == ReaccionHumana.placer)
			{
				return false;
			}
			ReactorSegundario.GetEstadoConMasEstimuloTotal(calculo, out var estado);
			switch (reaccion)
			{
			case ReaccionHumana.placer:
			{
				if (estado.estimulacionGeneradaTotal <= 0f)
				{
					return false;
				}
				float num = total;
				if (num > placerParaValidoFuera)
				{
					return true;
				}
				if (num > placerParaValidoCercano)
				{
					if (estado.spotScore != SpotScore.enSpot && estado.spotScore != SpotScore.casiEnSpot && estado.spotScore != SpotScore.cercano)
					{
						return estado.severidadConPost >= 0.666f;
					}
					return true;
				}
				if (num > placerParaValidoCasiEnSpot)
				{
					if (estado.spotScore != SpotScore.enSpot && estado.spotScore != SpotScore.casiEnSpot)
					{
						return estado.severidadConPost >= 1f;
					}
					return true;
				}
				if (num >= placerParaValidoEnSpot)
				{
					return estado.spotScore == SpotScore.enSpot;
				}
				return false;
			}
			case ReaccionHumana.dolor:
				if (estado.estimulacionGeneradaTotal <= 0f)
				{
					return false;
				}
				if (estado.severidadConPost >= severidadEnDolorParaSerValido)
				{
					return true;
				}
				return false;
			default:
				return true;
			}
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloConEstado calculo)
		{
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloConEstado calculo)
		{
			float num = base.ProbabilidadPorSegundoModificadorParaCalculo(calculo) * ((calculo.emocion.reaccion == ReaccionHumana.dolor) ? 1.5f : 1f);
			if (calculo is ICalculoDeInteracionEstimulanteConEstado calculoDeInteracionEstimulanteConEstado)
			{
				return num * ((calculoDeInteracionEstimulanteConEstado.estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.coital) ? 1.5f : 1f);
			}
			return num;
		}

		protected override bool ReaccionarCalculoBlokeandoParaReactor(ICalculoDeEstimuloConEstado calculo, out float blokearTiempo)
		{
			bool flag = false;
			bool flag2 = false;
			float total = calculo.emocion.value.total;
			float mod = m_emos.arousal.value.mod;
			OjosExpresionController.Tipo? tipo = null;
			TiposDeGestosDeBoca? tiposDeGestosDeBoca = null;
			TipoDeGestoDeCabeza? tipoDeGestoDeCabeza = null;
			TipoDeGestoDeHombro? tipoDeGestoDeHombro = null;
			ControlladorDeGestosFacialesEmocionales.TipoDeExpresion? tipoDeExpresion = null;
			float num = 1f;
			float num2 = 1f;
			float num3 = 1f;
			float num4 = 1f;
			float num5 = 1f;
			float num6 = 1f;
			float num7 = 1f;
			float num8 = GetPropUsoBocaPorMuecas(1f).OutPow(3f);
			ReaccionHumana reaccion = calculo.emocion.reaccion;
			bool flag3;
			OjosExpresionController.Tipo tipoId;
			switch (reaccion)
			{
			case ReaccionHumana.dolor:
			{
				flag3 = true;
				Personalidad.Tipo tipo2 = m_Personalidad.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false);
				if (tipo2 == Personalidad.Tipo.pervertido || tipo2 == Personalidad.Tipo.exhibicionista)
				{
					tipoId = OjosExpresionController.Tipo.guiñarL;
					tipo = OjosExpresionController.Tipo.guiñarR;
					num2 = (num * 0.2f).Random(0.2f);
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.sorprender;
					num3 = 0.1666f;
				}
				else
				{
					tipoId = OjosExpresionController.Tipo.cerrar;
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.aplanarApretando;
					num3 = 0.75f;
				}
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
				tipoDeGestoDeHombro = TipoDeGestoDeHombro.achiquitar;
				num6 = 0.2f;
				num7 = 1.25f;
				tipoDeGestoDeCabeza = TipoDeGestoDeCabeza.no;
				num4 = 0.5f;
				num5 = 1.333f;
				float num9 = coolDownDeExpresionesConSonidoDolor * GetModPorExpresividad() * coolDownModDolorVsCantidadDeDolorV2.Evaluate(total);
				flag = Time.time - m_lastExpresionesConSonidoDolorTime >= num9;
				break;
			}
			case ReaccionHumana.placer:
			{
				flag3 = false;
				bool flag4;
				bool flag5;
				switch (m_Personalidad.ObtenerTipoMayorDeCurrentFrame(IgnorarEmociones: false))
				{
				case Personalidad.Tipo.pervertido:
				case Personalidad.Tipo.exhibicionista:
					flag4 = false;
					flag5 = true;
					tipoId = OjosExpresionController.Tipo.achiquitar;
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.morderLabio;
					num3 = 1f;
					break;
				case Personalidad.Tipo.timido:
				case Personalidad.Tipo.sumiso:
				case Personalidad.Tipo.respetuoso:
					flag4 = true;
					flag5 = false;
					tipoId = OjosExpresionController.Tipo.agrandar;
					num = 0.5f;
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.aplanarApretando;
					num3 = 0.9f;
					break;
				default:
					flag4 = false;
					flag5 = false;
					tipoId = OjosExpresionController.Tipo.agrandar;
					num = 0.5f;
					tiposDeGestosDeBoca = TiposDeGestosDeBoca.sorprender;
					num3 = 0.1666f;
					break;
				}
				tipoDeExpresion = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
				tipoDeGestoDeHombro = TipoDeGestoDeHombro.Nose;
				num6 = 0.333f;
				num7 = 2f;
				tipoDeGestoDeCabeza = TipoDeGestoDeCabeza.sisi;
				num4 = 0.66f;
				num5 = 2.5f;
				float num9 = (flag5 ? 0.75f : 1f) * coolDownDeExpresionesConSonidoPlacer * GetModPorExpresividad() * coolDownModPlacerVsCantidadDePlacerV2.Evaluate(total);
				flag = (!flag4 || Mathf.Lerp(probabilidadDeExpresionConSonidoSiEsRespetuosa, 100f, mod.OutPow(3f)).ProcPorcentaje()) && Time.time - m_lastExpresionesConSonidoPlacerTime >= num9;
				break;
			}
			default:
				throw new ArgumentOutOfRangeException(reaccion.ToString());
			}
			tiposDeGestosDeBoca = ((!m_IBocaHole.isPenetrated && GetPropUsoBocaPorMuecas(1f) > UnityEngine.Random.value) ? tiposDeGestosDeBoca : ((TiposDeGestosDeBoca?)null));
			bool flag6 = ((GetPropUsoBodyPorMimicas(0.666f) > UnityEngine.Random.value) ? true : false);
			flag = flag && !m_ControlladorDeExpresionesVerbalesConSonido.estaExpresando;
			ReactorSegundario.GetEstadoConMasEstimuloTotal(calculo, out var estado);
			bool flag7 = estado.postModificador > 0f && estado.estimulacionGeneradaTotal > 0f;
			bool flag8 = calculo is ICalculoDeEstimuloCoitalHole;
			flag = flag && (flag3 || flag7 || flag8);
			ExpresionVerbalData expresionVerbalData = null;
			float time = (blokearTiempo = duracion.Random(0.2f));
			if (flag)
			{
				expresionVerbalData = reaccion switch
				{
					ReaccionHumana.dolor => Singleton<MapasDeSonidosDeExpresionesVerbalesSexuales>.instance.TryObtenerMapaDolor(m_CharacterPitchDeExpulsiones.expresionesSonidosIndex, total, m_ultimoDolor), 
					ReaccionHumana.placer => Singleton<MapasDeSonidosDeExpresionesVerbalesSexuales>.instance.TryObtenerMapaPlacer(m_CharacterPitchDeExpulsiones.expresionesSonidosIndex, total, m_ultimoPlacer, m_penultimoPlacer), 
					_ => throw new ArgumentOutOfRangeException(reaccion.ToString()), 
				};
				flag = expresionVerbalData != null;
				if (flag)
				{
					time = expresionVerbalData.Length(m_CharacterPitchDeExpulsiones.pitchDeVocal);
				}
			}
			float modPorExpresividad = GetModPorExpresividad();
			if (flag)
			{
				flag2 = m_ControlladorDeExpresionesVerbalesConSonido.Expresar(expresionVerbalData, 1, ControllerPrioridadConfig.prioridad);
			}
			bool flag9 = m_OjosExpresionController.Cambiar(tipoId, prioridadParaController, time, ControllerPrioridadConfig.prioridad, num * 100f * modPorExpresividad, ojosInTiempoMod, ojosOutTiempoMod);
			if (tipo.HasValue)
			{
				flag9 = m_OjosExpresionController.Cambiar(tipo.Value, prioridadParaController, time, ControllerPrioridadConfig.prioridad, num2 * 100f * modPorExpresividad, ojosInTiempoMod, ojosOutTiempoMod) || flag9;
			}
			if (tiposDeGestosDeBoca.HasValue && !flag2)
			{
				flag9 = m_ControladorDeGestosDeBoca.Gestuar(tiposDeGestosDeBoca.Value, num3 * modPorExpresividad, prioridadParaController, ControllerPrioridadConfig.prioridad, time, puedePonerEnCola: false, NoEstaHalando, bocaInVelocityMod, bocaOutVelocityMod) || flag9;
			}
			if (flag6)
			{
				if (tipoDeGestoDeHombro.HasValue)
				{
					flag9 = m_ControladorDeGestosConHombros.Gestuar(tipoDeGestoDeHombro.Value, num6 * modPorExpresividad, num7, ControllerPrioridadConfig.baja, puedePonerEnCola: false) || flag9;
				}
				if (tipoDeGestoDeCabeza.HasValue)
				{
					flag9 = m_ControladorDeGestosConCabeza.Gestuar(tipoDeGestoDeCabeza.Value, num4 * modPorExpresividad, num5, ControllerPrioridadConfig.baja, puedePonerEnCola: false) || flag9;
				}
			}
			if (tipoDeExpresion.HasValue)
			{
				float weight = num8 * 0.9f;
				if (tipoDeExpresion.Value == ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer)
				{
					m_ControlladorDeGestosFaciales.DejarDeSuprimirTipoDeExpresion(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer);
					m_ControlladorDeGestosFaciales.DejarDeExagerarTipoDeExpresion(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor);
					m_ControlladorDeGestosFaciales.ExagerarTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, time, 1f, num8 * modPorExpresividad);
					m_ControlladorDeGestosFaciales.SuprimirTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, time, weight);
				}
				else
				{
					if (tipoDeExpresion.Value != ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor)
					{
						throw new ArgumentOutOfRangeException();
					}
					m_ControlladorDeGestosFaciales.DejarDeSuprimirTipoDeExpresion(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor);
					m_ControlladorDeGestosFaciales.DejarDeExagerarTipoDeExpresion(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer);
					m_ControlladorDeGestosFaciales.ExagerarTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, time, 1f, num8 * modPorExpresividad);
					m_ControlladorDeGestosFaciales.SuprimirTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, time, weight);
				}
				m_ControlladorDeGestosFaciales.SuprimirTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, time, weight);
				m_ControlladorDeGestosFaciales.SuprimirTipoDeExpresionPor(ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, time, weight);
			}
			if (flag2)
			{
				switch (reaccion)
				{
				case ReaccionHumana.dolor:
					m_lastExpresionesConSonidoDolorTime = Time.time;
					m_ultimoDolor = expresionVerbalData;
					break;
				case ReaccionHumana.placer:
					m_lastExpresionesConSonidoPlacerTime = Time.time;
					m_penultimoPlacer = m_ultimoPlacer;
					m_ultimoPlacer = expresionVerbalData;
					break;
				default:
					throw new ArgumentOutOfRangeException(reaccion.ToString());
				}
			}
			return flag9;
		}
	}
}
