using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.Characters.Alteradores.Mapas.Abstracts;
using Assets._ReusableScripts.CuchiCuchi.Chars.Alteradores;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Globales.Updater;
using PixelCrushers.DialogueSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.ScenaManagers
{
	public abstract class ScenaCharacteresManager : ScenaManager<ScenaCharacteresManager>
	{
		[Serializable]
		public class TransformRegistrado
		{
			public int id;

			public Transform transform;

			public void Aplicar(Transform objetivo, bool incluirScala)
			{
				objetivo.SetPositionAndRotation(transform.position, transform.rotation);
				if (incluirScala)
				{
					transform.localScale = transform.lossyScale;
				}
			}

			public void Aplicar(Character objetivo)
			{
				objetivo.SetPositionAndRotation(transform.position, transform.rotation);
			}
		}

		[Serializable]
		public struct InteraccionSegundariaPrioridadPar
		{
			public InteraccionSegundariaName interEnum;

			public int prioridad;
		}

		[Serializable]
		public class EmocionesConfig
		{
			[Serializable]
			public struct ReaccionValorPar
			{
				public ReaccionHumana reaccion;

				public float valor;
			}

			public List<ReaccionValorPar> emocionesIniciales;

			public List<ReaccionValorPar> emocionesMaximoValor;

			public List<ReaccionValorPar> emocionesMinimoValor;

			public void Load(Character target)
			{
				EmocionesFemeninas emocionesFemeninas = target?.GetComponentInChildren<EmocionesFemeninas>();
				if (emocionesFemeninas == null)
				{
					return;
				}
				for (int i = 0; i < emocionesIniciales.Count; i++)
				{
					ReaccionValorPar reaccionValorPar = emocionesIniciales[i];
					Emocion emocion = emocionesFemeninas.ObtenerEmocion(reaccionValorPar.reaccion);
					if (!(emocion == null))
					{
						emocion.ChangeValueNextUpdate(reaccionValorPar.valor);
					}
				}
				for (int j = 0; j < emocionesMaximoValor.Count; j++)
				{
					ReaccionValorPar reaccionValorPar2 = emocionesMaximoValor[j];
					emocionesFemeninas.config.limitesDeEmociones.SetLimiteMax(reaccionValorPar2.reaccion, reaccionValorPar2.valor);
				}
				for (int k = 0; k < emocionesMinimoValor.Count; k++)
				{
					ReaccionValorPar reaccionValorPar3 = emocionesMinimoValor[k];
					emocionesFemeninas.config.limitesDeEmociones.SetLimiteMin(reaccionValorPar3.reaccion, reaccionValorPar3.valor);
				}
			}
		}

		public const string conversationsParentName = "Conversaciones";

		[CoolArrayItem]
		public List<TransformRegistrado> transformRegistrados = new List<TransformRegistrado>();

		private List<Tuple<Character, string>> m_toChangeNames = new List<Tuple<Character, string>>();

		private List<DatosDeInteraccionDynamica> m_tempDatosDeInteraccionDynamica = new List<DatosDeInteraccionDynamica>();

		protected override void OnAwake()
		{
			base.OnAwake();
		}

		protected override void OnDestroyed()
		{
			base.OnDestroyed();
		}

		protected override void InitData(bool esEditorTime)
		{
			base.InitData(esEditorTime);
		}

		protected override void FinalizarData()
		{
			base.FinalizarData();
		}

		[Obsolete("usar loader")]
		protected void BindMainCharacter(string nombreKey, string displayNombre, ICharacterIdentificable character)
		{
			if (character.isBinded)
			{
				Debug.LogWarning("Character: " + displayNombre + "/" + nombreKey + " ya ha sido iniciado, tal vez hayan problemas", (UnityEngine.Object)character);
			}
			character.Bind(displayNombre, displayNombre, string.Empty, Singleton<CollecionDeCharacteresIDs>.instance.IdDe(nombreKey).ToGuid());
		}

		[Obsolete("", true)]
		protected void BindCharacter(Guid ID, string nombre, ICharacterIdentificable character)
		{
		}

		[Obsolete("", true)]
		protected void BindCharacter(Guid ID, string nombre, string apellido, ICharacterIdentificable character)
		{
		}

		[Obsolete("usar loader")]
		protected void LoadAparienciaFisica(FemaleChar character, MapaDeAlteracionesAparienciaFemeninaBase mapa)
		{
			if (!(mapa == null))
			{
				AlteradoresDeAparienciaFemenina componentEnRoot = character.GetComponentEnRoot<AlteradoresDeAparienciaFemenina>();
				if (componentEnRoot == null)
				{
					Debug.LogError("character no tiene alteradores", character);
					return;
				}
				componentEnRoot.mapaDeValores = mapa;
				componentEnRoot.flagToForceUpdateValores = true;
			}
		}

		[Obsolete("", true)]
		protected void LoadPersonalidad(FemaleChar character, MapaDeAlteracionesPersonalidadFemeninaBase mapa)
		{
			if (!(mapa == null))
			{
				AlteradoresDePersonalidadFemenina componentEnRoot = character.GetComponentEnRoot<AlteradoresDePersonalidadFemenina>();
				if (componentEnRoot == null)
				{
					Debug.LogError("character no tiene alteradores", character);
					return;
				}
				componentEnRoot.mapaDeValores = mapa;
				componentEnRoot.flagToForceUpdateValores = true;
			}
		}

		protected sealed override void OnSceneCargada(LoadSceneMode arg1)
		{
			Onload(arg1);
		}

		protected sealed override void OnSceneDescargada()
		{
			OnUnload();
		}

		protected void GameOverOnMax(Character character, ReaccionHumana reaccion)
		{
			EmocionesFemeninas componentEnRoot = character.GetComponentEnRoot<EmocionesFemeninas>();
			if (componentEnRoot == null)
			{
				throw new ArgumentNullException("emos", "emos null reference.");
			}
			componentEnRoot.ObtenerEmocion(reaccion).onMaxValue += OnGameOverPorMax;
		}

		protected abstract void OnGameOverPorMax(Emocion emo);

		[Obsolete("TODO: hacer version asyncona")]
		protected TRopa LoadFemaleRopa<TRopa>(FemaleChar character, string id) where TRopa : PiezaDeRopaBase
		{
			IRopaManager componentInChildren = character.GetComponentInChildren<IRopaManager>();
			if (componentInChildren == null)
			{
				throw new ArgumentNullException("adder", "adder null reference.");
			}
			TRopa added = null;
			StartCoroutine(componentInChildren.AddPiezaAsync(id, null, delegate(TRopa a)
			{
				added = a;
			}, showLoadingScreen: true));
			return null;
		}

		protected T InstantiateInteraccionDynamica<T>(T original, Character character) where T : DatosDeInteraccionDynamica
		{
			IInteraccionesDeCharacter obj = character.GetComponentInChildren<IInteraccionesDeCharacter>() ?? throw new ArgumentNullException("interacciones", "interacciones null reference.");
			T val = UnityEngine.Object.Instantiate(original, character.transform);
			if (!obj.TryAddInteraction(val.interaccionID, val.interaccion))
			{
				UnityEngine.Object.Destroy(val);
				throw new InvalidOperationException("no se pudo añadir interaccion " + original.interaccion.name);
			}
			return val;
		}

		protected void InstantiateInteraccionDynamica(GameObject prefab, Character character, float delay)
		{
			try
			{
				prefab.GetComponentsInChildren(includeInactive: true, m_tempDatosDeInteraccionDynamica);
				for (int i = 0; i < m_tempDatosDeInteraccionDynamica.Count; i++)
				{
					DatosDeInteraccionDynamica original = m_tempDatosDeInteraccionDynamica[i];
					if (delay < 0f)
					{
						InstantiateInteraccionDynamica(original, character);
						continue;
					}
					GlobalUpdater.instancia.Invokar(delegate
					{
						InstantiateInteraccionDynamica(original, character);
					}, delay);
				}
			}
			finally
			{
				m_tempDatosDeInteraccionDynamica.Clear();
			}
		}

		protected void InstantiateInteraccionDynamica<T>(T original, Character character, float delay) where T : DatosDeInteraccionDynamica
		{
			if (delay < 0f)
			{
				InstantiateInteraccionDynamica(original, character);
				return;
			}
			GlobalUpdater.instancia.Invokar(delegate
			{
				InstantiateInteraccionDynamica(original, character);
			}, delay);
		}

		protected ConversationTrigger InstantiateConversationTrigger(ConversationTrigger original, Vector3 position, Quaternion rotation, Transform parent, Vector3 scale, Transform conversant)
		{
			ConversationTrigger conversationTrigger = UnityEngine.Object.Instantiate(original, position, rotation, parent);
			conversationTrigger.transform.localScale = scale;
			conversationTrigger.conversant = conversant;
			return conversationTrigger;
		}

		protected void SetInitialInteraction(Character @char, InteracionPrimariaExterna interaction, float duration, int prioridad, float delay)
		{
			if (interaction == null)
			{
				return;
			}
			if (delay < 0f)
			{
				SetInitialInteraction(@char, interaction, duration, prioridad);
				return;
			}
			GlobalUpdater.instancia.Invokar(delegate
			{
				SetInitialInteraction(@char, interaction, duration, prioridad);
			}, delay);
		}

		private void SetInitialInteraction(Character @char, InteracionPrimariaExterna interaction, float duration, int prioridad)
		{
			if (!(@char.GetComponentInChildren<InteraccionesBasicasDeFemale>() == null))
			{
				interaction.TryEjecutarOn(@char, prioridad, duration, ControllerPrioridadConfig.prioridad);
			}
		}

		protected void SetInitialInteraction(Character @char, InteraccionSegundariaName tipo, float duration, int prioridad, float delay)
		{
			if (tipo == InteraccionSegundariaName.None)
			{
				return;
			}
			if (delay < 0f)
			{
				SetInitialInteraction(@char, tipo, duration, prioridad);
				return;
			}
			GlobalUpdater.instancia.Invokar(delegate
			{
				SetInitialInteraction(@char, tipo, duration, prioridad);
			}, delay);
		}

		private void SetInitialInteraction(Character @char, InteraccionSegundariaName tipo, float duration, int prioridad)
		{
			InteraccionesBasicasDeFemale componentInChildren = @char.GetComponentInChildren<InteraccionesBasicasDeFemale>();
			if (!(componentInChildren == null) && componentInChildren.TryObtenerSiEsValida(tipo, out var interaccion))
			{
				interaccion.Ejecutar(prioridad, duration, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
			}
		}

		protected void SetInitialInteraction(Character @char, InteraccionPrimariaName tipo, float duration, int prioridad, float delay)
		{
			if (tipo == InteraccionPrimariaName.None)
			{
				return;
			}
			if (delay < 0f)
			{
				SetInitialInteraction(@char, tipo, duration, prioridad);
				return;
			}
			GlobalUpdater.instancia.Invokar(delegate
			{
				SetInitialInteraction(@char, tipo, duration, prioridad);
			}, delay);
		}

		private void SetInitialInteraction(Character @char, InteraccionPrimariaName tipo, float duration, int prioridad)
		{
			InteraccionesBasicasDeFemale componentInChildren = @char.GetComponentInChildren<InteraccionesBasicasDeFemale>();
			if (!(componentInChildren == null) && componentInChildren.TryObtenerSiEsValida(tipo, out var interaccion))
			{
				interaccion.Ejecutar(prioridad, duration, ControllerPrioridadConfig.prioridad, 1f, 1f, usarTransicionEntreInteracionesEnMismoLayerSiDisponible: false);
			}
		}

		protected void AddStaredListiner(CustomUpdatedMonobehaviourBase target, CustomMonobehaviourEventHandler callback)
		{
			if (callback == null)
			{
				throw new ArgumentNullException("callback", "callback null reference.");
			}
			if (target == null)
			{
				throw new ArgumentNullException("tipTarget", "tipTarget null reference.");
			}
			if (target.isStared)
			{
				callback(target);
			}
			else
			{
				target.stared += callback;
			}
		}

		protected abstract void Onload(LoadSceneMode loadSceneMode);

		protected abstract void OnUnload();
	}
}
