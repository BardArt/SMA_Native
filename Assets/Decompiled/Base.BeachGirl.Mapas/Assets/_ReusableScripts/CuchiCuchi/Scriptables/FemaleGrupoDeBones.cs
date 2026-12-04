using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[Serializable]
	public class FemaleGrupoDeBones : GrupoDeBonesBase
	{
		[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesNamesEditor")]
		public string root;

		[StringSelector(typeof(MapaSingletonDeFemaleBones), "bonesGroupNamesEditor")]
		[SerializeField]
		private string name;

		protected override string Name => name;
	}
}
