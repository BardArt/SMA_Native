using System;
using System.Collections.Generic;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets.TValle.IU.Runtime;
using Assets.TValle.Inputs.Runtime.Globales;
using PixelCrushers.DialogueSystem;
using PixelCrushers.DialogueSystem.UnityGUI;
using TMPro;
using TValleCustomClases;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[HelpURL("http://pixelcrushers.com/dialogue_system/manual/html/selector.html")]
	[AddComponentMenu("Dialogue System/Actor/Player/SelectorTValle")]
	public sealed class SelectorTValle : MonoBehaviour
	{
		[Serializable]
		public class UsableCasteado : IClearable
		{
			public IUsable usable;

			public float distance;

			public void Clear()
			{
				usable = null;
			}
		}

		private static LayerMask DefaultLayer = 1;

		private CoolDown m_cleaningCoolDown = new CoolDown();

		[Tooltip("Layer mask to use when targeting objects; objects on others layers are ignored.")]
		public LayerMask layerMask = DefaultLayer;

		[Tooltip("How to tipTarget.")]
		public Selector.SelectAt selectAt;

		[Tooltip("Don't tipTarget objects farther than this; targets may still be unusable if beyond their usable range.")]
		public float maxSelectionDistance = 30f;

		[HideInInspector]
		[Obsolete("", true)]
		public KeyCode useKey = KeyCode.Space;

		[HideInInspector]
		[Obsolete("", true)]
		public string useButton = "Fire2";

		[Tooltip("Tick to also broadcast to the usable object's children")]
		public bool broadcastToChildren = true;

		[Tooltip("Actor transform to send with OnUse; defaults to this transform")]
		public Transform actorTransform;

		[Tooltip("")]
		public bool useDefaultGUI = true;

		[Tooltip("GUI skin to use for the tipTarget's information (name and use message).")]
		public GUISkin guiSkin;

		[Tooltip("Name of the GUI style in the skin.")]
		public string guiStyleName = "label";

		[Tooltip("Default use message; can be overridden in the tipTarget's Usable component")]
		[ReadOnlyUI]
		public string defaultUseMessage = "(spacebar to interact)";

		[Tooltip("mensage q se traducira y añadira a defaultUseMessage con la tecla de accion")]
		public string toInteractMessage = "to interact";

		public TextAnchor alignment = TextAnchor.UpperCenter;

		public TextStyle textStyle = TextStyle.Shadow;

		public Color textStyleColor = Color.black;

		[Tooltip("Color of the information labels when tipTarget is in range.")]
		public Color inRangeColor = Color.yellow;

		[Tooltip("Color of the information labels when tipTarget is out of range.")]
		public Color outOfRangeColor = Color.gray;

		public Selector.Reticle reticle;

		private RaycastHit[] lastHits = new RaycastHit[50];

		private Collider[] lastColliders = new Collider[50];

		private List<UsableCasteado> usablesCasteados = new List<UsableCasteado>();

		private GUIStyle guiStyle;

		private SimplePoolDeClearables<UsableCasteado> m_pool = new SimplePoolDeClearables<UsableCasteado>();

		private IUsable m_lastDrawed;

		private string heading = string.Empty;

		private string useMessage = string.Empty;

		private SMAActions m_actions;

		public Vector3 CustomPosition { get; set; }

		public SMAActions.PlayerActions acciones => m_actions.Player;

		private void Start()
		{
			m_actions = Singleton<SMAInputSytem>.instance.controls;
			if (Camera.main == null)
			{
				Debug.LogError("Dialogue System: The scene is missing a camera tagged 'MainCamera'. The Selector may not behave the way you expect.", this);
			}
			Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.changed += OnIdiomaChanged;
			LoadDefaultUseMessage();
		}

		private void LoadDefaultUseMessage()
		{
			string text = toInteractMessage;
			if (DialogueManager.DisplaySettings.localizationSettings.localizedText.ContainsField(text))
			{
				text = DialogueManager.DisplaySettings.localizationSettings.localizedText[text];
			}
			text = text.GetLocalizedText();
			defaultUseMessage = string.Format("({0} {1})", "<style=font/Player/Interact>", text);
		}

		private void OnDestroy()
		{
			if (Singleton<ConfiguracionGeneralDeIdioma>.IsInScene)
			{
				Singleton<ConfiguracionGeneralDeIdioma>.instance.idioma.changed -= OnIdiomaChanged;
			}
		}

		private void OnIdiomaChanged(ConfiguracionGeneralDeIdioma.Config.Idioma config, string last, string current)
		{
			heading = string.Empty;
			useMessage = string.Empty;
		}

		private void Update()
		{
			if (!base.enabled || Time.timeScale <= 0f || Camera.main == null || (selectAt == Selector.SelectAt.MousePosition && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()))
			{
				return;
			}
			Run3DRaycast();
			if (!IsUseButtonDown() || usablesCasteados.Count <= 0)
			{
				return;
			}
			usablesCasteados.Sort((UsableCasteado a, UsableCasteado b) => b.usable.prioridad.CompareTo(a.usable.prioridad));
			for (int num = 0; num < usablesCasteados.Count; num++)
			{
				UsableCasteado usableCasteado = usablesCasteados[num];
				IUsable usable = usableCasteado.usable;
				if (!(usableCasteado.distance <= usable.maxUseDistance))
				{
					continue;
				}
				Transform transform = ((actorTransform != null) ? actorTransform : base.transform);
				if (usable.UseMessages)
				{
					if (broadcastToChildren)
					{
						usable.BroadcastMessage("OnUse", transform, SendMessageOptions.DontRequireReceiver);
					}
					else
					{
						usable.SendMessage("OnUse", transform, SendMessageOptions.DontRequireReceiver);
					}
				}
				usable.OnUsado(transform);
				break;
			}
		}

		private void Run3DRaycast()
		{
			for (int i = 0; i < usablesCasteados.Count; i++)
			{
				m_pool.ReturnItem(usablesCasteados[i]);
			}
			usablesCasteados.Clear();
			Ray ray = Camera.main.ScreenPointToRay(GetSelectionPoint());
			int num = Physics.RaycastNonAlloc(ray, lastHits, maxSelectionDistance, layerMask);
			bool flag = false;
			for (int j = 0; j < num; j++)
			{
				RaycastHit raycastHit = lastHits[j];
				IUsable componentInParent = raycastHit.collider.gameObject.GetComponentInParent<IUsable>();
				if (componentInParent != null && componentInParent.enabled && componentInParent.puedeUsarse && raycastHit.distance > 0f)
				{
					flag = true;
					UsableCasteado item = m_pool.GetItem();
					item.usable = componentInParent;
					item.distance = raycastHit.distance;
					usablesCasteados.Add(item);
				}
			}
			num = Physics.OverlapSphereNonAlloc(ray.origin, 0.1f, lastColliders);
			for (int k = 0; k < num; k++)
			{
				IUsable componentInParent2 = lastColliders[k].gameObject.GetComponentInParent<IUsable>();
				if (componentInParent2 != null && componentInParent2.enabled && componentInParent2.puedeUsarse)
				{
					flag = true;
					UsableCasteado item2 = m_pool.GetItem();
					item2.usable = componentInParent2;
					item2.distance = 0f;
					usablesCasteados.Add(item2);
				}
			}
			if (!flag)
			{
				DeselectTarget();
			}
			if (!m_cleaningCoolDown.isOn)
			{
				m_cleaningCoolDown.ApplyNext(60f.Random(0.333f));
				Array.Clear(lastHits, 0, lastHits.Length);
				Array.Clear(lastColliders, 0, lastColliders.Length);
			}
		}

		private bool IsUseButtonDown()
		{
			return acciones.Interact.WasPressedThisFrame();
		}

		private void DeselectTarget()
		{
		}

		private Vector3 GetSelectionPoint()
		{
			return selectAt switch
			{
				Selector.SelectAt.MousePosition => Input.mousePosition, 
				Selector.SelectAt.CustomPosition => CustomPosition, 
				_ => new Vector3(Screen.width / 2, Screen.height / 2), 
			};
		}

		public void OnGUI()
		{
			TextMeshProUGUI label = Singleton<InteractMainLabel>.instance.label;
			bool flag = false;
			try
			{
				if (!useDefaultGUI || usablesCasteados.Count <= 0)
				{
					return;
				}
				UsableCasteado usableCasteado = usablesCasteados[0];
				IUsable usable = usableCasteado.usable;
				float distance = usableCasteado.distance;
				if (usable != null)
				{
					Color color = ((distance <= usable.maxUseDistance) ? inRangeColor : outOfRangeColor);
					if (usable != m_lastDrawed)
					{
						LoadDefaultUseMessage();
						m_lastDrawed = usable;
						useMessage = (string.IsNullOrEmpty(usable.overrideUseMessage) ? defaultUseMessage : usable.overrideUseMessage);
					}
					heading = usable.GetName();
					label.text = useMessage;
					label.color = color;
					flag = true;
				}
			}
			finally
			{
				if (label.enabled != flag)
				{
					label.enabled = flag;
				}
			}
		}
	}
}
