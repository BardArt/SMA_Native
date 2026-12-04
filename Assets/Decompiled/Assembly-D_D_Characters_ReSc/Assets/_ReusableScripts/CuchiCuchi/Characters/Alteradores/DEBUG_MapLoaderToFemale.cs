using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Handlers.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores
{
	public class DEBUG_MapLoaderToFemale : IDEBUG_MapLoaderToFemale
	{
		public override ICharacter target => Object.FindObjectOfType<FemaleChar>();

		public override void TryLoadToMainFemaleInScene(MapaDeAlteracionesPersonalidadFemeninaBase mapa)
		{
			if (!Application.isPlaying)
			{
				return;
			}
			ICharacter character = target;
			if (character != null)
			{
				AlteradoresDePersonalidadFemenina componentInChildren = character.GetComponentInChildren<AlteradoresDePersonalidadFemenina>();
				if (!(componentInChildren == null))
				{
					componentInChildren.mapaDeValores = mapa;
					componentInChildren.flagToForceUpdateValores = true;
				}
			}
		}

		public override void TryLoadToMainFemaleInScene(MapaDeAlteracionesAparienciaFemeninaBase mapa)
		{
			if (!Application.isPlaying)
			{
				return;
			}
			ICharacter character = target;
			if (character != null)
			{
				AlteradoresDeAparienciaFemenina componentInChildren = character.GetComponentInChildren<AlteradoresDeAparienciaFemenina>();
				if (!(componentInChildren == null))
				{
					componentInChildren.mapaDeValores = mapa;
					componentInChildren.flagToForceUpdateValores = true;
				}
			}
		}
	}
}
