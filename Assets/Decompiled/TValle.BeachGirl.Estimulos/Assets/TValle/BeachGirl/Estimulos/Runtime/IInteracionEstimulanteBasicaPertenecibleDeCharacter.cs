using UnityEngine;

namespace Assets.TValle.BeachGirl.Estimulos.Runtime
{
	public interface IInteracionEstimulanteBasicaPertenecibleDeCharacter : IInteracionEstimulanteBasica
	{
		Component GetRealEstimulante { get; }
	}
}
