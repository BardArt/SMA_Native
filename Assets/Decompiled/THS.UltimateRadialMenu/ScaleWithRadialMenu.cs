using UnityEngine;

public class ScaleWithRadialMenu : MonoBehaviour
{
	private UltimateRadialMenu m_THSDona;

	private bool m_esValido;

	private void Start()
	{
		m_THSDona = base.transform.root.GetComponentInChildren<UltimateRadialMenu>(includeInactive: true);
		m_esValido = m_THSDona != null;
	}

	private void Update()
	{
		if (m_esValido)
		{
			base.transform.localScale = Vector3.one * (m_THSDona.menuSize / 10f);
		}
	}
}
