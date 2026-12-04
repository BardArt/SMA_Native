using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Ropa.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandMostrarParteCurrentClickedSend : SequencerCommand
	{
		private SequencerCommandQuitarPiezaRopaCurrentClickedSend.DatosDeChar datos;

		private CoroutineCapsuleMonoGeneric m_CoroutineV2;

		private BaseCoroutineCapsule<MonoBehaviour>.Contexto m_contexto;

		private List<string> m_idsEnropaCubre = new List<string>();

		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(0, defaultValue: true);
				datos = new SequencerCommandQuitarPiezaRopaCurrentClickedSend.DatosDeChar();
				datos.Load(parameterAsBool, base.Sequencer);
				if (!datos.EsValidoParaPartes(parameterAsBool, base.Sequencer))
				{
					return;
				}
				RopaCubre currentClickedEnum = datos.opcionesDePartes.selectedEnums.Last();
				datos.loader.CantidadPiezasCubriendo(currentClickedEnum, ignorarOcultas: true, m_idsEnropaCubre);
				if (!GetParameterAsBool(1, defaultValue: true))
				{
					throw new NotImplementedException();
				}
				bool parameterAsBool2 = GetParameterAsBool(2);
				if (!datos.opcionesDePartes.puedeDesvestir && !parameterAsBool2)
				{
					foreach (string item in m_idsEnropaCubre)
					{
						datos.registrdor.TryRegistrarPedido(item, datos.opcionesDePartes.puedeDesvestir, parameterAsBool2, datos.by);
					}
					return;
				}
				List<(MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable)> list = new List<(MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable)>();
				Predicate<MapaDeRopa.RopaData> selector = (MapaDeRopa.RopaData d) => !((int)d.cubreFlag).HasFlag((int)currentClickedEnum);
				List<MapaDeRopa.RopaData> list2 = new List<MapaDeRopa.RopaData>();
				for (int num = 0; num < m_idsEnropaCubre.Count; num++)
				{
					string text = m_idsEnropaCubre[num];
					MapaDeRopa.RopaData ropaData = datos.RopaParaAvatar.SeleccionarBestSubPrenda(text, selector);
					if (ropaData == null)
					{
						list.Add((datos.RopaParaAvatar.ObtenerData(text), null, null));
						continue;
					}
					try
					{
						datos.RopaParaAvatar.SeleccionarJerarquiaPadres(text, ropaData.stringId, list2);
						if (list2.Count == 0)
						{
							list.Add((datos.RopaParaAvatar.ObtenerData(text), null, null));
							continue;
						}
						list2.Add(ropaData);
						for (int num2 = 0; num2 < list2.Count - 1; num2++)
						{
							MapaDeRopa.RopaData ropaData2 = list2[num2];
							MapaDeRopa.RopaData ropaData3 = list2[num2 + 1];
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
								list.Add((datos.RopaParaAvatar.ObtenerData(text), null, null));
								break;
							}
							list.Add((ropaData2, (interacciones != null) ? datos.Guias.ObtenerGuia(interacciones.id) : null, (interacciones2 != null) ? datos.Guias.ObtenerGuia(interacciones2.id) : null));
						}
					}
					finally
					{
						list2.Clear();
					}
				}
				m_CoroutineV2 = new CoroutineCapsuleMonoGeneric(this);
				m_contexto = m_CoroutineV2.Start(InteractualConPiezasConAnimacionRutina(this, datos, list, datos.opcionesDePartes.puedeDesvestir, parameterAsBool2, datos.by), list.Count * 10);
			}
			finally
			{
				if (m_CoroutineV2 == null || !m_CoroutineV2.ejecutandose)
				{
					Stop();
				}
				m_idsEnropaCubre.Clear();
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

		public static IEnumerator InteractualConPiezasConAnimacionRutina(MonoBehaviour mono, SequencerCommandQuitarPiezaRopaCurrentClickedSend.DatosDeChar datos, List<(MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable)> piezasInteractableRLPar, bool puedeDesvestirse, bool forzar, UnityEngine.Object by)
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

		public static IEnumerator InteractualConPiezaConAnimacionRutinaGenerico(MonoBehaviour mono, SequencerCommandQuitarPiezaRopaCurrentClickedSend.DatosDeChar datos, string piezaId, Side side, bool forzar, UnityEngine.Object by, bool puedeUsarLMano, bool puedeUsarRMano, Action changeSide, Action OnFinish)
		{
			List<(GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable)> list = new List<(GuiaDeRopaInteractable, GuiaDeRopaInteractable, GuiaDeRopaInteractable)>();
			SequencerCommandQuitarPiezaRopaCurrentClickedSend.GetInteractable(datos.Guias, datos.RopaParaAvatar, piezaId, list);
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
				yield return SequencerCommandQuitarPiezaRopaCurrentClickedSend.InteractuarConInteractable(tuple2.Item1, tuple2.Item2, j == 0, ejecutadas, null);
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

		public static IEnumerator InteractualConPiezaConAnimacionRutina(MonoBehaviour mono, SequencerCommandQuitarPiezaRopaCurrentClickedSend.DatosDeChar datos, (MapaDeRopa.RopaData, GuiaDeRopaInteractable, GuiaDeRopaInteractable) par, Side side, bool forzar, UnityEngine.Object by, bool puedeUsarLMano, bool puedeUsarRMano, Action changeSide, Action OnFinish)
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
	}
}
