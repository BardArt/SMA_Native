using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.General.Clases;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.Genetica;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Memoria;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Mapas;
using Assets._ReusableScripts.Genetica;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.NPCs;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using RootMotion;
using UnityEngine;

namespace Assets.Productos.Juegos.Reception
{
	public static class LoaderDeNpcFemeninos
	{
		private static System.Random m_randomGen = new System.Random(Guid.NewGuid().GetHashCode());

		public static bool TryGetNPC(Guid characterID, out ISujetoNpc npc)
		{
			npc = null;
			NPCCharacter componentEnRoot = Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<NPC_to_Character>.instance.TryGet(characterID).GetComponentEnRoot<NPCCharacter>();
			if (componentEnRoot == null)
			{
				return false;
			}
			npc = componentEnRoot.npcMap;
			return npc != null;
		}

		public static void DestroyCharacter(string npcID)
		{
			UnityEngine.Object.Destroy(Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<NPC_to_Character>.instance.TryGet(npcID).GetComponentInParent<ICharacterRoot>().transform.gameObject);
		}

		public static void DestroyNPC(string npcID)
		{
			Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<NPC_to_Character>.instance.TryGet(npcID).GetComponentEnRoot<NPCCharacter>()?.npcMap?.Destruir();
		}

		public static void EraseNPCFromGameMemory(string npcID)
		{
			MemoriaDeSujetosNpcFemenina.BorrarNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, npcID, forzar: false);
		}

		public static void SaveFemaleRopaToMemory(IMemoria memory, string npcID, IConjuntoDeRopa conjunto)
		{
			if (conjunto == null || conjunto.piezas.Count == 0)
			{
				Debug.LogError("cant save female outfit to memory, it was empty or null");
				return;
			}
			ConjuntoDeRopa conjuntoDeRopa = new ConjuntoDeRopa();
			conjuntoDeRopa.piezas = new List<Pieza>(conjunto.piezas);
			conjuntoDeRopa.name = "Outfit";
			conjuntoDeRopa.serialVersionPiezas = (conjuntoDeRopa.serialVersionMateriales = 2);
			string nodeRuta = "root/NPC/" + npcID;
			memory.EscribirDeep(nodeRuta).AddDataObject("Outfit", conjuntoDeRopa);
		}

		public static IConjuntoDeRopa LoadFemaleRopaFromMemory(IMemoria memory, string npcID)
		{
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = memory.LeerDeep(nodeRuta);
			if (jsonMemoryNode == null)
			{
				return null;
			}
			jsonMemoryNode.TryFindDataObject<ConjuntoDeRopa>("Outfit", out var value, null);
			if (value == null || value.piezas.Count == 0)
			{
				Debug.LogWarning("cant load female outfit from memory, it was empty or null");
				return null;
			}
			if (AsyncSingleton<RopaParaAvatarUnificado>.IsInScene && AsyncSingleton<MaterialesParaRopa>.IsInScene)
			{
				ConjuntoDeRopa.VerificarYCorregirIntegridadPiezasConMsg(value);
				ConjuntoDeRopa.VerificarYCorregirIntegridadMaterialesConMsg(value);
				return value;
			}
			return null;
		}

		public static void SaveApparenceToMemory(IMemoria memoria, ISujetoIdentificableNpc npc)
		{
			MemoriaDeSujetosNpcFemenina.EscribirNpcAparienciaFisicaEnMemoria(memoria, npc);
		}

		public static void SaveToMemory(IMemoria memory, ICharacter character)
		{
			LoaderDeNpc.SaveToMemory(memory, character);
		}

		public static void SaveToMemory(IMemoria memory, ISujetoIdentificableNpc npc, ICharacter character = null, Texture2D portrait = null)
		{
			MemoriaDeSujetosNpcFemenina.EscribirNpcAMemoriaCompleto(memory, npc, portrait);
			ICharacter character2 = character ?? Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<NPC_to_Character>.instance.TryGet(npc);
			SaveToMemory(memory, character2);
		}

		public static void LoadFromMemory(IMemoria memory, ICharacter character)
		{
			if (character is ICharacterGuardableToMemory characterGuardableToMemory)
			{
				characterGuardableToMemory.DoLoadFromMemory(memory);
			}
			else
			{
				Debug.LogError("cant load memory to brain, no character was found");
			}
		}

		public static ISujetoIdentificableNpc ReadFromMemoryNPC(string npcID, IMemoria fromMemory)
		{
			if (!MemoriaDeSujetosNpcFemenina.Contiene(fromMemory, npcID))
			{
				throw new InvalidOperationException(npcID + " NPC is not in memory");
			}
			return MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoria(fromMemory, npcID);
		}

		public static void ReadFromGameMemoryNPC_Character(string npcID, Vector3 position, Quaternion rotation, out ISujetoIdentificableNpc asNPC, out ICharacterIdentificable asCharacter)
		{
			if (!MemoriaDeSujetosNpcFemenina.Contiene(GlobalSingletonV2<MemoriaJson>.instance, npcID))
			{
				throw new InvalidOperationException(npcID + " NPC is not in memory");
			}
			asNPC = MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, npcID);
			asCharacter = GetDefault(position, rotation);
			if (asCharacter == null)
			{
				asNPC.Destruir();
				throw new ArgumentNullException("asCharacter", "asCharacter null reference.");
			}
			Load(asCharacter, asNPC, updateNombrables: true);
		}

		public static void ReadFromGameMemoryNPC_Character(string npcID, ICharacterIdentificable characterExisting, out ISujetoIdentificableNpc asNPC)
		{
			if (characterExisting.isBinded && npcID != characterExisting.ID_Unico.ToString())
			{
				throw new InvalidOperationException();
			}
			if (!MemoriaDeSujetosNpcFemenina.Contiene(GlobalSingletonV2<MemoriaJson>.instance, npcID))
			{
				throw new InvalidOperationException(npcID + " NPC is not in memory");
			}
			asNPC = MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoria(GlobalSingletonV2<MemoriaJson>.instance, npcID);
			Load(characterExisting, asNPC, updateNombrables: true);
		}

		public static ICharacterIdentificable GetDefault(Vector3 position, Quaternion rotation)
		{
			Quaternion rotation2 = MapaSingleton<CharactersPrefabsGetter>.instance.femaleCharacterDefault.transform.rotation;
			GameObject gameObject = UnityEngine.Object.Instantiate(MapaSingleton<CharactersPrefabsGetter>.instance.femaleCharacterDefault, position, rotation2);
			ICharacterIdentificable componentInChildren = gameObject.GetComponentInChildren<ICharacterIdentificable>();
			if (componentInChildren == null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			GlobalUpdater.instancia.StartCoroutine(SetRotationToNewInstance(componentInChildren, position, rotation));
			return componentInChildren;
		}

		private static IEnumerator SetRotationToNewInstance(ICharacterIdentificable newInstance, Vector3 position, Quaternion rotation)
		{
			while (newInstance?.transform != null && !newInstance.isStared)
			{
				yield return null;
			}
			if (newInstance?.transform == null)
			{
				yield break;
			}
			SolverManager[] solvers = newInstance.GetComponentsInChildren<SolverManager>(includeInactive: false);
			bool allStared = false;
			while (newInstance?.transform != null && !allStared)
			{
				for (int i = 0; i < solvers.Length; i++)
				{
					allStared = solvers[i]?.esSolverIniciado ?? true;
					if (!allStared)
					{
						break;
					}
				}
				yield return null;
			}
			yield return new WaitForSeconds(0.1f);
			if (!(newInstance?.transform == null))
			{
				newInstance.SetPositionAndRotation(position, rotation);
			}
		}

		public static void GenerateRandomNPC_Character(Vector3 position, Quaternion rotation, out ISujetoIdentificableNpc asNPC, out ICharacterIdentificable asCharacter)
		{
			SujetoIdentificableNpcAlteradoresFemeninos sujetoIdentificableNpcAlteradoresFemeninos = MapaSingleton<SujetoMapasFemeninosDefectoGetter>.instance.@default;
			asNPC = ProductorDeSujetosNpcFemenina.ProducirSujetoNpc(TipoDeRandomizadoParaSujeto.guiada, TipoDeRandomizadoParaSujeto.guiada, sujetoIdentificableNpcAlteradoresFemeninos, m_randomGen, dummy: false, null);
			asCharacter = GetDefault(position, rotation);
			if (asCharacter == null)
			{
				asNPC.Destruir();
				throw new ArgumentNullException("asCharacter", "asCharacter null reference.");
			}
			Load(asCharacter, asNPC, updateNombrables: true);
		}

		public static ISujetoIdentificableNpc GetNewNPCAssetFromCharacter(ICharacterIdentificable character, bool generateNewNpcID)
		{
			MapaDeAlteracionesAparienciaFemeninaIndependiente mapaDeAlteracionesAparienciaFemeninaIndependiente = ScriptableObject.CreateInstance<MapaDeAlteracionesAparienciaFemeninaIndependiente>();
			MapaDeAlteracionesPersonalidadFemeninaIndependiente mapaDeAlteracionesPersonalidadFemeninaIndependiente = ScriptableObject.CreateInstance<MapaDeAlteracionesPersonalidadFemeninaIndependiente>();
			SujetoIdentificableAlteradoresAparienciaFemeninos sujetoIdentificableAlteradoresAparienciaFemeninos = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresAparienciaFemeninos>();
			SujetoIdentificableAlteradoresPersonalidadFemeninos sujetoIdentificableAlteradoresPersonalidadFemeninos = ScriptableObject.CreateInstance<SujetoIdentificableAlteradoresPersonalidadFemeninos>();
			sujetoIdentificableAlteradoresAparienciaFemeninos.@base = mapaDeAlteracionesAparienciaFemeninaIndependiente;
			sujetoIdentificableAlteradoresAparienciaFemeninos.sujetoID = Guid.NewGuid();
			sujetoIdentificableAlteradoresAparienciaFemeninos.name = sujetoIdentificableAlteradoresAparienciaFemeninos.sujetoID.ToString();
			sujetoIdentificableAlteradoresPersonalidadFemeninos.@base = mapaDeAlteracionesPersonalidadFemeninaIndependiente;
			sujetoIdentificableAlteradoresPersonalidadFemeninos.sujetoID = Guid.NewGuid();
			sujetoIdentificableAlteradoresPersonalidadFemeninos.name = sujetoIdentificableAlteradoresPersonalidadFemeninos.sujetoID.ToString();
			SujetoIdentificableNpcAlteradoresFemeninos sujetoIdentificableNpcAlteradoresFemeninos = ScriptableObject.CreateInstance<SujetoIdentificableNpcAlteradoresFemeninos>();
			sujetoIdentificableNpcAlteradoresFemeninos.NpcID = character.ID_Unico;
			sujetoIdentificableNpcAlteradoresFemeninos.name = sujetoIdentificableNpcAlteradoresFemeninos.NpcID.ToString();
			sujetoIdentificableNpcAlteradoresFemeninos.aparienciaFisicaMapa = sujetoIdentificableAlteradoresAparienciaFemeninos;
			sujetoIdentificableNpcAlteradoresFemeninos.personalidadMapa = sujetoIdentificableAlteradoresPersonalidadFemeninos;
			LoadToMapApariencia(character, sujetoIdentificableNpcAlteradoresFemeninos.aparienciaFisica, !generateNewNpcID);
			LoadToMapPersonalidad(character, sujetoIdentificableNpcAlteradoresFemeninos.personalidad, !generateNewNpcID);
			if (!character.isBinded)
			{
				ProductorDeSujetosNpcFemenina.SetRandomName(sujetoIdentificableNpcAlteradoresFemeninos, m_randomGen);
				ProductorDeSujetosNpcFemenina.SetRandomID(sujetoIdentificableNpcAlteradoresFemeninos);
				LoadNombresAndBind(character, sujetoIdentificableNpcAlteradoresFemeninos, updateNombrables: true);
			}
			else
			{
				ProductorDeSujetosNpcFemenina.SetName(sujetoIdentificableNpcAlteradoresFemeninos, character.nombre, character.apellido);
				if (generateNewNpcID)
				{
					ProductorDeSujetosNpcFemenina.SetRandomID(sujetoIdentificableNpcAlteradoresFemeninos);
				}
				else
				{
					ProductorDeSujetosNpcFemenina.SetID(sujetoIdentificableNpcAlteradoresFemeninos, character.ID_Unico);
				}
			}
			return sujetoIdentificableNpcAlteradoresFemeninos;
		}

		public static void GetNombresFromGameMemory(string npcID, out string nombre, out string apellido, out string nombreCompleto)
		{
			MemoriaDeSMAModelosFemeninas.GetNombres(GlobalSingletonV2<MemoriaJson>.instance, npcID, out nombre, out apellido, out nombreCompleto);
		}

		public static void GetNombres(ISujetoIdentificableNpc npc, out string nombre, out string apellido, out string nombreCompleto)
		{
			nombre = npc.dataContainer.FindData("Nombre")?.ToString();
			apellido = npc.dataContainer.FindData("Apellido")?.ToString();
			nombre = nombre ?? string.Empty;
			apellido = apellido ?? string.Empty;
			nombreCompleto = nombre.FirstLetterOrDefaultToUpperCaseOthersToLower() + " " + apellido.FirstLetterOrDefaultToUpperCaseOthersToLower();
		}

		public static void Load(ICharacterIdentificable character, ISujetoIdentificableNpc npc, bool updateNombrables, IMemoria fromMemory = null, bool ignoreBindError = false)
		{
			LoadToCharacterApariencia(character, npc.aparienciaFisica);
			LoadToCharacterPersonalidad(character, npc.personalidad);
			LoadNombresAndBind(character, npc, updateNombrables, ignoreBindError);
			if (fromMemory != null)
			{
				LoadFromMemory(fromMemory, character);
			}
			character.GetComponentNotNull<NPCCharacter>().Init(npc);
		}

		public static void LoadNombresAndBind(ICharacterIdentificable character, ISujetoIdentificableNpc npc, bool updateNombrables, bool ignoreBindError = false)
		{
			GetNombres(npc, out var nombre, out var apellido, out var nombreCompleto);
			BindCharacter(npc.NpcID, nombre, apellido, nombreCompleto, character, ignoreBindError);
			if (updateNombrables)
			{
				List<INombrable> list = new List<INombrable>();
				character.GetComponentsInChildren(list);
				list.ForEach(delegate(INombrable item)
				{
					item.UpdateName();
				});
			}
		}

		private static void BindCharacter(Guid ID, string nombre, string apellido, string nombreCompleto, ICharacterIdentificable character, bool ignoreBindError)
		{
			if (character.isBinded)
			{
				if (!ignoreBindError && character.ID_Unico != ID)
				{
					Debug.LogError("Character: " + nombreCompleto + "/" + ID.ToString() + " ya ha sido Atado a un id, solo se actualizara su nombre", (UnityEngine.Object)character);
				}
				character.UpdateName(nombreCompleto, nombre, apellido);
			}
			else
			{
				character.Bind(nombreCompleto, nombre, apellido, ID);
			}
		}

		private static void LoadToCharacterApariencia(ICharacterIdentificable character, ISujetoIdentificable apariencia)
		{
			if (apariencia != null)
			{
				LoadToCharacterAparienciaFisica(character, (apariencia as SujetoIdentificableAlteradoresAparienciaFemeninos)?.@base);
			}
		}

		private static void LoadToCharacterPersonalidad(ICharacterIdentificable character, ISujetoIdentificable personalidad)
		{
			if (personalidad != null)
			{
				LoadToCharacterPersonalidad(character, (personalidad as SujetoIdentificableAlteradoresPersonalidadFemeninos)?.@base);
			}
		}

		private static void LoadToCharacterAparienciaFisica(ICharacterIdentificable character, MapaDeAlteracionesAparienciaFemeninaBase mapa)
		{
			if (!(mapa == null))
			{
				AlteradoresDeAparienciaFemenina componentEnRoot = character.GetComponentEnRoot<AlteradoresDeAparienciaFemenina>();
				if (componentEnRoot == null)
				{
					Debug.LogError("character no tiene alteradores", (UnityEngine.Object)character);
					return;
				}
				componentEnRoot.mapaDeValores = mapa;
				componentEnRoot.flagToForceUpdateValores = true;
			}
		}

		private static void LoadToCharacterPersonalidad(ICharacterIdentificable character, MapaDeAlteracionesPersonalidadFemeninaBase mapa)
		{
			if (!(mapa == null))
			{
				AlteradoresDePersonalidadFemenina componentEnRoot = character.GetComponentEnRoot<AlteradoresDePersonalidadFemenina>();
				if (componentEnRoot == null)
				{
					Debug.LogError("character no tiene alteradores", (UnityEngine.Object)character);
					return;
				}
				componentEnRoot.mapaDeValores = mapa;
				componentEnRoot.flagToForceUpdateValores = true;
			}
		}

		private static void LoadToMapApariencia(ICharacterIdentificable character, ISujetoIdentificable apariencia, bool saveCurrentMapFirst)
		{
			if (apariencia != null)
			{
				LoadToMapAparienciaFisica(character, (apariencia as SujetoIdentificableAlteradoresAparienciaFemeninos)?.@base, saveCurrentMapFirst);
			}
		}

		private static void LoadToMapPersonalidad(ICharacterIdentificable character, ISujetoIdentificable personalidad, bool saveCurrentMapFirst)
		{
			if (personalidad != null)
			{
				LoadToMapPersonalidad(character, (personalidad as SujetoIdentificableAlteradoresPersonalidadFemeninos)?.@base, saveCurrentMapFirst);
			}
		}

		private static void LoadToMapAparienciaFisica(ICharacterIdentificable character, MapaDeAlteracionesAparienciaFemeninaBase mapa, bool saveCurrentMapFirst)
		{
			if (mapa == null)
			{
				return;
			}
			AlteradoresDeAparienciaFemenina componentEnRoot = character.GetComponentEnRoot<AlteradoresDeAparienciaFemenina>();
			if (componentEnRoot == null)
			{
				Debug.LogError("character no tiene alteradores", (UnityEngine.Object)character);
				return;
			}
			MapaDeAlteracionesAparienciaFemeninaBase mapaDeValores = componentEnRoot.mapaDeValores;
			if (saveCurrentMapFirst && mapaDeValores != null)
			{
				componentEnRoot.Save();
			}
			componentEnRoot.mapaDeValores = mapa;
			componentEnRoot.Save();
			if (mapaDeValores != null)
			{
				componentEnRoot.mapaDeValores = mapaDeValores;
			}
			componentEnRoot.flagToForceUpdateValores = true;
		}

		private static void LoadToMapPersonalidad(ICharacterIdentificable character, MapaDeAlteracionesPersonalidadFemeninaBase mapa, bool saveCurrentMapFirst)
		{
			if (mapa == null)
			{
				return;
			}
			AlteradoresDePersonalidadFemenina componentEnRoot = character.GetComponentEnRoot<AlteradoresDePersonalidadFemenina>();
			if (componentEnRoot == null)
			{
				Debug.LogError("character no tiene alteradores", (UnityEngine.Object)character);
				return;
			}
			MapaDeAlteracionesPersonalidadFemeninaBase mapaDeValores = componentEnRoot.mapaDeValores;
			if (saveCurrentMapFirst && mapaDeValores != null)
			{
				componentEnRoot.Save();
			}
			componentEnRoot.mapaDeValores = mapa;
			componentEnRoot.Save();
			if (mapaDeValores != null)
			{
				componentEnRoot.mapaDeValores = mapaDeValores;
			}
			componentEnRoot.flagToForceUpdateValores = true;
		}

		public static ISujetoIdentificableNpc ReadFromDisk(string archivoNombre, FemaleChar characterEnScena)
		{
			SaveLoadCharacters.Cargar(archivoNombre, out var image, out var extradata);
			try
			{
				ISujetoIdentificableNpc sujetoIdentificableNpc;
				if (extradata == null || extradata.Length == 0)
				{
					ErrorDialog modal = Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<ModalWindow>.instance.MostrarErrorDialog();
					modal.pregunta.text = "Invalid Portrait File";
					modal.aceptar.onClick.AddListener(delegate
					{
						Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<ModalWindow>.instance.Clear(modal);
					});
					characterEnScena.gameObject.SetActive(value: false);
					sujetoIdentificableNpc = null;
				}
				else
				{
					string loadData = ((!SaveLoadCharacters.CustomDataIsZipped(extradata)) ? Encoding.UTF8.GetString(extradata) : Zipiry.Unzip(extradata));
					MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode> memoriaJsonGenerica = new MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode>();
					SavingFemaleCharacterJsonMemoryNode savingFemaleCharacterJsonMemoryNode = (SavingFemaleCharacterJsonMemoryNode)memoriaJsonGenerica.root;
					memoriaJsonGenerica.root.Load(loadData);
					sujetoIdentificableNpc = MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoriaFirstOrDefault(memoriaJsonGenerica);
					Load(characterEnScena, sujetoIdentificableNpc, updateNombrables: true, memoriaJsonGenerica);
					if (savingFemaleCharacterJsonMemoryNode.ropa != null)
					{
						ConjuntoDeRopa ropa = savingFemaleCharacterJsonMemoryNode.ropa;
						IRopaDeCharacterAdmin componentInChildren = characterEnScena.self.GetComponentInChildren<IRopaDeCharacterAdmin>();
						if (componentInChildren != null)
						{
							componentInChildren.generar = false;
						}
						if (AsyncSingleton<RopaParaAvatarUnificado>.IsInScene && AsyncSingleton<MaterialesParaRopa>.IsInScene)
						{
							IRopaManager componentInChildren2 = characterEnScena.self.GetComponentInChildren<IRopaManager>();
							if (componentInChildren2 != null && ropa != null)
							{
								ConjuntoDeRopa.VerificarYCorregirIntegridadPiezasConMsg(ropa);
								ConjuntoDeRopa.VerificarYCorregirIntegridadMaterialesConMsg(ropa);
								((MonoBehaviour)componentInChildren2).StartCoroutine(componentInChildren2.LoadConjuntoAsset(ropa, removerExistentes: true));
							}
						}
					}
					SaveToMemory(GlobalSingletonV2<MemoriaJson>.instance, sujetoIdentificableNpc, characterEnScena, image);
				}
				return sujetoIdentificableNpc;
			}
			finally
			{
				UnityEngine.Object.Destroy(image);
			}
		}
	}
}
