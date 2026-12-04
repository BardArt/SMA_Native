using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Base.Plugins.Runtime;
using Assets.TValle.BeachGirl.Alteradores.Runtime.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Abstracts
{
	public abstract class MapaDeValoresDeAlteradoresBase : AplicableScriptable
	{
		[Header("Interactual Interface")]
		[SerializeField]
		private MapaDeValoresDeAlteradoresBase m_paraInteractuar;

		[Tooltip("0 es nada aleatorio, 1 es completamente aleatorio, 0.5 puede alejar el valor original 0.5 de distanica")]
		[Range(0f, 1f)]
		[SerializeField]
		private float m_paraCopiarRandomRange;

		protected Dictionary<string, ModificadoresDeAlterador> m_preparedAlteradoresDicc;

		public IReadOnlyDictionary<string, ModificadoresDeAlterador> preparedAlteradoresDicc => m_preparedAlteradoresDicc;

		protected abstract List<ModificadoresDeAlterador> alteradorModificadoresPropios { get; }

		public virtual void GenerarValores(IConjuntoDeAlteraciones admin)
		{
			IReadOnlyDictionary<string, Alterador> readOnlyDictionary = admin.ObtenerTodos();
			if (readOnlyDictionary == null || readOnlyDictionary.Count == 0)
			{
				throw new InvalidOperationException();
			}
			for (int num = alteradorModificadoresPropios.Count - 1; num >= 0; num--)
			{
				if (!readOnlyDictionary.ContainsKey(alteradorModificadoresPropios[num].alteradorName))
				{
					alteradorModificadoresPropios.RemoveAt(num);
				}
			}
			int num2 = -1;
			foreach (KeyValuePair<string, Alterador> item in readOnlyDictionary)
			{
				num2++;
				Alterador value = item.Value;
				string n = value.nombre;
				ModificadoresDeAlterador modificadoresDeAlterador = alteradorModificadoresPropios.FirstOrDefault((ModificadoresDeAlterador m) => m.alteradorName == n);
				if (modificadoresDeAlterador == null)
				{
					modificadoresDeAlterador = new ModificadoresDeAlterador();
					modificadoresDeAlterador.symetria = 0.666f;
					modificadoresDeAlterador.modificadores = new float[0];
					alteradorModificadoresPropios.Add(modificadoresDeAlterador);
				}
				modificadoresDeAlterador.alteradorName = n;
				modificadoresDeAlterador.index = num2;
			}
			HashSet<string> hashSet = new HashSet<string>();
			OnGenerandoValoresLoadAlteradoresExtra(hashSet);
			if (hashSet.Count > 0)
			{
				foreach (ModificadoresDeAlterador alteradorModificadoresPropio in alteradorModificadoresPropios)
				{
					hashSet.Remove(alteradorModificadoresPropio.alteradorName);
				}
				foreach (string item2 in hashSet)
				{
					num2++;
					alteradorModificadoresPropios.Add(new ModificadoresDeAlterador
					{
						alteradorName = item2,
						index = num2,
						modificadores = new float[0],
						symetria = 0.666f
					});
				}
			}
			alteradorModificadoresPropios.Sort((ModificadoresDeAlterador x, ModificadoresDeAlterador y) => x.index.CompareTo(y.index));
		}

		protected virtual void OnGenerandoValoresLoadAlteradoresExtra(ICollection<string> nombresExtra)
		{
		}

		public void PrepareAlteradoresDicc()
		{
			IReadOnlyList<ModificadoresDeAlterador> readOnlyList = ObtenerAlteradorModificadores();
			if (m_preparedAlteradoresDicc != null && m_preparedAlteradoresDicc.Keys.ScrambledAndCountEquals(readOnlyList, (ModificadoresDeAlterador a) => a.alteradorName))
			{
				return;
			}
			m_preparedAlteradoresDicc = new Dictionary<string, ModificadoresDeAlterador>(readOnlyList.Count);
			for (int num = 0; num < readOnlyList.Count; num++)
			{
				ModificadoresDeAlterador modificadoresDeAlterador = readOnlyList[num];
				try
				{
					m_preparedAlteradoresDicc.Add(modificadoresDeAlterador.alteradorName, modificadoresDeAlterador);
				}
				catch (Exception exception)
				{
					Debug.LogWarning("Error Ahead: lo mas probable es que key: " + modificadoresDeAlterador.alteradorName + ", ya estista en diccionario.", this);
					Debug.LogException(exception, this);
				}
			}
		}

		public void Randomizar(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults, TipoDeRandomizadoParaSujeto tipoDeRandomizado)
		{
			if (alteradoresDefaults == null)
			{
				throw new ArgumentNullException("alteradoresDefaults", "alteradoresDefaults null reference.");
			}
			if (m_preparedAlteradoresDicc == null)
			{
				Debug.LogError("Usar PrepareAlteradoresDicc() antes de usar randomizar y luego FinalizeAlteradoresDicc()", this);
			}
			switch (tipoDeRandomizado)
			{
			case TipoDeRandomizadoParaSujeto.guiada:
				OnRandomizarGuiada(alteradoresDefaults);
				break;
			case TipoDeRandomizadoParaSujeto.nerfed:
				OnRandomizarNerfed(alteradoresDefaults);
				break;
			case TipoDeRandomizadoParaSujeto.complete:
				OnRandomizarCompleta(alteradoresDefaults);
				break;
			default:
				throw new ArgumentOutOfRangeException(tipoDeRandomizado.ToString());
			}
		}

		protected abstract void OnRandomizarGuiada(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults);

		protected abstract void OnRandomizarNerfed(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults);

		protected abstract void OnRandomizarCompleta(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults);

		[Obsolete("ya no es necesario finalizar los alteradores preparados", true)]
		public void FinalizeAlteradoresDicc()
		{
			m_preparedAlteradoresDicc = null;
		}

		public abstract IReadOnlyList<ModificadoresDeAlterador> ObtenerAlteradorModificadores();

		public IReadOnlyList<ModificadoresDeAlterador> ObtenerClonesDeAlteradorModificadores()
		{
			IReadOnlyList<ModificadoresDeAlterador> readOnlyList = ObtenerAlteradorModificadores();
			ModificadoresDeAlterador[] array = new ModificadoresDeAlterador[readOnlyList.Count];
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				array[i] = readOnlyList[i].Copia();
			}
			return array;
		}

		public abstract void ReemplazarAlteradorModificadores(IReadOnlyList<ModificadoresDeAlterador> inyectados);

		[Obsolete("", true)]
		protected static void ValoresAleatorios(ModificadoresDeAlterador mods, float aleatoridadMod, Alterador alterador)
		{
			int num = alterador?.cantidadDeModificadores ?? 10;
			int num2 = 0;
			int num3 = num;
			if (mods.modificadores == null || mods.modificadores.Length != num)
			{
				if (mods.modificadores == null)
				{
					num2 = 0;
					mods.modificadores = new float[num];
				}
				else
				{
					num2 = mods.modificadores.Length;
					Array.Resize(ref mods.modificadores, num);
				}
			}
			for (int i = num2; i < num3; i++)
			{
				if (aleatoridadMod == 1f)
				{
					mods.modificadores[i] = UnityEngine.Random.value;
				}
				else
				{
					mods.modificadores[i] = Mathf.Lerp(mods.modificadores[i], UnityEngine.Random.value, aleatoridadMod);
				}
			}
		}

		protected static void RandomizadoParaModsDeIndices(IList<string> namesDeGrupo, float modificadorGeneral, IReadOnlyDictionary<string, ModificadoresDeAlterador> sources, IReadOnlyDictionary<string, ModificadoresDeAlterador> targets, HashSet<string> randomizados, float inPowerAbove, float outPowerBelow)
		{
			for (int i = 0; i < namesDeGrupo.Count; i++)
			{
				RandomizadoParaModDeIndices(namesDeGrupo[i], modificadorGeneral, sources, targets, randomizados, inPowerAbove, outPowerBelow);
			}
		}

		protected static void RandomizadoParaModDeIndices(string namesDeGrupo, float modificadorGeneral, IReadOnlyDictionary<string, ModificadoresDeAlterador> sources, IReadOnlyDictionary<string, ModificadoresDeAlterador> targets, HashSet<string> randomizados, float inPowerAbove, float outPowerBelow)
		{
			if (randomizados.Contains(namesDeGrupo))
			{
				Debug.LogError("Tratando de randomizar un item dos veces: " + namesDeGrupo);
				return;
			}
			if (!targets.TryGetValue(namesDeGrupo, out var value))
			{
				Debug.LogError("No se encontro modificador de alterador con nombre " + namesDeGrupo + " en targets");
				return;
			}
			if (!sources.TryGetValue(namesDeGrupo, out var value2))
			{
				Debug.LogError("No se encontro modificador de alterador con nombre " + namesDeGrupo + " en sources");
				return;
			}
			if (value == value2)
			{
				Debug.LogError("target y source son la misma instancia");
			}
			int num = Mathf.Min(value2.modificadores.Length, value.modificadores.Length);
			for (int i = 0; i < num; i++)
			{
				float defaultValue = value2.modificadores[i];
				value.modificadores[i] = RandomizadoNerfedParaIndexMods(defaultValue, value.indexCount, value.indexMaxCount, inPowerAbove, outPowerBelow, modificadorGeneral);
			}
			randomizados.Add(namesDeGrupo);
		}

		protected static void RandomizarModificadoresDeAlterador(ModificadoresDeAlterador target)
		{
			for (int i = 0; i < target.modificadores.Length; i++)
			{
				target.modificadores[i] = UnityEngine.Random.value;
			}
		}

		public static float Randomizado()
		{
			return UnityEngine.Random.value;
		}

		protected static void RandomizarNerfedModificadoresDeAlterador(ModificadoresDeAlterador source, ModificadoresDeAlterador target, float inPowerAbove, float outPowerBelow, float aleatoridadMod)
		{
			int num = Mathf.Min(source.modificadores.Length, target.modificadores.Length);
			for (int i = 0; i < num; i++)
			{
				float defaultValue = source.modificadores[i];
				target.modificadores[i] = RandomizadoNerfed(defaultValue, inPowerAbove, outPowerBelow, aleatoridadMod);
			}
		}

		public static float RandomizadoNerfed(float defaultValue, float inPowerAbove, float outPowerBelow, float aleatoridadMod, float minMod = 0f, float maxMod = 1f, float maxDistance = 1f)
		{
			float b = Mathf.Clamp(UnityEngine.Random.value.OutInPow01(minMod, maxMod, inPowerAbove, outPowerBelow, defaultValue), defaultValue - maxDistance, defaultValue + maxDistance);
			return Mathf.Lerp(defaultValue, b, aleatoridadMod);
		}

		public static float RandomizadoNerfedParaIndexMods(float defaultValue, int count, int maxCount, float inPowerAbove, float outPowerBelow, float aleatoridadMod, float minMod = 0f, float maxMod = 1f, float maxDistance = 1f)
		{
			if (count > maxCount)
			{
				throw new OverflowException("el count es mayor al maxcount, usar otro alterador con mas capacidad");
			}
			int num = count - 1;
			float num2 = (float)num / (float)maxCount;
			if (defaultValue <= num2)
			{
				defaultValue = Mathf.InverseLerp(0f, num2, defaultValue);
			}
			float b = Mathf.Clamp(UnityEngine.Random.value.OutInPow01(minMod, maxMod, inPowerAbove, outPowerBelow, defaultValue), defaultValue - maxDistance, defaultValue + maxDistance);
			float t = Mathf.Lerp(defaultValue, b, aleatoridadMod);
			return (float)Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(0f, num, t)), 0, num) / (float)maxCount;
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton1()
		{
			if (m_paraInteractuar == null)
			{
				return null;
			}
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Copiar Reemplazando Todos",
				playTimeVisible = false
			};
		}

		protected sealed override void OnAplicar1()
		{
			base.OnAplicar1();
			alteradorModificadoresPropios.Clear();
			IReadOnlyList<ModificadoresDeAlterador> readOnlyList = m_paraInteractuar.ObtenerAlteradorModificadores();
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				ModificadoresDeAlterador otro = readOnlyList[i];
				ModificadoresDeAlterador modificadoresDeAlterador = new ModificadoresDeAlterador();
				modificadoresDeAlterador.CopiarDesde(otro, m_paraCopiarRandomRange);
				alteradorModificadoresPropios.Add(modificadoresDeAlterador);
			}
			TValleEditorTools.SetDirty(this);
		}

		protected sealed override CustomMonobehaviourBotonConfig Boton2()
		{
			if (m_paraInteractuar == null)
			{
				return null;
			}
			return new CustomMonobehaviourBotonConfig
			{
				confirmar = true,
				text = "Comparar Existentes",
				playTimeVisible = false
			};
		}

		protected sealed override void OnAplicar2()
		{
			base.OnAplicar2();
			HashSet<string> hashSet = new HashSet<string>();
			IReadOnlyList<ModificadoresDeAlterador> readOnlyList = ObtenerAlteradorModificadores();
			IReadOnlyList<ModificadoresDeAlterador> readOnlyList2 = m_paraInteractuar.ObtenerAlteradorModificadores();
			foreach (ModificadoresDeAlterador item in readOnlyList)
			{
				hashSet.Add(item.alteradorName);
			}
			foreach (ModificadoresDeAlterador item2 in readOnlyList2)
			{
				hashSet.Add(item2.alteradorName);
			}
			HashSet<string> hashSet2 = new HashSet<string>(hashSet);
			foreach (ModificadoresDeAlterador item3 in readOnlyList2)
			{
				hashSet2.Remove(item3.alteradorName);
			}
			HashSet<string> hashSet3 = new HashSet<string>(hashSet);
			foreach (ModificadoresDeAlterador item4 in readOnlyList)
			{
				hashSet3.Remove(item4.alteradorName);
			}
			foreach (string item5 in hashSet3)
			{
				Debug.Log("mapa:" + base.name + " no contiene alterados: " + item5, this);
			}
			foreach (string item6 in hashSet2)
			{
				Debug.Log("mapa:" + m_paraInteractuar.name + " no contiene alterados: " + item6, m_paraInteractuar);
			}
		}

		public static void RandomizarNerfedDefaultMethod(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults, IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador)
		{
			foreach (KeyValuePair<string, ModificadoresDeAlterador> item in modificadoresDeAlterador)
			{
				if (!alteradoresDefaults.TryGetValue(item.Key, out var value))
				{
					Debug.LogWarning("No se encontro modificador de alterador con nombre " + item.Key + " en sources");
					continue;
				}
				ModificadoresDeAlterador value2 = item.Value;
				float num = 3f;
				float num2 = 3f;
				float num3 = 0.3f;
				if (value2.sensible)
				{
					num += 1f;
					num2 += 1f;
					num3 *= 0.666f;
				}
				if (value2.volatil)
				{
					num -= 1f;
					num2 -= 1f;
					num3 /= 0.666f;
				}
				int num4 = Mathf.Min(value.modificadores.Length, value2.modificadores.Length);
				for (int i = 0; i < num4; i++)
				{
					if (value2.indexCount <= 0 || value2.indexMaxCount <= 0)
					{
						value2.modificadores[i] = RandomizadoNerfed(value.modificadores[i], num, num2, 1f, 0f, 1f, num3);
					}
					else
					{
						value2.modificadores[i] = RandomizadoNerfedParaIndexMods(value.modificadores[i], value2.indexCount, value2.indexMaxCount, num, num2, 1f, 0f, 1f, num3);
					}
				}
			}
		}

		public static void RandomizarDefaultMethod(IReadOnlyDictionary<string, ModificadoresDeAlterador> alteradoresDefaults, IReadOnlyDictionary<string, ModificadoresDeAlterador> modificadoresDeAlterador)
		{
			foreach (KeyValuePair<string, ModificadoresDeAlterador> item in modificadoresDeAlterador)
			{
				for (int i = 0; i < item.Value.modificadores.Length; i++)
				{
					item.Value.modificadores[i] = UnityEngine.Random.value;
				}
			}
		}
	}
}
