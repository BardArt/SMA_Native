using System;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Scenas;
using TValleCustomClases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.LookAt
{
	public sealed class ReactorGeneralLookAt : ReactorLookAtBase<ICalculoDeInteracionEstimulanteDeParteEstimulante>
	{
		public bool flagOnlyUseEyes;

		public float estimuloDadoOjosCoolDownMod = 3f;

		public float estimuloDadoOjosDuracionMod = 1.5f;

		public float duracionMirarMaleOjosMod = 1f;

		private CoolDown m_coolDownVisualDadaOjos = new CoolDown();

		private float modPorSeveridad;

		private bool tocandoOjos;

		private bool viendoSemen;

		protected sealed override bool CalculoEsValido(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo)
		{
			if (calculo is ICalculoDeEstimuloVisual calculoDeEstimuloVisual && calculoDeEstimuloVisual.estimuloBasico.tipo == DireccionDeEstimulo.dada && calculoDeEstimuloVisual.estimulanteParte == ParteQuePuedeEstimular.ojos && m_coolDownVisualDadaOjos.isOn)
			{
				return false;
			}
			if (calculo.estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.coital && calculo.estimuloBasico.partesDelCuerpoHumanoEstimuladasSet.Contains(9))
			{
				flagOnlyUseEyes = true;
			}
			if (calculo.estimuloBasico.transformEstimulante != null && calculo.estimuloBasico.transformEstimulado != null)
			{
				if (!(calculo.estimuloBasico.estimulante != null))
				{
					if (calculo.estimuloBasico.posicionDefinida)
					{
						return calculo.estimuloBasico.posicionGlobalDelEstimulo != Vector3.zero;
					}
					return false;
				}
				return true;
			}
			return false;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo)
		{
			return 1f;
		}

		protected sealed override float CoolDownModificadorParaCalculo(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo)
		{
			viendoSemen = false;
			tocandoOjos = false;
			ICalculoDeEstimuloCoitalHole obj = calculo as ICalculoDeEstimuloCoitalHole;
			modPorSeveridad = 1f;
			ReactorSegundario.GetEstadoConMasEstimuloTotal(calculo, out var estado);
			modPorSeveridad = Mathf.Lerp(1f, 0.75f, estado.severidadConPost);
			if (obj != null)
			{
				modPorSeveridad = modPorSeveridad.InPow(4f);
			}
			if (calculo.estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.tactil && calculo.estimuloBasico.ContineParte(ParteDelCuerpoHumano.globosOculares))
			{
				tocandoOjos = true;
				modPorSeveridad = modPorSeveridad.InPow(8f);
				ResetCambioDeTipoDeMirarEnCoolDown();
			}
			if (calculo.estimuloBasico.tipoDeEstimulo == TipoDeEstimulo.visual && calculo.estimuloBasico.tipo == DireccionDeEstimulo.dada && calculo.estimulanteParte == ParteQuePuedeEstimular.semen)
			{
				viendoSemen = true;
				modPorSeveridad = modPorSeveridad.InPow(8f);
				ResetCambioDeTipoDeMirarEnCoolDown();
			}
			return modPorSeveridad;
		}

		protected sealed override bool ReaccionarCalculo(ICalculoDeInteracionEstimulanteDeParteEstimulante calculo)
		{
			bool flag = flagOnlyUseEyes;
			flagOnlyUseEyes = false;
			if (!flag)
			{
				ICharactersSceneInteractions charactersSceneInteractions = (Singleton<InteraccionesEnScena>.IsInScene ? Singleton<InteraccionesEnScena>.instance.GetTakingPlaceInteractions(CurrentMainCharacter<CurrentMainChar, MainChar>.current.character, CurrentMainCharacter<CurrentTargetChar, TargetChar>.current.character) : null);
				if (charactersSceneInteractions != null)
				{
					flag = charactersSceneInteractions.PeekIsValid(TriggeringBodyPart.penis, SensitiveBodyPart.throat, InterationReceivedType.penetration, Emotion.All, reachedMaxValue: false);
				}
			}
			ICalculoDeEstimuloCoitalHole calculoDeEstimuloCoitalHole = calculo as ICalculoDeEstimuloCoitalHole;
			int num = ReactorSegundario.PrioridadParcer(calculo, (calculoDeEstimuloCoitalHole == null) ? 1 : 2) * ((!tocandoOjos) ? 1 : 2) * ((!viendoSemen) ? 1 : 2);
			if (!dependencias.controller.TipoDeOrdenEstaLibrePrioridad(0, num, inclusive: false, out var orden, out var _) && (!orden.stared || orden.currentTimeMod < 0.75f))
			{
				if (debugLog)
				{
					MonoBehaviour.print("-controllador de lookat esta ocupado.");
				}
				return false;
			}
			Character character = null;
			if (!(calculo.estimuloBasico.estimulante is IPertenecibleDeCharacter obj))
			{
				character = calculo.estimuloBasico.estimulante as Character;
			}
			else
			{
				try
				{
					character = (Character)obj.GetRootOwner();
				}
				catch (Exception ex)
				{
					Debug.LogError("TODO: Para ahorrar tiempo no se implemento icharacter sino character directamente");
					throw ex;
				}
			}
			if (character == null)
			{
				character = calculo.estimuloBasico.estimulante.GetComponentInParent<Character>();
			}
			Transform transform = null;
			bool flag2 = character != null;
			if (flag2)
			{
				transform = ((character.cameraAtadaTransform != null) ? character.cameraAtadaTransform : character.trasnformParaObservar);
			}
			Vector3 posicionGlobalDelEstimulo = calculo.estimuloBasico.posicionGlobalDelEstimulo;
			bool flag3 = PuedeMirarPosicion(calculo) && PuedeMirarPosicionSegunCharacter(calculo, dependencias.controller, transform, posicionGlobalDelEstimulo) && calculo.estimuloBasico.transformEstimulado != null && calculo.estimuloBasico.posicionDefinida && posicionGlobalDelEstimulo != Vector3.zero && PuedeMirarPosicionSegunVelocidad(calculo);
			if (!flag2 && !flag3)
			{
				if (debugLog)
				{
					MonoBehaviour.print("-no se puede mirar productor ni posicion.");
				}
				return false;
			}
			bool flag4 = (flag3 && base.chanceDeVerPosicionDelEstimulo.ProcPorcentaje(modPorSeveridad)) || (flag3 && !flag2) || (flag3 && tocandoOjos) || (flag3 && viendoSemen);
			bool flag5 = calculo.estimuloBasico.tieneCopiaInvertida && calculo.estimuloInvertidoBasico != null && 85f.ProcPorcentaje(modPorSeveridad);
			flag4 = flag4 || flag5;
			if (ExisteCambioDeTipoDeMirar(flag4) && CambioDeTipoDeMirarEnCoolDown(flag4, flag3 && flag2, calculo, modPorSeveridad))
			{
				if (debugLog)
				{
					MonoBehaviour.print("-cambio negado. mirar posicion era: " + flag4);
				}
				flag4 = !flag4;
			}
			Transform transform2 = calculo.estimuloBasico.transformEstimulante;
			bool flag6 = false;
			bool flag7 = false;
			bool flag8 = false;
			bool flag9 = false;
			if (flag4 && (bool)character)
			{
				flag6 = character.ObjetoEsMiMano(transform2);
				flag7 = character.ObjetoEsMiPene(transform2);
				flag8 = character.ObjetoEsMiDedo(transform2);
				flag9 = calculo.estimulanteParte == ParteQuePuedeEstimular.semen;
				if (!flag6 && !flag7 && !flag8 && !flag9 && Vector3.Distance(character.worldFirstPersonViewPoint, posicionGlobalDelEstimulo) < character.escala * 0.25f)
				{
					flag4 = false;
				}
			}
			if (!flag4 && !flag2)
			{
				if (debugLog)
				{
					MonoBehaviour.print("-no se puede mirar productor ni posicion.");
				}
				return false;
			}
			Transform transform3 = null;
			Vector3 localOffSet = Vector3.zero;
			if (flag4)
			{
				if (flag2 && (flag6 || flag7 || flag8 || flag9))
				{
					MaleChar maleChar = character as MaleChar;
					bool flag10 = maleChar != null;
					if (flag7 && flag10)
					{
						transform2 = (maleChar.peneDeCharacter.isPenetrating ? maleChar.peneDeCharacter.parteBase : transform2);
					}
					if (flag8 && flag10)
					{
						transform2 = (maleChar.dedoPeneDeCharacter.isPenetrating ? maleChar.dedoPeneDeCharacter.parteBase : transform2);
					}
					transform3 = transform2;
					localOffSet = Vector3.zero;
				}
				else if (calculo.estimuloBasico.tipo == DireccionDeEstimulo.recibida)
				{
					transform3 = calculo.estimuloBasico.transformEstimulado;
					localOffSet = transform3.InverseTransformPoint(posicionGlobalDelEstimulo);
				}
				else
				{
					transform3 = calculo.estimuloBasico.transformEstimulante;
					localOffSet = transform3.InverseTransformPoint(posicionGlobalDelEstimulo);
				}
			}
			else if (flag2)
			{
				transform3 = transform;
			}
			if (transform3 == null)
			{
				if (debugLog)
				{
					MonoBehaviour.print("-no se puede mirar productor por q no tiene transform de referencia para poder ver.");
				}
				return false;
			}
			LookAtControllerV2.LookAtType head = LookAtControllerV2.LookAtType.fijamente;
			LookAtControllerV2.LookAtType ojos = LookAtControllerV2.LookAtType.fijamente;
			ObtenerTipoDeLookAt(calculo, out head, out ojos, modPorSeveridad);
			float num2 = (flag4 ? base.verPosicionWeight : base.verProductornWeight);
			float weigthOjos = (flag4 ? base.verPosicionWeightOjos : base.verProductornWeightOjos);
			float num3 = ObtenerLookAtModDeSeveridad(calculo);
			num3 *= ObtenerLookAtMod(calculo);
			num3 = Mathf.Clamp(num3, 0.333f, 1f);
			float num4 = base.duracionSegunTrait;
			num4 = ((!flag4) ? (num4 * duracionMirarMaleOjosMod) : Mathf.Max(num4 * 0.75f, baseConfig.coolDownGeneral));
			ICalculoDeEstimuloVisual calculoDeEstimuloVisual = calculo as ICalculoDeEstimuloVisual;
			if (calculoDeEstimuloVisual != null && calculoDeEstimuloVisual.estimuloBasico.tipo == DireccionDeEstimulo.dada && calculoDeEstimuloVisual.estimulanteParte == ParteQuePuedeEstimular.ojos)
			{
				num4 *= estimuloDadoOjosDuracionMod;
			}
			bool num5 = dependencias.controller.Mirar(flag ? 0.01f : num2, weigthOjos, transform3, head, evadeConstantemente: true, ojos, evadeConstantementeEyes: true, num3, num + 150, num4, ControllerPrioridadConfig.prioridad, localOffSet);
			if (num5 && calculoDeEstimuloVisual != null && calculoDeEstimuloVisual.estimuloBasico.tipo == DireccionDeEstimulo.dada && calculoDeEstimuloVisual.estimulanteParte == ParteQuePuedeEstimular.ojos)
			{
				float num6 = base.coolDownModDadaOjos;
				m_coolDownVisualDadaOjos.ApplyNextRandomMod(baseConfig.coolDownGeneral * estimuloDadoOjosCoolDownMod * num6 + num4 * num6, 0.5f);
			}
			return num5;
		}

		private float ObtenerLookAtModDeSeveridad(ICalculoDeInteracionEstimulante calculo)
		{
			ReactorSegundario.GetEstadoConMasEstimuloTotal(calculo, out var estado);
			float severidadConPost = estado.severidadConPost;
			float t = Mathf.InverseLerp(0f, 0.333f, severidadConPost);
			return Mathf.Lerp(0.666f, 1f, t);
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
		}
	}
}
