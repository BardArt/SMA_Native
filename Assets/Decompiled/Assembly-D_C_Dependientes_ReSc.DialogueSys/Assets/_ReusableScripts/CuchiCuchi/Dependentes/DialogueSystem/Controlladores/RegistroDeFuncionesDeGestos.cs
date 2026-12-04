using System;
using Assets.Base.BeachGirl.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Controladores.ControlladoresDeColoDePrioridad;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Controllers.Ojos.Parpadeos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using PixelCrushers.DialogueSystem;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Controlladores
{
	public class RegistroDeFuncionesDeGestos : CustomMonobehaviour
	{
		public static class EnojarSufrir
		{
			public static void Gestuar(Character female, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				if (female == null)
				{
					return;
				}
				ControlladorDeGestosFacialesEmocionales componentInChildren = female.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
				if (componentInChildren == null)
				{
					return;
				}
				ControladorDeGestosConCabeza componentInChildren2 = female.GetComponentInChildren<ControladorDeGestosConCabeza>();
				if (!(componentInChildren2 == null))
				{
					ControladorDeGestosConHombros componentInChildren3 = female.GetComponentInChildren<ControladorDeGestosConHombros>();
					if (!(componentInChildren3 == null))
					{
						Cara.LamentarSonreir.Gestuar(componentInChildren, weightFace, duracionFace);
						Cabeza.Gestuar(componentInChildren2, TipoDeGestoDeCabeza.repulsion, 1f, weightHead);
						Hombros.Gestuar(componentInChildren3, TipoDeGestoDeHombro.achiquitar, 1f, weightHombros);
					}
				}
			}

			public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosConCabeza headController, ControladorDeGestosConHombros hombrosController, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				Cara.EnojarLamentar.Gestuar(fController, weightFace, duracionFace);
				Cabeza.Gestuar(headController, TipoDeGestoDeCabeza.repulsion, 1f, weightHead);
				Hombros.Gestuar(hombrosController, TipoDeGestoDeHombro.achiquitar, 1f, weightHombros);
			}
		}

		public static class SufrirAlegrar
		{
			public static void Gestuar(Character female, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				if (female == null)
				{
					return;
				}
				ControlladorDeGestosFacialesEmocionales componentInChildren = female.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
				if (componentInChildren == null)
				{
					return;
				}
				ControladorDeGestosConCabeza componentInChildren2 = female.GetComponentInChildren<ControladorDeGestosConCabeza>();
				if (!(componentInChildren2 == null))
				{
					ControladorDeGestosConHombros componentInChildren3 = female.GetComponentInChildren<ControladorDeGestosConHombros>();
					if (!(componentInChildren3 == null))
					{
						Cara.LamentarSonreir.Gestuar(componentInChildren, weightFace, duracionFace);
						Cabeza.Gestuar(componentInChildren2, TipoDeGestoDeCabeza.curiosidad, 1f, weightHead);
						Hombros.Gestuar(componentInChildren3, TipoDeGestoDeHombro.diagonales, 1f, weightHombros);
					}
				}
			}

			public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosConCabeza headController, ControladorDeGestosConHombros hombrosController, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				Cara.LamentarSonreir.Gestuar(fController, weightFace, duracionFace);
				Cabeza.Gestuar(headController, TipoDeGestoDeCabeza.curiosidad, 1f, weightHead);
				Hombros.Gestuar(hombrosController, TipoDeGestoDeHombro.diagonales, 1f, weightHombros);
			}
		}

		public static class Sufrir
		{
			public static void Gestuar(Character female, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				if (female == null)
				{
					return;
				}
				ControlladorDeGestosFacialesEmocionales componentInChildren = female.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
				if (componentInChildren == null)
				{
					return;
				}
				ControladorDeGestosConCabeza componentInChildren2 = female.GetComponentInChildren<ControladorDeGestosConCabeza>();
				if (!(componentInChildren2 == null))
				{
					ControladorDeGestosConHombros componentInChildren3 = female.GetComponentInChildren<ControladorDeGestosConHombros>();
					if (!(componentInChildren3 == null))
					{
						Cara.Lamentar.Gestuar(componentInChildren, weightFace, duracionFace);
						Cabeza.Gestuar(componentInChildren2, TipoDeGestoDeCabeza.dolor, 1f, weightHead);
						Hombros.Gestuar(componentInChildren3, TipoDeGestoDeHombro.achiquitar, 1f, weightHombros);
					}
				}
			}

			public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosConCabeza headController, ControladorDeGestosConHombros hombrosController, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				Cara.Lamentar.Gestuar(fController, weightFace, duracionFace);
				Cabeza.Gestuar(headController, TipoDeGestoDeCabeza.dolor, 1f, weightHead);
				Hombros.Gestuar(hombrosController, TipoDeGestoDeHombro.achiquitar, 1f, weightHombros);
			}
		}

		public static class Sorprender
		{
			public static void Gestuar(Character female, float weightFace, float weightHead, float weightHombros, float weightBoca, float duracion)
			{
				if (female == null)
				{
					return;
				}
				ControlladorDeGestosFacialesEmocionales componentInChildren = female.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
				if (componentInChildren == null)
				{
					return;
				}
				ControladorDeGestosConCabeza componentInChildren2 = female.GetComponentInChildren<ControladorDeGestosConCabeza>();
				if (componentInChildren2 == null)
				{
					return;
				}
				ControladorDeGestosConHombros componentInChildren3 = female.GetComponentInChildren<ControladorDeGestosConHombros>();
				if (componentInChildren3 == null)
				{
					return;
				}
				ControladorDeGestosDeBoca componentInChildren4 = female.GetComponentInChildren<ControladorDeGestosDeBoca>();
				if (!(componentInChildren4 == null))
				{
					OjosExpresionController componentInChildren5 = female.GetComponentInChildren<OjosExpresionController>();
					if (!(componentInChildren5 == null))
					{
						float duracionPorCiclo = Singleton<CurvasDeGestosConHombros>.instance.ObtenerDatosDeTipo(TipoDeGestoDeHombro.achiquitar).duracionPorCiclo;
						float duracionPorCiclo2 = Singleton<CurvasDeGestosConCabeza>.instance.ObtenerDatosDeTipo(Cabeza.overrrideNext ?? TipoDeGestoDeCabeza.sorpresa).duracionPorCiclo;
						Cara.Sorprender.Gestuar(componentInChildren, componentInChildren4, componentInChildren5, weightFace, duracion, 1f, weightBoca);
						Cabeza.Gestuar(componentInChildren2, TipoDeGestoDeCabeza.sorpresa, Mathf.Clamp(duracion, duracionPorCiclo2 * 0.75f, duracionPorCiclo2 * 2f), weightHead, duracionEsMod: false);
						Hombros.Gestuar(componentInChildren3, TipoDeGestoDeHombro.achiquitar, Mathf.Clamp(duracion, duracionPorCiclo * 0.75f, duracionPorCiclo * 2f), weightHombros, duracionEsMod: false);
					}
				}
			}
		}

		public static class Sonrreir
		{
			public static void Gestuar(Character female, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				if (female == null)
				{
					return;
				}
				ControlladorDeGestosFacialesEmocionales componentInChildren = female.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
				if (componentInChildren == null)
				{
					return;
				}
				ControladorDeGestosConCabeza componentInChildren2 = female.GetComponentInChildren<ControladorDeGestosConCabeza>();
				if (!(componentInChildren2 == null))
				{
					ControladorDeGestosConHombros componentInChildren3 = female.GetComponentInChildren<ControladorDeGestosConHombros>();
					if (!(componentInChildren3 == null))
					{
						Cara.Sonrreir.Gestuar(componentInChildren, weightFace, duracionFace);
						Cabeza.Gestuar(componentInChildren2, TipoDeGestoDeCabeza.confucion, 1f, weightHead * 0.333f);
						Hombros.Gestuar(componentInChildren3, TipoDeGestoDeHombro.sacarPecho, 1f, weightHombros * 0.333f);
					}
				}
			}

			public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosConCabeza headController, ControladorDeGestosConHombros hombrosController, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				Cara.Sonrreir.Gestuar(fController, weightFace, duracionFace);
				Cabeza.Gestuar(headController, TipoDeGestoDeCabeza.confucion, 1f, weightHead * 0.333f);
				Hombros.Gestuar(hombrosController, TipoDeGestoDeHombro.sacarPecho, 1f, weightHombros * 0.333f);
			}
		}

		public static class Lamentar
		{
			public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosConCabeza headController, ControladorDeGestosConHombros hombrosController, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				Cara.Lamentar.Gestuar(fController, weightFace, duracionFace);
				Cabeza.Gestuar(headController, TipoDeGestoDeCabeza.acentuarLado, 1f, weightHead);
				Hombros.Gestuar(hombrosController, TipoDeGestoDeHombro.demalas, 1f, weightHombros);
			}
		}

		public static class Enojar
		{
			public static void Gestuar(Character female, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				if (female == null)
				{
					return;
				}
				ControlladorDeGestosFacialesEmocionales componentInChildren = female.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
				if (componentInChildren == null)
				{
					return;
				}
				ControladorDeGestosConCabeza componentInChildren2 = female.GetComponentInChildren<ControladorDeGestosConCabeza>();
				if (!(componentInChildren2 == null))
				{
					ControladorDeGestosConHombros componentInChildren3 = female.GetComponentInChildren<ControladorDeGestosConHombros>();
					if (!(componentInChildren3 == null))
					{
						Cara.Enojar.Gestuar(componentInChildren, weightFace, duracionFace);
						Cabeza.Gestuar(componentInChildren2, TipoDeGestoDeCabeza.dolor, 1.55f.Random(0.15f), weightHead * 0.666f);
						Hombros.Gestuar(componentInChildren3, TipoDeGestoDeHombro.achiquitar, 1.25f.Random(0.1f), weightHombros * 0.666f);
					}
				}
			}

			public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosConCabeza headController, ControladorDeGestosConHombros hombrosController, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				Cara.Enojar.Gestuar(fController, weightFace, duracionFace);
				Cabeza.Gestuar(headController, TipoDeGestoDeCabeza.dolor, 1.55f.Random(0.15f), weightHead * 0.666f);
				Hombros.Gestuar(hombrosController, TipoDeGestoDeHombro.achiquitar, 1.25f.Random(0.1f), weightHombros * 0.666f);
			}
		}

		public static class Asustar
		{
			public static void Gestuar(Character female, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				if (female == null)
				{
					return;
				}
				ControlladorDeGestosFacialesEmocionales componentInChildren = female.GetComponentInChildren<ControlladorDeGestosFacialesEmocionales>();
				if (componentInChildren == null)
				{
					return;
				}
				ControladorDeGestosConCabeza componentInChildren2 = female.GetComponentInChildren<ControladorDeGestosConCabeza>();
				if (!(componentInChildren2 == null))
				{
					ControladorDeGestosConHombros componentInChildren3 = female.GetComponentInChildren<ControladorDeGestosConHombros>();
					if (!(componentInChildren3 == null))
					{
						float duracionPorCiclo = Singleton<CurvasDeGestosConHombros>.instance.ObtenerDatosDeTipo(TipoDeGestoDeHombro.achiquitar).duracionPorCiclo;
						float duracionPorCiclo2 = Singleton<CurvasDeGestosConCabeza>.instance.ObtenerDatosDeTipo(Cabeza.overrrideNext ?? TipoDeGestoDeCabeza.sorpresa).duracionPorCiclo;
						Cara.Asustar.Gestuar(componentInChildren, weightFace, duracionFace);
						Cabeza.Gestuar(componentInChildren2, TipoDeGestoDeCabeza.sorpresa, Mathf.Clamp(duracionFace, duracionPorCiclo2 * 0.75f, duracionPorCiclo2 * 2f), weightHead, duracionEsMod: false);
						Hombros.Gestuar(componentInChildren3, TipoDeGestoDeHombro.achiquitar, Mathf.Clamp(duracionFace, duracionPorCiclo * 0.75f, duracionPorCiclo * 2f), weightHombros, duracionEsMod: false);
					}
				}
			}

			public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosConCabeza headController, ControladorDeGestosConHombros hombrosController, float weightFace, float weightHead, float weightHombros, float duracionFace)
			{
				float duracionPorCiclo = Singleton<CurvasDeGestosConHombros>.instance.ObtenerDatosDeTipo(TipoDeGestoDeHombro.achiquitar).duracionPorCiclo;
				float duracionPorCiclo2 = Singleton<CurvasDeGestosConCabeza>.instance.ObtenerDatosDeTipo(Cabeza.overrrideNext ?? TipoDeGestoDeCabeza.sorpresa).duracionPorCiclo;
				Cara.Asustar.Gestuar(fController, weightFace, duracionFace);
				Cabeza.Gestuar(headController, TipoDeGestoDeCabeza.sorpresa, Mathf.Clamp(duracionFace, duracionPorCiclo2 * 0.75f, duracionPorCiclo2 * 2f), weightHead, duracionEsMod: false);
				Hombros.Gestuar(hombrosController, TipoDeGestoDeHombro.achiquitar, Mathf.Clamp(duracionFace, duracionPorCiclo * 0.75f, duracionPorCiclo * 2f), weightHombros, duracionEsMod: false);
			}
		}

		public static class Ojos
		{
			public static void Gestuar(OjosExpresionController ojosController, OjosExpresionController.Tipo tipo, float weight, float duracion)
			{
				if (duracion > 0f && weight > 0f)
				{
					ojosController.Cambiar(tipo, 1, duracion, ControllerPrioridadConfig.interrumpir, weight * 100f * weight.OutPow(1.5f));
				}
				else
				{
					ojosController.Cancelar(tipo);
				}
			}
		}

		public static class Cara
		{
			public static class Sorprender
			{
				public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, ControladorDeGestosDeBoca jawController, OjosExpresionController ojosController, float weight, float duracion, float ojosW = 1f, float jawW = 1f)
				{
					if (duracion > 0f && weight > 0f)
					{
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, duracion, weight, Mathf.Lerp(0f, 0.66f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, duracion, Mathf.Lerp(0f, 0.9f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, duracion, Mathf.Lerp(0f, 0.9f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, duracion, Mathf.Lerp(0f, 0.666f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, duracion, Mathf.Lerp(0f, 0.9f, weight));
						if (jawW > 0f)
						{
							jawController.Gestuar(TiposDeGestosDeBoca.sorprender, jawW * weight.OutPow(1.33f) * 0.75f, 1, ControllerPrioridadConfig.interrumpir, duracion, puedePonerEnCola: false);
						}
						if (ojosW > 0f)
						{
							ojosController.Cambiar(OjosExpresionController.Tipo.agrandar, 1, duracion, ControllerPrioridadConfig.interrumpir, ojosW * 100f * weight.OutPow(1.5f));
						}
					}
					else
					{
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 0f, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, 0f, 0f);
						jawController.DetenerGesto(TiposDeGestosDeBoca.sorprender);
						ojosController.Cancelar(OjosExpresionController.Tipo.agrandar);
					}
				}
			}

			public static class Sonrreir
			{
				public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, float weight, float duracion)
				{
					if (duracion > 0f && weight > 0f)
					{
						UsarBoca(fController, weight, duracion);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, duracion, weight, Mathf.Lerp(0.33f, 1f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, duracion, Mathf.Lerp(0.3f, 0.9f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, duracion, Mathf.Lerp(0.1f, 0.5f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, duracion, Mathf.Lerp(0.3f, 0.9f, weight));
					}
					else
					{
						UsarBoca(fController, 0f, 0f);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0f, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, 0f, 0f);
					}
				}
			}

			public static class EnojarLamentar
			{
				public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, float weight, float duracion)
				{
					if (duracion > 0f && weight > 0f)
					{
						UsarBoca(fController, weight * 0.75f, duracion);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, duracion, weight, Mathf.Lerp(0.33f, 1f, weight));
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, duracion, weight, Mathf.Lerp(0.33f, 1f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, duracion, Mathf.Lerp(0.1f, 0.5f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
					}
					else
					{
						UsarBoca(fController, 0f, 0f);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 0f, 0f, 0f);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, 0f, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, 0f, 0f);
					}
				}
			}

			public static class LamentarSonreir
			{
				public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, float weight, float duracion)
				{
					if (duracion > 0f && weight > 0f)
					{
						UsarBoca(fController, weight * 1f, duracion);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, duracion, weight, Mathf.Lerp(0.333f, 1f, weight));
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, duracion, weight, Mathf.Lerp(0.2f, 0.75f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, duracion, Mathf.Lerp(0.1f, 0.5f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
					}
					else
					{
						UsarBoca(fController, 0f, 0f);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 0f, 0f, 0f);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0f, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, 0f, 0f);
					}
				}
			}

			public static class Lamentar
			{
				public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, float weight, float duracion)
				{
					if (duracion > 0f && weight > 0f)
					{
						UsarBoca(fController, weight * 0.75f, duracion);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, duracion, weight, Mathf.Lerp(0.33f, 1f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, duracion, Mathf.Lerp(0.1f, 0.5f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
					}
					else
					{
						UsarBoca(fController, 0f, 0f);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 0f, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, 0f, 0f);
					}
				}
			}

			public static class Enojar
			{
				public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, float weight, float duracion)
				{
					if (duracion > 0f && weight > 0f)
					{
						UsarBoca(fController, weight, duracion);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, duracion, weight, Mathf.Lerp(0.33f, 1f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, duracion, Mathf.Lerp(0.3f, 0.9f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, duracion, Mathf.Lerp(0.3f, 0.9f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, duracion, Mathf.Lerp(0.3f, 0.9f, weight));
					}
					else
					{
						UsarBoca(fController, 0f, 0f);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, 0f, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, 0f, 0f);
					}
				}
			}

			public static class Asustar
			{
				public static void Gestuar(ControlladorDeGestosFacialesEmocionales fController, float weight, float duracion)
				{
					if (duracion > 0f && weight > 0f)
					{
						UsarBoca(fController, weight, duracion);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, duracion, weight, Mathf.Lerp(0.33f, 1f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, duracion, Mathf.Lerp(0.3f, 0.9f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, duracion, Mathf.Lerp(0.3f, 0.9f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, duracion, Mathf.Lerp(0.3f, 0.9f, weight));
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, duracion, Mathf.Lerp(0.2f, 0.75f, weight));
					}
					else
					{
						UsarBoca(fController, 0f, 0f);
						Exagerar(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.miedo, 0f, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria, 0f, 0f);
						Suprimir(fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer, 0f, 0f);
					}
				}
			}

			public static void UsarBoca(ControlladorDeGestosFacialesEmocionales fController, float minWeight, float duracion)
			{
				if (duracion > 0f && minWeight > 0f)
				{
					fController.expresionsValuesBoca.durationOverride = duracion;
					fController.expresionsValuesBoca.targetValueByOverrride = minWeight;
				}
				else
				{
					fController.expresionsValuesBoca.DejarDeUsar();
				}
			}

			public static void Exagerar(ControlladorDeGestosFacialesEmocionales fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipo, float duracion, float weight, float minExpresionValue)
			{
				if (duracion > 0f && weight > 0f)
				{
					fController.ExagerarTipoDeExpresionPor(tipo, duracion, weight, minExpresionValue);
				}
				else
				{
					fController.DejarDeExagerarTipoDeExpresion(tipo);
				}
			}

			public static void Suprimir(ControlladorDeGestosFacialesEmocionales fController, ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipo, float duracion, float weight)
			{
				if (duracion > 0f && weight > 0f)
				{
					fController.SuprimirTipoDeExpresionPor(tipo, duracion, weight);
				}
				else
				{
					fController.DejarDeSuprimirTipoDeExpresion(tipo);
				}
			}

			public static void Exagerar(ControlladorDeGestosFacialesEmocionales fController, float duracion)
			{
				if (duracion > 0f)
				{
					fController.ExagerarPor(duracion);
				}
				else
				{
					fController.DejarDeExagerar();
				}
			}
		}

		public static class Hombros
		{
			public static void Gestuar(ControladorDeGestosConHombros fController, TipoDeGestoDeHombro tipo, float duracion, float amplitudMod, bool duracionEsMod = true)
			{
				if (duracion > 0f && amplitudMod > 0f)
				{
					if (duracionEsMod)
					{
						duracion = Mathf.Clamp(duracion, 0.666f, 1.5f);
						fController.Gestuar(tipo, amplitudMod, duracion, ControllerPrioridadConfig.interrumpir, puedePonerEnCola: false);
					}
					else
					{
						fController.GestuarOverridingDuracion(tipo, amplitudMod, duracion, ControllerPrioridadConfig.interrumpir, puedePonerEnCola: false);
					}
				}
				else
				{
					fController.currentStado.DetenerOrdenEnSlot(0);
				}
			}
		}

		public static class Cabeza
		{
			public static TipoDeGestoDeCabeza? overrrideNext;

			public static void Gestuar(ControladorDeGestosConCabeza fController, TipoDeGestoDeCabeza tipo, float duracion, float amplitudMod, bool duracionEsMod = true)
			{
				tipo = overrrideNext ?? tipo;
				amplitudMod = (overrrideNext.HasValue ? Mathf.Lerp(amplitudMod, 1f, 0.8f) : amplitudMod);
				if (duracion > 0f && amplitudMod > 0f)
				{
					if (duracionEsMod)
					{
						duracion = Mathf.Clamp(duracion, 0.666f, 1.5f);
						fController.Gestuar(tipo, amplitudMod, duracion, ControllerPrioridadConfig.interrumpir, puedePonerEnCola: false);
					}
					else
					{
						fController.GestuarOverridingDuracion(tipo, amplitudMod, duracion, ControllerPrioridadConfig.interrumpir, puedePonerEnCola: false);
					}
				}
				else
				{
					fController.currentStado.DetenerOrdenEnSlot(0);
				}
				overrrideNext = null;
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			Lua.RegisterFunction("GestuarReaccion", this, GetType().GetMethod("GestuarReaccion"));
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			Lua.UnregisterFunction("GestuarReaccion");
		}

		private Character ObtenerCharacter(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
		}

		public void GestuarReaccion(string id, object reaccionObj, float weight)
		{
			try
			{
				Character femaleChar = ObtenerCharacter(id);
				if (!Enum.TryParse<ReaccionHumana>(reaccionObj.ToString(), out var result))
				{
					Debug.LogException(new InvalidOperationException(), this);
				}
				else
				{
					Gestuar(femaleChar, result, weight);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception, this);
			}
		}

		public static void Gestuar(Character femaleChar, ReaccionHumana reaccion, float weight)
		{
			if (reaccion != ReaccionHumana.None && !(weight <= 0f) && !(femaleChar == null))
			{
				float num = Mathf.InverseLerp(0f, 1f, weight).OutPow(3f);
				float weightHead = Mathf.Clamp01(num.Random(0.75f));
				float weightHombros = Mathf.Clamp01(num.Random(0.75f));
				float num2 = Mathf.Lerp(15f, 60f, num);
				switch (reaccion)
				{
				case ReaccionHumana.concentToHero:
				case ReaccionHumana.placer:
				case ReaccionHumana.arousal:
				case ReaccionHumana.alegria:
				case ReaccionHumana.felicidad:
				case ReaccionHumana.desHielo:
					Sonrreir.Gestuar(femaleChar, num, weightHead, weightHombros, num2);
					break;
				case ReaccionHumana.dolor:
				case ReaccionHumana.tristeza:
					Sufrir.Gestuar(femaleChar, num, weightHead, weightHombros, num2 * 1.5f);
					break;
				case ReaccionHumana.rabia:
					Enojar.Gestuar(femaleChar, num, weightHead, weightHombros, num2 * 2f);
					break;
				case ReaccionHumana.miedo:
					Asustar.Gestuar(femaleChar, num, weightHead, weightHombros, num2 * 2f);
					break;
				default:
					throw new ArgumentOutOfRangeException(reaccion.ToString());
				}
			}
		}
	}
}
