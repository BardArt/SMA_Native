using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ropa.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using RootMotion.Dynamics;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandQuitarPiezaRopaCurrentClickedSend : SequencerCommand
	{
		public class DatosDeChar
		{
			public Character by;

			public EstimulosPorQuitarPrendasDeRopa registrdor;

			public OpcionesDeTHSDonaDePiezaDeRopaPuesta opcionesDePiezas;

			public OpcionesDeTHSDonaDeRopaCubreConTextoMutado opcionesDePartes;

			public ConjuntoDeRopaLoader loader;

			public IInteraccionesDeCharacter interaccionesDeCharacter;

			public RopaInteractableInteraccion interaccionR;

			public RopaInteractableInteraccion interaccionL;

			public RopaInteractableInteraccion interaccionRL;

			public ControlladorDeGuiasDeInteraccionDeRopa Guias;

			public IRopaParaAvatar RopaParaAvatar;

			public IInteractionController InteractionController;

			public GenericAgarranteObjeto agarranteManoR;

			public GenericAgarranteObjeto agarranteManoL;

			public void Load(bool isSpeaker, Sequencer Sequencer)
			{
				PuppetMaster componentEnRoot;
				if (isSpeaker)
				{
					registrdor = Sequencer.Speaker.GetComponentEnRoot<EstimulosPorQuitarPrendasDeRopa>(includeInactive: true);
					opcionesDePiezas = Sequencer.Speaker.GetComponentEnRoot<OpcionesDeTHSDonaDePiezaDeRopaPuesta>(includeInactive: true);
					opcionesDePartes = Sequencer.Speaker.GetComponentEnRoot<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>(includeInactive: true);
					loader = Sequencer.Speaker.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true);
					by = Sequencer.Listener.GetComponentEnRoot<Character>(includeInactive: true);
					interaccionesDeCharacter = Sequencer.Speaker.GetComponentEnRoot<IInteraccionesDeCharacter>();
					Guias = Sequencer.Speaker.GetComponentEnRoot<ControlladorDeGuiasDeInteraccionDeRopa>();
					RopaParaAvatar = AsyncSingleton<RopaParaAvatarUnificado>.instance;
					InteractionController = Sequencer.Speaker.GetComponentEnRoot<IInteractionController>();
					componentEnRoot = Sequencer.Speaker.GetComponentEnRoot<PuppetMaster>();
				}
				else
				{
					registrdor = Sequencer.Listener.GetComponentEnRoot<EstimulosPorQuitarPrendasDeRopa>(includeInactive: true);
					opcionesDePiezas = Sequencer.Listener.GetComponentEnRoot<OpcionesDeTHSDonaDePiezaDeRopaPuesta>(includeInactive: true);
					opcionesDePartes = Sequencer.Listener.GetComponentEnRoot<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>(includeInactive: true);
					loader = Sequencer.Listener.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true);
					by = Sequencer.Speaker.GetComponentEnRoot<Character>(includeInactive: true);
					interaccionesDeCharacter = Sequencer.Listener.GetComponentEnRoot<IInteraccionesDeCharacter>();
					Guias = Sequencer.Listener.GetComponentEnRoot<ControlladorDeGuiasDeInteraccionDeRopa>();
					RopaParaAvatar = AsyncSingleton<RopaParaAvatarUnificado>.instance;
					InteractionController = Sequencer.Listener.GetComponentEnRoot<IInteractionController>();
					componentEnRoot = Sequencer.Listener.GetComponentEnRoot<PuppetMaster>();
				}
				Interaccion interaccion = null;
				Interaccion interaccion2 = null;
				Interaccion interaccion3 = null;
				interaccionesDeCharacter?.TryObtenerSiEsValida(InteraccionSegundariaName.InteractuarRopaDerecha.GetInteractionID(), out interaccion);
				interaccionesDeCharacter?.TryObtenerSiEsValida(InteraccionSegundariaName.InteractuarRopaIzquierda.GetInteractionID(), out interaccion2);
				interaccionesDeCharacter?.TryObtenerSiEsValida(InteraccionSegundariaName.InteractuarRopaDerechaIzquierda.GetInteractionID(), out interaccion3);
				interaccionR = interaccion?.GetComponent<RopaInteractableInteraccion>();
				interaccionL = interaccion2?.GetComponent<RopaInteractableInteraccion>();
				interaccionRL = interaccion3?.GetComponent<RopaInteractableInteraccion>();
				agarranteManoR = componentEnRoot?.GetMuscle(HumanBodyBones.RightHand)?.rigidbody.GetComponentInChildren<GenericAgarranteObjeto>();
				agarranteManoL = componentEnRoot?.GetMuscle(HumanBodyBones.LeftHand)?.rigidbody.GetComponentInChildren<GenericAgarranteObjeto>();
				if (interaccionR == null)
				{
					throw new ArgumentNullException("interaccionR", "interaccionR null reference.");
				}
				if (interaccionL == null)
				{
					throw new ArgumentNullException("interaccionL", "interaccionL null reference.");
				}
				if (interaccionRL == null)
				{
					throw new ArgumentNullException("interaccionRL", "interaccionRL null reference.");
				}
				if (agarranteManoR == null)
				{
					throw new ArgumentNullException("agarranteManoR", "agarranteManoR null reference.");
				}
				if (agarranteManoL == null)
				{
					throw new ArgumentNullException("agarranteManoL", "agarranteManoL null reference.");
				}
			}

			public bool EsValidoParaPiezas(bool isSpeaker, Sequencer Sequencer)
			{
				if (registrdor == null)
				{
					Debug.LogError("EstimulosPorQuitarPrendasDeRopa no existe en objeto.", isSpeaker ? Sequencer.Speaker : Sequencer.Listener);
					return false;
				}
				if (opcionesDePiezas == null)
				{
					Debug.LogError("OpcionesDeTHSDonaDePiezaDeRopaPuesta no existe en objeto.", isSpeaker ? Sequencer.Speaker : Sequencer.Listener);
					return false;
				}
				if (opcionesDePiezas.selected.Count == 0)
				{
					Debug.LogError("OpcionesDeTHSDonaDePiezaDeRopaPuesta no existe current clicked. ", isSpeaker ? Sequencer.Speaker : Sequencer.Listener);
					return false;
				}
				return true;
			}

			public bool EsValidoParaPartes(bool isSpeaker, Sequencer Sequencer)
			{
				if (loader == null)
				{
					Debug.LogError("ConjuntoDeRopaLoader no existe en objeto.", isSpeaker ? Sequencer.Speaker : Sequencer.Listener);
					return false;
				}
				if (registrdor == null)
				{
					Debug.LogError("EstimulosPorQuitarPrendasDeRopa no existe en objeto.", isSpeaker ? Sequencer.Speaker : Sequencer.Listener);
					return false;
				}
				if (opcionesDePartes == null)
				{
					Debug.LogError("OpcionesDeTHSDonaDeRopaCubreConTextoMutado no existe en objeto.", isSpeaker ? Sequencer.Speaker : Sequencer.Listener);
					return false;
				}
				if (opcionesDePartes.selected.Count == 0)
				{
					Debug.LogError("OpcionesDeTHSDonaDeRopaCubreConTextoMutado no existe current clicked. ", isSpeaker ? Sequencer.Speaker : Sequencer.Listener);
					return false;
				}
				return true;
			}

			public void Clear()
			{
				by = null;
				registrdor = null;
				opcionesDePiezas = null;
				opcionesDePartes = null;
				loader = null;
				interaccionesDeCharacter = null;
				interaccionR = null;
				interaccionL = null;
				interaccionRL = null;
				Guias = null;
				RopaParaAvatar = null;
				InteractionController = null;
			}
		}

		private DatosDeChar datos;

		private CoroutineCapsuleMonoGeneric m_CoroutineV2;

		private BaseCoroutineCapsule<MonoBehaviour>.Contexto m_contexto;

		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(0, defaultValue: true);
				datos = new DatosDeChar();
				datos.Load(parameterAsBool, base.Sequencer);
				if (datos.EsValidoParaPiezas(parameterAsBool, base.Sequencer))
				{
					string text = datos.opcionesDePiezas.selectedKeys.Last();
					if (!GetParameterAsBool(1, defaultValue: true))
					{
						throw new NotImplementedException();
					}
					bool parameterAsBool2 = GetParameterAsBool(2);
					if (!datos.opcionesDePiezas.puedeDesvestirse && !parameterAsBool2)
					{
						datos.registrdor.TryRegistrarPedido(text, datos.opcionesDePiezas.puedeDesvestirse, parameterAsBool2, datos.by);
						return;
					}
					m_CoroutineV2 = new CoroutineCapsuleMonoGeneric(this);
					m_contexto = m_CoroutineV2.Start(RemoverPiezaConAnimacionRutina(this, datos, text, datos.registrdor, datos.opcionesDePiezas.puedeDesvestirse, parameterAsBool2, datos.by), 15f);
				}
			}
			finally
			{
				if (m_CoroutineV2 == null || !m_CoroutineV2.ejecutandose)
				{
					Stop();
				}
			}
		}

		public void Update()
		{
			bool valueOrDefault = m_contexto?.IsTimeOver() == true;
			if (m_CoroutineV2 == null || !m_CoroutineV2.ejecutandose || valueOrDefault)
			{
				Stop();
			}
		}

		public void OnDestroy()
		{
			datos?.Clear();
			m_CoroutineV2?.Destroy();
			datos = null;
			m_CoroutineV2 = null;
			m_contexto = null;
		}

		public static IEnumerator RemoverPiezaConAnimacionRutina(MonoBehaviour mono, DatosDeChar datos, string piezaId, EstimulosPorQuitarPrendasDeRopa registrdor, bool puedeDesvestirse, bool forzar, UnityEngine.Object by)
		{
			if (!puedeDesvestirse && !forzar)
			{
				registrdor.TryRegistrarPedido(piezaId, puedeDesvestirse, forzar, by);
				yield break;
			}
			List<(GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable)> interactablesRLB = new List<(GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable)>();
			GetInteractable(datos.Guias, datos.RopaParaAvatar, piezaId, interactablesRLB);
			bool puedeUsarLMano = datos.InteractionController.IsLHandsFree();
			bool puedeUsarRMano = datos.InteractionController.IsRHandsFree();
			List<RopaInteractableInteraccion> ejecutadas = new List<RopaInteractableInteraccion>();
			for (int i = 0; i < interactablesRLB.Count; i++)
			{
				(GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable) interactablesRLB2 = interactablesRLB[i];
				yield return InteractuarConInteractable2(mono, interactablesRLB2, i == 0, datos.interaccionR, datos.interaccionL, datos.interaccionRL, puedeUsarLMano, puedeUsarRMano, ejecutadas);
			}
			yield return new WaitForSeconds(0.333f);
			registrdor.TryRegistrarPedido(piezaId, puedeDesvestirse, forzar, by);
			yield return new WaitForSeconds(0.1f);
			for (int j = 0; j < ejecutadas.Count; j++)
			{
				ejecutadas[j].interaccion.Detener();
			}
		}

		public static IEnumerator InteractuarConInteractable2(MonoBehaviour mono, (GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable) interactablesRLB, bool isFirst, RopaInteractableInteraccion r, RopaInteractableInteraccion l, RopaInteractableInteraccion rl, bool puedeUsarLMano, bool puedeUsarRMano, List<RopaInteractableInteraccion> ejecutadas)
		{
			var (guiaDeRopaInteractable, guiaDeRopaInteractable2, guiaDeRopaInteractable3) = interactablesRLB;
			if (puedeUsarLMano && puedeUsarRMano && guiaDeRopaInteractable3 != null)
			{
				bool finiched = false;
				mono.StartCoroutine(InteractuarConInteractable(guiaDeRopaInteractable3, rl, isFirst, ejecutadas, delegate
				{
					finiched = true;
				}));
				while (!finiched)
				{
					yield return null;
				}
				yield break;
			}
			bool num = puedeUsarLMano && guiaDeRopaInteractable2 != null;
			bool flag = puedeUsarRMano && guiaDeRopaInteractable != null;
			bool finichedL = false;
			bool finichedR = false;
			if (num)
			{
				mono.StartCoroutine(InteractuarConInteractable(guiaDeRopaInteractable2, l, isFirst, ejecutadas, delegate
				{
					finichedL = true;
				}));
			}
			else
			{
				finichedL = true;
			}
			if (flag)
			{
				mono.StartCoroutine(InteractuarConInteractable(guiaDeRopaInteractable, r, isFirst, ejecutadas, delegate
				{
					finichedR = true;
				}));
			}
			else
			{
				finichedR = true;
			}
			while (!finichedL || !finichedR)
			{
				yield return null;
			}
		}

		public static IEnumerator InteractuarConInteractable(GuiaDeRopaInteractable interactable, RopaInteractableInteraccion interaccion, bool isFirst, List<RopaInteractableInteraccion> ejecutadas, Action OnFinish)
		{
			interaccion.interaccion.FolloweOwnerCharacterPose(followScale: true);
			interaccion.FollowStartPose(interactable);
			yield return null;
			if (!interaccion.interaccion.Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				OnFinish?.Invoke();
				yield break;
			}
			ejecutadas?.Add(interaccion);
			if (isFirst)
			{
				yield return new WaitForSeconds(interaccion.interaccion.ObtenerDuracionPorDefecto() / 2f);
			}
			interaccion.StartFollowing(interactable);
			while (interaccion.w < 1f)
			{
				yield return null;
			}
			interaccion.StopFollowing();
			OnFinish?.Invoke();
		}

		public static void GetInteractable(ControlladorDeGuiasDeInteraccionDeRopa Guias, IRopaParaAvatar iRopaParaAvatar, string piezaId, IList<(GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable)> result)
		{
			if (Guias == null)
			{
				return;
			}
			MapaDeRopa.RopaData ropaData = iRopaParaAvatar?.ObtenerData(piezaId);
			if (ropaData == null)
			{
				return;
			}
			switch (ropaData.posicion)
			{
			case RopaPosicion.torzo:
				switch (ropaData.layer)
				{
				case RopaLayer.debajoDeRopaInterior:
				case RopaLayer.ropaInterior:
					result.Add((Guias.ExposeNipples_R, Guias.ExposeNipples_L, null));
					break;
				case RopaLayer.debajoDeRopa:
				case RopaLayer.ropa:
				case RopaLayer.debajoDeAbrigo:
				case RopaLayer.abrigo:
					result.Add((Guias.ExposeTorzoHalf1F, Guias.ExposeTorzoHalf1F, Guias.ExposeTorzoHalf1F));
					result.Add((Guias.ExposeTorzoHalf2F, Guias.ExposeTorzoHalf2F, Guias.ExposeTorzoHalf2F));
					break;
				case RopaLayer.debajoDeAccesorios:
				case RopaLayer.accesorios:
					Debug.Log("TODO: aun no se a desarrollado animacion para este layer de ropa");
					break;
				default:
					throw new ArgumentOutOfRangeException(ropaData.layer.ToString());
				}
				break;
			case RopaPosicion.caderas:
				switch (ropaData.layer)
				{
				case RopaLayer.debajoDeRopaInterior:
				case RopaLayer.ropaInterior:
				case RopaLayer.debajoDeRopa:
				case RopaLayer.ropa:
				case RopaLayer.debajoDeAbrigo:
				case RopaLayer.abrigo:
					result.Add((Guias.ExposeHipsHalf1R, Guias.ExposeHipsHalf1L, null));
					result.Add((Guias.ExposeHipsHalf2R, Guias.ExposeHipsHalf2L, null));
					break;
				case RopaLayer.debajoDeAccesorios:
				case RopaLayer.accesorios:
					Debug.Log("TODO: aun no se a desarrollado animacion para este layer de ropa");
					break;
				default:
					throw new ArgumentOutOfRangeException(ropaData.layer.ToString());
				}
				break;
			case RopaPosicion.None:
			case RopaPosicion.cueroCabelludo:
			case RopaPosicion.ojos:
			case RopaPosicion.boca:
			case RopaPosicion.pies:
			case RopaPosicion.manos:
				Debug.Log("TODO: aun no se a desarrollado animacion para esta posicion de ropa");
				break;
			default:
				throw new ArgumentOutOfRangeException(ropaData.posicion.ToString());
			}
		}
	}
}
