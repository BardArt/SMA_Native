using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Holders.Extenciones;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Holders
{
	[LabelLocalizado("<i>Mesh:</i> Nipples", "US")]
	public sealed class AlteracionesDeMeshDePezonesGeneral : HolderTrialDeAlteradores<AlteradorDeScalaDeBone, AlteradorDirectoDeShapeKey, AlteradorDeShapeKey>
	{
		[Serializable]
		public class Medidas
		{
			public Vector3 minScalaPezon = Vector3.one * 0.01f;

			public Vector3 maxScalaPezon = Vector3.one * 2f;
		}

		public Medidas medidas = new Medidas();

		protected Character m_character;

		protected override GlobalUpdater.UpdateType updateType => GlobalUpdater.UpdateType.onAI3;

		protected override GlobalUpdater.UpdateType? updateTypeC => null;

		protected override GlobalUpdater.UpdateType? updateTypeB => null;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = GetComponentInParent<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
		}

		protected override void InstanciarAlteradores(List<AlteradorDeScalaDeBone> resultado)
		{
			Animator componentInChildren = m_character.GetComponentInChildren<Animator>();
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.L, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Pezon_L, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.pezon.def.Get_FullName, medidas.minScalaPezon, medidas.maxScalaPezon, ignorarScalaDeParent: false));
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirScala(this, componentInChildren, Side.R, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_Pezon_R, Singleton<MapasDeHuesos>.instance.mapas.tetasBonesMap.pezon.def.Get_FullName, medidas.minScalaPezon, medidas.maxScalaPezon, ignorarScalaDeParent: false));
		}

		protected override void InstanciarAlteradoresB(List<AlteradorDirectoDeShapeKey> resultado)
		{
		}

		protected override void InstanciarAlteradoresC(List<AlteradorDeShapeKey> resultado)
		{
			IList<Skin> mainSkins = this.GetComponentEnCharacter<FemaleSkins>().mainSkins;
			SkinnedMeshRenderer[] array = new SkinnedMeshRenderer[mainSkins.Count];
			for (int i = 0; i < mainSkins.Count; i++)
			{
				array[i] = mainSkins[i].skinnedMeshRenderer;
			}
			resultado.Add(EXTHolderDeAlteradoresEXT.ProducirShapeKey(this, DiccionarioDeNombresDeAlteradoresFemeninos.Scaler_SenosAureola, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_Niple_OutSize_n, MapaSingleton<MapaDeFemaleBlendShapes>.instance.BODY_Niple_OutSize_p, applyOnEveryUpdate: false, 150f, 150f, array));
		}
	}
}
