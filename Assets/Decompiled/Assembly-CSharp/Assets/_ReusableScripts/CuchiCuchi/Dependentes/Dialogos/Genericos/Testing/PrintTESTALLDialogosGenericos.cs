using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Penes;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Textos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Dialogos.Genericos.Testing
{
	public class PrintTESTALLDialogosGenericos : AplicableBehaviour
	{
		public class DebugClases
		{
			private Dictionary<TipoDeProp, DummyProp> m_instanciados = new Dictionary<TipoDeProp, DummyProp>();

			public List<ICalculoDeEstimuloCompleto> calculosTODOS = new List<ICalculoDeEstimuloCompleto>();

			private DummyProp GetDummyProp(TipoDeProp tipo)
			{
				if (!m_instanciados.TryGetValue(tipo, out var value))
				{
					value = new GameObject().AddComponent<DummyProp>();
					value.tipoDeProp = tipo;
					m_instanciados.Add(tipo, value);
				}
				return value;
			}

			public void Init(FemaleChar heroina)
			{
				Placer componentInChildren = heroina.GetComponentInChildren<Placer>();
				Rage componentInChildren2 = heroina.GetComponentInChildren<Rage>();
				Dolor componentInChildren3 = heroina.GetComponentInChildren<Dolor>();
				Decepcion componentInChildren4 = heroina.GetComponentInChildren<Decepcion>();
				ConsentToHero componentInChildren5 = heroina.GetComponentInChildren<ConsentToHero>();
				Arousal componentInChildren6 = heroina.GetComponentInChildren<Arousal>();
				Fear componentInChildren7 = heroina.GetComponentInChildren<Fear>();
				List<Emocion> list = new List<Emocion> { componentInChildren, componentInChildren2, componentInChildren3, componentInChildren4, componentInChildren5, componentInChildren6, componentInChildren7 };
				List<ParteDelCuerpoHumano> list2 = (from ParteDelCuerpoHumano p in typeof(ParteDelCuerpoHumano).GetEnumValoresObject()
					where p.PuedeSerPenetrada()
					select p).ToList();
				HashSet<ParteQuePuedeEstimular> hashSet = new HashSet<ParteQuePuedeEstimular>
				{
					ParteQuePuedeEstimular.ojos,
					ParteQuePuedeEstimular.pene,
					ParteQuePuedeEstimular.propSexToy,
					ParteQuePuedeEstimular.semen
				};
				foreach (ParteQuePuedeEstimular item21 in ParteQuePuedeEstimularHelper.puedenTocar)
				{
					if (item21 == ParteQuePuedeEstimular.None || item21 == ParteQuePuedeEstimular.noEspecificada || item21 == ParteQuePuedeEstimular.semen)
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item22 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
					{
						foreach (Emocion item23 in list)
						{
							if (item21.PuedeGolpear())
							{
								GetTactilPar(out var single, out var _, out var _, out var _, out var _, out var _, item22, item21, esGolpe: true);
								PrintTESTDialogosGenericos.TatilDebug item = new PrintTESTDialogosGenericos.TatilDebug(item23, item21, single, ParteQuePuedeEstimular.None, null);
								calculosTODOS.Add(item);
							}
							GetTactilPar(out var single2, out var NoHandJob2, out var NoHandJobInv2, out var IsHandJob2, out var IsHandJobInv2, out var estimulanteParteInv2, item22, item21, esGolpe: false);
							PrintTESTDialogosGenericos.TatilDebug item2 = new PrintTESTDialogosGenericos.TatilDebug(item23, item21, single2, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item2);
							if (item22.PuedeTactilInvertirse() && estimulanteParteInv2 != ParteQuePuedeEstimular.None && item21 != ParteQuePuedeEstimular.noEspecificada)
							{
								if (NoHandJobInv2.tipoDeEstimuloTactilInvertido != TipoDeEstimuloTactilInvertido.None)
								{
									PrintTESTDialogosGenericos.TatilDebug item3 = new PrintTESTDialogosGenericos.TatilDebug(item23, item21, NoHandJob2, estimulanteParteInv2, NoHandJobInv2);
									calculosTODOS.Add(item3);
								}
								if (IsHandJobInv2.tipoDeEstimuloTactilInvertido != TipoDeEstimuloTactilInvertido.None)
								{
									PrintTESTDialogosGenericos.TatilDebug item4 = new PrintTESTDialogosGenericos.TatilDebug(item23, item21, IsHandJob2, estimulanteParteInv2, IsHandJobInv2);
									calculosTODOS.Add(item4);
								}
							}
						}
					}
				}
				foreach (TipoDeProp item24 in typeof(TipoDeProp).GetEnumValoresObject())
				{
					foreach (ParteDelCuerpoHumano item25 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
					{
						foreach (Emocion item26 in list)
						{
							GetTactilConProp(out var single3, item25, item24, esGolpe: true);
							PrintTESTDialogosGenericos.TatilDebug item5 = new PrintTESTDialogosGenericos.TatilDebug(item26, ParteQuePuedeEstimular.propSexToy, single3, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item5);
							GetTactilConProp(out var single4, item25, item24, esGolpe: false);
							PrintTESTDialogosGenericos.TatilDebug item6 = new PrintTESTDialogosGenericos.TatilDebug(item26, ParteQuePuedeEstimular.propSexToy, single4, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item6);
						}
					}
				}
				foreach (TipoDeSemen item27 in typeof(TipoDeSemen).GetEnumValoresObject())
				{
					foreach (ParteDelCuerpoHumano item28 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
					{
						foreach (Emocion item29 in list)
						{
							GetTactilSemenOnPar(out var single5, item28, item27);
							PrintTESTDialogosGenericos.TatilDebug item7 = new PrintTESTDialogosGenericos.TatilDebug(item29, ParteQuePuedeEstimular.semen, single5, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item7);
						}
					}
					foreach (ParteDelCuerpoHumanoHole item30 in typeof(ParteDelCuerpoHumanoHole).GetEnumValoresObject())
					{
						foreach (Emocion item31 in list)
						{
							GetTactilSemenInPar(out var single6, item30, item27);
							PrintTESTDialogosGenericos.TatilDebug item8 = new PrintTESTDialogosGenericos.TatilDebug(item31, ParteQuePuedeEstimular.semen, single6, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item8);
						}
					}
				}
				foreach (ParteQuePuedeEstimular item32 in ParteQuePuedeEstimularHelper.puedenVer)
				{
					if (item32 == ParteQuePuedeEstimular.None || item32 == ParteQuePuedeEstimular.noEspecificada)
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item33 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
					{
						foreach (Emocion item34 in list)
						{
							GetVisualPar(out var reci, out var dada, item33, item32);
							PrintTESTDialogosGenericos.VisualDebug item9 = new PrintTESTDialogosGenericos.VisualDebug(item34, item32, reci, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item9);
							if (hashSet.Contains(item32))
							{
								PrintTESTDialogosGenericos.VisualDebug item10 = new PrintTESTDialogosGenericos.VisualDebug(item34, item32, dada, ParteQuePuedeEstimular.None, null);
								calculosTODOS.Add(item10);
							}
						}
					}
				}
				foreach (ParteQuePuedeEstimular item35 in ParteQuePuedeEstimularHelper.puedenPenetrar)
				{
					if (item35 == ParteQuePuedeEstimular.None)
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item36 in list2)
					{
						foreach (Emocion item37 in list)
						{
							GetCoitalPenetrantesPar(out var single7, out var doble, out var dobleInv, out var estimulanteParteInv3, item36, item35);
							PrintTESTDialogosGenericos.CoitalDebug item11 = new PrintTESTDialogosGenericos.CoitalDebug(item37, item35, single7, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item11);
							if (estimulanteParteInv3.PuedeSerPenetradoInvertido() && dobleInv.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).PuedePenetrarInvertido())
							{
								PrintTESTDialogosGenericos.CoitalDebug item12 = new PrintTESTDialogosGenericos.CoitalDebug(item37, item35, doble, estimulanteParteInv3, dobleInv);
								calculosTODOS.Add(item12);
							}
						}
					}
				}
				foreach (TipoDeProp item38 in typeof(TipoDeProp).GetEnumValoresObject())
				{
					if (!item38.PuedePenetrar())
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item39 in list2)
					{
						foreach (Emocion item40 in list)
						{
							GetCoitalPropsPar(out var single8, out var doble2, out var dobleInv2, out var estimulanteParteInv4, item39, item38);
							PrintTESTDialogosGenericos.CoitalDebug item13 = new PrintTESTDialogosGenericos.CoitalDebug(item40, ParteQuePuedeEstimular.propSexToy, single8, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item13);
							if (estimulanteParteInv4.PuedeSerPenetradoInvertido() && dobleInv2.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).PuedePenetrarInvertido())
							{
								PrintTESTDialogosGenericos.CoitalDebug item14 = new PrintTESTDialogosGenericos.CoitalDebug(item40, ParteQuePuedeEstimular.propSexToy, doble2, estimulanteParteInv4, dobleInv2);
								calculosTODOS.Add(item14);
							}
						}
					}
				}
				foreach (ParteQuePuedeEstimular item41 in ParteQuePuedeEstimularHelper.puedenManipular)
				{
					if (item41 == ParteQuePuedeEstimular.None || item41 == ParteQuePuedeEstimular.noEspecificada)
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item42 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
					{
						foreach (Emocion item43 in list)
						{
							GetPose(TipoDeEstimulo.ejecucionDePose, out var single9, out var _, out var _, out var _, item42, item41);
							PrintTESTDialogosGenericos.PoseDebugV2 item15 = new PrintTESTDialogosGenericos.PoseDebugV2(item43, item41, single9, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item15);
						}
					}
				}
				foreach (ParteQuePuedeEstimular item44 in ParteQuePuedeEstimularHelper.puedenComunicar)
				{
					if (item44 == ParteQuePuedeEstimular.None || item44 == ParteQuePuedeEstimular.noEspecificada)
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item45 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
					{
						foreach (Emocion item46 in list)
						{
							GetPose(TipoDeEstimulo.peticionEjecucionDePose, out var single10, out var _, out var _, out var _, item45, item44);
							PrintTESTDialogosGenericos.PoseDebugV2 item16 = new PrintTESTDialogosGenericos.PoseDebugV2(item46, item44, single10, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item16);
						}
					}
				}
				foreach (ParteQuePuedeEstimular item47 in ParteQuePuedeEstimularHelper.puedenManipular)
				{
					if (item47 == ParteQuePuedeEstimular.None || item47 == ParteQuePuedeEstimular.noEspecificada)
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item48 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
					{
						if (!item48.TryParce(out var _))
						{
							continue;
						}
						foreach (Emocion item49 in list)
						{
							GetDesvestir(TipoDeEstimulo.desvestidura, out var single11, out var _, out var _, out var _, item48, item47);
							PrintTESTDialogosGenericos.DesvestirDebugV2 item17 = new PrintTESTDialogosGenericos.DesvestirDebugV2(item49, item47, single11, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item17);
						}
					}
				}
				foreach (ParteQuePuedeEstimular item50 in ParteQuePuedeEstimularHelper.puedenComunicar)
				{
					if (item50 == ParteQuePuedeEstimular.None || item50 == ParteQuePuedeEstimular.noEspecificada)
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item51 in typeof(ParteDelCuerpoHumano).GetEnumValoresObject())
					{
						if (!item51.TryParce(out var _))
						{
							continue;
						}
						foreach (Emocion item52 in list)
						{
							GetDesvestir(TipoDeEstimulo.peticionDesvestidura, out var single12, out var _, out var _, out var _, item51, item50);
							PrintTESTDialogosGenericos.DesvestirDebugV2 item18 = new PrintTESTDialogosGenericos.DesvestirDebugV2(item52, item50, single12, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item18);
						}
					}
				}
				foreach (ParteQuePuedeEstimular item53 in ParteQuePuedeEstimularHelper.puedenManipular)
				{
					if (item53 == ParteQuePuedeEstimular.None || item53 == ParteQuePuedeEstimular.noEspecificada)
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item54 in ParteDelCuerpoHumanoHelper.partesDeSkeleto)
					{
						foreach (Emocion item55 in list)
						{
							GetManipular(TipoDeEstimulo.manipulandoBone, out var single13, out var _, out var _, out var _, item54, item53);
							PrintTESTDialogosGenericos.ManipularDebugV2 item19 = new PrintTESTDialogosGenericos.ManipularDebugV2(item55, item53, single13, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item19);
						}
					}
				}
				foreach (ParteQuePuedeEstimular item56 in ParteQuePuedeEstimularHelper.puedenComunicar)
				{
					if (item56 == ParteQuePuedeEstimular.None)
					{
						continue;
					}
					foreach (ParteDelCuerpoHumano item57 in ParteDelCuerpoHumanoHelper.partesDeSkeleto)
					{
						foreach (Emocion item58 in list)
						{
							GetManipular(TipoDeEstimulo.guiandoBone, out var single14, out var _, out var _, out var _, item57, item56);
							PrintTESTDialogosGenericos.ManipularDebugV2 item20 = new PrintTESTDialogosGenericos.ManipularDebugV2(item58, item56, single14, ParteQuePuedeEstimular.None, null);
							calculosTODOS.Add(item20);
						}
					}
				}
				static void GetCoitalPenetrantesPar(out EstimuloPenetrante reference, out EstimuloPenetrante reference3, out EstimuloPenetrante reference4, out ParteQuePuedeEstimular reference2, ParteDelCuerpoHumano parte, ParteQuePuedeEstimular estimulanteParte)
				{
					reference = new EstimuloPenetrante();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada(parte);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = TipoDeEstimulo.coital;
					reference.EstimuloSoloUsaPrioridadesFixed();
					reference.tipoDeEstimuloCoital = estimulanteParte.ObtenerTipoDeEstimuloCoital();
					ParteDelCuerpoHumano parte2 = estimulanteParte.Switch();
					reference2 = reference.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).SwitchVagAnusComtibilidad();
					reference3 = new EstimuloPenetrante();
					((IInteracionEstimulanteReutilizable)reference3).GenerateNewID();
					reference.ignorarWarnings = true;
					reference.CopiarA(reference3, convinarPartesEstimuladas: false);
					reference4 = new EstimuloPenetrante();
					reference4.AddParteEstimulada(parte2);
					reference4.tipo = DireccionDeEstimulo.dada;
					reference4.tipoDeEstimulo = TipoDeEstimulo.coital;
					reference4.EstimuloSoloUsaPrioridadesFixed();
					reference4.tipoDeEstimuloCoital = estimulanteParte.ObtenerTipoDeEstimuloCoital();
					((IInteracionEstimulanteReutilizable)reference4).GenerateNewID();
					((IInteracionEstimulanteInversible)reference4).SetAsInvertedCopy((IInteracionEstimulanteBasica)reference3);
				}
				void GetCoitalPropsPar(out EstimuloPenetrante reference, out EstimuloPenetrante reference3, out EstimuloPenetrante reference4, out ParteQuePuedeEstimular reference2, ParteDelCuerpoHumano parte, TipoDeProp tipoDeProp)
				{
					reference = new EstimuloPenetrante();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada(parte);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = TipoDeEstimulo.coital;
					reference.EstimuloSoloUsaPrioridadesFixed();
					reference.ForzarEstimulante(GetDummyProp(tipoDeProp));
					reference.tipoDeEstimuloCoital = ParteQuePuedeEstimular.propSexToy.ObtenerTipoDeEstimuloCoital();
					reference.tipoDeProp = tipoDeProp;
					ParteDelCuerpoHumano parte2 = ParteQuePuedeEstimular.propSexToy.Switch();
					reference2 = reference.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).SwitchVagAnusComtibilidad();
					reference3 = new EstimuloPenetrante();
					((IInteracionEstimulanteReutilizable)reference3).GenerateNewID();
					reference.ignorarWarnings = true;
					reference.CopiarA(reference3, convinarPartesEstimuladas: false);
					reference4 = new EstimuloPenetrante();
					reference4.AddParteEstimulada(parte2);
					reference4.tipo = DireccionDeEstimulo.dada;
					reference4.tipoDeEstimulo = TipoDeEstimulo.coital;
					reference4.EstimuloSoloUsaPrioridadesFixed();
					reference4.tipoDeEstimuloCoital = ParteQuePuedeEstimular.propSexToy.ObtenerTipoDeEstimuloCoital();
					reference4.ForzarEstimulado(GetDummyProp(tipoDeProp));
					reference4.tipoDeProp = tipoDeProp;
					((IInteracionEstimulanteReutilizable)reference4).GenerateNewID();
					((IInteracionEstimulanteInversible)reference4).SetAsInvertedCopy((IInteracionEstimulanteBasica)reference3);
				}
				static void GetDesvestir(TipoDeEstimulo tipoDeEstimulo, out EstimuloPorDesvestir reference, out EstimuloPorDesvestir reference3, out EstimuloPorDesvestir reference4, out ParteQuePuedeEstimular reference2, ParteDelCuerpoHumano parte, ParteQuePuedeEstimular estimulanteParte)
				{
					reference = new EstimuloPorDesvestir();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada(parte);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = tipoDeEstimulo;
					reference.EstimuloSoloUsaPrioridadesFixed();
					ParteDelCuerpoHumano parte2 = estimulanteParte.Switch();
					reference2 = reference.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).SwitchVagAnusComtibilidad();
					reference3 = new EstimuloPorDesvestir();
					((IInteracionEstimulanteReutilizable)reference3).GenerateNewID();
					reference.ignorarWarnings = true;
					reference.CopiarA(reference3, convinarPartesEstimuladas: false);
					reference4 = new EstimuloPorDesvestir();
					reference4.AddParteEstimulada(parte2);
					reference4.tipo = DireccionDeEstimulo.dada;
					reference4.tipoDeEstimulo = tipoDeEstimulo;
					reference4.EstimuloSoloUsaPrioridadesFixed();
					((IInteracionEstimulanteReutilizable)reference4).GenerateNewID();
					((IInteracionEstimulanteInversible)reference4).SetAsInvertedCopy((IInteracionEstimulanteBasica)reference3);
				}
				static void GetManipular(TipoDeEstimulo tipoDeEstimulo, out EstimuloPorManipulacionDeBone reference, out EstimuloPorManipulacionDeBone reference3, out EstimuloPorManipulacionDeBone reference4, out ParteQuePuedeEstimular reference2, ParteDelCuerpoHumano parte, ParteQuePuedeEstimular estimulanteParte)
				{
					reference = new EstimuloPorManipulacionDeBone();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada(parte);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = tipoDeEstimulo;
					reference.EstimuloSoloUsaPrioridadesFixed();
					ParteDelCuerpoHumano parte2 = estimulanteParte.Switch();
					reference2 = reference.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).SwitchVagAnusComtibilidad();
					reference3 = new EstimuloPorManipulacionDeBone();
					((IInteracionEstimulanteReutilizable)reference3).GenerateNewID();
					reference.ignorarWarnings = true;
					reference.CopiarA(reference3, convinarPartesEstimuladas: false);
					reference4 = new EstimuloPorManipulacionDeBone();
					reference4.AddParteEstimulada(parte2);
					reference4.tipo = DireccionDeEstimulo.dada;
					reference4.tipoDeEstimulo = tipoDeEstimulo;
					reference4.EstimuloSoloUsaPrioridadesFixed();
					((IInteracionEstimulanteReutilizable)reference4).GenerateNewID();
					((IInteracionEstimulanteInversible)reference4).SetAsInvertedCopy((IInteracionEstimulanteBasica)reference3);
				}
				static void GetPose(TipoDeEstimulo tipoDeEstimulo, out EstimuloPorCambiarPose reference, out EstimuloPorCambiarPose reference3, out EstimuloPorCambiarPose reference4, out ParteQuePuedeEstimular reference2, ParteDelCuerpoHumano parte, ParteQuePuedeEstimular estimulanteParte)
				{
					reference = new EstimuloPorCambiarPose();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada(parte);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = tipoDeEstimulo;
					reference.EstimuloSoloUsaPrioridadesFixed();
					ParteDelCuerpoHumano parte2 = estimulanteParte.Switch();
					reference2 = reference.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).SwitchVagAnusComtibilidad();
					reference3 = new EstimuloPorCambiarPose();
					((IInteracionEstimulanteReutilizable)reference3).GenerateNewID();
					reference.ignorarWarnings = true;
					reference.CopiarA(reference3, convinarPartesEstimuladas: false);
					reference4 = new EstimuloPorCambiarPose();
					reference4.AddParteEstimulada(parte2);
					reference4.tipo = DireccionDeEstimulo.dada;
					reference4.tipoDeEstimulo = tipoDeEstimulo;
					reference4.EstimuloSoloUsaPrioridadesFixed();
					((IInteracionEstimulanteReutilizable)reference4).GenerateNewID();
					((IInteracionEstimulanteInversible)reference4).SetAsInvertedCopy((IInteracionEstimulanteBasica)reference3);
				}
				void GetTactilConProp(out EstimuloTactil reference, ParteDelCuerpoHumano parte, TipoDeProp tipo4, bool esGolpe)
				{
					reference = new EstimuloTactil();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada(parte);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = TipoDeEstimulo.tactil;
					reference.ForzarEstimulante(GetDummyProp(tipo4));
					reference.EstimuloSoloUsaPrioridadesFixed();
					reference.SetTipoDeEstimuloTactil(reference.ObtenerTipoDeEstimuloTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, ParteQuePuedeEstimular.propSexToy, esGolpe));
				}
				static void GetTactilPar(out EstimuloTactil reference, out EstimuloTactil reference3, out EstimuloTactil reference4, out EstimuloTactil reference5, out EstimuloTactil reference6, out ParteQuePuedeEstimular reference2, ParteDelCuerpoHumano parte, ParteQuePuedeEstimular estimulanteParte, bool esGolpe)
				{
					reference = new EstimuloTactil();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada(parte);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = TipoDeEstimulo.tactil;
					reference.EstimuloSoloUsaPrioridadesFixed();
					reference.SetTipoDeEstimuloTactil(reference.ObtenerTipoDeEstimuloTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, estimulanteParte, esGolpe));
					ParteDelCuerpoHumano parteDelCuerpoHumano3 = estimulanteParte.Switch();
					reference2 = reference.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).SwitchVagAnusComtibilidad();
					reference3 = new EstimuloTactil();
					((IInteracionEstimulanteReutilizable)reference3).GenerateNewID();
					reference.ignorarWarnings = true;
					reference.CopiarA(reference3, convinarPartesEstimuladas: false);
					reference4 = new EstimuloTactil();
					reference4.AddParteEstimulada(parteDelCuerpoHumano3);
					reference4.tipo = DireccionDeEstimulo.dada;
					reference4.tipoDeEstimulo = TipoDeEstimulo.tactil;
					reference4.EstimuloSoloUsaPrioridadesFixed();
					reference4.SetTipoDeEstimuloTactil(reference4.ObtenerTipoDeEstimuloTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, estimulanteParte, esGolpe));
					reference4.SetTipoDeEstimuloTactil(reference2.ObtenerTipoDeEstimuloTactil(parteDelCuerpoHumano3, esHandjob: false));
					((IInteracionEstimulanteReutilizable)reference4).GenerateNewID();
					((IInteracionEstimulanteInversible)reference4).SetAsInvertedCopy((IInteracionEstimulanteBasica)reference3);
					ParteDelCuerpoHumano parteDelCuerpoHumano4 = estimulanteParte.Switch();
					reference2 = reference.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).SwitchVagAnusComtibilidad();
					reference5 = new EstimuloTactil();
					((IInteracionEstimulanteReutilizable)reference5).GenerateNewID();
					reference.ignorarWarnings = true;
					reference.CopiarA(reference5, convinarPartesEstimuladas: false);
					reference6 = new EstimuloTactil();
					reference6.AddParteEstimulada(parteDelCuerpoHumano4);
					reference6.tipo = DireccionDeEstimulo.dada;
					reference6.tipoDeEstimulo = TipoDeEstimulo.tactil;
					reference6.EstimuloSoloUsaPrioridadesFixed();
					reference6.SetTipoDeEstimuloTactil(reference6.ObtenerTipoDeEstimuloTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, estimulanteParte, esGolpe));
					reference6.SetTipoDeEstimuloTactil(reference2.ObtenerTipoDeEstimuloTactil(parteDelCuerpoHumano4, esHandjob: true));
					((IInteracionEstimulanteReutilizable)reference6).GenerateNewID();
					((IInteracionEstimulanteInversible)reference6).SetAsInvertedCopy((IInteracionEstimulanteBasica)reference5);
				}
				static void GetTactilSemenInPar(out EstimuloTactilDeSemen reference, ParteDelCuerpoHumanoHole parteDelCuerpoHumanoHole, TipoDeSemen tipoDeSemen)
				{
					reference = new EstimuloTactilDeSemen();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada((ParteDelCuerpoHumano)parteDelCuerpoHumanoHole);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = TipoDeEstimulo.tactil;
					reference.tipoDeSemen = tipoDeSemen;
					reference.penetrando = (ParteDelCuerpoHumano)parteDelCuerpoHumanoHole;
					reference.EstimuloSoloUsaPrioridadesFixed();
					reference.SetTipoDeEstimuloTactil(reference.ObtenerTipoDeEstimuloTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, ParteQuePuedeEstimular.semen, esGolpe: false));
				}
				static void GetTactilSemenOnPar(out EstimuloTactilDeSemen reference, ParteDelCuerpoHumano parte, TipoDeSemen tipoDeSemen)
				{
					reference = new EstimuloTactilDeSemen();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada(parte);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = TipoDeEstimulo.tactil;
					reference.tipoDeSemen = tipoDeSemen;
					reference.EstimuloSoloUsaPrioridadesFixed();
					reference.SetTipoDeEstimuloTactil(reference.ObtenerTipoDeEstimuloTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, ParteQuePuedeEstimular.semen, esGolpe: false));
				}
				static void GetVisualPar(out EstimuloVisual reference, out EstimuloVisual reference2, ParteDelCuerpoHumano parte, ParteQuePuedeEstimular estimulanteParte)
				{
					reference = new EstimuloVisual();
					((IInteracionEstimulanteReutilizable)reference).GenerateNewID();
					reference.AddParteEstimulada(parte);
					reference.tipo = DireccionDeEstimulo.recibida;
					reference.tipoDeEstimulo = TipoDeEstimulo.visual;
					reference.EstimuloSoloUsaPrioridadesFixed();
					reference.SetTipoDeEstimuloVisual(estimulanteParte.ObtenerTipoDeEstimuloVisual());
					reference2 = new EstimuloVisual();
					((IInteracionEstimulanteReutilizable)reference2).GenerateNewID();
					reference2.AddParteEstimulada(parte);
					reference2.tipo = DireccionDeEstimulo.recibida;
					reference2.tipoDeEstimulo = TipoDeEstimulo.visual;
					reference2.EstimuloSoloUsaPrioridadesFixed();
					reference2.SetTipoDeEstimuloVisual(estimulanteParte.ObtenerTipoDeEstimuloVisual());
				}
			}
		}

		public readonly string pathExport = Path.Combine("DEBUG_PRINT", "Generics");

		public const string debugName = "DialogosPrintedDEBUG.txt";

		public const string unicosName = "DialogosUnicosOriginales.txt";

		public const string keysName = "DialogosKeyToUnico.txt";

		[ReadOnlyUI]
		[SerializeField]
		private int m_totalDeLineasUnicas;

		[ReadOnlyUI]
		[SerializeField]
		private int m_totalDeKeys;

		public FemaleChar target;

		public bool exportDebugTXT = true;

		public bool abort;

		public List<DialogosLocalizadosGenericos> mapas = new List<DialogosLocalizadosGenericos>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (!Application.isEditor)
			{
				Debug.LogError("Clase " + GetType().Name + " es SOLO para editor");
				UnityEngine.Object.Destroy(this);
				return;
			}
			if (!Application.isEditor && !Debug.isDebugBuild)
			{
				UnityEngine.Object.Destroy(this);
			}
			int num = Marshal.SizeOf<SMAGenericTranslationKey>();
			Debug.Log($"Tamaño con Marshal: {num} bytes");
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (Application.isEditor)
			{
				if (target == null)
				{
					target = UnityEngine.Object.FindObjectOfType<TargetChar>().character as FemaleChar;
				}
				if (target == null)
				{
					throw new ArgumentNullException("target", "target null reference.");
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Buscar TODOS los Mapas",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			List<DialogosLocalizadosGenericos> source = PrintTESTDialogosGenericos.CargarTodosLosMapas();
			HashSet<DialogosLocalizadosGenericos> noValidos = new HashSet<DialogosLocalizadosGenericos>(Singleton<GeneradorDeDialogosGenericosDeInteracciones>.instance.GetDialogosGenericos());
			mapas = source.Where((DialogosLocalizadosGenericos m) => !noValidos.Contains(m) && !m.name.Contains("exclamacion", StringComparison.InvariantCultureIgnoreCase)).ToList();
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			foreach (DialogosLocalizadosGenericos item in PrintTESTDialogosGenericos.CargarTodosLosMapas())
			{
				((IDialogosLocalizadosGenericosKeyGenerator)item).GenerateKey();
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Generar IDs(obsoleto, map id nunca se uso)",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Print",
				editorTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			if (!(target == null) && Application.isEditor)
			{
				abort = false;
				StartCoroutine(PrintRutine());
			}
		}

		private IEnumerator PrintRutine()
		{
			DebugClases de = new DebugClases();
			de.Init(target);
			m_totalDeLineasUnicas = 0;
			m_totalDeKeys = 0;
			ObtenerDialogosUtil NoAutoInteraction = new ObtenerDialogosUtil(null, this)
			{
				forcedEnAutoInteraccion = false
			};
			ObtenerDialogosUtil AutoInteraction = new ObtenerDialogosUtil(null, this)
			{
				forcedEnAutoInteraccion = true
			};
			foreach (DialogosLocalizadosGenericos mapaGenerico in mapas)
			{
				if (mapaGenerico.ParaCultura(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id))
				{
					yield return null;
					if (abort)
					{
						abort = false;
						yield break;
					}
					yield return AppendListaDeDialogoRutine(pathExport, mapaGenerico, NoAutoInteraction, AutoInteraction, de.calculosTODOS);
				}
			}
			Debug.Log("TERMINADO");
		}

		private IEnumerator AppendListaDeDialogoRutine(string path, DialogosLocalizadosGenericos mapaGenerico, ObtenerDialogosUtil utilNoAuto, ObtenerDialogosUtil utilAuto, List<ICalculoDeEstimuloCompleto> calculosTODOS)
		{
			if (!mapaGenerico.IsValid() || mapaGenerico.dialogosInfo.Count == 0)
			{
				yield break;
			}
			string lastTypeName = null;
			StreamWriter debugWriter = null;
			StreamWriter unicosWriter = null;
			StreamWriter keysWriter = null;
			Dictionary<string, int> unicosSet = null;
			HashSet<SMAGenericTranslationKey> keysSet = null;
			int cc = -1;
			foreach (ICalculoDeEstimuloCompleto calulo in calculosTODOS)
			{
				cc++;
				if (cc > 0 && cc % 1000 == 0)
				{
					yield return null;
					if (abort)
					{
						yield break;
					}
				}
				string text = calulo.estimuloBasico.tipoDeEstimulo.ToString();
				if (lastTypeName == null || lastTypeName != text)
				{
					debugWriter?.Dispose();
					unicosWriter?.Dispose();
					keysWriter?.Dispose();
					lastTypeName = text;
					yield return null;
					if (abort)
					{
						yield break;
					}
					string text2 = Path.Combine(path, mapaGenerico.name, lastTypeName, "DialogosPrintedDEBUG.txt");
					Debug.Log("usando nueva file: " + text2);
					string directoryName = Path.GetDirectoryName(text2);
					if (!string.IsNullOrEmpty(directoryName))
					{
						Directory.CreateDirectory(directoryName);
					}
					unicosSet = new Dictionary<string, int>();
					keysSet = new HashSet<SMAGenericTranslationKey>();
					if (exportDebugTXT)
					{
						debugWriter = new StreamWriter(text2);
					}
					unicosWriter = new StreamWriter(Path.Combine(path, mapaGenerico.name, lastTypeName, "DialogosUnicosOriginales.txt"));
					keysWriter = new StreamWriter(Path.Combine(path, mapaGenerico.name, lastTypeName, "DialogosKeyToUnico.txt"));
					debugWriter?.Write("**MAP: ");
					debugWriter?.WriteLine(mapaGenerico.name);
				}
				for (int i = 0; i < 2; i++)
				{
					bool flag = ((i != 0) ? true : false);
					ObtenerDialogosUtil obtenerDialogosUtil = (flag ? utilAuto : utilNoAuto);
					if (flag && !calulo.EstimuloInvertidoEsValido())
					{
						continue;
					}
					debugWriter?.WriteLine("\t\t********");
					debugWriter?.Write(lastTypeName);
					debugWriter?.Write(" -> ");
					debugWriter?.Write("Emo: ");
					debugWriter?.Write(calulo.emocion.reaccion.ToString());
					debugWriter?.Write(" |Auto Estimulo: ");
					debugWriter?.Write(flag);
					debugWriter?.Write(" |estimulante: ");
					debugWriter?.Write(calulo.estimulanteParte.ToString());
					debugWriter?.Write(" |estimulada: ");
					debugWriter?.Write(calulo.estimuloBasico.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString());
					debugWriter?.Write(" |tipo: ");
					debugWriter?.Write(calulo.estimuloBasico.tipoDeEstimulo.ToString());
					debugWriter?.Write(" |Subtipo: ");
					debugWriter?.WriteLine(obtenerDialogosUtil.GetTipoSegundarioKey(calulo).ToString());
					foreach (Personalidad.TipoDeRespuestaDeDialogoDeHeroina item in typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumValoresLimpiosObject())
					{
						debugWriter?.Write("\t****personalidad: ");
						debugWriter?.WriteLine(item.ToString());
						for (int j = 0; j < mapaGenerico.dialogosInfo.Count; j++)
						{
							bool flag2 = false;
							DialogoInfoGenerico dialogoInfoGenerico = mapaGenerico.dialogosInfo[j];
							if (dialogoInfoGenerico.Contiene(TipoDePalabraGenerica.sufijo) || dialogoInfoGenerico.Contiene(TipoDePalabraGenerica.prefijo))
							{
								continue;
							}
							debugWriter?.Write("\t\t****Generic text: ");
							debugWriter?.WriteLine(dialogoInfoGenerico.seccionado);
							HashSet<int> hashSet = new HashSet<int>();
							if (dialogoInfoGenerico.Contiene(TipoDePalabraGenerica.intensidadAdjetivo) || dialogoInfoGenerico.Contiene(TipoDePalabraGenerica.intensidadAdverbio))
							{
								switch (calulo.estimuloBasico.tipoDeEstimulo)
								{
								case TipoDeEstimulo.tactil:
									hashSet.Add(0);
									hashSet.Add(1);
									hashSet.Add(-1);
									hashSet.Add(2);
									hashSet.Add(-2);
									break;
								case TipoDeEstimulo.coital:
									hashSet.Add(0);
									hashSet.Add(1);
									hashSet.Add(-1);
									hashSet.Add(2);
									hashSet.Add(-2);
									hashSet.Add(4);
									hashSet.Add(-4);
									hashSet.Add(3);
									hashSet.Add(-3);
									break;
								default:
									hashSet.Add(0);
									break;
								}
							}
							else
							{
								hashSet.Add(0);
							}
							foreach (TipoDeIntensidad item2 in typeof(TipoDeIntensidad).GetEnumValoresObject())
							{
								int num = (int)item2;
								if (hashSet.Contains(num))
								{
									debugWriter?.Write("\t\t****Intensidad ");
									debugWriter?.Write(item2);
									debugWriter?.WriteLine(": ");
									flag2 |= AppendCalculo(mapaGenerico.ID, num, flag, ObtenerDialogosUtil.EsEmocion(dialogoInfoGenerico) ? ((int?)null) : new int?(-1), dialogoInfoGenerico, obtenerDialogosUtil, calulo, item, debugWriter, unicosWriter, keysWriter, unicosSet, keysSet);
								}
							}
						}
					}
				}
			}
			debugWriter?.Dispose();
			unicosWriter?.Dispose();
			keysWriter?.Dispose();
		}

		private bool AppendCalculo(int mapaID, int Intensidad, bool esAutoInter, int? emocionOverride, DialogoInfoGenerico dialogo, ObtenerDialogosUtil util, ICalculoDeEstimuloCompleto calulo, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, StreamWriter debugWriter, StreamWriter unicosWriter, StreamWriter keysWriter, Dictionary<string, int> unicosSet, HashSet<SMAGenericTranslationKey> keysSet)
		{
			string text = ((IDialogoInfoTextMods)dialogo).text;
			if ((calulo.emocion.reaccion == ReaccionHumana.placer && text.Contains("orgasm", StringComparison.InvariantCultureIgnoreCase)) || text.Contains("coming", StringComparison.InvariantCultureIgnoreCase))
			{
				calulo.causoMaxValue = true;
			}
			else
			{
				calulo.causoMaxValue = false;
			}
			if (!util.TryActualizarDialogoGenerico(out var resultado, out var _, null, dialogo, calulo, null, Intensidad, tipoDeRespuesta, ignorarRedundancia: false, ignorarContextoErrado: false, ignorarFallos: true))
			{
				debugWriter?.WriteLine(resultado.ToString().ToUpperInvariant());
				return false;
			}
			InteracionEstimulanteBasica interacionEstimulanteBasica = calulo?.estimuloBasico;
			InteracionEstimulanteBasica interacionEstimulanteBasica2 = ((!esAutoInter || interacionEstimulanteBasica == null || !interacionEstimulanteBasica.tieneCopiaInvertida) ? interacionEstimulanteBasica : calulo?.estimuloInvertidoBasico);
			int tipoSegundarioKey = util.GetTipoSegundarioKey(calulo);
			int estimulante = util.ObtenerEstimulanteID(calulo);
			ParteDelCuerpoHumano estimulada = ReactorSegundario.PartePrincipalEstimulada(calulo, usarInvertido: false);
			SMAGenericTranslationKey item = new SMAGenericTranslationKey(tipoSegundarioKey, Convert.ToInt32(esAutoInter), emocionOverride.HasValue ? emocionOverride.Value : ((int)calulo.emocion.reaccion), Convert.ToInt32(calulo.emocion.reaccion.EsPositiva()), estimulante, (int)estimulada, (int)interacionEstimulanteBasica2.tipo, Intensidad, (int)tipoDeRespuesta, -1, -1);
			if (!Singleton<DiccionarioDeSinonimos>.IsInScene || !Singleton<DiccionarioDeSinonimos>.instance.EsMutable(dialogo))
			{
				string text2 = dialogo.NoMutado((int)interacionEstimulanteBasica2.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				debugWriter?.WriteLine(text2);
				if (!unicosSet.TryGetValue(text2, out var value))
				{
					value = unicosSet.Count;
					unicosSet.Add(text2, value);
					unicosWriter.WriteLine(text2);
					m_totalDeLineasUnicas++;
				}
				if (keysSet.Add(item))
				{
					string text3 = item.SubTipo + "|" + item.EsAutoInter + "|" + item.Emocion + "|" + item.EmocionPositiva + "|" + item.Estimulante + "|" + item.Estimulada + "|" + item.Direccion + "|" + item.Intensidad + "|" + item.Personalidad + "|" + item.RestriccionDeEdad + "|" + item.Sexo;
					keysWriter.WriteLine(text3 + "\t" + value);
					m_totalDeKeys++;
				}
				return true;
			}
			foreach (RestriccionDeEdad item2 in typeof(RestriccionDeEdad).GetEnumValoresObject())
			{
				foreach (Sexo item3 in typeof(Sexo).GetEnumValoresObject())
				{
					string text4 = dialogo.Mutado(Singleton<DiccionarioDeSinonimos>.instance.mutadorConRestriccion, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id, item2, calulo.ObtenerDireccionParaDialogosV2(), item3);
					debugWriter?.WriteLine(text4);
					if (!unicosSet.TryGetValue(text4, out var value2))
					{
						value2 = unicosSet.Count;
						unicosSet.Add(text4, value2);
						unicosWriter.WriteLine(text4);
						m_totalDeLineasUnicas++;
					}
					item.RestriccionDeEdad = (sbyte)item2;
					item.Sexo = (sbyte)item3;
					if (keysSet.Add(item))
					{
						string text5 = item.SubTipo + "|" + item.EsAutoInter + "|" + item.Emocion + "|" + item.EmocionPositiva + "|" + item.Estimulante + "|" + item.Estimulada + "|" + item.Direccion + "|" + item.Intensidad + "|" + item.Personalidad + "|" + item.RestriccionDeEdad + "|" + item.Sexo;
						keysWriter.WriteLine(text5 + "\t" + value2);
						m_totalDeKeys++;
					}
				}
			}
			return true;
		}
	}
}
