using System;
using System.Collections.Generic;
using Assets.Base.BeachGirl.Mapas.Materiales.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Adresables.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Chars.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Materiales.Globales
{
	public sealed class ConjuntosDeTexturasParaLabios : Singleton<ConjuntosDeTexturasParaLabios>, IAddressablesPorIndex
	{
		[Serializable]
		public sealed class Pieza : PiezaDeTexturaBase
		{
			[NonSerialized]
			private List<string> m_materialsNames;

			public AssetReference address;

			public override string rendererName => MapaSingleton<MapaSingletonDeMainSkins>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeMainSkins>.instance.body);

			public override List<string> materialsNames
			{
				get
				{
					if (m_materialsNames == null)
					{
						m_materialsNames = new List<string> { MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.ObtenerValorDeField(MapaSingleton<MapaSingletonDeFemaleMateriales>.instance.labios) };
					}
					return m_materialsNames;
				}
			}

			public override AssetReference Address => address;
		}

		[Header("No modificar orden de items ni removerlos")]
		[SerializeField]
		[CoolArrayItem(reorderable = false, removable = false)]
		private List<Pieza> m_conjuntos = new List<Pieza>();

		public int Count => m_conjuntos.Count;

		AssetReference IAddressablesPorIndex.Obtener(int index)
		{
			if (!m_conjuntos.ContieneIndex(index))
			{
				throw new InvalidOperationException();
			}
			return m_conjuntos[index].address;
		}

		[Obsolete("", true)]
		public int ObtenerCurrentIndex(Animator anim)
		{
			throw new NotSupportedException();
		}

		public void Load(int conjuntoIndex, Animator anim, Texture textura, IList<int> fields, ICollection<string> ignorarMateriales = null)
		{
			if (!m_conjuntos.ContieneIndex(conjuntoIndex))
			{
				throw new InvalidOperationException();
			}
			m_conjuntos[conjuntoIndex].Load(anim, textura, fields, ignorarMateriales);
		}

		protected override void InitData(bool esEditorTime)
		{
			if (!esEditorTime)
			{
				_ = Application.isEditor;
			}
		}
	}
}
