using System;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos
{
	[Serializable]
	public sealed class ObtenerDialogosUtil
	{
		public enum Resultado
		{
			exito = 0,
			redundante = 1,
			contextoErrado = 4,
			noExisteDialogo = 2,
			noExisteDialogoTipoDeRespuesta = 5,
			error = 3
		}

		public bool flagClearIgnoreList;

		public ListaDeTipoDePalabraGenerica ignorarPalabraGenericas = new ListaDeTipoDePalabraGenerica();

		private Dictionary<object, ListaDeTipoDePalabraGenerica> m_ignorarPalabraGenericasDeProductor = new Dictionary<object, ListaDeTipoDePalabraGenerica>();

		private IFemaleCharacterIdleable m_IFemaleCharacterIdleable;

		[NonSerialized]
		public bool forcedEnAutoInteraccion;

		[NonSerialized]
		public UnityEngine.Object contexto;

		public bool haciendoloEllaMisma
		{
			get
			{
				if (!forcedEnAutoInteraccion)
				{
					if (m_IFemaleCharacterIdleable != null)
					{
						return m_IFemaleCharacterIdleable.enAutoInteraccion;
					}
					return false;
				}
				return true;
			}
		}

		public ObtenerDialogosUtil()
		{
		}

		public ObtenerDialogosUtil(ICharacter owner)
		{
			m_IFemaleCharacterIdleable = owner.GetComponentEnRoot<IFemaleCharacterIdleable>();
		}

		public ObtenerDialogosUtil(ICharacter owner, UnityEngine.Object contexto)
		{
			ReInit(owner, contexto);
		}

		public void ReInit(ICharacter owner, UnityEngine.Object contexto)
		{
			this.contexto = contexto;
			m_IFemaleCharacterIdleable = owner?.GetComponentEnRoot<IFemaleCharacterIdleable>();
		}

		public void AddIgnoracionDeProducor(object productorDelDialogo, TipoDePalabraGenerica palabra)
		{
			if (productorDelDialogo == null)
			{
				throw new ArgumentNullException("productorDelDialogo", "productorDelDialogo null reference.");
			}
			ListaDeTipoDePalabraGenerica valueNotNull = m_ignorarPalabraGenericasDeProductor.GetValueNotNull(productorDelDialogo);
			if (!valueNotNull.Contains(palabra))
			{
				valueNotNull.Add(palabra);
			}
		}

		public bool DialogoGenericoSePuedeActualizar(object productorDelDialogo, DialogoInfoGenerico dialogoInfo, ICalculoDeEstimulo calculo, int? intensidad, bool ignorarRedundancia, bool ignorarContextoErrado)
		{
			Resultado resultado = Resultado.exito;
			bool estaHaciendoloEllaMisma;
			return dialogoGenericoSePuedeActualizar(ref resultado, out estaHaciendoloEllaMisma, productorDelDialogo, dialogoInfo, calculo, intensidad, ignorarRedundancia, ignorarContextoErrado);
		}

		private bool dialogoGenericoSePuedeActualizar(ref Resultado resultado, out bool estaHaciendoloEllaMisma, object productorDelDialogo, DialogoInfoGenerico dialogoInfo, ICalculoDeEstimulo calculo, int? intensidad, bool ignorarRedundancia, bool ignorarContextoErrado, bool ignorarFallos = false)
		{
			if (flagClearIgnoreList)
			{
				m_ignorarPalabraGenericasDeProductor.Clear();
				flagClearIgnoreList = false;
			}
			estaHaciendoloEllaMisma = false;
			if (calculo == null)
			{
				return false;
			}
			if (dialogoInfo == null)
			{
				return false;
			}
			estaHaciendoloEllaMisma = forcedEnAutoInteraccion || (m_IFemaleCharacterIdleable != null && m_IFemaleCharacterIdleable.enAutoInteraccion);
			if (estaHaciendoloEllaMisma && !(calculo as ICalculoDeInteracionEstimulante).EstimuloInvertidoEsValido())
			{
				return false;
			}
			if (!ignorarRedundancia && EsRedundante(calculo, dialogoInfo, estaHaciendoloEllaMisma))
			{
				resultado = Resultado.redundante;
				return false;
			}
			if (!ignorarContextoErrado && EsContextoErrado(calculo, dialogoInfo, intensidad, estaHaciendoloEllaMisma, !ignorarFallos))
			{
				resultado = Resultado.contextoErrado;
				return false;
			}
			if (ignorarPalabraGenericas.Count > 0 && dialogoInfo.ContieneAlguna(ignorarPalabraGenericas))
			{
				return false;
			}
			if (m_ignorarPalabraGenericasDeProductor.Count > 0 && productorDelDialogo != null && m_ignorarPalabraGenericasDeProductor.TryGetValue(productorDelDialogo, out var value) && value.Count > 0 && dialogoInfo.ContieneAlguna(value))
			{
				return false;
			}
			return Singleton<PalabrasDeDialogosGenericos>.IsInScene;
		}

		public int GetTipoSegundarioKey(ICalculoDeEstimulo calculo)
		{
			bool flag = haciendoloEllaMisma;
			int result = 0;
			if (calculo is ICalculoDeEstimuloTactil calculoDeEstimuloTactil)
			{
				if (!flag || !calculoDeEstimuloTactil.estimulo.tieneCopiaInvertida || calculoDeEstimuloTactil.estimuloInvertido.tipoDeEstimuloTactilInvertido == TipoDeEstimuloTactilInvertido.None)
				{
					TipoDeEstimuloTactil tipoDeEstimuloTactil = calculoDeEstimuloTactil.estimulo.tipoDeEstimuloTactil;
					result = (((tipoDeEstimuloTactil != TipoDeEstimuloTactil.derramamientoDentro && tipoDeEstimuloTactil != TipoDeEstimuloTactil.derramamientoSobre) || !(calculoDeEstimuloTactil.estimulo is EstimuloTactilDeSemen)) ? ((int)tipoDeEstimuloTactil) : ((int)((EstimuloTactilDeSemen)calculoDeEstimuloTactil.estimulo).tipoDeEstimuloTactilDerramante));
				}
				else
				{
					result = (int)calculoDeEstimuloTactil.estimuloInvertido.tipoDeEstimuloTactilInvertido;
				}
			}
			if (calculo is ICalculoDeEstimuloCoitalHole calculoDeEstimuloCoitalHole)
			{
				result = 0;
				if (!flag || !calculoDeEstimuloCoitalHole.estimulo.tieneCopiaInvertida)
				{
					if (calculoDeEstimuloCoitalHole.estimulo.tipoDeEstimuloCoital == TipoDeEstimuloCoital.conDedo)
					{
						result = (int)calculoDeEstimuloCoitalHole.estimulo.tipoDeEstimuloCoital;
					}
					else if (calculoDeEstimuloCoitalHole.estimulo.tipoDeEstimuloCoital == TipoDeEstimuloCoital.otros)
					{
						TipoDeEstimuloCoitalConPenes tipoDeEstimuloCoitalConPenes = calculoDeEstimuloCoitalHole.estimulo.tipoDeEstimuloCoitalConPenes;
						result = (int)((tipoDeEstimuloCoitalConPenes == TipoDeEstimuloCoitalConPenes.explorar || tipoDeEstimuloCoitalConPenes == TipoDeEstimuloCoitalConPenes.aplicar) ? calculoDeEstimuloCoitalHole.estimulo.tipoDeEstimuloCoitalConPenes : TipoDeEstimuloCoitalConPenes.None);
					}
				}
			}
			if (calculo is ICalculoDeEstimuloVisual calculoDeEstimuloVisual)
			{
				result = (int)calculoDeEstimuloVisual.estimulo.tipoDeEstimuloVisual;
			}
			return result;
		}

		public (Resultado, TipoDePalabraGenerica) ActualizarDialogoGenerico(object productor, DialogoInfoGenerico dialogoInfo, ICalculoDeEstimulo calculo, DialogoInfo anteriorUsado, int? intensidad, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, bool ignorarFallos = false)
		{
			bool flag = haciendoloEllaMisma;
			ICalculoDeInteracionEstimulante calculoDeInteracionEstimulante = calculo as ICalculoDeInteracionEstimulante;
			bool flag2 = !calculo.emocion.reaccion.EsPositiva();
			PalabrasDeDialogosGenericos.CompatibilidadConPartes compatibilidad = PalabrasDeDialogosGenericos.GetCompatibilidad(dialogoInfo);
			PalabrasDeDialogosGenericos.DialogosDeLocal dialogosDeLocal = Singleton<PalabrasDeDialogosGenericos>.instance.DialogosDeCurrentLocal();
			Localizacion id = Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id;
			int tipoSegundarioKey = GetTipoSegundarioKey(calculo);
			ICalculoDeInteracionEstimulanteDeParteEstimulante calculo2 = calculo as ICalculoDeInteracionEstimulanteDeParteEstimulante;
			InteracionEstimulanteBasica interacionEstimulanteBasica = calculoDeInteracionEstimulante?.estimuloBasico;
			InteracionEstimulanteBasica interacionEstimulanteBasica2 = ((!flag || interacionEstimulanteBasica == null || !interacionEstimulanteBasica.tieneCopiaInvertida) ? interacionEstimulanteBasica : calculoDeInteracionEstimulante?.estimuloInvertidoBasico);
			DialogoInfoGenerico.SeccionGenerica lastPronombre = null;
			DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = null;
			DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo2 = null;
			DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo3 = null;
			DialogoInfoGenerico.SeccionGenerica seccionGenerica = null;
			dialogoInfoParteDelCuerpo2 = (dialogoInfo.Contiene(TipoDePalabraGenerica.cosaOther) ? ObtenerDialogosDeParteEstimulante(calculo, flag) : null);
			dialogoInfoParteDelCuerpo3 = (dialogoInfo.Contiene(TipoDePalabraGenerica.cosaPropia) ? ObtenerDialogosDeParteEstumulada(calculo, flag) : null);
			for (int i = 0; i < dialogoInfo.secciones.Count; i++)
			{
				if (!(dialogoInfo.secciones[i] is DialogoInfoGenerico.SeccionGenerica seccionGenerica2))
				{
					continue;
				}
				if (!seccionGenerica2.EsParaLocal(id) || !seccionGenerica2.EsParanNegativoOPositivo(flag2))
				{
					seccionGenerica2.Actualizar(null);
					continue;
				}
				DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos> diccionaryEnum = null;
				ListaDeDialogos value = null;
				DialogoInfo dialogoInfo2 = null;
				DialogoInfo dialogoInfo3 = null;
				try
				{
					switch (seccionGenerica2.tipoGenerico)
					{
					case TipoDePalabraGenerica.None:
						break;
					case TipoDePalabraGenerica.enCosaPropiaAuto:
					{
						TipoDePalabraGenerica tipoDePalabraGenerica = ObtenerEnCosaPropiaAuto(calculo2);
						if (tipoDePalabraGenerica > TipoDePalabraGenerica.None && dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(tipoDePalabraGenerica))
						{
							diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[tipoDePalabraGenerica];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					}
					case TipoDePalabraGenerica.enAccionAuto:
					{
						TipoDePalabraGenerica tipoDePalabraGenerica2 = ObtenerEnAccionAuto(calculo2);
						if (tipoDePalabraGenerica2 > TipoDePalabraGenerica.None && dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(tipoDePalabraGenerica2))
						{
							diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[tipoDePalabraGenerica2];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					}
					case TipoDePalabraGenerica.mi:
					case TipoDePalabraGenerica.miPlural:
					{
						TipoDePalabraGenerica tipoGenerico2 = seccionGenerica2.tipoGenerico;
						ListaDeDialogos value3 = null;
						lastPronombre = seccionGenerica2;
						if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(tipoGenerico2))
						{
							diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[tipoGenerico2];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value3);
						}
						if (value3 != null)
						{
							dialogoInfo2 = value3.Obtener();
						}
						if (dialogoInfo3 != null)
						{
							DialogoInfo dialogoInfo4 = dialogoInfo3;
							dialogoInfo3 = dialogoInfo2;
							dialogoInfo2 = dialogoInfo4;
						}
						goto IL_0d7a;
					}
					case TipoDePalabraGenerica.tuyo:
					case TipoDePalabraGenerica.tuyoPlural:
					{
						TipoDePalabraGenerica tipoGenerico = seccionGenerica2.tipoGenerico;
						ListaDeDialogos value2 = null;
						lastPronombre = seccionGenerica2;
						if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(tipoGenerico))
						{
							diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[tipoGenerico];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value2);
						}
						if (value2 != null)
						{
							dialogoInfo2 = value2.Obtener();
						}
						goto IL_0d7a;
					}
					case TipoDePalabraGenerica.tu:
					case TipoDePalabraGenerica.yo:
					case TipoDePalabraGenerica.yoEstoy:
					case TipoDePalabraGenerica.yoMismo:
					case TipoDePalabraGenerica.porYoMismo:
						lastPronombre = seccionGenerica2;
						if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(seccionGenerica2.tipoGenerico))
						{
							diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[seccionGenerica2.tipoGenerico];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.eso:
					case TipoDePalabraGenerica.esoEsta:
					case TipoDePalabraGenerica.esoEs:
					case TipoDePalabraGenerica.estas:
					case TipoDePalabraGenerica.con:
					case TipoDePalabraGenerica.hacerConjugado:
					case TipoDePalabraGenerica.haciendo:
					case TipoDePalabraGenerica.deEstar:
					case TipoDePalabraGenerica.queEstes:
					case TipoDePalabraGenerica.esoCosa:
					case TipoDePalabraGenerica.cuando:
					case TipoDePalabraGenerica.ponerPerfecto:
					case TipoDePalabraGenerica.tomarPerfecto:
					case TipoDePalabraGenerica.voltearPerfecto:
					case TipoDePalabraGenerica.lejos:
					case TipoDePalabraGenerica.desde:
					case TipoDePalabraGenerica.de:
					case TipoDePalabraGenerica.off:
					case TipoDePalabraGenerica.why:
					case TipoDePalabraGenerica.stop:
					case TipoDePalabraGenerica.hacerPasado:
					case TipoDePalabraGenerica.again:
					case TipoDePalabraGenerica.hacerPlural:
					case TipoDePalabraGenerica.just:
					case TipoDePalabraGenerica.muy:
					case TipoDePalabraGenerica.el:
					case TipoDePalabraGenerica.la:
					case TipoDePalabraGenerica.los:
					case TipoDePalabraGenerica.las:
					case TipoDePalabraGenerica.muymuy:
					case TipoDePalabraGenerica.exclamacionPlacer:
					case TipoDePalabraGenerica.enDentro:
					case TipoDePalabraGenerica.enSobre:
					case TipoDePalabraGenerica.enUbicacion:
					case TipoDePalabraGenerica.esoCosaPlural:
					case TipoDePalabraGenerica.esta:
					case TipoDePalabraGenerica.esto:
					case TipoDePalabraGenerica.a:
						if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(seccionGenerica2.tipoGenerico))
						{
							diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[seccionGenerica2.tipoGenerico];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.me:
						if (seccionGenerica != null && interacionEstimulanteBasica != null && interacionEstimulanteBasica.tipoDeEstimulo.TipoDeAccionProvenienteDeTipoDeEstimuloEsAutoEjecutadaPorDefecto())
						{
							if (interacionEstimulanteBasica.tipoDeEstimulo.TipoDeAccionProvenienteDeTipoDeEstimuloEsAutoEjecutadaPorDefectoVar2())
							{
								if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(TipoDePalabraGenerica.porYoMismo))
								{
									diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[TipoDePalabraGenerica.porYoMismo];
									diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
								}
							}
							else if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(TipoDePalabraGenerica.yoMismo))
							{
								diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[TipoDePalabraGenerica.yoMismo];
								diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
							}
						}
						else if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(TipoDePalabraGenerica.me))
						{
							diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[TipoDePalabraGenerica.me];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.prefijo:
					case TipoDePalabraGenerica.sufijo:
						if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(seccionGenerica2.tipoGenerico))
						{
							diccionaryEnum = dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[seccionGenerica2.tipoGenerico];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.peticionPersonal:
						if (flag2)
						{
							diccionaryEnum = dialogosDeLocal.peticionesPersonalesNegativasDeTipoDeRespuesta;
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						else
						{
							diccionaryEnum = dialogosDeLocal.peticionesPersonalesPositivasDeTipoDeRespuesta;
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.peticionPresente:
						if (flag2)
						{
							diccionaryEnum = dialogosDeLocal.peticionesPresentesNegativasDeTipoDeRespuesta;
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						else
						{
							diccionaryEnum = dialogosDeLocal.peticionesPresentesPositivasDeTipoDeRespuesta;
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.accion3PersonaPlural:
						if (dialogoInfoParteDelCuerpo != null && !dialogoInfoParteDelCuerpo.plural)
						{
							goto case TipoDePalabraGenerica.accion3Persona;
						}
						if (calculoDeInteracionEstimulante != null)
						{
							(int, int, int, int) key2 = ((int)interacionEstimulanteBasica2.tipoDeEstimulo, (int)interacionEstimulanteBasica2.tipo, tipoSegundarioKey, (int)compatibilidad);
							if (dialogosDeLocal.acciones3PersonaPluralDeTipoDeRespuesta.ContainsKey(key2))
							{
								diccionaryEnum = dialogosDeLocal.acciones3PersonaPluralDeTipoDeRespuesta[key2];
								diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
							}
						}
						seccionGenerica = seccionGenerica2;
						goto IL_0d7a;
					case TipoDePalabraGenerica.accion:
						if (calculoDeInteracionEstimulante != null)
						{
							(int, int, int, int) key6 = ((int)interacionEstimulanteBasica2.tipoDeEstimulo, (int)interacionEstimulanteBasica2.tipo, tipoSegundarioKey, (int)compatibilidad);
							if (dialogosDeLocal.accionesDeTipoDeRespuesta.ContainsKey(key6))
							{
								diccionaryEnum = dialogosDeLocal.accionesDeTipoDeRespuesta[key6];
								diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
							}
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.accion3Persona:
						if (dialogoInfoParteDelCuerpo != null && !dialogoInfoParteDelCuerpo.singular)
						{
							goto case TipoDePalabraGenerica.accion3PersonaPlural;
						}
						if (calculoDeInteracionEstimulante != null)
						{
							(int, int, int, int) key3 = ((int)interacionEstimulanteBasica2.tipoDeEstimulo, (int)interacionEstimulanteBasica2.tipo, tipoSegundarioKey, (int)compatibilidad);
							if (dialogosDeLocal.acciones3PersonaDeTipoDeRespuesta.ContainsKey(key3))
							{
								diccionaryEnum = dialogosDeLocal.acciones3PersonaDeTipoDeRespuesta[key3];
								diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
							}
						}
						seccionGenerica = seccionGenerica2;
						goto IL_0d7a;
					case TipoDePalabraGenerica.accionConjugada:
						if (calculoDeInteracionEstimulante != null)
						{
							(int, int, int, int) key = ((int)interacionEstimulanteBasica2.tipoDeEstimulo, (int)interacionEstimulanteBasica2.tipo, tipoSegundarioKey, (int)compatibilidad);
							if (dialogosDeLocal.accionesConjugadasDeTipoDeRespuesta.ContainsKey(key))
							{
								diccionaryEnum = dialogosDeLocal.accionesConjugadasDeTipoDeRespuesta[key];
								diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
							}
						}
						seccionGenerica = seccionGenerica2;
						goto IL_0d7a;
					case TipoDePalabraGenerica.accionPlural:
						if (calculoDeInteracionEstimulante != null)
						{
							(int, int, int, int) key4 = ((int)interacionEstimulanteBasica2.tipoDeEstimulo, (int)interacionEstimulanteBasica2.tipo, tipoSegundarioKey, (int)compatibilidad);
							if (dialogosDeLocal.accionesPluralesDeTipoDeRespuesta.ContainsKey(key4))
							{
								diccionaryEnum = dialogosDeLocal.accionesPluralesDeTipoDeRespuesta[key4];
								diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
							}
						}
						seccionGenerica = seccionGenerica2;
						goto IL_0d7a;
					case TipoDePalabraGenerica.accionPresente:
						if (calculoDeInteracionEstimulante != null)
						{
							(int, int, int, int) key7 = ((int)interacionEstimulanteBasica2.tipoDeEstimulo, (int)interacionEstimulanteBasica2.tipo, tipoSegundarioKey, (int)compatibilidad);
							if (dialogosDeLocal.accionesPresentesDeTipoDeRespuesta.ContainsKey(key7))
							{
								diccionaryEnum = dialogosDeLocal.accionesPresentesDeTipoDeRespuesta[key7];
								diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
							}
						}
						seccionGenerica = seccionGenerica2;
						goto IL_0d7a;
					case TipoDePalabraGenerica.accionPasado:
						if (calculoDeInteracionEstimulante != null)
						{
							(int, int, int, int) key5 = ((int)interacionEstimulanteBasica2.tipoDeEstimulo, (int)interacionEstimulanteBasica2.tipo, tipoSegundarioKey, (int)compatibilidad);
							if (dialogosDeLocal.accionesPasadoDeTipoDeRespuesta.ContainsKey(key5))
							{
								diccionaryEnum = dialogosDeLocal.accionesPasadoDeTipoDeRespuesta[key5];
								diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
							}
						}
						seccionGenerica = seccionGenerica2;
						goto IL_0d7a;
					case TipoDePalabraGenerica.emocionPersonal:
						if (dialogoInfoParteDelCuerpo2 != null && dialogoInfoParteDelCuerpo3 != null)
						{
							if (dialogoInfoParteDelCuerpo2.plural)
							{
								goto IL_0890;
							}
						}
						else if (dialogoInfoParteDelCuerpo2 != null)
						{
							if (dialogoInfoParteDelCuerpo2.plural)
							{
								goto IL_0890;
							}
						}
						else if (dialogoInfoParteDelCuerpo3 == null || dialogoInfoParteDelCuerpo3.plural)
						{
							goto IL_0890;
						}
						goto case TipoDePalabraGenerica.emocionPersonalPlural;
					case TipoDePalabraGenerica.emocionPersonalPlural:
						if (dialogoInfoParteDelCuerpo2 != null && dialogoInfoParteDelCuerpo3 != null)
						{
							if (!dialogoInfoParteDelCuerpo2.singular)
							{
								goto case TipoDePalabraGenerica.emocionPersonal;
							}
						}
						else if (dialogoInfoParteDelCuerpo2 != null)
						{
							if (!dialogoInfoParteDelCuerpo2.singular)
							{
								goto case TipoDePalabraGenerica.emocionPersonal;
							}
						}
						else if (dialogoInfoParteDelCuerpo3 != null && !dialogoInfoParteDelCuerpo3.singular)
						{
							goto case TipoDePalabraGenerica.emocionPersonal;
						}
						if (dialogosDeLocal.emocionesPersonalesPluralesDeTipoDeRespuesta.ContainsKey(calculo.emocion.reaccion))
						{
							diccionaryEnum = dialogosDeLocal.emocionesPersonalesPluralesDeTipoDeRespuesta[calculo.emocion.reaccion];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.emocionPresente:
						if (dialogosDeLocal.emocionesPresentesDeTipoDeRespuesta.ContainsKey(calculo.emocion.reaccion))
						{
							diccionaryEnum = dialogosDeLocal.emocionesPresentesDeTipoDeRespuesta[calculo.emocion.reaccion];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.emocionTerceraPersona:
						if (dialogoInfoParteDelCuerpo2 != null && dialogoInfoParteDelCuerpo3 != null)
						{
							if (dialogoInfoParteDelCuerpo2.plural)
							{
								goto IL_09de;
							}
						}
						else if (dialogoInfoParteDelCuerpo2 != null)
						{
							if (dialogoInfoParteDelCuerpo2.plural)
							{
								goto IL_09de;
							}
						}
						else if (dialogoInfoParteDelCuerpo3 == null || dialogoInfoParteDelCuerpo3.plural)
						{
							goto IL_09de;
						}
						goto case TipoDePalabraGenerica.emocionTerceraPersonaPlural;
					case TipoDePalabraGenerica.emocionTerceraPersonaPlural:
						if (dialogoInfoParteDelCuerpo2 != null && dialogoInfoParteDelCuerpo3 != null)
						{
							if (!dialogoInfoParteDelCuerpo2.singular)
							{
								goto case TipoDePalabraGenerica.emocionTerceraPersona;
							}
						}
						else if (dialogoInfoParteDelCuerpo2 != null)
						{
							if (!dialogoInfoParteDelCuerpo2.singular)
							{
								goto case TipoDePalabraGenerica.emocionTerceraPersona;
							}
						}
						else if (dialogoInfoParteDelCuerpo3 != null && !dialogoInfoParteDelCuerpo3.singular)
						{
							goto case TipoDePalabraGenerica.emocionTerceraPersona;
						}
						if (dialogosDeLocal.emocionesTerceraPersonaPluralesDeTipoDeRespuesta.ContainsKey(calculo.emocion.reaccion))
						{
							diccionaryEnum = dialogosDeLocal.emocionesTerceraPersonaPluralesDeTipoDeRespuesta[calculo.emocion.reaccion];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.peticionSerConjugado:
						if (dialogosDeLocal.peticionesSerConjugadoDeTipoDeRespuesta.ContainsKey(calculo.emocion.reaccion))
						{
							diccionaryEnum = dialogosDeLocal.peticionesSerConjugadoDeTipoDeRespuesta[calculo.emocion.reaccion];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.sentimientoPerfecto:
						if (dialogosDeLocal.sentimientoPerfectoDeTipoDeRespuesta.ContainsKey(calculo.emocion.reaccion))
						{
							diccionaryEnum = dialogosDeLocal.sentimientoPerfectoDeTipoDeRespuesta[calculo.emocion.reaccion];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.intensidadAdjetivo:
						if (intensidad.HasValue && dialogosDeLocal.intensidadAdjetivo.ContainsKey(intensidad.Value))
						{
							diccionaryEnum = dialogosDeLocal.intensidadAdjetivo[intensidad.Value];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.intensidadAdverbio:
						if (intensidad.HasValue && dialogosDeLocal.intensidadAdverbio.ContainsKey(intensidad.Value))
						{
							diccionaryEnum = dialogosDeLocal.intensidadAdverbio[intensidad.Value];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					case TipoDePalabraGenerica.cosaPropia:
					{
						DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo5 = dialogoInfoParteDelCuerpo3 ?? ObtenerDialogosDeParteEstumulada(calculo, flag);
						dialogoInfo2 = dialogoInfoParteDelCuerpo5;
						ActualizarPronombre(lastPronombre, dialogoInfoParteDelCuerpo5, dialogosDeLocal, tipoDeRespuesta);
						dialogoInfoParteDelCuerpo = dialogoInfoParteDelCuerpo5;
						goto IL_0d7a;
					}
					case TipoDePalabraGenerica.cosaOther:
					{
						DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo4 = dialogoInfoParteDelCuerpo2 ?? ObtenerDialogosDeParteEstimulante(calculo, flag);
						dialogoInfo2 = dialogoInfoParteDelCuerpo4;
						ActualizarPronombre(lastPronombre, dialogoInfoParteDelCuerpo4, dialogosDeLocal, tipoDeRespuesta);
						dialogoInfoParteDelCuerpo = dialogoInfoParteDelCuerpo4;
						goto IL_0d7a;
					}
					default:
						{
							throw new ArgumentOutOfRangeException(seccionGenerica2.tipoGenerico.ToString());
						}
						IL_0890:
						if (dialogosDeLocal.emocionesPersonalesDeTipoDeRespuesta.ContainsKey(calculo.emocion.reaccion))
						{
							diccionaryEnum = dialogosDeLocal.emocionesPersonalesDeTipoDeRespuesta[calculo.emocion.reaccion];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
						IL_09de:
						if (dialogosDeLocal.emocionesTerceraPersonaDeTipoDeRespuesta.ContainsKey(calculo.emocion.reaccion))
						{
							diccionaryEnum = dialogosDeLocal.emocionesTerceraPersonaDeTipoDeRespuesta[calculo.emocion.reaccion];
							diccionaryEnum?.TryGetValue(tipoDeRespuesta, out value);
						}
						goto IL_0d7a;
					}
				}
				catch (KeyNotFoundException exception)
				{
					Debug.LogWarning("error ahead: lo mas probalble es que tipo de palabra: " + seccionGenerica2.tipoGenerico.ToString() + ", o tipo de respuesta: " + tipoDeRespuesta.ToString() + ", o tipo de estimulo: " + ((calculoDeInteracionEstimulante != null) ? interacionEstimulanteBasica2.tipoDeEstimulo.ToString() : "null") + " no este en dicconarios.", contexto);
					Debug.LogException(exception, contexto);
					return (Resultado.error, seccionGenerica2.tipoGenerico);
				}
				catch (ArgumentNullException ex)
				{
					Debug.LogWarning("error ahead: referencia es nula:" + ex.ParamName, contexto);
					Debug.LogException(ex, contexto);
					return (Resultado.error, seccionGenerica2.tipoGenerico);
				}
				catch (Exception ex2)
				{
					Debug.LogWarning("error ahead: " + ex2.Message, contexto);
					Debug.LogException(ex2, contexto);
					return (Resultado.error, seccionGenerica2.tipoGenerico);
				}
				continue;
				IL_0d7a:
				if (value != null)
				{
					dialogoInfo2 = value.Obtener();
				}
				if (dialogoInfo2 != null && dialogoInfo3 != null)
				{
					seccionGenerica2.ActualizarMany(dialogoInfo2, dialogoInfo3);
					continue;
				}
				if (dialogoInfo2 != null)
				{
					seccionGenerica2.Actualizar(dialogoInfo2);
					continue;
				}
				if (dialogoInfo3 != null)
				{
					seccionGenerica2.Actualizar(dialogoInfo3);
					continue;
				}
				if (Application.isEditor && !ignorarFallos)
				{
					Debug.Log("Dialogo generico Fallo: " + string.Join(" ", dialogoInfo.secciones.Select((DialogoInfo.Seccion d) => d.original)) + " SECTION: " + seccionGenerica2.tipoGenerico.ToString() + " TIPODERESPUESTA: " + tipoDeRespuesta.ToString() + " PRODUCTOR es: " + (productor as UnityEngine.Object)?.name);
				}
				if (diccionaryEnum == null)
				{
					return (Resultado.noExisteDialogo, seccionGenerica2.tipoGenerico);
				}
				return (Resultado.noExisteDialogoTipoDeRespuesta, seccionGenerica2.tipoGenerico);
			}
			return (Resultado.exito, TipoDePalabraGenerica.None);
		}

		public bool TryActualizarDialogoGenerico(out Resultado resultado, out TipoDePalabraGenerica resultado2, object productorDelDialogo, DialogoInfoGenerico dialogoInfo, ICalculoDeEstimulo calculo, DialogoInfo anteriorUsado, int? intensidad, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, bool ignorarRedundancia = false, bool ignorarContextoErrado = false, bool ignorarFallos = false)
		{
			resultado = Resultado.error;
			resultado2 = TipoDePalabraGenerica.None;
			if (!dialogoGenericoSePuedeActualizar(ref resultado, out var estaHaciendoloEllaMisma, productorDelDialogo, dialogoInfo, calculo, intensidad.HasValue ? intensidad.Value : 0, ignorarRedundancia, ignorarContextoErrado))
			{
				return false;
			}
			if (estaHaciendoloEllaMisma && EsAccion(dialogoInfo) && calculo is ICalculoDeEstimuloCoitalHole)
			{
				tipoDeRespuesta = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.grosera;
			}
			(Resultado, TipoDePalabraGenerica) tuple = ActualizarDialogoGenerico(productorDelDialogo, dialogoInfo, calculo, anteriorUsado, intensidad, tipoDeRespuesta, ignorarFallos);
			(resultado, resultado2) = tuple;
			return tuple.Item1 == Resultado.exito;
		}

		private TipoDePalabraGenerica ObtenerEnCosaPropiaAuto(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo)
		{
			return ObtenerEnCosaPropiaAuto(calculo.estimuloBasico.tipoDeEstimulo);
		}

		private TipoDePalabraGenerica ObtenerEnCosaPropiaAuto(TipoDeEstimulo tipoDeEstimulo)
		{
			TipoDePalabraGenerica tipoDePalabraGenerica = (TipoDePalabraGenerica)(-1);
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
			case TipoDeEstimulo.visual:
			case TipoDeEstimulo.desvestidura:
			case TipoDeEstimulo.peticionDesvestidura:
			case TipoDeEstimulo.ejecucionDePose:
			case TipoDeEstimulo.peticionEjecucionDePose:
			case TipoDeEstimulo.guiandoBone:
			case TipoDeEstimulo.manipulandoBone:
				return TipoDePalabraGenerica.enSobre;
			case TipoDeEstimulo.coital:
				return TipoDePalabraGenerica.enDentro;
			default:
				throw new ArgumentOutOfRangeException(tipoDeEstimulo.ToString());
			}
		}

		private TipoDePalabraGenerica ObtenerEnAccionAuto(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo)
		{
			TipoDePalabraGenerica result = (TipoDePalabraGenerica)(-1);
			if (calculo == null)
			{
				return result;
			}
			switch (calculo.estimuloBasico.tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
				switch (calculo.estimuloBasico.ObtenerTipoDeEstimuloTactil(ReactorSegundario.PrioridadContexto(calculo), calculo.estimulanteParte, calculo.tag == "golpe"))
				{
				case TipoDeEstimuloTactil.caricia:
				case TipoDeEstimuloTactil.golpe:
				case TipoDeEstimuloTactil.beso:
				case TipoDeEstimuloTactil.lambida:
				case TipoDeEstimuloTactil.slapping:
				case TipoDeEstimuloTactil.humping:
				case TipoDeEstimuloTactil.dryHump:
					result = TipoDePalabraGenerica.enSobre;
					break;
				case TipoDeEstimuloTactil.derramamientoSobre:
				case TipoDeEstimuloTactil.derramamientoDentro:
					result = TipoDePalabraGenerica.empty;
					break;
				case TipoDeEstimuloTactil.poking:
				{
					ParteDelCuerpoHumano parteDelCuerpoHumano = ReactorSegundario.PartePrincipalEstimulada(calculo, usarInvertido: false);
					result = (((uint)(parteDelCuerpoHumano - 9) > 1u && parteDelCuerpoHumano != ParteDelCuerpoHumano.globosOculares && (uint)(parteDelCuerpoHumano - 31) > 1u) ? TipoDePalabraGenerica.enSobre : TipoDePalabraGenerica.enDentro);
					break;
				}
				}
				break;
			case TipoDeEstimulo.coital:
				result = TipoDePalabraGenerica.enDentro;
				break;
			}
			return result;
		}

		private TipoDePalabraGenerica ObtenerEnAccionAuto(TipoDeEstimulo tipoDeEstimulo, ParteDelCuerpoHumano estimulada, ParteQuePuedeEstimular estimulante, string tag)
		{
			TipoDePalabraGenerica result = (TipoDePalabraGenerica)(-1);
			switch (tipoDeEstimulo)
			{
			case TipoDeEstimulo.tactil:
				switch (estimulante.ObtenerTipoDeEstimuloTactil(tag == "golpe", estimulada))
				{
				case TipoDeEstimuloTactil.caricia:
				case TipoDeEstimuloTactil.golpe:
				case TipoDeEstimuloTactil.beso:
				case TipoDeEstimuloTactil.lambida:
				case TipoDeEstimuloTactil.slapping:
				case TipoDeEstimuloTactil.humping:
				case TipoDeEstimuloTactil.dryHump:
					result = TipoDePalabraGenerica.enSobre;
					break;
				case TipoDeEstimuloTactil.derramamientoSobre:
				case TipoDeEstimuloTactil.derramamientoDentro:
					result = TipoDePalabraGenerica.empty;
					break;
				case TipoDeEstimuloTactil.poking:
					result = (((uint)(estimulada - 9) > 1u && estimulada != ParteDelCuerpoHumano.globosOculares && (uint)(estimulada - 31) > 1u) ? TipoDePalabraGenerica.enSobre : TipoDePalabraGenerica.enDentro);
					break;
				}
				break;
			case TipoDeEstimulo.coital:
				result = TipoDePalabraGenerica.enDentro;
				break;
			}
			return result;
		}

		private bool EsContextoErradoHaciendoloEllaMisma(ICalculoDeEstimulo calculo, DialogoInfoGenerico dialogo, bool ignorarFallos)
		{
			if (dialogo.Contiene(TipoDePalabraGenerica.yoMismo) && !(calculo is ICalculoDeEstimuloCoitalHole))
			{
				return true;
			}
			if (dialogo.Contiene(TipoDePalabraGenerica.intensidadAdverbio))
			{
				return true;
			}
			bool flag = dialogo.ContieneEnOrden(TipoDePalabraGenerica.mi, TipoDePalabraGenerica.cosaPropia, TipoDePalabraGenerica.esta, !ignorarFallos);
			if (dialogo.Contiene(TipoDePalabraGenerica.intensidadAdjetivo) && !flag)
			{
				return true;
			}
			if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.estas, TipoDePalabraGenerica.tu, TipoDePalabraGenerica.accionPresente, !ignorarFallos))
			{
				return true;
			}
			if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.tu, TipoDePalabraGenerica.estas, TipoDePalabraGenerica.accionPresente, !ignorarFallos))
			{
				return true;
			}
			if (dialogo.Contiene(TipoDePalabraGenerica.peticionPersonal) || dialogo.Contiene(TipoDePalabraGenerica.peticionPresente) || dialogo.Contiene(TipoDePalabraGenerica.peticionSerConjugado))
			{
				return true;
			}
			if (EsContextoErradoTuCosaEmocionMiCosa(calculo, dialogo))
			{
				return true;
			}
			if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.hacerPasado, TipoDePalabraGenerica.tu, TipoDePalabraGenerica.just, !ignorarFallos))
			{
				return true;
			}
			if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.tomarPerfecto, TipoDePalabraGenerica.tuyo, TipoDePalabraGenerica.cosaOther, !ignorarFallos) | dialogo.ContieneEnOrden(TipoDePalabraGenerica.voltearPerfecto, TipoDePalabraGenerica.tuyo, TipoDePalabraGenerica.cosaOther, !ignorarFallos))
			{
				return true;
			}
			if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.tu, TipoDePalabraGenerica.estas, TipoDePalabraGenerica.emocionPresente, !ignorarFallos))
			{
				return true;
			}
			bool num = dialogo.ContieneEnOrden(TipoDePalabraGenerica.accionPlural, TipoDePalabraGenerica.con, TipoDePalabraGenerica.tuyo, !ignorarFallos);
			bool flag2 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.accionPlural, TipoDePalabraGenerica.mi, TipoDePalabraGenerica.cosaPropia, !ignorarFallos);
			bool flag3 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.tu, TipoDePalabraGenerica.hacerPlural, TipoDePalabraGenerica.eso, !ignorarFallos);
			bool flag4 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.cosaOther, TipoDePalabraGenerica.accion3Persona, TipoDePalabraGenerica.me, !ignorarFallos);
			bool flag5 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.cosaOther, TipoDePalabraGenerica.accion3Persona, TipoDePalabraGenerica.mi, !ignorarFallos);
			bool flag6 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.cosaOther, TipoDePalabraGenerica.accionPresente, TipoDePalabraGenerica.me, !ignorarFallos);
			bool flag7 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.cosaOther, TipoDePalabraGenerica.accionPresente, TipoDePalabraGenerica.mi, !ignorarFallos);
			bool flag8 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.cuando, TipoDePalabraGenerica.tu, TipoDePalabraGenerica.accionPlural, !ignorarFallos);
			if (num || flag2 || flag3 || flag4 || flag5 || flag6 || flag7 || flag8)
			{
				return true;
			}
			if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.why, TipoDePalabraGenerica.estas, TipoDePalabraGenerica.tu, !ignorarFallos))
			{
				return true;
			}
			if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.why, TipoDePalabraGenerica.hacerPasado))
			{
				return true;
			}
			if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.why, TipoDePalabraGenerica.stop))
			{
				return true;
			}
			if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.yo, TipoDePalabraGenerica.sentimientoPerfecto, TipoDePalabraGenerica.eso, !ignorarFallos))
			{
				return true;
			}
			bool num2 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.esoEsta, TipoDePalabraGenerica.emocionPresente, TipoDePalabraGenerica.me, !ignorarFallos);
			bool flag9 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.esoEsta, TipoDePalabraGenerica.emocionPresente, TipoDePalabraGenerica.mi, !ignorarFallos);
			if (num2 || flag9)
			{
				return true;
			}
			bool num3 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.eso, TipoDePalabraGenerica.emocionPersonalPlural, TipoDePalabraGenerica.mi, !ignorarFallos);
			bool flag10 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.eso, TipoDePalabraGenerica.emocionPersonalPlural, TipoDePalabraGenerica.mi, !ignorarFallos);
			bool flag11 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.eso, TipoDePalabraGenerica.emocionPersonalPlural, TipoDePalabraGenerica.me, !ignorarFallos);
			bool flag12 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.eso, TipoDePalabraGenerica.emocionPersonalPlural, TipoDePalabraGenerica.me, !ignorarFallos);
			if (num3 || flag10 || flag11 || flag12)
			{
				return true;
			}
			if (calculo is ICalculoDeEstimuloTactil)
			{
				ICalculoDeEstimuloTactil calculoDeEstimuloTactil = (ICalculoDeEstimuloTactil)calculo;
				if (dialogo.ContieneEnOrdenLast(TipoDePalabraGenerica.yo, TipoDePalabraGenerica.accion, TipoDePalabraGenerica.tu) && (calculoDeEstimuloTactil.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.derramamientoSobre || calculoDeEstimuloTactil.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.derramamientoDentro))
				{
					return true;
				}
			}
			return false;
		}

		private bool EsContextoErrado(ICalculoDeEstimulo calculo, DialogoInfoGenerico dialogo, int? intensidad, bool estaHaciendoloEllaMisma, bool ignorarFallos)
		{
			if (calculo.EsOrgasmo())
			{
				return false;
			}
			if (estaHaciendoloEllaMisma)
			{
				return EsContextoErradoHaciendoloEllaMisma(calculo, dialogo, ignorarFallos);
			}
			bool num = dialogo.ContieneEnOrdenLast(TipoDePalabraGenerica.yo, TipoDePalabraGenerica.accion, TipoDePalabraGenerica.tu);
			bool flag = dialogo.ContieneEnOrdenLast(TipoDePalabraGenerica.yo, TipoDePalabraGenerica.accion, TipoDePalabraGenerica.tuyo);
			bool flag2 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.yoEstoy, TipoDePalabraGenerica.accionPresente, TipoDePalabraGenerica.tu, !ignorarFallos);
			bool flag3 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.yoEstoy, TipoDePalabraGenerica.accionPresente, TipoDePalabraGenerica.tuyo, !ignorarFallos);
			bool flag4 = dialogo.ContieneEnOrdenLast(TipoDePalabraGenerica.mi, TipoDePalabraGenerica.accionPresente, TipoDePalabraGenerica.tu);
			bool flag5 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.mi, TipoDePalabraGenerica.accionPresente, TipoDePalabraGenerica.tuyo, !ignorarFallos);
			bool flag6 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.yoEstoy, TipoDePalabraGenerica.haciendo, TipoDePalabraGenerica.esto, !ignorarFallos);
			if (num || flag || flag2 || flag3 || flag4 || flag5 || flag6)
			{
				return true;
			}
			if (EsContextoErradoCoito(calculo, intensidad, dialogo))
			{
				return true;
			}
			if (calculo is ICalculoDeEstimuloTactil && EsContextoErradoTactil(calculo as ICalculoDeEstimuloTactil, dialogo, intensidad, estaHaciendoloEllaMisma))
			{
				return true;
			}
			if (calculo is ICalculoDeEstimuloPorCambioDePose)
			{
				return EsContextoErradoPose(calculo as ICalculoDeEstimuloPorCambioDePose, dialogo, estaHaciendoloEllaMisma);
			}
			if (calculo is ICalculoDeEstimuloPorDesvestir)
			{
				return EsContextoErradoDesvestidura(calculo as ICalculoDeEstimuloPorDesvestir, dialogo, estaHaciendoloEllaMisma);
			}
			if (calculo is ICalculoDeEstimuloPorMovimientoDeBones)
			{
				return EsContextoErradoMovimientoDeBone(calculo as ICalculoDeEstimuloPorMovimientoDeBones, dialogo, estaHaciendoloEllaMisma);
			}
			bool num2 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.yoEstoy, TipoDePalabraGenerica.accionPresente, TipoDePalabraGenerica.mi, !ignorarFallos);
			bool flag7 = dialogo.Contiene(TipoDePalabraGenerica.yoMismo);
			if ((num2 || flag7) && !estaHaciendoloEllaMisma)
			{
				return true;
			}
			bool flag8 = calculo.emocion.reaccion == ReaccionHumana.dolor;
			InteracionEstimulanteBasica interacionEstimulanteBasica = (calculo as ICalculoDeInteracionEstimulante)?.estimuloBasico;
			if (dialogo.Contiene(TipoDePalabraGenerica.intensidadAdjetivo) && interacionEstimulanteBasica != null)
			{
				if (!interacionEstimulanteBasica.tipoDeEstimulo.EsIntercambioFisico())
				{
					return true;
				}
				bool num3 = dialogo.ContieneEnOrden(TipoDePalabraGenerica.mi, TipoDePalabraGenerica.cosaPropia, TipoDePalabraGenerica.esta, !ignorarFallos);
				bool flag9 = interacionEstimulanteBasica.ContineParte(ParteDelCuerpoHumano.vag) || interacionEstimulanteBasica.ContineParte(ParteDelCuerpoHumano.ano) || interacionEstimulanteBasica.ContineParte(ParteDelCuerpoHumano.bocaInterno);
				TipoDeIntensidad tipoDeIntensidad = (TipoDeIntensidad)(intensidad ?? 0);
				if (num3)
				{
					if (!flag9)
					{
						return true;
					}
					if ((uint)(tipoDeIntensidad - -2) <= 1u || (uint)(tipoDeIntensidad - 1) <= 1u)
					{
						return true;
					}
				}
				if (dialogo.ContieneEnOrden(TipoDePalabraGenerica.tu, TipoDePalabraGenerica.estas, TipoDePalabraGenerica.accionPresente, !ignorarFallos) && interacionEstimulanteBasica.tipoDeEstimulo != TipoDeEstimulo.coital && ((uint)(tipoDeIntensidad - -4) <= 1u || (uint)(tipoDeIntensidad - 3) <= 1u))
				{
					return true;
				}
			}
			bool flag10 = dialogo.Contiene(TipoDePalabraGenerica.intensidadAdverbio);
			if (flag10 && interacionEstimulanteBasica != null && !interacionEstimulanteBasica.tipoDeEstimulo.EsIntercambioFisico())
			{
				return true;
			}
			dialogo.Contiene(TipoDePalabraGenerica.peticionSerConjugado);
			if (flag10 && interacionEstimulanteBasica != null && flag8 && !interacionEstimulanteBasica.tipoDeEstimulo.EsIntercambioFisico())
			{
				return true;
			}
			if (EsContextoErradoTuCosaEmocionMiCosa(calculo, dialogo))
			{
				return true;
			}
			return false;
		}

		private bool EsContextoErradoTuCosaEmocionMiCosa(ICalculoDeEstimulo calculo, DialogoInfoGenerico dialogo)
		{
			bool flag = dialogo.Contiene(TipoDePalabraGenerica.cosaPropia);
			bool flag2 = dialogo.Contiene(TipoDePalabraGenerica.emocionPersonal) || dialogo.Contiene(TipoDePalabraGenerica.emocionPresente) || dialogo.Contiene(TipoDePalabraGenerica.emocionTerceraPersona);
			flag2 |= dialogo.Contiene(TipoDePalabraGenerica.emocionPersonalPlural) || dialogo.Contiene(TipoDePalabraGenerica.emocionTerceraPersonaPlural);
			bool num = calculo.emocion.reaccion == ReaccionHumana.rabia;
			bool flag3 = calculo.emocion.reaccion == ReaccionHumana.miedo;
			bool flag4 = calculo.emocion.reaccion == ReaccionHumana.placer;
			bool flag5 = calculo.emocion.reaccion == ReaccionHumana.decepcion;
			if ((num || flag4 || flag5 || flag3) && flag2 && flag)
			{
				return true;
			}
			return false;
		}

		private bool EsContextoErradoCoito(ICalculoDeEstimulo calculo, int? intensidad, DialogoInfoGenerico dialogo)
		{
			bool flag = dialogo.Contiene(TipoDePalabraGenerica.yoMismo);
			if (calculo is ICalculoDeEstimuloCoitalHole)
			{
				if (forcedEnAutoInteraccion || (m_IFemaleCharacterIdleable != null && m_IFemaleCharacterIdleable.enAutoInteraccionCoital))
				{
					int index = -1;
					bool num = dialogo.ContieneRefIndex(TipoDePalabraGenerica.tu, ref index);
					int index2 = -1;
					bool flag2 = dialogo.ContieneRefIndex(TipoDePalabraGenerica.estas, ref index2);
					int index3 = -1;
					bool flag3 = dialogo.ContieneRefIndex(TipoDePalabraGenerica.hacerPasado, ref index3);
					int index4 = -1;
					bool flag4 = dialogo.ContieneRefIndex(TipoDePalabraGenerica.hacerPlural, ref index4);
					int index5 = -1;
					bool flag5 = dialogo.ContieneRefIndex(TipoDePalabraGenerica.accionPlural, ref index5);
					bool flag6 = num && flag2 && index2 == index + 2;
					bool flag7 = num && flag2 && index == index2 + 2;
					bool flag8 = num && flag3 && index == index3 + 2;
					bool flag9 = num && flag4 && index4 == index + 2;
					bool flag10 = num && flag5 && (index5 == index + 2 || index5 == index + 4);
					bool flag11 = dialogo.Contiene(TipoDePalabraGenerica.peticionPersonal) || dialogo.Contiene(TipoDePalabraGenerica.peticionPresente) || dialogo.Contiene(TipoDePalabraGenerica.peticionSerConjugado);
					bool flag12 = dialogo.Contiene(TipoDePalabraGenerica.tomarPerfecto) || dialogo.Contiene(TipoDePalabraGenerica.voltearPerfecto);
					return flag6 || flag7 || flag8 || flag9 || flag10 || flag11 || flag12;
				}
				int index6;
				int index7;
				bool flag13 = dialogo.Contiene(TipoDePalabraGenerica.yoEstoy, out index6) && dialogo.Contiene(TipoDePalabraGenerica.accionPresente, out index7) && index6 < index7;
				return flag || flag13;
			}
			return flag;
		}

		private bool EsContextoErradoTactil(ICalculoDeEstimuloTactil calculo, DialogoInfoGenerico dialogo, int? intensidad, bool estaHaciendoloEllaMisma)
		{
			return false;
		}

		private bool EsContextoErradoPose(ICalculoDeEstimuloPorCambioDePose calculo, DialogoInfoGenerico dialogo, bool estaHaciendoloEllaMisma)
		{
			if (calculo == null)
			{
				return false;
			}
			bool num = dialogo.Contiene(TipoDePalabraGenerica.cosaOther);
			bool flag = calculo.estimulanteParte == ParteQuePuedeEstimular.manos;
			if (num && !flag)
			{
				return true;
			}
			return false;
		}

		private bool EsContextoErradoDesvestidura(ICalculoDeEstimuloPorDesvestir calculo, DialogoInfoGenerico dialogo, bool estaHaciendoloEllaMisma)
		{
			if (calculo == null)
			{
				return false;
			}
			if (dialogo.Contiene(TipoDePalabraGenerica.cosaOther))
			{
				return true;
			}
			return false;
		}

		private bool EsContextoErradoMovimientoDeBone(ICalculoDeEstimuloPorMovimientoDeBones calculo, DialogoInfoGenerico dialogo, bool estaHaciendoloEllaMisma)
		{
			if (calculo == null)
			{
				return false;
			}
			if (dialogo.Contiene(TipoDePalabraGenerica.cosaOther))
			{
				return true;
			}
			return false;
		}

		private bool EsRedundante(ICalculoDeEstimulo calculo, DialogoInfoGenerico dialogo, bool estaHaciendoloEllaMisma)
		{
			if (calculo.EsOrgasmo())
			{
				return false;
			}
			if (estaHaciendoloEllaMisma)
			{
				return false;
			}
			if (!(calculo is ICalculoDeInteracionEstimulante calculo2))
			{
				return false;
			}
			bool flag = false;
			if (calculo is ICalculoDeEstimuloDeParteEstimulante { estimulanteParte: var estimulanteParte })
			{
				ParteDelCuerpoHumano parteDelCuerpoHumano = ReactorSegundario.PartePrincipalEstimulada(calculo2, estaHaciendoloEllaMisma);
				switch (estimulanteParte)
				{
				case ParteQuePuedeEstimular.manos:
					flag = parteDelCuerpoHumano == ParteDelCuerpoHumano.manos;
					break;
				case ParteQuePuedeEstimular.pene:
					flag = parteDelCuerpoHumano == ParteDelCuerpoHumano.pene;
					break;
				case ParteQuePuedeEstimular.lengua:
					flag = parteDelCuerpoHumano == ParteDelCuerpoHumano.lengua;
					break;
				case ParteQuePuedeEstimular.boca:
					flag = parteDelCuerpoHumano == ParteDelCuerpoHumano.bocaInterno;
					break;
				default:
					throw new ArgumentOutOfRangeException(estimulanteParte.ToString());
				case ParteQuePuedeEstimular.None:
				case ParteQuePuedeEstimular.noEspecificada:
				case ParteQuePuedeEstimular.piernas:
				case ParteQuePuedeEstimular.propSexToy:
				case ParteQuePuedeEstimular.torzo:
				case ParteQuePuedeEstimular.ojos:
				case ParteQuePuedeEstimular.semen:
				case ParteQuePuedeEstimular.dedo:
					break;
				}
			}
			GetTipoSegundarioKey(calculo);
			_ = 10;
			if (!flag && !EsRedundanteVisual(calculo as ICalculoDeEstimuloVisual, dialogo, estaHaciendoloEllaMisma) && !EsRedundanteTactil(calculo as ICalculoDeEstimuloTactil, dialogo, estaHaciendoloEllaMisma))
			{
				return EsRedundanteCoital(calculo as ICalculoDeEstimuloCoitalHole, dialogo, estaHaciendoloEllaMisma);
			}
			return true;
		}

		private bool EsRedundanteTactil(ICalculoDeEstimuloTactil calculo, DialogoInfoGenerico dialogo, bool estaHaciendoloEllaMisma)
		{
			if (calculo == null)
			{
				return false;
			}
			if (estaHaciendoloEllaMisma)
			{
				return false;
			}
			ParteDelCuerpoHumano parteDelCuerpoHumano = ReactorSegundario.PartePrincipalEstimulada(calculo, estaHaciendoloEllaMisma);
			bool num = dialogo.Contiene(TipoDePalabraGenerica.accionPresente);
			bool flag = num || EsAccion(dialogo);
			bool flag2 = dialogo.Contiene(TipoDePalabraGenerica.cosaOther);
			bool flag3 = dialogo.Contiene(TipoDePalabraGenerica.cosaPropia);
			bool flag4 = dialogo.Contiene(TipoDePalabraGenerica.peticionSerConjugado);
			int num2 = (num ? dialogo.LastIndexOf(TipoDePalabraGenerica.accionPresente) : (-1));
			bool flag5 = (flag2 ? dialogo.LastIndexOf(TipoDePalabraGenerica.cosaOther) : (-1)) < num2;
			bool num3 = flag2 && flag3 && parteDelCuerpoHumano == ParteDelCuerpoHumano.manos && calculo.estimulanteParte == ParteQuePuedeEstimular.manos;
			bool flag6 = flag && flag2 && !flag3 && !flag5 && calculo.estimulanteParte == ParteQuePuedeEstimular.manos && calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.caricia;
			bool flag7 = flag && flag2 && calculo.estimulanteParte == ParteQuePuedeEstimular.semen && (calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.derramamientoDentro || calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.derramamientoSobre);
			bool flag8 = flag && flag2 && calculo.estimulanteParte == ParteQuePuedeEstimular.boca && calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.beso;
			bool flag9 = flag && flag2 && calculo.estimulanteParte == ParteQuePuedeEstimular.lengua && calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.lambida;
			bool flag10 = flag && flag2 && calculo.estimulanteParte == ParteQuePuedeEstimular.manos && calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.slapping;
			bool flag11 = flag && flag2 && calculo.estimulanteParte == ParteQuePuedeEstimular.dedo && calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.poking;
			bool flag12 = flag && flag2 && calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.humping;
			bool flag13 = flag && flag2 && calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.dryHump;
			bool flag14 = flag && flag3 && calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.humping && parteDelCuerpoHumano != ParteDelCuerpoHumano.vientreBajo && parteDelCuerpoHumano != ParteDelCuerpoHumano.nalgas;
			bool flag15 = flag && flag4 && (calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.poking || calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.slapping || calculo.estimulo.tipoDeEstimuloTactil == TipoDeEstimuloTactil.golpe);
			return num3 || flag6 || flag7 || flag8 || flag9 || flag10 || flag11 || flag15 || flag12 || flag13 || flag14;
		}

		private bool EsRedundanteCoital(ICalculoDeEstimuloCoitalHole calculo, DialogoInfoGenerico dialogo, bool estaHaciendoloEllaMisma)
		{
			if (calculo == null)
			{
				return false;
			}
			if (estaHaciendoloEllaMisma)
			{
				return false;
			}
			bool num = (forcedEnAutoInteraccion || (m_IFemaleCharacterIdleable != null && m_IFemaleCharacterIdleable.enAutoInteraccionCoital)) && dialogo.Contiene(TipoDePalabraGenerica.yoMismo);
			int num2 = -1;
			int accionIndex = -1;
			bool flag = EsAccion(dialogo, ref accionIndex);
			bool flag2 = dialogo.Contiene(TipoDePalabraGenerica.hacerPasado);
			bool flag3 = dialogo.Contiene(TipoDePalabraGenerica.cosaOther);
			bool flag4 = dialogo.Contiene(TipoDePalabraGenerica.cosaPropia);
			bool flag5 = calculo.estimulanteParte == ParteQuePuedeEstimular.pene && calculo.estimulo.tipoDeEstimuloCoital == TipoDeEstimuloCoital.conPene;
			if (num)
			{
				flag5 = false;
			}
			bool flag6 = calculo.estimulanteParte == ParteQuePuedeEstimular.dedo && calculo.estimulo.tipoDeEstimuloCoital == TipoDeEstimuloCoital.conDedo;
			int num3 = (flag3 ? dialogo.LastIndexOf(TipoDePalabraGenerica.cosaOther) : (-1));
			bool flag7 = num3 < num2 || num3 < accionIndex;
			bool num4 = !flag2 && flag && flag3 && !flag4 && !flag7 && flag5;
			bool flag8 = flag && flag3 && flag6;
			return num4 || flag8;
		}

		private bool EsRedundanteVisual(ICalculoDeEstimuloVisual calculo, DialogoInfoGenerico dialogo, bool estaHaciendoloEllaMisma)
		{
			if (calculo == null)
			{
				return false;
			}
			if (estaHaciendoloEllaMisma)
			{
				return false;
			}
			bool num = dialogo.Contiene(TipoDePalabraGenerica.peticionPersonal) || dialogo.Contiene(TipoDePalabraGenerica.peticionPresente);
			bool flag = dialogo.Contiene(TipoDePalabraGenerica.accionPresente) || EsAccion(dialogo);
			bool flag2 = dialogo.Contiene(TipoDePalabraGenerica.cosaOther);
			bool flag3 = ((dialogo.Contiene(TipoDePalabraGenerica.emocionPersonal) || dialogo.Contiene(TipoDePalabraGenerica.emocionPresente) || dialogo.Contiene(TipoDePalabraGenerica.emocionTerceraPersona)) | (dialogo.Contiene(TipoDePalabraGenerica.emocionPersonalPlural) || dialogo.Contiene(TipoDePalabraGenerica.emocionTerceraPersonaPlural))) && flag2 && (calculo.estimulanteParte == ParteQuePuedeEstimular.ojos || calculo.estimulanteParte == ParteQuePuedeEstimular.propSexToy);
			return ((num || flag) && flag2 && calculo.estimulanteParte == ParteQuePuedeEstimular.ojos) || flag3;
		}

		public static bool EsAccion(DialogoInfoGenerico dialogo)
		{
			if (!dialogo.Contiene(TipoDePalabraGenerica.accionPresente) && !dialogo.Contiene(TipoDePalabraGenerica.accion) && !dialogo.Contiene(TipoDePalabraGenerica.accionConjugada) && !dialogo.Contiene(TipoDePalabraGenerica.accionPlural) && !dialogo.Contiene(TipoDePalabraGenerica.accion3Persona) && !dialogo.Contiene(TipoDePalabraGenerica.accion3PersonaPlural))
			{
				return dialogo.Contiene(TipoDePalabraGenerica.accionPasado);
			}
			return true;
		}

		public static bool EsAccion(DialogoInfoGenerico dialogo, ref int accionIndex)
		{
			if (!dialogo.ContieneRefIndex(TipoDePalabraGenerica.accionPresente, ref accionIndex) && !dialogo.ContieneRefIndex(TipoDePalabraGenerica.accion, ref accionIndex) && !dialogo.ContieneRefIndex(TipoDePalabraGenerica.accionConjugada, ref accionIndex) && !dialogo.ContieneRefIndex(TipoDePalabraGenerica.accionPlural, ref accionIndex) && !dialogo.ContieneRefIndex(TipoDePalabraGenerica.accion3Persona, ref accionIndex) && !dialogo.ContieneRefIndex(TipoDePalabraGenerica.accion3PersonaPlural, ref accionIndex))
			{
				return dialogo.ContieneRefIndex(TipoDePalabraGenerica.accionPasado, ref accionIndex);
			}
			return true;
		}

		public static bool EsEmocion(DialogoInfoGenerico dialogo)
		{
			if (!dialogo.Contiene(TipoDePalabraGenerica.emocionPersonal) && !dialogo.Contiene(TipoDePalabraGenerica.emocionPersonalPlural) && !dialogo.Contiene(TipoDePalabraGenerica.emocionPresente) && !dialogo.Contiene(TipoDePalabraGenerica.emocionTerceraPersona) && !dialogo.Contiene(TipoDePalabraGenerica.emocionTerceraPersonaPlural) && !dialogo.Contiene(TipoDePalabraGenerica.peticionSerConjugado))
			{
				return dialogo.Contiene(TipoDePalabraGenerica.sentimientoPerfecto);
			}
			return true;
		}

		private DialogoInfoParteDelCuerpo ObtenerDialogosDeParteEstumulada(ICalculoDeEstimulo calculo, bool estaHaciendoloEllaMisma)
		{
			if (!(calculo is ICalculoDeInteracionEstimulante calculo2))
			{
				return null;
			}
			if (!Singleton<NombresLocalizadosDePartes>.IsInScene)
			{
				throw new InvalidOperationException();
			}
			ParteDelCuerpoHumano parte = ReactorSegundario.PartePrincipalEstimulada(calculo2, usarInvertido: false);
			DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo = Singleton<NombresLocalizadosDePartes>.instance.ObtenerDeCurrentLocalization(parte);
			if (dialogoInfoParteDelCuerpo == null)
			{
				throw new ArgumentNullException("dialogo", "dialogo de " + parte.ToString() + " es null");
			}
			if (!dialogoInfoParteDelCuerpo.plural && !dialogoInfoParteDelCuerpo.singular)
			{
				throw new InvalidOperationException();
			}
			return dialogoInfoParteDelCuerpo;
		}

		public static string ObtenerPosesivoPrimeraPersona(bool esPlural, DireccionDeEstimulo direccion)
		{
			TipoDePalabraGenerica key = ((!esPlural) ? TipoDePalabraGenerica.mi : TipoDePalabraGenerica.miPlural);
			PalabrasDeDialogosGenericos.DialogosDeLocal dialogosDeLocal = Singleton<PalabrasDeDialogosGenericos>.instance.DialogosDeCurrentLocal();
			ListaDeDialogos value = null;
			if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(key))
			{
				dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[key]?.TryGetValue(Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, out value);
			}
			if (value == null || value.Count == 0)
			{
				return "Not FOund";
			}
			return value.Obtener().NoMutado((int)direccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
		}

		public static string ObtenerPosesivoSegundaPersona(bool esPlural, DireccionDeEstimulo direccion)
		{
			TipoDePalabraGenerica key = ((!esPlural) ? TipoDePalabraGenerica.tuyo : TipoDePalabraGenerica.tuyoPlural);
			PalabrasDeDialogosGenericos.DialogosDeLocal dialogosDeLocal = Singleton<PalabrasDeDialogosGenericos>.instance.DialogosDeCurrentLocal();
			ListaDeDialogos value = null;
			if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(key))
			{
				dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[key]?.TryGetValue(Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, out value);
			}
			if (value == null || value.Count == 0)
			{
				return "Not FOund";
			}
			return value.Obtener().NoMutado((int)direccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
		}

		public static string ObtenerEsoCosa(bool esPlural, DireccionDeEstimulo direccion)
		{
			TipoDePalabraGenerica palabra = ((!esPlural) ? TipoDePalabraGenerica.esoCosa : TipoDePalabraGenerica.esoCosaPlural);
			return ObtenerPalabraGenericaLocalizada(palabra, direccion);
		}

		public static string ObtenerPalabraGenericaLocalizada(TipoDePalabraGenerica palabra, DireccionDeEstimulo direccion)
		{
			PalabrasDeDialogosGenericos.DialogosDeLocal dialogosDeLocal = Singleton<PalabrasDeDialogosGenericos>.instance.DialogosDeCurrentLocal();
			ListaDeDialogos value = null;
			if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(palabra))
			{
				dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[palabra]?.TryGetValue(Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, out value);
			}
			if (value == null || value.Count == 0)
			{
				return "Not FOund";
			}
			return value.Obtener().NoMutado((int)direccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
		}

		public static string ObtenerArticuloDeterminado(bool esPlural, bool esFemenino, DireccionDeEstimulo direccion)
		{
			PalabrasDeDialogosGenericos.DialogosDeLocal dialogosDeLocal = Singleton<PalabrasDeDialogosGenericos>.instance.DialogosDeCurrentLocal();
			TipoDePalabraGenerica key = (esPlural ? ((!esFemenino) ? TipoDePalabraGenerica.los : TipoDePalabraGenerica.las) : ((!esFemenino) ? TipoDePalabraGenerica.el : TipoDePalabraGenerica.la));
			ListaDeDialogos value = null;
			if (dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras.ContainsKey(key))
			{
				dialogosDeLocal.tipoDeRespuestaDeTipoDePalabras[key]?.TryGetValue(Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable, out value);
			}
			if (value == null || value.Count == 0)
			{
				return "Not FOund";
			}
			return value.Obtener().NoMutado((int)direccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
		}

		private void ActualizarPronombre(DialogoInfoGenerico.SeccionGenerica lastPronombre, DialogoInfoParteDelCuerpo dialogoDeNombreDeParte, PalabrasDeDialogosGenericos.DialogosDeLocal dialogosGenericos, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta)
		{
			if (lastPronombre == null || dialogoDeNombreDeParte == null)
			{
				return;
			}
			if (dialogosGenericos == null)
			{
				throw new ArgumentNullException("dialogosGenericos", "dialogosGenericos null reference.");
			}
			ListaDeDialogos value = null;
			switch (lastPronombre.tipoGenerico)
			{
			case TipoDePalabraGenerica.mi:
				if (dialogoDeNombreDeParte.plural && dialogosGenericos.tipoDeRespuestaDeTipoDePalabras.ContainsKey(TipoDePalabraGenerica.miPlural))
				{
					dialogosGenericos.tipoDeRespuestaDeTipoDePalabras[TipoDePalabraGenerica.miPlural]?.TryGetValue(tipoDeRespuesta, out value);
				}
				break;
			case TipoDePalabraGenerica.miPlural:
				if (dialogoDeNombreDeParte.singular && dialogosGenericos.tipoDeRespuestaDeTipoDePalabras.ContainsKey(TipoDePalabraGenerica.mi))
				{
					dialogosGenericos.tipoDeRespuestaDeTipoDePalabras[TipoDePalabraGenerica.mi]?.TryGetValue(tipoDeRespuesta, out value);
				}
				break;
			case TipoDePalabraGenerica.tuyo:
				if (dialogoDeNombreDeParte.plural && dialogosGenericos.tipoDeRespuestaDeTipoDePalabras.ContainsKey(TipoDePalabraGenerica.tuyoPlural))
				{
					dialogosGenericos.tipoDeRespuestaDeTipoDePalabras[TipoDePalabraGenerica.tuyoPlural]?.TryGetValue(tipoDeRespuesta, out value);
				}
				break;
			case TipoDePalabraGenerica.tuyoPlural:
				if (dialogoDeNombreDeParte.singular && dialogosGenericos.tipoDeRespuestaDeTipoDePalabras.ContainsKey(TipoDePalabraGenerica.tuyo))
				{
					dialogosGenericos.tipoDeRespuestaDeTipoDePalabras[TipoDePalabraGenerica.tuyo]?.TryGetValue(tipoDeRespuesta, out value);
				}
				break;
			}
			if (value != null)
			{
				DialogoInfo dialogoInfo = value.Obtener();
				if (dialogoInfo != null)
				{
					lastPronombre.Actualizar(dialogoInfo);
				}
			}
		}

		public int ObtenerEstimulanteID(ICalculoDeEstimulo calculo)
		{
			if (calculo == null)
			{
				throw new ArgumentNullException("calculo", "calculo null reference.");
			}
			if (calculo is ICalculoDeInteracionEstimulanteDeParteEstimulante { estimulanteParte: var estimulanteParte, estimuloBasico: var estimuloBasico })
			{
				switch (estimulanteParte)
				{
				case ParteQuePuedeEstimular.None:
					return 0;
				case ParteQuePuedeEstimular.semen:
					if (estimuloBasico is EstimuloTactilDeSemen)
					{
						return (int)((EstimuloTactilDeSemen)estimuloBasico).tipoDeSemen.GetEstimulanteSemenParticle();
					}
					break;
				}
				if (estimulanteParte == ParteQuePuedeEstimular.propSexToy)
				{
					return ((int?)(estimuloBasico.GetRealEstimulante?.GetComponentInParent<IPertenecibleDeCharacter>()?.inmediateOwner?.GetComponent<IDefinedProp>())?.tipo.GetEstimulanteProp()) ?? ((int)estimulanteParte);
				}
				return (int)estimulanteParte;
			}
			return -1;
		}

		private DialogoInfoParteDelCuerpo ObtenerDialogosDeParteEstimulante(ICalculoDeEstimulo calculo, bool estaHaciendoloEllaMisma)
		{
			if (calculo == null)
			{
				throw new ArgumentNullException("calculo", "calculo null reference.");
			}
			if (calculo is ICalculoDeInteracionEstimulanteDeParteEstimulante { estimulanteParte: var estimulanteParte, estimuloBasico: var estimuloBasico })
			{
				if (estimulanteParte == ParteQuePuedeEstimular.noEspecificada || estimulanteParte == ParteQuePuedeEstimular.None)
				{
					return null;
				}
				if (!Singleton<NombresLocalizadosDePartes>.IsInScene)
				{
					throw new InvalidOperationException();
				}
				NombresLocalizadosDePartes instance = Singleton<NombresLocalizadosDePartes>.instance;
				DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo;
				if (estimulanteParte == ParteQuePuedeEstimular.semen && estimuloBasico is EstimuloTactilDeSemen)
				{
					SemenParticulaQuePuedeEstimular estimulanteSemenParticle = ((EstimuloTactilDeSemen)estimuloBasico).tipoDeSemen.GetEstimulanteSemenParticle();
					dialogoInfoParteDelCuerpo = instance.ObtenerDeCurrentLocalization(estimulanteSemenParticle, estimuloBasico.tipoDeEstimulo);
				}
				else if (estimulanteParte == ParteQuePuedeEstimular.propSexToy)
				{
					IDefinedProp definedProp = estimuloBasico.GetRealEstimulante?.GetComponentInParent<IPertenecibleDeCharacter>()?.inmediateOwner?.GetComponent<IDefinedProp>();
					dialogoInfoParteDelCuerpo = ((definedProp == null) ? instance.ObtenerDeCurrentLocalization(estimulanteParte, estimuloBasico.tipoDeEstimulo) : instance.ObtenerDeCurrentLocalization(definedProp.tipo, estimuloBasico.tipoDeEstimulo));
				}
				else
				{
					dialogoInfoParteDelCuerpo = instance.ObtenerDeCurrentLocalization(estimulanteParte, estimuloBasico.tipoDeEstimulo);
				}
				if (dialogoInfoParteDelCuerpo == null)
				{
					Debug.LogError("error ahead, el dialogo fue nulo, no deberia pasar");
					return null;
				}
				if (!dialogoInfoParteDelCuerpo.plural && !dialogoInfoParteDelCuerpo.singular)
				{
					Debug.LogError("dialogo " + dialogoInfoParteDelCuerpo.seccionado + " no es singular ni plural, debe ser alguno de  los dos");
				}
				return dialogoInfoParteDelCuerpo;
			}
			return null;
		}

		public static string ObternerStringDeKey((int, int, int, int) key, TipoDeStringAccion tipoDeStringAccion, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, bool obtenerPrimero, DireccionDeEstimulo direccion)
		{
			TipoDePalabraGenerica tipoDePalabraGenerica = tipoDeStringAccion.TipoDePalabraDeTipoAccion();
			PalabrasDeDialogosGenericos.DialogosDeLocal dialogosDeLocal = Singleton<PalabrasDeDialogosGenericos>.instance.DialogosDeCurrentLocal();
			Dictionary<(int, int, int, int), DiccionaryEnum<Personalidad.TipoDeRespuestaDeDialogoDeHeroina, ListaDeDialogos>> dictionary = tipoDePalabraGenerica switch
			{
				TipoDePalabraGenerica.accion => dialogosDeLocal.accionesDeTipoDeRespuesta, 
				TipoDePalabraGenerica.accion3Persona => dialogosDeLocal.acciones3PersonaDeTipoDeRespuesta, 
				TipoDePalabraGenerica.accion3PersonaPlural => dialogosDeLocal.acciones3PersonaPluralDeTipoDeRespuesta, 
				TipoDePalabraGenerica.accionConjugada => dialogosDeLocal.accionesConjugadasDeTipoDeRespuesta, 
				TipoDePalabraGenerica.accionPlural => dialogosDeLocal.accionesPluralesDeTipoDeRespuesta, 
				TipoDePalabraGenerica.accionPresente => dialogosDeLocal.accionesPresentesDeTipoDeRespuesta, 
				TipoDePalabraGenerica.accionPasado => dialogosDeLocal.accionesPasadoDeTipoDeRespuesta, 
				_ => throw new ArgumentOutOfRangeException(tipoDePalabraGenerica.ToString()), 
			};
			if (dictionary.ContainsKey(key) && dictionary[key].TryGetValue(tipoDeRespuesta, out var value))
			{
				if (obtenerPrimero)
				{
					return value.ObtenerPrimero().NoMutado((int)direccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				}
				return value.Obtener().NoMutado((int)direccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
			}
			return null;
		}

		public static string ObternerStringDeTipoDeEstimuloTactil(TipoDeStringAccion tipoDeStringAccion, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, DireccionDeEstimulo direccion, TipoDeEstimuloTactil tipoDeEstimuloTactil, bool obtenerPrimero)
		{
			return ObternerStringDeKey((1, (int)direccion, (int)tipoDeEstimuloTactil, 1), tipoDeStringAccion, tipoDeRespuesta, obtenerPrimero, direccion);
		}

		public static string ObternerStringDeTipoDeEstimuloCoital(TipoDeStringAccion tipoDeStringAccion, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, DireccionDeEstimulo direccion, TipoDeEstimuloCoital tipoDeEstimuloCoital, bool obtenerPrimero)
		{
			return ObternerStringDeKey((8, (int)direccion, (int)tipoDeEstimuloCoital, -1), tipoDeStringAccion, tipoDeRespuesta, obtenerPrimero, direccion);
		}

		public static string ObternerStringDeTipoDeEstimuloVisual(TipoDeStringAccion tipoDeStringAccion, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, DireccionDeEstimulo direccion, TipoDeEstimuloVisual tipoDeEstimuloVisual, bool obtenerPrimero)
		{
			return ObternerStringDeKey((3, (int)direccion, (int)tipoDeEstimuloVisual, -1), tipoDeStringAccion, tipoDeRespuesta, obtenerPrimero, direccion);
		}
	}
}
