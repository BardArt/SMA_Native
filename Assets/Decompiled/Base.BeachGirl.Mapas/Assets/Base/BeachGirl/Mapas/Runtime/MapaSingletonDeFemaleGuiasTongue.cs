using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Runtime
{
	[CreateAssetMenu(fileName = "MapaSingletonDeFemaleGuiasTongue", menuName = "Objetos/Characters/Mapa Singleton De Female Guias para Tongue")]
	public class MapaSingletonDeFemaleGuiasTongue : MapaSingletonDeFemaleGuiasBase<MapaSingletonDeFemaleGuiasTongue>
	{
		[Serializable]
		public class GuiasSlaves : GuiasSlavesBase
		{
			[StringSelector(typeof(MapaSingletonDeFemaleGuiasBody), "fieldsEditor")]
			[SerializeField]
			private string m_master;

			[StringSelector(typeof(MapaSingletonDeFemaleBones), "fieldNamesEditor")]
			[SerializeField]
			private List<string> m_slaves = new List<string>();

			public override string master => m_master;

			public override IReadOnlyList<string> slaves => m_slaves;
		}

		public string Tongue = "Tongue_Guia.Center";

		public string Tongue_001 = "Tongue_Guia.Center.001";

		public string Tongue_002 = "Tongue_Guia.Center.002";

		public string Tongue_L = "Tongue_Guia.L";

		public string Tongue_R = "Tongue_Guia.R";

		public string Tongue_001_L = "Tongue_Guia.L.001";

		public string Tongue_001_R = "Tongue_Guia.R.001";

		public string Tongue_002_L = "Tongue_Guia.L.002";

		public string Tongue_002_R = "Tongue_Guia.R.002";

		[SerializeField]
		private List<GuiasSlaves> m_slavesBonesConMaestro = new List<GuiasSlaves>();

		public override IReadOnlyList<GuiasSlavesBase> slavesBonesConMaestro => m_slavesBonesConMaestro;

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}

		protected override void LoadValores(List<string> valores, List<string> fields)
		{
			valores.Add(Tongue);
			fields.Add("Tongue");
			valores.Add(Tongue_001);
			fields.Add("Tongue_001");
			valores.Add(Tongue_002);
			fields.Add("Tongue_002");
			valores.Add(Tongue_L);
			fields.Add("Tongue_L");
			valores.Add(Tongue_R);
			fields.Add("Tongue_R");
			valores.Add(Tongue_001_L);
			fields.Add("Tongue_001_L");
			valores.Add(Tongue_001_R);
			fields.Add("Tongue_001_R");
			valores.Add(Tongue_002_L);
			fields.Add("Tongue_002_L");
			valores.Add(Tongue_002_R);
			fields.Add("Tongue_002_R");
		}
	}
}
