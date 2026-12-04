using System;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Mapas
{
	[CreateAssetMenu(fileName = "CharactersPrefabsGetter", menuName = "Objetos/Characters Prefabs Getter")]
	public sealed class CharactersPrefabsGetter : MapaSingleton<CharactersPrefabsGetter>
	{
		[SerializeField]
		private GameObject m_femaleCharacterDefault;

		[SerializeField]
		private GameObject m_maleCharacterDefault;

		[SerializeField]
		private GameObject m_cameraRig;

		public GameObject femaleCharacterDefault => m_femaleCharacterDefault;

		public GameObject maleCharacterDefault => m_maleCharacterDefault;

		public GameObject cameraRig => m_cameraRig;

		protected override void OnJuegoLanzado()
		{
			if (m_maleCharacterDefault == null)
			{
				throw new ArgumentNullException("m_maleCharacterDefault", "m_maleCharacterDefault null reference.");
			}
			if (m_femaleCharacterDefault == null)
			{
				throw new ArgumentNullException("m_femaleCharacterDefault", "m_femaleCharacterDefault null reference.");
			}
			if (m_cameraRig == null)
			{
				throw new ArgumentNullException("m_cameraRig", "m_cameraRig null reference.");
			}
		}
	}
}
