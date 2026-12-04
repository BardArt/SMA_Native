using System.Collections;
using System.Collections.Generic;

namespace Assets.Scripts.MeshCalcules.AbstractLayer.NormalRecalcules
{
	public interface IVertexGroupNormalRecalculatorLayoutProductor
	{
		IEnumerator ProducirLayout(Dictionary<int, int> meshIndexToExportIndex);
	}
}
