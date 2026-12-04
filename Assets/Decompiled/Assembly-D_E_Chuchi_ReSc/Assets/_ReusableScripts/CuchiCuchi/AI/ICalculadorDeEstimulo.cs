using System;
using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.AI
{
	public interface ICalculadorDeEstimulo : IComponentAwakeable
	{
		bool isActiveAndEnabled { get; }

		bool enabled { get; set; }

		string name { get; }

		TipoDeCalculadorDeEstimulo tipo { get; }

		Emocion emo { get; }

		double prioridad { get; }
	}
	public interface ICalculadorDeEstimulo<TCalculo> : ICalculadorDeEstimuloConCalculos, ICalculadorDeEstimulo, IComponentAwakeable where TCalculo : ICalculoDeEstimulo, IClearable
	{
		[Obsolete("", true)]
		TCalculo calculoMasFuerte { get; }

		bool TryInstantiateCalculo(out TCalculo calculo);

		TCalculo GetCalculoConEstimulosEnFrameMasFuerteAMasDebil(int index);

		TCalculo GetCalculoEnFrame(int index);

		[Obsolete("", true)]
		void GetCalculosDelMasFuerteAlMasDebil(IList<TCalculo> resultado);
	}
}
