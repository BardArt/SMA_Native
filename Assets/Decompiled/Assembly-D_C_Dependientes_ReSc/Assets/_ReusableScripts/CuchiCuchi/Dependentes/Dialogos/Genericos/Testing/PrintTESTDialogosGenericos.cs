using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Estimulos.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.UmbralesV2;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Globales.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Dialogos.Genericos.Testing
{
	public class PrintTESTDialogosGenericos : AplicableBehaviour
	{
		public class DebugClases
		{
			public List<ICalculoDeEstimuloTactil> tactilesRecibidas = new List<ICalculoDeEstimuloTactil>();

			public List<ICalculoDeEstimuloTactil> tactilesDadas = new List<ICalculoDeEstimuloTactil>();

			public List<ICalculoDeEstimuloVisual> visualRecibidas = new List<ICalculoDeEstimuloVisual>();

			public List<ICalculoDeEstimuloVisual> visualDadas = new List<ICalculoDeEstimuloVisual>();

			public List<ICalculoDeEstimuloCoitalHole> coitalRecibidas = new List<ICalculoDeEstimuloCoitalHole>();

			public List<ICalculoDeEstimuloCoitalHole> coitalDadas = new List<ICalculoDeEstimuloCoitalHole>();

			public List<ICalculoDeEstimuloPorCambioDePose> peticionExponerRecibidas = new List<ICalculoDeEstimuloPorCambioDePose>();

			public List<ICalculoDeEstimuloPorCambioDePose> peticionExponerDadas = new List<ICalculoDeEstimuloPorCambioDePose>();

			public List<ICalculoDeEstimuloPorMovimientoDeBones> peticionMoverRecibidas = new List<ICalculoDeEstimuloPorMovimientoDeBones>();

			public List<ICalculoDeEstimuloPorMovimientoDeBones> peticionMoverDadas = new List<ICalculoDeEstimuloPorMovimientoDeBones>();

			public List<ICalculoDeEstimuloPorCambioDePose> exponerRecibidas = new List<ICalculoDeEstimuloPorCambioDePose>();

			public List<ICalculoDeEstimuloPorCambioDePose> exponerDadas = new List<ICalculoDeEstimuloPorCambioDePose>();

			public List<ICalculoDeEstimuloPorMovimientoDeBones> manipularRecibidas = new List<ICalculoDeEstimuloPorMovimientoDeBones>();

			public List<ICalculoDeEstimuloPorMovimientoDeBones> manipularDadas = new List<ICalculoDeEstimuloPorMovimientoDeBones>();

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
				List<ParteQuePuedeEstimular> obj = new List<ParteQuePuedeEstimular>
				{
					ParteQuePuedeEstimular.manos,
					ParteQuePuedeEstimular.boca,
					ParteQuePuedeEstimular.lengua,
					ParteQuePuedeEstimular.pene,
					ParteQuePuedeEstimular.semen,
					ParteQuePuedeEstimular.torzo,
					ParteQuePuedeEstimular.piernas,
					ParteQuePuedeEstimular.propSexToy
				};
				List<ParteQuePuedeEstimular> list2 = new List<ParteQuePuedeEstimular>
				{
					ParteQuePuedeEstimular.ojos,
					ParteQuePuedeEstimular.propSexToy
				};
				List<ParteDelCuerpoHumano> list3 = new List<ParteDelCuerpoHumano>
				{
					ParteDelCuerpoHumano.ano,
					ParteDelCuerpoHumano.vag,
					ParteDelCuerpoHumano.bocaInterno
				};
				List<ParteQuePuedeEstimular> list4 = new List<ParteQuePuedeEstimular>
				{
					ParteQuePuedeEstimular.pene,
					ParteQuePuedeEstimular.dedo,
					ParteQuePuedeEstimular.propSexToy
				};
				foreach (ParteQuePuedeEstimular item15 in obj)
				{
					if (item15 == ParteQuePuedeEstimular.None || item15 == ParteQuePuedeEstimular.noEspecificada)
					{
						continue;
					}
					foreach (Emocion item16 in list)
					{
						for (int i = 0; i < 3; i++)
						{
							bool esGolpe = i == 2;
							ParteDelCuerpoHumano parte = (i.IsLastIndex(3) ? ParteDelCuerpoHumanoHelper.holes.RandomItemReadOnly() : ((ParteDelCuerpoHumano)typeof(ParteDelCuerpoHumano).GetEnumRandom()));
							EstimuloTactil estimuloTactil2;
							EstimuloTactil estimuloTactil = (estimuloTactil2 = new EstimuloTactil());
							((IInteracionEstimulanteReutilizable)estimuloTactil).GenerateNewID();
							estimuloTactil.AddParteEstimulada(parte);
							estimuloTactil.tipo = DireccionDeEstimulo.recibida;
							estimuloTactil.tipoDeEstimulo = TipoDeEstimulo.tactil;
							estimuloTactil.EstimuloSoloUsaPrioridadesFixed();
							estimuloTactil.SetTipoDeEstimuloTactil(estimuloTactil.ObtenerTipoDeEstimuloTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, item15, esGolpe));
							TatilDebug item = new TatilDebug(item16, item15, estimuloTactil, ParteQuePuedeEstimular.None, null);
							tactilesRecibidas.Add(item);
							ParteDelCuerpoHumano parteDelCuerpoHumano = ((UnityEngine.Random.value > 0.75f) ? ParteDelCuerpoHumano.pene : item15.Switch());
							ParteQuePuedeEstimular parteQuePuedeEstimular = ((UnityEngine.Random.value > 0.5f) ? ParteQuePuedeEstimular.manos : estimuloTactil2.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).Switch());
							EstimuloTactil estimuloTactil3 = new EstimuloTactil();
							((IInteracionEstimulanteReutilizable)estimuloTactil3).GenerateNewID();
							estimuloTactil2.CopiarA(estimuloTactil3, convinarPartesEstimuladas: false);
							EstimuloTactil estimuloTactil4 = new EstimuloTactil();
							estimuloTactil4.AddParteEstimulada(parteDelCuerpoHumano);
							estimuloTactil4.tipo = DireccionDeEstimulo.dada;
							estimuloTactil4.tipoDeEstimulo = TipoDeEstimulo.tactil;
							estimuloTactil4.EstimuloSoloUsaPrioridadesFixed();
							estimuloTactil4.SetTipoDeEstimuloTactil(estimuloTactil4.ObtenerTipoDeEstimuloTactil(PrioridadDeParteDelCuerpoHumanoContexto.@fixed, item15, esGolpe));
							estimuloTactil4.SetTipoDeEstimuloTactil(parteQuePuedeEstimular.ObtenerTipoDeEstimuloTactil(parteDelCuerpoHumano));
							((IInteracionEstimulanteReutilizable)estimuloTactil4).GenerateNewID();
							((IInteracionEstimulanteInversible)estimuloTactil4).SetAsInvertedCopy((IInteracionEstimulanteBasica)estimuloTactil3);
							TatilDebug item2 = new TatilDebug(item16, item15, estimuloTactil3, parteQuePuedeEstimular, estimuloTactil4);
							tactilesDadas.Add(item2);
						}
					}
				}
				foreach (ParteQuePuedeEstimular item17 in list2)
				{
					foreach (Emocion item18 in list)
					{
						for (int j = 0; j < 3; j++)
						{
							ParteDelCuerpoHumano parte2 = (j.IsLastIndex(3) ? ParteDelCuerpoHumanoHelper.holes.RandomItemReadOnly() : ((ParteDelCuerpoHumano)typeof(ParteDelCuerpoHumano).GetEnumRandom()));
							EstimuloVisual estimuloVisual2;
							EstimuloVisual estimuloVisual = (estimuloVisual2 = new EstimuloVisual());
							((IInteracionEstimulanteReutilizable)estimuloVisual).GenerateNewID();
							estimuloVisual.AddParteEstimulada(parte2);
							estimuloVisual.tipo = DireccionDeEstimulo.recibida;
							estimuloVisual.tipoDeEstimulo = TipoDeEstimulo.visual;
							estimuloVisual.EstimuloSoloUsaPrioridadesFixed();
							estimuloVisual.SetTipoDeEstimuloVisual(item17.ObtenerTipoDeEstimuloVisual());
							VisualDebug item3 = new VisualDebug(item18, item17, estimuloVisual, ParteQuePuedeEstimular.None, null);
							visualRecibidas.Add(item3);
							ParteDelCuerpoHumano parte3 = item17.Switch();
							EstimuloVisual estimuloVisual3 = new EstimuloVisual();
							((IInteracionEstimulanteReutilizable)estimuloVisual3).GenerateNewID();
							estimuloVisual2.CopiarA(estimuloVisual3, convinarPartesEstimuladas: false);
							EstimuloVisual estimuloVisual4 = new EstimuloVisual();
							estimuloVisual4.AddParteEstimulada(parte3);
							estimuloVisual4.tipo = DireccionDeEstimulo.dada;
							estimuloVisual4.tipoDeEstimulo = TipoDeEstimulo.visual;
							estimuloVisual4.EstimuloSoloUsaPrioridadesFixed();
							estimuloVisual4.SetTipoDeEstimuloVisual(item17.ObtenerTipoDeEstimuloVisual());
							((IInteracionEstimulanteReutilizable)estimuloVisual4).GenerateNewID();
							((IInteracionEstimulanteInversible)estimuloVisual4).SetAsInvertedCopy((IInteracionEstimulanteBasica)estimuloVisual3);
							VisualDebug item4 = new VisualDebug(item18, item17, estimuloVisual3, estimuloVisual2.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).Switch(), estimuloVisual4);
							visualDadas.Add(item4);
						}
					}
				}
				foreach (ParteQuePuedeEstimular item19 in list4)
				{
					foreach (Emocion item20 in list)
					{
						for (int k = 0; k < list3.Count; k++)
						{
							ParteDelCuerpoHumano parte4 = (ParteDelCuerpoHumano)typeof(ParteDelCuerpoHumano).GetEnumRandom();
							EstimuloPenetrante estimuloPenetrante2;
							EstimuloPenetrante estimuloPenetrante = (estimuloPenetrante2 = new EstimuloPenetrante());
							((IInteracionEstimulanteReutilizable)estimuloPenetrante).GenerateNewID();
							estimuloPenetrante.AddParteEstimulada(parte4);
							estimuloPenetrante.tipo = DireccionDeEstimulo.recibida;
							estimuloPenetrante.tipoDeEstimulo = TipoDeEstimulo.coital;
							estimuloPenetrante.EstimuloSoloUsaPrioridadesFixed();
							estimuloPenetrante.tipoDeEstimuloCoital = item19.ObtenerTipoDeEstimuloCoital();
							CoitalDebug item5 = new CoitalDebug(item20, item19, estimuloPenetrante, ParteQuePuedeEstimular.None, null);
							coitalRecibidas.Add(item5);
							ParteDelCuerpoHumano parte5 = item19.Switch();
							EstimuloPenetrante estimuloPenetrante3 = new EstimuloPenetrante();
							((IInteracionEstimulanteReutilizable)estimuloPenetrante3).GenerateNewID();
							estimuloPenetrante2.CopiarA(estimuloPenetrante3, convinarPartesEstimuladas: false);
							EstimuloPenetrante estimuloPenetrante4 = new EstimuloPenetrante();
							estimuloPenetrante4.AddParteEstimulada(parte5);
							estimuloPenetrante4.tipo = DireccionDeEstimulo.dada;
							estimuloPenetrante4.tipoDeEstimulo = TipoDeEstimulo.coital;
							estimuloPenetrante4.EstimuloSoloUsaPrioridadesFixed();
							estimuloPenetrante4.tipoDeEstimuloCoital = item19.ObtenerTipoDeEstimuloCoital();
							((IInteracionEstimulanteReutilizable)estimuloPenetrante4).GenerateNewID();
							((IInteracionEstimulanteInversible)estimuloPenetrante4).SetAsInvertedCopy((IInteracionEstimulanteBasica)estimuloPenetrante3);
							CoitalDebug item6 = new CoitalDebug(item20, item19, estimuloPenetrante3, estimuloPenetrante2.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).Switch(), estimuloPenetrante4);
							coitalDadas.Add(item6);
						}
					}
				}
				foreach (Emocion item21 in list)
				{
					for (int l = 0; l < 3; l++)
					{
						ParteDelCuerpoHumano parte6 = (l.IsLastIndex(3) ? ParteDelCuerpoHumanoHelper.holes.RandomItemReadOnly() : ((ParteDelCuerpoHumano)typeof(ParteDelCuerpoHumano).GetEnumRandom()));
						EstimuloPorCambiarPose estimuloPorCambiarPose2;
						EstimuloPorCambiarPose estimuloPorCambiarPose = (estimuloPorCambiarPose2 = new EstimuloPorCambiarPose());
						((IInteracionEstimulanteReutilizable)estimuloPorCambiarPose2).GenerateNewID();
						estimuloPorCambiarPose2.AddParteEstimulada(parte6);
						estimuloPorCambiarPose2.tipo = DireccionDeEstimulo.recibida;
						estimuloPorCambiarPose2.tipoDeEstimulo = TipoDeEstimulo.peticionEjecucionDePose;
						estimuloPorCambiarPose2.EstimuloSoloUsaPrioridadesFixed();
						PeticionExponerDebug item7 = new PeticionExponerDebug(item21, estimuloPorCambiarPose2, null);
						peticionExponerRecibidas.Add(item7);
						ParteDelCuerpoHumano parte7 = ParteQuePuedeEstimular.boca.Switch();
						EstimuloPorCambiarPose estimuloPorCambiarPose3 = new EstimuloPorCambiarPose();
						((IInteracionEstimulanteReutilizable)estimuloPorCambiarPose3).GenerateNewID();
						estimuloPorCambiarPose.CopiarA(estimuloPorCambiarPose3, convinarPartesEstimuladas: false);
						EstimuloPorCambiarPose estimuloPorCambiarPose4 = new EstimuloPorCambiarPose();
						estimuloPorCambiarPose4.AddParteEstimulada(parte7);
						estimuloPorCambiarPose4.tipo = DireccionDeEstimulo.dada;
						estimuloPorCambiarPose4.tipoDeEstimulo = TipoDeEstimulo.peticionEjecucionDePose;
						estimuloPorCambiarPose4.EstimuloSoloUsaPrioridadesFixed();
						((IInteracionEstimulanteReutilizable)estimuloPorCambiarPose4).GenerateNewID();
						((IInteracionEstimulanteInversible)estimuloPorCambiarPose4).SetAsInvertedCopy((IInteracionEstimulanteBasica)estimuloPorCambiarPose3);
						PeticionExponerDebug item8 = new PeticionExponerDebug(item21, estimuloPorCambiarPose3, estimuloPorCambiarPose4);
						peticionExponerDadas.Add(item8);
					}
				}
				foreach (Emocion item22 in list)
				{
					for (int m = 0; m < 3; m++)
					{
						ParteDelCuerpoHumano parte8 = (m.IsLastIndex(3) ? ParteDelCuerpoHumanoHelper.holes.RandomItemReadOnly() : ((ParteDelCuerpoHumano)typeof(ParteDelCuerpoHumano).GetEnumRandom()));
						EstimuloPorCambiarPose estimuloPorCambiarPose6;
						EstimuloPorCambiarPose estimuloPorCambiarPose5 = (estimuloPorCambiarPose6 = new EstimuloPorCambiarPose());
						((IInteracionEstimulanteReutilizable)estimuloPorCambiarPose6).GenerateNewID();
						estimuloPorCambiarPose6.AddParteEstimulada(parte8);
						estimuloPorCambiarPose6.tipo = DireccionDeEstimulo.recibida;
						estimuloPorCambiarPose6.tipoDeEstimulo = TipoDeEstimulo.ejecucionDePose;
						estimuloPorCambiarPose6.EstimuloSoloUsaPrioridadesFixed();
						ExponerDebug item9 = new ExponerDebug(item22, estimuloPorCambiarPose6, null);
						exponerRecibidas.Add(item9);
						ParteDelCuerpoHumano parte9 = ParteQuePuedeEstimular.manos.Switch();
						EstimuloPorCambiarPose estimuloPorCambiarPose7 = new EstimuloPorCambiarPose();
						((IInteracionEstimulanteReutilizable)estimuloPorCambiarPose7).GenerateNewID();
						estimuloPorCambiarPose5.CopiarA(estimuloPorCambiarPose7, convinarPartesEstimuladas: false);
						EstimuloPorCambiarPose estimuloPorCambiarPose8 = new EstimuloPorCambiarPose();
						estimuloPorCambiarPose8.AddParteEstimulada(parte9);
						estimuloPorCambiarPose8.tipo = DireccionDeEstimulo.dada;
						estimuloPorCambiarPose8.tipoDeEstimulo = TipoDeEstimulo.ejecucionDePose;
						estimuloPorCambiarPose8.EstimuloSoloUsaPrioridadesFixed();
						((IInteracionEstimulanteReutilizable)estimuloPorCambiarPose8).GenerateNewID();
						((IInteracionEstimulanteInversible)estimuloPorCambiarPose8).SetAsInvertedCopy((IInteracionEstimulanteBasica)estimuloPorCambiarPose7);
						ExponerDebug item10 = new ExponerDebug(item22, estimuloPorCambiarPose7, estimuloPorCambiarPose8);
						exponerDadas.Add(item10);
					}
				}
				foreach (Emocion item23 in list)
				{
					for (int n = 0; n < 3; n++)
					{
						ParteDelCuerpoHumano parte10 = (n.IsLastIndex(3) ? ParteDelCuerpoHumanoHelper.holes.RandomItemReadOnly() : ((ParteDelCuerpoHumano)typeof(ParteDelCuerpoHumano).GetEnumRandom()));
						EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone2;
						EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone = (estimuloPorManipulacionDeBone2 = new EstimuloPorManipulacionDeBone());
						((IInteracionEstimulanteReutilizable)estimuloPorManipulacionDeBone2).GenerateNewID();
						estimuloPorManipulacionDeBone2.AddParteEstimulada(parte10);
						estimuloPorManipulacionDeBone2.tipo = DireccionDeEstimulo.recibida;
						estimuloPorManipulacionDeBone2.tipoDeEstimulo = TipoDeEstimulo.guiandoBone;
						estimuloPorManipulacionDeBone2.EstimuloSoloUsaPrioridadesFixed();
						PeticionMoverDebug item11 = new PeticionMoverDebug(item23, estimuloPorManipulacionDeBone2, null);
						peticionMoverRecibidas.Add(item11);
						ParteDelCuerpoHumano parte11 = ParteQuePuedeEstimular.boca.Switch();
						EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone3 = new EstimuloPorManipulacionDeBone();
						((IInteracionEstimulanteReutilizable)estimuloPorManipulacionDeBone3).GenerateNewID();
						estimuloPorManipulacionDeBone.CopiarA(estimuloPorManipulacionDeBone3, convinarPartesEstimuladas: false);
						EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone4 = new EstimuloPorManipulacionDeBone();
						estimuloPorManipulacionDeBone4.AddParteEstimulada(parte11);
						estimuloPorManipulacionDeBone4.tipo = DireccionDeEstimulo.dada;
						estimuloPorManipulacionDeBone4.tipoDeEstimulo = TipoDeEstimulo.guiandoBone;
						estimuloPorManipulacionDeBone4.EstimuloSoloUsaPrioridadesFixed();
						((IInteracionEstimulanteReutilizable)estimuloPorManipulacionDeBone4).GenerateNewID();
						((IInteracionEstimulanteInversible)estimuloPorManipulacionDeBone4).SetAsInvertedCopy((IInteracionEstimulanteBasica)estimuloPorManipulacionDeBone3);
						PeticionMoverDebug item12 = new PeticionMoverDebug(item23, estimuloPorManipulacionDeBone3, estimuloPorManipulacionDeBone4);
						peticionMoverDadas.Add(item12);
					}
				}
				foreach (Emocion item24 in list)
				{
					for (int num = 0; num < 3; num++)
					{
						ParteDelCuerpoHumano parte12 = (num.IsLastIndex(3) ? ParteDelCuerpoHumanoHelper.holes.RandomItemReadOnly() : ((ParteDelCuerpoHumano)typeof(ParteDelCuerpoHumano).GetEnumRandom()));
						EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone6;
						EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone5 = (estimuloPorManipulacionDeBone6 = new EstimuloPorManipulacionDeBone());
						((IInteracionEstimulanteReutilizable)estimuloPorManipulacionDeBone6).GenerateNewID();
						estimuloPorManipulacionDeBone6.AddParteEstimulada(parte12);
						estimuloPorManipulacionDeBone6.tipo = DireccionDeEstimulo.recibida;
						estimuloPorManipulacionDeBone6.tipoDeEstimulo = TipoDeEstimulo.manipulandoBone;
						estimuloPorManipulacionDeBone6.EstimuloSoloUsaPrioridadesFixed();
						ManipularDebug item13 = new ManipularDebug(item24, estimuloPorManipulacionDeBone6, null);
						manipularRecibidas.Add(item13);
						ParteDelCuerpoHumano parte13 = ParteQuePuedeEstimular.manos.Switch();
						EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone7 = new EstimuloPorManipulacionDeBone();
						estimuloPorManipulacionDeBone5.CopiarA(estimuloPorManipulacionDeBone7, convinarPartesEstimuladas: false);
						EstimuloPorManipulacionDeBone estimuloPorManipulacionDeBone8 = new EstimuloPorManipulacionDeBone();
						((IInteracionEstimulanteReutilizable)estimuloPorManipulacionDeBone7).GenerateNewID();
						estimuloPorManipulacionDeBone8.AddParteEstimulada(parte13);
						estimuloPorManipulacionDeBone8.tipo = DireccionDeEstimulo.dada;
						estimuloPorManipulacionDeBone8.tipoDeEstimulo = TipoDeEstimulo.manipulandoBone;
						estimuloPorManipulacionDeBone8.EstimuloSoloUsaPrioridadesFixed();
						((IInteracionEstimulanteReutilizable)estimuloPorManipulacionDeBone8).GenerateNewID();
						((IInteracionEstimulanteInversible)estimuloPorManipulacionDeBone8).SetAsInvertedCopy((IInteracionEstimulanteBasica)estimuloPorManipulacionDeBone7);
						ManipularDebug item14 = new ManipularDebug(item24, estimuloPorManipulacionDeBone7, estimuloPorManipulacionDeBone8);
						manipularDadas.Add(item14);
					}
				}
			}
		}

		public abstract class Debug : IClearable
		{
			public Emocion emocion { get; set; }

			public Debug(Emocion emo)
			{
				emocion = emo;
			}

			public void Clear()
			{
				throw new NotImplementedException();
			}
		}

		public class GenericDebug : Debug, ICalculoDeEstimulo<InteracionEstimulanteBasica>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public InteracionEstimulanteBasica estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public InteracionEstimulanteBasica estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public GenericDebug(Emocion emo, ParteQuePuedeEstimular estimulante, InteracionEstimulanteBasica estimulo)
				: base(emo)
			{
				estimulanteParte = estimulante;
				this.estimulo = estimulo;
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstimuloInstance(InteracionEstimulanteBasica instance, InteracionEstimulanteBasica inv)
			{
				throw new NotImplementedException();
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}
		}

		public class TatilDebug : Debug, ICalculoDeEstimuloTactil, ICalculoDeEstimulo<EstimuloTactil>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloTactil estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloTactil estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SetEstimuloInstance(EstimuloTactil instance, EstimuloTactil inv)
			{
				throw new NotImplementedException();
			}

			public TatilDebug(Emocion emo, ParteQuePuedeEstimular estimulante, EstimuloTactil estimulo, ParteQuePuedeEstimular estimulanteInv, EstimuloTactil estimuloInv)
				: base(emo)
			{
				estimulanteParteInvertido = estimulanteInv;
				estimulanteParte = estimulante;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}

			public void FixEstimuloInstanceTypes(EstimuloTactil instance, EstimuloTactil instanceInverted)
			{
				throw new NotImplementedException();
			}
		}

		public class VisualDebug : Debug, ICalculoDeEstimuloVisual, ICalculoDeEstimulo<EstimuloVisual>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloVisual estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloVisual estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstimuloInstance(EstimuloVisual instance, EstimuloVisual inv)
			{
				throw new NotImplementedException();
			}

			public VisualDebug(Emocion emo, ParteQuePuedeEstimular estimulante, EstimuloVisual estimulo, ParteQuePuedeEstimular estimulanteInv, EstimuloVisual estimuloInv)
				: base(emo)
			{
				estimulanteParteInvertido = estimulanteInv;
				estimulanteParte = estimulante;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}
		}

		public class CoitalDebug : Debug, ICalculoDeEstimuloCoitalHole, ICalculoDeEstimuloCoitalHoleSimple, ICalculoDeEstimulo<EstimuloPenetrante>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante, ICalculoDeEstimuloCoitalHoleConSubTipoSegundario
		{
			public float estimuloGeneradoEnFrame => movimiento.estimulacionGeneradaEnFrame + apertura.estimulacionGeneradaEnFrame + penetracion.estimulacionGeneradaEnFrame + profundidad.estimulacionGeneradaEnFrame + anchura.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 5;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado anchura => estado;

			public UmbralBasico.Estado apertura => estado;

			public UmbralBasico.Estado profundidad => estado;

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public UmbralBasico.Estado movimiento => estado;

			public UmbralBasico.Estado penetracion => estado;

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloPenetrante estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloPenetrante estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public TipoDeEstimuloCoitalSegundaria GetTipoDeEstimuloCoitalSegundariaDeIndex(int estadoIndex)
			{
				return estadoIndex switch
				{
					0 => TipoDeEstimuloCoitalSegundaria.velocidad, 
					1 => TipoDeEstimuloCoitalSegundaria.apertura, 
					2 => TipoDeEstimuloCoitalSegundaria.movimientoDeCentro, 
					3 => TipoDeEstimuloCoitalSegundaria.profundidad, 
					4 => TipoDeEstimuloCoitalSegundaria.anchura, 
					_ => throw new ArgumentOutOfRangeException(estadoIndex.ToString()), 
				};
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				switch (index)
				{
				case 0:
					estado = penetracion;
					break;
				case 1:
					estado = apertura;
					break;
				case 2:
					estado = movimiento;
					break;
				case 3:
					estado = profundidad;
					break;
				case 4:
					estado = anchura;
					break;
				default:
					throw new ArgumentOutOfRangeException(index.ToString());
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public CoitalDebug(Emocion emo, ParteQuePuedeEstimular estimulante, EstimuloPenetrante estimulo, ParteQuePuedeEstimular estimulanteInv, EstimuloPenetrante estimuloInv)
				: base(emo)
			{
				estimulanteParteInvertido = estimulanteInv;
				estimulanteParte = estimulante;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}

			public void SetEstimuloInstance(EstimuloPenetrante instance, EstimuloPenetrante inv)
			{
				throw new NotImplementedException();
			}

			public void GetEstados(out UmbralBasico.Estado penetracion, out UmbralBasico.Estado apertura, out UmbralBasico.Estado movimiento, out UmbralBasico.Estado profundidad, out UmbralBasico.Estado anchura)
			{
				penetracion = this.penetracion;
				apertura = this.apertura;
				movimiento = this.movimiento;
				profundidad = this.profundidad;
				anchura = this.anchura;
			}

			public void SetEstado(TipoDeEstimuloCoitalSegundaria tipo, ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstadoAny(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}
		}

		public class PoseDebugV2 : Debug, ICalculoDeEstimuloPorCambioDePose, ICalculoDeEstimulo<EstimuloPorCambiarPose>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloPorCambiarPose estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloPorCambiarPose estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstimuloInstance(EstimuloPorCambiarPose instance, EstimuloPorCambiarPose inv)
			{
				throw new NotImplementedException();
			}

			public PoseDebugV2(Emocion emo, ParteQuePuedeEstimular estimulante, EstimuloPorCambiarPose estimulo, ParteQuePuedeEstimular estimulanteInv, EstimuloPorCambiarPose estimuloInv)
				: base(emo)
			{
				estimulanteParte = estimulante;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
				estimulanteParteInvertido = estimulanteInv;
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}
		}

		public class ManipularDebugV2 : Debug, ICalculoDeEstimuloPorMovimientoDeBones, ICalculoDeEstimulo<EstimuloPorManipulacionDeBone>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloPorManipulacionDeBone estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloPorManipulacionDeBone estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstimuloInstance(EstimuloPorManipulacionDeBone instance, EstimuloPorManipulacionDeBone inv)
			{
				throw new NotImplementedException();
			}

			public ManipularDebugV2(Emocion emo, ParteQuePuedeEstimular estimulante, EstimuloPorManipulacionDeBone estimulo, ParteQuePuedeEstimular estimulanteInv, EstimuloPorManipulacionDeBone estimuloInv)
				: base(emo)
			{
				estimulanteParte = estimulante;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
				estimulanteParteInvertido = estimulanteInv;
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}
		}

		public class DesvestirDebugV2 : Debug, ICalculoDeEstimuloPorDesvestir, ICalculoDeEstimulo<EstimuloPorDesvestir>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloPorDesvestir estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloPorDesvestir estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstimuloInstance(EstimuloPorDesvestir instance, EstimuloPorDesvestir inv)
			{
				throw new NotImplementedException();
			}

			public DesvestirDebugV2(Emocion emo, ParteQuePuedeEstimular estimulante, EstimuloPorDesvestir estimulo, ParteQuePuedeEstimular estimulanteInv, EstimuloPorDesvestir estimuloInv)
				: base(emo)
			{
				estimulanteParte = estimulante;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
				estimulanteParteInvertido = estimulanteInv;
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}
		}

		public class PeticionExponerDebug : Debug, ICalculoDeEstimuloPorCambioDePose, ICalculoDeEstimulo<EstimuloPorCambiarPose>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloPorCambiarPose estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloPorCambiarPose estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstimuloInstance(EstimuloPorCambiarPose instance, EstimuloPorCambiarPose inv)
			{
				throw new NotImplementedException();
			}

			public PeticionExponerDebug(Emocion emo, EstimuloPorCambiarPose estimulo, EstimuloPorCambiarPose estimuloInv)
				: base(emo)
			{
				estimulanteParte = ParteQuePuedeEstimular.boca;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
				estimulanteParteInvertido = estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).Switch();
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}
		}

		public class PeticionMoverDebug : Debug, ICalculoDeEstimuloPorMovimientoDeBones, ICalculoDeEstimulo<EstimuloPorManipulacionDeBone>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloPorManipulacionDeBone estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloPorManipulacionDeBone estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstimuloInstance(EstimuloPorManipulacionDeBone instance, EstimuloPorManipulacionDeBone inv)
			{
				throw new NotImplementedException();
			}

			public PeticionMoverDebug(Emocion emo, EstimuloPorManipulacionDeBone estimulo, EstimuloPorManipulacionDeBone estimuloInv)
				: base(emo)
			{
				estimulanteParte = ParteQuePuedeEstimular.boca;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
				estimulanteParteInvertido = estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).Switch();
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}
		}

		public class ExponerDebug : Debug, ICalculoDeEstimuloPorCambioDePose, ICalculoDeEstimulo<EstimuloPorCambiarPose>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloPorCambiarPose estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloPorCambiarPose estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstimuloInstance(EstimuloPorCambiarPose instance, EstimuloPorCambiarPose inv)
			{
				throw new NotImplementedException();
			}

			public ExponerDebug(Emocion emo, EstimuloPorCambiarPose estimulo, EstimuloPorCambiarPose estimuloInv)
				: base(emo)
			{
				estimulanteParte = ParteQuePuedeEstimular.manos;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
				estimulanteParteInvertido = estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).Switch();
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}
		}

		public class ManipularDebug : Debug, ICalculoDeEstimuloPorMovimientoDeBones, ICalculoDeEstimulo<EstimuloPorManipulacionDeBone>, ICalculoDeEstimulo, ICalculoDeInteracionEstimulante, IClearable, ICalculoDeEstimuloCompleto, ICalculoDeInteracionEstimulanteConEstado, ICalculoDeEstimuloConEstado, ICalculoDeEstimuloGenerando, ICalculoDeInteracionEstimulanteDeParteEstimulante, ICalculoDeEstimuloDeParteEstimulante
		{
			public float estimuloGeneradoEnFrame => estado.estimulacionGeneradaEnFrame;

			public int cantidadDeEstados => 1;

			public bool esSingleEstado => true;

			public bool causoMaxValue { get; set; }

			public UmbralBasico.Estado estado
			{
				get
				{
					UmbralBasico.Estado result = new UmbralBasico.Estado
					{
						offsetMod = 1f,
						rango = UmbralBasico.RangoEstado.enRango,
						spotScore = SpotScore.fuera,
						spotRango = UmbralBasico.RangoEstado.porDebajo
					};
					result.SetEstimulacionGeneradaEnFrame(1f);
					result.SetEstimulacionGeneradaTotal(1f);
					return result;
				}
			}

			public ParteQuePuedeEstimular estimulanteParte { get; set; }

			public ParteQuePuedeEstimular estimulanteParteInvertido { get; set; }

			public EstimuloPorManipulacionDeBone estimulo { get; set; }

			public InteracionEstimulanteBasica estimuloBasico => estimulo;

			public EstimuloPorManipulacionDeBone estimuloInvertido { get; set; }

			public InteracionEstimulanteBasica estimuloInvertidoBasico => estimuloInvertido;

			public double prioridad => 1.0;

			public ICalculadorDeEstimulo producidoPor
			{
				get
				{
					return null;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public string tag { get; set; }

			public TipoDeCalculoDeEstimulo tipo
			{
				get
				{
					return TipoDeCalculoDeEstimulo.frame;
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public ICalculadorDeEstimulo producidoPorSegundario
			{
				get
				{
					throw new NotImplementedException();
				}
				set
				{
					throw new NotImplementedException();
				}
			}

			public void GetEstadoCopia(int index, out UmbralBasico.Estado estado)
			{
				estado = default(UmbralBasico.Estado);
				if (index == 0)
				{
					estado = this.estado;
				}
			}

			public void SobreEscribirEstado(int index, ref UmbralBasico.Estado estado)
			{
			}

			public void GetSingleEstado(out UmbralBasico.Estado estado)
			{
				estado = this.estado;
			}

			public void SobreEscribirSingleEstado(ref UmbralBasico.Estado estado)
			{
				throw new NotImplementedException();
			}

			public void SetEstimuloInstance(EstimuloPorManipulacionDeBone instance, EstimuloPorManipulacionDeBone inv)
			{
				throw new NotImplementedException();
			}

			public ManipularDebug(Emocion emo, EstimuloPorManipulacionDeBone estimulo, EstimuloPorManipulacionDeBone estimuloInv)
				: base(emo)
			{
				estimulanteParte = ParteQuePuedeEstimular.manos;
				this.estimulo = estimulo;
				estimuloInvertido = estimuloInv;
				estimulanteParteInvertido = estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).Switch();
			}

			public void SobreEscribirEstadoMasFuerte(UmbralBasico.Estado masFuerte)
			{
				throw new NotImplementedException();
			}

			public UmbralBasico.Estado EstadoMasFuerte()
			{
				return estado;
			}
		}

		public string pathDebug = "DEBUG_PRINT/DialogosPrintedDEBUG.txt";

		public string pathLimpio = "DEBUG_PRINT/DialogosPrinted.txt";

		public string pathAlwaysBad = "DEBUG_PRINT/DialogosSiempreErrados.txt";

		public FemaleChar target;

		public string buscar;

		public string reemplazar;

		[Header("Printing")]
		public bool usarVisuales = true;

		public bool usarTactiles = true;

		public bool usarCoitales = true;

		public bool usarPeticionExponer = true;

		public bool usarPeticionMover = true;

		public bool usarExponer = true;

		public bool usarManipular = true;

		[Header("Emulacion")]
		public bool emularEnAutoInteraccionCoital;

		public bool sobreEscirbirIntensidadCoital;

		public int intensidadCoitalSobreescrita;

		[Header("Otros")]
		public bool testSimpreContextoErradoOrRedundante;

		[Space]
		public List<Singleton> incluirMapasEnDialogosSingletones = new List<Singleton>();

		public List<DialogosLocalizadosGenericos> mapas = new List<DialogosLocalizadosGenericos>();

		private List<(DialogosLocalizadosGenericos mapa, DialogoInfoGenerico dialogo)> m_siempreInvalidos = new List<(DialogosLocalizadosGenericos, DialogoInfoGenerico)>();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (!Application.isEditor)
			{
				UnityEngine.Debug.LogError("Clase " + GetType().Name + " es SOLO para editor");
				UnityEngine.Object.Destroy(this);
			}
			else if (!Application.isEditor && !UnityEngine.Debug.isDebugBuild)
			{
				UnityEngine.Object.Destroy(this);
			}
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
					throw new ArgumentNullException("tipTarget", "tipTarget null reference.");
				}
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Buscar TODOS los Mapas",
				playTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			mapas = CargarTodosLosMapas();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Buscar Mapas es Carpeta",
				playTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			mapas = CargarTodosLosMapasEnCarpeta();
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Print recibidas",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			if (target == null || !Application.isEditor)
			{
				return;
			}
			if (incluirMapasEnDialogosSingletones.Count > 0)
			{
				List<DialogosLocalizadosGenericos> list = new List<DialogosLocalizadosGenericos>(mapas);
				list.AddRange(CargarTodosLosMapasDeDialogosSingletones(incluirMapasEnDialogosSingletones));
				mapas = new HashSet<DialogosLocalizadosGenericos>(list).ToList();
			}
			m_siempreInvalidos.Clear();
			DebugClases debugClases = new DebugClases();
			debugClases.Init(target);
			ObtenerDialogosUtil obtenerDialogosUtil = new ObtenerDialogosUtil(null, this);
			obtenerDialogosUtil.forcedEnAutoInteraccion = emularEnAutoInteraccionCoital;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			HashSet<string> dialogosLimpiosSet = new HashSet<string>();
			stringBuilder.Append("RECIBIDAS. \n");
			foreach (DialogosLocalizadosGenericos mapa in mapas)
			{
				int? intensidadCoitalEmulada = ((!sobreEscirbirIntensidadCoital) ? ((int?)null) : new int?(intensidadCoitalSobreescrita));
				if (mapa.ParaCultura(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id))
				{
					AppendListaDeDialogo(intensidadCoitalEmulada, mapa, obtenerDialogosUtil, stringBuilder, stringBuilder2, dialogosLimpiosSet, m_siempreInvalidos, usarTactiles ? debugClases.tactilesRecibidas : null, usarCoitales ? debugClases.coitalRecibidas : null, usarVisuales ? debugClases.visualRecibidas : null, usarPeticionExponer ? debugClases.peticionExponerRecibidas : null, usarPeticionMover ? debugClases.peticionMoverRecibidas : null, usarExponer ? debugClases.exponerRecibidas : null, usarManipular ? debugClases.manipularRecibidas : null);
				}
			}
			HandleTextFile.WriteTextFile(pathDebug, stringBuilder.ToString());
			HandleTextFile.WriteTextFile(pathLimpio, stringBuilder2.ToString());
			if (testSimpreContextoErradoOrRedundante && m_siempreInvalidos.Count > 0)
			{
				StringBuilder stringBuilder3 = new StringBuilder();
				m_siempreInvalidos.ForEach(delegate((DialogosLocalizadosGenericos mapa, DialogoInfoGenerico dialogo) par)
				{
					stringBuilder3.Append(par.mapa.name);
					stringBuilder3.Append('=');
					stringBuilder3.Append('>');
					stringBuilder3.AppendLine(((IDialogoInfoTextMods)par.dialogo).text);
				});
				HandleTextFile.WriteTextFile(pathAlwaysBad, stringBuilder3.ToString());
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Print dadas",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar5();
			if (target == null || !Application.isEditor)
			{
				return;
			}
			DebugClases debugClases = new DebugClases();
			debugClases.Init(target);
			ObtenerDialogosUtil obtenerDialogosUtil = new ObtenerDialogosUtil(null, this);
			obtenerDialogosUtil.forcedEnAutoInteraccion = emularEnAutoInteraccionCoital;
			StringBuilder stringBuilder = new StringBuilder();
			StringBuilder stringBuilder2 = new StringBuilder();
			HashSet<string> dialogosLimpiosSet = new HashSet<string>();
			stringBuilder.Append("DADAS. \n");
			foreach (DialogosLocalizadosGenericos mapa in mapas)
			{
				int? intensidadCoitalEmulada = ((!sobreEscirbirIntensidadCoital) ? ((int?)null) : new int?(intensidadCoitalSobreescrita));
				if (mapa.ParaCultura(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id))
				{
					AppendListaDeDialogo(intensidadCoitalEmulada, mapa, obtenerDialogosUtil, stringBuilder, stringBuilder2, dialogosLimpiosSet, null, usarTactiles ? debugClases.tactilesDadas : null, usarCoitales ? debugClases.coitalDadas : null, usarVisuales ? debugClases.visualDadas : null, usarPeticionExponer ? debugClases.peticionExponerDadas : null, usarPeticionMover ? debugClases.peticionMoverDadas : null, usarExponer ? debugClases.exponerDadas : null, usarManipular ? debugClases.manipularDadas : null);
				}
			}
			HandleTextFile.WriteTextFile(pathDebug, stringBuilder.ToString());
			HandleTextFile.WriteTextFile(pathLimpio, stringBuilder2.ToString());
		}

		protected override CustomMonobehaviourBotonConfig Boton6()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Reemplazar En Mapas",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar6()
		{
			base.OnAplicar6();
			if (string.IsNullOrEmpty(buscar))
			{
				return;
			}
			foreach (DialogosLocalizadosGenericos mapa in mapas)
			{
				TValleEditorTools.SaveUndo(mapa);
				foreach (DialogoInfo item in mapa.dialogosInfoBase)
				{
					((IDialogoInfoTextMods)item).text = ((IDialogoInfoTextMods)item).text.Replace(buscar, reemplazar);
				}
				TValleEditorTools.PrefabSetDirtyV2(mapa);
			}
		}

		private static void AppendListaDeDialogo(int? intensidadCoitalEmulada, DialogosLocalizadosGenericos mapaGenerico, ObtenerDialogosUtil util, StringBuilder debugString, StringBuilder dialogosLimpios, HashSet<string> dialogosLimpiosSet, List<(DialogosLocalizadosGenericos mapa, DialogoInfoGenerico dialogo)> siempreInvalidos, List<ICalculoDeEstimuloTactil> tactiles, List<ICalculoDeEstimuloCoitalHole> coitales, List<ICalculoDeEstimuloVisual> visales, List<ICalculoDeEstimuloPorCambioDePose> peticionExponer, List<ICalculoDeEstimuloPorMovimientoDeBones> peticionMover, List<ICalculoDeEstimuloPorCambioDePose> exponer, List<ICalculoDeEstimuloPorMovimientoDeBones> manipular)
		{
			if (!mapaGenerico.IsValid() || mapaGenerico.dialogosInfo.Count == 0)
			{
				return;
			}
			debugString.Append("**MAP:");
			debugString.Append(mapaGenerico.name);
			debugString.Append("\n");
			if (mapaGenerico.dialogosInfo.Count <= 0)
			{
				return;
			}
			bool flag = false;
			DialogoInfoGenerico dialogoInfoGenerico = mapaGenerico.dialogosInfo[0];
			debugString.Append("\t****Generic text:");
			debugString.Append(dialogoInfoGenerico.seccionado);
			debugString.Append("\n");
			for (int i = 0; i < 2; i++)
			{
				Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumRandom();
				if (tipoDeRespuestaDeDialogoDeHeroina == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
				{
					tipoDeRespuestaDeDialogoDeHeroina = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				}
				debugString.Append("\t");
				debugString.Append("****personalidad:");
				debugString.Append(tipoDeRespuestaDeDialogoDeHeroina.ToString());
				debugString.Append("\n");
				if (tactiles != null)
				{
					flag |= AppendCalculoTactil(dialogoInfoGenerico, util, tactiles, tipoDeRespuestaDeDialogoDeHeroina, debugString, dialogosLimpios, dialogosLimpiosSet);
				}
				tipoDeRespuestaDeDialogoDeHeroina = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumRandom();
				if (tipoDeRespuestaDeDialogoDeHeroina == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
				{
					tipoDeRespuestaDeDialogoDeHeroina = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				}
				if (visales != null)
				{
					flag |= AppendCalculoVisual(dialogoInfoGenerico, util, visales, tipoDeRespuestaDeDialogoDeHeroina, debugString, dialogosLimpios, dialogosLimpiosSet);
				}
				tipoDeRespuestaDeDialogoDeHeroina = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumRandom();
				if (tipoDeRespuestaDeDialogoDeHeroina == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
				{
					tipoDeRespuestaDeDialogoDeHeroina = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				}
				if (coitales != null)
				{
					flag |= AppendCalculoCoital(intensidadCoitalEmulada, dialogoInfoGenerico, util, coitales, tipoDeRespuestaDeDialogoDeHeroina, debugString, dialogosLimpios, dialogosLimpiosSet);
				}
				tipoDeRespuestaDeDialogoDeHeroina = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumRandom();
				if (tipoDeRespuestaDeDialogoDeHeroina == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
				{
					tipoDeRespuestaDeDialogoDeHeroina = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				}
				if (peticionExponer != null)
				{
					flag |= AppendCalculoPeticionExponer(dialogoInfoGenerico, util, peticionExponer, tipoDeRespuestaDeDialogoDeHeroina, debugString, dialogosLimpios, dialogosLimpiosSet);
				}
				tipoDeRespuestaDeDialogoDeHeroina = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumRandom();
				if (tipoDeRespuestaDeDialogoDeHeroina == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
				{
					tipoDeRespuestaDeDialogoDeHeroina = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				}
				if (exponer != null)
				{
					flag |= AppendCalculoExponer(dialogoInfoGenerico, util, exponer, tipoDeRespuestaDeDialogoDeHeroina, debugString, dialogosLimpios, dialogosLimpiosSet);
				}
				tipoDeRespuestaDeDialogoDeHeroina = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumRandom();
				if (tipoDeRespuestaDeDialogoDeHeroina == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
				{
					tipoDeRespuestaDeDialogoDeHeroina = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				}
				if (peticionMover != null)
				{
					flag |= AppendCalculoPeticionMover(dialogoInfoGenerico, util, peticionMover, tipoDeRespuestaDeDialogoDeHeroina, debugString, dialogosLimpios, dialogosLimpiosSet);
				}
				tipoDeRespuestaDeDialogoDeHeroina = (Personalidad.TipoDeRespuestaDeDialogoDeHeroina)typeof(Personalidad.TipoDeRespuestaDeDialogoDeHeroina).GetEnumRandom();
				if (tipoDeRespuestaDeDialogoDeHeroina == Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None)
				{
					tipoDeRespuestaDeDialogoDeHeroina = Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable;
				}
				if (peticionMover != null)
				{
					flag |= AppendCalculoManipular(dialogoInfoGenerico, util, manipular, tipoDeRespuestaDeDialogoDeHeroina, debugString, dialogosLimpios, dialogosLimpiosSet);
				}
			}
			if (!flag)
			{
				siempreInvalidos?.Add((mapaGenerico, dialogoInfoGenerico));
			}
		}

		private static bool AppendCalculoPeticionMover(DialogoInfoGenerico dialogo, ObtenerDialogosUtil util, List<ICalculoDeEstimuloPorMovimientoDeBones> calculos, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, StringBuilder debugString, StringBuilder dialogosLimpios, HashSet<string> dialogosLimpiosSet)
		{
			bool result = false;
			foreach (ICalculoDeEstimuloPorMovimientoDeBones calculo in calculos)
			{
				debugString.Append("\t\t********Peticion Mover:");
				debugString.Append(calculo.emocion.reaccion.ToString());
				debugString.Append(" |estimulante:");
				debugString.Append(calculo.estimulanteParte.ToString());
				debugString.Append(" |estimulada:");
				debugString.Append(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString());
				debugString.Append(" |tipo:");
				debugString.Append(0);
				debugString.Append("\n");
				if (!util.TryActualizarDialogoGenerico(out var resultado, out var _, null, dialogo, calculo, null, UnityEngine.Random.Range(-1, 2), tipoDeRespuesta))
				{
					debugString.Append("\t\t\t");
					debugString.Append(resultado.ToString().ToUpperInvariant());
					if (dialogo != null)
					{
						debugString.Append(":");
						string value = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
						debugString.Append(value);
					}
					debugString.Append("\n\n");
					continue;
				}
				result = true;
				string text = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				debugString.Append("\t\t\t");
				debugString.Append("- ");
				debugString.Append(text);
				debugString.Append("\n\n");
				if (dialogosLimpiosSet.Add(text))
				{
					dialogosLimpios.Append("- ");
					dialogosLimpios.Append(text);
					dialogosLimpios.Append("\n\n");
				}
			}
			return result;
		}

		private static bool AppendCalculoManipular(DialogoInfoGenerico dialogo, ObtenerDialogosUtil util, List<ICalculoDeEstimuloPorMovimientoDeBones> calculos, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, StringBuilder debugString, StringBuilder dialogosLimpios, HashSet<string> dialogosLimpiosSet)
		{
			bool result = false;
			foreach (ICalculoDeEstimuloPorMovimientoDeBones calculo in calculos)
			{
				debugString.Append("\t\t********Manipular:");
				debugString.Append(calculo.emocion.reaccion.ToString());
				debugString.Append(" |estimulante:");
				debugString.Append(calculo.estimulanteParte.ToString());
				debugString.Append(" |estimulada:");
				debugString.Append(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString());
				debugString.Append(" |tipo:");
				debugString.Append(0);
				debugString.Append("\n");
				if (!util.TryActualizarDialogoGenerico(out var resultado, out var _, null, dialogo, calculo, null, UnityEngine.Random.Range(-1, 2), tipoDeRespuesta))
				{
					debugString.Append("\t\t\t");
					debugString.Append(resultado.ToString().ToUpperInvariant());
					if (dialogo != null)
					{
						debugString.Append(":");
						string value = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
						debugString.Append(value);
					}
					debugString.Append("\n\n");
					continue;
				}
				result = true;
				string text = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				debugString.Append("\t\t\t");
				debugString.Append("- ");
				debugString.Append(text);
				debugString.Append("\n\n");
				if (dialogosLimpiosSet.Add(text))
				{
					dialogosLimpios.Append("- ");
					dialogosLimpios.Append(text);
					dialogosLimpios.Append("\n\n");
				}
			}
			return result;
		}

		private static bool AppendCalculoPeticionExponer(DialogoInfoGenerico dialogo, ObtenerDialogosUtil util, List<ICalculoDeEstimuloPorCambioDePose> calculos, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, StringBuilder debugString, StringBuilder dialogosLimpios, HashSet<string> dialogosLimpiosSet)
		{
			bool result = false;
			foreach (ICalculoDeEstimuloPorCambioDePose calculo in calculos)
			{
				debugString.Append("\t\t********Peticion Exponer:");
				debugString.Append(calculo.emocion.reaccion.ToString());
				debugString.Append(" |estimulante:");
				debugString.Append(calculo.estimulanteParte.ToString());
				debugString.Append(" |estimulada:");
				debugString.Append(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString());
				debugString.Append(" |tipo:");
				debugString.Append(calculo.estimulo.tipoDeEstimuloCambiarPose.ToString());
				debugString.Append("\n");
				if (!util.TryActualizarDialogoGenerico(out var resultado, out var _, null, dialogo, calculo, null, UnityEngine.Random.Range(-1, 2), tipoDeRespuesta))
				{
					debugString.Append("\t\t\t");
					debugString.Append(resultado.ToString().ToUpperInvariant());
					if (dialogo != null)
					{
						debugString.Append(":");
						string value = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
						debugString.Append(value);
					}
					debugString.Append("\n\n");
					continue;
				}
				result = true;
				string text = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				debugString.Append("\t\t\t");
				debugString.Append("- ");
				debugString.Append(text);
				debugString.Append("\n\n");
				if (dialogosLimpiosSet.Add(text))
				{
					dialogosLimpios.Append("- ");
					dialogosLimpios.Append(text);
					dialogosLimpios.Append("\n\n");
				}
			}
			return result;
		}

		private static bool AppendCalculoExponer(DialogoInfoGenerico dialogo, ObtenerDialogosUtil util, List<ICalculoDeEstimuloPorCambioDePose> calculos, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, StringBuilder debugString, StringBuilder dialogosLimpios, HashSet<string> dialogosLimpiosSet)
		{
			bool result = false;
			foreach (ICalculoDeEstimuloPorCambioDePose calculo in calculos)
			{
				debugString.Append("\t\t********Exponer:");
				debugString.Append(calculo.emocion.reaccion.ToString());
				debugString.Append(" |estimulante:");
				debugString.Append(calculo.estimulanteParte.ToString());
				debugString.Append(" |estimulada:");
				debugString.Append(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString());
				debugString.Append(" |tipo:");
				debugString.Append(calculo.estimulo.tipoDeEstimuloCambiarPose.ToString());
				debugString.Append("\n");
				if (!util.TryActualizarDialogoGenerico(out var resultado, out var _, null, dialogo, calculo, null, UnityEngine.Random.Range(-1, 2), tipoDeRespuesta))
				{
					debugString.Append("\t\t\t");
					debugString.Append(resultado.ToString().ToUpperInvariant());
					if (dialogo != null)
					{
						debugString.Append(":");
						string value = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
						debugString.Append(value);
					}
					debugString.Append("\n\n");
					continue;
				}
				result = true;
				string text = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				debugString.Append("\t\t\t");
				debugString.Append("- ");
				debugString.Append(text);
				debugString.Append("\n\n");
				if (dialogosLimpiosSet.Add(text))
				{
					dialogosLimpios.Append("- ");
					dialogosLimpios.Append(text);
					dialogosLimpios.Append("\n\n");
				}
			}
			return result;
		}

		private static bool AppendCalculoTactil(DialogoInfoGenerico dialogo, ObtenerDialogosUtil util, List<ICalculoDeEstimuloTactil> calculos, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, StringBuilder debugString, StringBuilder dialogosLimpios, HashSet<string> dialogosLimpiosSet)
		{
			bool result = false;
			foreach (ICalculoDeEstimuloTactil calculo in calculos)
			{
				debugString.Append("\t\t********Tactiles:");
				debugString.Append(calculo.emocion.reaccion.ToString());
				debugString.Append(" |estimulante:");
				debugString.Append(calculo.estimulanteParte.ToString());
				debugString.Append(" |estimulada:");
				debugString.Append(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString());
				debugString.Append(" |tipo:");
				debugString.Append(calculo.estimulo.tipoDeEstimuloTactil.ToString());
				debugString.Append("\n");
				if (!util.TryActualizarDialogoGenerico(out var resultado, out var _, null, dialogo, calculo, null, UnityEngine.Random.Range(-1, 2), tipoDeRespuesta))
				{
					debugString.Append("\t\t\t");
					debugString.Append(resultado.ToString().ToUpperInvariant());
					if (dialogo != null)
					{
						_ = UnityEngine.Random.value;
						debugString.Append(":");
						string value = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
						debugString.Append(value);
					}
					debugString.Append("\n\n");
					continue;
				}
				result = true;
				_ = UnityEngine.Random.value;
				string text = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				debugString.Append("\t\t\t");
				debugString.Append("- ");
				debugString.Append(text);
				debugString.Append("\n\n");
				if (dialogosLimpiosSet.Add(text))
				{
					dialogosLimpios.Append("- ");
					dialogosLimpios.Append(text);
					dialogosLimpios.Append("\n\n");
				}
			}
			return result;
		}

		private static bool AppendCalculoCoital(int? intensidadEmulada, DialogoInfoGenerico dialogo, ObtenerDialogosUtil util, List<ICalculoDeEstimuloCoitalHole> calculos, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, StringBuilder debugString, StringBuilder dialogosLimpios, HashSet<string> dialogosLimpiosSet)
		{
			bool result = false;
			foreach (ICalculoDeEstimuloCoitalHole calculo in calculos)
			{
				debugString.Append("\t\t********Coitales:");
				debugString.Append(calculo.emocion.reaccion.ToString());
				debugString.Append(" |estimulante:");
				debugString.Append(calculo.estimulanteParte.ToString());
				debugString.Append(" |estimulada:");
				debugString.Append(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString());
				debugString.Append(" |tipo:");
				debugString.Append(calculo.estimulo.tipoDeEstimuloCoital.ToString());
				debugString.Append("\n");
				if (!util.TryActualizarDialogoGenerico(out var resultado, out var _, null, dialogo, calculo, null, (!intensidadEmulada.HasValue) ? UnityEngine.Random.Range(-1, 2) : (intensidadEmulada.Value * (((double)UnityEngine.Random.value > 0.5) ? 1 : (-1))), tipoDeRespuesta))
				{
					debugString.Append("\t\t\t");
					debugString.Append(resultado.ToString().ToUpperInvariant());
					if (dialogo != null)
					{
						_ = UnityEngine.Random.value;
						debugString.Append(":");
						string value = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
						debugString.Append(value);
					}
					debugString.Append("\n\n");
					continue;
				}
				result = true;
				_ = UnityEngine.Random.value;
				string text = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				debugString.Append("\t\t\t");
				debugString.Append("- ");
				debugString.Append(text);
				debugString.Append("\n\n");
				if (dialogosLimpiosSet.Add(text))
				{
					dialogosLimpios.Append("- ");
					dialogosLimpios.Append(text);
					dialogosLimpios.Append("\n\n");
				}
			}
			return result;
		}

		private static bool AppendCalculoVisual(DialogoInfoGenerico dialogo, ObtenerDialogosUtil util, List<ICalculoDeEstimuloVisual> calculos, Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuesta, StringBuilder debugString, StringBuilder dialogosLimpios, HashSet<string> dialogosLimpiosSet)
		{
			bool result = false;
			foreach (ICalculoDeEstimuloVisual calculo in calculos)
			{
				debugString.Append("\t\t********Visuales:");
				debugString.Append(calculo.emocion.reaccion.ToString());
				debugString.Append(" |estimulante:");
				debugString.Append(calculo.estimulanteParte.ToString());
				debugString.Append(" |estimulada:");
				debugString.Append(calculo.estimulo.PartePrincipalEstimulada(PrioridadDeParteDelCuerpoHumanoContexto.@fixed).ToString());
				debugString.Append("\n");
				if (!util.TryActualizarDialogoGenerico(out var resultado, out var _, null, dialogo, calculo, null, UnityEngine.Random.Range(-1, 2), tipoDeRespuesta))
				{
					debugString.Append("\t\t\t");
					debugString.Append(resultado.ToString().ToUpperInvariant());
					if (dialogo != null)
					{
						_ = UnityEngine.Random.value;
						debugString.Append(":");
						string value = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
						debugString.Append(value);
					}
					debugString.Append("\n\n");
					continue;
				}
				result = true;
				_ = UnityEngine.Random.value;
				string text = dialogo.NoMutado((int)calculo.estimuloBasico.tipo, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				debugString.Append("\t\t\t");
				debugString.Append("- ");
				debugString.Append(text);
				debugString.Append("\n\n");
				if (dialogosLimpiosSet.Add(text))
				{
					dialogosLimpios.Append("- ");
					dialogosLimpios.Append(text);
					dialogosLimpios.Append("\n\n");
				}
			}
			return result;
		}

		public static List<DialogosLocalizadosGenericos> CargarTodosLosMapasDeDialogosSingletones(IReadOnlyList<Singleton> dialogosSingletones)
		{
			List<DialogosLocalizadosGenericos> list = new List<DialogosLocalizadosGenericos>();
			Type listDeEnvolturasType = typeof(IEnumerable<IEnvolturaCondicionalDeHolders>);
			IDialogosDePersonalidades[] array = (from s in dialogosSingletones
				select s as IDialogosDePersonalidades into d
				where d != null
				select d).ToArray();
			foreach (IDialogosDePersonalidades dialogosDePersonalidades in array)
			{
				IEnumerable<IEnvolturaCondicionalDeHolders> enumerable = null;
				FieldInfo fieldInfo = dialogosDePersonalidades.GetType().GetFieldsFlattenHierarchy(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).FirstOrDefault((FieldInfo f) => listDeEnvolturasType.IsAssignableFrom(f.FieldType));
				if (fieldInfo != null)
				{
					enumerable = fieldInfo.GetValue(dialogosDePersonalidades) as IEnumerable<IEnvolturaCondicionalDeHolders>;
				}
				else
				{
					PropertyInfo propertyInfo = dialogosDePersonalidades.GetType().GetPropertiesFlattenHierarchy(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).FirstOrDefault((PropertyInfo f) => listDeEnvolturasType.IsAssignableFrom(f.PropertyType));
					if (propertyInfo != null)
					{
						enumerable = propertyInfo.GetValue(dialogosDePersonalidades) as IEnumerable<IEnvolturaCondicionalDeHolders>;
					}
				}
				if (enumerable == null)
				{
					UnityEngine.Debug.LogError("singleton de dialogos " + ((UnityEngine.Object)dialogosDePersonalidades).name + " no tiene field de " + listDeEnvolturasType.Name, (UnityEngine.Object)dialogosDePersonalidades);
				}
				else
				{
					list.AddRange(FindGrupos(enumerable));
				}
			}
			return new HashSet<DialogosLocalizadosGenericos>(list).ToList();
		}

		private static List<DialogosLocalizadosGenericos> FindGrupos(IEnumerable<IEnvolturaCondicionalDeHolders> inputValueCollection)
		{
			List<DialogosLocalizadosGenericos> list = new List<DialogosLocalizadosGenericos>();
			Type gruposType = typeof(IEnumerable<IHolderDeCollecionDeDialogoInfo>);
			foreach (IEnvolturaCondicionalDeHolders item in inputValueCollection)
			{
				IEnumerable<IHolderDeCollecionDeDialogoInfo> enumerable = null;
				FieldInfo fieldInfo = item.GetType().GetFieldsFlattenHierarchy(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).FirstOrDefault((FieldInfo f) => gruposType.IsAssignableFrom(f.FieldType));
				if (fieldInfo != null)
				{
					enumerable = fieldInfo.GetValue(item) as IEnumerable<IHolderDeCollecionDeDialogoInfo>;
				}
				else
				{
					PropertyInfo propertyInfo = item.GetType().GetPropertiesFlattenHierarchy(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).FirstOrDefault((PropertyInfo f) => gruposType.IsAssignableFrom(f.PropertyType));
					if (propertyInfo != null)
					{
						enumerable = propertyInfo.GetValue(item) as IEnumerable<IHolderDeCollecionDeDialogoInfo>;
					}
				}
				if (enumerable == null)
				{
					UnityEngine.Debug.LogError("singleton de dialogos " + ((UnityEngine.Object)item).name + " no tiene field de" + gruposType.Name, (UnityEngine.Object)item);
				}
				else
				{
					list.AddRange(FindCollecciones(enumerable));
				}
			}
			return list;
		}

		private static List<DialogosLocalizadosGenericos> FindCollecciones(IEnumerable<IHolderDeCollecionDeDialogoInfo> inputValueCollection)
		{
			List<DialogosLocalizadosGenericos> list = new List<DialogosLocalizadosGenericos>();
			Type colleccionType = typeof(IEnumerable<ListaDeDialogosBase>);
			foreach (IHolderDeCollecionDeDialogoInfo item in inputValueCollection)
			{
				IEnumerable<ListaDeDialogosBase> enumerable = null;
				FieldInfo fieldInfo = item.GetType().GetFieldsFlattenHierarchy(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).FirstOrDefault((FieldInfo f) => colleccionType.IsAssignableFrom(f.FieldType));
				if (fieldInfo != null)
				{
					enumerable = fieldInfo.GetValue(item) as IEnumerable<ListaDeDialogosBase>;
				}
				else
				{
					PropertyInfo propertyInfo = item.GetType().GetPropertiesFlattenHierarchy(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).FirstOrDefault((PropertyInfo f) => colleccionType.IsAssignableFrom(f.PropertyType));
					if (propertyInfo != null)
					{
						enumerable = propertyInfo.GetValue(item) as IEnumerable<ListaDeDialogosBase>;
					}
				}
				if (enumerable == null)
				{
					UnityEngine.Debug.LogError("singleton de dialogos " + ((UnityEngine.Object)item).name + " no tiene field de" + colleccionType.Name, (UnityEngine.Object)item);
					continue;
				}
				list.AddRange(from c in enumerable
					select c as DialogosLocalizadosGenericos into d
					where d != null
					select d);
			}
			return list;
		}

		public static List<DialogosLocalizadosGenericos> CargarTodosLosMapas()
		{
			if (Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			if (!Application.isEditor)
			{
				throw new InvalidOperationException();
			}
			return new List<DialogosLocalizadosGenericos>();
		}

		public static List<DialogosLocalizadosGenericos> CargarTodosLosMapasEnCarpeta()
		{
			if (Application.isPlaying)
			{
				throw new InvalidOperationException();
			}
			if (!Application.isEditor)
			{
				throw new InvalidOperationException();
			}
			return new List<DialogosLocalizadosGenericos>();
		}
	}
}
