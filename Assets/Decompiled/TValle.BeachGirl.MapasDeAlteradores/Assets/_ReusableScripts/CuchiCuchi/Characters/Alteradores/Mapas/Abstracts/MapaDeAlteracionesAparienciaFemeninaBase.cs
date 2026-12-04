using System;
using System.Collections.Generic;
using Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Handlers.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.Globales.Mapas;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts
{
	public abstract class MapaDeAlteracionesAparienciaFemeninaBase : MapaDeValoresDeAlteradoresBase
	{
		private static HashSet<string> m_randomizadosTemp = new HashSet<string>();

		private static List<string> m_namesTemp = new List<string>();

		protected sealed override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				activado = true,
				editorTimeVisible = false,
				text = "[DEBUG]Try Load"
			};
		}

		protected sealed override void OnAplicar3()
		{
			base.OnAplicar3();
			TryLoadToMainFemaleInScene();
		}

		public virtual ICharacter TryLoadToMainFemaleInScene(string nuevoNombreCompleto = null, string nuevoNombre = null, string nuevoApellido = null)
		{
			IDEBUG_MapLoaderToFemale iDEBUG_MapLoaderToFemale = UnityEngine.Object.FindObjectOfType<IDEBUG_MapLoaderToFemale>();
			if (iDEBUG_MapLoaderToFemale == null)
			{
				Debug.LogError("No se pudo cargar mapa: " + base.name + " a female, no existe Loader", this);
			}
			else
			{
				iDEBUG_MapLoaderToFemale.TryLoadToMainFemaleInScene(this);
				if (!string.IsNullOrWhiteSpace(nuevoNombreCompleto) && !string.IsNullOrWhiteSpace(nuevoNombre) && !string.IsNullOrWhiteSpace(nuevoApellido))
				{
					ICharacterIdentificable characterIdentificable = iDEBUG_MapLoaderToFemale.target as ICharacterIdentificable;
					List<INombrable> list = new List<INombrable>();
					iDEBUG_MapLoaderToFemale.target.GetComponentsInChildren(list);
					list.ForEach(delegate(INombrable item)
					{
						item.UpdateName();
					});
					characterIdentificable?.UpdateName(nuevoNombreCompleto, nuevoNombre, nuevoApellido);
					return iDEBUG_MapLoaderToFemale.target;
				}
			}
			return null;
		}

		public static void RandomizarAparienciaDesdeMapasPorDefecto(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults, IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador)
		{
			try
			{
				MapaSingletonDeModificacionDeGeneracionAleatoriaDeAparienciaFisicaFemale instance = MapaSingleton<MapaSingletonDeModificacionDeGeneracionAleatoriaDeAparienciaFisicaFemale>.instance;
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaGeneral>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.bocaGeneral, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosGeneral>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.bocaLabiosGeneral, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosInferior>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.bocaLabiosInferior, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosSuperior>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.bocaLabiosSuperior, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosBocaLabiosRanura>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.bocaLabiosRanura, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCabelloForma>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.cabelloForma, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCaraGeneral>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.caraGeneral, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCaraEdad>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.caraEdad, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCejasForma>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.cejasForma, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosCheeksGeneral>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.cheeksGeneral, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosMejillasGeneral>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.mejillasGeneral, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosJawGeneral>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.jawGeneral, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosChinGeneral>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.chinGeneral, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizGeneral>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.narizGeneral, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizSuperior>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.narizSuperior, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizMedio>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.narizMedio, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizInferior>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.narizInferior, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizPunta>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.narizPunta, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizFosas>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.narizFosas, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosNarizPulpa>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.narizPulpa, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosForma>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.ojosForma, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosGeneral>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.ojosParpadosGeneral, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosSuperior>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.ojosParpadosSuperior, m_randomizadosTemp);
				NerfedRandomizadoPorGrpos(DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninosOjosParpadosInferior>.nombres, instance.activado, instance.modificadorGeneral, alteradoresDefaults, modificadoresDeAlterador, instance.ojosParpadosInferior, m_randomizadosTemp);
				string[] nombres = DiccionarioDeStrings<DiccionarioDeNombresDeAlteradoresFemeninos>.nombres;
				foreach (string text in nombres)
				{
					if (!modificadoresDeAlterador.TryGetValue(text, out var value))
					{
						Debug.LogError("No se encontro modificador de alterador con nombre " + text + " en targets");
					}
					else if (value.indexCount > 0 && value.indexMaxCount > 0)
					{
						MapaDeValoresDeAlteradoresBase.RandomizadoParaModDeIndices(text, 1f, alteradoresDefaults, modificadoresDeAlterador, m_randomizadosTemp, 1.1f, 1.1f);
					}
				}
				foreach (string text2 in nombres)
				{
					if (!m_randomizadosTemp.Contains(text2))
					{
						if (!modificadoresDeAlterador.TryGetValue(text2, out var value2))
						{
							Debug.LogError("No se encontro modificador de alterador con nombre " + text2 + " en targets");
							continue;
						}
						if (!alteradoresDefaults.TryGetValue(text2, out var value3))
						{
							Debug.LogError("No se encontro modificador de alterador con nombre " + text2 + " en sources");
							continue;
						}
						MapaDeValoresDeAlteradoresBase.RandomizarNerfedModificadoresDeAlterador(value3, value2, 2f, 2f, 1f);
						m_randomizadosTemp.Add(text2);
					}
				}
				foreach (KeyValuePair<string, ModificadoresDeAlterador> item in modificadoresDeAlterador)
				{
					if (m_randomizadosTemp.Contains(item.Key))
					{
						continue;
					}
					if (!alteradoresDefaults.TryGetValue(item.Key, out var value4))
					{
						Debug.LogError("No se encontro modificador de alterador con nombre " + item.Key + " en sources");
						continue;
					}
					ModificadoresDeAlterador value5 = item.Value;
					int num = Mathf.Min(value4.modificadores.Length, value5.modificadores.Length);
					for (int k = 0; k < num; k++)
					{
						value5.modificadores[k] = MapaDeValoresDeAlteradoresBase.RandomizadoNerfed(value4.modificadores[k], 2f, 2f, 1f);
					}
				}
			}
			finally
			{
				m_randomizadosTemp.Clear();
			}
		}

		[Obsolete("", true)]
		private static void AplicarPower(IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador, MapaSingletonDeModificacionDeGeneracionAleatoriaDeAparienciaFisicaFemale mapa)
		{
		}

		private static void NerfedRandomizadoPorGrpos(IList<string> namesDeGrupo, bool activo, float modificadorGeneral, IReadOnlyDictionary<string, ModificadoresDeAlterador> sources, IReadOnlyDictionary<string, ModificadoresDeAlterador> targets, MapaSingletonDeModificacionDeGeneracionAleatoriaDeAparienciaFisicaFemale.Modificador nerfedRandomizadoData, HashSet<string> randomizados)
		{
			try
			{
				m_namesTemp.AddRange(namesDeGrupo);
				m_namesTemp.Shuffle();
				namesDeGrupo = m_namesTemp;
				int num = 0;
				for (int i = 0; i < namesDeGrupo.Count; i++)
				{
					string text = namesDeGrupo[i];
					if (randomizados.Contains(text))
					{
						Debug.LogError("Tratando de randomizar un item dos veces: " + text);
						continue;
					}
					if (!targets.TryGetValue(text, out var value))
					{
						Debug.LogError("No se encontro modificador de alterador con nombre " + text + " en targets");
						continue;
					}
					if (!sources.TryGetValue(text, out var value2))
					{
						Debug.LogError("No se encontro modificador de alterador con nombre " + text + " en sources");
						continue;
					}
					if (value == value2)
					{
						Debug.LogError("target y source son la misma instancia");
					}
					if (activo && nerfedRandomizadoData.activo && num < nerfedRandomizadoData.modV3.Length)
					{
						MapaSingletonDeModificacionDeGeneracionAleatoriaDeAparienciaFisicaFemale.Modificador.Par par = nerfedRandomizadoData.modV3[num];
						MapaDeValoresDeAlteradoresBase.RandomizarNerfedModificadoresDeAlterador(value2, value, par.power, par.power, par.modificador * modificadorGeneral);
						num++;
					}
					randomizados.Add(text);
				}
			}
			finally
			{
				m_namesTemp.Clear();
			}
		}
	}
}
