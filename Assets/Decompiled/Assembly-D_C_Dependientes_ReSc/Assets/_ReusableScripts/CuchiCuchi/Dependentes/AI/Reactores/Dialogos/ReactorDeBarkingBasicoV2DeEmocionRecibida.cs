using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Abstract;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Clases;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos
{
	public class ReactorDeBarkingBasicoV2DeEmocionRecibida : ReactorDeBarkingBasicoConHandlerDeInteraccionEstimulante
	{
		[Header("De Emocion Recibida")]
		public bool calculoSoloEsValidoSiEstimuloEsMayorAZero;

		public TipoDeCalculoDeEstimulo paraTipoDeCalculo = (TipoDeCalculoDeEstimulo)(-1);

		public ReaccionHumana paraReaccion;

		public bool usarDialogosDeDeshielo = true;

		[ReadOnlyUI]
		[SerializeField]
		private float m_desHieloDeCurrentCalculo;

		private DesHielo m_DesHielo;

		[Header("Modificadores")]
		[SerializeField]
		private ModificadorPorCambioDeEstimulada m_CambioDeEstimulada = new ModificadorPorCambioDeEstimulada();

		[SerializeField]
		private ModificadorPorCambioDeEstimulante m_CambioDeEstimulante = new ModificadorPorCambioDeEstimulante();

		[SerializeField]
		private ModificadorPorCambioDeReaccion m_CambioDeReaccion = new ModificadorPorCambioDeReaccion();

		[SerializeField]
		private ModificadorPorCambioDeTipoDeEstimulo m_CambioDeTipoDeEstimulo = new ModificadorPorCambioDeTipoDeEstimulo();

		[Header("Largo de Dialogos")]
		[Tooltip("-1 para deshabilitar")]
		public float overrideVervosidad = -1f;

		public bool puedeUsarDialogosCortos = true;

		public bool puedeUsarDialogosLargos = true;

		public bool puedeUsarDialogosCortosParaDesHielo;

		public bool puedeUsarDialogosLargosParaDesHielo = true;

		[SerializeField]
		private List<TipoDeEstimulo> m_ignorarDiaglodosCortosEnTipoDeEstimulo = new List<TipoDeEstimulo>();

		private HashSet<int> m_ignorandoDiaglodosCortosEnTipoDeEstimulo;

		[ReadOnlyUI]
		[SerializeField]
		private float m_editorMinCoolDownPorCambiosDeCalculoAprox;

		[ReadOnlyUI]
		[SerializeField]
		private float m_editorMaxProbabilidadPorCambiosDeCalculoAprox;

		private ConsentCorrupted m_ConsentForzado;

		protected override void OnValidateUnityEvent()
		{
			base.OnValidateUnityEvent();
			float num = 1f;
			num *= m_CambioDeEstimulada.onChangedModV3;
			num *= m_CambioDeEstimulante.onChangedModV3;
			num *= m_CambioDeReaccion.onChangedModV3;
			num *= m_CambioDeTipoDeEstimulo.onChangedModV3;
			float num2 = baseConfig.coolDownGeneral * nextCoolDownMod;
			m_editorMinCoolDownPorCambiosDeCalculoAprox = num2 / num;
			m_editorMaxProbabilidadPorCambiosDeCalculoAprox = baseConfig.probabilidadPorSegundo * num;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentForzado", "m_ConsentForzado null reference.");
			}
			m_DesHielo = this.GetComponentEnRoot<DesHielo>();
			if (m_DesHielo == null)
			{
				throw new ArgumentNullException("m_DesHielo", "m_DesHielo null reference.");
			}
			m_CambioDeEstimulada.Init(this);
			m_CambioDeEstimulante.Init(this);
			m_CambioDeReaccion.Init(this);
			m_CambioDeTipoDeEstimulo.Init(this);
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_ignorandoDiaglodosCortosEnTipoDeEstimulo = new HashSet<int>(m_ignorarDiaglodosCortosEnTipoDeEstimulo.Cast<int>());
		}

		protected override bool EsCalculoEsValido(ICalculoDeInteracionEstimulante calculo)
		{
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			if (!((int)paraReaccion).HasFlag((int)calculo.emocion.reaccion))
			{
				return false;
			}
			if (!((int)paraTipoDeCalculo).HasFlag((int)calculo.tipo))
			{
				return false;
			}
			if (calculo is ICalculoDeEstimuloConEstado)
			{
				ReactorSegundario.GetEstadoConMasEstimuloTotal(calculo, out var estado);
				if (calculoSoloEsValidoSiEstimuloEsMayorAZero && estado.estimulacionGeneradaTotal <= 0f)
				{
					return false;
				}
			}
			if (m_CambioDeEstimulada.activado)
			{
				m_CambioDeEstimulada.OnCheckingCalculo(ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false));
			}
			if (m_CambioDeEstimulante.activado && calculo is ICalculoDeEstimuloDeParteEstimulante calculoDeEstimuloDeParteEstimulante)
			{
				m_CambioDeEstimulante.OnCheckingCalculo(calculoDeEstimuloDeParteEstimulante.estimulanteParte);
			}
			if (m_CambioDeReaccion.activado)
			{
				m_CambioDeReaccion.OnCheckingCalculo(calculo.emocion.reaccion);
			}
			if (m_CambioDeTipoDeEstimulo.activado)
			{
				m_CambioDeTipoDeEstimulo.OnCheckingCalculo(calculo.estimuloBasico.tipoDeEstimulo);
			}
			return true;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			m_desHieloDeCurrentCalculo = Mathf.Max(m_DesHielo.value.total, m_DesHielo.ObtenerValor(calculo));
			float num = 1f;
			num *= m_CambioDeEstimulada.currentMod;
			num *= m_CambioDeEstimulante.currentMod;
			num *= m_CambioDeReaccion.currentMod;
			num *= m_CambioDeTipoDeEstimulo.currentMod;
			m_internalPrioridadMod = Mathf.Clamp(1f + (num - 1f) / 10f, 1f, 100f);
			if (calculo.emocion.reaccion == ReaccionHumana.rabia && m_ConsentForzado.EsCorrupted(calculo))
			{
				num *= 0.1f;
			}
			return base.ProbabilidadPorSegundoModificadorParaCalculo(calculo) * num;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeInteracionEstimulante calculo)
		{
			float num = 1f;
			num *= m_CambioDeEstimulada.currentMod;
			num *= m_CambioDeEstimulante.currentMod;
			num *= m_CambioDeReaccion.currentMod;
			num *= m_CambioDeTipoDeEstimulo.currentMod;
			num = 1f / num;
			if (calculo.emocion.reaccion == ReaccionHumana.rabia && m_ConsentForzado.EsCorrupted(calculo))
			{
				num *= 10f;
			}
			return base.CoolDownModificadorParaCalculo(calculo) * num;
		}

		protected override void LoadDialogosHandler(out object pordutor, List<DialogoInfo> resultado, ICalculoDeEstimulo calculo, Localizacion cultura, object lastProductor, ReactorDeBarkingHandler handler)
		{
			pordutor = null;
			float value = ReactorDeBarkingHandler.ModSegunPersonalidad.ValueDePersonalidadRasgoDefaultOne(handler.personalidad.extroversion, 1f);
			value = MathfExtension.InverseLerpConMedio(0.5f, 1f, 2f, value);
			float verb = value.Random01Lerp(0.45f);
			IDialogosDePersonalidades dialogosDePersonalidades = (IDialogosDePersonalidades)(pordutor = GetSingle(verb, (ICalculoDeInteracionEstimulante)calculo, lastProductor));
			if (dialogosDePersonalidades == null)
			{
				Debug.LogException(new ArgumentNullException("Singleton", "IDialogosDePersonalidades es nullo"), this);
			}
			else
			{
				dialogosDePersonalidades.ObtenerDialogos(resultado, handler.personalidad.currentPersonalidad.personalidad.rasgos, cultura, calculo, handler.last);
			}
		}

		protected override int ObtenerIntensidad(ICalculoDeEstimuloConEstado calculoConEstado)
		{
			ReactorSegundario.GetEstadoConMasEstimuloTotal(calculoConEstado, out var estado);
			return m_handler.personalidad.IntensidadSpot(ref estado);
		}

		protected override int ObtenerDuracionMod(ICalculoDeInteracionEstimulante calculoConEstado)
		{
			return 1;
		}

		private IDialogosDePersonalidades GetSingle(float verb, ICalculoDeInteracionEstimulante calculo, object lastProductor)
		{
			if (overrideVervosidad >= 0f)
			{
				verb = overrideVervosidad;
			}
			IDialogosDePersonalidades dialogosDePersonalidades = null;
			bool flag = false;
			if (usarDialogosDeDeshielo)
			{
				flag = calculo.emocion.reaccion == ReaccionHumana.miedo || m_desHieloDeCurrentCalculo < 10f || (!(m_desHieloDeCurrentCalculo >= 100f) && UnityEngine.Random.value > Mathf.InverseLerp(10f, 100f, m_desHieloDeCurrentCalculo).OutPow(2f));
			}
			for (int i = 0; i < 5; i++)
			{
				if (i > 0)
				{
					verb = verb.Random01Lerp(0.2f);
				}
				if (!flag)
				{
					bool num = puedeUsarDialogosCortos && !m_ignorandoDiaglodosCortosEnTipoDeEstimulo.Contains((int)calculo.estimuloBasico.tipoDeEstimulo);
					bool flag2 = puedeUsarDialogosLargos;
					dialogosDePersonalidades = ((num && verb < 0.3333f) ? (Singleton<DialogosDePersonalidadesCortaLongitud>.IsInScene ? Singleton<DialogosDePersonalidadesCortaLongitud>.instance : null) : ((!flag2 || !(verb > 0.6666f)) ? ((IDialogosDePersonalidades)(Singleton<DialogosDePersonalidadesMedianaLongitud>.IsInScene ? Singleton<DialogosDePersonalidadesMedianaLongitud>.instance : null)) : ((IDialogosDePersonalidades)(Singleton<DialogosDePersonalidadesLargaLongitud>.IsInScene ? Singleton<DialogosDePersonalidadesLargaLongitud>.instance : null))));
				}
				else
				{
					bool num2 = puedeUsarDialogosCortosParaDesHielo && !m_ignorandoDiaglodosCortosEnTipoDeEstimulo.Contains((int)calculo.estimuloBasico.tipoDeEstimulo);
					bool flag3 = puedeUsarDialogosLargosParaDesHielo;
					dialogosDePersonalidades = ((num2 && (m_desHieloDeCurrentCalculo < 25f || calculo.emocion.reaccion == ReaccionHumana.miedo) && verb < 0.3333f) ? (Singleton<DialogosDePersonalidadesCortaLongitudConHielo>.IsInScene ? Singleton<DialogosDePersonalidadesCortaLongitudConHielo>.instance : null) : ((!flag3 || !(verb > 0.6666f)) ? ((IDialogosDePersonalidades)(Singleton<DialogosDePersonalidadesMedianaLongitudConHielo>.IsInScene ? Singleton<DialogosDePersonalidadesMedianaLongitudConHielo>.instance : null)) : ((IDialogosDePersonalidades)(Singleton<DialogosDePersonalidadesLargaLongitudConHielo>.IsInScene ? Singleton<DialogosDePersonalidadesLargaLongitudConHielo>.instance : null))));
				}
				if (dialogosDePersonalidades != lastProductor)
				{
					break;
				}
			}
			return dialogosDePersonalidades;
		}

		protected override void OnCalculoReaccionado(ICalculoDeInteracionEstimulante calculoReaccionado, bool reaccionadoResultado)
		{
			if (reaccionadoResultado)
			{
				m_CambioDeEstimulada.OnBarked();
				m_CambioDeEstimulante.OnBarked();
				m_CambioDeReaccion.OnBarked();
				m_CambioDeTipoDeEstimulo.OnBarked();
				m_internalPrioridadMod = 1f;
			}
		}
	}
}
