using System;
using System.Collections.Generic;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Obsolete("", true)]
	public interface IInterpretacionDeAparienciaFisica
	{
		IReadOnlyCollection<Interpretacion.Size> culo { get; }

		IReadOnlyCollection<Interpretacion.Size> tetas { get; }

		IReadOnlyCollection<Interpretacion.Size> estatura { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> bodyFat { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> thickness { get; }

		IReadOnlyCollection<Interpretacion.Tono> tonoPiel { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> pielTrigena { get; }

		IReadOnlyCollection<Interpretacion.Tono> tonoCabello { get; }

		IReadOnlyCollection<Interpretacion.Tono> tonoOjos { get; }
	}
}
