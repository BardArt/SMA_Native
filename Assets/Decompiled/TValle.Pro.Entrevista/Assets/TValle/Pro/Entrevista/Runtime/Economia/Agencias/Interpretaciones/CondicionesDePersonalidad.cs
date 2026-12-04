using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Interpretaciones
{
	[Obsolete("", true)]
	public class CondicionesDePersonalidad : IInterpretacionDePersonalidadCondiciones
	{
		public SerializableEnumHashSetListSlow<Interpretacion.Size> vaginalProfundidadQueen = new SerializableEnumHashSetListSlow<Interpretacion.Size>();

		public SerializableEnumHashSetListSlow<Interpretacion.Size> analProfundidadQueen = new SerializableEnumHashSetListSlow<Interpretacion.Size>();

		public SerializableEnumHashSetListSlow<Interpretacion.Size> oralProfundidadQueen = new SerializableEnumHashSetListSlow<Interpretacion.Size>();

		public SerializableEnumHashSetListSlow<Interpretacion.Size> vaginalAnchuraQueen = new SerializableEnumHashSetListSlow<Interpretacion.Size>();

		public SerializableEnumHashSetListSlow<Interpretacion.Size> analAnchuraQueen = new SerializableEnumHashSetListSlow<Interpretacion.Size>();

		public SerializableEnumHashSetListSlow<Interpretacion.Size> oralAnchuraQueen = new SerializableEnumHashSetListSlow<Interpretacion.Size>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> vaginalConsent = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> analConsent = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> oralConsent = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> watchedConsent = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> watchedPrivatesConsent = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> touchedConsent = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> touchedPrivatesConsent = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> undressedConsent = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> undressedPrivatesConsent = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		IReadOnlyCollection<Interpretacion.Size> IInterpretacionDePersonalidadCondiciones.vaginalProfundidadQueen => vaginalProfundidadQueen;

		IReadOnlyCollection<Interpretacion.Size> IInterpretacionDePersonalidadCondiciones.analProfundidadQueen => analProfundidadQueen;

		IReadOnlyCollection<Interpretacion.Size> IInterpretacionDePersonalidadCondiciones.oralProfundidadQueen => oralProfundidadQueen;

		IReadOnlyCollection<Interpretacion.Size> IInterpretacionDePersonalidadCondiciones.vaginalAnchuraQueen => vaginalAnchuraQueen;

		IReadOnlyCollection<Interpretacion.Size> IInterpretacionDePersonalidadCondiciones.analAnchuraQueen => analAnchuraQueen;

		IReadOnlyCollection<Interpretacion.Size> IInterpretacionDePersonalidadCondiciones.oralAnchuraQueen => oralAnchuraQueen;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDePersonalidadCondiciones.vaginalConsent => vaginalConsent;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDePersonalidadCondiciones.analConsent => analConsent;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDePersonalidadCondiciones.oralConsent => oralConsent;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDePersonalidadCondiciones.watchedConsent => watchedConsent;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDePersonalidadCondiciones.watchedPrivatesConsent => watchedPrivatesConsent;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDePersonalidadCondiciones.touchedConsent => touchedConsent;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDePersonalidadCondiciones.touchedPrivatesConsent => touchedPrivatesConsent;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDePersonalidadCondiciones.undressedConsent => undressedConsent;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDePersonalidadCondiciones.undressedPrivatesConsent => undressedPrivatesConsent;
	}
}
