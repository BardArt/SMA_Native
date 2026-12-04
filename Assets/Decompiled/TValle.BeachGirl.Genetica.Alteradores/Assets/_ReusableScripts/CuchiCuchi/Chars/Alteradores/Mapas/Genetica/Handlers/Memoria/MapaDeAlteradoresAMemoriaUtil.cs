using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.Memorias.JsonMemorias;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.Handlers.Memoria
{
	public static class MapaDeAlteradoresAMemoriaUtil
	{
		public const string ModsDataKEy = "Mods";

		public static bool IsValid(IJsonMemoryNode memoria)
		{
			if (memoria == null)
			{
				return false;
			}
			if (memoria.children.Count <= 0)
			{
				return memoria.data.Count > 0;
			}
			return true;
		}

		public static void ANode(IJsonMemoryNode result, MapaDeValoresDeAlteradoresBase mapa)
		{
			if (mapa == null)
			{
				throw new ArgumentNullException("mapa", "mapa null reference.");
			}
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			try
			{
				foreach (ModificadoresDeAlterador item in mapa.ObtenerAlteradorModificadores())
				{
					IJsonMemoryNode node = (IJsonMemoryNode)result.FindChildNotNull(item.alteradorName);
					node.AddData("Index", item.index);
					node.AddData("Symetria", item.symetria);
					node.AddData("Volatil", item.volatil);
					node.AddData("Sensible", item.sensible);
					node.AddData("IndexCount", item.indexCount);
					node.AddData("IndexMaxCount", item.indexMaxCount);
					node.AddData("Mods", item.modificadores);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		private static bool AlteradorMemoriaEsValido(IJsonMemoryNode alterMemo)
		{
			if (alterMemo.data.ContainsKey("Index"))
			{
				return alterMemo.data.ContainsKey("Mods");
			}
			return false;
		}

		public static void AMapa(MapaDeValoresDeAlteradoresBase result, IJsonMemoryNode memoria)
		{
			if (memoria == null)
			{
				throw new ArgumentNullException("memoria", "memoria null reference.");
			}
			if (result == null)
			{
				throw new ArgumentNullException("result", "result null reference.");
			}
			List<ModificadoresDeAlterador> list = new List<ModificadoresDeAlterador>(memoria.children.Count);
			try
			{
				foreach (IJsonMemoryNode child in memoria.children)
				{
					if (AlteradorMemoriaEsValido(child))
					{
						ModificadoresDeAlterador modificadoresDeAlterador = new ModificadoresDeAlterador();
						modificadoresDeAlterador.alteradorName = child.nodeID;
						if (child.TryFindDataInt("Index", out var value))
						{
							modificadoresDeAlterador.index = value;
						}
						if (child.TryFindDataFloat("Symetria", out var value2))
						{
							modificadoresDeAlterador.symetria = value2;
						}
						modificadoresDeAlterador.volatil = child.FindDataBool("Volatil", defaultValue: false);
						modificadoresDeAlterador.sensible = child.FindDataBool("Sensible", defaultValue: false);
						modificadoresDeAlterador.indexCount = child.FindDataInt("IndexCount", 0);
						modificadoresDeAlterador.indexMaxCount = child.FindDataInt("IndexMaxCount", 0);
						if (((ISerializedDataContainer)child).TryFindDataArrayEmpty<float>("Mods", out float[] value3))
						{
							modificadoresDeAlterador.modificadores = value3;
						}
						else
						{
							modificadoresDeAlterador.modificadores = new float[0];
						}
						list.Add(modificadoresDeAlterador);
					}
				}
				result.ReemplazarAlteradorModificadores(list);
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
	}
}
