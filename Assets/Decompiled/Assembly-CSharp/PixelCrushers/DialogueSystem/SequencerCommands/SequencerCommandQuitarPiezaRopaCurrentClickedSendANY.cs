using System;
using System.Collections.Generic;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.UI;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Ropa.UI;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	[Obsolete]
	public class SequencerCommandQuitarPiezaRopaCurrentClickedSendANY : SequencerCommand
	{
		private List<string> m_idsEnropaCubre = new List<string>();

		public void Start()
		{
			try
			{
				bool parameterAsBool = GetParameterAsBool(0, defaultValue: true);
				EstimulosPorQuitarPrendasDeRopa componentEnRoot;
				OpcionesDeTHSDonaDeRopaCubreConTextoMutado componentEnRoot2;
				OpcionesDeTHSDonaDePiezaDeRopaPuesta componentEnRoot3;
				ConjuntoDeRopaLoader componentEnRoot4;
				Character componentEnRoot5;
				if (parameterAsBool)
				{
					componentEnRoot = base.Sequencer.Speaker.GetComponentEnRoot<EstimulosPorQuitarPrendasDeRopa>(includeInactive: true);
					componentEnRoot2 = base.Sequencer.Speaker.GetComponentEnRoot<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>(includeInactive: true);
					componentEnRoot3 = base.Sequencer.Speaker.GetComponentEnRoot<OpcionesDeTHSDonaDePiezaDeRopaPuesta>(includeInactive: true);
					componentEnRoot4 = base.Sequencer.Speaker.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true);
					componentEnRoot5 = base.Sequencer.Listener.GetComponentEnRoot<Character>(includeInactive: true);
				}
				else
				{
					componentEnRoot = base.Sequencer.Listener.GetComponentEnRoot<EstimulosPorQuitarPrendasDeRopa>(includeInactive: true);
					componentEnRoot2 = base.Sequencer.Listener.GetComponentEnRoot<OpcionesDeTHSDonaDeRopaCubreConTextoMutado>(includeInactive: true);
					componentEnRoot3 = base.Sequencer.Listener.GetComponentEnRoot<OpcionesDeTHSDonaDePiezaDeRopaPuesta>(includeInactive: true);
					componentEnRoot4 = base.Sequencer.Listener.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true);
					componentEnRoot5 = base.Sequencer.Speaker.GetComponentEnRoot<Character>(includeInactive: true);
				}
				if (componentEnRoot4 == null)
				{
					Debug.LogError("ConjuntoDeRopaLoader no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				if (componentEnRoot == null)
				{
					Debug.LogError("EstimulosPorQuitarPrendasDeRopa no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				if (componentEnRoot2 == null && componentEnRoot3 == null)
				{
					Debug.LogError("Opciones no existen", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				if (componentEnRoot2.selected.Count == 0 && componentEnRoot3.selected.Count == 0)
				{
					Debug.LogError("no existe current clicked. ", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				if (!GetParameterAsBool(1, defaultValue: true))
				{
					throw new NotImplementedException();
				}
				if (componentEnRoot2.selected.Count > 0)
				{
					RopaCubre flags = componentEnRoot2.selectedEnums.Last();
					componentEnRoot4.CantidadPiezasCubriendo(flags, ignorarOcultas: true, m_idsEnropaCubre);
					foreach (string item in m_idsEnropaCubre)
					{
						componentEnRoot.TryRegistrarPedido(item, componentEnRoot2.puedeDesvestir, GetParameterAsBool(2), componentEnRoot5);
					}
				}
				if (componentEnRoot3.selected.Count > 0)
				{
					string piezaID = componentEnRoot3.selectedKeys.Last();
					componentEnRoot.TryRegistrarPedido(piezaID, componentEnRoot3.puedeDesvestirse, GetParameterAsBool(2), componentEnRoot5);
				}
			}
			finally
			{
				Stop();
				m_idsEnropaCubre.Clear();
			}
		}

		public void Update()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
