using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime.Modales;
using Assets.TValle.IU.Runtime.Modales.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Modales.Globales
{
	[RequireComponent(typeof(Canvas))]
	public class ModalWindow : Singleton<ModalWindow>, IModalWindow
	{
		[SerializeField]
		private ConfirmacionMiembros m_confirmacion;

		[SerializeField]
		private ConfirmacionMiembros m_bigConfirmacion;

		[SerializeField]
		private ConfirmacionResolutionMiembros m_confirmacionResolution;

		[SerializeField]
		private TextInputDialog m_nameInput;

		[SerializeField]
		private ErrorDialog m_errorDialog;

		[SerializeField]
		private InfoDialog m_bigInfo;

		[SerializeField]
		private SavingPortraitDialog m_SavingPortraitDialog;

		[SerializeField]
		private SavingPortraitDialog m_SavingPortraitDialogWide;

		[SerializeField]
		private SavingPortraitDialog m_SavingJobPortraitDialog;

		[SerializeField]
		private TemporalInfoDialog m_TemporalInfoDialog;

		[SerializeField]
		private PortraitsDialog m_PortraitsDialog;

		[SerializeField]
		private PosePortraitsDialog m_PosePortraitsDialog;

		[SerializeField]
		private GesturePortraitsDialog m_GesturePortraitsDialog;

		[SerializeField]
		private MakeoverPortraitsDialog m_MakeoverPortraitsDialog;

		[SerializeField]
		private OutfitPortraitsDialog m_OutfitPortraitsDialog;

		[SerializeField]
		private InterpretationPortraitsDialog m_InterpretationPortraitsDialog;

		[SerializeField]
		private NewGameInputDialog m_NewGameInputDialog;

		[SerializeField]
		private NumberInputDialog m_NumberInputDialog;

		[SerializeField]
		private CurrentWorkingModelsPortraitsDialog m_CurrentWorkingModelsPortraitsDialog;

		[SerializeField]
		private CurrentWorkingModelsPortraitsDialog m_CurrentModelsInCampaingPortraitsDialog;

		[SerializeField]
		private CurrentAvailableJobsPortraitsDialog m_CurrentAvailableJobsPortraitsDialog;

		[SerializeField]
		private CurrentAvailableOfficesPortraitsDialog m_CurrentAvailableOfficesPortraitsDialog;

		private Canvas m_Canvas;

		[ReadOnlyUI]
		[SerializeField]
		private List<GameObject> m_modalesUsando = new List<GameObject>();

		private HashSet<string> m_confirmacionesIgnorando = new HashSet<string>();

		[Obsolete("", true)]
		private ModificadorDeBool m_inputMod;

		[SerializeField]
		private ModificadorDeBool m_hideCursor;

		[SerializeField]
		private string m_errorAcumulado;

		private Queue<Action> m_mostrarAlDesocuparse = new Queue<Action>();

		[SerializeField]
		private Component m_mostrarNextEditor;

		public Canvas canvas => m_Canvas;

		public bool isShowing => m_modalesUsando.Count > 0;

		public event Action<IModalWindow> showingStateChanged;

		protected override void InitData(bool esEditorTime)
		{
		}

		protected override void DoAwake()
		{
			base.DoAwake();
			if (m_confirmacion == null)
			{
				throw new ArgumentNullException("m_confirmacion", "m_confirmacion null reference.");
			}
			if (m_bigConfirmacion == null)
			{
				throw new ArgumentNullException("m_bigConfirmacion", "m_bigConfirmacion null reference.");
			}
			if (m_confirmacionResolution == null)
			{
				throw new ArgumentNullException("m_confirmacionResolution", "m_confirmacionResolution null reference.");
			}
			if (m_nameInput == null)
			{
				throw new ArgumentNullException("m_nameInput", "m_nameInput null reference.");
			}
			if (m_errorDialog == null)
			{
				throw new ArgumentNullException("m_errorDialog", "m_errorDialog null reference.");
			}
			if (m_bigInfo == null)
			{
				throw new ArgumentNullException("m_bigInfo", "m_bigInfo null reference.");
			}
			if (m_SavingPortraitDialog == null)
			{
				throw new ArgumentNullException("m_SavingPortraitDialog", "m_SavingPortraitDialog null reference.");
			}
			if (m_SavingPortraitDialogWide == null)
			{
				throw new ArgumentNullException("m_SavingPortraitDialogWide", "m_SavingPortraitDialogWide null reference.");
			}
			if (m_SavingJobPortraitDialog == null)
			{
				throw new ArgumentNullException("m_SavingJobPortraitDialog", "m_SavingJobPortraitDialog null reference.");
			}
			if (m_TemporalInfoDialog == null)
			{
				throw new ArgumentNullException("m_TemporalInfoDialog", "m_TemporalInfoDialog null reference.");
			}
			if (m_PortraitsDialog == null)
			{
				throw new ArgumentNullException("m_PortraitsDialog", "m_PortraitsDialog null reference.");
			}
			if (m_PosePortraitsDialog == null)
			{
				throw new ArgumentNullException("m_PosePortraitsDialog", "m_PosePortraitsDialog null reference.");
			}
			if (m_GesturePortraitsDialog == null)
			{
				throw new ArgumentNullException("m_GesturePortraitsDialog", "m_GesturePortraitsDialog null reference.");
			}
			if (m_MakeoverPortraitsDialog == null)
			{
				throw new ArgumentNullException("m_MakeoverPortraitsDialog", "m_MakeoverPortraitsDialog null reference.");
			}
			if (m_OutfitPortraitsDialog == null)
			{
				throw new ArgumentNullException("m_OutfitPortraitsDialog", "m_OutfitPortraitsDialog null reference.");
			}
			if (m_CurrentWorkingModelsPortraitsDialog == null)
			{
				throw new ArgumentNullException("m_CurrentWorkingModelsPortraitsDialog", "m_CurrentWorkingModelsPortraitsDialog null reference.");
			}
			if (m_CurrentModelsInCampaingPortraitsDialog == null)
			{
				throw new ArgumentNullException("m_CurrentModelsInCampaingPortraitsDialog", "m_CurrentModelsInCampaingPortraitsDialog null reference.");
			}
			if (m_CurrentAvailableJobsPortraitsDialog == null)
			{
				throw new ArgumentNullException("m_CurrentAvailableJobsPortraitsDialog", "m_CurrentAvailableJobsPortraitsDialog null reference.");
			}
			if (m_CurrentAvailableOfficesPortraitsDialog == null)
			{
				throw new ArgumentNullException("m_CurrentAvailableOfficesPortraitsDialog", "m_CurrentAvailableOfficesPortraitsDialog null reference.");
			}
			if (m_InterpretationPortraitsDialog == null)
			{
				throw new ArgumentNullException("m_InterpretationPortraitsDialog", "m_InterpretationPortraitsDialog null reference.");
			}
			if (m_NewGameInputDialog == null)
			{
				throw new ArgumentNullException("m_NewGameInputDialog", "m_NewGameInputDialog null reference.");
			}
			if (m_NumberInputDialog == null)
			{
				throw new ArgumentNullException("m_NumberInputDialog", "m_NumberInputDialog null reference.");
			}
			m_Canvas = GetComponent<Canvas>();
			m_Canvas.enabled = false;
			m_hideCursor = Singleton<ConfiguracionGeneralDeMouse>.instance.canHideCursorModificableAnd.ObtenerModificadorNotNull(this);
		}

		protected override void OnDestroyed(bool wasInitiated)
		{
			base.OnDestroyed(wasInitiated);
			ClearAll();
			m_hideCursor?.TryRemoverDeOwner();
		}

		private void Update()
		{
			if (!string.IsNullOrWhiteSpace(m_errorAcumulado) && !isShowing)
			{
				InfoDialog error = MostrarBigInfoDialog();
				error.pregunta.text = "Error: " + m_errorAcumulado;
				error.aceptar.onClick.AddListener(delegate
				{
					Clear(error);
				});
				m_errorAcumulado = string.Empty;
			}
			if (!isShowing && m_mostrarAlDesocuparse.Count > 0)
			{
				m_mostrarAlDesocuparse.Dequeue()?.Invoke();
			}
		}

		public void ClearAll()
		{
			if (m_Canvas != null)
			{
				m_Canvas.enabled = false;
			}
			foreach (GameObject item in m_modalesUsando)
			{
				if (item != null)
				{
					UnityEngine.Object.Destroy(item);
				}
			}
			m_modalesUsando.Clear();
			m_hideCursor.valor.valor = true;
			this.showingStateChanged?.Invoke(this);
		}

		public void Clear(MonoBehaviour modal)
		{
			if (modal == null)
			{
				return;
			}
			for (int num = m_modalesUsando.Count - 1; num >= 0; num--)
			{
				GameObject gameObject = m_modalesUsando[num];
				if (gameObject == modal.gameObject)
				{
					m_modalesUsando.RemoveAt(num);
					UnityEngine.Object.Destroy(gameObject);
				}
			}
			if (m_Canvas != null && m_modalesUsando.Count == 0)
			{
				m_Canvas.enabled = false;
				m_modalesUsando.Clear();
				m_hideCursor.valor.valor = true;
			}
			this.showingStateChanged?.Invoke(this);
		}

		public void Clear<T>()
		{
			for (int num = m_modalesUsando.Count - 1; num >= 0; num--)
			{
				GameObject gameObject = m_modalesUsando[num];
				if (gameObject.TryGetComponent<T>(out var _))
				{
					m_modalesUsando.RemoveAt(num);
					UnityEngine.Object.Destroy(gameObject);
				}
			}
			if (m_Canvas != null && m_modalesUsando.Count == 0)
			{
				m_Canvas.enabled = false;
				m_modalesUsando.Clear();
				m_hideCursor.valor.valor = true;
			}
			this.showingStateChanged?.Invoke(this);
		}

		private void OnShowing(RectTransform showing)
		{
			if (showing == null)
			{
				throw new ArgumentNullException("showing", "showing null reference.");
			}
			showing.anchorMin = Vector2.zero;
			showing.anchorMax = Vector2.one;
			showing.position = Vector2.zero;
			showing.offsetMin = Vector2.zero;
			showing.offsetMax = Vector2.zero;
			m_Canvas.enabled = true;
			m_modalesUsando.Add(showing.gameObject);
			m_hideCursor.valor.valor = false;
			this.showingStateChanged?.Invoke(this);
		}

		public bool EstaIgnorandoConfirmacion(string accionID)
		{
			if (string.IsNullOrWhiteSpace(accionID))
			{
				return false;
			}
			return m_confirmacionesIgnorando.Contains(accionID);
		}

		public void IgnorandoConfirmacion(string accionID)
		{
			if (!string.IsNullOrWhiteSpace(accionID))
			{
				m_confirmacionesIgnorando.Add(accionID);
			}
		}

		public void MostrarBajaPrioridad(Action accion)
		{
			m_mostrarAlDesocuparse.Enqueue(accion);
		}

		public ConfirmacionMiembros MostrarConfirmacion()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			ConfirmacionMiembros confirmacionMiembros = UnityEngine.Object.Instantiate(m_confirmacion, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(confirmacionMiembros.GetComponent<RectTransform>());
			return confirmacionMiembros;
		}

		public ConfirmacionMiembros MostrarBigConfirmacion()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			ConfirmacionMiembros confirmacionMiembros = UnityEngine.Object.Instantiate(m_bigConfirmacion, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(confirmacionMiembros.GetComponent<RectTransform>());
			return confirmacionMiembros;
		}

		public ConfirmacionResolutionMiembros MostrarConfirmacionResoulution()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			ConfirmacionResolutionMiembros confirmacionResolutionMiembros = UnityEngine.Object.Instantiate(m_confirmacionResolution, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(confirmacionResolutionMiembros.GetComponent<RectTransform>());
			return confirmacionResolutionMiembros;
		}

		public TextInputDialog MostrarTextInputDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			TextInputDialog textInputDialog = UnityEngine.Object.Instantiate(m_nameInput, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(textInputDialog.GetComponent<RectTransform>());
			return textInputDialog;
		}

		public ErrorDialog MostrarErrorDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			ErrorDialog errorDialog = UnityEngine.Object.Instantiate(m_errorDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(errorDialog.GetComponent<RectTransform>());
			return errorDialog;
		}

		public InfoDialog MostrarBigInfoDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			InfoDialog infoDialog = UnityEngine.Object.Instantiate(m_bigInfo, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(infoDialog.GetComponent<RectTransform>());
			return infoDialog;
		}

		public void MostrarTextInputDialog(TextInputDialog instancia)
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			OnShowing(instancia.GetComponent<RectTransform>());
		}

		public SavingPortraitDialog MostrarSavingPortraitDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			SavingPortraitDialog savingPortraitDialog = UnityEngine.Object.Instantiate(m_SavingPortraitDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(savingPortraitDialog.GetComponent<RectTransform>());
			return savingPortraitDialog;
		}

		public SavingPortraitDialog MostrarSavingPortraitDialogWide()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			SavingPortraitDialog savingPortraitDialog = UnityEngine.Object.Instantiate(m_SavingPortraitDialogWide, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(savingPortraitDialog.GetComponent<RectTransform>());
			return savingPortraitDialog;
		}

		public SavingPortraitDialog MostrarSavingJobPortraitDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			SavingPortraitDialog savingPortraitDialog = UnityEngine.Object.Instantiate(m_SavingJobPortraitDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(savingPortraitDialog.GetComponent<RectTransform>());
			return savingPortraitDialog;
		}

		public TemporalInfoDialog MostrarTemporalInfoDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			TemporalInfoDialog temporalInfoDialog = UnityEngine.Object.Instantiate(m_TemporalInfoDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(temporalInfoDialog.GetComponent<RectTransform>());
			return temporalInfoDialog;
		}

		public PortraitsDialog MostrarPortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			PortraitsDialog portraitsDialog = UnityEngine.Object.Instantiate(m_PortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(portraitsDialog.GetComponent<RectTransform>());
			return portraitsDialog;
		}

		public PosePortraitsDialog MostrarPosePortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			PosePortraitsDialog posePortraitsDialog = UnityEngine.Object.Instantiate(m_PosePortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(posePortraitsDialog.GetComponent<RectTransform>());
			return posePortraitsDialog;
		}

		public GesturePortraitsDialog MostrarGesturePortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			GesturePortraitsDialog gesturePortraitsDialog = UnityEngine.Object.Instantiate(m_GesturePortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(gesturePortraitsDialog.GetComponent<RectTransform>());
			return gesturePortraitsDialog;
		}

		public MakeoverPortraitsDialog MostrarMakeoverPortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			MakeoverPortraitsDialog makeoverPortraitsDialog = UnityEngine.Object.Instantiate(m_MakeoverPortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(makeoverPortraitsDialog.GetComponent<RectTransform>());
			return makeoverPortraitsDialog;
		}

		public OutfitPortraitsDialog MostrarOutfitPortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			OutfitPortraitsDialog outfitPortraitsDialog = UnityEngine.Object.Instantiate(m_OutfitPortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(outfitPortraitsDialog.GetComponent<RectTransform>());
			return outfitPortraitsDialog;
		}

		public CurrentWorkingModelsPortraitsDialog MostrarCurrentWorkingModelsPortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			CurrentWorkingModelsPortraitsDialog currentWorkingModelsPortraitsDialog = UnityEngine.Object.Instantiate(m_CurrentWorkingModelsPortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(currentWorkingModelsPortraitsDialog.GetComponent<RectTransform>());
			return currentWorkingModelsPortraitsDialog;
		}

		public CurrentWorkingModelsPortraitsDialog MostrarCurrentModelsInCampaingPortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			CurrentWorkingModelsPortraitsDialog currentWorkingModelsPortraitsDialog = UnityEngine.Object.Instantiate(m_CurrentModelsInCampaingPortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(currentWorkingModelsPortraitsDialog.GetComponent<RectTransform>());
			return currentWorkingModelsPortraitsDialog;
		}

		public CurrentAvailableJobsPortraitsDialog MostrarCurrentAvailableJobsPortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			CurrentAvailableJobsPortraitsDialog currentAvailableJobsPortraitsDialog = UnityEngine.Object.Instantiate(m_CurrentAvailableJobsPortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(currentAvailableJobsPortraitsDialog.GetComponent<RectTransform>());
			return currentAvailableJobsPortraitsDialog;
		}

		public CurrentAvailableOfficesPortraitsDialog MostrarCurrentAvailableOfficesPortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			CurrentAvailableOfficesPortraitsDialog currentAvailableOfficesPortraitsDialog = UnityEngine.Object.Instantiate(m_CurrentAvailableOfficesPortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(currentAvailableOfficesPortraitsDialog.GetComponent<RectTransform>());
			return currentAvailableOfficesPortraitsDialog;
		}

		public InterpretationPortraitsDialog MostrarInterpretationProfilePortraitsDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			InterpretationPortraitsDialog interpretationPortraitsDialog = UnityEngine.Object.Instantiate(m_InterpretationPortraitsDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(interpretationPortraitsDialog.GetComponent<RectTransform>());
			return interpretationPortraitsDialog;
		}

		public NewGameInputDialog MostrarNewGameInputDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			NewGameInputDialog newGameInputDialog = UnityEngine.Object.Instantiate(m_NewGameInputDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(newGameInputDialog.GetComponent<RectTransform>());
			return newGameInputDialog;
		}

		public NumberInputDialog MostrarNumberInputDialog()
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			NumberInputDialog numberInputDialog = UnityEngine.Object.Instantiate(m_NumberInputDialog, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(numberInputDialog.GetComponent<RectTransform>());
			return numberInputDialog;
		}

		public T MostrarGeneric<T>(T prefab) where T : Component
		{
			if (isShowing)
			{
				throw new InvalidOperationException();
			}
			T val = UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity, m_Canvas.transform);
			OnShowing(val.GetComponent<RectTransform>());
			return val;
		}

		public void AcumularErrores(Exception error, UnityEngine.Object contexto = null)
		{
			AcumularErrores(error.Message, contexto);
		}

		public void AcumularErrores(string error, UnityEngine.Object contexto = null)
		{
			Debug.LogError(error, contexto);
			m_errorAcumulado = m_errorAcumulado + "\n - " + error;
			if (contexto != null)
			{
				m_errorAcumulado = m_errorAcumulado + " on " + contexto.name;
			}
		}

		public override SingletonEditorBotones Boton1()
		{
			return new SingletonEditorBotones
			{
				text = "MostrarConfirmacion",
				editorTimeVisible = false
			};
		}

		public override void Aplicar1()
		{
			base.Aplicar1();
			MostrarConfirmacion();
		}

		public override SingletonEditorBotones Boton2()
		{
			return new SingletonEditorBotones
			{
				text = "Mostrar Pose Portraits",
				editorTimeVisible = false
			};
		}

		public override void Aplicar2()
		{
			MostrarPosePortraitsDialog();
		}

		public override SingletonEditorBotones Boton3()
		{
			return new SingletonEditorBotones
			{
				text = "MostrarTextInputDialog",
				editorTimeVisible = false
			};
		}

		public override void Aplicar3()
		{
			base.Aplicar3();
			MostrarTextInputDialog();
		}

		public override SingletonEditorBotones Boton4()
		{
			return new SingletonEditorBotones
			{
				text = "MostrarErrorDialog",
				editorTimeVisible = false
			};
		}

		public override void Aplicar4()
		{
			base.Aplicar4();
			MostrarErrorDialog();
		}

		public override SingletonEditorBotones Boton5()
		{
			return new SingletonEditorBotones
			{
				text = "Mostrar interpretation Portraits",
				editorTimeVisible = false
			};
		}

		public override void Aplicar5()
		{
			base.Aplicar5();
			MostrarInterpretationProfilePortraitsDialog();
		}

		public override SingletonEditorBotones Boton6()
		{
			return new SingletonEditorBotones
			{
				text = "Mostrar Number Input",
				editorTimeVisible = false
			};
		}

		public override void Aplicar6()
		{
			MostrarNumberInputDialog();
		}
	}
}
