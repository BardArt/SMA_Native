using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Handlers.Abstracts
{
	public abstract class IDEBUG_MapLoaderToFemale : MonoBehaviour
	{
		public abstract ICharacter target { get; }

		public abstract void TryLoadToMainFemaleInScene(MapaDeAlteracionesAparienciaFemeninaBase mapa);

		public abstract void TryLoadToMainFemaleInScene(MapaDeAlteracionesPersonalidadFemeninaBase mapa);
	}
}
