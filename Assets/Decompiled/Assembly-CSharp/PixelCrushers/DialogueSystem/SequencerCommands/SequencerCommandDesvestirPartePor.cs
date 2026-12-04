using System;
using System.Collections.Generic;
using Assets;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandDesvestirPartePor : SequencerCommand
	{
		private List<string> m_idsEnropaCubre = new List<string>();

		private Character ObtenerCharacter(string id)
		{
			Guid id2 = Guid.Parse(id);
			return Singleton<CharacteresActivos>.instance.Obtener<Character>(id2);
		}

		public void Start()
		{
			try
			{
				Character character = ObtenerCharacter(GetParameter(4, string.Empty));
				bool parameterAsBool = GetParameterAsBool(0, defaultValue: true);
				EstimulosPorQuitarPrendasDeRopa componentEnRoot;
				ConjuntoDeRopaLoader componentEnRoot2;
				if (parameterAsBool)
				{
					componentEnRoot = base.Sequencer.Speaker.GetComponentEnRoot<EstimulosPorQuitarPrendasDeRopa>(includeInactive: true);
					componentEnRoot2 = base.Sequencer.Speaker.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true);
				}
				else
				{
					componentEnRoot = base.Sequencer.Listener.GetComponentEnRoot<EstimulosPorQuitarPrendasDeRopa>(includeInactive: true);
					componentEnRoot2 = base.Sequencer.Listener.GetComponentEnRoot<ConjuntoDeRopaLoader>(includeInactive: true);
				}
				if (componentEnRoot2 == null)
				{
					Debug.LogError("ConjuntoDeRopaLoader no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				if (componentEnRoot == null)
				{
					Debug.LogError("EstimulosPorQuitarPrendasDeRopa no existe en objeto.", parameterAsBool ? base.Sequencer.Speaker : base.Sequencer.Listener);
					return;
				}
				ParteDelCuerpoHumano parte = GetParameter(1, "None").ToEnum(ParteDelCuerpoHumano.pecho);
				componentEnRoot2.CantidadPiezasCubriendo(parte.Parce(), ignorarOcultas: true, m_idsEnropaCubre);
				if (!GetParameterAsBool(2, defaultValue: true))
				{
					throw new NotImplementedException();
				}
				int num = Mathf.Min(GetParameterAsInt(5, int.MaxValue), m_idsEnropaCubre.Count);
				for (int i = 0; i < num; i++)
				{
					string piezaID = m_idsEnropaCubre[i];
					componentEnRoot.TryRegistrarPedido(piezaID, puedeDesvestir: true, GetParameterAsBool(3), character);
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
