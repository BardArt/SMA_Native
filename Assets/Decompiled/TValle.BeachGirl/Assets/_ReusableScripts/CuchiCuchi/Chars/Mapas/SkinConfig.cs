using System;
using System.Collections.Generic;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.Skinning;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.WorkingMeshCalcules.Semis.Abstracts;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Runtime.Skins;
using Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.WorkingMeshCalcules;
using Assets.TValle.MeshCalcules.TUpdaters.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Scriptables;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;
using UnityEngine.Rendering;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Mapas
{
	[Serializable]
	public class SkinConfig
	{
		public bool clonarMateriales;

		public bool usarTessellation;

		public bool usarVertExmotion;

		public bool usarVertExmotionVB = true;

		public bool canBeBakedIntoACollider;

		public bool canTriangleSurfaceAttachment = true;

		[StringSelector(typeof(MapaSingletonDeMainSkins), "fieldsEditor")]
		public List<string> copiaShapesDe = new List<string>();

		[StringSelector(typeof(MapaSingletonDeMaleMainSkins), "fieldsEditor")]
		public List<string> copiaShapesDeMale = new List<string>();

		public bool forceNoNormalRecalculation;

		[CoolArrayItem]
		public List<NormalRecalculadorBoneMap.Tipo> recalculadores = new List<NormalRecalculadorBoneMap.Tipo>();

		public static SkinConfig nothing => new SkinConfig
		{
			clonarMateriales = false,
			copiaShapesDe = new List<string>(),
			copiaShapesDeMale = new List<string>(),
			recalculadores = new List<NormalRecalculadorBoneMap.Tipo>(),
			usarTessellation = false,
			canBeBakedIntoACollider = false,
			usarVertExmotion = false,
			canTriangleSurfaceAttachment = false,
			forceNoNormalRecalculation = true
		};

		public static void AñadirComponentesExtras(SkinnedMeshRenderer renderer, Animator source, SkinConfig config, ICharacterSkinMeshConfig charConfig = null, object extraData = null, Transform ownArmature = null)
		{
			Singleton<ConfiguradorDeSkins>.instance.AddComponentesExtras(renderer, source, config, charConfig, extraData, ownArmature);
			if ((charConfig == null && config.usarTessellation) || (config.usarTessellation && charConfig?.arreglaNormalesMagnitud == true))
			{
				if (GraphicsSettings.defaultRenderPipeline == null)
				{
					renderer.GetComponentNotNull<BaseWorkingMeshSemiWritable, SkinnedWorkingMesh>();
					renderer.GetComponentNotNull<WorkingMeshUpdater>();
					renderer.GetComponentNotNull<MeshSkeleton>();
					renderer.GetComponentNotNull<ShapeKeysWeightsGetter>();
					AddNormalsFixerV2Updater(AddNormalsFixerV2(renderer));
				}
				else
				{
					Debug.LogWarning("no es necesario arreglar normales magnitud en con renderPipelineAsset", renderer);
				}
			}
			if ((charConfig == null && config.copiaShapesDe.Count > 0) || (config.copiaShapesDe.Count > 0 && charConfig?.copiaShapeKeys == true))
			{
				AddCopiadores(renderer, source, config.copiaShapesDe);
			}
			if ((charConfig == null && config.copiaShapesDeMale.Count > 0) || (config.copiaShapesDeMale.Count > 0 && charConfig?.copiaShapeKeys == true))
			{
				AddCopiadores(renderer, source, config.copiaShapesDeMale);
			}
		}

		public static SkinnerNormalsMagnitudesJobedLite AddNormalsFixerV2(SkinnedMeshRenderer target)
		{
			return target.transform.CreateChild("NormalsMagnitudesFixer").GetComponentNotNull<SkinnerNormalsMagnitudesJobedLite>();
		}

		public static SkinnerUpdater AddNormalsFixerV2Updater(SkinnerNormalsMagnitudesJobedLite target)
		{
			return target.GetComponentNotNull<SkinnerUpdater>();
		}

		public static void AddCopiadores(SkinnedMeshRenderer target, Animator source, IList<string> skinSourcesNames)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target", "target null reference.");
			}
			target.RemoveComponents<GenericShapeKeyCopier>();
			if (source == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			foreach (string skinSourcesName in skinSourcesNames)
			{
				AddCopiador(target, source, skinSourcesName);
			}
		}

		private static void AddCopiador(SkinnedMeshRenderer target, Animator source, string skinSourceNames)
		{
			if (source == null)
			{
				throw new ArgumentNullException("anim", "anim null reference.");
			}
			string aName = MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(skinSourceNames);
			Transform transform = source.transform.FindDeepChild(aName);
			if (transform == null)
			{
				transform = source.transform.FindDeepChild(skinSourceNames);
			}
			if (transform == null)
			{
				throw new ArgumentNullException("skinTRans", "skinTRans null reference.");
			}
			SkinnedMeshRenderer component = transform.GetComponent<SkinnedMeshRenderer>();
			if (component == null)
			{
				throw new ArgumentNullException("sourceSkinnedMeshRenderer", "sourceSkinnedMeshRenderer null reference.");
			}
			GenericShapeKeyCopier.Add(target, component);
		}
	}
}
