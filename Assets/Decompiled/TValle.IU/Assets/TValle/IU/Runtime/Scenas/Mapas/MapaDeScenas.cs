using System;
using System.Collections.Generic;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Assets.TValle.IU.Runtime.Scenas.Mapas
{
	[CreateAssetMenu(fileName = "MapaDeScenas", menuName = "Objetos/Scenas/MapaDeScenas")]
	public class MapaDeScenas : AplicableScriptable
	{
		[Serializable]
		public class Scena : GlobalUserData
		{
			[Header("Se puede usar address o scene object")]
			public AssetReference address;

			[SerializeField]
			private UnityEngine.Object m_sceneObject;

			[ReadOnlyUI]
			[SerializeField]
			private bool m_sceneInBuild;

			[ReadOnlyUI]
			[SerializeField]
			private int m_sceneIndex = -1;

			[ReadOnlyUI]
			[SerializeField]
			private string m_scenePath;

			[Obsolete("", true)]
			public override int id
			{
				get
				{
					throw new NotImplementedException();
				}
			}

			protected override void OnInit()
			{
				if (string.IsNullOrEmpty(address?.AssetGUID) && !m_sceneInBuild && m_sceneInBuild && m_sceneIndex < 0 && string.IsNullOrEmpty(m_scenePath))
				{
					throw new ArgumentNullException("scene", "scene null reference.");
				}
			}

			protected override void OnInitiatedID()
			{
			}

			protected override bool OnIsPostInitValid()
			{
				return true;
			}

			protected override bool OnIsPreInitValid()
			{
				if (string.IsNullOrEmpty(address?.AssetGUID) && (!m_sceneInBuild || m_sceneIndex < 0))
				{
					return !string.IsNullOrEmpty(m_scenePath);
				}
				return true;
			}

			internal void OnValidate()
			{
				_ = m_sceneObject != null;
			}
		}

		[SerializeField]
		private List<Scena> m_scenas = new List<Scena>();

		public IReadOnlyList<Scena> scenas => m_scenas;

		private void OnValidate()
		{
			for (int i = 0; i < m_scenas.Count; i++)
			{
				m_scenas[i]?.OnValidate();
			}
		}
	}
}
