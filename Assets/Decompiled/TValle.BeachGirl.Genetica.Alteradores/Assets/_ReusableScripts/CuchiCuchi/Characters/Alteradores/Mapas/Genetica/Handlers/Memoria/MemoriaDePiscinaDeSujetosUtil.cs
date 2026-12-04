using System.Collections.Generic;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica.Handlers.Memoria
{
	[MemoriaFunctions]
	public static class MemoriaDePiscinaDeSujetosUtil
	{
		public static void LeerIDs(string rutaDeIDs, string PiscinaID, IList<string> ids)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = rutaDeIDs + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> datum in jsonMemoryNode.data)
			{
				ids.Add(datum.Key);
			}
		}

		public static void EscribirIDs<TSujetoIdentificable>(string rutaDeIDs, string PiscinaID, IReadOnlyList<TSujetoIdentificable> sujetos) where TSujetoIdentificable : ISujetoIdentificable
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = rutaDeIDs + PiscinaID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.EscribirDeep(nodeRuta);
			foreach (TSujetoIdentificable sujeto in sujetos)
			{
				jsonMemoryNode.AddData(sujeto.sujetoID.ToString(), "Key es ID de sujeto Apariencia");
			}
		}

		public static void BorrarIDs(string rutaDeIDs, string PiscinaID)
		{
			if (!SingletonV2<MemoriaJson>.IsInScene)
			{
				SingletonV2<MemoriaJson>.TryIniciar();
			}
			string nodeRuta = rutaDeIDs + PiscinaID;
			GlobalSingletonV2<MemoriaJson>.instance.RemoverDeep(nodeRuta);
		}
	}
}
