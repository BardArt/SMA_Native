using System.Collections.Generic;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	public interface IExclusiveInteractionArg : IInteractionArg
	{
		IReadOnlyList<IDataExlusiveOfInteractionArg> dataExcluir { get; }

		void InyectExclusiveData(IReadOnlyList<IDataExlusiveOfInteractionArg> inyected);

		IDataExlusiveOfInteractionArg GetNewInteractionDataExclusiveInstance();
	}
}
