using System;
using System.Collections.Generic;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public class BuffOnEmotionIntervalIncreaseOfInteractionArg : DisplayableArgumentoDeEfecto<BuffOnEmotionIntervalIncreaseOfInteractionArg>, IInteractionArg
	{
		public enum Tipo
		{
			minMax,
			min,
			max
		}

		[Serializable]
		public class Data : IDataOfInteractionArg
		{
			public TipoDeEstimulo tipo;

			public DireccionDeEstimulo direccion;

			public ParteQuePuedeEstimular estiulante;

			public ParteDelCuerpoHumano[] estimuladas = Array.Empty<ParteDelCuerpoHumano>();

			TipoDeEstimulo IDataOfInteractionArg.tipo
			{
				get
				{
					return tipo;
				}
				set
				{
					tipo = value;
				}
			}

			DireccionDeEstimulo IDataOfInteractionArg.direccion
			{
				get
				{
					return direccion;
				}
				set
				{
					direccion = value;
				}
			}

			ParteQuePuedeEstimular IDataOfInteractionArg.estiulante
			{
				get
				{
					return estiulante;
				}
				set
				{
					estiulante = value;
				}
			}

			ParteDelCuerpoHumano[] IDataOfInteractionArg.estimuladas
			{
				get
				{
					return estimuladas;
				}
				set
				{
					estimuladas = value;
				}
			}
		}

		public float increase;

		public ReaccionHumana emo;

		public Tipo tipo;

		public Data[] data = Array.Empty<Data>();

		public bool changedByFatigue = true;

		public float substractedByFatigue;

		public override DisplayableBuffCategory displayableBuffType => emo.ParseToCategory();

		IReadOnlyList<IDataOfInteractionArg> IInteractionArg.data => data;

		public void InyectData(IReadOnlyList<IDataOfInteractionArg> inyected)
		{
			List<Data> list = new List<Data>(data);
			for (int i = 0; i < inyected.Count; i++)
			{
				IDataOfInteractionArg dataOfInteractionArg = inyected[i];
				IDataOfInteractionArg newInteractionDataInstance = GetNewInteractionDataInstance();
				newInteractionDataInstance.tipo = dataOfInteractionArg.tipo;
				newInteractionDataInstance.direccion = dataOfInteractionArg.direccion;
				newInteractionDataInstance.estiulante = dataOfInteractionArg.estiulante;
				newInteractionDataInstance.estimuladas = dataOfInteractionArg.estimuladas;
				list.Add((Data)newInteractionDataInstance);
			}
			data = list.ToArray();
		}

		public IDataOfInteractionArg GetNewInteractionDataInstance()
		{
			return new Data();
		}

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			return "gain Interval Increase".GetLocalizedText() + " " + increase + "×" + (changedByFatigue ? (" " + "then".GetLocalizedText() + " " + substractedByFatigue + "×") : string.Empty);
		}
	}
}
