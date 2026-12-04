using System;
using System.Collections.Generic;

namespace Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores
{
	[Obsolete("", true)]
	public interface IInterpretacionDePersonalidadCondiciones
	{
		IReadOnlyCollection<Interpretacion.Size> vaginalProfundidadQueen { get; }

		IReadOnlyCollection<Interpretacion.Size> analProfundidadQueen { get; }

		IReadOnlyCollection<Interpretacion.Size> oralProfundidadQueen { get; }

		IReadOnlyCollection<Interpretacion.Size> vaginalAnchuraQueen { get; }

		IReadOnlyCollection<Interpretacion.Size> analAnchuraQueen { get; }

		IReadOnlyCollection<Interpretacion.Size> oralAnchuraQueen { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> vaginalConsent { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> analConsent { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> oralConsent { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> watchedConsent { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> watchedPrivatesConsent { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> touchedConsent { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> touchedPrivatesConsent { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> undressedConsent { get; }

		IReadOnlyCollection<Interpretacion.Capacidad> undressedPrivatesConsent { get; }
	}
}
