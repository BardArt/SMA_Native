using System;
using System.Collections.Generic;
using Assets;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace PixelCrushers.DialogueSystem.SequencerCommands
{
	public class SequencerCommandCalculadorEmocionIgnorarParte : SequencerCommand
	{
		public void Start()
		{
			try
			{
				EmocionesFemeninas componentEnCharacter = base.Sequencer.Speaker.GetComponentEnCharacter<EmocionesFemeninas>();
				if (componentEnCharacter == null)
				{
					Debug.LogWarning("no se encontraron emociones humanas en " + base.Sequencer.Speaker.name);
					return;
				}
				string[] array = GetParameter(0, string.Empty).Replace(" ", "").Split('|');
				List<ParteDelCuerpoHumano> list = new List<ParteDelCuerpoHumano>();
				for (int i = 0; i < array.Length; i++)
				{
					if (Enum.TryParse<ParteDelCuerpoHumano>(array[i], out var result))
					{
						list.Add(result);
					}
				}
				bool parameterAsBool = GetParameterAsBool(1);
				if (list.Count == 0)
				{
					Debug.LogWarning("Ninguna ParteDelCuerpoHumano en " + string.Join(" ", array));
					return;
				}
				string[] array2 = GetParameter(2, string.Empty).Replace(" ", "").Split('|');
				ReaccionHumana reaccionHumana = ReaccionHumana.None;
				for (int j = 0; j < array2.Length; j++)
				{
					if (Enum.TryParse<ReaccionHumana>(array2[j], out var result2))
					{
						reaccionHumana |= result2;
					}
				}
				if (reaccionHumana == ReaccionHumana.None)
				{
					Debug.LogWarning("no se reconoce ReaccionHumana " + GetParameter(2, "N/D"));
					return;
				}
				TipoDeEstimulo tipoDeEstimulo = GetParameter(3, "None").ToEnum(TipoDeEstimulo.None);
				if (tipoDeEstimulo == TipoDeEstimulo.None)
				{
					Debug.LogWarning("no se reconoce TipoDeEstimulo " + GetParameter(3, "N/D"));
					return;
				}
				DireccionDeEstimulo direccionDeEstimulo = GetParameter(4).ToEnum(DireccionDeEstimulo.recibida);
				ICalculadorDeEstimuloClasificable[] componentsInChildren = componentEnCharacter.GetComponentsInChildren<ICalculadorDeEstimuloClasificable>(includeInactive: true);
				if (componentsInChildren.Length == 0)
				{
					Debug.LogWarning("Ningun ICalculadorDeEstimuloClasificable en " + componentEnCharacter.name);
					return;
				}
				foreach (ICalculadorDeEstimuloClasificable calculadorDeEstimuloClasificable in componentsInChildren)
				{
					if (((int)reaccionHumana).HasFlag((int)calculadorDeEstimuloClasificable.reaccion) && calculadorDeEstimuloClasificable.tipoDeEstimulo == tipoDeEstimulo && calculadorDeEstimuloClasificable.direccionDeEstimulo == direccionDeEstimulo && calculadorDeEstimuloClasificable is ICalculadorDeEstimuloIgnoradorEnPartesHumanas ignorador)
					{
						ignorador.IgnorarPartesHumanas(list, parameterAsBool);
					}
				}
			}
			finally
			{
				Stop();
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
