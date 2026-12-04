using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public class SimpleTooltip : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public delegate void OnShowing(ref string infoLeft, ref string infoRight);

	public SimpleTooltipStyle simpleTooltipStyle;

	public float widthMod = 1f;

	[TextArea(5, 15)]
	public string infoLeft = "Hello";

	[TextArea]
	public string infoRight = "";

	private STController tooltipController;

	private EventSystem eventSystem;

	private bool cursorInside;

	private bool isUIObject;

	private bool showing;

	public event OnShowing onShowing;

	private void Awake()
	{
		eventSystem = Object.FindObjectOfType<EventSystem>();
		tooltipController = Object.FindObjectOfType<STController>();
		if (!tooltipController)
		{
			tooltipController = AddTooltipPrefabToScene();
		}
		if (!tooltipController)
		{
			Debug.LogWarning("Could not find the Tooltip prefab");
			Debug.LogWarning("Make sure you don't have any other prefabs named `SimpleTooltip`");
		}
		if ((bool)GetComponent<RectTransform>())
		{
			isUIObject = true;
		}
		if (!simpleTooltipStyle)
		{
			simpleTooltipStyle = Resources.Load<SimpleTooltipStyle>("STDefault");
		}
	}

	private void OnDisable()
	{
		HideTooltip();
	}

	private void OnDestroy()
	{
		HideTooltip();
	}

	private void Update()
	{
		if (cursorInside)
		{
			tooltipController.ShowTooltip();
		}
	}

	public static STController AddTooltipPrefabToScene()
	{
		return Object.Instantiate(Resources.Load<GameObject>("SimpleTooltip")).GetComponentInChildren<STController>();
	}

	private void OnMouseOver()
	{
		if (!isUIObject)
		{
			if ((bool)eventSystem && eventSystem.IsPointerOverGameObject())
			{
				HideTooltip();
			}
			else
			{
				ShowTooltip();
			}
		}
	}

	private void OnMouseExit()
	{
		if (!isUIObject)
		{
			HideTooltip();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (isUIObject)
		{
			ShowTooltip();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (isUIObject)
		{
			HideTooltip();
		}
	}

	public void ShowTooltip()
	{
		if (Cursor.visible)
		{
			this.onShowing?.Invoke(ref infoLeft, ref infoRight);
			showing = true;
			cursorInside = true;
			tooltipController.SetCustomStyledText(infoLeft, simpleTooltipStyle, STController.TextAlign.Left, widthMod);
			tooltipController.SetCustomStyledText(infoRight, simpleTooltipStyle, STController.TextAlign.Right, widthMod);
			tooltipController.ShowTooltip();
		}
	}

	public void HideTooltip()
	{
		if (showing)
		{
			showing = false;
			cursorInside = false;
			tooltipController.HideTooltip();
		}
	}

	private void Reset()
	{
		if (!simpleTooltipStyle)
		{
			simpleTooltipStyle = Resources.Load<SimpleTooltipStyle>("STDefault");
		}
		if (!GetComponent<RectTransform>() && !GetComponent<Collider>())
		{
			base.gameObject.AddComponent<BoxCollider>();
		}
	}
}
