using System;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public abstract class TValleActividadLoader : ActividadScenesLoader, IActividadLoader
	{
		public abstract bool noReciclarScenas { get; }

		public Actividad ProduceActividad()
		{
			Actividad actividadInstance = GetActividadInstance();
			if (actividadInstance == null)
			{
				throw new ArgumentNullException("actividad", "actividad null reference.");
			}
			actividadInstance.OnLoadedByLoader();
			return actividadInstance;
		}

		protected abstract Actividad GetActividadInstance();

		GameObject IActividadLoader.gameObject => base.gameObject;
	}
}
