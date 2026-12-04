using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Upper Eyelid", "US")]
	public sealed class AlteracionesDeMeshDeParpadosSuperior : HolderDeAlteradores<AlteradorDeShapeKey>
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
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Smooth, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eyelid_Smooth_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eyelid_Smooth_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Eyelid_Upper_Height, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eyelid_Upper_Height_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Eyelid_Upper_Height_p, applyOnEveryUpdate: false, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
