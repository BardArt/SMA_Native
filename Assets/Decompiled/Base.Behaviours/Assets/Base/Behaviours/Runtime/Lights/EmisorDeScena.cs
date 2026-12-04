using System;
using System.Collections;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Lights
{
	[RequireComponent(typeof(Renderer))]
	public class EmisorDeScena : CustomMonobehaviour
	{
		[SerializeField]
		private TipoDeLuzDeScena m_tipo;

		[SerializeField]
		private Material m_emisorOriginal;

		private Renderer m_Renderer;

		private EmisionIntensidadModificable m_EmisionIntensidadModificable;

		private ModificadorDeFloat m_Modificador;

		private CoroutineCapsule m_CoroutineCapsule;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Renderer = GetComponent<Renderer>();
			if (m_tipo == TipoDeLuzDeScena.None)
			{
				throw new InvalidOperationException();
			}
			if (m_emisorOriginal == null)
			{
				throw new ArgumentNullException("m_emisorOriginal", "m_emisorOriginal null reference.");
			}
			m_EmisionIntensidadModificable = this.GetComponentNotNull<EmisionIntensidadModificable>();
			m_EmisionIntensidadModificable.AddTarget(m_Renderer, m_Renderer.sharedMaterials.IndexOf(m_emisorOriginal));
			m_CoroutineCapsule = new CoroutineCapsule(UpdateIntencidadRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Modificador = m_EmisionIntensidadModificable.modificable.ObtenerModificadorNotNull(this);
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Modificador?.TryRemoverDeOwner();
		}

		private IEnumerator UpdateIntencidadRutine()
		{
			WaitForSeconds w = new WaitForSeconds(2f.Random(0.2f));
			while (true)
			{
				yield return w;
				ConfiguracionDeLucesDeScena.User_Data current = Singleton<ConfiguracionDeLucesDeScena>.instance.current;
				switch (m_tipo)
				{
				case TipoDeLuzDeScena.primaria:
					m_Modificador.valor.valor = current.indoorPrimariaIntensity;
					break;
				case TipoDeLuzDeScena.segundaria:
					m_Modificador.valor.valor = current.indoorSecondaryIntensity;
					break;
				case TipoDeLuzDeScena.ambiente:
					m_Modificador.valor.valor = current.sunIntensity;
					break;
				default:
					throw new ArgumentOutOfRangeException(m_tipo.ToString());
				}
			}
		}
	}
}
