using UnityEngine;

[RequireComponent(typeof(Light))]
public class ChangeLightRangeByScale : MonoBehaviour
{
	public float modificador = 1f;

	private Light m_Light;

	[SerializeField]
	private float m_defaultRange;

	private void Awake()
	{
		m_Light = GetComponent<Light>();
		m_defaultRange = m_Light.range;
	}

	private void Start()
	{
	}

	private void Update()
	{
		Vector3 localScale = base.transform.localScale;
		float num = (localScale.x + localScale.y + localScale.z) / 3f;
		float num2 = m_defaultRange * num - m_defaultRange;
		m_Light.range = Mathf.Clamp(m_defaultRange + num2 * modificador, 0f, float.MaxValue);
	}
}
