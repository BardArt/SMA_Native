using System;
using System.Collections.Generic;
using System.Linq;
using Assets.MeshCalcules.ImplementacionLayer.LocalSkining_NormalRecalcules;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.LocalSkining;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.LocalSkining_NormalRecalcules;
using Assets.Scripts.MeshCalcules.ImplementacionLayer.RecalculeNormals;
using Assets.TValle.MeshCalcules.BeachGirl.Runtime;
using Assets.TValle.MeshCalcules.BeachGirl.Runtime.MeshCalcules;
using Assets.TValle.MeshCalcules.Runtime.ImplementacionLayer.RecalculeNormals;
using Assets.TValle.MeshCalcules.TUpdaters.Runtime;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[CreateAssetMenu(fileName = "NormalRecalculadorBoneMap", menuName = "Objetos/Characters/Normal Recalculador Bone Map")]
	public class NormalRecalculadorBoneMap : MapaSingleton<NormalRecalculadorBoneMap>
	{
		[Serializable]
		public class Info
		{
			public Tipo tipo;

			public InfoParametros parametrosV2 = new InfoParametros();
		}

		[Serializable]
		public class InfoParametros
		{
			[Header("hace modificaciones en el mesh SOLO si las matrices de los bones especificos cambiaron")]
			public bool soloSiMatrixCambiaron = true;

			[Header("hace modificaciones en el mesh SOLO si es visible")]
			public bool soloSiEsVisible = true;

			[Header("Buscar config")]
			public bool buscarSemiPadreEnComun;

			public bool buscarPadreEnComun;

			[Header("Parent config")]
			[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
			public string padreEnComunBone = string.Empty;

			[Header("SemiParents config")]
			public BoneParametros semiparent = new BoneParametros();

			[Header("vertexGroups Config config")]
			public VertexGroupParametros[] vertexGroups;

			[Header("Extra config: Offset Weights With Scale")]
			public NormalOffsetWeightsWithScale offsetWeightsWithScale = new NormalOffsetWeightsWithScale();
		}

		[Serializable]
		public class NormalOffsetWeightsWithScale
		{
			public bool usar;

			public float weight = 1f;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
			public string scalerBone;

			public NormalOffsetWeightsPorScale.Config config = new NormalOffsetWeightsPorScale.Config();
		}

		[Serializable]
		public class BoneParametros : BoneParametrosBase<VertexGroupNormalChanger.ConfigDeBone>
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
			private string m_bone;

			[SerializeField]
			private VertexGroupNormalChanger.ConfigDeBone m_config = new VertexGroupNormalChanger.ConfigDeBone();

			public override VertexGroupNormalChanger.ConfigDeBone config => m_config;

			public override string name => m_bone;
		}

		[Serializable]
		public class VertexGroupParametros : BoneParametrosBase<VertexGroupNormalChanger.ConfigDeUserBone>
		{
			[SerializeField]
			[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
			private string m_vertexGroup;

			[SerializeField]
			private VertexGroupNormalChanger.ConfigDeUserBone m_config = new VertexGroupNormalChanger.ConfigDeUserBone();

			public override VertexGroupNormalChanger.ConfigDeUserBone config => m_config;

			public override string name => m_vertexGroup;
		}

		public abstract class BoneParametrosBase<T> where T : VertexGroupNormalChanger.ConfigDeBone
		{
			public abstract string name { get; }

			public abstract T config { get; }
		}

		public enum Tipo
		{
			None,
			senoR,
			senoL,
			anusApertureR,
			anusApertureL,
			nalgaR,
			nalgaL
		}

		public static readonly List<string> customNormalsVGIgnoreV3 = new string[2] { "DEF_PechoBase.R", "DEF_PechoBase.L" }.ToList();

		public static readonly List<MeshNormalRecalculatorHybrid.IgnorarVgMaskingNames> customNormalsVGIgnoreInterceptingV3 = new List<MeshNormalRecalculatorHybrid.IgnorarVgMaskingNames>();

		public static readonly List<MeshNormalRecalculatorHybrid.IgnorarVgMaskingNames> calculedNormalsVGIgnoreInterceptingV3 = new List<MeshNormalRecalculatorHybrid.IgnorarVgMaskingNames>
		{
			new MeshNormalRecalculatorHybrid.IgnorarVgMaskingNames
			{
				mains = new string[1] { "CC_Base_UpperarmTwist01.R" },
				mask = new string[0]
			},
			new MeshNormalRecalculatorHybrid.IgnorarVgMaskingNames
			{
				mains = new string[1] { "CC_Base_UpperarmTwist01.L" },
				mask = new string[0]
			}
		};

		public static readonly List<MeshNormalRecalculatorHybrid.IgnorarVgNames> calculedNormalsVGIgnoreManyV3 = new List<MeshNormalRecalculatorHybrid.IgnorarVgNames>
		{
			new MeshNormalRecalculatorHybrid.IgnorarVgNames
			{
				mains = new string[26]
				{
					"CC_Base_Head", "CC_Base_JawRoot", "Labio_Up_DEF.R", "Labio_Up_DEF.L", "Labio_Down_DEF.L", "Labio_Down_DEF.R", "Labio_Up_DEF.L.001", "Labio_Up_DEF.R.001", "Labio_Down_DEF.L.001", "Labio_Down_DEF.R.001",
					"Labio_Up_Out_DEF.R", "Labio_Up_Out_DEF.L", "Labio_Down_Out_DEF.R", "Labio_Down_Out_DEF.L", "Labio_Up_Out_DEF.Center", "Labio_Down_Out_DEF.Center", "Labio_Out_DEF.L", "Labio_Out_DEF.R", "TValle_NarizSkin_DEF_SCALER", "TValle_NarizSkin_DEF_STRETCHED",
					"DEF_SkinOjoCara.L", "DEF_SkinOjoCara.R", "DEF_SkinOjoParpado_Inf.L", "DEF_SkinOjoParpado_Inf.R", "DEF_SkinOjoParpado_Sup.L", "DEF_SkinOjoParpado_Sup.R"
				}
			},
			new MeshNormalRecalculatorHybrid.IgnorarVgNames
			{
				mains = new string[2] { "CC_Base_UpperarmTwist02.R", "CC_Base_UpperarmTwist02.L" }
			}
		};

		public static readonly List<string> calculedNormalsVGExagerate = new string[0].ToList();

		private DiccionaryEnum<Tipo, Info> m_dic;

		public List<Info> items = new List<Info>();

		private void InitDicc()
		{
			if (m_dic != null && m_dic.Count == items.Count)
			{
				return;
			}
			m_dic = new DiccionaryEnum<Tipo, Info>((Tipo i) => (int)i);
			for (int num = items.Count - 1; num >= 0; num--)
			{
				Info info = items[num];
				if (m_dic.TryGetValue(info.tipo, out var _))
				{
					Debug.LogWarning("tipo de normal recalculator repetido, " + info.tipo, this);
					items.RemoveAt(num);
				}
				else
				{
					m_dic.Add(info.tipo, info);
				}
			}
		}

		public InfoParametros GetInfoV2(Tipo tipo)
		{
			InitDicc();
			if (m_dic.TryGetValue(tipo, out var value))
			{
				return value.parametrosV2;
			}
			return null;
		}

		public List<InfoParametros> GetInfosV2(IList<Tipo> tipos)
		{
			List<InfoParametros> list = new List<InfoParametros>();
			foreach (Tipo tipo in tipos)
			{
				InfoParametros infoV = GetInfoV2(tipo);
				if (infoV != null)
				{
					list.Add(infoV);
				}
			}
			return list;
		}

		public static void AñadirRecalculadoresV2(SkinnedMeshRenderer renderer, List<Tipo> recalculadores)
		{
			ClearRecalculatorsV2(renderer);
			if (recalculadores != null && recalculadores.Count > 0)
			{
				List<InfoParametros> infosV = MapaSingleton<NormalRecalculadorBoneMap>.instance.GetInfosV2(recalculadores);
				AddNormalsRecalculators(renderer, infosV);
			}
		}

		public static void AñadirFullMeshRecalculadores(SkinnedMeshRenderer renderer)
		{
			if (renderer == null)
			{
				throw new ArgumentNullException("skrendererin", "renderer null reference.");
			}
			ClearFullMeshRecalculators(renderer);
			Transform transform = renderer.transform.CreateChild("FullMeshNormalRecalculator");
			MeshNormalRecalculatorHybrid meshNormalRecalculatorHybrid = transform.gameObject.AddComponent<MeshNormalRecalculatorHybrid>();
			meshNormalRecalculatorHybrid.customNormalsVGIgnoreV3 = customNormalsVGIgnoreV3;
			meshNormalRecalculatorHybrid.customNormalsVGIgnoreInterceptingV3 = customNormalsVGIgnoreInterceptingV3;
			meshNormalRecalculatorHybrid.calculedNormalsVGIgnoreInterceptingV3 = calculedNormalsVGIgnoreInterceptingV3;
			meshNormalRecalculatorHybrid.calculedNormalsVGIgnoreManyV3 = calculedNormalsVGIgnoreManyV3;
			meshNormalRecalculatorHybrid.calculedNormalsVGExagerate = calculedNormalsVGExagerate;
			transform.gameObject.AddComponent<MeshNormalRecalculatorUpdater>();
			renderer.gameObject.AddComponent<NormalRecalculateModeChanger>();
		}

		public static void AddNormalsRecalculators(SkinnedMeshRenderer skin, IList<InfoParametros> infos)
		{
			if (skin == null)
			{
				throw new ArgumentNullException("skin", "skin null reference.");
			}
			foreach (InfoParametros info in infos)
			{
				AddNormalsRecalculator(skin, info);
			}
		}

		public static void AddNormalsRecalculator(SkinnedMeshRenderer skin, InfoParametros info)
		{
			string text = string.Empty;
			VertexGroupParametros[] vertexGroups = info.vertexGroups;
			foreach (VertexGroupParametros vertexGroupParametros in vertexGroups)
			{
				text = text + vertexGroupParametros.name + "_";
			}
			Transform transform = skin.transform.CreateChild(text);
			MapaSingletonDeFemaleBones mapa = MapaSingleton<MapaSingletonDeFemaleBones>.instance;
			string padreEnComunBone = mapa.ObtenerNombreDeHueso(info.padreEnComunBone);
			string semiPadreEnComunBone = mapa.ObtenerNombreDeHueso(info.semiparent.name);
			List<string> vertexGroups2 = info.vertexGroups.Select((VertexGroupParametros vgf) => mapa.ObtenerNombreDeHueso(vgf.name)).ToList();
			VertexGroupSkinner vertexGroupSkinner = transform.gameObject.AddComponent<VertexGroupSkinner>();
			vertexGroupSkinner.vertexGroups = vertexGroups2;
			vertexGroupSkinner.semiPadreEnComunBone = semiPadreEnComunBone;
			vertexGroupSkinner.padreEnComunBone = padreEnComunBone;
			vertexGroupSkinner.buscarSemiPadreEnComun = info.buscarPadreEnComun;
			vertexGroupSkinner.buscarPadreEnComun = info.buscarPadreEnComun;
			transform.gameObject.AddComponent<VertexGroupNormalRecalculator>().vertexGroups = vertexGroups2;
			transform.gameObject.AddComponent<NormalRecalculatorLayoutProductor>();
			VertexGroupNormalChanger vertexGroupNormalChanger = transform.gameObject.AddComponent<VertexGroupNormalChanger>();
			vertexGroupNormalChanger.soloSiMatrixCambiaron = info.soloSiMatrixCambiaron;
			vertexGroupNormalChanger.soloSiEsVisible = info.soloSiEsVisible;
			vertexGroupNormalChanger.semiBoneConfig = info.semiparent.config;
			vertexGroupNormalChanger.UserBonesConfig = info.vertexGroups.Select((VertexGroupParametros c) => c.config).ToArray();
			transform.gameObject.AddComponent<VertexGroupNormalChangerUpdater>();
			if (info.offsetWeightsWithScale.usar)
			{
				NormalOffsetWeightsPorScale normalOffsetWeightsPorScale = transform.gameObject.AddComponent<NormalOffsetWeightsPorScale>();
				normalOffsetWeightsPorScale.weight = info.offsetWeightsWithScale.weight;
				normalOffsetWeightsPorScale.scalerBone = mapa.ObtenerNombreDeHueso(info.offsetWeightsWithScale.scalerBone);
				normalOffsetWeightsPorScale.config = info.offsetWeightsWithScale.config;
			}
		}

		public static void ClearRecalculatorsV2(SkinnedMeshRenderer skin)
		{
			List<GameObject> list = new List<GameObject>();
			VertexGroupNormalChanger[] componentsInChildren = skin.GetComponentsInChildren<VertexGroupNormalChanger>();
			list.AddRange(componentsInChildren.Select((VertexGroupNormalChanger t) => t.gameObject));
			foreach (GameObject item in list)
			{
				if (skin.gameObject == item)
				{
					Debug.LogError("No se puede borrar recalculador en :" + item.name + ", recalculadores NO pueden estar en el skin", item);
				}
				else if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(item);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(item);
				}
			}
		}

		public static void ClearFullMeshRecalculators(SkinnedMeshRenderer skin)
		{
			List<GameObject> list = new List<GameObject>();
			MeshNormalRecalculatorHybrid[] componentsInChildren = skin.GetComponentsInChildren<MeshNormalRecalculatorHybrid>();
			list.AddRange(componentsInChildren.Select((MeshNormalRecalculatorHybrid t) => t.gameObject));
			foreach (GameObject item in list)
			{
				if (skin.gameObject == item)
				{
					Debug.LogError("No se puede borrar recalculador en :" + item.name + ", recalculadores NO pueden estar en el skin", item);
				}
				else if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(item);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(item);
				}
			}
		}

		protected override void OnJuegoLanzado()
		{
		}
	}
}
