using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos
{
	public interface IEnvolturaCondicionalDeHolders
	{
		IReadOnlyList<IHolderDeCollecionDeDialogoInfo> grupos { get; }

		bool IsValid();
	}
}
