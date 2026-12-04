using System;
using Assets._ReusableScripts.CuchiCuchi.AI;

namespace Assets._ReusableScripts.CuchiCuchi
{
	public interface IDiscursosDePersonalidad
	{
		string ObtenerValorMaximo(ReaccionHumana reacc);

		string ObtenerCercaDelValorMaximo(ReaccionHumana reacc);

		string Obtener(ReaccionHumana reacc, float nivel);

		[Obsolete]
		string Obtener(ReaccionHumana reacc, EstimuloTipo tipo1, EstimuloTipo2 tipo2, PartesHumanasParaAi parte);

		string ObtenerEnSpot(ReaccionHumana reacc, float nivel);

		[Obsolete]
		bool Contiene(ReaccionHumana reacc, EstimuloTipo tipo1, EstimuloTipo2 tipo2, PartesHumanasParaAi parte);
	}
}
