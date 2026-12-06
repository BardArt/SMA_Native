using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Base.CustomMonoBehaviours.Runtime;
using Assets.Productos.Juegos.Reception;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.AI.Estimulos.ObjetosEstimulantes;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Controllers;
using Assets.TValle.BeachGirl.Runtime.Camaras;
using Assets.TValle.BeachGirl.Runtime.Characteres;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Emociones;
using Assets.TValle.Pro.Entrevista.Runtime.Actividades.Maps;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.Menus.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Trabajos;
using Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas;
using Assets.TValle.Tools.Runtime.Characters.Atts.Emotions;
using Assets.TValle.Tools.Runtime.Characters.Intections;
using Assets.TValle.Tools.Runtime.Characters.Scenes;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Scenas;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Mapas;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.NPCs;
using Assets._ReusableScripts.Scenes;
using Assets._ReusableScripts.UI.Modales.Globales;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.Actividades
{
	public class ActividadesManager : Singleton<ActividadesManager>
	{
		private abstract class LoaderHandler
		{
			public IActividadLoader AddComponent(GameObject target)
			{
				IActividadLoader actividadLoader = OnAddComponent(target);
				OnAddedComponent(actividadLoader, target);
				return actividadLoader;
			}

			protected abstract IActividadLoader OnAddComponent(GameObject target);

			protected abstract void OnAddedComponent(IActividadLoader added, GameObject target);
		}

		private class GenericLoaderHandler<T_ActividadLoader> : LoaderHandler where T_ActividadLoader : MonoBehaviour, IActividadLoader
		{
			private Action<T_ActividadLoader> m_onLoaderInstantiated;

			public GenericLoaderHandler(Action<T_ActividadLoader> onLoaderInstantiated)
			{
				m_onLoaderInstantiated = onLoaderInstantiated;
			}

			protected override IActividadLoader OnAddComponent(GameObject target)
			{
				return target.AddComponent<T_ActividadLoader>();
			}

			protected override void OnAddedComponent(IActividadLoader added, GameObject target)
			{
				m_onLoaderInstantiated?.Invoke((T_ActividadLoader)added);
			}
		}

		private class TypeLoaderHandler : LoaderHandler
		{
			private Type m_loaderType;

			private Action<IActividadLoader> m_onLoaderInstantiated;

			public TypeLoaderHandler(Type loaderType, Action<IActividadLoader> onLoaderInstantiated)
			{
				if (!typeof(IActividadLoader).IsAssignableFrom(loaderType))
				{
					throw new InvalidOperationException();
				}
				m_onLoaderInstantiated = onLoaderInstantiated;
				m_loaderType = loaderType;
			}

			protected override IActividadLoader OnAddComponent(GameObject target)
			{
				return (IActividadLoader)target.AddComponent(m_loaderType);
			}

			protected override void OnAddedComponent(IActividadLoader added, GameObject target)
			{
				m_onLoaderInstantiated?.Invoke(added);
			}
		}

		public class ContextMemory
		{
			private readonly string m_actividadID;

			private readonly IJsonMemoryNode m_mem;

			public string actividadID => m_actividadID;

			public ContextMemory(IJsonMemoryNode mem, string ActividadID)
			{
				m_mem = mem;
				m_actividadID = ActividadID;
			}

			public void AddData(string id, string data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public string FindData(string id, string defaultValue)
			{
				return m_mem.FindData(id, defaultValue);
			}

			public void AddData(string id, bool data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public bool FindDataBool(string id, bool defaultValue)
			{
				return m_mem.FindDataBool(id, defaultValue);
			}

			public void AddData(string id, int data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public int FindDataInt(string id, int defaultValue)
			{
				return m_mem.FindDataInt(id, defaultValue);
			}

			public void AddData(int id, int data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public int FindDataInt(int id, int defaultValue)
			{
				return m_mem.FindDataInt(id, defaultValue);
			}

			public bool TryFindDataInt(string id, out int value)
			{
				return m_mem.TryFindDataInt(id, out value);
			}

			public bool TryFindDataInt(int id, out int value)
			{
				return m_mem.TryFindDataInt(id, out value);
			}

			public void AddData(string id, float data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public void AddData(int id, float data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public float FindDataFloat(string id, float defaultValue)
			{
				return m_mem.FindDataFloat(id, defaultValue);
			}

			public float FindDataFloat(int id, float defaultValue)
			{
				return m_mem.FindDataFloat(id, defaultValue);
			}

			public bool TryFindDataFloat(int id, out float value)
			{
				return m_mem.TryFindDataFloat(id, out value);
			}

			public bool TryFindDataFloat(string id, out float value)
			{
				return m_mem.TryFindDataFloat(id, out value);
			}

			public void AddData<T>(string id, List<T> data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public bool TryFindDataArrayEmpty<T>(string id, out List<T> value)
			{
				return ((ISerializedDataContainer)m_mem).TryFindDataArrayEmpty<T>(id, out value);
			}

			public bool TryFindDataArrayNull<T>(string id, out List<T> value)
			{
				return ((ISerializedDataContainer)m_mem).TryFindDataArrayNull<T>(id, out value);
			}

			public void AddData<T>(string id, T[] data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public bool TryFindDataArrayEmpty<T>(string id, out T[] value)
			{
				return ((ISerializedDataContainer)m_mem).TryFindDataArrayEmpty<T>(id, out value);
			}

			public bool TryFindDataArrayNull<T>(string id, out T[] value)
			{
				return ((ISerializedDataContainer)m_mem).TryFindDataArrayNull<T>(id, out value);
			}

			public void AddData(string id, Texture2D data, bool replace = true)
			{
				m_mem.AddData(id, data, replace);
			}

			public Texture2D FindDataImage(string id)
			{
				return m_mem.FindDataImage(id);
			}

			public bool TryFindDataImage(string id, ref Texture2D result)
			{
				return m_mem.TryFindDataImage(id, ref result);
			}

			public void AddDataObject<TKey, TValue>(TKey id, TValue data, bool replace = true)
			{
				m_mem.AddDataObject(id, data, replace);
			}

			public bool TryFindDataObject<TKey, TValue>(string id, out TKey key, out TValue value, TKey defaultKey, TValue defaultValue)
			{
				return m_mem.TryFindDataObject(id, out key, out value, defaultKey, defaultValue);
			}

			public void AddDataObject<T>(string id, T data, bool replace = true)
			{
				m_mem.AddDataObject(id, data, replace);
			}

			public bool TryFindDataObject<T>(string id, out T value, T defaultValue)
			{
				return m_mem.TryFindDataObject(id, out value, defaultValue);
			}

			public bool TryFindDataObject<T>(string id, Type type, out T value, T defaultValue) where T : class
			{
				return m_mem.TryFindDataObject(id, type, out value, defaultValue);
			}

			public bool TryFindDataObject(string id, Type type, out object value, object defaultValue)
			{
				return m_mem.TryFindDataObject(id, type, out value, defaultValue);
			}

			public bool RemoveData(string id)
			{
				return m_mem.RemoverData(id);
			}

			public void Clear()
			{
				m_mem.ClearData();
			}
		}

		public const string rootNameForActividadesBehaviours = "ActividadLogic";

		private GlobalUpdater.Corrutina m_LoadActividadRutina;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_FlagForceNoReciclarScenas;

		[SerializeField]
		private Actividad m_current_EDITOR_ONLY;

		private Dictionary<string, ContextMemory> m_actividadMem = new Dictionary<string, ContextMemory>();

		private Dictionary<string, ContextMemory> m_CharsInActividadMem = new Dictionary<string, ContextMemory>();

		[SerializeField]
		private ActividadFemaleConfigMap[] m_configMaps;

		[SerializeField]
		private ModificadorDeBool m_inputEnabled;

		[SerializeField]
		private ModificadorDeBool m_playerInputEnabled;

		private static bool todosErrorDebug = false;

		private static List<GameObject> m_SceneRootGameObjects = new List<GameObject>();

		private static List<Light> m_SceneLights = new List<Light>();

		private static GameObject m_ActividadLogicTEMP;

		public ISceneInteractions interactions
		{
			get
			{
				if (!Singleton<InteraccionesEnScena>.IsInScene)
				{
					return null;
				}
				return Singleton<InteraccionesEnScena>.instance;
			}
		}

		public bool isloadingActividad => m_LoadActividadRutina != null;

		public Actividad current => Actividad.running;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			Actividad.ForzeClear();
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			if (!Singleton<ConfiguracionGeneralDeInputs>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeInputs>.TryIniciar();
			}
			m_inputEnabled = Singleton<ConfiguracionGeneralDeInputs>.instance.activoOverallAND.ObtenerModificadorNotNull(this);
			m_playerInputEnabled = Singleton<PlayerInputProxy>.instance.activoModificableOverallAND.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			m_inputEnabled?.TryRemoverDeOwner();
			m_playerInputEnabled?.TryRemoverDeOwner();
		}

		public static float CalculeFatigueGain(ICharactersSceneInteractionsArchived archivedInteractions)
		{
			float num = 0f;
			foreach (Emotion item in typeof(Emotion).GetEnumValoresLimpiosObject())
			{
				archivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, item, reachedMaxValue: true, out var interaction);
				archivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, InterationReceivedType.All, item, reachedMaxValue: false, out var interaction2);
				if (item.IsGood())
				{
					num += (float)interaction.times * 5f;
					num += interaction2.damagePercentageDone / 65f;
				}
				else
				{
					num += (float)interaction.times * 2.5f;
					num += interaction2.damagePercentageDone / 65f;
				}
			}
			return num;
		}

		public ContextMemory GetMemory(Actividad actividad)
		{
			return GetMemory(actividad.ID);
		}

		public ContextMemory GetMemory(string actividadID)
		{
			MemoriaJson memoriaJson = GlobalSingletonV2<MemoriaJson>.instance;
			string text = "root/Activity/" + actividadID;
			if (!m_actividadMem.TryGetValue(text, out var value))
			{
				value = new ContextMemory(memoriaJson.LeerDeep(text, crear: true), actividadID);
				m_actividadMem.Add(text, value);
			}
			return value;
		}

		public ContextMemory GetCharacterInMemory(Actividad actividad, Character character)
		{
			return GetCharacterInMemory(actividad.ID, character.ID_Unico.ToString());
		}

		public ContextMemory GetCharacterInMemory(string actividadID, string characterID)
		{
			MemoriaJson memoriaJson = GlobalSingletonV2<MemoriaJson>.instance;
			string text = $"root/NPC/{characterID}/Activity/{actividadID}/";
			if (!m_CharsInActividadMem.TryGetValue(text, out var value))
			{
				value = new ContextMemory(memoriaJson.LeerDeep(text, crear: true), actividadID);
				m_CharsInActividadMem.Add(text, value);
			}
			return value;
		}

		public void AddAdditinalLogicToScene(Scene scene, float cameraEmitionMult)
		{
			Singleton<LucesEnEscena>.instance.modificableDeEmisionDeCamaraScreens.ObtenerModificadorNotNull(this).valor.valor = cameraEmitionMult;
			try
			{
				scene.GetRootGameObjects(m_SceneRootGameObjects);
				foreach (GameObject sceneRootGameObject in m_SceneRootGameObjects)
				{
					try
					{
						sceneRootGameObject.GetComponentsInChildren(includeInactive: true, m_SceneLights);
						foreach (Light sceneLight in m_SceneLights)
						{
							sceneLight.GetComponentNotNull<LuzEnEscena>();
						}
					}
					finally
					{
						m_SceneLights.Clear();
					}
				}
			}
			finally
			{
				m_SceneRootGameObjects.Clear();
			}
		}

		public void DestroyCharacter(Guid id)
		{
			UnityEngine.Object.Destroy(Singleton<NPC_to_Character>.instance.TryGet(id).GetComponentInParent<ICharacterRoot>(includeInactive: true).transform.gameObject);
			LoaderDeNpcFemeninos.DestroyNPC(id.ToString());
		}

		public void DeleteAndDestroyCharacter(Guid id)
		{
			LoaderDeNpcMasculinos.EraseNPCFromMemory(id.ToString());
			LoaderDeNpcFemeninos.EraseNPCFromGameMemory(id.ToString());
			DestroyCharacter(id);
		}

		public IEnumerator LoadDefaultFemaleCharacter(Vector3 feetPosition, Vector3 bodyForwardDirection, Action<Character> result)
		{
			while (!AsyncSingleton<RopaParaAvatarUnificado>.instanceInitiated)
			{
				yield return null;
			}
			ICharacterIdentificable characterIdentificable = LoaderDeNpcFemeninos.GetDefault(feetPosition, Quaternion.LookRotation(bodyForwardDirection, Vector3.up));
			SceneManager.MoveGameObjectToScene(characterIdentificable.transform.gameObject, current.gameObject.scene);
			result?.Invoke(characterIdentificable as Character);
		}

		public IEnumerator LoadFemaleCharacter(Guid id, Vector3 feetPosition, Vector3 bodyForwardDirection, Action<Character> result, Action<ICharacterIdentificable> onLoading = null)
		{
			while (!AsyncSingleton<RopaParaAvatarUnificado>.instanceInitiated || !AsyncSingleton<RadialMenusForActivities>.instanceInitiated)
			{
				yield return null;
			}
			ICharacterIdentificable asCharacter;
			if (id == Guid.Empty)
			{
				LoaderDeNpcFemeninos.GenerateRandomNPC_Character(feetPosition, Quaternion.LookRotation(bodyForwardDirection, Vector3.up), out var _, out asCharacter);
				SceneManager.MoveGameObjectToScene(asCharacter.transform.gameObject, current.gameObject.scene);
				onLoading?.Invoke(asCharacter);
			}
			else if (MemoriaDeSujetosNpcFemenina.Contiene(GlobalSingletonV2<MemoriaJson>.instance, id.ToString()))
			{
				LoaderDeNpcFemeninos.ReadFromGameMemoryNPC_Character(id.ToString(), feetPosition, Quaternion.LookRotation(bodyForwardDirection, Vector3.up), out var _, out asCharacter);
				SceneManager.MoveGameObjectToScene(asCharacter.transform.gameObject, current.gameObject.scene);
				onLoading?.Invoke(asCharacter);
				IConjuntoDeRopa conjuntoDeRopa = LoaderDeNpcFemeninos.LoadFemaleRopaFromMemory(GlobalSingletonV2<MemoriaJson>.instance, id.ToString());
				IRopaManager componentInChildren = asCharacter.transform.GetComponentInChildren<IRopaManager>();
				if (componentInChildren != null && conjuntoDeRopa != null)
				{
					yield return componentInChildren.LoadConjuntoAsset(conjuntoDeRopa, removerExistentes: true);
				}
				else
				{
					Debug.LogError("cant load female outfit from memory, it was empty or null or no Manager found");
				}
			}
			else
			{
				Singleton<ModalWindow>.instance.AcumularErrores("NPC with the ID " + id.ToString() + " was not found in memory.");
				asCharacter = null;
			}
			yield return null;
			result?.Invoke(asCharacter as Character);
		}

		public void AddExtraComponentsAndConfigToPlayerCharacter()
		{
			Transform childNotNull = current.mainPlayerCharacter.transform.GetChildNotNull("ActividadLogic");
			childNotNull.GetComponentNotNull<CallBackAtEmocionesMaxValue>();
			childNotNull.GetComponentNotNull<CallBackAtPlacerMaxValueBuffer>();
		}

		public void AddExtraComponentsAndConfigToNonPlayerCharacter()
		{
			AsyncSingleton<RadialMenusForActivities>.instance.InitRadialMenusOnFemale(current.mainNonPlayerCharacter);
			for (int i = 0; i < m_configMaps.Length; i++)
			{
				m_configMaps[i]?.SetConfig(current.mainNonPlayerCharacter);
			}
			Transform childNotNull = current.mainNonPlayerCharacter.transform.GetChildNotNull("ActividadLogic");
			childNotNull.GetComponentNotNull<CallBackAtEmocionesMaxValue>();
			childNotNull.GetComponentNotNull<CallBackAtRageMaxValueBuffer>();
			childNotNull.GetComponentNotNull<CallBackAtPlacerMaxValueBuffer>();
			childNotNull.GetComponentNotNull<CallBackAtFearMaxValueBuffer>();
			childNotNull.GetComponentNotNull<CallBackAtDolorMaxValueBuffer>();
			childNotNull.GetComponentNotNull<CallBackAtDecepcionMaxValueBuffer>();
		}

		public void AddExtraComponentsAndConfigToCharacters()
		{
			AddExtraComponentsAndConfigToNonPlayerCharacter();
			AddExtraComponentsAndConfigToPlayerCharacter();
		}

		public bool TrySaveFemaleCharacterApparenceToMemory(Guid id)
		{
			if (!Singleton<CharacteresExistentesEnScena>.IsInScene)
			{
				return false;
			}
			AlteradoresDeAparienciaFemenina alteradoresDeAparienciaFemenina = Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponent<AlteradoresDeAparienciaFemenina>(id, includeInactive: true);
			if (alteradoresDeAparienciaFemenina == null || alteradoresDeAparienciaFemenina.mapaDeValores == null)
			{
				return false;
			}
			alteradoresDeAparienciaFemenina.Save();
			if (!LoaderDeNpcFemeninos.TryGetNPC(id, out var npc))
			{
				return false;
			}
			if (!(npc is ISujetoIdentificableNpc npc2))
			{
				return false;
			}
			LoaderDeNpcFemeninos.SaveApparenceToMemory(GlobalSingletonV2<MemoriaJson>.instance, npc2);
			return true;
		}

		public void OnEmotionMaxValue(Character onCharacter, Emocion emocion)
		{
			if (!(current == null) && emocion.reaccion.TryParse(out var emo))
			{
				if (onCharacter == current.mainNonPlayerCharacter)
				{
					current.OnNonPlayerMaxEmotionValue(emo);
				}
				else if (onCharacter == current.mainPlayerCharacter)
				{
					current.OnPlayerMaxEmotionValue(emo);
				}
			}
		}

		public bool OnEmotionMaxValueBuffer(Character onCharacter, Emocion emocion)
		{
			if (current == null)
			{
				return true;
			}
			if (!emocion.reaccion.TryParse(out var emo))
			{
				return true;
			}
			if (onCharacter == current.mainNonPlayerCharacter)
			{
				return current.OnNonPlayerMaxEmotionValueBuffer(emo);
			}
			if (onCharacter == current.mainPlayerCharacter)
			{
				return current.OnPlayerMaxEmotionValueBuffer(emo);
			}
			return true;
		}

		public IEnumerator CheckMainCamera()
		{
			if (!InstantiatedSingleton<MainCameraRig>.existeEnScena)
			{
				SceneManager.MoveGameObjectToScene(UnityEngine.Object.Instantiate(MapaSingleton<CharactersPrefabsGetter>.instance.cameraRig, Vector3.zero, Quaternion.identity), current.gameObject.scene);
				yield return null;
			}
			else
			{
				SceneManager.MoveGameObjectToScene(InstantiatedSingleton<MainCameraRig>.instance.gameObject, current.gameObject.scene);
			}
		}

		public IEnumerator LoadDefaultMaleCharacter(Vector3 feetPosition, Vector3 bodyForwardDirection, Action<Character> result)
		{
			while (!AsyncSingleton<RopaParaAvatarUnificado>.instanceInitiated)
			{
				yield return null;
			}
			yield return CheckMainCamera();
			ICharacterIdentificable male = LoaderDeNpcMasculinos.GetDefault(feetPosition, Quaternion.LookRotation(bodyForwardDirection, Vector3.up), disabled: true);
			SceneManager.MoveGameObjectToScene(male.transform.gameObject, current.gameObject.scene);
			yield return null;
			male.transform.gameObject.SetActive(value: true);
			result?.Invoke(male as Character);
		}

		public IEnumerator GenerarMaleCharacter(Vector3 feetPosition, Vector3 bodyForwardDirection, IMaleRandomGeneratorOverrider overrides, Action<Character> result, Action<Character> beforeAwake, string conjuntoID)
		{
			while (!AsyncSingleton<RopaParaAvatarUnificado>.instanceInitiated)
			{
				yield return null;
			}
			yield return CheckMainCamera();
			yield return GenerarMaleCharacterNoCamera(feetPosition, bodyForwardDirection, overrides, result, beforeAwake, conjuntoID);
		}

		private IEnumerator GenerarMaleCharacterNoCamera(Vector3 feetPosition, Vector3 bodyForwardDirection, IMaleRandomGeneratorOverrider overrides, Action<Character> result, Action<Character> beforeAwake, string conjuntoID)
		{
			string nuevoNombreCompleto;
			string nuevoNombre;
			string nuevoApellido;
			Guid ID;
			ICharacterIdentificable male = LoaderDeNpcMasculinos.GenerateRandomCharacter(feetPosition, Quaternion.LookRotation(bodyForwardDirection, Vector3.up), disabledAndNotBinded: true, out nuevoNombreCompleto, out nuevoNombre, out nuevoApellido, out ID, overrides, conjuntoID);
			SceneManager.MoveGameObjectToScene(male.transform.gameObject, current.gameObject.scene);
			beforeAwake?.Invoke(male as Character);
			yield return null;
			male.transform.gameObject.SetActive(value: true);
			male.Bind(nuevoNombreCompleto, nuevoNombre, nuevoApellido, ID);
			result?.Invoke(male as Character);
		}

		public IEnumerator LoadMaleCharacter(Guid id, Vector3 feetPosition, Vector3 bodyForwardDirection, Action<Character> result, Action<Character> beforeAwake, IMaleRandomGeneratorOverrider overriderIfGenerated = null)
		{
			while (!AsyncSingleton<RopaParaAvatarUnificado>.instanceInitiated)
			{
				yield return null;
			}
			yield return CheckMainCamera();
			if (id == Guid.Empty)
			{
				yield return GenerarMaleCharacterNoCamera(feetPosition, bodyForwardDirection, overriderIfGenerated, result, beforeAwake, null);
				yield break;
			}
			ICharacterIdentificable male;
			if (LoaderDeNpcMasculinos.MemoriaContiene(GlobalSingletonV2<MemoriaJson>.instance, id.ToString()))
			{
				male = LoaderDeNpcMasculinos.ReadFromMemoryCharacter(id.ToString(), feetPosition, Quaternion.LookRotation(bodyForwardDirection, Vector3.up), disabledAndNotBinded: true, out var nuevoNombreCompleto, out var nuevoNombre, out var nuevoApellido, out var ID);
				SceneManager.MoveGameObjectToScene(male.transform.gameObject, current.gameObject.scene);
				yield return null;
				male.transform.gameObject.SetActive(value: true);
				male.Bind(nuevoNombreCompleto, nuevoNombre, nuevoApellido, ID);
			}
			else
			{
				Singleton<ModalWindow>.instance.AcumularErrores("NPC with the ID " + id.ToString() + " was not found in memory.");
				male = null;
			}
			result?.Invoke(male as Character);
		}

		public void StartActividad(string actividadName, Type loaderType, Action<IActividadLoader> onLoaderInstantiated = null, Action<Exception> onEnded = null, bool requiresMainLogic = true)
		{
			if (isloadingActividad)
			{
				throw new InvalidOperationException();
			}
			TypeLoaderHandler loaderHandler = new TypeLoaderHandler(loaderType, onLoaderInstantiated);
			m_LoadActividadRutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate1, this, startActividadRutine(actividadName, loaderHandler, requiresMainLogic), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
			{
				OnEndedStartActividadRutine(owner, ended, error, onEnded);
			});
		}

		public void StartActividad<T_ActividadLoader>(string actividadName, Action<T_ActividadLoader> onLoaderInstantiated = null, Action<Exception> onEnded = null, bool requiresMainLogic = true) where T_ActividadLoader : MonoBehaviour, IActividadLoader
		{
			if (isloadingActividad)
			{
				throw new InvalidOperationException();
			}
			GenericLoaderHandler<T_ActividadLoader> loaderHandler = new GenericLoaderHandler<T_ActividadLoader>(onLoaderInstantiated);
			m_LoadActividadRutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate1, this, startActividadRutine(actividadName, loaderHandler, requiresMainLogic), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
			{
				OnEndedStartActividadRutine(owner, ended, error, onEnded);
			});
		}

		public IEnumerator StartActividadRutine<T_ActividadLoader>(string actividadName, Action<T_ActividadLoader> onLoaderInstantiated = null, Action<Exception> onEnded = null, bool requiresMainLogic = true) where T_ActividadLoader : MonoBehaviour, IActividadLoader
		{
			if (isloadingActividad)
			{
				throw new InvalidOperationException();
			}
			bool waiting = true;
			GenericLoaderHandler<T_ActividadLoader> loaderHandler = new GenericLoaderHandler<T_ActividadLoader>(onLoaderInstantiated);
			m_LoadActividadRutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate1, this, startActividadRutine(actividadName, loaderHandler, requiresMainLogic), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
			{
				waiting = false;
				OnEndedStartActividadRutine(owner, ended, error, onEnded);
			});
			while (waiting)
			{
				yield return null;
			}
		}

		public GlobalUpdater.Corrutina EndCurrentActividad(Action<Exception> onEnded = null)
		{
			if (isloadingActividad)
			{
				throw new InvalidOperationException();
			}
			m_LoadActividadRutina = GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate1, this, endCurrentActividadRutine(), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
			{
				OnEndedStartActividadRutine(owner, ended, error, onEnded);
			});
			return m_LoadActividadRutina;
		}

		public GlobalUpdater.Corrutina AbortarCurrentActividad(Action<Exception> onEnded = null)
		{
			Actividad.running?.OnAborted();
			return EndCurrentActividad(onEnded);
		}

		public float AddModelingExpToMainNonPlayer(float levels, out float totalEnMemoria)
		{
			string iD_UnicoString = current.mainNonPlayerCharacter.ID_UnicoString;
			float num = MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, iD_UnicoString, 0f);
			totalEnMemoria = num + levels;
			MemoriaDeSMAModelosFemeninas.SetModelingExp(GlobalSingletonV2<MemoriaJson>.instance, iD_UnicoString, totalEnMemoria);
			FemaleCharacterModelo componentEnRoot = current.mainNonPlayerCharacter.GetComponentEnRoot<FemaleCharacterModelo>();
			if (componentEnRoot == null)
			{
				return totalEnMemoria;
			}
			return componentEnRoot.GetModelingExp();
		}

		public float AddModelingExpToMainPlayer(float levels)
		{
			string iD_UnicoString = current.mainPlayerCharacter.ID_UnicoString;
			float num = MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, iD_UnicoString, 0f) + levels;
			MemoriaDeSMAModelosFemeninas.SetModelingExp(GlobalSingletonV2<MemoriaJson>.instance, iD_UnicoString, num);
			return num;
		}

		public float AddModelingExpToHeroPlayer(float levels)
		{
			string npcID = Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid().ToString();
			float num = MemoriaDeSMAModelosFemeninas.TryGetModelingExpNotModified(GlobalSingletonV2<MemoriaJson>.instance, npcID, 0f) + levels;
			MemoriaDeSMAModelosFemeninas.SetModelingExp(GlobalSingletonV2<MemoriaJson>.instance, npcID, num);
			return num;
		}

		public IEnumerator ShowDefaultEndSessionPanel(bool aborted, bool isActivity, float income, float activityExpGain, float activityExpTotal, float modelingExpGain, float modelingExpTotal, float managerExpGain, float managerExpTotal, float modelFatigueGain, float modelFatigueTotal, SceneCharacterFromToBuffAndDebuff BuffAndDebuffOnFrom, SceneCharacterFromToBuffAndDebuff BuffAndDebuffOnTo)
		{
			PanelSessionEnd panel = Singleton<PanelSessionEndGetter>.instance.panel;
			if (panel.isShowing)
			{
				panel.Clear();
			}
			string npcID = Singleton<CollecionDeCharacteresIDs>.instance.mainID.ToGuid().ToString();
			MemoriaDeNpc.TryGetNombres(GlobalSingletonV2<MemoriaJson>.instance, npcID, out var _, out var _, out var nombreCompleto);
			managerExpGain /= 10f;
			managerExpTotal /= 10f;
			if (MemoriaDeSMAModelosFemeninas.AceptoFotografias(GlobalSingletonV2<MemoriaJson>.instance, current.mainNonPlayerCharacter.ID_UnicoString))
			{
				modelingExpTotal += 1f;
			}
			PanelSessionEnd.LoadDataToModel(aborted, isActivity, income, current.mainNonPlayerCharacter.nombreCompleto, nombreCompleto, activityExpGain, activityExpTotal, modelingExpGain, modelingExpTotal, managerExpGain, managerExpTotal, modelFatigueGain, modelFatigueTotal, BuffAndDebuffOnFrom, BuffAndDebuffOnTo, panel.modelo);
			bool leaveClicked = false;
			Action value = delegate
			{
				panel.ClearLeaveCallBack();
				leaveClicked = true;
			};
			panel.onLeaveClicked += value;
			panel.CrearYDibujar();
			while (!leaveClicked)
			{
				yield return null;
			}
			panel.Clear();
		}

		public void FlagForceNoReciclarScenas()
		{
			m_FlagForceNoReciclarScenas = true;
		}

		private IEnumerator startActividadRutine(string actividadName, LoaderHandler loaderHandler, bool requiresMainLogic)
		{
			m_inputEnabled.valor.valor = false;
			m_playerInputEnabled.valor.valor = false;
			if (requiresMainLogic && SceneLoader.EscenaYaEstaCerrada(10))
			{
				SceneLoader.Pedido loadLogic = SceneLoader.Pedido.@default;
				loadLogic.scene.index = 10;
				loadLogic.doLoadOrDoUnload = true;
				Singleton<SceneLoader>.instance.AddPedido(loadLogic);
				while (!loadLogic.finalizado)
				{
					yield return null;
				}
			}
			Actividad lastRunning = Actividad.running;
			Actividad lastLoaded = Actividad.loaded;
			if (lastRunning != null)
			{
				yield return ConcludeAndEndActividad(lastRunning);
			}
			m_ActividadLogicTEMP = new GameObject(actividadName);
			Scene sceneByBuildIndex = SceneManager.GetSceneByBuildIndex(0);
			SceneManager.MoveGameObjectToScene(m_ActividadLogicTEMP, sceneByBuildIndex);
			bool lastActividadUnloaded = lastLoaded == null;
			IActividadLoader loader = loaderHandler.AddComponent(m_ActividadLogicTEMP);
			bool flag = lastRunning != null && loader.GetType() == lastRunning.loader.GetType();
			bool flag2 = !lastActividadUnloaded && lastLoaded.lightingAndGeometricsScene == lastLoaded.mainScene;
			bool loadedWasJobLoader = !lastActividadUnloaded && lastLoaded?.loader is JobActivityLoader;
			if ((m_FlagForceNoReciclarScenas || loader.noReciclarScenas || lastLoaded?.loader?.noReciclarScenas == true || flag || flag2 || loadedWasJobLoader) && !lastActividadUnloaded)
			{
				GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate3, this, UnLoadActividad(lastLoaded, null), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
				{
					lastActividadUnloaded = true;
					if (error != null)
					{
						throw error;
					}
				});
				lastLoaded = null;
				while (!lastActividadUnloaded)
				{
					yield return null;
				}
			}
			if (!loadedWasJobLoader && !lastActividadUnloaded && lastLoaded?.loader != null)
			{
				string nextActivityLigthingScenePath = null;
				bool finishLoadingLightingAndGeometricsPath = false;
				GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate3, this, loader.GetOrLoadLightingAndGeometricsPath(delegate(string r)
				{
					nextActivityLigthingScenePath = r;
				}), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
				{
					finishLoadingLightingAndGeometricsPath = true;
					if (error != null)
					{
						throw error;
					}
				});
				while (!finishLoadingLightingAndGeometricsPath)
				{
					yield return null;
				}
				if (nextActivityLigthingScenePath != lastLoaded.lightingAndGeometricsScene.path)
				{
					bool finishUnloadLigthingScene = false;
					GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate3, this, UnLoadLighting(lastLoaded), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
					{
						finishUnloadLigthingScene = true;
						if (error != null)
						{
							throw error;
						}
					});
					while (!finishUnloadLigthingScene)
					{
						yield return null;
					}
				}
			}
			m_FlagForceNoReciclarScenas = false;
			yield return loader.DoLoad();
			if (m_ActividadLogicTEMP.scene != loader.mainScene)
			{
				SceneManager.MoveGameObjectToScene(m_ActividadLogicTEMP, loader.mainScene);
			}
			Actividad actividad = loader.ProduceActividad();
			m_ActividadLogicTEMP = null;
			actividad.Init(loader);
			bool staredAndIntroduced = false;
			GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate2, this, DoStartAndIntroduceActividad(actividad), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
			{
				staredAndIntroduced = true;
				if (error != null)
				{
					throw error;
				}
			});
			if (!lastActividadUnloaded)
			{
				GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate3, this, UnLoadActividad(lastLoaded, actividad), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
				{
					lastActividadUnloaded = true;
					if (error != null)
					{
						throw error;
					}
				});
			}
			while (!staredAndIntroduced || !lastActividadUnloaded)
			{
				yield return null;
			}
		}

		private IEnumerator endCurrentActividadRutine()
		{
			m_inputEnabled.valor.valor = false;
			m_playerInputEnabled.valor.valor = false;
			Actividad running = Actividad.running;
			Actividad lastLoaded = Actividad.loaded;
			if (running != null)
			{
				yield return ConcludeAndEndActividad(running);
			}
			bool lastActividadUnloaded = true;
			if (lastLoaded != null)
			{
				lastActividadUnloaded = false;
				GlobalUpdater.instancia.StartCorrutinaOnEvent(GlobalUpdater.UpdateType.yielUpdate3, this, UnLoadActividad(lastLoaded, null), delegate(MonoBehaviour owner, ManualCorrutina ended, Exception error)
				{
					lastActividadUnloaded = true;
					if (error != null)
					{
						throw error;
					}
				});
			}
			while (!lastActividadUnloaded)
			{
				yield return null;
			}
		}

		private IEnumerator DoStartAndIntroduceActividad(Actividad actividad)
		{
			while (!AsyncSingleton<RopaParaAvatarUnificado>.instanceInitiated || !AsyncSingleton<RadialMenusForActivities>.instanceInitiated)
			{
				yield return null;
			}
			yield return actividad.DoStart();
			while (!AsyncSingleton<DialoguesForActivities>.instanceInitiated)
			{
				yield return null;
			}
			if (Singleton<InteraccionesEnScena>.IsInScene)
			{
				Singleton<InteraccionesEnScena>.instance.StartRecording();
			}
			yield return actividad.Introduce();
		}

		private IEnumerator ConcludeAndEndActividad(Actividad actividad)
		{
			yield return actividad.Conclude();
			if (Singleton<InteraccionesEnScena>.IsInScene)
			{
				Singleton<InteraccionesEnScena>.instance.EndRecordign();
			}
			Singleton<GameplayObjectives>.instance.UIPanel.Clear();
			yield return actividad.End();
		}

		private IEnumerator UnLoadLighting(Actividad toUnload)
		{
			if (toUnload.lightingAndGeometricsScene == toUnload.gameObject.scene || toUnload.lightingAndGeometricsScene == toUnload.loader.gameObject.scene)
			{
				Debug.LogError("cant unload lighting scene alone if its main scene");
			}
			else
			{
				yield return toUnload.loader.DoUnLoadLighting();
			}
		}

		private IEnumerator UnLoadActividad(Actividad toUnload, Actividad next)
		{
			bool actividadYLoaderEnDiferentesRoots = false;
			Scene sceneByBuildIndex = SceneManager.GetSceneByBuildIndex(0);
			SceneManager.MoveGameObjectToScene(toUnload.gameObject, sceneByBuildIndex);
			if (toUnload.gameObject != toUnload.loader.gameObject)
			{
				actividadYLoaderEnDiferentesRoots = true;
				SceneManager.MoveGameObjectToScene(toUnload.loader.gameObject, sceneByBuildIndex);
			}
			yield return null;
			yield return toUnload.loader.DoUnLoad(next?.loader);
			toUnload.OnUnLoadedByLoader();
			bool UnloadUnusedAssetsComplete = false;
			AsyncOperation a = SceneLoader.UnloadUnusedAssets();
			a.completed += delegate
			{
				UnloadUnusedAssetsComplete = true;
			};
			while (!UnloadUnusedAssetsComplete && !a.isDone)
			{
				yield return null;
			}
			UnityEngine.Object.Destroy(toUnload.gameObject);
			if (actividadYLoaderEnDiferentesRoots)
			{
				UnityEngine.Object.Destroy(toUnload.loader.gameObject);
			}
		}

		public void SetUIInputsActive(bool active)
		{
			m_inputEnabled.valor.valor = active;
		}

		private void OnEndedStartActividadRutine(MonoBehaviour owner, ManualCorrutina ended, Exception error, Action<Exception> onEnded)
		{
			m_inputEnabled.valor.valor = true;
			m_playerInputEnabled.valor.valor = true;
			m_LoadActividadRutina = null;
			if (m_ActividadLogicTEMP != null)
			{
				UnityEngine.Object.Destroy(m_ActividadLogicTEMP);
				m_ActividadLogicTEMP = null;
			}
			onEnded?.Invoke(error);
			if (error != null)
			{
				Singleton<ModalWindow>.instance.AcumularErrores(error);
			}
		}

		public void GetPreferredTreatmentForClientsWeights(Guid characterID, out float nonSexual, out float softCore, out float hardcore)
		{
			Personalidad personalidad = Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponent<Personalidad>(characterID, includeInactive: true);
			if (personalidad == null)
			{
				nonSexual = 0f;
				softCore = 0f;
				hardcore = 0f;
			}
			else
			{
				personalidad.GetPreferredTreatmentForClientsWeights(out nonSexual, out softCore, out hardcore);
			}
		}

		public void SetOutfit(Guid characterID, IConjuntoDeRopa outfit)
		{
			IRopaManager ropaManager = Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponent<IRopaManager>(characterID, includeInactive: true);
			if (ropaManager != null)
			{
				ropaManager.conjuntoToLoad = outfit;
			}
		}

		public IEnumerator SetOutfitAndWait(Guid characterID, IConjuntoDeRopa outfit, bool showLoadingScreen = true)
		{
			IRopaManager ropaManager = Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponent<IRopaManager>(characterID, includeInactive: true);
			if (ropaManager != null)
			{
				yield return ropaManager.LoadConjuntoAsset(outfit, removerExistentes: true, null, showLoadingScreen);
			}
		}

		public bool SinConjuntoCargadoNiCargando(Guid characterID, out IRopaManager ropaManager)
		{
			ropaManager = Singleton<CharacteresExistentesEnScena>.instance.FindSingleCachedComponent<IRopaManager>(characterID, includeInactive: true);
			if (ropaManager == null)
			{
				return true;
			}
			if (!ropaManager.isLoadingConjunto)
			{
				return ropaManager.loadedConjunto == null;
			}
			return false;
		}

		public bool SinConjuntoCargadoNiCargando(Guid characterID)
		{
			IRopaManager ropaManager;
			return SinConjuntoCargadoNiCargando(characterID, out ropaManager);
		}

		public void DropAllProps(Guid characterID)
		{
			ManosAgarrantesDeMaleChar manosAgarrantesDeMaleChar = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<ManosAgarrantesDeMaleChar>(characterID, includeInactive: false);
			if (manosAgarrantesDeMaleChar != null)
			{
				for (int i = 0; i < manosAgarrantesDeMaleChar.manos.Count; i++)
				{
					ManoAgarranteDeMaleChar manoAgarranteDeMaleChar = manosAgarrantesDeMaleChar.manos[i];
					if (manoAgarranteDeMaleChar != null)
					{
						IGrabableProp obj = ((manoAgarranteDeMaleChar.sosteniendoObj as Component) ? ((Component)manoAgarranteDeMaleChar.sosteniendoObj).GetComponentInParent<IGrabableProp>() : null);
						manoAgarranteDeMaleChar.DejarDeSostener();
						obj?.Drop();
					}
				}
			}
			DropSkeleton(characterID);
		}

		public void DropSkeleton(Guid characterID)
		{
			ManipuladorDeCustomPoseBones manipuladorDeCustomPoseBones = Singleton<CharacteresActivos>.instance.FindSingleCachedComponent<ManipuladorDeCustomPoseBones>(characterID, includeInactive: false);
			if (manipuladorDeCustomPoseBones != null)
			{
				manipuladorDeCustomPoseBones.Drop();
			}
		}

		public float CalculeModelingExp(float maxSessionExpGain, (Guid from, Guid to)? charactersOverrider = null)
		{
			if (maxSessionExpGain <= 0f)
			{
				return 0f;
			}
			if (current == null)
			{
				return 0f;
			}
			if (current.mainNonPlayerCharacter == null || current.mainPlayerCharacter == null)
			{
				return 0f;
			}
			if (interactions == null)
			{
				return 0f;
			}
			Guid guid = ((!charactersOverrider.HasValue || !(charactersOverrider.Value.from != Guid.Empty)) ? current.mainPlayerCharacter.ID_Unico : charactersOverrider.Value.from);
			Guid to = ((!charactersOverrider.HasValue || !(charactersOverrider.Value.to != Guid.Empty)) ? current.mainNonPlayerCharacter.ID_Unico : charactersOverrider.Value.to);
			ICharactersSceneInteractionsArchived mainArchivedInteractions = interactions.GetMainArchivedInteractions(guid, to);
			ICharactersSceneInteractions takingPlaceInteractions = interactions.GetTakingPlaceInteractions(guid, to);
			ICharactersSceneInteractionsArchived archivedInteractions = mainArchivedInteractions;
			float num = 0f + CalcularModelingScore(archivedInteractions, InterationReceivedType.expose, esConstante: true, esForzada: true, 0.1f) + CalcularModelingScore(archivedInteractions, InterationReceivedType.askToExpose, esConstante: false, esForzada: false, 0.1f) + CalcularModelingScore(archivedInteractions, InterationReceivedType.forcePose, esConstante: true, esForzada: true, 0.1f) + CalcularModelingScore(archivedInteractions, InterationReceivedType.askToPose, esConstante: true, esForzada: false, 0.1f) + CalcularModelingScore(archivedInteractions, InterationReceivedType.manipulateBody, esConstante: true, esForzada: true, 0.1f) + CalcularModelingScore(archivedInteractions, InterationReceivedType.guideBody, esConstante: true, esForzada: false, 0.1f) + CalcularModelingScore(archivedInteractions, InterationReceivedType.photoshoot, esConstante: false, esForzada: false, 0.15f);
			ICharactersSceneInteractions archivedInteractions2 = takingPlaceInteractions;
			return Mathf.Min((num + CalcularModelingScore(archivedInteractions2, InterationReceivedType.expose, esConstante: true, esForzada: true, 0.1f) + CalcularModelingScore(archivedInteractions2, InterationReceivedType.askToExpose, esConstante: false, esForzada: false, 0.1f) + CalcularModelingScore(archivedInteractions2, InterationReceivedType.forcePose, esConstante: true, esForzada: true, 0.1f) + CalcularModelingScore(archivedInteractions2, InterationReceivedType.askToPose, esConstante: true, esForzada: false, 0.1f) + CalcularModelingScore(archivedInteractions2, InterationReceivedType.manipulateBody, esConstante: true, esForzada: true, 0.1f) + CalcularModelingScore(archivedInteractions2, InterationReceivedType.guideBody, esConstante: true, esForzada: false, 0.1f) + CalcularModelingScore(archivedInteractions2, InterationReceivedType.photoshoot, esConstante: false, esForzada: false, 0.15f)) / 20f, maxSessionExpGain);
		}

		private float CalcularModelingScore(ICharactersSceneInteractions archivedInteractions, InterationReceivedType tipo, bool esConstante, bool esForzada, float scoreMod)
		{
			scoreMod *= (esConstante ? 0.1f : 1f);
			scoreMod *= (esForzada ? 10f : 1f);
			float num = 0f;
			archivedInteractions.Peek(TriggeringBodyPart.All, SensitiveBodyPart.All, tipo, Emotion.All, reachedMaxValue: false, out var interaction);
			num += (float)interaction.times * scoreMod * 0.1f;
			num += interaction.damagePercentageDone * scoreMod * 0.1f / 100f;
			for (int i = 0; i < SensitiveBodyPartHelper.facialParts.Count; i++)
			{
				SensitiveBodyPart toPart = SensitiveBodyPartHelper.facialParts[i];
				archivedInteractions.Peek(TriggeringBodyPart.All, toPart, tipo, Emotion.All, reachedMaxValue: false, out var interaction2);
				num += (float)interaction2.times * scoreMod * 0.25f;
				num += interaction2.damagePercentageDone * scoreMod * 0.25f / 100f;
			}
			for (int j = 0; j < SensitiveBodyPartHelper.breastParts.Count; j++)
			{
				SensitiveBodyPart toPart2 = SensitiveBodyPartHelper.breastParts[j];
				archivedInteractions.Peek(TriggeringBodyPart.All, toPart2, tipo, Emotion.All, reachedMaxValue: false, out var interaction3);
				num += (float)interaction3.times * scoreMod * 0.33f;
				num += interaction3.damagePercentageDone * scoreMod * 0.33f / 100f;
			}
			for (int k = 0; k < SensitiveBodyPartHelper.assParts.Count; k++)
			{
				SensitiveBodyPart toPart3 = SensitiveBodyPartHelper.assParts[k];
				archivedInteractions.Peek(TriggeringBodyPart.All, toPart3, tipo, Emotion.All, reachedMaxValue: false, out var interaction4);
				num += (float)interaction4.times * scoreMod * 0.5f;
				num += interaction4.damagePercentageDone * scoreMod * 0.5f / 100f;
			}
			for (int l = 0; l < SensitiveBodyPartHelper.crotchParts.Count; l++)
			{
				SensitiveBodyPart toPart4 = SensitiveBodyPartHelper.crotchParts[l];
				archivedInteractions.Peek(TriggeringBodyPart.All, toPart4, tipo, Emotion.All, reachedMaxValue: false, out var interaction5);
				num += (float)interaction5.times * scoreMod * 0.5f;
				num += interaction5.damagePercentageDone * scoreMod * 0.5f / 100f;
			}
			return num;
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "Show Current Activity EDIOR",
				editorTimeVisible = false
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			m_current_EDITOR_ONLY = current;
		}
	}
}
