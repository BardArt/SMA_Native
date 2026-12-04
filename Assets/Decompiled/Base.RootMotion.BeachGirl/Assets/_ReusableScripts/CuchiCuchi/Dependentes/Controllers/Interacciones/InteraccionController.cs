using System;
using System.Collections.Generic;
using Assets.Base.RootMotion.BeachGirl.Runtime.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.FinalIk.Interacciones;
using RootMotion.FinalIK;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones
{
	public sealed class InteraccionController : CustomUpdatedMonobehaviourBase, IInteractionController, IEffectorIsLooked
	{
		[Serializable]
		public class Slave
		{
			[HideInInspector]
			[Obsolete("", true)]
			public int interactionLayer = -1;

			public InteractionEffectorControllerSlave controller;

			public FullBodyBipedIK ik;

			[Tooltip("Opcional, solo si slavesArePases es true")]
			[SerializeField]
			private InteractionSystemV3 interactionSystemV3;

			[ReadOnlyUI]
			[SerializeField]
			private int m_layer;

			[ReadOnlyUI]
			[SerializeField]
			private int m_id;

			public int layer => m_layer;

			public int id => m_id;

			public void Init(InteraccionController owner, IIKUpdater updater)
			{
				m_layer = updater.LayerDeIK(ik);
				m_id = updater.IDDeIK(ik);
				controller.Init(owner, ik, ik.GetComponent<InteractionSystemV3>());
			}
		}

		[SerializeField]
		[CoolArrayItem(reorderable = false)]
		private List<Slave> m_constrollersSlaves = new List<Slave>();

		private Dictionary<Component, Slave> m_slaveDeIK = new Dictionary<Component, Slave>();

		private InteraccionTransicionController m_InteraccionTransicionController;

		private IIKUpdater m_updater;

		private IInteraccionesDeCharacter m_InteraccionesDeCharacter;

		public override int updateEvent1Index => 8;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_InteraccionesDeCharacter = this.GetComponentEnRoot<IInteraccionesDeCharacter>();
			if (m_InteraccionesDeCharacter == null)
			{
				throw new ArgumentNullException("m_InteraccionesDeCharacter", "m_InteraccionesDeCharacter null reference.");
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_updater = this.GetComponentEnRoot<IIKUpdater>();
			if (m_updater == null)
			{
				throw new ArgumentNullException("updater", "updater null reference.");
			}
			m_InteraccionTransicionController = this.GetComponentEnRoot<InteraccionTransicionController>();
			m_slaveDeIK.Clear();
			for (int i = 0; i < m_constrollersSlaves.Count; i++)
			{
				Slave slave = m_constrollersSlaves[i];
				slave.Init(this, m_updater);
				m_slaveDeIK.Add(slave.ik, slave);
			}
		}

		private bool GetSlave(Component ik, int layer, out Slave par)
		{
			return m_slaveDeIK.TryGetValue(ik, out par);
		}

		public override void OnUpdateEvent1()
		{
			IReadOnlyList<Component> sortedIKs = m_updater.sortedIKs;
			for (int i = 0; i < sortedIKs.Count; i++)
			{
				Component ik = sortedIKs[i];
				if (GetSlave(ik, -1, out var par))
				{
					par.controller.ActualizarControllador();
				}
			}
		}

		public InteractionEffectorControllerSlave GetSlaveDeIK(FullBodyBipedIK ik, int layerOrPass = -1)
		{
			if (!GetSlave(ik, layerOrPass, out var par))
			{
				return null;
			}
			return par.controller;
		}

		[Obsolete("", true)]
		public bool IsFijaPorAnimacionEnLayers(FullBodyBipedEffector fullBodyBipedEffector, int layerMinimo, int layerMaximo = int.MaxValue, bool OApoyando = true)
		{
			for (int i = 0; i < m_constrollersSlaves.Count; i++)
			{
				if (i >= layerMinimo && i < layerMaximo && m_constrollersSlaves[i].controller.IsFijaPorAnimacion(fullBodyBipedEffector, OApoyando))
				{
					return true;
				}
			}
			return false;
		}

		public bool IsFijaPorAnimacionEnLayers(FullBodyBipedEffector fullBodyBipedEffector, IKLayerFlag paraFlags, bool OApoyando = true)
		{
			IReadOnlyList<Component> sortedIKs = m_updater.sortedIKs;
			for (int i = 0; i < sortedIKs.Count; i++)
			{
				Component ik = sortedIKs[i];
				if (GetSlave(ik, -1, out var par) && paraFlags.EsParaCurrentIkLayer(par.layer) && par.controller.IsFijaPorAnimacion(fullBodyBipedEffector, OApoyando))
				{
					return true;
				}
			}
			return false;
		}

		public bool IsFijaPorAnimacion(FullBodyBipedEffector fullBodyBipedEffector, bool OApoyando = true)
		{
			IReadOnlyList<Component> sortedIKs = m_updater.sortedIKs;
			for (int i = 0; i < sortedIKs.Count; i++)
			{
				Component ik = sortedIKs[i];
				if (GetSlave(ik, -1, out var par) && par.controller.IsFijaPorAnimacion(fullBodyBipedEffector, OApoyando))
				{
					return true;
				}
			}
			return false;
		}

		public bool PuedeTrasladarse(FullBodyBipedEffector fullBodyBipedEffector)
		{
			IReadOnlyList<Component> sortedIKs = m_updater.sortedIKs;
			for (int num = sortedIKs.Count - 1; num >= 0; num--)
			{
				Component ik = sortedIKs[num];
				if (GetSlave(ik, -1, out var par) && !par.controller.PuedeTrasladarse(fullBodyBipedEffector))
				{
					return false;
				}
			}
			return true;
		}

		public bool PuedeApoyarse(FullBodyBipedEffector fullBodyBipedEffector, bool esExtencion)
		{
			IReadOnlyList<Component> sortedIKs = m_updater.sortedIKs;
			for (int num = sortedIKs.Count - 1; num >= 0; num--)
			{
				Component ik = sortedIKs[num];
				if (GetSlave(ik, -1, out var par) && !par.controller.PuedeApoyarse(fullBodyBipedEffector, esExtencion))
				{
					return false;
				}
			}
			return true;
		}

		[Obsolete("", true)]
		public bool InteractuandoEnLayers(FullBodyBipedEffector fullBodyBipedEffector, int layerMinimo, int layerMaximo = int.MaxValue)
		{
			for (int i = 0; i < m_constrollersSlaves.Count; i++)
			{
				if (i >= layerMinimo && i < layerMaximo && m_constrollersSlaves[i].controller.Interactuando(fullBodyBipedEffector))
				{
					return true;
				}
			}
			return false;
		}

		public bool InteractuandoEnLayers(FullBodyBipedEffector fullBodyBipedEffector, IKLayerFlag paraFlags)
		{
			IReadOnlyList<Component> sortedIKs = m_updater.sortedIKs;
			for (int i = 0; i < sortedIKs.Count; i++)
			{
				Component ik = sortedIKs[i];
				if (GetSlave(ik, -1, out var par) && paraFlags.EsParaCurrentIkLayer(par.layer) && par.controller.Interactuando(fullBodyBipedEffector))
				{
					return true;
				}
			}
			return false;
		}

		public void ObtenerEjecutandose(FullBodyBipedEffector fullBodyBipedEffector, int layer, IList<IInteractionOrden> result)
		{
			IReadOnlyList<Component> readOnlyList = m_updater.SortedIKsDeLayer(layer);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				Component ik = readOnlyList[i];
				if (GetSlave(ik, layer, out var par))
				{
					InteractionEffectorControllerSlave.Orden orden = par.controller.currentStado[fullBodyBipedEffector];
					if (orden != null && !orden.Termino())
					{
						result.Add(orden);
					}
				}
			}
		}

		public bool InteractuarTodos(InteraccionEstado estado, bool terminarDeInmediato, InteractionCallBackHandler justBeforeEjecucionCallBack = null)
		{
			IReadOnlyList<Component> readOnlyList = m_updater.SortedIKsDeLayer(estado.interactionLayer);
			bool flag = m_InteraccionTransicionController != null;
			bool num = estado.parametros.usarTransicionEntreInteracionesEnMismoLayerSiDisponible && flag;
			bool flag2 = m_InteraccionesDeCharacter.ConflictuaConAlgunaEjecutandose(estado.interaccion);
			if (!num || readOnlyList.Count == 1 || !flag2)
			{
				if (flag && (m_InteraccionTransicionController.AlgunaOrndeEjecutandose() || m_InteraccionTransicionController.AlgunaOrndeDeteniendose() || m_InteraccionTransicionController.enCola > 0))
				{
					return false;
				}
				Component ik = readOnlyList[0];
				if (!GetSlave(ik, estado.interactionLayer, out var par))
				{
					return false;
				}
				return par.controller.InteractuarTodos(estado, terminarDeInmediato, justBeforeEjecucionCallBack);
			}
			if (flag2)
			{
				return m_InteraccionTransicionController.Transicionar(estado, justBeforeEjecucionCallBack, 10, ControllerPrioridadConfig.prioridad, puedePonerEnCola: true);
			}
			return false;
		}

		public bool EstaTransicionando(int layer)
		{
			throw new NotImplementedException();
		}

		public bool AlgunaEstaInteractuando(InteraccionInfo datos, int layer)
		{
			IReadOnlyList<Component> readOnlyList = m_updater.SortedIKsDeLayer(layer);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				Component ik = readOnlyList[i];
				if (GetSlave(ik, layer, out var par) && par.controller.AlgunaEstaInteractuando(datos))
				{
					return true;
				}
			}
			return false;
		}

		public void DetenerInteracciones(InteraccionInfo info, int layer)
		{
			IReadOnlyList<Component> readOnlyList = m_updater.SortedIKsDeLayer(layer);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				Component ik = readOnlyList[i];
				if (GetSlave(ik, layer, out var par))
				{
					par.controller.DetenerInteraccion(info);
				}
			}
		}

		public bool AreBothHandsFree()
		{
			if (IsLHandsFree())
			{
				return IsRHandsFree();
			}
			return false;
		}

		public bool IsRHandsFree()
		{
			if (InteractuandoEnLayers(FullBodyBipedEffector.RightHand, IKLayerFlag.todos))
			{
				return !IsFijaPorAnimacionEnLayers(FullBodyBipedEffector.RightHand, IKLayerFlag.todos);
			}
			return true;
		}

		public bool IsLHandsFree()
		{
			if (InteractuandoEnLayers(FullBodyBipedEffector.LeftHand, IKLayerFlag.todos))
			{
				return !IsFijaPorAnimacionEnLayers(FullBodyBipedEffector.LeftHand, IKLayerFlag.todos);
			}
			return true;
		}

		public bool TryGetFreeNotLockedHand(out Side handSide, out FullBodyBipedEffector handEffector)
		{
			if (!InteractuandoEnLayers(FullBodyBipedEffector.RightHand, IKLayerFlag.todos))
			{
				handSide = Side.R;
				handEffector = FullBodyBipedEffector.RightHand;
				return true;
			}
			if (!InteractuandoEnLayers(FullBodyBipedEffector.LeftHand, IKLayerFlag.todos))
			{
				handSide = Side.L;
				handEffector = FullBodyBipedEffector.LeftHand;
				return true;
			}
			if (!IsFijaPorAnimacionEnLayers(FullBodyBipedEffector.RightHand, IKLayerFlag.todos))
			{
				handSide = Side.R;
				handEffector = FullBodyBipedEffector.RightHand;
				return true;
			}
			if (!IsFijaPorAnimacionEnLayers(FullBodyBipedEffector.LeftHand, IKLayerFlag.todos))
			{
				handSide = Side.L;
				handEffector = FullBodyBipedEffector.LeftHand;
				return true;
			}
			handSide = Side.L;
			handEffector = FullBodyBipedEffector.LeftHand;
			return false;
		}
	}
}
