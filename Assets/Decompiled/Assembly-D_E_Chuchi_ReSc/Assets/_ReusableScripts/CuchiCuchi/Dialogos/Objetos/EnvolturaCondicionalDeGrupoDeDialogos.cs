using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.Objetos
{
	public abstract class EnvolturaCondicionalDeGrupoDeDialogos : ScriptableObject, IEnvolturaCondicionalDeHolders
	{
		public abstract IReadOnlyList<IHolderDeCollecionDeDialogoInfo> grupos { get; }

		public abstract bool IsValid();
	}
}
