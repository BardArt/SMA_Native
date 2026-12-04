using System.Collections.Generic;
using Assets.Scripts.MeshCalcules;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis.Abstracts;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.WorkingMeshCalcules;
using Assets.TValle.MeshCalcules.TUpdaters.Runtime;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Skins
{
	public class ConfiguradorDeSkins : Singleton<ConfiguradorDeSkins>
	{
		public delegate void AddingComponentesExtrasHandler(SkinnedMeshRenderer renderer, Animator source, SkinConfig config, ICharacterSkinMeshConfig charConfig = null, object extraData = null, Transform ownArmature = null);

		public event AddingComponentesExtrasHandler adding;

		public event AddingComponentesExtrasHandler onAdd;

		public event AddingComponentesExtrasHandler added;

		public void AddComponentesExtras(SkinnedMeshRenderer renderer, Animator source, SkinConfig config, ICharacterSkinMeshConfig charConfig = null, object extraData = null, Transform ownArmature = null)
		{
			this.adding?.Invoke(renderer, source, config, charConfig, extraData, ownArmature);
			bool flag = (charConfig == null && config.recalculadores.Count > 0) || (config.recalculadores.Count > 0 && charConfig?.recalculaNormales == true);
			bool flag2 = !config.forceNoNormalRecalculation;
			if (config.canBeBakedIntoACollider || flag || flag2)
			{
				if (ownArmature != null)
				{
					bool flag3;
					ISkeletonGeneral componentNotNull = ownArmature.GetComponentNotNull<ISkeletonGeneral, Skeleton>(out flag3);
					if (flag3)
					{
						((Skeleton)componentNotNull).prefabLayout = renderer.gameObject;
					}
				}
				renderer.GetComponentNotNull<BaseWorkingMeshSemiWritable, SkinnedWorkingMesh>();
				renderer.GetComponentNotNull<WorkingMeshUpdater>();
				renderer.GetComponentNotNull<MeshSkeleton>();
				renderer.GetComponentNotNull<ShapeKeysWeightsGetter>();
				if (flag)
				{
					AddRecalculadoresLegacy(renderer, config.recalculadores);
				}
				if (flag2)
				{
					AddFullMeshRecalculadores(renderer);
				}
			}
			if (!config.canTriangleSurfaceAttachment)
			{
				renderer.GetComponentNotNull<ISkinIgnoreAttachments, SkinIgnoreAttachments>();
			}
			this.onAdd?.Invoke(renderer, source, config, charConfig, extraData, ownArmature);
			this.added?.Invoke(renderer, source, config, charConfig, extraData, ownArmature);
		}

		public static void AddRecalculadoresLegacy(SkinnedMeshRenderer renderer, List<NormalRecalculadorBoneMap.Tipo> recalculadores)
		{
			NormalRecalculadorBoneMap.AñadirRecalculadoresV2(renderer, recalculadores);
		}

		public static void AddFullMeshRecalculadores(SkinnedMeshRenderer renderer)
		{
			NormalRecalculadorBoneMap.AñadirFullMeshRecalculadores(renderer);
		}
	}
}
