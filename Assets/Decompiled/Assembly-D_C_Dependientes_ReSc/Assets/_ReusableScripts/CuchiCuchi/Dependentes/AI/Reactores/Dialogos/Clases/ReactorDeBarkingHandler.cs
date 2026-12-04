using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Lang;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.Textos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos.Clases
{
	[Serializable]
	public class ReactorDeBarkingHandler
	{
		public delegate void LoadDialogosHandler(out object productor, List<DialogoInfo> resultados, ICalculoDeEstimulo calculo, Localizacion cultura, object lastProductor, ReactorDeBarkingHandler handler);

		public delegate bool DialogosEsValidoHandler(object productor, DialogoInfo dialogo, ICalculoDeEstimulo calculo, Localizacion cultura, ReactorDeBarkingHandler handler);

		public delegate bool DialogosElegidoHandler(object productor, DialogoInfo dialogo, ICalculoDeEstimulo calculo, Localizacion cultura, ReactorDeBarkingHandler handler);

		[Serializable]
		public class Config
		{
			public bool puedePonerEnCola;

			[Range(0f, 10f)]
			public float verbosidadMod = 1f;

			public float tiempoParaBorrarMemoriaV3 = 240f;

			[Range(0f, 20f)]
			public int memoriaCountV3 = 5;
		}

		public static class ModSegunPersonalidad
		{
			public static float ValueDeHumanTraitScore(HumanTraitScore score, float range = 0.32f)
			{
				return score switch
				{
					HumanTraitScore.normal => 1f, 
					HumanTraitScore.alto => 1f + range * 0.5f, 
					HumanTraitScore.muyAlto => 1f + range, 
					HumanTraitScore.bajo => 1f / (1f + range * 0.5f), 
					HumanTraitScore.muyBajo => 1f / (1f + range), 
					_ => throw new ArgumentOutOfRangeException(score.ToString()), 
				};
			}

			public static float ValueDePersonalidadRasgoDefaultOne(float rasgoWeigth, float range = 0.32f)
			{
				return Mathf.Lerp(1f, 1f + range, rasgoWeigth);
			}

			public static float ValueDePersonalidadRasgoFullRange(float rasgoWeigth, float range = 0.32f)
			{
				return MathfExtension.LerpConMedio(1f / (1f + range), 1f, 1f + range, rasgoWeigth);
			}

			public static float ValueDePersonalidadRasgoDefaultOne(float rasgoWeigthA, float rasgoWeigthB, float range = 0.32f)
			{
				return ValueDePersonalidadRasgoDefaultOne((rasgoWeigthA + rasgoWeigthB) / 2f, range);
			}

			public static float ValueDePersonalidadRasgoFullRange(float rasgoWeigthA, float rasgoWeigthB, float range = 0.32f)
			{
				return ValueDePersonalidadRasgoFullRange((rasgoWeigthA + rasgoWeigthB) / 2f, range);
			}

			public static float ObtenerModificador(HumanTraitScore vervosidadScore, float range = 0.32f)
			{
				return ValueDeHumanTraitScore(vervosidadScore, range);
			}

			public static float ObtenerModificador(ReaccionHumana reaccion, HumanTraitScore vervosidadNegativaScore, HumanTraitScore vervosidadPositivaScore)
			{
				if (reaccion.EsPositiva())
				{
					return ValueDeHumanTraitScore(vervosidadPositivaScore);
				}
				return ValueDeHumanTraitScore(vervosidadNegativaScore);
			}

			public static float ObtenerModificador(ReaccionHumana reaccion, float rasgoWeigthNegativo, float rasgoWeigthPositivo)
			{
				if (reaccion.EsPositiva())
				{
					return ValueDePersonalidadRasgoDefaultOne(rasgoWeigthPositivo);
				}
				return ValueDePersonalidadRasgoDefaultOne(rasgoWeigthNegativo);
			}

			public static float ObtenerModificadorPrivacidad(ParteDelCuerpoHumano parte, Personalidad personalidad, TipoDeEstimulo tipo, HumanTraitScore vervosidadPrivadaScore, HumanTraitScore vervosidadPublicaScore)
			{
				if (personalidad.EsPrivada(parte, tipo))
				{
					return ValueDeHumanTraitScore(vervosidadPrivadaScore);
				}
				return ValueDeHumanTraitScore(vervosidadPublicaScore);
			}

			public static float ObtenerModificadorPrivacidad(ParteDelCuerpoHumano parte, Personalidad personalidad, TipoDeEstimulo tipo, float rasgoWeigthPrivada, float rasgoWeigthPublica)
			{
				if (personalidad.EsPrivada(parte, tipo))
				{
					return ValueDePersonalidadRasgoDefaultOne(rasgoWeigthPrivada);
				}
				return ValueDePersonalidadRasgoDefaultOne(rasgoWeigthPublica);
			}

			public static float ObtenerModificadorPrivacidad(ParteQuePuedeEstimular parte, HumanTraitScore vervosidadPrivadaScore, HumanTraitScore vervosidadPublicaScore)
			{
				if (parte.EsPrivada())
				{
					return ValueDeHumanTraitScore(vervosidadPrivadaScore);
				}
				return ValueDeHumanTraitScore(vervosidadPublicaScore);
			}

			public static float ObtenerModificadorPrivacidad(ParteQuePuedeEstimular parte, float rasgoWeigthPrivada, float rasgoWeigthPublica)
			{
				if (parte.EsPrivada())
				{
					return ValueDePersonalidadRasgoDefaultOne(rasgoWeigthPrivada);
				}
				return ValueDePersonalidadRasgoDefaultOne(rasgoWeigthPublica);
			}

			public static float ObtenerModificadorNaturalidad(ParteDelCuerpoHumano parte, HumanTraitScore vervosidadNoNaturalScore, HumanTraitScore vervosidadNaturalScore)
			{
				if (parte.EsNoNaturalSocialmenteCoital())
				{
					return ValueDeHumanTraitScore(vervosidadNoNaturalScore);
				}
				return ValueDeHumanTraitScore(vervosidadNaturalScore);
			}

			public static float ObtenerModificadorNaturalidad(ParteDelCuerpoHumano parte, float rasgoWeigthNoNatural, float rasgoWeigthNatural)
			{
				if (parte.EsNoNaturalSocialmenteCoital())
				{
					return ValueDePersonalidadRasgoDefaultOne(rasgoWeigthNoNatural);
				}
				return ValueDePersonalidadRasgoDefaultOne(rasgoWeigthNatural);
			}
		}

		public bool debugLog;

		public Config config = new Config();

		private IControlladorDeBark m_controller;

		private Personalidad m_personalidad;

		private LoadDialogosHandler m_dialogosLoader;

		private DialogosEsValidoHandler m_validador;

		private DialogosElegidoHandler m_elegido;

		[ReadOnlyUI]
		[SerializeField]
		private DialogoInfo m_last;

		private Queue<DialogoInfo> m_anteriores = new Queue<DialogoInfo>();

		[NonSerialized]
		private float m_ultimaReaccionTiempo;

		private List<DialogoInfo> m_tempDeResultado = new List<DialogoInfo>();

		public float verbosidadModTotal => config.verbosidadMod * Singleton<ConfiguracionGeneral>.instance.barkingVerbosidadMod;

		public IControlladorDeBark controller => m_controller;

		public Personalidad personalidad => m_personalidad;

		public DialogoInfo last => m_last;

		public float tiempoDesdeLaUltimaReaccion => Time.time - m_ultimaReaccionTiempo;

		public void Init(IControlladorDeBark controller, Personalidad personalidad, LoadDialogosHandler dialogosLoader, DialogosEsValidoHandler validador, DialogosElegidoHandler elegido)
		{
			if (dialogosLoader == null)
			{
				throw new ArgumentNullException("dialogosLoader", "dialogosLoader null reference.");
			}
			if (personalidad == null)
			{
				throw new ArgumentNullException("personalidad", "personalidad null reference.");
			}
			if (controller == null)
			{
				throw new ArgumentNullException("controller", "controller null reference.");
			}
			if (validador == null)
			{
				throw new ArgumentNullException("validador", "validador null reference.");
			}
			if (elegido == null)
			{
				throw new ArgumentNullException("elejido", "elejido null reference.");
			}
			m_controller = controller;
			m_personalidad = personalidad;
			m_dialogosLoader = dialogosLoader;
			m_validador = validador;
			m_elegido = elegido;
		}

		public string ObtenerTextoDeCalculo(ICalculoDeEstimulo calculo, ObtenerDialogosUtil util, int intensidad, out string localized)
		{
			localized = null;
			if (tiempoDesdeLaUltimaReaccion > config.tiempoParaBorrarMemoriaV3)
			{
				m_anteriores.Clear();
				m_last = null;
			}
			try
			{
				Localizacion id = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id;
				object productor = null;
				DialogoInfo a_usar = null;
				for (int i = 0; i < 5; i++)
				{
					ObtenerAUsar(id, calculo, m_dialogosLoader, m_validador, out a_usar, ref productor, m_tempDeResultado, m_anteriores, this, debugLog);
					if (a_usar != null)
					{
						break;
					}
				}
				bool flag = true;
				if (a_usar == null)
				{
					if (debugLog)
					{
						Debug.Log("Ningun dialogo seleccionado para calculo. Productor " + (productor as UnityEngine.Object).name + "\n" + JsonUtility.ToJson(calculo, prettyPrint: true), m_validador.Target as UnityEngine.Object);
					}
					return null;
				}
				if (!m_elegido(productor, a_usar, calculo, id, this))
				{
					m_last = a_usar;
					AddLastToMemory();
					if (debugLog)
					{
						Debug.Log("Dialogo seleccionado no es valido. Productor " + (productor as UnityEngine.Object).name + "\n" + JsonUtility.ToJson(a_usar, prettyPrint: true), m_validador.Target as UnityEngine.Object);
					}
					return null;
				}
				string text = ObtenerTextoDeDialogo(a_usar, util, calculo, intensidad, out localized);
				if (!string.IsNullOrWhiteSpace(text))
				{
					m_last = a_usar;
					AddLastToMemory();
					return text;
				}
				if (debugLog)
				{
					Debug.Log("texto de dialogo seleccionado no es valido" + ((text == null) ? "NULL" : text) + ". Productor " + (productor as UnityEngine.Object).name, m_validador.Target as UnityEngine.Object);
				}
				return null;
			}
			finally
			{
				m_tempDeResultado.Clear();
			}
		}

		private static void ObtenerAUsar(Localizacion local, ICalculoDeEstimulo calculo, LoadDialogosHandler m_dialogosLoader, DialogosEsValidoHandler m_validador, out DialogoInfo a_usar, ref object productor, List<DialogoInfo> m_tempDeResultado, Queue<DialogoInfo> m_anteriores, ReactorDeBarkingHandler handler, bool debugLog)
		{
			a_usar = null;
			m_dialogosLoader(out productor, m_tempDeResultado, calculo, local, productor, handler);
			if (m_tempDeResultado.Count == 0)
			{
				if (debugLog)
				{
					Debug.Log("Ningun dialogo encontrado para calculo. Productor " + (productor as UnityEngine.Object).name + "\n" + JsonUtility.ToJson(calculo, prettyPrint: true), m_validador.Target as UnityEngine.Object);
				}
				return;
			}
			if (m_anteriores.Count > 0)
			{
				for (int i = 0; i < m_tempDeResultado.Count; i++)
				{
					DialogoInfo dialogoInfo = m_tempDeResultado[i];
					if (!m_anteriores.Contains(dialogoInfo) && m_validador(productor, dialogoInfo, calculo, local, handler))
					{
						a_usar = m_tempDeResultado[i];
						break;
					}
				}
			}
			int num = 0;
			while (a_usar == null && num < 10 && m_tempDeResultado.Count > 0)
			{
				try
				{
					a_usar = m_tempDeResultado.RandomItem();
					if (!m_validador(productor, a_usar, calculo, local, handler))
					{
						m_tempDeResultado.Remove(a_usar);
						a_usar = null;
					}
				}
				finally
				{
					num++;
				}
			}
		}

		public bool ReaccionarCalculoDelayed(ICalculoDeEstimulo calculo, ObtenerDialogosUtil util, int intensidad, int prioridad, float delay, bool forzarPuedePonerEnCola, float duracionMod)
		{
			bool puedePonerEnCola = config.puedePonerEnCola || forzarPuedePonerEnCola;
			if (!controller.PuedeMostrarBark(prioridad, ControllerPrioridadConfig.prioridad, ref puedePonerEnCola))
			{
				if (debugLog)
				{
					Debug.Log("ReaccionarCalculoDelayed-> controllador no puede mostrar bark (delayed)", m_validador.Target as UnityEngine.Object);
				}
				return false;
			}
			string localized;
			string text = ObtenerTextoDeCalculo(calculo, util, intensidad, out localized);
			float num = (1f / verbosidadModTotal).OutPow(2f);
			if (text != null && m_controller.DelayedBark<object>(delay, null, null, text, prioridad, ControllerPrioridadConfig.prioridad, vocalizar: true, localized, num * duracionMod, num))
			{
				m_ultimaReaccionTiempo = Time.time;
				return true;
			}
			if (debugLog)
			{
				Debug.Log(("ReaccionarCalculoDelayed-> controllador hizo bark. test: " + text == null) ? "NULL" : (text + "  (delayed)"), m_validador.Target as UnityEngine.Object);
			}
			return false;
		}

		public bool ReaccionarCalculo(ICalculoDeEstimulo calculo, ObtenerDialogosUtil util, int intensidad, int prioridad, float duracionMod)
		{
			bool puedePonerEnCola = config.puedePonerEnCola;
			if (!controller.PuedeMostrarBark(prioridad, ControllerPrioridadConfig.prioridad, ref puedePonerEnCola))
			{
				if (debugLog)
				{
					Debug.Log("ReaccionarCalculoDelayed-> controllador no puede mostrar bark", m_validador.Target as UnityEngine.Object);
				}
				return false;
			}
			string localized;
			string text = ObtenerTextoDeCalculo(calculo, util, intensidad, out localized);
			float num = (1f / verbosidadModTotal).OutPow(3f);
			if (text != null && m_controller.Bark(text, vocalizar: true, localized, prioridad, ControllerPrioridadConfig.prioridad, num * duracionMod, num))
			{
				m_ultimaReaccionTiempo = Time.time;
				return true;
			}
			if (debugLog)
			{
				Debug.Log(("ReaccionarCalculoDelayed-> controllador hizo bark. test: " + text == null) ? "NULL" : text, m_validador.Target as UnityEngine.Object);
			}
			return false;
		}

		private void AddLastToMemory()
		{
			if (m_last != null)
			{
				if (!m_anteriores.Contains(m_last))
				{
					m_anteriores.Enqueue(m_last);
				}
				while (m_anteriores.Count > config.memoriaCountV3)
				{
					m_anteriores.Dequeue();
				}
			}
		}

		private string ObtenerTextoDeDialogo(DialogoInfo dialogoInfo, ObtenerDialogosUtil util, ICalculoDeEstimulo calculo, int intensidad, out string localized)
		{
			localized = null;
			bool flag = Singleton<DiccionarioDeSinonimos>.IsInScene && Singleton<DiccionarioDeSinonimos>.instance.EsMutable(dialogoInfo);
			RestriccionDeEdad restriccionDeEdad = m_personalidad.ObtenerRestriccion();
			Sexo sexo = Sexo.noDefinido;
			string result = ((!flag) ? dialogoInfo.NoMutado(calculo.ObtenerDireccionParaDialogosV2(), Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id) : dialogoInfo.Mutado(Singleton<DiccionarioDeSinonimos>.instance.mutadorConRestriccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id, restriccionDeEdad, calculo.ObtenerDireccionParaDialogosV2(), sexo));
			if (Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.displayId != DisplayLocalizacion.US && calculo is ICalculoDeInteracionEstimulante)
			{
				int num = (int)m_personalidad.ObtenerTipoDeRespuestaSegunPersonalidadYEmociones();
				int num2 = -1;
				int emocion = -1;
				int num3 = -1;
				if (dialogoInfo is DialogoInfoGenerico)
				{
					DialogoInfoGenerico dialogoInfoGenerico = (DialogoInfoGenerico)dialogoInfo;
					if (!dialogoInfoGenerico.Contiene(TipoDePalabraGenerica.intensidadAdjetivo) && !dialogoInfoGenerico.Contiene(TipoDePalabraGenerica.intensidadAdverbio))
					{
						intensidad = 0;
					}
					if (ObtenerDialogosUtil.EsEmocion(dialogoInfoGenerico))
					{
						emocion = (int)calculo.emocion.reaccion;
					}
				}
				ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante = (ICalculoDeInteracionEstimulante)calculo;
				num2 = (int)ReactorSegundario.PartePrincipalEstimulada(calculoDeInteracionEstimulante, usarInvertido: false);
				InteracionEstimulanteBasica interacionEstimulanteBasica = calculoDeInteracionEstimulante?.estimuloBasico;
				InteracionEstimulanteBasica interacionEstimulanteBasica2 = ((!util.haciendoloEllaMisma || interacionEstimulanteBasica == null || !interacionEstimulanteBasica.tieneCopiaInvertida) ? interacionEstimulanteBasica : calculoDeInteracionEstimulante?.estimuloInvertidoBasico);
				num3 = (int)interacionEstimulanteBasica2.tipo;
				int tipoSegundarioKey = util.GetTipoSegundarioKey(calculo);
				int estimulante = util.ObtenerEstimulanteID(calculo);
				SMAGenericTranslationKey keyOriginal = new SMAGenericTranslationKey(tipoSegundarioKey, Convert.ToInt32(util.haciendoloEllaMisma), emocion, Convert.ToInt32(calculo.emocion.reaccion.EsPositiva()), estimulante, num2, num3, intensidad, num, (int)(flag ? restriccionDeEdad : ((RestriccionDeEdad)(-1))), (int)(flag ? sexo : ((Sexo)(-1))));
				localized = TryObtenerTextoLocalizadoDeDialog(dialogoInfo, interacionEstimulanteBasica2, ref keyOriginal);
			}
			return result;
		}

		private string TryObtenerTextoLocalizadoDeDialog(DialogoInfo dialogoInfo, InteracionEstimulanteBasica currentEstimulo, ref SMAGenericTranslationKey keyOriginal)
		{
			string text = "NULL";
			if (!string.IsNullOrWhiteSpace(dialogoInfo.ownerName))
			{
				text = dialogoInfo.ownerName;
			}
			TipoDeEstimulo tipoDeEstimulo = currentEstimulo.tipoDeEstimulo;
			string text2 = Singleton<BarkSystemLocalization>.instance.GetTextLocalized(text, tipoDeEstimulo, keyOriginal);
			if (string.IsNullOrWhiteSpace(text2))
			{
				text2 = TryObtenerTextoLocalizadoDeDialogAlterativos(text, tipoDeEstimulo, keyOriginal);
				if (string.IsNullOrWhiteSpace(text2))
				{
					string[] obj = new string[27]
					{
						"SMAGenericTranslationKey\nMap: ",
						dialogoInfo.ownerName,
						"\nFrase: ",
						text,
						"\ntipo de inter: ",
						tipoDeEstimulo.ToString(),
						"\n",
						$"SubTipo: {keyOriginal.SubTipo}\n",
						$"EsAutoInter: {keyOriginal.EsAutoInter != 0}\n",
						"Emocion: ",
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					object obj2;
					if (keyOriginal.Emocion != -1)
					{
						ReaccionHumana emocion = (ReaccionHumana)keyOriginal.Emocion;
						obj2 = emocion.ToString();
					}
					else
					{
						obj2 = "-1";
					}
					obj[10] = (string)obj2;
					obj[11] = "\n";
					obj[12] = $"EmocionPositiva: {keyOriginal.EmocionPositiva != 0}\n";
					obj[13] = "Estimulante: ";
					object obj3;
					if (keyOriginal.Estimulante != -1)
					{
						ParteQuePuedeEstimular estimulante = (ParteQuePuedeEstimular)keyOriginal.Estimulante;
						obj3 = estimulante.ToString();
					}
					else
					{
						obj3 = "-1";
					}
					obj[14] = (string)obj3;
					obj[15] = "\nEstimulada: ";
					object obj4;
					if (keyOriginal.Estimulada != -1)
					{
						ParteDelCuerpoHumano estimulada = (ParteDelCuerpoHumano)keyOriginal.Estimulada;
						obj4 = estimulada.ToString();
					}
					else
					{
						obj4 = "-1";
					}
					obj[16] = (string)obj4;
					obj[17] = "\nDireccion: ";
					object obj5;
					if (keyOriginal.Direccion != -1)
					{
						DireccionDeEstimulo direccion = (DireccionDeEstimulo)keyOriginal.Direccion;
						obj5 = direccion.ToString();
					}
					else
					{
						obj5 = "-1";
					}
					obj[18] = (string)obj5;
					obj[19] = "\n";
					obj[20] = $"Intensidad: {(TipoDeIntensidad)keyOriginal.Intensidad}\n";
					obj[21] = "Personalidad: ";
					object obj6;
					if (keyOriginal.Personalidad != -1)
					{
						Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)keyOriginal.Personalidad;
						obj6 = tipoDeRespuestaDeDialogoDeHeroina.ToString();
					}
					else
					{
						obj6 = "-1";
					}
					obj[22] = (string)obj6;
					obj[23] = "\nRestriccionDeEdad: ";
					object obj7;
					if (keyOriginal.RestriccionDeEdad != -1)
					{
						RestriccionDeEdad restriccionDeEdad = (RestriccionDeEdad)keyOriginal.RestriccionDeEdad;
						obj7 = restriccionDeEdad.ToString();
					}
					else
					{
						obj7 = "-1";
					}
					obj[24] = (string)obj7;
					obj[25] = "\nSexo: ";
					object obj8;
					if (keyOriginal.Sexo != -1)
					{
						Sexo sexo = (Sexo)keyOriginal.Sexo;
						obj8 = sexo.ToString();
					}
					else
					{
						obj8 = "-1";
					}
					obj[26] = (string)obj8;
					Debug.LogError(string.Concat(obj));
				}
			}
			return text2;
		}

		private string TryObtenerTextoLocalizadoDeDialogAlterativos(string frase, TipoDeEstimulo tipoDeEstimulo, SMAGenericTranslationKey keyOriginal)
		{
			string empty = string.Empty;
			keyOriginal.Sexo = -1;
			keyOriginal.RestriccionDeEdad = -1;
			empty = Singleton<BarkSystemLocalization>.instance.GetTextLocalized(frase, tipoDeEstimulo, keyOriginal);
			if (!string.IsNullOrWhiteSpace(empty))
			{
				if (Application.isEditor)
				{
					Debug.LogError("dialogo localizado encontrado solo despues de quitar sexo y restriccion de edad");
				}
				return empty;
			}
			keyOriginal.Personalidad = 0;
			empty = Singleton<BarkSystemLocalization>.instance.GetTextLocalized(frase, tipoDeEstimulo, keyOriginal);
			if (!string.IsNullOrWhiteSpace(empty))
			{
				if (Application.isEditor)
				{
					Debug.LogError("dialogo localizado encontrado solo despues de quitar sexo y restriccion de edad y personalidad a amable");
				}
				return empty;
			}
			keyOriginal.Sexo = 0;
			keyOriginal.RestriccionDeEdad = 0;
			empty = Singleton<BarkSystemLocalization>.instance.GetTextLocalized(frase, tipoDeEstimulo, keyOriginal);
			if (!string.IsNullOrWhiteSpace(empty))
			{
				if (Application.isEditor)
				{
					Debug.LogError("dialogo localizado encontrado solo despues de dejar sexo en no definido y restriccion de edad a none y personalidad a amable");
				}
				return empty;
			}
			return empty;
		}

		public float ModificadorSegunVerbosidad()
		{
			return verbosidadModTotal;
		}

		public float ModificadorSegunPersonalidad()
		{
			return ModSegunPersonalidad.ValueDePersonalidadRasgoDefaultOne(personalidad.extroversion, 0.25f);
		}

		public float ModificadorSegunPersonalidadReaccion(ICalculoDeEstimulo calculo)
		{
			return ModSegunPersonalidad.ObtenerModificador(calculo.emocion.reaccion, personalidad.iRespeto, personalidad.amabilidadPorPersonalidad);
		}

		public float ModificadorSegunPersonalidadPrivacidadPropia(ICalculoDeInteracionEstimulante calculo)
		{
			return ModSegunPersonalidad.ObtenerModificadorPrivacidad(ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false), personalidad, calculo.estimuloBasico.tipoDeEstimulo, personalidad.exhibicionismo, personalidad.extroversion);
		}

		public float ModificadorSegunPersonalidadPrivacidadOther(ICalculoDeEstimuloDeParteEstimulante calculo)
		{
			return ModSegunPersonalidad.ObtenerModificadorPrivacidad(calculo.estimulanteParte, personalidad.exhibicionismo, personalidad.extroversion);
		}

		public float ModificadorSegunPersonalidadNaturalidad(ICalculoDeInteracionEstimulante calculo)
		{
			return ModSegunPersonalidad.ObtenerModificadorNaturalidad(ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false), personalidad.perverticidad, personalidad.exhibicionismo);
		}

		public float ModificadorTotal(ICalculoDeEstimulo calculo = null)
		{
			float num = ModificadorSegunVerbosidad();
			num *= ModificadorSegunPersonalidad();
			if (calculo != null)
			{
				num *= ModificadorSegunPersonalidadReaccion(calculo);
				ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante = calculo as ICalculoDeInteracionEstimulante;
				ICalculoDeEstimuloDeParteEstimulante calculoDeEstimuloDeParteEstimulante = calculo as ICalculoDeEstimuloDeParteEstimulante;
				if (calculoDeInteracionEstimulante != null)
				{
					num *= ModificadorSegunPersonalidadPrivacidadPropia(calculoDeInteracionEstimulante);
					num *= ModificadorSegunPersonalidadNaturalidad(calculoDeInteracionEstimulante);
				}
				if (calculoDeEstimuloDeParteEstimulante != null)
				{
					num *= ModificadorSegunPersonalidadPrivacidadOther(calculoDeEstimuloDeParteEstimulante);
				}
			}
			return num;
		}
	}
}
