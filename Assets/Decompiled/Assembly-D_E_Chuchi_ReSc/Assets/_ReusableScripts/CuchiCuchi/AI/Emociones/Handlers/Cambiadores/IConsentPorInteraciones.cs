using System;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers.Cambiadores
{
	[Obsolete("", true)]
	public interface IConsentPorInteraciones
	{
		bool alMaximo { get; }

		float maxCantidadDeConsentPor { get; }

		BufferDeMaxValue maxValueBuffer { get; }
	}
}
