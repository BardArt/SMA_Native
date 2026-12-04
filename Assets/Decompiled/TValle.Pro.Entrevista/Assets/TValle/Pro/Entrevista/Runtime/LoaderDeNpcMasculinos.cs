using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Base.Plugins.Runtime;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.BeachGirl.Characters.Male.Runtime.Memoria;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets.TValle.Pro.Entrevista.Runtime.General.Clases;
using Assets.TValle.Pro.Entrevista.Runtime.General.Memoria;
using Assets.TValle.Tools.Runtime.SMA.Jobs;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Globales;
using Assets._ReusableScripts.CuchiCuchi._CharactersBasics.Mapas;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Mapas;
using Assets._ReusableScripts.Globales.Updater;
using Assets._ReusableScripts.Memorias.JsonMemorias;
using Assets._ReusableScripts.NPCs;
using RandomNameGeneratorLibrary;
using RootMotion;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime
{
	public static class LoaderDeNpcMasculinos
	{
		public struct RandomGeneratorOverrider : IMaleRandomGeneratorOverrider
		{
			private IMaleRandomGeneratorOverrider delete;

			public float? s;

			public float? v;

			public float? h;

			public float? fat;

			public float? thin;

			public float? muscle;

			public float? old;

			public float? height;

			public float? package;

			public float? dickSize;

			public float? dickGirth;

			public float? dickStiffness;

			public float? money;

			public float? clothes;

			public float? pleasureGain;

			public float? pleasureInterExp;

			public float? pleasureInterInc;

			public float? pleasureMaxValue;

			public float? eyacTimes;

			public float? eyacAmount;

			public float? moneyMod;

			float? IMaleRandomGeneratorOverrider.s => s;

			float? IMaleRandomGeneratorOverrider.v => v;

			float? IMaleRandomGeneratorOverrider.h => h;

			float? IMaleRandomGeneratorOverrider.fat => fat;

			float? IMaleRandomGeneratorOverrider.thin => thin;

			float? IMaleRandomGeneratorOverrider.muscle => muscle;

			float? IMaleRandomGeneratorOverrider.old => old;

			float? IMaleRandomGeneratorOverrider.height => height;

			float? IMaleRandomGeneratorOverrider.package => package;

			float? IMaleRandomGeneratorOverrider.dickSize => dickSize;

			float? IMaleRandomGeneratorOverrider.dickGirth => dickGirth;

			float? IMaleRandomGeneratorOverrider.dickStiffness => dickStiffness;

			float? IMaleRandomGeneratorOverrider.money => money;

			float? IMaleRandomGeneratorOverrider.clothes => clothes;

			float? IMaleRandomGeneratorOverrider.pleasureGain => pleasureGain;

			float? IMaleRandomGeneratorOverrider.pleasureInterExp => pleasureInterExp;

			float? IMaleRandomGeneratorOverrider.pleasureInterInc => pleasureInterInc;

			float? IMaleRandomGeneratorOverrider.pleasureMaxValue => pleasureMaxValue;

			float? IMaleRandomGeneratorOverrider.eyacTimes => eyacTimes;

			float? IMaleRandomGeneratorOverrider.eyacAmount => eyacAmount;
		}

		private static System.Random m_randomGen = new System.Random(Guid.NewGuid().GetHashCode());

		public const float MinMoney = 150f;

		public const float MedMoney = 750f;

		public const float MaxMoney = 2500f;

		public static void DestroyCharacter(string npcID)
		{
			UnityEngine.Object.Destroy(Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<NPC_to_Character>.instance.TryGet(npcID).GetComponentInParent<ICharacterRoot>().transform.gameObject);
		}

		public static void EraseNPCFromMemory(string npcID)
		{
			MaleCharAparienciaMemory.Borrar(npcID);
			MaleCharAparienciaMemory.BorrarPleasure(npcID);
			MaleCharAparienciaMemory.BorrarEyaculation(npcID);
			MaleCharRopaMemory.Borrar(npcID);
			CharacterWallet.Borrar(npcID);
			string nodeRuta = "root/NPC/" + npcID;
			GlobalSingletonV2<MemoriaJson>.instance.RemoverDeep(nodeRuta);
		}

		public static bool MemoriaContiene(IMemoria memoria, string npcID)
		{
			if (string.IsNullOrEmpty(npcID))
			{
				return false;
			}
			string nodeRuta = "root/NPC/" + npcID;
			return memoria.LeerDeep(nodeRuta) != null;
		}

		public static ICharacterIdentificable ReadFromMemoryCharacter(string npcID, Vector3 position, Quaternion rotation, bool disabledAndNotBinded, out string nuevoNombreCompleto, out string nuevoNombre, out string nuevoApellido, out Guid ID)
		{
			if (!MemoriaContiene(GlobalSingletonV2<MemoriaJson>.instance, npcID))
			{
				throw new InvalidOperationException(npcID + " NPC is not in memory");
			}
			ICharacterIdentificable characterIdentificable = GetDefault(position, rotation, disabledAndNotBinded);
			string nodeRuta = "root/NPC/" + npcID;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta);
			nuevoNombre = jsonMemoryNode.FindData("Nombre");
			nuevoApellido = jsonMemoryNode.FindData("Apellido");
			nuevoNombreCompleto = nuevoNombre + " " + nuevoApellido;
			ID = Guid.Parse(npcID);
			if (!disabledAndNotBinded)
			{
				characterIdentificable.Bind(nuevoNombreCompleto, nuevoNombre, nuevoApellido, ID);
			}
			return characterIdentificable;
		}

		public static void GetNombres(string npcID, out string nombre, out string apellido, out string nombreCompleto)
		{
			MemoriaDeSMAGamePlay.GetNombres(GlobalSingletonV2<MemoriaJson>.instance, npcID, out nombre, out apellido, out nombreCompleto);
		}

		public static ICharacterIdentificable GetDefault(Vector3 position, Quaternion rotation, bool disabled)
		{
			bool activeSelf = MapaSingleton<CharactersPrefabsGetter>.instance.maleCharacterDefault.activeSelf;
			try
			{
				MapaSingleton<CharactersPrefabsGetter>.instance.maleCharacterDefault.SetActive(!disabled);
				Quaternion rotation2 = MapaSingleton<CharactersPrefabsGetter>.instance.maleCharacterDefault.transform.rotation;
				GameObject gameObject = UnityEngine.Object.Instantiate(MapaSingleton<CharactersPrefabsGetter>.instance.maleCharacterDefault, position, rotation2);
				ICharacterIdentificable componentInChildren = gameObject.GetComponentInChildren<ICharacterIdentificable>(includeInactive: true);
				if (componentInChildren == null)
				{
					UnityEngine.Object.Destroy(gameObject);
					throw new ArgumentNullException("asCharacter", "asCharacter null reference.");
				}
				GlobalUpdater.instancia.StartCoroutine(SetRotationToNewInstance(componentInChildren, position, rotation));
				return componentInChildren;
			}
			finally
			{
				if (activeSelf != MapaSingleton<CharactersPrefabsGetter>.instance.maleCharacterDefault.activeSelf)
				{
					MapaSingleton<CharactersPrefabsGetter>.instance.maleCharacterDefault.SetActive(activeSelf);
				}
			}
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
			Penetrador[] penetrators = newInstance.GetComponentsInChildren<Penetrador>(includeInactive: true);
			bool allStared = false;
			while (newInstance?.transform != null && !allStared)
			{
				for (int i = 0; i < penetrators.Length; i++)
				{
					allStared = penetrators[i]?.isStared ?? true;
					if (!allStared)
					{
						break;
					}
				}
				yield return null;
			}
			SolverManager[] solvers = newInstance.GetComponentsInChildren<SolverManager>(includeInactive: false);
			allStared = false;
			while (newInstance?.transform != null && !allStared)
			{
				for (int j = 0; j < solvers.Length; j++)
				{
					allStared = solvers[j]?.esSolverIniciado ?? true;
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

		public static ICharacterIdentificable GenerateRandomCharacter(Vector3 position, Quaternion rotation, bool disabledAndNotBinded, out string nuevoNombreCompleto, out string nuevoNombre, out string nuevoApellido, out Guid ID, IMaleRandomGeneratorOverrider overrides, string conjuntoID)
		{
			ID = Guid.NewGuid();
			string text = ID.ToString();
			PersonNameGenerator personNameGenerator = new PersonNameGenerator(m_randomGen);
			nuevoNombre = personNameGenerator.GenerateRandomMaleFirstName();
			nuevoApellido = personNameGenerator.GenerateRandomLastName();
			nuevoNombreCompleto = nuevoNombre + " " + nuevoApellido;
			string nodeRuta = "root/NPC/" + text;
			IJsonMemoryNode jsonMemoryNode = GlobalSingletonV2<MemoriaJson>.instance.LeerDeep(nodeRuta, crear: true);
			jsonMemoryNode.AddData("Nombre", nuevoNombre);
			jsonMemoryNode.AddData("Apellido", nuevoApellido);
			MaleCharAparienciaMemory.Registrar(text, GetFatValue(overrides?.fat ?? UnityEngine.Random.value), GetThinValue(overrides?.thin ?? UnityEngine.Random.value), GetMuscleValue(overrides?.muscle ?? UnityEngine.Random.value), GetOldValue(overrides?.old ?? UnityEngine.Random.value), GetSaturationValue(overrides?.s ?? UnityEngine.Random.value), GetValueValue(overrides?.v ?? UnityEngine.Random.value), GetHueValue(overrides?.h ?? UnityEngine.Random.value), GetHeightValue(overrides?.height ?? UnityEngine.Random.value), GetPackageValue(overrides?.package ?? UnityEngine.Random.value), GetDickSizeValue(overrides?.dickSize ?? UnityEngine.Random.value), GetDickGirthValue(overrides?.dickGirth ?? UnityEngine.Random.value), (overrides?.dickStiffness ?? UnityEngine.Random.value) * 100f);
			MaleCharAparienciaMemory.RegistrarPleasure(text, 100f * (overrides?.pleasureGain ?? UnityEngine.Random.value), 100f * (overrides?.pleasureInterExp ?? UnityEngine.Random.value), 100f * (overrides?.pleasureInterInc ?? UnityEngine.Random.value), 100f * (overrides?.pleasureMaxValue ?? UnityEngine.Random.value));
			MaleCharAparienciaMemory.RegistrarEyaculation(text, 100f * (overrides?.eyacTimes ?? UnityEngine.Random.value), 100f * (overrides?.eyacAmount ?? UnityEngine.Random.value));
			float num = overrides?.clothes ?? UnityEngine.Random.value;
			CharacterWallet.Registrar(text, (GetMoneyValue(overrides?.money ?? num) * (overrides as RandomGeneratorOverrider?)?.moneyMod) ?? 1f);
			ItemQuality lookingFor = (ItemQuality)Mathf.RoundToInt(Mathf.Lerp(4f, 11f, num));
			if (string.IsNullOrEmpty(conjuntoID))
			{
				List<Pieza> list = new List<Pieza>();
				Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales.Singleton<GeneradorDeConjuntosDeRopaAleatoriosMasculinos>.instance.GenerarRandom(list, incluirShoes: true, lookingFor, 50f);
				ConjuntoDeRopa conjuntoDeRopa = new ConjuntoDeRopa();
				conjuntoDeRopa.piezas = list;
				MaleCharRopaMemory.Registrar(text, conjuntoDeRopa);
			}
			else
			{
				MapaConjuntoDeRopa conjunto = AsyncSingleton<ConjuntosDeRopa>.instance.GetConjunto(conjuntoID);
				MaleCharRopaMemory.Registrar(text, conjunto);
			}
			ICharacterIdentificable characterIdentificable = GetDefault(position, rotation, disabledAndNotBinded);
			if (!disabledAndNotBinded)
			{
				characterIdentificable.Bind(nuevoNombreCompleto, nuevoNombre, nuevoApellido, ID);
			}
			return characterIdentificable;
		}

		public static void SaveToMemory(IMemoria memory, ICharacter character)
		{
			LoaderDeNpc.SaveToMemory(memory, character);
		}

		public static float GetFatValue(float slimness)
		{
			return MathfExtension.LerpConMedio(40f, 15f, 0f, slimness);
		}

		public static float GetThinValue(float slimness)
		{
			return MathfExtension.LerpConMedio(0f, 20f, 50f, slimness);
		}

		public static float GetMuscleValue(float musculos)
		{
			return MathfExtension.LerpConMedio(0f, 20f, 100f, musculos);
		}

		public static float GetOldValue(float youngness)
		{
			return MathfExtension.LerpConMedio(100f, 50f, 0f, youngness);
		}

		public static float GetSaturationValue(float skinColor)
		{
			return MathfExtension.LerpConMedio(0.8f, 1.2f, 1.5f, skinColor);
		}

		public static float GetValueValue(float skinColor)
		{
			return Mathf.Lerp(1f, 0.1f, skinColor.InPow(3f));
		}

		public static float GetHueValue(float skinColor)
		{
			return Mathf.Lerp(0.9f, 1.1f, skinColor.OutPow(2f));
		}

		public static float GetHeightValue(float altura)
		{
			return MathfExtension.LerpConMedio(40f, 45f, 60f, altura);
		}

		public static float GetPackageValue(float dickSize)
		{
			return MathfExtension.LerpConMedio(0f, 25f, 100f, dickSize);
		}

		public static float GetDickSizeValue(float dickSize)
		{
			return MathfExtension.LerpConMedio(12f, 50f, 59f, dickSize);
		}

		public static float GetDickGirthValue(float dickSize)
		{
			return MathfExtension.LerpConMedio(75f, 50f, 45f, dickSize);
		}

		public static float GetMoneyValue(float money)
		{
			return MathfExtension.LerpConMedio(150f, 750f, 2500f, money);
		}
	}
}
