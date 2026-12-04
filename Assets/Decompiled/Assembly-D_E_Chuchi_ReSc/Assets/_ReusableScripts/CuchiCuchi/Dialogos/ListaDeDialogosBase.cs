using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	public abstract class ListaDeDialogosBase : ScriptableObject, ICollecionDeDialogoInfo
	{
		public abstract int Count { get; }

		public abstract IReadOnlyList<DialogoInfo> dialogosInfoBase { get; }

		protected abstract void AddDialogoInfo(string text);

		public abstract void ReordenarSegunChance();

		public abstract void AutoGenerar(string auto);

		public abstract void RemoverRepetidos();

		public abstract void RemoverVacios();

		public abstract string InvertAutoGenerar();

		public abstract DialogoInfo ObtenerDialogo();

		public abstract DialogoInfo ObtenerDialogo(DialogoInfo last);
	}
}
