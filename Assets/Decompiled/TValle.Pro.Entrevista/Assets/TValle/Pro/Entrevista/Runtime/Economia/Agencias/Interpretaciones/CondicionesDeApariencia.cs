using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Interpretaciones
{
	[Obsolete("", true)]
	public class CondicionesDeApariencia : IInterpretacionDeAparienciaFisica
	{
		public SerializableEnumHashSetListSlow<Interpretacion.Size> culo = new SerializableEnumHashSetListSlow<Interpretacion.Size>();

		public SerializableEnumHashSetListSlow<Interpretacion.Size> tetas = new SerializableEnumHashSetListSlow<Interpretacion.Size>();

		public SerializableEnumHashSetListSlow<Interpretacion.Size> estatura = new SerializableEnumHashSetListSlow<Interpretacion.Size>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> bodyFat = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> thickness = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Tono> tonoPiel = new SerializableEnumHashSetListSlow<Interpretacion.Tono>();

		public SerializableEnumHashSetListSlow<Interpretacion.Capacidad> pielTrigena = new SerializableEnumHashSetListSlow<Interpretacion.Capacidad>();

		public SerializableEnumHashSetListSlow<Interpretacion.Tono> tonoCabello = new SerializableEnumHashSetListSlow<Interpretacion.Tono>();

		public SerializableEnumHashSetListSlow<Interpretacion.Tono> tonoOjos = new SerializableEnumHashSetListSlow<Interpretacion.Tono>();

		IReadOnlyCollection<Interpretacion.Size> IInterpretacionDeAparienciaFisica.culo => culo;

		IReadOnlyCollection<Interpretacion.Size> IInterpretacionDeAparienciaFisica.tetas => tetas;

		IReadOnlyCollection<Interpretacion.Size> IInterpretacionDeAparienciaFisica.estatura => estatura;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDeAparienciaFisica.bodyFat => bodyFat;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDeAparienciaFisica.thickness => thickness;

		IReadOnlyCollection<Interpretacion.Tono> IInterpretacionDeAparienciaFisica.tonoPiel => tonoPiel;

		IReadOnlyCollection<Interpretacion.Capacidad> IInterpretacionDeAparienciaFisica.pielTrigena => pielTrigena;

		IReadOnlyCollection<Interpretacion.Tono> IInterpretacionDeAparienciaFisica.tonoCabello => tonoCabello;

		IReadOnlyCollection<Interpretacion.Tono> IInterpretacionDeAparienciaFisica.tonoOjos => tonoOjos;
	}
}
