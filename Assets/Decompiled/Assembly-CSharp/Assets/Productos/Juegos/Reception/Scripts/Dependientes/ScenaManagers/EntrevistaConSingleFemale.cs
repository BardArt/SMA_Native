using System.Collections;
using System.Text;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores.Mapas.Genetica.NPCs.Handlers;
using Assets._ReusableScripts.CuchiCuchi.Memoria;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using Assets._ReusableScripts.Genetica.NPCs;
using Assets._ReusableScripts.Memorias.Archivos;
using Assets._ReusableScripts.UI.Modales;
using Assets._ReusableScripts.UI.Modales.Globales;
using InterfaceFields;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets.Productos.Juegos.Reception.Scripts.Dependientes.ScenaManagers
{
	public class EntrevistaConSingleFemale : EntrevistaConFemale
	{
		[ConstraintType(typeof(ISujetoIdentificableNpc), true)]
		[SerializeField]
		private Object m_currentNpc;

		private FemaleChar m_emptyCharacter;

		private ConjuntoDeRopa m_conjuntoToLoad;

		public ISujetoIdentificableNpc currentNpc
		{
			get
			{
				return m_currentNpc as ISujetoIdentificableNpc;
			}
			private set
			{
				m_currentNpc = value as Object;
			}
		}

		protected override void OnAwake()
		{
			base.OnAwake();
			SetYieldStart();
		}

		protected override IEnumerator YieldStartUnityEvent()
		{
			while (!base.scenaLoaded)
			{
				yield return null;
			}
			if (m_emptyCharacter != null)
			{
				while (!m_emptyCharacter.isAILoaded)
				{
					yield return null;
				}
				while (!m_emptyCharacter.apareienciaFisicaLoaded)
				{
					yield return null;
				}
				ProducircurrentNpcFromCurrentCharacter(m_emptyCharacter);
				m_emptyCharacter = null;
			}
			if (m_conjuntoToLoad != null)
			{
				yield return AsyncSingleton<RopaParaAvatarUnificado>.TryIniciar();
				yield return AsyncSingleton<MaterialesParaRopa>.TryIniciar();
				IRopaManager componentInChildren = base.currentFemaleCharacter.self.GetComponentInChildren<IRopaManager>();
				if (componentInChildren != null && m_conjuntoToLoad != null && !string.IsNullOrWhiteSpace(m_conjuntoToLoad.name))
				{
					ConjuntoDeRopa.VerificarYCorregirIntegridadPiezasConMsg(m_conjuntoToLoad);
					ConjuntoDeRopa.VerificarYCorregirIntegridadMaterialesConMsg(m_conjuntoToLoad);
					yield return componentInChildren.LoadConjuntoAsset(m_conjuntoToLoad, removerExistentes: true);
					m_conjuntoToLoad = null;
				}
			}
		}

		protected override void OnScenaAndFemaleCharacterLoaded(LoadSceneMode loadSceneMode, FemaleChar characterEnScena, Transform rootForManagerLogicInCharacter)
		{
			base.OnScenaAndFemaleCharacterLoaded(loadSceneMode, characterEnScena, rootForManagerLogicInCharacter);
			string text = PlayerPrefs.GetString("SingleModelSelected");
			if (string.IsNullOrWhiteSpace(text))
			{
				if (characterEnScena.apareienciaFisicaLoaded && characterEnScena.isAILoaded)
				{
					ProducircurrentNpcFromCurrentCharacter(characterEnScena);
				}
				else
				{
					m_emptyCharacter = characterEnScena;
				}
				return;
			}
			SaveLoadCharacters.Cargar(text, out var image, out var extradata);
			try
			{
				if (extradata == null || extradata.Length == 0)
				{
					ErrorDialog modal = Singleton<ModalWindow>.instance.MostrarErrorDialog();
					modal.pregunta.text = "Invalid Portrait File";
					modal.aceptar.onClick.AddListener(delegate
					{
						Singleton<ModalWindow>.instance.Clear(modal);
					});
					characterEnScena.gameObject.SetActive(value: false);
					return;
				}
				string loadData = ((!SaveLoadCharacters.CustomDataIsZipped(extradata)) ? Encoding.UTF8.GetString(extradata) : Zipiry.Unzip(extradata));
				MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode> memoriaJsonGenerica = new MemoriaJsonGenerica<SavingFemaleCharacterJsonMemoryNode>();
				SavingFemaleCharacterJsonMemoryNode savingFemaleCharacterJsonMemoryNode = (SavingFemaleCharacterJsonMemoryNode)memoriaJsonGenerica.root;
				memoriaJsonGenerica.root.Load(loadData);
				currentNpc = MemoriaDeSujetosNpcFemenina.LeerNpcEnMemoriaFirstOrDefault(memoriaJsonGenerica);
				LoaderDeNpcFemeninos.Load(characterEnScena, currentNpc, updateNombrables: true, memoriaJsonGenerica);
				if (savingFemaleCharacterJsonMemoryNode.ropa != null && !string.IsNullOrWhiteSpace(savingFemaleCharacterJsonMemoryNode.ropa.name))
				{
					m_conjuntoToLoad = savingFemaleCharacterJsonMemoryNode.ropa;
					IRopaDeCharacterAdmin componentInChildren = characterEnScena.self.GetComponentInChildren<IRopaDeCharacterAdmin>();
					if (componentInChildren != null)
					{
						componentInChildren.generar = false;
					}
				}
			}
			finally
			{
				Object.Destroy(image);
			}
		}

		private void ProducircurrentNpcFromCurrentCharacter(FemaleChar characterEnScena)
		{
			currentNpc = LoaderDeNpcFemeninos.GetNewNPCAssetFromCharacter(characterEnScena, generateNewNpcID: true);
			if (currentNpc == null)
			{
				Debug.LogError("No se pudo producir npc", this);
			}
		}

		protected override void OnDestroyed()
		{
			base.OnDestroyed();
			currentNpc?.Destruir();
			currentNpc = null;
		}
	}
}
