using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ropa.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using RootMotion.Dynamics;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ropa
{
	public class DesvestirseInteractuandoConRopa
	{
		public class DatosDeChar
		{
			public Character self;

			public Character by;

			public EstimulosPorQuitarPrendasDeRopa registrdor;

			public List<string> piezasAQuitar;

			public List<RopaCubre> cubriendoAMover;

			public bool puedeDesvestirse;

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

			public void Load(Character self, Character by)
			{
				this.self = self;
				this.by = by;
				registrdor = self.GetComponentEnRoot<EstimulosPorQuitarPrendasDeRopa>(includeInactive: true);
				loader = self.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true);
				interaccionesDeCharacter = self.GetComponentEnRoot<IInteraccionesDeCharacter>();
				Guias = self.GetComponentEnRoot<ControlladorDeGuiasDeInteraccionDeRopa>();
				RopaParaAvatar = AsyncSingleton<RopaParaAvatarUnificado>.instance;
				InteractionController = self.GetComponentEnRoot<IInteractionController>();
				PuppetMaster componentEnRoot = self.GetComponentEnRoot<PuppetMaster>();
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

			public bool EsValidoParaPiezas()
			{
				if (registrdor == null)
				{
					Debug.LogError("EstimulosPorQuitarPrendasDeRopa no existe en objeto.");
					return false;
				}
				if (piezasAQuitar == null || piezasAQuitar.Count == 0)
				{
					Debug.LogError("no hay piezas para quitar");
					return false;
				}
				return true;
			}

			public bool EsValidoParaPartes()
			{
				if (loader == null)
				{
					Debug.LogError("ConjuntoDeRopaLoader no existe en objeto.");
					return false;
				}
				if (registrdor == null)
				{
					Debug.LogError("EstimulosPorQuitarPrendasDeRopa no existe en objeto.");
					return false;
				}
				if (cubriendoAMover == null || cubriendoAMover.Count == 0)
				{
					Debug.LogError("no hay cubriendo para mover");
					return false;
				}
				return true;
			}

			public void Clear()
			{
				self = null;
				by = null;
				registrdor = null;
				piezasAQuitar = null;
				registrdor = null;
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

		public bool ejecutandose
		{
			get
			{
				if (m_CoroutineV2 != null)
				{
					return m_CoroutineV2.ejecutandose;
				}
				return false;
			}
		}

		public void Init(Character self, Character by)
		{
			datos = new DatosDeChar();
			datos.Load(self, by);
		}

		public void Quitar(MonoBehaviour mono, List<string> piezasAQuitar, bool puedeDesvestirse, bool forzar)
		{
			try
			{
				datos.piezasAQuitar = piezasAQuitar;
				datos.puedeDesvestirse = puedeDesvestirse;
				if (!datos.EsValidoParaPiezas())
				{
					return;
				}
				if (!puedeDesvestirse && !forzar)
				{
					foreach (string item in piezasAQuitar)
					{
						datos.registrdor.TryRegistrarPedido(item, puedeDesvestirse, forzar, datos.by);
					}
					return;
				}
				List<MapaDeRopa.RopaData> list = (from id in piezasAQuitar
					select datos.RopaParaAvatar.ObtenerData(id) into d
					where d != null
					orderby (int)d.layer descending
					select d).ToList();
				m_CoroutineV2 = new CoroutineCapsuleMonoGeneric(mono);
				m_contexto = m_CoroutineV2.Start(RemoverPiezasConAnimacionRutina(mono, datos, list, datos.registrdor, puedeDesvestirse, forzar, datos.by), 15 * list.Count);
				m_contexto.onDone += M_contexto_onDone;
			}
			finally
			{
				if (!ejecutandose)
				{
					Destroy();
				}
			}
		}

		public void Quitar(MonoBehaviour mono, List<RopaCubre> aQuitar, bool puedeDesvestirse, bool forzar)
		{
			List<string> list = new List<string>();
			foreach (RopaCubre item in aQuitar)
			{
				datos.loader.CantidadPiezasCubriendo(item, ignorarOcultas: true, list);
			}
			list = list.Distinct().ToList();
			if (list.Count != 0)
			{
				Quitar(mono, list, puedeDesvestirse, forzar);
			}
		}

		public void Quitar(MonoBehaviour mono, List<ParteDelCuerpoHumano> cubriendoAQuitar, bool puedeDesvestirse, bool forzar)
		{
			List<RopaCubre> aQuitar = cubriendoAQuitar.Select((ParteDelCuerpoHumano p) => p.Parce()).Distinct().ToList();
			Quitar(mono, aQuitar, puedeDesvestirse, forzar);
		}

		public void Quitar(MonoBehaviour mono, List<RopaLayer> aQuitar, bool puedeDesvestirse, bool forzar)
		{
			List<string> list = new List<string>();
			foreach (RopaLayer item in aQuitar)
			{
				datos.loader.CantidadPiezas(item, ignorarOcultas: true, list);
			}
			list = list.Distinct().ToList();
			if (list.Count != 0)
			{
				Quitar(mono, list, puedeDesvestirse, forzar);
			}
		}

		public void Quitar(MonoBehaviour mono, List<RopaPosicion> aQuitar, bool puedeDesvestirse, bool forzar)
		{
			List<string> list = new List<string>();
			foreach (RopaPosicion item in aQuitar)
			{
				datos.loader.CantidadPiezas(item, ignorarOcultas: true, list);
			}
			list = list.Distinct().ToList();
			if (list.Count != 0)
			{
				Quitar(mono, list, puedeDesvestirse, forzar);
			}
		}

		public void Mover(MonoBehaviour mono, List<RopaCubre> cubriendoAMover, bool puedeDesvestirse, bool forzar)
		{
			try
			{
				datos.cubriendoAMover = cubriendoAMover;
				datos.puedeDesvestirse = puedeDesvestirse;
				if (!datos.EsValidoParaPartes())
				{
					return;
				}
				List<string> list = new List<string>();
				foreach (RopaCubre item in cubriendoAMover)
				{
					datos.loader.CantidadPiezasCubriendo(item, ignorarOcultas: true, list);
				}
				list = list.Distinct().ToList();
				if (!puedeDesvestirse && !forzar)
				{
					foreach (string item2 in list)
					{
						datos.registrdor.TryRegistrarPedido(item2, puedeDesvestirse, forzar, datos.by);
					}
					return;
				}
				(from id in list
					select datos.RopaParaAvatar.ObtenerData(id) into d
					where d != null
					orderby (int)d.layer descending
					select d).ToList();
				m_CoroutineV2 = new CoroutineCapsuleMonoGeneric(mono);
				m_contexto = m_CoroutineV2.Start(InteractualConCubirendoConAnimacionRutina(mono, datos, cubriendoAMover, puedeDesvestirse, forzar, datos.by), 15 * list.Count);
				m_contexto.onDone += M_contexto_onDone;
			}
			finally
			{
				if (!ejecutandose)
				{
					Destroy();
				}
			}
		}

		public void Mover(MonoBehaviour mono, List<ParteDelCuerpoHumano> cubriendoAMover, bool puedeDesvestirse, bool forzar)
		{
			List<RopaCubre> list = cubriendoAMover.Select((ParteDelCuerpoHumano p) => p.Parce()).Distinct().ToList();
			if (list.Count != 0)
			{
				Mover(mono, list, puedeDesvestirse, forzar);
			}
		}

		public void Update()
		{
			bool valueOrDefault = m_contexto?.IsTimeOver() == true;
			if (!ejecutandose || valueOrDefault)
			{
				Destroy();
			}
		}

		private void Destroy()
		{
			datos?.Clear();
			m_CoroutineV2?.Destroy();
			datos = null;
			m_CoroutineV2 = null;
			m_contexto = null;
		}

		private void M_contexto_onDone()
		{
			ForzeRemovePiezas();
			ForzeMoverPiezas();
		}

		private void ForzeRemovePiezas()
		{
			if (datos.piezasAQuitar == null)
			{
				return;
			}
			for (int i = 0; i < datos.piezasAQuitar.Count; i++)
			{
				if (datos.loader.manager.piezasPuestasPorId.ContainsKey(datos.piezasAQuitar[i]))
				{
					datos.loader.RemovePieza(datos.piezasAQuitar[i], destroy: true, datos.by);
				}
			}
		}

		private void ForzeMoverPiezas()
		{
			if (datos.cubriendoAMover == null)
			{
				return;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < datos.cubriendoAMover.Count; i++)
			{
				try
				{
					if (datos.loader.CantidadPiezasCubriendo(datos.cubriendoAMover[i], ignorarOcultas: true, list) <= 0)
					{
						continue;
					}
					foreach (string item in list)
					{
						datos.loader.RemovePieza(item, destroy: true, datos.by);
					}
				}
				finally
				{
					list.Clear();
				}
			}
		}

		public static IEnumerator InteractualConCubirendoConAnimacionRutina(MonoBehaviour mono, DatosDeChar datos, List<RopaCubre> cubriendoAMover, bool puedeDesvestirse, bool forzar, UnityEngine.Object by)
		{
			yield return null;
			List<string> m_idsEnropaCubre = new List<string>();
			List<MapaDeRopa.RopaData> tempDeJerarquiaPadres = new List<MapaDeRopa.RopaData>();
			List<(MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable)> piezasInteractableRLPar = new List<(MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable)>();
			foreach (RopaCubre currentPiezaCubre in cubriendoAMover)
			{
				try
				{
					datos.loader.CantidadPiezasCubriendo(currentPiezaCubre, ignorarOcultas: true, m_idsEnropaCubre);
					Predicate<MapaDeRopa.RopaData> selector = (MapaDeRopa.RopaData d) => !((int)d.cubreFlag).HasFlag((int)currentPiezaCubre);
					for (int num = 0; num < m_idsEnropaCubre.Count; num++)
					{
						string text = m_idsEnropaCubre[num];
						MapaDeRopa.RopaData ropaData = datos.RopaParaAvatar.SeleccionarBestSubPrenda(text, selector);
						if (ropaData == null)
						{
							piezasInteractableRLPar.Add((datos.RopaParaAvatar.ObtenerData(text), null, null));
							continue;
						}
						try
						{
							datos.RopaParaAvatar.SeleccionarJerarquiaPadres(text, ropaData.stringId, tempDeJerarquiaPadres);
							if (tempDeJerarquiaPadres.Count == 0)
							{
								piezasInteractableRLPar.Add((datos.RopaParaAvatar.ObtenerData(text), null, null));
								continue;
							}
							tempDeJerarquiaPadres.Add(ropaData);
							for (int num2 = 0; num2 < tempDeJerarquiaPadres.Count - 1; num2++)
							{
								MapaDeRopa.RopaData ropaData2 = tempDeJerarquiaPadres[num2];
								MapaDeRopa.RopaData ropaData3 = tempDeJerarquiaPadres[num2 + 1];
								MapaDeRopa.RopaData.Interacciones interacciones = null;
								MapaDeRopa.RopaData.Interacciones interacciones2 = null;
								for (int num3 = 0; num3 < ropaData2.interacciones.Count; num3++)
								{
									MapaDeRopa.RopaData.Interacciones interacciones3 = ropaData2.interacciones[num3];
									if (interacciones3.subPrendaIDString == ropaData3.stringId)
									{
										string text2 = interacciones3.id.ToString();
										if (text2.EndsWith('L') || text2.EndsWith('l') || text2.EndsWith('F') || text2.EndsWith('f'))
										{
											interacciones2 = interacciones3;
										}
										else
										{
											interacciones = interacciones3;
										}
									}
								}
								if (interacciones == null && interacciones2 == null)
								{
									piezasInteractableRLPar.Add((datos.RopaParaAvatar.ObtenerData(text), null, null));
									break;
								}
								piezasInteractableRLPar.Add((ropaData2, (interacciones != null) ? datos.Guias.ObtenerGuia(interacciones.id) : null, (interacciones2 != null) ? datos.Guias.ObtenerGuia(interacciones2.id) : null));
							}
						}
						finally
						{
							tempDeJerarquiaPadres.Clear();
						}
					}
					yield return InteractualConPiezasConAnimacionRutina(mono, datos, piezasInteractableRLPar, puedeDesvestirse, forzar, datos.by);
				}
				finally
				{
					piezasInteractableRLPar.Clear();
					m_idsEnropaCubre.Clear();
				}
			}
		}

		public static IEnumerator InteractualConPiezasConAnimacionRutina(MonoBehaviour mono, DatosDeChar datos, List<(MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable)> piezasInteractableRLPar, bool puedeDesvestirse, bool forzar, UnityEngine.Object by)
		{
			if (!puedeDesvestirse && !forzar)
			{
				for (int i = 0; i < piezasInteractableRLPar.Count; i++)
				{
					(MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable) tuple = piezasInteractableRLPar[i];
					datos.registrdor.TryRegistrarPedido(tuple.Item1.stringId, puedeDesvestirse, forzar, by);
				}
				yield break;
			}
			bool puedeUsarLMano = datos.InteractionController.IsLHandsFree();
			bool puedeUsarRMano = datos.InteractionController.IsRHandsFree();
			Side side = Side.L;
			Action sideChanger = delegate
			{
				if (side == Side.L)
				{
					side = Side.R;
				}
				else
				{
					side = Side.L;
				}
			};
			for (int i2 = 0; i2 < piezasInteractableRLPar.Count; i2++)
			{
				(MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable) par = piezasInteractableRLPar[i2];
				if (par.Item2 == null && par.Item3 == null)
				{
					yield return InteractualConPiezaConAnimacionRutinaGenerico(mono, datos, par.Item1.stringId, side, forzar, by, puedeUsarLMano, puedeUsarRMano, sideChanger, null);
				}
				else
				{
					yield return InteractualConPiezaConAnimacionRutina(mono, datos, par, side, forzar, by, puedeUsarLMano, puedeUsarRMano, sideChanger, null);
				}
			}
		}

		public static IEnumerator InteractualConPiezaConAnimacionRutinaGenerico(MonoBehaviour mono, DatosDeChar datos, string piezaId, Side side, bool forzar, UnityEngine.Object by, bool puedeUsarLMano, bool puedeUsarRMano, Action changeSide, Action OnFinish)
		{
			List<(GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable)> list = new List<(GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable)>();
			GetInteractable(datos.Guias, datos.RopaParaAvatar, piezaId, list);
			List<(GuiaDeRopaInteractable, RopaInteractableInteraccion)> interactables = new List<(GuiaDeRopaInteractable, RopaInteractableInteraccion)>();
			if (puedeUsarLMano || puedeUsarRMano)
			{
				for (int i = 0; i < list.Count; i++)
				{
					(GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable) tuple = list[i];
					switch (side)
					{
					case Side.L:
						if (puedeUsarLMano)
						{
							changeSide();
							interactables.Add((tuple.Item2, datos.interaccionL));
						}
						else
						{
							interactables.Add((tuple.Item1, datos.interaccionR));
						}
						break;
					case Side.R:
						if (puedeUsarRMano)
						{
							changeSide();
							interactables.Add((tuple.Item1, datos.interaccionR));
						}
						else
						{
							interactables.Add((tuple.Item2, datos.interaccionL));
						}
						break;
					default:
						throw new ArgumentOutOfRangeException(side.ToString());
					}
				}
			}
			List<RopaInteractableInteraccion> ejecutadas = new List<RopaInteractableInteraccion>();
			for (int j = 0; j < interactables.Count; j++)
			{
				(GuiaDeRopaInteractable, RopaInteractableInteraccion) tuple2 = interactables[j];
				yield return InteractuarConInteractable(tuple2.Item1, tuple2.Item2, j == 0, ejecutadas, null);
			}
			yield return new WaitForSeconds(0.333f);
			datos.registrdor.TryRegistrarPedido(piezaId, puedeDesvestir: true, forzar, by);
			yield return new WaitForSeconds(0.1f);
			for (int k = 0; k < ejecutadas.Count; k++)
			{
				ejecutadas[k].interaccion.Detener();
			}
			OnFinish?.Invoke();
		}

		public static IEnumerator InteractualConPiezaConAnimacionRutina(MonoBehaviour mono, DatosDeChar datos, (MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable) par, Side side, bool forzar, UnityEngine.Object by, bool puedeUsarLMano, bool puedeUsarRMano, Action changeSide, Action OnFinish)
		{
			if (!puedeUsarLMano && !puedeUsarRMano)
			{
				yield return InteractualConPiezaConAnimacionRutinaGenerico(mono, datos, par.Item1.stringId, side, forzar, by, puedeUsarLMano, puedeUsarRMano, changeSide, null);
				OnFinish?.Invoke();
				yield break;
			}
			_ = par;
			GuiaDeRopaInteractable item = par.Item2;
			GuiaDeRopaInteractable item2 = par.Item3;
			GuiaDeRopaInteractable interactable;
			RopaInteractableInteraccion inter;
			GenericAgarranteObjeto agarrante;
			if (puedeUsarLMano && puedeUsarRMano)
			{
				switch (side)
				{
				case Side.L:
					if (item2 != null)
					{
						changeSide();
						interactable = item2;
						inter = datos.interaccionL;
						agarrante = datos.agarranteManoL;
					}
					else
					{
						interactable = item;
						inter = datos.interaccionR;
						agarrante = datos.agarranteManoR;
					}
					break;
				case Side.R:
					if (item != null)
					{
						changeSide();
						interactable = item;
						inter = datos.interaccionR;
						agarrante = datos.agarranteManoR;
					}
					else
					{
						interactable = item2;
						inter = datos.interaccionL;
						agarrante = datos.agarranteManoL;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(side.ToString());
				}
			}
			else if (puedeUsarLMano)
			{
				interactable = ((!(item2 != null)) ? item : item2);
				inter = datos.interaccionL;
				agarrante = datos.agarranteManoL;
			}
			else
			{
				interactable = ((!(item != null)) ? item2 : item);
				inter = datos.interaccionR;
				agarrante = datos.agarranteManoR;
			}
			if (interactable == null || interactable.interactableCon == null)
			{
				yield return InteractualConPiezaConAnimacionRutinaGenerico(mono, datos, par.Item1.stringId, side, forzar, by, puedeUsarLMano, puedeUsarRMano, changeSide, null);
				OnFinish?.Invoke();
				yield break;
			}
			inter.interaccion.FolloweOwnerCharacterPose(followScale: true);
			inter.FollowStartPose(interactable);
			yield return null;
			if (!inter.interaccion.Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false))
			{
				yield return InteractualConPiezaConAnimacionRutinaGenerico(mono, datos, par.Item1.stringId, side, forzar, by, puedeUsarLMano, puedeUsarRMano, changeSide, null);
				OnFinish?.Invoke();
				yield break;
			}
			while (inter.interaccion.currentEstado.EstadosTimerWeigthPromedio() < 1f)
			{
				yield return null;
			}
			agarrante.ComenzarAgarrar(interactable.start.position);
			interactable.ForzarAgarrante(agarrante);
			inter.StartFollowing(interactable);
			while (inter.w < 1f)
			{
				yield return null;
				agarrante.ActualizarAgarrarPosition(inter.worldPosition);
			}
			if (interactable.currentAgarradoPor == agarrante)
			{
				yield return interactable.EfectuarInteraccion();
			}
			yield return new WaitForSeconds(0.2f);
			agarrante.FinalizarAgarrado();
			inter.StopFollowing();
			yield return new WaitForSeconds(0.333f);
			inter.interaccion.Detener();
		}

		public static IEnumerator RemoverPiezasConAnimacionRutina(MonoBehaviour mono, DatosDeChar datos, List<MapaDeRopa.RopaData> piezas, EstimulosPorQuitarPrendasDeRopa registrdor, bool puedeDesvestirse, bool forzar, UnityEngine.Object by)
		{
			yield return null;
			for (int i = 0; i < piezas.Count; i++)
			{
				yield return RemoverPiezaConAnimacionRutina(mono, datos, piezas[i].stringId, registrdor, puedeDesvestirse, forzar, by);
			}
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
