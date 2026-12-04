using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	public interface ICambioDePoseEnFrameDataCollector
	{
		IReadOnlyList<CambioDePoseData> ejecutadasEnFrame { get; }

		IReadOnlyList<CambioDePoseData> detenidasEnFrame { get; }

		Character character { get; }
	}
}
