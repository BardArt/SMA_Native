using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.PhysicsAndBonesScripts
{
	internal interface IAñadirPenisHit
	{
		void Añadir(Dictionary<PenisPart, RaycastHit> hits, float largoAgujero, int cantidadRealDeHitsContraPartes);
	}
}
