using System;
using Assets;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales.Clases;
using UnityEngine;

[Serializable]
public class EmulatedMousePosition
{
	[SerializeField]
	private Vector2 m_emulatedMousePosition;

	[SerializeField]
	private float minXLimit;

	[SerializeField]
	private float maxXLimit;

	[SerializeField]
	private float minYLimit;

	[SerializeField]
	private float maxYLimit;

	[SerializeField]
	private ModificableDeFloat m_minXLimitMousePosition = new ModificableDeFloat(-1f);

	[SerializeField]
	private ModificableDeFloat m_maxXLimitMousePosition = new ModificableDeFloat(2f);

	[SerializeField]
	private ModificableDeFloat m_minYLimitMousePosition = new ModificableDeFloat(-1f);

	[SerializeField]
	private ModificableDeFloat m_maxYLimitMousePosition = new ModificableDeFloat(2f);

	public ModificableDeFloat minXLimitMousePosition => m_minXLimitMousePosition;

	public ModificableDeFloat maxXLimitMousePosition => m_maxXLimitMousePosition;

	public ModificableDeFloat minYLimitMousePosition => m_minYLimitMousePosition;

	public ModificableDeFloat maxYLimitMousePosition => m_maxYLimitMousePosition;

	public Vector2 viewportPosition
	{
		get
		{
			return m_emulatedMousePosition;
		}
		set
		{
			m_emulatedMousePosition = LimitarMaxViewPortPosition(value);
		}
	}

	public EmulatedMousePosition(float MinXLimit, float MaxXLimit, float MinYLimit, float MaxYLimit)
	{
		minXLimit = MinXLimit;
		maxXLimit = MaxXLimit;
		minYLimit = MinYLimit;
		maxYLimit = MaxYLimit;
	}

	public void SetToInitial(Vector2 initial)
	{
		m_emulatedMousePosition = initial;
	}

	public void ForzarSinLimitar(Vector2 forzada)
	{
		m_emulatedMousePosition = forzada;
	}

	public void Forzar(Vector2 forzada)
	{
		m_emulatedMousePosition = LimitarMaxViewPortPosition(forzada);
	}

	public void Update(InputProxyVirtualesV2 toolMovement, float sensivilidadX, float sensivilidadY, float modSensi)
	{
		UpdateMouseViewPortPositionWithInputs(ref m_emulatedMousePosition, toolMovement, sensivilidadX, sensivilidadY, modSensi);
	}

	private Vector2 LimitarMaxViewPortPosition(Vector2 t)
	{
		t.x = Mathf.Clamp(t.x, m_minXLimitMousePosition.MaximoValorIncluyendo(minXLimit), m_maxXLimitMousePosition.MinimoValorIncluyendo(maxXLimit));
		t.y = Mathf.Clamp(t.y, m_minYLimitMousePosition.MaximoValorIncluyendo(minYLimit), m_maxYLimitMousePosition.MinimoValorIncluyendo(maxYLimit));
		return t;
	}

	public void UpdateMouseViewPortPositionWithInputs(ref Vector2 emulatedMousePosition, InputProxyVirtualesV2 toolMovement, float sensivilidadX, float sensivilidadY, float modSensi)
	{
		ConfiguracionGeneralDeInputs.Axis2D viewportMovement = Singleton<ConfiguracionGeneralDeInputs>.instance.viewportMovement;
		float sensivilidadGeneral = viewportMovement.sensivilidadGeneral;
		UpdateMouseViewPortPosition(ref emulatedMousePosition, toolMovement.MouseXAxis, toolMovement.MouseYAxis, sensivilidadX * viewportMovement.sensivilidadX, sensivilidadY * viewportMovement.sensivilidadY, modSensi * sensivilidadGeneral);
	}

	public void UpdateMouseViewPortPosition(ref Vector2 emulatedMousePosition, float MouseXAxis, float MouseYAxis, float sensivilidadX, float sensivilidadY, float modSensi)
	{
		float num = MouseXAxis * sensivilidadX * modSensi;
		float num2 = MouseYAxis * sensivilidadY * modSensi;
		emulatedMousePosition.y += num2;
		emulatedMousePosition.x += num;
		emulatedMousePosition = LimitarMaxViewPortPosition(emulatedMousePosition);
	}
}
