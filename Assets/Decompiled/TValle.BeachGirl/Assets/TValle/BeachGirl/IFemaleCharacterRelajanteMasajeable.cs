using System;

namespace Assets.TValle.BeachGirl
{
	public interface IFemaleCharacterRelajanteMasajeable
	{
		event Action<RelajanteMasajeableTipo> onTermino;

		void ComenzarEn(RelajanteMasajeableTipo tipo);
	}
}
