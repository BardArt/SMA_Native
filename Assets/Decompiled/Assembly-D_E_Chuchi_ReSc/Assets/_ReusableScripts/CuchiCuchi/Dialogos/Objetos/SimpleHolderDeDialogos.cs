using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos
{
	public abstract class SimpleHolderDeDialogos : ScriptableObject, IHolderDeCollecionDeDialogoInfo
	{
		public abstract int cantidadDeListasDeDialogos { get; }

		public abstract int cantidadDeDialogosInfo { get; }

		public abstract bool paraCualquierRasgo { get; }

		public abstract float modDeScore { get; }

		protected void OnDisable()
		{
			OnDeshabilitado();
		}

		protected abstract void OnDeshabilitado();

		public abstract bool ContieneRasgo(PersonalidadRasgo rasgo);

		public abstract bool IsValid();

		public abstract DialogoInfo ObtenerDialogo();

		public abstract DialogoInfo ObtenerDialogo(Localizacion localizacion, DialogoInfo last);

		[Obsolete("TODO: alterar el puntajeBuscando con las emociones del character")]
		public abstract bool Proc(PersonalidadRasgo rasgo, float puntajeBuscando, out float score);
	}
}
