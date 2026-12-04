using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Productos.Juegos.Reception.Scripts;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Tiempo;
using Assets.TValle.Tools.Runtime;
using SmaLanguage = Assets.TValle.Tools.Runtime.Language;
using Assets.TValle.Tools.Runtime.Moddding;
using Assets.TValle.Tools.Runtime.SMA.Moddding.Jobs.Maps;
using Assets._ReusableScripts.Scenes;
using Assets._ReusableScripts.UI;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.Oficinas
{
	public class OficinaManager : Singleton<OficinaManager>
	{
		[Serializable]
		public class OficinaScenes
		{
			public int oficinaLvl;

			public float weeklyRent;

			public string inGameName;

			[TextArea]
			public string inGameDesc;

			public Nombrable.SimpleClass inGameNameLocalizada = new Nombrable.SimpleClass();

			public Nombrable.SimpleClass inGameDescLocalizada = new Nombrable.SimpleClass();

			public Texture2D thumbnail;

			public EscenaDeRecepcionJuego pre = EscenaDeRecepcionJuego.None;

			public EscenaDeRecepcionJuego pre2 = EscenaDeRecepcionJuego.None;

			public EscenaDeRecepcionJuego pre3 = EscenaDeRecepcionJuego.None;

			public List<LightingAndGeometricsScenes> lightingAndGeometricsScenes = new List<LightingAndGeometricsScenes>();

			public EscenaDeRecepcionJuego post = EscenaDeRecepcionJuego.None;

			public EscenaDeRecepcionJuego post2 = EscenaDeRecepcionJuego.None;

			public EscenaDeRecepcionJuego post3 = EscenaDeRecepcionJuego.None;

			public (int, int, int) key => (GetlightingAndGeometricsKey(), HashCode.Combine(pre, pre2, pre3), HashCode.Combine(post, post2, post3));

			public bool isValid
			{
				get
				{
					if (oficinaLvl >= 0 && lightingAndGeometricsScenes.Count > 0)
					{
						return GetlightingAndGeometricsValid();
					}
					return false;
				}
			}

			private int GetlightingAndGeometricsKey()
			{
				HashCode hashCode = default(HashCode);
				for (int i = 0; i < lightingAndGeometricsScenes.Count; i++)
				{
					hashCode.Add(lightingAndGeometricsScenes[i].Key);
				}
				return hashCode.ToHashCode();
			}

			private bool GetlightingAndGeometricsValid()
			{
				for (int i = 0; i < lightingAndGeometricsScenes.Count; i++)
				{
					if (!lightingAndGeometricsScenes[i].isValid)
					{
						return false;
					}
				}
				return true;
			}
		}

		[Serializable]
		public class LightingAndGeometricsScenes
		{
			public ScenaTiempoDelDia tiempoDelDia;

			public EscenaDeRecepcionJuego lightingAndGeometrics = EscenaDeRecepcionJuego.None;

			public bool isValid
			{
				get
				{
					if (tiempoDelDia > ScenaTiempoDelDia.None)
					{
						return lightingAndGeometrics > EscenaDeRecepcionJuego.main;
					}
					return false;
				}
			}

			public int Key => HashCode.Combine(tiempoDelDia, lightingAndGeometrics);
		}

		[SerializeField]
		private OficinaScenes[] m_oficinaScenes;

		private int[] m_scenas;

		[SerializeField]
		private SMAJobObjectivesTextForLevelMap[] overallObjectives;

		public IReadOnlyList<OficinaScenes> oficinas => m_oficinaScenes;

		protected override void Awaking()
		{
			base.Awaking();
			List<OficinaScenes> list = m_oficinaScenes.ToList();
			int num = m_oficinaScenes.Max((OficinaScenes o) => o.oficinaLvl);
			List<int> list2 = new List<int>();
			m_oficinaScenes = new OficinaScenes[num + 1];
			HashSet<(int, int, int)> hashSet = new HashSet<(int, int, int)>();
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				OficinaScenes oficinaScenes = list[num2];
				if (!oficinaScenes.isValid)
				{
					Debug.LogError("officina scene data at index " + num2 + " es invalida", this);
					continue;
				}
				if (!hashSet.Add(oficinaScenes.key))
				{
					Debug.LogError("officina scene data repetida en index: " + num2, this);
					continue;
				}
				m_oficinaScenes[oficinaScenes.oficinaLvl] = oficinaScenes;
				list2.AddRange(oficinaScenes.lightingAndGeometricsScenes.Select((LightingAndGeometricsScenes p) => (int)p.lightingAndGeometrics));
				list2.Add((int)oficinaScenes.pre);
				list2.Add((int)oficinaScenes.post);
				list2.Add((int)oficinaScenes.pre2);
				list2.Add((int)oficinaScenes.post2);
				list2.Add((int)oficinaScenes.pre3);
				list2.Add((int)oficinaScenes.post3);
			}
			m_scenas = (from bi in list2.Distinct()
				where bi >= 0
				select bi).ToArray();
		}

		public InGameObjectiveText GetObjectiveText(string objectiveID, SmaLanguage language)
		{
			InGameObjectiveText inGameObjectiveText = null;
			for (int i = 0; i < overallObjectives.Length; i++)
			{
				SMAJobObjectivesTextForLevelMap sMAJobObjectivesTextForLevelMap = overallObjectives[i];
				if (!(sMAJobObjectivesTextForLevelMap != null))
				{
					continue;
				}
				SMAJobObjectivesTextForLevelMap.ObjectiveText objectiveText = sMAJobObjectivesTextForLevelMap.text.FirstOrDefault((SMAJobObjectivesTextForLevelMap.ObjectiveText ob) => ob.id == objectiveID);
				if (objectiveText == null)
				{
					continue;
				}
				inGameObjectiveText = objectiveText.inGameDescription.FirstOrDefault((InGameObjectiveText tx) => tx.language == language);
				if (inGameObjectiveText == null)
				{
					inGameObjectiveText = objectiveText.inGameDescription.FirstOrDefault((InGameObjectiveText tx) => tx.language == SmaLanguage.None);
				}
				if (inGameObjectiveText != null)
				{
					return inGameObjectiveText;
				}
			}
			return null;
		}

		public bool Contains(int officeLvl)
		{
			if (!m_oficinaScenes.ContieneIndex(officeLvl))
			{
				return false;
			}
			return m_oficinaScenes[officeLvl].isValid;
		}

		public IEnumerator LoadOffice(int officeLvl)
		{
			while (Singleton<SceneLoader>.instance.isLoading)
			{
				yield return null;
			}
			GetOficinaData(officeLvl, out var lightingAndGeometrics, out var pre, out var post, out var pre2, out var post2, out var pre3, out var post3);
			if (pre >= 0)
			{
				yield return LoadOfficeScene(pre);
			}
			if (pre2 >= 0)
			{
				yield return LoadOfficeScene(pre2);
			}
			if (pre3 >= 0)
			{
				yield return LoadOfficeScene(pre3);
			}
			if (lightingAndGeometrics.Count >= 0)
			{
				yield return LoadOfficeScene((int)lightingAndGeometrics[0].lightingAndGeometrics);
			}
			if (post >= 0)
			{
				yield return LoadOfficeScene(post);
			}
			if (post2 >= 0)
			{
				yield return LoadOfficeScene(post2);
			}
			if (post3 >= 0)
			{
				yield return LoadOfficeScene(post3);
			}
		}

		public IEnumerator UnLoadCurrentOffice()
		{
			while (Singleton<SceneLoader>.instance.isLoading)
			{
				yield return null;
			}
			for (int i = 0; i < m_scenas.Length; i++)
			{
				yield return UnLoadScene(m_scenas[i]);
			}
		}

		private IEnumerator LoadOfficeScene(int buildIndex)
		{
			while (Singleton<SceneLoader>.instance.isLoading)
			{
				yield return null;
			}
			if (SceneLoader.EscenaYaEstaCerrada(buildIndex))
			{
				SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
				pedido.scene.index = buildIndex;
				pedido.doLoadOrDoUnload = true;
				Singleton<SceneLoader>.instance.AddPedido(pedido);
				while (!pedido.finalizado)
				{
					yield return null;
				}
			}
		}

		private IEnumerator UnLoadScene(int buildIndex)
		{
			if (SceneLoader.EscenaYaEstaCargada(buildIndex))
			{
				SceneLoader.Pedido pedido = SceneLoader.Pedido.@default;
				pedido.scene.index = buildIndex;
				pedido.doLoadOrDoUnload = false;
				Singleton<SceneLoader>.instance.AddPedido(pedido);
				while (!pedido.finalizado)
				{
					yield return null;
				}
			}
		}

		public OficinaScenes GetOficinaData(int officeLvl)
		{
			if (!m_oficinaScenes.ContieneIndex(officeLvl))
			{
				return null;
			}
			return m_oficinaScenes[officeLvl];
		}

		public void GetOficinaData(int officeLvl, out IReadOnlyList<LightingAndGeometricsScenes> lightingAndGeometrics, out int pre, out int post, out int pre2, out int post2, out int pre3, out int post3)
		{
			OficinaScenes oficinaData = GetOficinaData(officeLvl);
			lightingAndGeometrics = oficinaData.lightingAndGeometricsScenes;
			pre = (int)oficinaData.pre;
			post = (int)oficinaData.post;
			pre2 = (int)oficinaData.pre2;
			post2 = (int)oficinaData.post2;
			pre3 = (int)oficinaData.pre3;
			post3 = (int)oficinaData.post3;
		}
	}
}
