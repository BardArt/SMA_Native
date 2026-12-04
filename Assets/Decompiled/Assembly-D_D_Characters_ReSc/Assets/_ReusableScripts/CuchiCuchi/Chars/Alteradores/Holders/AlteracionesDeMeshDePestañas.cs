using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Eyelashes", "US")]
	public sealed class AlteracionesDeMeshDePestañas : HolderDeAlteradores<AlteradorDeShapeKey>
	{
		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override void InstanciarAlteradores(List<AlteradorDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			AlteradorDeShapeKey item = new AlteradorDeShapeKey(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Lower_Eyelashes_Length, this, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Lower_Eyelashes_Length, 100f, array);
			resultado.Add(item);
			AlteradorDeShapeKey item2 = new AlteradorDeShapeKey(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eye_Upper_Eyelashes_Length, this, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eye_Upper_Eyelashes_Length, 100f, array);
			resultado.Add(item2);
		}
	}
}
