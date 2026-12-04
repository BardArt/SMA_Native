using System;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Scriptables
{
	[Serializable]
	public class GrupoDeBones : GrupoDeBonesBase
	{
		public string root;

		[SerializeField]
		private string name;

		protected override string Name => name;
	}
}
