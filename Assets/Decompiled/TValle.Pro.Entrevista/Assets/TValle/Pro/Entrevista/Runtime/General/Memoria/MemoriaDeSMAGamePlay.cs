using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.Globales;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.Memoria
{
	[MemoriaFunctions]
	public static class MemoriaDeSMAGamePlay
	{
		public static int GetCurrentOfficeLvl()
		{
			return GetCurrentOfficeLvl(GlobalSingletonV2<MemoriaJson>.instance);
		}

		public static void SetCurrentOfficeLvl(int officeLvl)
		{
			SetCurrentOfficeLvl(GlobalSingletonV2<MemoriaJson>.instance, officeLvl);
		}

		public static int GetCurrentOfficeLvl(IMemoria memoria)
		{
			return memoria.root.FindDataInt("OfficeLvl", 0);
		}

		public static void SetCurrentOfficeLvl(IMemoria memoria, int officeLvl)
		{
			memoria.root.AddData("OfficeLvl", officeLvl);
		}

		public static void GetNombres(IMemoria memoria, string npcID, out string nombre, out string apellido, out string nombreCompleto)
		{
			MemoriaDeNpc.GetNombres(memoria, npcID, out nombre, out apellido, out nombreCompleto);
		}
	}
}
