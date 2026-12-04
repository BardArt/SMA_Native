using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Upper Lip", "US")]
	public sealed class AlteracionesDeMeshDeLabiosSuperior : HolderDualDeAlteradores<AlteradorDirectoDeShapeKey, AlteradorDeShapeKey>
	{
		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override void InstanciarAlteradores(List<AlteradorDirectoDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Lip_Middle_Fill, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Lip_Upper_Lip_Middle_Fill, applyOnEveryUpdate: false, array));
			foreach (AlteradorDirectoDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Size, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Lip_Upper_Size_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Lip_Upper_Size_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Top_Peak, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Lip_Top_Peak_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Lip_Top_Peak_p, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_FACE_Lip_Upper_Curves, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Lip_Upper_Curves_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.FACE_Lip_Upper_Curves_p, applyOnEveryUpdate: false, array));
			foreach (AlteradorDeShapeKey item in resultado)
			{
				item.esSensible = true;
			}
		}
	}
}
