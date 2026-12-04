using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Globales;
using Assets.TValle.Pro.Entrevista.Runtime.Economia;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Globales;
using Assets._ReusableScripts.CuchiCuchi.Dialogos.Genericos.Objetos;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.AI.Reactores.ParaReactores
{
	public class ParaReactorSayGraciasOnWalletChange : ParaReactor
	{
		private SimpleWallet m_SimpleWallet;

		private Personalidad m_Personalidad;

		private float m_positiveChanges;

		private IControlladorDeBark m_controller;

		private ControlladorDeGestosFacialesEmocionales m_controllerExp;

		private LookAtControllerV2 controllerLook;

		[SerializeField]
		[Tooltip("igual q orgasmo")]
		private int m_prioridadParaController;

		private static List<DialogoInfoGenericoConTipoDeRespuesta> resultTEMP = new List<DialogoInfoGenericoConTipoDeRespuesta>();

		protected override void StartUnityEvent()
		{
			base.StartUnityEvent();
			m_SimpleWallet = this.GetComponentEnRoot<SimpleWallet>();
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			m_controller = this.GetComponentEnRoot<IControlladorDeBark>();
			m_controllerExp = this.GetComponentEnRoot<ControlladorDeGestosFacialesEmocionales>();
			controllerLook = this.GetComponentEnRoot<LookAtControllerV2>();
			if (m_controllerExp == null)
			{
				throw new ArgumentNullException("m_controllerExp", "m_controllerExp null reference.");
			}
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			if (m_SimpleWallet == null)
			{
				throw new ArgumentNullException("m_SimpleWallet", "m_SimpleWallet null reference.");
			}
			if (m_controller == null)
			{
				throw new ArgumentNullException("m_controller", "m_controller null reference.");
			}
			if (controllerLook == null)
			{
				throw new ArgumentNullException("controllerLook", "controllerLook null reference.");
			}
			m_SimpleWallet.onChanged += M_SimpleWallet_onChanged1;
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
			if (m_SimpleWallet != null)
			{
				m_SimpleWallet.onChanged -= M_SimpleWallet_onChanged1;
			}
		}

		private void M_SimpleWallet_onChanged1(string arg1, float arg2, string arg3)
		{
			if (base.isActiveAndEnabled && arg2 > 0f)
			{
				m_positiveChanges += arg2;
			}
		}

		protected override bool ReaccionarArgumento(object arg)
		{
			if (m_positiveChanges <= 0f)
			{
				m_positiveChanges = 0f;
				return false;
			}
			if (!Singleton<DialogosDeSayGracias>.IsInScene)
			{
				return false;
			}
			try
			{
				Personalidad.TipoDeRespuestaDeDialogoDeHeroina tipoDeRespuestaDeDialogoDeHeroina = m_Personalidad.ObtenerTipoDeRespuestaSegunPersonalidadYEmociones();
				Singleton<DialogosDeSayGracias>.instance.RandomLoadParaTipo(Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id, tipoDeRespuestaDeDialogoDeHeroina, resultTEMP);
				if (resultTEMP.Count == 0)
				{
					Debug.LogError("No dialogues for gracias found with per: " + tipoDeRespuestaDeDialogoDeHeroina, this);
					return false;
				}
				DialogoInfoGenericoConTipoDeRespuesta dialogoInfoGenericoConTipoDeRespuesta = resultTEMP.RandomItem();
				bool puedePonerEnCola = false;
				if (!m_controller.PuedeMostrarBark(m_prioridadParaController, ControllerPrioridadConfig.prioridad, ref puedePonerEnCola))
				{
					return false;
				}
				string text = dialogoInfoGenericoConTipoDeRespuesta.NoMutado(-1, Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.id);
				string text2 = Singleton<TipBarkLocalization>.instance.TryLocalize(text);
				if (text == text2)
				{
					text2 = null;
				}
				if (string.IsNullOrWhiteSpace(text) || !m_controller.Bark(text, vocalizar: true, text2, m_prioridadParaController, ControllerPrioridadConfig.prioridad))
				{
					return false;
				}
				ControlladorDeGestosFacialesEmocionales.TipoDeExpresion tipo;
				switch (tipoDeRespuestaDeDialogoDeHeroina)
				{
				case Personalidad.TipoDeRespuestaDeDialogoDeHeroina.None:
				case Personalidad.TipoDeRespuestaDeDialogoDeHeroina.amable:
					tipo = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.alegria;
					break;
				case Personalidad.TipoDeRespuestaDeDialogoDeHeroina.grosera:
					tipo = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.rabia;
					break;
				case Personalidad.TipoDeRespuestaDeDialogoDeHeroina.timida:
					tipo = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.dolor;
					break;
				case Personalidad.TipoDeRespuestaDeDialogoDeHeroina.pervertida:
					tipo = ControlladorDeGestosFacialesEmocionales.TipoDeExpresion.placer;
					break;
				default:
					throw new ArgumentOutOfRangeException(tipoDeRespuestaDeDialogoDeHeroina.ToString());
				}
				m_controllerExp.ExagerarYSuprimirOtros(tipo, baseConfig.coolDownGeneral);
				Character character = MainChar.instance.character;
				Transform transform = ((character.cameraAtadaTransform != null) ? character.cameraAtadaTransform : character.trasnformParaObservar);
				if (transform != null)
				{
					controllerLook.Mirar(1f, 1f, transform, LookAtControllerV2.LookAtType.fijamente, evadeConstantemente: true, LookAtControllerV2.LookAtType.fijamente, evadeConstantementeEyes: true, 1f, m_prioridadParaController, 1f, ControllerPrioridadConfig.prioridad);
				}
				return true;
			}
			finally
			{
				resultTEMP.Clear();
				m_positiveChanges = 0f;
			}
		}

		protected override float ModificadorDeCoolDown(object arg)
		{
			return 1f;
		}

		protected override float ModificadorDeProbabilidadPorSegundo(object arg)
		{
			return 1f;
		}
	}
}
