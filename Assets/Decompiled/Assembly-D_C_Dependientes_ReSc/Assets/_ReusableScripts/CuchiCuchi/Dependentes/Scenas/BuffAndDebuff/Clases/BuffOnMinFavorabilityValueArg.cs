using System;
using System.Collections.Generic;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine.Serialization;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BuffOnMinFavorabilityValueArg : DisplayableArgumentoDeEfecto<BuffOnMinFavorabilityValueArg>, IExclusiveInteractionArg, IInteractionArg
	{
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

		[Serializable]
		public class ExclusionData : Data, IDataExlusiveOfInteractionArg, IDataOfInteractionArg
		{
			public float weight = 1.001f;

			float IDataExlusiveOfInteractionArg.weight
			{
				get
				{
					return weight;
				}
				set
				{
					weight = value;
				}
			}
		}

		[FormerlySerializedAs("data")]
		public Data[] data = Array.Empty<Data>();

		public ExclusionData[] dataExcluir = Array.Empty<ExclusionData>();

		public ConsentNecesario.Contexto contexto;

		public bool force;

		public bool changedByFatigue = true;

		public float added;

		public float substractedByFatigue;

		public override DisplayableBuffCategory displayableBuffType => DisplayableBuffCategory.favorability;

		IReadOnlyList<IDataOfInteractionArg> IInteractionArg.data => data;

		IReadOnlyList<IDataExlusiveOfInteractionArg> IExclusiveInteractionArg.dataExcluir => dataExcluir;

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

		public void InyectExclusiveData(IReadOnlyList<IDataExlusiveOfInteractionArg> inyected)
		{
			List<ExclusionData> list = new List<ExclusionData>(dataExcluir);
			for (int i = 0; i < inyected.Count; i++)
			{
				IDataExlusiveOfInteractionArg dataExlusiveOfInteractionArg = inyected[i];
				IDataExlusiveOfInteractionArg newInteractionDataExclusiveInstance = GetNewInteractionDataExclusiveInstance();
				newInteractionDataExclusiveInstance.tipo = dataExlusiveOfInteractionArg.tipo;
				newInteractionDataExclusiveInstance.direccion = dataExlusiveOfInteractionArg.direccion;
				newInteractionDataExclusiveInstance.estiulante = dataExlusiveOfInteractionArg.estiulante;
				newInteractionDataExclusiveInstance.estimuladas = dataExlusiveOfInteractionArg.estimuladas;
				newInteractionDataExclusiveInstance.weight = dataExlusiveOfInteractionArg.weight;
				list.Add((ExclusionData)newInteractionDataExclusiveInstance);
			}
			dataExcluir = list.ToArray();
		}

		public IDataExlusiveOfInteractionArg GetNewInteractionDataExclusiveInstance()
		{
			return new ExclusionData();
		}

		protected override string GenerateNonLocalizedText(DisplayableBuff buff)
		{
			return "Minimum".GetLocalizedText() + " +" + added.ToString("0.0") + (changedByFatigue ? (" -" + substractedByFatigue) : string.Empty);
		}
	}
}
