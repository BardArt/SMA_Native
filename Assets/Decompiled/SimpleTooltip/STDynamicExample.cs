using UnityEngine;

public class STDynamicExample : MonoBehaviour
{
	public SimpleTooltipStyle dynamicTooltipStyle;

	public string tooltipText = "";

	public void AddTooltip()
	{
		SimpleTooltip component = GetComponent<SimpleTooltip>();
		if ((bool)component)
		{
			component.infoLeft = "You can also change the text after. Remember that ~tags `still !work";
			component.ShowTooltip();
			return;
		}
		component = base.gameObject.AddComponent<SimpleTooltip>();
		component.infoLeft = tooltipText;
		component.ShowTooltip();
		if ((bool)dynamicTooltipStyle)
		{
			component.simpleTooltipStyle = dynamicTooltipStyle;
		}
	}
}
