using System;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets._ReusableScripts.CuchiCuchi;
using UnityEngine;

namespace Assets.TValle.BeachGirl.Runtime.Characteres
{
	[RequireComponent(typeof(Character))]
	public sealed class PersonajeEnEscena : SceneCharacter
	{
		private Character m_Character;

		public override Guid ID => m_Character.ID_Unico;

		public override string stringID => m_Character.ID_UnicoString;

		public override bool isLoaded => m_Character.loaded;

		public override string fullName => m_Character.nombreCompleto;

		private void Awake()
		{
			m_Character = GetComponent<Character>();
		}

		public override void Teleport(Vector3 position, Quaternion rotation)
		{
			m_Character.SetPositionAndRotation(position, rotation);
		}
	}
}
