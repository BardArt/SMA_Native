using System;
using Assets._ReusableScripts.CuchiCuchi.Skins;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Ropa
{
	[Obsolete]
	public class RopaBraLoader : CustomUpdatedMonobehaviourBase
	{
		[Tooltip("solo carga este gameobject")]
		public GameObject setPrefab;

		[ReadOnlyUI]
		public Skin añadido;

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
		}
	}
}
