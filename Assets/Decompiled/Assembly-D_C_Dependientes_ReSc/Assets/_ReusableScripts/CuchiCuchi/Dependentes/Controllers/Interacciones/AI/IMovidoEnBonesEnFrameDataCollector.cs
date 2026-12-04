using System.Collections.Generic;
using Assets.Base.Bones.Gizmos.BeachGirl.Runtime;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	public interface IMovidoEnBonesEnFrameDataCollector
	{
		GizmoDeBoneRMInfo boneInfo { get; }

		IReadOnlyList<ManipulacionDeBoneData> guiadosEnFrame { get; }

		IReadOnlyList<ManipulacionDeBoneData> manipuladosEnFrame { get; }

		Character character { get; }
	}
}
