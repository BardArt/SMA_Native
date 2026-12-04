using System;
using System.Collections;
using Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Globales;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;

namespace Assets.Base.Behaviours.Runtime.Lights
{
	[RequireComponent(typeof(Light))]
	public class LuzDeScena : CustomMonobehaviour
	{
		[Serializable]
		public class EmosionData
		{
			public Renderer renderer;

			public int index;
		}

		[SerializeField]
		private bool m_administrarMaterialesEmisores;

		[SerializeField]
		private TipoDeLuzDeScena m_tipo;

		[SerializeField]
		private EmosionData[] m_emosionData;

		private LuzIntensidadModificable m_LuzIntensidadModificable;

		private ModificadorDeFloat m_Modificador;

		private EmisionIntensidadModificable m_EmisionIntensidadModificable;

		private ModificadorDeFloat m_ModificadorMat;

		private CoroutineCapsule m_CoroutineCapsule;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			if (m_tipo == TipoDeLuzDeScena.None)
			{
				throw new InvalidOperationException();
			}
			m_LuzIntensidadModificable = this.GetComponentNotNull<LuzIntensidadModificable>();
			if (m_administrarMaterialesEmisores && m_emosionData.Length != 0)
			{
				m_EmisionIntensidadModificable = this.GetComponentNotNull<EmisionIntensidadModificable>();
				EmosionData[] emosionData = m_emosionData;
				foreach (EmosionData emosionData2 in emosionData)
				{
					m_EmisionIntensidadModificable.AddTarget(emosionData2.renderer, emosionData2.index);
				}
			}
			m_CoroutineCapsule = new CoroutineCapsule(UpdateIntencidadRutine(), this, new CoroutineCapsuleConfig
			{
				autoRestart = true,
				autoStart = true
			});
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			m_Modificador = m_LuzIntensidadModificable.modificable.ObtenerModificadorNotNull(this);
			if (m_EmisionIntensidadModificable != null)
			{
				m_ModificadorMat = m_EmisionIntensidadModificable.modificable.ObtenerModificadorNotNull(this);
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			m_Modificador?.TryRemoverDeOwner();
			m_ModificadorMat?.TryRemoverDeOwner();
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
					if (m_ModificadorMat != null)
					{
						m_ModificadorMat.valor.valor = current.indoorPrimariaIntensity;
					}
					break;
				case TipoDeLuzDeScena.segundaria:
					m_Modificador.valor.valor = current.indoorSecondaryIntensity;
					if (m_ModificadorMat != null)
					{
						m_ModificadorMat.valor.valor = current.indoorSecondaryIntensity;
					}
					break;
				case TipoDeLuzDeScena.ambiente:
					m_Modificador.valor.valor = current.sunIntensity;
					if (m_ModificadorMat != null)
					{
						m_ModificadorMat.valor.valor = current.sunIntensity;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException(m_tipo.ToString());
				}
			}
		}
	}
}
