using System;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Materiales.Runtime
{
	[CreateAssetMenu(fileName = "MapaDeMaterialFields", menuName = "Objetos/Materiales/Mapa De Material Fields")]
	public class MapaDeMaterialFields : ScriptableObject
	{
		[Obsolete]
		public MaterialFields<string> materialFieldsNames = new MaterialFields<string>();

		public MaterialFieldsDeLayer<string> noLayered = new MaterialFieldsDeLayer<string>();

		public MaterialFieldsDeLayer<string> layer1 = new MaterialFieldsDeLayer<string>();

		public MaterialFieldsDeLayer<string> layer2 = new MaterialFieldsDeLayer<string>();

		public MaterialFieldsDeLayer<string> layer3 = new MaterialFieldsDeLayer<string>();

		public MaterialFieldsDeLayer<string> layer4 = new MaterialFieldsDeLayer<string>();

		public MaterialFieldsDeTessellation<string> tessellation = new MaterialFieldsDeTessellation<string>();
	}
}
