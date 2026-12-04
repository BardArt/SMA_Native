using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Ropa.Handlers.FrameCalculos;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Textos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	public static class ObtenerDialogoHelper
	{
		private static List<DialogoInfoGenerico> m_dialogosInfo_TEMP = new List<DialogoInfoGenerico>();

		private static EstimuloTactilDeSemen m_EstimuloTactilDeSemen;

		private static EstimuloTactil m_EstimuloTactil;

		private static CalculoDeEstimuloPorCariciasResultado m_CalculoDeEstimuloPorCariciasResultado;

		private static EstimuloVisual m_EstimuloVisual;

		private static CalculoDeEstimuloVisualResultado m_CalculoDeEstimuloVisualResultado;

		private static EstimuloPenetrante m_EstimuloPenetrante;

		private static CalculoDeEstimuloPorPenetracionHoleResultado m_CalculoDeEstimuloPorPenetracionHoleResultado;

		private static EstimuloPorDesvestir m_EstimuloPorDesvestir;

		private static CalculoDeEstimuloDesvestidoResultado m_CalculoDeEstimuloDesvestidoResultado;

		private static EstimuloPorCambiarPose m_EstimuloPorCambiarPose;

		private static CalculoDeEstimuloCambioDePoseResultado m_CalculoDeEstimuloCambioDePoseResultado;

		private static EstimuloPorManipulacionDeBone m_EstimuloPorManipulacionDeBone;

		private static CalculoDeEmocionesPorMovimientoDeBonesResultado m_CalculoDeEmocionesPorMovimientoDeBonesResultado;

		public static bool ObtenerDialogo(ObtenerDialogosUtil Util, IReadOnlyList<DialogosLocalizadosGenericos> dialogosInfo, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, Character conversante, ReaccionHumana reaccion, DireccionDeEstimulo direccion, object productor, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, string tag, out string dialogo, bool ignorarRedundancia, bool ignorarContextoErrado, RestriccionDeEdad? restriccion)
		{
			try
			{
				for (int i = 0; i < dialogosInfo.Count; i++)
				{
					m_dialogosInfo_TEMP.Add(dialogosInfo[i].Obtener());
				}
				return ObtenerDialogo(Util, m_dialogosInfo_TEMP, tipoDeRespuesta, conversante, reaccion, direccion, productor, tipoDeEstimulo, estimulada, estimulante, tag, out dialogo, ignorarRedundancia, ignorarContextoErrado, restriccion);
			}
			finally
			{
				m_dialogosInfo_TEMP.Clear();
			}
		}

		public static bool ObtenerDialogo(ObtenerDialogosUtil Util, DialogosLocalizadosGenericos dialogoInfo, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, Character conversante, ReaccionHumana reaccion, DireccionDeEstimulo direccion, object productor, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, string tag, out string dialogo, bool ignorarRedundancia, bool ignorarContextoErrado, RestriccionDeEdad? restriccion)
		{
			try
			{
				m_dialogosInfo_TEMP.Add(dialogoInfo.Obtener());
				return ObtenerDialogo(Util, m_dialogosInfo_TEMP, tipoDeRespuesta, conversante, reaccion, direccion, productor, tipoDeEstimulo, estimulada, estimulante, tag, out dialogo, ignorarRedundancia, ignorarContextoErrado, restriccion);
			}
			finally
			{
				m_dialogosInfo_TEMP.Clear();
			}
		}

		public static bool ObtenerDialogo(ObtenerDialogosUtil Util, IReadOnlyList<DialogoInfoGenerico> dialogosInfo, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, Character conversante, ReaccionHumana reaccion, DireccionDeEstimulo direccion, object productor, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, string tag, out string dialogo, bool ignorarRedundancia, bool ignorarContextoErrado, RestriccionDeEdad? restriccion)
		{
			if (tipoDeRespuesta == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
			{
				tipoDeRespuesta = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)(-1);
			}
			RestriccionDeEdad restriccion2 = ((!restriccion.HasValue) ? conversante.GetComponentInChildren<Personalidad>().ObtenerRestriccion() : restriccion.Value);
			ICalculoDeEstimulo calculo = ObternerDummy(conversante.GetComponentInChildren<EmocionesFemeninas>(), reaccion, direccion, tipoDeEstimulo, estimulada, estimulante, tag);
			for (int i = 0; i < dialogosInfo.Count; i++)
			{
				DialogoInfoGenerico dialogoInfo = dialogosInfo[i];
				if (Util.TryActualizarDialogoGenerico(out var resultado, out var _, productor, dialogoInfo, calculo, null, null, tipoDeRespuesta, ignorarRedundancia, ignorarContextoErrado))
				{
					dialogo = ObtenerTextoDeDialogo(dialogoInfo, restriccion2, direccion);
					return true;
				}
				switch (resultado)
				{
				case ObtenerDialogosUtil.Resultado.noExisteDialogo:
				case ObtenerDialogosUtil.Resultado.error:
				case ObtenerDialogosUtil.Resultado.noExisteDialogoTipoDeRespuesta:
					throw new InvalidOperationException();
				default:
					throw new ArgumentOutOfRangeException(resultado.ToString());
				case ObtenerDialogosUtil.Resultado.redundante:
				case ObtenerDialogosUtil.Resultado.contextoErrado:
					break;
				}
			}
			dialogo = null;
			return false;
		}

		private static string ObtenerTextoDeDialogo(DialogoInfo dialogoInfo, RestriccionDeEdad restriccion, DireccionDeEstimulo direccion)
		{
			if (Singleton<DiccionarioDeSinonimos>.IsInScene && Singleton<DiccionarioDeSinonimos>.instance.EsMutable(dialogoInfo))
			{
				return dialogoInfo.Mutado(Singleton<DiccionarioDeSinonimos>.instance.mutadorConRestriccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id, restriccion, (int)direccion, Sexo.noDefinido);
			}
			return dialogoInfo.NoMutado((int)direccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
		}

		private static ICalculoDeEstimulo ObternerDummy(EmocionesFemeninas emociones, ReaccionHumana reaccion, DireccionDeEstimulo direccion, TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, string tag)
		{
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
				if (m_CalculoDeEstimuloPorCariciasResultado == null)
				{
					m_CalculoDeEstimuloPorCariciasResultado = new CalculoDeEstimuloPorCariciasResultado();
					m_EstimuloTactil = new EstimuloTactil();
					m_EstimuloTactil.EstimuloSoloUsaPrioridadesFixed();
					m_EstimuloTactil.velocidadRelativaEmuladaMaxima = 1f;
					m_EstimuloTactilDeSemen = new EstimuloTactilDeSemen();
					m_EstimuloTactilDeSemen.EstimuloSoloUsaPrioridadesFixed();
					m_EstimuloTactilDeSemen.velocidadRelativaEmuladaMaxima = 1f;
					UmbralBasico.Estado estado6 = new UmbralBasico.Estado(ForcedUpdateId.current);
					estado6.rango = UmbralBasico.RangoEstado.enRango;
					estado6.SetEstimulacionGeneradaEnFrame(1f);
					estado6.SetEstimulacionGeneradaTotal(1f);
					estado6.offsetMod = 1f;
					estado6.spotScore = SpotScore.fuera;
					estado6.spotRango = UmbralBasico.RangoEstado.sinEstimulo;
					m_CalculoDeEstimuloPorCariciasResultado.data.estado = estado6;
				}
				if (estimulante == ParteQuePuedeEstimular.semen)
				{
					m_CalculoDeEstimuloPorCariciasResultado.SetEstimuloInstance(m_EstimuloTactilDeSemen, null);
				}
				else
				{
					m_CalculoDeEstimuloPorCariciasResultado.SetEstimuloInstance(m_EstimuloTactil, null);
				}
				m_CalculoDeEstimuloPorCariciasResultado.Poblar(emociones.ObtenerEmocion(reaccion), null, TipoDeCalculoDeEstimulo.frame);
				m_CalculoDeEstimuloPorCariciasResultado.estimulo.ClearPartesEstimuladas();
				m_CalculoDeEstimuloPorCariciasResultado.estimulo.tipo = direccion;
				m_CalculoDeEstimuloPorCariciasResultado.estimulo.tipoDeEstimulo = tipoDeEstimulo;
				m_CalculoDeEstimuloPorCariciasResultado.estimulo.AddParteEstimulada(estimulada);
				m_CalculoDeEstimuloPorCariciasResultado.data.estimulanteParte = estimulante;
				m_CalculoDeEstimuloPorCariciasResultado.data.tag = tag;
				m_CalculoDeEstimuloPorCariciasResultado.estimulo.SetTipoDeEstimuloTactil(m_CalculoDeEstimuloPorCariciasResultado.estimulo.ObtenerTipoDeEstimuloTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, estimulante, esGolpe: false));
				return m_CalculoDeEstimuloPorCariciasResultado;
			case TipoDeEstimulo.visual:
				if (m_CalculoDeEstimuloVisualResultado == null)
				{
					m_CalculoDeEstimuloVisualResultado = new CalculoDeEstimuloVisualResultado();
					m_EstimuloVisual = new EstimuloVisual();
					m_EstimuloVisual.EstimuloSoloUsaPrioridadesFixed();
					UmbralBasico.Estado estado2 = new UmbralBasico.Estado(ForcedUpdateId.current);
					estado2.rango = UmbralBasico.RangoEstado.enRango;
					estado2.SetEstimulacionGeneradaEnFrame(1f);
					estado2.SetEstimulacionGeneradaTotal(1f);
					estado2.offsetMod = 1f;
					estado2.spotScore = SpotScore.fuera;
					estado2.spotRango = UmbralBasico.RangoEstado.sinEstimulo;
					m_CalculoDeEstimuloVisualResultado.SetEstimuloInstance(m_EstimuloVisual, null);
					m_CalculoDeEstimuloVisualResultado.data.estado = estado2;
				}
				m_CalculoDeEstimuloVisualResultado.Poblar(emociones.ObtenerEmocion(reaccion), null, TipoDeCalculoDeEstimulo.frame);
				m_CalculoDeEstimuloVisualResultado.estimulo.ClearPartesEstimuladas();
				m_CalculoDeEstimuloVisualResultado.estimulo.tipo = direccion;
				m_CalculoDeEstimuloVisualResultado.estimulo.tipoDeEstimulo = tipoDeEstimulo;
				m_CalculoDeEstimuloVisualResultado.estimulo.AddParteEstimulada(estimulada);
				m_CalculoDeEstimuloVisualResultado.data.estimulanteParte = estimulante;
				m_CalculoDeEstimuloVisualResultado.data.tag = tag;
				m_CalculoDeEstimuloVisualResultado.estimulo.SetTipoDeEstimuloVisual(estimulante.ObtenerTipoDeEstimuloVisual());
				return m_CalculoDeEstimuloVisualResultado;
			case TipoDeEstimulo.coital:
				if (m_CalculoDeEstimuloPorPenetracionHoleResultado == null)
				{
					m_CalculoDeEstimuloPorPenetracionHoleResultado = new CalculoDeEstimuloPorPenetracionHoleResultado();
					m_EstimuloPenetrante = new EstimuloPenetrante();
					m_EstimuloPenetrante.EstimuloSoloUsaPrioridadesFixed();
					UmbralBasico.Estado estado5 = new UmbralBasico.Estado(ForcedUpdateId.current);
					estado5.rango = UmbralBasico.RangoEstado.enRango;
					estado5.SetEstimulacionGeneradaEnFrame(1f);
					estado5.SetEstimulacionGeneradaTotal(1f);
					estado5.offsetMod = 1f;
					estado5.spotScore = SpotScore.fuera;
					estado5.spotRango = UmbralBasico.RangoEstado.sinEstimulo;
					m_CalculoDeEstimuloPorPenetracionHoleResultado.SetEstimuloInstance(m_EstimuloPenetrante, null);
					m_CalculoDeEstimuloPorPenetracionHoleResultado.data.penetracion = estado5;
					m_CalculoDeEstimuloPorPenetracionHoleResultado.data.apertura = estado5;
					m_CalculoDeEstimuloPorPenetracionHoleResultado.data.movimiento = estado5;
					m_CalculoDeEstimuloPorPenetracionHoleResultado.data.profundidad = estado5;
					m_CalculoDeEstimuloPorPenetracionHoleResultado.data.anchura = estado5;
					m_CalculoDeEstimuloPorPenetracionHoleResultado.data.tipo = TipoDeCalculoDeEstimulo.frame;
				}
				m_CalculoDeEstimuloPorPenetracionHoleResultado.Poblar(emociones.ObtenerEmocion(reaccion), null);
				m_CalculoDeEstimuloPorPenetracionHoleResultado.estimulo.ClearPartesEstimuladas();
				m_CalculoDeEstimuloPorPenetracionHoleResultado.estimulo.tipo = direccion;
				m_CalculoDeEstimuloPorPenetracionHoleResultado.estimulo.tipoDeEstimulo = tipoDeEstimulo;
				m_CalculoDeEstimuloPorPenetracionHoleResultado.estimulo.AddParteEstimulada(estimulada);
				m_CalculoDeEstimuloPorPenetracionHoleResultado.data.estimulanteParte = estimulante;
				m_CalculoDeEstimuloPorPenetracionHoleResultado.data.tag = tag;
				m_CalculoDeEstimuloPorPenetracionHoleResultado.estimulo.tipoDeEstimuloCoital = estimulante.ObtenerTipoDeEstimuloCoital();
				return m_CalculoDeEstimuloPorPenetracionHoleResultado;
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.peticionDesvestidura:
				if (m_CalculoDeEstimuloDesvestidoResultado == null)
				{
					m_CalculoDeEstimuloDesvestidoResultado = new CalculoDeEstimuloDesvestidoResultado();
					m_EstimuloPorDesvestir = new EstimuloPorDesvestir();
					m_EstimuloPorDesvestir.EstimuloSoloUsaPrioridadesFixed();
					UmbralBasico.Estado estado3 = new UmbralBasico.Estado(ForcedUpdateId.current);
					estado3.rango = UmbralBasico.RangoEstado.enRango;
					estado3.SetEstimulacionGeneradaEnFrame(1f);
					estado3.SetEstimulacionGeneradaTotal(1f);
					estado3.offsetMod = 1f;
					estado3.spotScore = SpotScore.fuera;
					estado3.spotRango = UmbralBasico.RangoEstado.sinEstimulo;
					m_CalculoDeEstimuloDesvestidoResultado.SetEstimuloInstance(m_EstimuloPorDesvestir, null);
					m_CalculoDeEstimuloDesvestidoResultado.data.estado = estado3;
				}
				m_CalculoDeEstimuloDesvestidoResultado.Poblar(emociones.ObtenerEmocion(reaccion), null, TipoDeCalculoDeEstimulo.frame);
				m_CalculoDeEstimuloDesvestidoResultado.estimulo.ClearPartesEstimuladas();
				m_CalculoDeEstimuloDesvestidoResultado.estimulo.tipo = direccion;
				m_CalculoDeEstimuloDesvestidoResultado.estimulo.tipoDeEstimulo = tipoDeEstimulo;
				m_CalculoDeEstimuloDesvestidoResultado.estimulo.AddParteEstimulada(estimulada);
				m_CalculoDeEstimuloDesvestidoResultado.data.estimulanteParte = estimulante;
				m_CalculoDeEstimuloDesvestidoResultado.data.tag = tag;
				return m_CalculoDeEstimuloDesvestidoResultado;
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
				if (m_CalculoDeEstimuloCambioDePoseResultado == null)
				{
					m_CalculoDeEstimuloCambioDePoseResultado = new CalculoDeEstimuloCambioDePoseResultado();
					m_EstimuloPorCambiarPose = new EstimuloPorCambiarPose();
					m_EstimuloPorCambiarPose.EstimuloSoloUsaPrioridadesFixed();
					UmbralBasico.Estado estado4 = new UmbralBasico.Estado(ForcedUpdateId.current);
					estado4.rango = UmbralBasico.RangoEstado.enRango;
					estado4.SetEstimulacionGeneradaEnFrame(1f);
					estado4.SetEstimulacionGeneradaTotal(1f);
					estado4.offsetMod = 1f;
					estado4.spotScore = SpotScore.fuera;
					estado4.spotRango = UmbralBasico.RangoEstado.sinEstimulo;
					m_CalculoDeEstimuloCambioDePoseResultado.SetEstimuloInstance(m_EstimuloPorCambiarPose, null);
					m_CalculoDeEstimuloCambioDePoseResultado.data.estado = estado4;
				}
				m_CalculoDeEstimuloCambioDePoseResultado.Poblar(emociones.ObtenerEmocion(reaccion), null, TipoDeCalculoDeEstimulo.frame);
				m_CalculoDeEstimuloCambioDePoseResultado.estimulo.ClearPartesEstimuladas();
				m_CalculoDeEstimuloCambioDePoseResultado.estimulo.tipo = direccion;
				m_CalculoDeEstimuloCambioDePoseResultado.estimulo.tipoDeEstimulo = tipoDeEstimulo;
				m_CalculoDeEstimuloCambioDePoseResultado.estimulo.AddParteEstimulada(estimulada);
				m_CalculoDeEstimuloCambioDePoseResultado.data.estimulanteParte = estimulante;
				m_CalculoDeEstimuloCambioDePoseResultado.data.tag = tag;
				return m_CalculoDeEstimuloCambioDePoseResultado;
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				if (m_CalculoDeEmocionesPorMovimientoDeBonesResultado == null)
				{
					m_CalculoDeEmocionesPorMovimientoDeBonesResultado = new CalculoDeEmocionesPorMovimientoDeBonesResultado();
					m_EstimuloPorManipulacionDeBone = new EstimuloPorManipulacionDeBone();
					m_EstimuloPorManipulacionDeBone.EstimuloSoloUsaPrioridadesFixed();
					UmbralBasico.Estado estado = new UmbralBasico.Estado(ForcedUpdateId.current);
					estado.rango = UmbralBasico.RangoEstado.enRango;
					estado.SetEstimulacionGeneradaEnFrame(1f);
					estado.SetEstimulacionGeneradaTotal(1f);
					estado.offsetMod = 1f;
					estado.spotScore = SpotScore.fuera;
					estado.spotRango = UmbralBasico.RangoEstado.sinEstimulo;
					m_CalculoDeEmocionesPorMovimientoDeBonesResultado.SetEstimuloInstance(m_EstimuloPorManipulacionDeBone, null);
					m_CalculoDeEmocionesPorMovimientoDeBonesResultado.data.estado = estado;
				}
				m_CalculoDeEmocionesPorMovimientoDeBonesResultado.Poblar(emociones.ObtenerEmocion(reaccion), null, TipoDeCalculoDeEstimulo.frame);
				m_CalculoDeEmocionesPorMovimientoDeBonesResultado.estimulo.ClearPartesEstimuladas();
				m_CalculoDeEmocionesPorMovimientoDeBonesResultado.estimulo.tipo = direccion;
				m_CalculoDeEmocionesPorMovimientoDeBonesResultado.estimulo.tipoDeEstimulo = tipoDeEstimulo;
				m_CalculoDeEmocionesPorMovimientoDeBonesResultado.estimulo.AddParteEstimulada(estimulada);
				m_CalculoDeEmocionesPorMovimientoDeBonesResultado.data.estimulanteParte = estimulante;
				m_CalculoDeEmocionesPorMovimientoDeBonesResultado.data.tag = tag;
				return m_CalculoDeEmocionesPorMovimientoDeBonesResultado;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}
	}
}
