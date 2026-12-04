using System;
using System.Collections.Generic;
using System.Linq;
using Assets.TValle.BeachGirl.Genetica.Alteradores.Runtime.Interpretadores;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime.Clases.Conjuntos.Version1;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Interpretadores.Helpers
{
	[Serializable]
	public class RazaData : IRazaInterpretadorHelper
	{
		[Range(0f, 1f)]
		public float african;

		[Range(0f, 1f)]
		public float anime;

		[Range(0f, 1f)]
		public float asian;

		[Range(0f, 1f)]
		public float cau;

		[Range(0f, 1f)]
		public float latina;

		private static bool m_dataHaSidoGenerada;

		private static Dictionary<string, Dictionary<string, ModificadoresDeAlterador>> m_ojosData;

		private static Dictionary<string, Dictionary<string, ModificadoresDeAlterador>> m_caraData;

		private static Dictionary<string, Dictionary<string, ModificadoresDeAlterador>> m_narizData;

		private static Dictionary<string, Dictionary<string, ModificadoresDeAlterador>> m_bocaData;

		private static Dictionary<string, Dictionary<string, ModificadoresDeAlterador>> m_headData;

		private static Dictionary<string, Dictionary<string, ModificadoresDeAlterador>> m_pielData;

		float IRazaInterpretadorHelper.african => african;

		float IRazaInterpretadorHelper.anime => anime;

		float IRazaInterpretadorHelper.asian => asian;

		float IRazaInterpretadorHelper.cau => cau;

		float IRazaInterpretadorHelper.latina => latina;

		public void Generate(HelperDeInterpretadorBase helper)
		{
			GenerateCalculeData();
			MapaDeAlteracionesAparienciaFemeninaBase mapaDeAlteracionesAparienciaFemeninaBase = helper.alteradoresDeAparienciaFemenina.mapaDeValores;
			if (mapaDeAlteracionesAparienciaFemeninaBase == null)
			{
				mapaDeAlteracionesAparienciaFemeninaBase = new MapaDeAlteracionesAparienciaFemeninaIndependiente();
				helper.alteradoresDeAparienciaFemenina.mapaDeValores = mapaDeAlteracionesAparienciaFemeninaBase;
				helper.alteradoresDeAparienciaFemenina.Save();
			}
			mapaDeAlteracionesAparienciaFemeninaBase.PrepareAlteradoresDicc();
			IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc = mapaDeAlteracionesAparienciaFemeninaBase.preparedAlteradoresDicc;
			african = GetScore(preparedAlteradoresDicc, "african");
			anime = GetScore(preparedAlteradoresDicc, "anime");
			asian = GetScore(preparedAlteradoresDicc, "asian");
			cau = GetScore(preparedAlteradoresDicc, "cau");
			latina = GetScore(preparedAlteradoresDicc, "latina");
		}

		private static float GetScore(IReadOnlyDictionary<string, ModificadoresDeAlterador> currentAlteradores, string etnisidad)
		{
			float score = GetScore(currentAlteradores, m_ojosData[etnisidad]);
			float score2 = GetScore(currentAlteradores, m_caraData[etnisidad]);
			float score3 = GetScore(currentAlteradores, m_narizData[etnisidad]);
			float score4 = GetScore(currentAlteradores, m_bocaData[etnisidad]);
			float score5 = GetScore(currentAlteradores, m_headData[etnisidad]);
			float score6 = GetScore(currentAlteradores, m_pielData[etnisidad]);
			float num = 0f;
			if (m_ojosData[etnisidad].Count > 0)
			{
				num += 1f;
			}
			if (m_caraData[etnisidad].Count > 0)
			{
				num += 1f;
			}
			if (m_narizData[etnisidad].Count > 0)
			{
				num += 1f;
			}
			if (m_bocaData[etnisidad].Count > 0)
			{
				num += 1f;
			}
			if (m_headData[etnisidad].Count > 0)
			{
				num += 1f;
			}
			if (m_pielData[etnisidad].Count > 0)
			{
				num += 1f;
			}
			if (num == 0f)
			{
				return 0f;
			}
			return (score + score2 + score3 + score4 + score5 + score6) / num;
		}

		private static float GetScore(IReadOnlyDictionary<string, ModificadoresDeAlterador> currentMods, IReadOnlyDictionary<string, ModificadoresDeAlterador> mapaMods)
		{
			if (mapaMods.Count == 0)
			{
				return 0f;
			}
			float num = 0f;
			foreach (KeyValuePair<string, ModificadoresDeAlterador> mapaMod in mapaMods)
			{
				if (currentMods.TryGetValue(mapaMod.Key, out var value))
				{
					num += value.SimilitudDeModificadores(mapaMod.Value);
				}
			}
			return num / (float)mapaMods.Count;
		}

		private static void GenerateCalculeData()
		{
			if (!m_dataHaSidoGenerada)
			{
				m_ojosData = new Dictionary<string, Dictionary<string, ModificadoresDeAlterador>>();
				m_caraData = new Dictionary<string, Dictionary<string, ModificadoresDeAlterador>>();
				m_narizData = new Dictionary<string, Dictionary<string, ModificadoresDeAlterador>>();
				m_bocaData = new Dictionary<string, Dictionary<string, ModificadoresDeAlterador>>();
				m_headData = new Dictionary<string, Dictionary<string, ModificadoresDeAlterador>>();
				m_pielData = new Dictionary<string, Dictionary<string, ModificadoresDeAlterador>>();
				SujetoMapasFemeninosDefectoGetter instance = MapaSingleton<SujetoMapasFemeninosDefectoGetter>.instance;
				string[] nombres = DiccionarioDeStrings<DiccionarioDeConjuntoEyes1>.nombres;
				string[] nombres2 = DiccionarioDeStrings<DiccionarioDeConjuntoFace1>.nombres;
				string[] nombres3 = DiccionarioDeStrings<DiccionarioDeConjuntoNose1>.nombres;
				string[] nombres4 = DiccionarioDeStrings<DiccionarioDeConjuntoMouth1>.nombres;
				string[] nombres5 = DiccionarioDeStrings<DiccionarioDeConjuntoHead1>.nombres;
				string[] nombres6 = DiccionarioDeStrings<DiccionarioDeConjuntoSkin1>.nombres;
				Dictionary<string, ModificadoresDeAlterador> mapaAlteradores = ((MapaDeAlteracionesAparienciaFemeninaDependiente)instance.african.aparienciaFisicaMapa.@base).propios.ToDictionary((ModificadoresDeAlterador mod) => mod.alteradorName);
				m_ojosData.Add("african", GenerateData(nombres, mapaAlteradores));
				m_caraData.Add("african", GenerateData(nombres2, mapaAlteradores));
				m_narizData.Add("african", GenerateData(nombres3, mapaAlteradores));
				m_bocaData.Add("african", GenerateData(nombres4, mapaAlteradores));
				m_headData.Add("african", GenerateData(nombres5, mapaAlteradores));
				m_pielData.Add("african", GenerateData(nombres6, mapaAlteradores));
				Dictionary<string, ModificadoresDeAlterador> mapaAlteradores2 = ((MapaDeAlteracionesAparienciaFemeninaDependiente)instance.anime.aparienciaFisicaMapa.@base).propios.ToDictionary((ModificadoresDeAlterador mod) => mod.alteradorName);
				m_ojosData.Add("anime", GenerateData(nombres, mapaAlteradores2));
				m_caraData.Add("anime", GenerateData(nombres2, mapaAlteradores2));
				m_narizData.Add("anime", GenerateData(nombres3, mapaAlteradores2));
				m_bocaData.Add("anime", GenerateData(nombres4, mapaAlteradores2));
				m_headData.Add("anime", GenerateData(nombres5, mapaAlteradores2));
				m_pielData.Add("anime", GenerateData(nombres6, mapaAlteradores2));
				Dictionary<string, ModificadoresDeAlterador> mapaAlteradores3 = ((MapaDeAlteracionesAparienciaFemeninaDependiente)instance.asian.aparienciaFisicaMapa.@base).propios.ToDictionary((ModificadoresDeAlterador mod) => mod.alteradorName);
				m_ojosData.Add("asian", GenerateData(nombres, mapaAlteradores3));
				m_caraData.Add("asian", GenerateData(nombres2, mapaAlteradores3));
				m_narizData.Add("asian", GenerateData(nombres3, mapaAlteradores3));
				m_bocaData.Add("asian", GenerateData(nombres4, mapaAlteradores3));
				m_headData.Add("asian", GenerateData(nombres5, mapaAlteradores3));
				m_pielData.Add("asian", GenerateData(nombres6, mapaAlteradores3));
				Dictionary<string, ModificadoresDeAlterador> mapaAlteradores4 = ((MapaDeAlteracionesAparienciaFemeninaDependiente)instance.caucasica.aparienciaFisicaMapa.@base).propios.ToDictionary((ModificadoresDeAlterador mod) => mod.alteradorName);
				m_ojosData.Add("cau", GenerateData(nombres, mapaAlteradores4));
				m_caraData.Add("cau", GenerateData(nombres2, mapaAlteradores4));
				m_narizData.Add("cau", GenerateData(nombres3, mapaAlteradores4));
				m_bocaData.Add("cau", GenerateData(nombres4, mapaAlteradores4));
				m_headData.Add("cau", GenerateData(nombres5, mapaAlteradores4));
				m_pielData.Add("cau", GenerateData(nombres6, mapaAlteradores4));
				Dictionary<string, ModificadoresDeAlterador> mapaAlteradores5 = ((MapaDeAlteracionesAparienciaFemeninaDependiente)instance.latina.aparienciaFisicaMapa.@base).propios.ToDictionary((ModificadoresDeAlterador mod) => mod.alteradorName);
				m_ojosData.Add("latina", GenerateData(nombres, mapaAlteradores5));
				m_caraData.Add("latina", GenerateData(nombres2, mapaAlteradores5));
				m_narizData.Add("latina", GenerateData(nombres3, mapaAlteradores5));
				m_bocaData.Add("latina", GenerateData(nombres4, mapaAlteradores5));
				m_headData.Add("latina", GenerateData(nombres5, mapaAlteradores5));
				m_pielData.Add("latina", GenerateData(nombres6, mapaAlteradores5));
				m_dataHaSidoGenerada = true;
			}
		}

		private static Dictionary<string, ModificadoresDeAlterador> GenerateData(string[] alteradoresNombres, Dictionary<string, ModificadoresDeAlterador> mapaAlteradores)
		{
			Dictionary<string, ModificadoresDeAlterador> dictionary = new Dictionary<string, ModificadoresDeAlterador>();
			foreach (string key in alteradoresNombres)
			{
				if (mapaAlteradores.ContainsKey(key))
				{
					dictionary.Add(key, mapaAlteradores[key]);
				}
			}
			return dictionary;
		}
	}
}
