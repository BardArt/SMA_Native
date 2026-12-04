using UnityEngine;

[RequireComponent(typeof(Canvas))]
public class SetCameraToCanvas : MonoBehaviour
{
	private Canvas m_canvas;

	public Camera cameraToSetToCanvas;

	private void Start()
	{
		m_canvas = GetComponent<Canvas>();
	}

	private void Update()
	{
		if (m_canvas.worldCamera != cameraToSetToCanvas)
		{
			m_canvas.worldCamera = cameraToSetToCanvas;
		}
	}
}
