using System.Collections.Generic;
using UnityEngine;

namespace Assets.Base.BeachGirl.Mapas.Runtime
{
	[CreateAssetMenu(fileName = "MapaSingletonDeMaleGuiasToTrianglesBody", menuName = "Objetos/Characters/Mapa Singleton De Male Guias To Triangles para Body")]
	public class MapaSingletonDeMaleGuiasToTrianglesBody : MapaSingletonDeMaleGuiasBase<MapaSingletonDeMaleGuiasToTrianglesBody>
	{
		public string GuiaInterHoldPenisPulgar = "Guia_Inter_HoldPenis_Pulgar";

		public string GuiaInterHoldPenisIndice = "Guia_Inter_HoldPenis_Indice";

		public string GuiaInterHoldPenisHand = "Guia_Inter_HoldPenis_Hand";

		protected override void OnJuegoLanzadoValoresUnicos()
		{
		}

		protected override void LoadValores(List<string> valores, List<string> fields)
		{
			valores.Add(GuiaInterHoldPenisPulgar);
			fields.Add("GuiaInterHoldPenisPulgar");
			valores.Add(GuiaInterHoldPenisIndice);
			fields.Add("GuiaInterHoldPenisIndice");
			valores.Add(GuiaInterHoldPenisHand);
			fields.Add("GuiaInterHoldPenisHand");
		}
	}
}
