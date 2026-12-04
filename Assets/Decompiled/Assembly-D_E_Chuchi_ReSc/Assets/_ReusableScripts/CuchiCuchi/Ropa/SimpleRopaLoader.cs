using System.Collections.Generic;
using System.Runtime.InteropServices;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	public class SimpleRopaLoader : CustomUpdatedMonobehaviourBase
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct DEF_CharacterMeshConfig : ICharacterSkinMeshConfig
		{
			bool ICharacterSkinMeshConfig.arreglaNormalesMagnitud => false;

			bool ICharacterSkinMeshConfig.copiaShapeKeys => false;

			bool ICharacterSkinMeshConfig.recalculaNormales => false;
		}

		public bool enStart = true;

		public bool isntanciar = true;

		[Tooltip("cargara todas las piezas en este prefab")]
		public GameObject setPrefab;

		[ReadOnlyUI]
		public List<Skin> añadidos = new List<Skin>();

		public List<NormalRecalculadorBoneMap.Tipo> recalculadores = new List<NormalRecalculadorBoneMap.Tipo>();

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (!enStart)
			{
				Añadir();
			}
		}

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			if (enStart)
			{
				Añadir();
			}
		}

		private void Añadir()
		{
			ArmatureSkins componentInParent = GetComponentInParent<ArmatureSkins>();
			SkinnedMeshRenderer[] componentsInChildren = setPrefab.GetComponentsInChildren<SkinnedMeshRenderer>();
			ICharacterSkinMeshConfig characterSkinMeshConfig = null;
			characterSkinMeshConfig = componentInParent.animator.transform.GetComponentEnRoot<ICharacterSkinMeshConfig>();
			if (characterSkinMeshConfig == null)
			{
				characterSkinMeshConfig = default(DEF_CharacterMeshConfig);
			}
			SkinnedMeshRenderer[] array = componentsInChildren;
			foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
			{
				SkinnedMeshRenderer render = ((!isntanciar) ? skinnedMeshRenderer : Object.Instantiate(skinnedMeshRenderer));
				Skin item = componentInParent.AddSkin<Skin, Skin>(render, new SkinConfig
				{
					clonarMateriales = true,
					usarTessellation = true
				}, changeTransform: true, skinEsRendererParent: false, characterSkinMeshConfig);
				añadidos.Add(item);
			}
		}
	}
}
