using System;
using UnityEngine;

[Serializable]
public class BufferDeFuerzas
{
	public delegate void FuerzaAplicadaHandler(Vector3 force, Vector3 position, BufferDeFuerzas sender);

	[SerializeField]
	private Rigidbody m_target;

	[NonSerialized]
	private Transform m_targetTransform;

	[SerializeField]
	private Vector3 m_currentFuerza;

	[SerializeField]
	private Vector3 m_localPoint;

	[SerializeField]
	private ForceMode m_debugForceMode;

	[NonSerialized]
	private object m_targetObj;

	[HideInInspector]
	public BufferDeFuerzasConfig config = new BufferDeFuerzasConfig();

	public Rigidbody target => m_target;

	public object targetObj => m_targetObj;

	public event FuerzaAplicadaHandler onFuerzaAplicada;

	public event FuerzaAplicadaHandler onFixedUpdated;

	public void Init(Rigidbody Target, BufferDeFuerzasConfig Config, object targetObj)
	{
		m_targetObj = targetObj;
		m_target = Target;
		m_targetTransform = ((Target != null) ? Target.transform : null);
		if (Config != null)
		{
			config = Config;
		}
	}

	public void AddForce(Vector3 point, Vector3 force)
	{
		if (force.sqrMagnitude != 0f)
		{
			if (config.inverse)
			{
				force *= -1f;
			}
			Transform targetTrans = (m_targetTransform != null) ? m_targetTransform : (m_targetTransform = m_target.transform);
			if (m_currentFuerza.sqrMagnitude <= 0f)
			{
				m_currentFuerza = force;
				m_localPoint = targetTrans.InverseTransformPoint(point);
				return;
			}
			float magnitude = m_currentFuerza.magnitude;
			float magnitude2 = force.magnitude;
			float num = magnitude + magnitude2;
			m_currentFuerza += force;
			Vector3 vector = targetTrans.InverseTransformPoint(point);
			m_localPoint = m_localPoint * (magnitude / num) + vector * (magnitude2 / num);
		}
	}

	public void ResetForces()
	{
		m_currentFuerza = Vector3.zero;
		m_localPoint = Vector3.zero;
	}

	public void DoFixedUpdate(FuerzaAplicadaHandler OnFuerzaAplicada = null)
	{
		if (m_target == null)
		{
			return;
		}
		if (m_currentFuerza.sqrMagnitude < 0.01f)
		{
			m_currentFuerza = Vector3.zero;
			m_localPoint = Vector3.zero;
			if (this.onFixedUpdated != null)
			{
				Transform idleTrans = (m_targetTransform != null) ? m_targetTransform : (m_targetTransform = m_target.transform);
				this.onFixedUpdated.Invoke(Vector3.zero, idleTrans.position, this);
			}
			return;
		}
		Transform targetTrans = (m_targetTransform != null) ? m_targetTransform : (m_targetTransform = m_target.transform);
		Vector3 vector = Vector3.zero;
		Vector3 position = targetTrans.TransformPoint(m_localPoint);
		try
		{
			float num = Mathf.Clamp(config.time / Time.fixedDeltaTime, 1f, float.MaxValue);
			vector = m_currentFuerza / num;
			try
			{
				Vector3 force = vector * config.modificador;
				m_target.AddForceAtPosition(force, position, m_debugForceMode);
				_ = config.debugDraw;
				OnFuerzaAplicada?.Invoke(force, position, this);
				this.onFuerzaAplicada?.Invoke(force, position, this);
			}
			finally
			{
				m_currentFuerza -= vector;
			}
		}
		finally
		{
			this.onFixedUpdated?.Invoke(vector, position, this);
		}
	}
}
