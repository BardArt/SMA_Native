using System;
using System.Globalization;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.Memorias.JsonMemorias.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Memorias
{
	[MemoriaRelatedBehaviour]
	public abstract class MemoriaDeCharacterBase : AplicableBehaviour
	{
		[NonSerialized]
		private JsonMemoryNode m_memoria;

		protected Character m_Character;

		[SerializeField]
		[TextArea]
		private string m_memoriaEditorDebug;

		public static string defaultRuta => "root/NPC/";

		public IJsonMemoryNodeReadOnly memoriaReadOnly => m_memoria;

		public string ID => m_Character.ID_Unico.ToString();

		public string ruta => defaultRuta;

		public abstract string selfMemKeyName { get; }

		public abstract bool permanente { get; }

		public Character owner => m_Character;

		[Obsolete("", true)]
		protected string rutaCompleta => ruta + ID + "/Memorias" + (string.IsNullOrWhiteSpace(selfMemKeyName) ? string.Empty : ("/" + selfMemKeyName));

		public event Action<MemoriaDeCharacterBase> loaded;

		public event Action<MemoriaDeCharacterBase> saving;

		public static string GetRutaCompleta(string defaultRuta, string characterID, string selfMemKeyName)
		{
			return defaultRuta + characterID + "/Memorias" + (string.IsNullOrWhiteSpace(selfMemKeyName) ? string.Empty : ("/" + selfMemKeyName));
		}

		public static IJsonMemoryNode GetPermanentMemoria(string rutaCompleta)
		{
			return GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(rutaCompleta, crear: true);
		}

		protected string GenerarRutaCompleta()
		{
			return GetRutaCompleta(ruta, ID, selfMemKeyName);
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			Character obj = m_Character ?? throw new ArgumentNullException("memChar", "memChar null reference.");
			m_Character.charMemoryOnLoad += M_Character_memoryOnLoad;
			((ICharacterGuardableToMemory)obj).memoryOnLoad += MemChar_memoryOnLoad;
			((ICharacterGuardableToMemory)obj).memoryOnSave += MemChar_memoryOnSave;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			ICharacterGuardableToMemory character = m_Character;
			if (character != null)
			{
				character.memoryOnSave -= MemChar_memoryOnSave;
				character.memoryOnLoad -= MemChar_memoryOnLoad;
			}
		}

		private void M_Character_memoryOnLoad(Character obj)
		{
			if (m_memoria == null)
			{
				if (permanente)
				{
					m_memoria = (JsonMemoryNode)GetPermanentMemoria(GenerarRutaCompleta());
				}
				else
				{
					m_memoria = (JsonMemoryNode)new MemoriaJsonGenerica().root;
				}
				OnLoadMemory(m_memoria);
				this.loaded?.Invoke(this);
			}
		}

		private void MemChar_memoryOnLoad(object fromMemory, ICharacterGuardableToMemory character)
		{
			if (m_memoria == null && fromMemory is IMemoria memoria)
			{
				if (permanente)
				{
					m_memoria = (JsonMemoryNode)memoria.LeerDeep(GenerarRutaCompleta(), crear: true);
				}
				else
				{
					m_memoria = (JsonMemoryNode)new MemoriaJsonGenerica().root;
				}
				OnLoadMemory(m_memoria);
				this.loaded?.Invoke(this);
			}
		}

		private void MemChar_memoryOnSave(object toMemory, ICharacterGuardableToMemory character)
		{
			if (permanente)
			{
				JsonMemoryNode memoria = m_memoria;
				JsonMemoryNode jsonMemoryNode = null;
				if (toMemory is IMemoria memoria2)
				{
					jsonMemoryNode = (JsonMemoryNode)memoria2.LeerDeep(GenerarRutaCompleta(), crear: true);
				}
				if (memoria == jsonMemoryNode)
				{
					jsonMemoryNode = null;
				}
				bool flag = false;
				if (memoria != null)
				{
					OnSavingMemory(memoria);
					flag = true;
				}
				if (jsonMemoryNode != null)
				{
					OnSavingMemory(jsonMemoryNode);
					flag = true;
				}
				if (flag)
				{
					this.saving?.Invoke(this);
				}
			}
		}

		public static bool PersonajeExiste(IMemoria memoria, string charID)
		{
			if (memoria == null)
			{
				throw new ArgumentNullException("memoria", "memoria null reference.");
			}
			if (string.IsNullOrEmpty(charID))
			{
				return false;
			}
			string nodeRuta = defaultRuta + charID;
			return memoria.LeerDeep(nodeRuta) != null;
		}

		public static bool PersonajeExisteAndLog(IMemoria memoria, string nodeId, string charID)
		{
			if (!PersonajeExiste(memoria, charID))
			{
				Debug.Log("character " + charID + " no longer exists, memory " + nodeId + " referring to this character was erased");
				return false;
			}
			return true;
		}

		protected abstract void OnLoadMemory(JsonMemoryNode fromMemory);

		protected abstract void OnSavingMemory(JsonMemoryNode toMemory);

		public static JsonMemoryNode GetMemoriaNonVolatil(string personajeID, string ruta)
		{
			if (ruta == null)
			{
				ruta = defaultRuta;
			}
			return (JsonMemoryNode)GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(ruta + personajeID + "/Memorias", crear: true);
		}

		public static JsonMemoryNode GetChildMemoriaNonVolatil(string personajeID, string childKeyName, string ruta, string preRuta, string postRuta)
		{
			if (ruta == null)
			{
				ruta = defaultRuta;
			}
			if (string.IsNullOrWhiteSpace(postRuta) && string.IsNullOrWhiteSpace(preRuta))
			{
				return (JsonMemoryNode)GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(ruta + personajeID + "/Memorias/" + childKeyName, crear: true);
			}
			if (string.IsNullOrWhiteSpace(postRuta))
			{
				return (JsonMemoryNode)GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(ruta + personajeID + "/Memorias/" + preRuta + "/" + childKeyName, crear: true);
			}
			if (string.IsNullOrWhiteSpace(preRuta))
			{
				return (JsonMemoryNode)GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(ruta + personajeID + "/Memorias/" + childKeyName + "/" + postRuta, crear: true);
			}
			return (JsonMemoryNode)GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(ruta + personajeID + "/Memorias/" + preRuta + "/" + childKeyName + "/" + postRuta, crear: true);
		}

		public static void BorrarFromNonVolatil(string personajeID, string childKey, string dataKey, string ruta = null, string preRuta = null, string postRuta = null)
		{
			JsonMemoryNode childMemoriaNonVolatil = GetChildMemoriaNonVolatil(personajeID, childKey, ruta, preRuta, postRuta);
			if (childMemoriaNonVolatil.FindData(dataKey) != null)
			{
				childMemoriaNonVolatil.RemoverData(dataKey);
			}
		}

		public static void BorrarChildFromNonVolatil(string personajeID, string childKey, string ruta = null)
		{
			JsonMemoryNode memoriaNonVolatil = GetMemoriaNonVolatil(personajeID, ruta);
			JsonMemoryNode jsonMemoryNode = memoriaNonVolatil.FindChild(childKey);
			if (jsonMemoryNode != null)
			{
				memoriaNonVolatil.RemoverChild(jsonMemoryNode);
			}
		}

		public static void RegistrarToNonVolatil(string personajeID, string childKey, string dataKey, string data, string ruta = null, string preRuta = null, string postRuta = null)
		{
			GetChildMemoriaNonVolatil(personajeID, childKey, ruta, preRuta, postRuta).AddData(dataKey, data);
		}

		public static void RegistrarToNonVolatil(string personajeID, string childKey, string dataKey, float data, string ruta = null, string preRuta = null, string postRuta = null)
		{
			GetChildMemoriaNonVolatil(personajeID, childKey, ruta, preRuta, postRuta).AddData(dataKey, data);
		}

		public static void RegistrarToNonVolatil(string personajeID, string childKey, string dataKey, int data, string ruta = null, string preRuta = null, string postRuta = null)
		{
			GetChildMemoriaNonVolatil(personajeID, childKey, ruta, preRuta, postRuta).AddData(dataKey, data);
		}

		public static void RegistrarToNonVolatil(string personajeID, string childKey, string dataKey, bool data, string ruta = null, string preRuta = null, string postRuta = null)
		{
			GetChildMemoriaNonVolatil(personajeID, childKey, ruta, preRuta, postRuta).AddData(dataKey, data);
		}

		public static string LeerFromNonVolatil(string personajeID, string childKey, string dataKey, string ruta = null, string preRuta = null, string postRuta = null)
		{
			return GetChildMemoriaNonVolatil(personajeID, childKey, ruta, preRuta, postRuta)?.FindData(dataKey);
		}

		public static float LeerFloatFromNonVolatil(string personajeID, string childKey, string dataKey, float defaultValue, string ruta = null, string preRuta = null, string postRuta = null)
		{
			return GetChildMemoriaNonVolatil(personajeID, childKey, ruta, preRuta, postRuta)?.FindDataFloat(dataKey, defaultValue) ?? defaultValue;
		}

		public static int LeerIntFromNonVolatil(string personajeID, string childKey, string dataKey, int defaultValue, string ruta = null, string preRuta = null, string postRuta = null)
		{
			return GetChildMemoriaNonVolatil(personajeID, childKey, ruta, preRuta, postRuta)?.FindDataInt(dataKey, defaultValue) ?? defaultValue;
		}

		public static bool LeerBooleanFromNonVolatil(string personajeID, string childKey, string dataKey, bool defaultValue, string ruta = null, string preRuta = null, string postRuta = null)
		{
			return GetChildMemoriaNonVolatil(personajeID, childKey, ruta, preRuta, postRuta)?.FindDataBool(dataKey, defaultValue) ?? defaultValue;
		}

		public static void Borrar(MemoriaDeCharacterBase memoria, string childKey, string dataKey)
		{
			JsonMemoryNode jsonMemoryNode = memoria.m_memoria.FindChildNotNull(childKey);
			if (jsonMemoryNode.FindData(dataKey) != null)
			{
				jsonMemoryNode.RemoverData(dataKey);
			}
		}

		public static void Registrar(MemoriaDeCharacterBase memoria, string childKey, string dataKey, string data)
		{
			memoria.m_memoria.FindChildNotNull(childKey).AddData(dataKey, data);
		}

		public static void Registrar(MemoriaDeCharacterBase memoria, string childKey, string dataKey, float data)
		{
			memoria.m_memoria.FindChildNotNull(childKey).AddData(dataKey, data);
		}

		public static void Registrar(MemoriaDeCharacterBase memoria, string childKey, string dataKey, int data)
		{
			memoria.m_memoria.FindChildNotNull(childKey).AddData(dataKey, data);
		}

		public static void Registrar(MemoriaDeCharacterBase memoria, string childKey, string dataKey, bool data)
		{
			memoria.m_memoria.FindChildNotNull(childKey).AddData(dataKey, data);
		}

		public static string Leer(MemoriaDeCharacterBase memoria, string childKey, string dataKey)
		{
			return memoria.m_memoria.FindChild(childKey)?.FindData(dataKey);
		}

		public static float LeerFloat(MemoriaDeCharacterBase memoria, string childKey, string dataKey, float defaultValue)
		{
			return memoria.m_memoria.FindChild(childKey)?.FindDataFloat(dataKey, defaultValue) ?? defaultValue;
		}

		public static int LeerInt(MemoriaDeCharacterBase memoria, string childKey, string dataKey, int defaultValue)
		{
			return memoria.m_memoria.FindChild(childKey)?.FindDataInt(dataKey, defaultValue) ?? defaultValue;
		}

		public static bool LeerBoolean(MemoriaDeCharacterBase memoria, string childKey, string dataKey, bool defaultValue)
		{
			return memoria.m_memoria.FindChild(childKey)?.FindDataBool(dataKey, defaultValue) ?? defaultValue;
		}

		private static void Leer(string nodeId, ref IJsonMemoryNode node, bool crear = false)
		{
			if (nodeId == null || node == null)
			{
				throw new NotSupportedException();
			}
			if (!(string.Empty == nodeId))
			{
				if (!crear)
				{
					node = (IJsonMemoryNode)node.FindChild(nodeId);
				}
				else
				{
					node = (IJsonMemoryNode)node.FindChildNotNull(nodeId);
				}
			}
		}

		public static IJsonMemoryNode LeerDeep(MemoriaDeCharacterBase memoria, string nodeRuta, bool crear = false)
		{
			IJsonMemoryNode node = memoria.m_memoria;
			if (string.IsNullOrWhiteSpace(nodeRuta))
			{
				return node;
			}
			string[] array = nodeRuta.Split('/');
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if ((i != 0 || !(text == "root") || !(node.nodeID == text)) && !string.IsNullOrEmpty(text))
				{
					Leer(text, ref node, crear);
					if (node == null)
					{
						return null;
					}
				}
			}
			return node;
		}

		public static string LeerDeep(MemoriaDeCharacterBase memoria, string ruta, string dataKey)
		{
			return LeerDeep(memoria, ruta)?.FindData(dataKey);
		}

		public static float LeerDeepFloat(MemoriaDeCharacterBase memoria, string ruta, string dataKey, float defaultValue)
		{
			return LeerDeep(memoria, ruta)?.FindDataFloat(dataKey, defaultValue) ?? defaultValue;
		}

		public static int LeerDeepInt(MemoriaDeCharacterBase memoria, string ruta, string dataKey, int defaultValue)
		{
			return LeerDeep(memoria, ruta)?.FindDataInt(dataKey, defaultValue) ?? defaultValue;
		}

		public static bool LeerDeepBoolean(MemoriaDeCharacterBase memoria, string ruta, string dataKey, bool defaultValue)
		{
			return LeerDeep(memoria, ruta)?.FindDataBool(dataKey, defaultValue) ?? defaultValue;
		}

		public static void RegistrarDeep(MemoriaDeCharacterBase memoria, string ruta, string dataKey, string data)
		{
			LeerDeep(memoria, ruta, crear: true).AddData(dataKey, data);
		}

		public static void RegistrarDeep(MemoriaDeCharacterBase memoria, string ruta, string dataKey, float data)
		{
			LeerDeep(memoria, ruta, crear: true).AddData(dataKey, data);
		}

		public static void RegistrarDeep(MemoriaDeCharacterBase memoria, string ruta, string dataKey, int data)
		{
			LeerDeep(memoria, ruta, crear: true).AddData(dataKey, data);
		}

		public static void RegistrarDeep(MemoriaDeCharacterBase memoria, string ruta, string dataKey, bool data)
		{
			LeerDeep(memoria, ruta, crear: true).AddData(dataKey, data);
		}

		public static void RegistrarCantidadPlus(MemoriaDeCharacterBase memoria, string childKey, string dataKey)
		{
			JsonMemoryNode jsonMemoryNode = memoria.m_memoria.FindChildNotNull(childKey);
			string text = jsonMemoryNode.FindData(dataKey);
			if (text == null)
			{
				jsonMemoryNode.AddData(dataKey, 1);
			}
			else
			{
				jsonMemoryNode.AddData(dataKey, Convert.ToInt32(text, CultureInfo.InvariantCulture) + 1);
			}
		}

		public static void RegistrarCantidadPlus(MemoriaDeCharacterBase memoria, string childKey, string dataKey, int cantidadAdd)
		{
			JsonMemoryNode jsonMemoryNode = memoria.m_memoria.FindChildNotNull(childKey);
			string text = jsonMemoryNode.FindData(dataKey);
			if (text == null)
			{
				jsonMemoryNode.AddData(dataKey, cantidadAdd);
			}
			else
			{
				jsonMemoryNode.AddData(dataKey, Convert.ToInt32(text, CultureInfo.InvariantCulture) + cantidadAdd);
			}
		}

		public static bool CantidadFueRegistrada(MemoriaDeCharacterBase memoria, string childKey, string dataKey)
		{
			return CantidadRegistrada(memoria, childKey, dataKey) > 0;
		}

		public static int CantidadRegistrada(MemoriaDeCharacterBase memoria, string childKey, string dataKey)
		{
			JsonMemoryNode jsonMemoryNode = memoria.m_memoria.FindChild(childKey);
			if (jsonMemoryNode == null)
			{
				return 0;
			}
			string text = jsonMemoryNode.FindData(dataKey);
			if (text == null)
			{
				return 0;
			}
			return Convert.ToInt32(text);
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Borrar Todo",
				editorTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			m_memoria.RemoverChildAll();
			m_memoria.RemoverDataAll();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Ver Memoria",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			m_memoriaEditorDebug = JsonUtility.ToJson(m_memoria, prettyPrint: true);
		}

		protected override CustomMonobehaviourBotonConfig Boton4()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Simular Save Memoria",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar4()
		{
			base.OnAplicar4();
			JsonMemoryNode jsonMemoryNode = (JsonMemoryNode)GetPermanentMemoria(GenerarRutaCompleta());
			OnSavingMemory(jsonMemoryNode);
			m_memoriaEditorDebug = JsonUtility.ToJson(jsonMemoryNode, prettyPrint: true);
		}

		protected override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Simular Load Memoria",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar5();
			JsonMemoryNode jsonMemoryNode = (JsonMemoryNode)GetPermanentMemoria(GenerarRutaCompleta());
			OnLoadMemory(jsonMemoryNode);
			m_memoriaEditorDebug = JsonUtility.ToJson(jsonMemoryNode, prettyPrint: true);
		}
	}
}
