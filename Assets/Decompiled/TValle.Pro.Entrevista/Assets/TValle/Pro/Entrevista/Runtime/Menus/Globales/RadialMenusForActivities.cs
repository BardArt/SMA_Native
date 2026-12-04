using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Interacciones.THS.Donas;
using Assets.TValle.Pro.Entrevista.Runtime.Menus.Maps;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.UI;
using Assets._ReusableScripts.Miscellaneous;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Menus.Globales
{
	public sealed class RadialMenusForActivities : AsyncSingleton<RadialMenusForActivities>
	{
		[Serializable]
		public class MenuPar
		{
			public string id;

			public RadialMenuMap menu;
		}

		[SerializeField]
		private GameObject m_donaPrefab;

		[SerializeField]
		private MenuPar[] m_maps;

		private Dictionary<string, MenuPar> m_menusPorKey;

		protected override void InitSyncData(bool esEditorTime)
		{
			base.InitSyncData(esEditorTime);
			if (m_donaPrefab == null)
			{
				throw new ArgumentNullException("m_donaPrefab", "m_donaPrefab null reference.");
			}
		}

		protected override IEnumerator PostInitData()
		{
			m_menusPorKey = m_maps.ToDictionary((MenuPar m) => m.id);
			yield break;
		}

		public void InitRadialMenusOnFemale(Character character)
		{
			Transform boneTransform = character.bodyAnimator.GetBoneTransform(HumanBodyBones.Head);
			BaseFolowTransform componentInChildren = UnityEngine.Object.Instantiate(m_donaPrefab, character.transform.position, character.transform.rotation, character.transform).GetComponentInChildren<BaseFolowTransform>();
			componentInChildren.transform.SetPositionAndRotation(boneTransform.position, boneTransform.rotation);
			if (componentInChildren.isStared)
			{
				componentInChildren.ResetOffsets();
			}
			else
			{
				componentInChildren.ManualStart();
			}
		}

		public void RemoveAllRadialMenus(Character character)
		{
			ActivadorDeTHSDona componentInChildren = character.GetComponentInChildren<ActivadorDeTHSDona>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("activadorDeDona", "activadorDeDona null reference.");
			}
			RemoveAllMaps(character, componentInChildren.ownOpciones);
		}

		public void AddRadialMenus(Character character, params string[] ids)
		{
			for (int i = 0; i < ids.Length; i++)
			{
				AddRadialMenu(character, ids[i]);
			}
		}

		public void AddRadialMenus(Character character, List<IClickableSelectableTHSDonaItem> result, params string[] ids)
		{
			for (int i = 0; i < ids.Length; i++)
			{
				IClickableSelectableTHSDonaItem item = AddRadialMenu(character, ids[i]);
				result?.Add(item);
			}
		}

		public IClickableSelectableTHSDonaItem AddRadialMenu(Character character, string id)
		{
			ActivadorDeTHSDona componentInChildren = character.GetComponentInChildren<ActivadorDeTHSDona>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("activadorDeDona", "activadorDeDona null reference.");
			}
			if (!m_menusPorKey.TryGetValue(id, out var value))
			{
				return null;
			}
			return AddMapMenu(value.menu, character, componentInChildren.ownOpciones);
		}

		private static void RemoveAllMaps(Character character, LoaderDeTHSDona parent)
		{
			foreach (Transform item in parent.transform)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		private static IClickableSelectableTHSDonaItem AddMapMenu(RadialMenuMap map, Character character, LoaderDeTHSDona parent)
		{
			if (map is PrefabRadialMenuMap)
			{
				GameObject obj = UnityEngine.Object.Instantiate(((PrefabRadialMenuMap)map).prefab, character.transform.position, character.transform.rotation, parent.transform);
				obj.gameObject.SetActive(value: true);
				return obj.GetComponentInChildren<IClickableSelectableTHSDonaItem>();
			}
			if (map is GenericRadialMenuMap)
			{
				GenericRadialMenuMap genericRadialMenuMap = (GenericRadialMenuMap)map;
				SlaveOpcionDeTHSDona slaveOpcionDeTHSDona = parent.transform.CreateChild(genericRadialMenuMap.defaultText).gameObject.AddComponent<SlaveOpcionDeTHSDona>();
				slaveOpcionDeTHSDona.transform.SetPositionAndRotation(character.transform.position, character.transform.rotation);
				slaveOpcionDeTHSDona.SetMaster(genericRadialMenuMap);
				if (genericRadialMenuMap.subMenus.Count > 0)
				{
					LoaderDeTHSDona loaderDeTHSDona = slaveOpcionDeTHSDona.transform.CreateChild("Loader").gameObject.AddComponent<LoaderDeTHSDona>();
					slaveOpcionDeTHSDona.onOpcionClicked.AddListener(loaderDeTHSDona.DrawFromSelection);
					for (int i = 0; i < genericRadialMenuMap.subMenus.Count; i++)
					{
						AddMapMenu(genericRadialMenuMap.subMenus[i], character, loaderDeTHSDona);
					}
				}
				return slaveOpcionDeTHSDona;
			}
			throw new ArgumentOutOfRangeException();
		}
	}
}
