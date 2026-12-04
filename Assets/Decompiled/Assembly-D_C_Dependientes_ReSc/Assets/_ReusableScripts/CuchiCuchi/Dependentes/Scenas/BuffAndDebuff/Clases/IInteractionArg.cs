using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public interface IInteractionArg
	{
		IReadOnlyList<IDataOfInteractionArg> data { get; }

		void InyectData(IReadOnlyList<IDataOfInteractionArg> inyected);

		IDataOfInteractionArg GetNewInteractionDataInstance();
	}
}
