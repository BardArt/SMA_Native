using System;
using System.Collections.Generic;
using Assets.Base.Genetica.Runtime.NPCs;
using Assets.Productos.Juegos.Reception;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Globales;
using InterfaceFields;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.Scenas
{
	public sealed class StandAloneRatingScene : ScenaManager<StandAloneRatingScene>
	{
		[Serializable]
		public class Slot
		{
			[Serializable]
			public class RequiredData
			{
				[ConstraintType(typeof(ISujetoIdentificableNpc), true)]
				[SerializeField]
				private UnityEngine.Object m_npc;

				public ISujetoIdentificableNpc npc
				{
					get
					{
						return m_npc as ISujetoIdentificableNpc;
					}
					set
					{
						m_npc = value as UnityEngine.Object;
					}
				}

				public bool IsValid()
				{
					return npc != null;
				}
			}

			private StandAloneRatingScene m_manager;

			[SerializeField]
			[ReadOnlyUI]
			private RequiredData m_RequiredData = new RequiredData();

			[SerializeField]
			[ReadOnlyUI]
			private FemaleChar m_instantiatedFemale;

			private Func<Scene, FemaleChar> m_instantiator;

			public FemaleChar instantiatedFemale => m_instantiatedFemale;

			internal void Init(Func<Scene, FemaleChar> instantiator, StandAloneRatingScene manager)
			{
				m_manager = manager;
				m_instantiator = instantiator;
			}

			public void SetData(ISujetoIdentificableNpc npc)
			{
				m_RequiredData.npc = npc;
				if (!m_RequiredData.IsValid())
				{
					throw new InvalidOperationException();
				}
			}

			public void Instantiate(Scene scene)
			{
				if (!m_RequiredData.IsValid())
				{
					throw new InvalidOperationException();
				}
				m_instantiatedFemale = m_instantiator(scene);
			}

			public void LoadNPCToFemaleChar()
			{
				if (!m_RequiredData.IsValid())
				{
					throw new InvalidOperationException();
				}
				if (m_instantiatedFemale == null)
				{
					throw new ArgumentNullException("m_instantiatedFemale", "m_instantiatedFemale null reference.");
				}
				LoaderDeNpcFemeninos.Load(m_instantiatedFemale, m_RequiredData.npc, updateNombrables: true, null, ignoreBindError: true);
			}

			public object DoAutoRating(out IReadOnlyDictionary<string, float> aparienciaRatingResult, out IReadOnlyDictionary<string, float> personalidadRatingResult)
			{
				if (m_instantiatedFemale == null)
				{
					throw new ArgumentNullException("m_instantiatedFemale", "m_instantiatedFemale null reference.");
				}
				return (m_instantiatedFemale.GetComponentEnRoot<ICharacterAutoRateable>() ?? throw new ArgumentNullException("ICharacterAutoRateable", "ICharacterAutoRateable null reference.")).DoAutoRating(out aparienciaRatingResult, out personalidadRatingResult);
			}

			public void Destroy()
			{
				m_manager?.DestroySlot(this);
				m_instantiatedFemale = null;
			}
		}

		[SerializeField]
		private FemaleChar m_femaleToRatePrefab;

		[SerializeField]
		private List<Transform> m_slotsTransforms = new List<Transform>();

		[SerializeField]
		private List<Slot> m_slotsEnUso = new List<Slot>();

		[SerializeField]
		private List<FemaleChar> m_pool = new List<FemaleChar>();

		private Dictionary<LuzEnEscena, bool> m_stadoLuces;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void BeforeJuegoLanzado()
		{
			SceneSingletonV2.Finalizar();
		}

		protected override void OnAwake()
		{
			base.OnAwake();
			if (m_femaleToRatePrefab == null)
			{
				throw new ArgumentNullException("m_femaleToRate", "m_femaleToRate null reference.");
			}
			m_stadoLuces = Singleton<LucesEnEscena>.instance.GetCurrentState();
			Singleton<LucesEnEscena>.instance.SetDirectionalsState(enabled: false);
		}

		protected override void OnSceneCargada(LoadSceneMode arg1)
		{
		}

		protected override void OnSceneDescargada()
		{
			foreach (Slot item in m_slotsEnUso)
			{
				item?.Destroy();
			}
		}

		protected override void OnDestroyed()
		{
			base.OnDestroyed();
			for (int i = 0; i < m_pool.Count; i++)
			{
				UnityEngine.Object.Destroy(m_pool[i]?.gameObject);
			}
			if (m_stadoLuces != null)
			{
				Singleton<LucesEnEscena>.instance.SetState(m_stadoLuces);
			}
		}

		public Slot GetSlot()
		{
			Slot slot = new Slot();
			slot.Init(Instantiator, this);
			m_slotsEnUso.Add(slot);
			return slot;
		}

		internal void DestroySlot(Slot slot)
		{
			m_slotsEnUso.Remove(slot);
			m_pool.Add(slot.instantiatedFemale);
		}

		private FemaleChar Instantiator(Scene scene)
		{
			if (m_pool.Count > 0)
			{
				FemaleChar result = m_pool[0];
				m_pool.RemoveAt(0);
				return result;
			}
			Transform transform = m_slotsTransforms[0];
			m_slotsTransforms.RemoveAt(0);
			FemaleChar femaleChar = UnityEngine.Object.Instantiate(m_femaleToRatePrefab, transform.position, transform.rotation);
			SceneManager.MoveGameObjectToScene(femaleChar.gameObject, scene);
			return femaleChar;
		}
	}
}
