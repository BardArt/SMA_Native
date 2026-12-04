using System;
using Assets.Base.Behaviours.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.AI.Reactores.Effector
{
	public abstract class ReactorConEffector<TCalculo> : ReactorACalculoDeEstimulo<TCalculo> where TCalculo : class, ICalculoDeEstimulo
	{
		protected enum TipoDeOxigeno
		{
			saturacion,
			cansamiento,
			ahogamiento
		}

		public enum EffectorsControllerTipo
		{
			shoulder,
			thigh,
			hand,
			foot
		}

		public bool debugLogEffector;

		public bool debugDraw;

		public float modDeDistancia = 1f;

		public float modDeDuracion = 1f;

		protected IFemaleCharacterIdleable m_IFemaleCharacterIdleable;

		protected IIKUpdater m_updater;

		protected ICharacterRespirador m_characterRespirador;

		protected IPuppetManipulable m_manipulable;

		[Header("Como Effector")]
		public ConfigDeReacctorConEffector effectorConfig = new ConfigDeReacctorConEffector();

		public CoolDownPorTipo coolDownPorTipo;

		public DependenciasGetter dependencias = new DependenciasGetter();

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_IFemaleCharacterIdleable = this.GetComponentEnRoot<IFemaleCharacterIdleable>();
			if (m_IFemaleCharacterIdleable == null)
			{
				throw new ArgumentNullException("m_IFemaleCharacterIdleable", "m_IFemaleCharacterIdleable null reference.");
			}
			m_characterRespirador = this.GetComponentEnRoot<ICharacterRespirador>();
			if (m_characterRespirador == null)
			{
				throw new ArgumentNullException("m_characterRespirador", "m_characterRespirador null reference.");
			}
			m_manipulable = this.GetComponentEnRoot<IPuppetManipulable>();
			if (m_manipulable == null)
			{
				throw new ArgumentNullException("m_manipulable", "m_manipulable null reference.");
			}
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("m_updater", "m_updater null reference.");
			}
			coolDownPorTipo = new CoolDownPorTipo(() => effectorConfig.effectorsTipoCoolDownTime);
			dependencias.Init(this);
		}

		protected Vector3 ObtenerNormalDelEstimulo(InteracionEstimulanteBasica estimulo, EffectorsController.Tipo a, EffectorsController.Tipo? b, bool corregirUpPlane, bool corregirRightPlane, float tUpMod, float tRightMod)
		{
			if (!b.HasValue)
			{
				return ObtenerNormalDelEstimulo(estimulo, a, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod).normalized;
			}
			return (ObtenerNormalDelEstimulo(estimulo, a, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod) + ObtenerNormalDelEstimulo(estimulo, b.Value, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod)).normalized;
		}

		protected Vector3 ObtenerNormalDelEstimulo(Vector3 normalGlobalDelEstimulo, EffectorsController.Tipo a, EffectorsController.Tipo? b, bool corregirUpPlane, bool corregirRightPlane, float tUpMod, float tRightMod)
		{
			if (!b.HasValue)
			{
				return ObtenerNormalDelEstimulo(normalGlobalDelEstimulo, a, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod).normalized;
			}
			return (ObtenerNormalDelEstimulo(normalGlobalDelEstimulo, a, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod) + ObtenerNormalDelEstimulo(normalGlobalDelEstimulo, b.Value, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod)).normalized;
		}

		protected float ModDeDistanciaPorInteracionEjecutandose()
		{
			if (dependencias.interactionEffectorController.InteractuandoEnLayers(FullBodyBipedEffector.LeftHand, 1.IKLayerFromToLast()) || dependencias.interactionEffectorController.InteractuandoEnLayers(FullBodyBipedEffector.RightHand, 1.IKLayerFromToLast()))
			{
				return 0.75f;
			}
			if (dependencias.interactionEffectorController.InteractuandoEnLayers(FullBodyBipedEffector.LeftFoot, 1.IKLayerFromToLast()) || dependencias.interactionEffectorController.InteractuandoEnLayers(FullBodyBipedEffector.RightFoot, 1.IKLayerFromToLast()))
			{
				return 0.75f;
			}
			return 1f;
		}

		protected float ModDeDistanciaPorResponsividad()
		{
			HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.responcibidad);
			return traitScore switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 1.1f, 
				HumanTraitScore.muyAlto => 1.2f, 
				HumanTraitScore.bajo => 0.8f, 
				HumanTraitScore.muyBajo => 0.6f, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		protected float ModDeDuracionPorResponsividad()
		{
			HumanTraitScore traitScore = dependencias.personalidad.GetTraitScore(TraitHumano.responcibidad);
			return traitScore switch
			{
				HumanTraitScore.normal => 1f, 
				HumanTraitScore.alto => 1.05f, 
				HumanTraitScore.muyAlto => 1.1f, 
				HumanTraitScore.bajo => 0.95f, 
				HumanTraitScore.muyBajo => 0.9f, 
				_ => throw new ArgumentOutOfRangeException(traitScore.ToString()), 
			};
		}

		protected Vector3 ObtenerNormalDelEstimulo(InteracionEstimulanteBasica estimulo, EffectorsController.Tipo tipo, bool corregirUpPlane, bool corregirRightPlane, float tUpMod, float tRightMod)
		{
			return ObtenerNormalDelEstimulo(estimulo.normalGlobalDelEstimulo, tipo, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod);
		}

		protected Vector3 ObtenerNormalDelEstimulo(Vector3 normalGlobalDelEstimulo, EffectorsController.Tipo tipo, bool corregirUpPlane, bool corregirRightPlane, float tUpMod, float tRightMod)
		{
			Transform transform = dependencias.effectorsController.ObtenerBoneDeTipo(tipo);
			if (transform == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			_ = debugDraw;
			if (TryObtenerNormalDelDeteccionDePuntosDeApoyo(normalGlobalDelEstimulo, transform, out var normal))
			{
				return normal;
			}
			normal = normalGlobalDelEstimulo;
			_ = debugDraw;
			switch (tipo)
			{
			case EffectorsController.Tipo.body:
				TransformadorDeNormalSegunPlane(ref normal, HumanBodyBones.Spine, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod);
				break;
			case EffectorsController.Tipo.leftShoulder:
			case EffectorsController.Tipo.rightShoulder:
				TransformadorDeNormalSegunPlane(ref normal, HumanBodyBones.Chest, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod, 0.5f);
				break;
			case EffectorsController.Tipo.leftThigh:
				TransformadorDeNormalSegunPlane(ref normal, HumanBodyBones.LeftUpperLeg, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod);
				break;
			case EffectorsController.Tipo.rightThigh:
				TransformadorDeNormalSegunPlane(ref normal, HumanBodyBones.RightUpperLeg, corregirUpPlane, corregirRightPlane, tUpMod, tRightMod);
				break;
			case EffectorsController.Tipo.leftHand:
				InvertorDeNormalSegunDown(ref normal, HumanBodyBones.LeftHand);
				break;
			case EffectorsController.Tipo.rightHand:
				InvertorDeNormalSegunDown(ref normal, HumanBodyBones.RightHand);
				break;
			case EffectorsController.Tipo.leftFoot:
				InvertorDeNormalSegunDown(ref normal, HumanBodyBones.LeftFoot);
				break;
			case EffectorsController.Tipo.rightFoot:
				InvertorDeNormalSegunDown(ref normal, HumanBodyBones.RightFoot);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
			return normal;
		}

		private void InvertorDeNormalSegunDown(ref Vector3 normal, HumanBodyBones enumBone)
		{
			DatosDeBoneBase datosDeBoneBase = dependencias.character.bones.Obtener(enumBone);
			if (datosDeBoneBase != null)
			{
				Vector3 inNormal = -datosDeBoneBase.currentUp;
				if (!(Vector3.Dot(inNormal.normalized, normal.normalized) >= 0f))
				{
					normal = -Vector3.Reflect(-normal, inNormal);
				}
			}
		}

		private void TransformadorDeNormalSegunPlane(ref Vector3 normal, HumanBodyBones enumBone, bool usarUpPlane, bool usarRightPlane, float tUpMod, float tRightMod, float t = 0.9f)
		{
			DatosDeBoneBase datosDeBoneBase = dependencias.character.bones.Obtener(enumBone);
			if (datosDeBoneBase == null)
			{
				throw new ArgumentNullException("data", "data null reference.");
			}
			Vector3 result = normal;
			if (usarUpPlane)
			{
				_ = debugDraw;
				if (!RemovePlaneToNormal(result, datosDeBoneBase.currentUp, out result, t * tUpMod))
				{
					return;
				}
				_ = debugDraw;
			}
			if (usarRightPlane)
			{
				_ = debugDraw;
				if (!RemovePlaneToNormal(result, datosDeBoneBase.currentRight, out result, t * tRightMod))
				{
					return;
				}
				_ = debugDraw;
			}
			normal = result;
		}

		private bool RemovePlaneToNormal(Vector3 normal, Vector3 worldPlane, out Vector3 result, float w = 0.9f)
		{
			result = normal;
			if (w <= 0f)
			{
				return true;
			}
			result = Math3d.ProjectVectorOnPlane(worldPlane, normal);
			if (result == Vector3.zero)
			{
				return false;
			}
			result = result.normalized * normal.magnitude;
			result = Vector3.Lerp(normal, result, w);
			return true;
		}

		private bool TryObtenerNormalDelDeteccionDePuntosDeApoyo(Vector3 normalGlobalDelEstimulo, Transform bone, out Vector3 normal, float t = 0.9f)
		{
			normal = default(Vector3);
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone null reference.");
			}
			DeteccionDePuntosDeApoyoBase.PuntoMedio puntoMedio = dependencias.deteccionDePuntosDeApoyoDePuppet.BoneAPunto(bone);
			if (puntoMedio == null)
			{
				return false;
			}
			if (!puntoMedio.tocandoAlgo)
			{
				return false;
			}
			if (puntoMedio.tocandoNormal == Vector3.zero)
			{
				return false;
			}
			if (debugLog)
			{
				MonoBehaviour.print("-normal del calculo tactil sera desviada segun normal del contacto del detector de puntos de apoyo");
			}
			Vector3 vector = -puntoMedio.tocandoNormal;
			bool num = Vector3.Dot(vector, normalGlobalDelEstimulo) < 0f;
			normal = normalGlobalDelEstimulo;
			if (num)
			{
				normal = Math3d.ProjectVectorOnPlane(vector, normalGlobalDelEstimulo);
			}
			return true;
		}

		protected float ObtenerTiempoDeEffector()
		{
			float num = Mathf.Abs(effectorConfig.effectorDefaultDuration * effectorConfig.effectorDefaultDurationRandomRangeModV2);
			if (num >= effectorConfig.effectorDefaultDuration)
			{
				throw new InvalidOperationException();
			}
			float num2 = UnityEngine.Random.Range(0f - num, num);
			return effectorConfig.effectorDefaultDuration + num2;
		}

		protected float ObtenerTiempoDeEffector(float severidad, float offsetMod)
		{
			float num = ObtenerTiempoDeEffector();
			float num2 = Mathf.Lerp(1.1f, 0.9f, severidad) * Mathf.Clamp(1f / offsetMod, 0.9f, 1.1f);
			return (effectorConfig.effectorDefaultDuration + num) * num2;
		}

		protected float ObtenerDistanciaDeEffector(float severidad, float offsetMod)
		{
			float num = ObtenerDistanciaDeEffector();
			float num2 = Mathf.Lerp(0.8f, 1.2f, severidad) * Mathf.Clamp(offsetMod, 0.8f, 1.2f);
			return num * num2;
		}

		protected float ObtenerDistanciaDeEffector()
		{
			float num = Mathf.Abs(effectorConfig.effectorDefaultLocalDistance * effectorConfig.effectorDefaultLocalDistanceRandomRangeModV2);
			if (num >= effectorConfig.effectorDefaultLocalDistance)
			{
				throw new InvalidOperationException();
			}
			float num2 = UnityEngine.Random.Range(0f - num, num);
			return effectorConfig.effectorDefaultLocalDistance + num2;
		}

		protected bool PuedeReaccinarPorOxigeno(TipoDeOxigeno tipo)
		{
			return tipo switch
			{
				TipoDeOxigeno.saturacion => m_characterRespirador.saturacionDeOxigenoWeigth > 0f, 
				TipoDeOxigeno.cansamiento => m_characterRespirador.cansamientoWeight < 1f, 
				TipoDeOxigeno.ahogamiento => m_characterRespirador.ahogadoWeight < 1f, 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		protected float ObtenerDistanciaModPorOxigeno(TipoDeOxigeno tipo)
		{
			return tipo switch
			{
				TipoDeOxigeno.saturacion => Mathf.Lerp(0.01f, 1f, m_characterRespirador.saturacionDeOxigenoWeigth), 
				TipoDeOxigeno.cansamiento => Mathf.Lerp(1f, 0.01f, m_characterRespirador.cansamientoWeight), 
				TipoDeOxigeno.ahogamiento => Mathf.Lerp(1f, 0.01f, m_characterRespirador.ahogadoWeight), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		protected float ObtenerDuracionModPorOxigeno(TipoDeOxigeno tipo)
		{
			return tipo switch
			{
				TipoDeOxigeno.saturacion => Mathf.Lerp(2f, 1f, m_characterRespirador.saturacionDeOxigenoWeigth), 
				TipoDeOxigeno.cansamiento => Mathf.Lerp(1f, 2f, m_characterRespirador.cansamientoWeight), 
				TipoDeOxigeno.ahogamiento => Mathf.Lerp(1f, 2f, m_characterRespirador.ahogadoWeight), 
				_ => throw new ArgumentOutOfRangeException(tipo.ToString()), 
			};
		}

		protected bool PuedeReaccionPorManipulacion()
		{
			return !m_manipulable.siendoManipulado;
		}

		[Obsolete("", true)]
		protected float ObtenerModTiempoSegunEmocion(ICalculoDeEstimulo calculo)
		{
			return calculo.emocion.reaccion switch
			{
				ReaccionHumana.rabia => 0.85f, 
				ReaccionHumana.dolor => 1.1f, 
				ReaccionHumana.arousal => 1.2f, 
				ReaccionHumana.placer => 1.15f, 
				_ => 1f, 
			};
		}

		[Obsolete("", true)]
		protected float ObtenerModDistanciaSegunEmocion(ICalculoDeEstimulo calculo)
		{
			switch (calculo.emocion.reaccion)
			{
			case ReaccionHumana.None:
				return 1f;
			case ReaccionHumana.rabia:
				return 1.3f;
			case ReaccionHumana.miedo:
				return 1.2f;
			case ReaccionHumana.dolor:
				return 1.1f;
			case ReaccionHumana.asombro:
				return 1.05f;
			case ReaccionHumana.asco:
				return 1.05f;
			case ReaccionHumana.tristeza:
			case ReaccionHumana.decepcion:
			case ReaccionHumana.aburrimiento:
				return 1f;
			case ReaccionHumana.arousal:
				return 0.95f;
			case ReaccionHumana.placer:
				return 0.85f;
			case ReaccionHumana.concentToHero:
			case ReaccionHumana.alegria:
			case ReaccionHumana.felicidad:
			case ReaccionHumana.alivio:
				return 0.75f;
			default:
				throw new ArgumentOutOfRangeException(calculo.emocion.reaccion.ToString());
			}
		}

		protected float ObtenerModDuracionSegunEstimulo(ICalculoDeInteracionEstimulante calculo)
		{
			if (calculo == null)
			{
				return 1f;
			}
			float num = 1f;
			if (calculo.estimuloBasico.ContineParte(ParteDelCuerpoHumano.globosOculares))
			{
				num *= 0.75f;
			}
			return num;
		}

		protected float ObtenerModDistanciaSegunEstimulo(ICalculoDeInteracionEstimulante calculo)
		{
			if (calculo == null)
			{
				return 1f;
			}
			float num = 1f;
			if (calculo.estimuloBasico.ContineParte(ParteDelCuerpoHumano.globosOculares))
			{
				num *= 1.2f;
			}
			return num;
		}

		protected float ObtenerModDistanciaSegunEstimulante(ICalculoDeEstimuloDeParteEstimulante calculo)
		{
			return calculo.estimulanteParte switch
			{
				ParteQuePuedeEstimular.None => 1f, 
				ParteQuePuedeEstimular.noEspecificada => 0.5f, 
				ParteQuePuedeEstimular.piernas => 0.75f, 
				ParteQuePuedeEstimular.manos => 1f, 
				ParteQuePuedeEstimular.pene => 1.05f, 
				ParteQuePuedeEstimular.propSexToy => 1.055f, 
				ParteQuePuedeEstimular.torzo => 0.75f, 
				ParteQuePuedeEstimular.lengua => 1f, 
				ParteQuePuedeEstimular.boca => 1f, 
				ParteQuePuedeEstimular.ojos => 0.5f, 
				ParteQuePuedeEstimular.semen => 0.333f, 
				ParteQuePuedeEstimular.dedo => 0.75f, 
				_ => throw new ArgumentOutOfRangeException(calculo.estimulanteParte.ToString()), 
			};
		}

		public static bool TiposEstanAtados(ref EffectorsController.Tipo a, IInteractionController interactionEffectorController, out bool aCambiado, bool debugLog)
		{
			bool num = !EffectorsTipoNoEstaAtadoYPuedeUsarse(ref a, interactionEffectorController, out aCambiado);
			if (num && debugLog)
			{
				MonoBehaviour.print("-reactor de tipo " + a.ToString() + " esta atado.");
			}
			return num;
		}

		public static bool TiposEstanAtados(ref EffectorsController.Tipo a, ref EffectorsController.Tipo? b, IInteractionController interactionEffectorController, out bool aCambiado, out bool bCambiado, bool debugLog)
		{
			if (!b.HasValue)
			{
				bCambiado = false;
				return TiposEstanAtados(ref a, interactionEffectorController, out aCambiado, debugLog);
			}
			EffectorsController.Tipo tipo = b.Value;
			bool flag = !EffectorsTipoNoEstaAtadoYPuedeUsarse(ref a, interactionEffectorController, out aCambiado);
			bool flag2 = !EffectorsTipoNoEstaAtadoYPuedeUsarse(ref tipo, interactionEffectorController, out bCambiado);
			if (!flag && !flag2)
			{
				return false;
			}
			if (flag && !flag2)
			{
				if (debugLog)
				{
					MonoBehaviour.print("-reactor de tipo " + a.ToString() + " esta atado.");
				}
				a = tipo;
				b = null;
				return false;
			}
			if (!flag && flag2)
			{
				if (debugLog)
				{
					MonoBehaviour.print("-reactor de tipo " + tipo.ToString() + " esta atado.");
				}
				b = null;
				return false;
			}
			if (debugLog)
			{
				MonoBehaviour.print("-reactor de tipo " + a.ToString() + " y " + tipo.ToString() + " estan atados.");
			}
			return true;
		}

		private static bool EffectorsTipoNoEstaAtadoYPuedeUsarse(ref EffectorsController.Tipo tipo, IInteractionController interactionEffectorController, out bool cambiado)
		{
			FullBodyBipedEffector fullBodyBipedEffector = EffectorsController.ParceTipoAFullBodyBipedEffector(tipo);
			if (interactionEffectorController.PuedeTrasladarse(fullBodyBipedEffector))
			{
				cambiado = false;
				return true;
			}
			cambiado = true;
			bool cambiado2;
			switch (tipo)
			{
			case EffectorsController.Tipo.leftHand:
				tipo = EffectorsController.Tipo.leftShoulder;
				return EffectorsTipoNoEstaAtadoYPuedeUsarse(ref tipo, interactionEffectorController, out cambiado2);
			case EffectorsController.Tipo.rightHand:
				tipo = EffectorsController.Tipo.rightShoulder;
				return EffectorsTipoNoEstaAtadoYPuedeUsarse(ref tipo, interactionEffectorController, out cambiado2);
			case EffectorsController.Tipo.leftFoot:
				tipo = EffectorsController.Tipo.leftThigh;
				return EffectorsTipoNoEstaAtadoYPuedeUsarse(ref tipo, interactionEffectorController, out cambiado2);
			case EffectorsController.Tipo.rightFoot:
				tipo = EffectorsController.Tipo.rightThigh;
				return EffectorsTipoNoEstaAtadoYPuedeUsarse(ref tipo, interactionEffectorController, out cambiado2);
			default:
				return false;
			}
		}

		private static bool EffectorsTipoAAtaduraTipo(EffectorsController.Tipo tipo, out TipoDeAtaduraDePuppet r)
		{
			r = TipoDeAtaduraDePuppet.hombroL;
			switch (tipo)
			{
			case EffectorsController.Tipo.body:
				return false;
			case EffectorsController.Tipo.leftShoulder:
				r = TipoDeAtaduraDePuppet.hombroL;
				return true;
			case EffectorsController.Tipo.rightShoulder:
				r = TipoDeAtaduraDePuppet.hombroR;
				return true;
			case EffectorsController.Tipo.leftThigh:
				r = TipoDeAtaduraDePuppet.caderaL;
				return true;
			case EffectorsController.Tipo.rightThigh:
				r = TipoDeAtaduraDePuppet.caderaR;
				return true;
			case EffectorsController.Tipo.leftHand:
				r = TipoDeAtaduraDePuppet.manoL;
				return true;
			case EffectorsController.Tipo.rightHand:
				r = TipoDeAtaduraDePuppet.manoR;
				return true;
			case EffectorsController.Tipo.leftFoot:
				r = TipoDeAtaduraDePuppet.pieL;
				return true;
			case EffectorsController.Tipo.rightFoot:
				r = TipoDeAtaduraDePuppet.pieR;
				return true;
			default:
				throw new ArgumentOutOfRangeException(tipo.ToString());
			}
		}

		public static bool TiposEstanEnCoolDown(ref EffectorsController.Tipo a, ref EffectorsController.Tipo? b, CoolDownPorTipo cooldowns, bool debugLog)
		{
			if (!b.HasValue)
			{
				return TipoEstaEnCoolDown(a, cooldowns, debugLog);
			}
			EffectorsController.Tipo value = b.Value;
			bool flag = TipoEstaEnCoolDown(a, cooldowns, debugLog);
			bool flag2 = TipoEstaEnCoolDown(value, cooldowns, debugLog);
			if (!flag && !flag2)
			{
				return false;
			}
			if (flag && !flag2)
			{
				if (debugLog)
				{
					MonoBehaviour.print("-reactor de tipo " + a.ToString() + " esta cooldown.");
				}
				a = value;
				b = null;
				return false;
			}
			if (!flag && flag2)
			{
				if (debugLog)
				{
					MonoBehaviour.print("-reactor de tipo " + value.ToString() + " esta cooldown.");
				}
				b = null;
				return false;
			}
			if (debugLog)
			{
				MonoBehaviour.print("-reactor de tipo " + a.ToString() + " esta cooldown. - reactor de tipo " + value.ToString() + " esta cooldown.");
			}
			return true;
		}

		private static bool TipoEstaEnCoolDown(EffectorsController.Tipo tipo, CoolDownPorTipo cooldowns, bool debugLog)
		{
			bool num = cooldowns.IsOn(tipo);
			if (num && debugLog)
			{
				MonoBehaviour.print("-reactor de tipo " + tipo.ToString() + " esta en cooldown.");
			}
			return num;
		}

		public static bool ControlladorEstaLibre(ref EffectorsController.Tipo a, ref EffectorsController.Tipo? b, int prioridad, EffectorsController effectorsController, bool inclusive, bool debugLog)
		{
			if (!b.HasValue)
			{
				return ControlladorEstaLibre(a, prioridad, effectorsController, inclusive, debugLog);
			}
			EffectorsController.Tipo value = b.Value;
			bool flag = ControlladorEstaLibre(a, prioridad, effectorsController, inclusive, debugLog);
			bool flag2 = ControlladorEstaLibre(value, prioridad, effectorsController, inclusive, debugLog);
			if (flag && flag2)
			{
				return true;
			}
			if (flag && !flag2)
			{
				if (debugLog)
				{
					MonoBehaviour.print("-reactor de tipo " + value.ToString() + " esta Ocupado.");
				}
				b = null;
				return true;
			}
			if (!flag && flag2)
			{
				if (debugLog)
				{
					MonoBehaviour.print("-reactor de tipo " + a.ToString() + " esta Ocupado.");
				}
				a = value;
				b = null;
				return true;
			}
			if (debugLog)
			{
				MonoBehaviour.print("-reactor de tipo " + a.ToString() + " esta Ocupado. - reactor de tipo " + value.ToString() + " esta Ocupado.");
			}
			return false;
		}

		private static bool ControlladorEstaLibre(EffectorsController.Tipo tipo, int prioridad, EffectorsController effectorsController, bool inclusive, bool debugLog)
		{
			bool num = effectorsController.TipoDeOrdenEstaLibrePrioridad(tipo, prioridad, inclusive);
			if (!num && debugLog)
			{
				MonoBehaviour.print("-reactor de tipo " + tipo.ToString() + " esta ocupado.");
			}
			return num;
		}
	}
}
