using System.Collections.Generic;
using Assets.Base.BeachGirl.Controladores.Materiales.Runtime.Shapes;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Vagina 2", "US")]
	public sealed class AlteracionesDeMeshDeVag2General : HolderTetraDeAlteradores<AlteradorDirectoDeShapeKey, AlteradorDeShapeKey, AlteradorGenericoDirectoSingle, AlteradorGenericoSingle>
	{
		private ControlladorDeShapeDeVagAndAnusHoles m_ControlladorDeShapeDeVagAndAnusHoles;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeD => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ControlladorDeShapeDeVagAndAnusHoles = this.GetComponentEnRoot<ControlladorDeShapeDeVagAndAnusHoles>();
		}

		protected override void InstanciarAlteradores(List<AlteradorDirectoDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoBajos, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Ancho_Bajos, applyOnEveryUpdate: false, 200f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoMedios, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Ancho_Medios, applyOnEveryUpdate: false, 200f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoAltos, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Ancho_Altos, applyOnEveryUpdate: false, 200f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoDentroBajos, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_AnchoDentro_Bajos, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoDentroMedios, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_AnchoDentro_Medios, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAnchoDentroAltos, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_AnchoDentro_Altos, applyOnEveryUpdate: false, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKeyDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavIrregularidadC, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Irregularidad_c, applyOnEveryUpdate: false, 200f, array));
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAltura, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Altura_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Altura_p, applyOnEveryUpdate: false, 300f, 50f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAperturaL, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Close_l, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Open_r, applyOnEveryUpdate: false, 100f, 200f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavAperturaR, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Close_r, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Open_l, applyOnEveryUpdate: false, 100f, 200f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavIrregularidadA, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Irregularidad_a, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Irregularidad_a, applyOnEveryUpdate: false, 300f, -300f, array));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagLavIrregularidadB, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Irregularidad_b, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagLav_Irregularidad_b, applyOnEveryUpdate: false, 100f, -150f, array));
		}

		protected override void InstanciarAlteradoresC(List<AlteradorGenericoDirectoSingle> resultado)
		{
			if (m_ControlladorDeShapeDeVagAndAnusHoles != null)
			{
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagHoleIrregularidadA, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagHole_Irregularidad_a).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagHoleIrregularidadB, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagHole_Irregularidad_b).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagHoleIrregularidadC, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagHole_Irregularidad_c).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagHoleAbierto, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagHole_Abierto).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
				resultado.Add(EXTHolderDeAlteradoresEXT.ProducirGenericoDirecto(this, DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagHoleCerrado, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagHole_Cerrado).ForceNewValue(v, normalizar: false);
				}, 0f, 100f, applyOnEveryUpdate: false));
			}
		}

		protected override void InstanciarAlteradoresD(List<AlteradorGenericoSingle> resultado)
		{
			if (m_ControlladorDeShapeDeVagAndAnusHoles != null)
			{
				AlteradorGenericoSingle item = new AlteradorGenericoSingle(DiccionarioDeNombresDeAlteradoresFemeninos.Morpher_VagHoleContraste, this, delegate(float v)
				{
					m_ControlladorDeShapeDeVagAndAnusHoles.GetModificablesDeShape(MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagHole_Contraste_p, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_VagHole_Contraste_n).ForceNewValue(v, normalizar: false);
				}, () => 0f, -100f, 100f);
				resultado.Add(item);
			}
		}
	}
}
