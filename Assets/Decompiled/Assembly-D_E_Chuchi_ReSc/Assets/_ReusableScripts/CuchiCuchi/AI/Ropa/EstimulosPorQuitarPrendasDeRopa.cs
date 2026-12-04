using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Ropa.Estimulos.Clases;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Ropa;
using Assets._ReusableScripts.CuchiCuchi.Ropa.Clases;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.AI.Ropa
{
	public sealed class EstimulosPorQuitarPrendasDeRopa : AplicableBehaviour, IRopaLoaderFrameData
	{
		private Character m_Character;

		private ConsentNecesario m_ConcentNecesario;

		private ConjuntoDeRopaLoader m_ConjuntoDeRopaLoader;

		private SiendoDesvestidoPorCharacter m_SiendoDesvestidoPorCharacter;

		private SiendoPedidoDesvestirPorCharacter m_SiendoPedidoDesvestirPorCharacter;

		[ReadOnlyUI]
		[SerializeField]
		private List<SiendoDesvestidoFrameData> m_pedidosEnFrame = new List<SiendoDesvestidoFrameData>();

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		[ComboBox(typeof(ProveedorPiezasDeRopaIDAttribute))]
		[SerializeField]
		private string m_flagID_Debug;

		[SerializeField]
		private bool m_forzar_Debug;

		public override int updateEvent1Index => 69;

		public ConjuntoDeRopaLoader conjuntoDeRopaLoader => m_ConjuntoDeRopaLoader;

		public SiendoDesvestidoPorCharacter siendoDesvestidoPorCharacter => m_SiendoDesvestidoPorCharacter;

		public SiendoPedidoDesvestirPorCharacter siendoPedidoDesvestirPorCharacter => m_SiendoPedidoDesvestirPorCharacter;

		IReadOnlyList<SiendoDesvestidoFrameData> IRopaLoaderFrameData.enRemoverFrame => m_pedidosEnFrame;

		[Obsolete("Se unificaron los mapas", true)]
		RopaTipoDeSingleton IRopaLoaderFrameData.ropaTipoDeSingleton => m_ConjuntoDeRopaLoader.ropaTipoDeSingleton;

		Character IRopaLoaderFrameData.character => m_ConjuntoDeRopaLoader.character;

		public IRopaManager manager => ((IRopaLoaderFrameData)m_ConjuntoDeRopaLoader).manager;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_Character = this.GetComponentEnRoot<Character>();
			if (m_Character == null)
			{
				throw new ArgumentNullException("m_Character", "m_Character null reference.");
			}
			m_ConcentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConcentNecesario == null)
			{
				throw new ArgumentNullException("m_ConcentNecesario", "m_ConcentNecesario null reference.");
			}
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
			m_ConjuntoDeRopaLoader = this.GetComponentEnRoot<ConjuntoDeRopaLoader>();
			if (m_ConjuntoDeRopaLoader != null)
			{
				m_SiendoDesvestidoPorCharacter = new SiendoDesvestidoPorCharacter(m_ConjuntoDeRopaLoader, m_PrioridadesDeObjetoEstimulado);
				m_SiendoPedidoDesvestirPorCharacter = new SiendoPedidoDesvestirPorCharacter(this, m_PrioridadesDeObjetoEstimulado);
			}
		}

		protected override void OnEnableUnityEvent()
		{
			base.OnEnableUnityEvent();
			if (m_ConjuntoDeRopaLoader != null)
			{
				m_ConjuntoDeRopaLoader.cleaningFrameData += M_ConjuntoDeRopaLoader_cleaningFrameData;
			}
		}

		protected override void OnDisableUnityEvent(bool quitting)
		{
			base.OnDisableUnityEvent(quitting);
			if (m_ConjuntoDeRopaLoader != null)
			{
				m_ConjuntoDeRopaLoader.cleaningFrameData -= M_ConjuntoDeRopaLoader_cleaningFrameData;
			}
		}

		private void M_ConjuntoDeRopaLoader_cleaningFrameData(ConjuntoDeRopaLoader obj)
		{
			m_SiendoDesvestidoPorCharacter?.Update_();
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				m_SiendoPedidoDesvestirPorCharacter?.Update_();
				ResolverPedidos();
			}
			finally
			{
				m_pedidosEnFrame.Clear();
			}
		}

		private void ResolverPedidos()
		{
			for (int i = 0; i < m_pedidosEnFrame.Count; i++)
			{
				SiendoDesvestidoFrameData siendoDesvestidoFrameData = m_pedidosEnFrame[i];
				if (siendoDesvestidoFrameData.flagToFail)
				{
					continue;
				}
				RopaCubre ropaCubre = m_ConjuntoDeRopaLoader.CurrentPiezaCubreFlags(siendoDesvestidoFrameData.piezaID, ignorarOcultas: true);
				if (siendoDesvestidoFrameData.por != m_Character && ropaCubre != RopaCubre.None)
				{
					ParteDelCuerpoHumano estimulada = ropaCubre.ObtenerLaDeMayorPrioridad(Sexo.femenino).ParceToParteDelCuerpoHumano();
					if (!m_ConcentNecesario.EsConsentidoConJerarquia(ConsentNecesario.Contextos.All, TipoDeEstimulo.peticionDesvestidura, DireccionDeEstimulo.recibida, estimulada, ParteQuePuedeEstimular.boca, out var _, out var _))
					{
						continue;
					}
				}
				m_ConjuntoDeRopaLoader.piezasLoader.OcultarPieza(siendoDesvestidoFrameData.piezaID, ocultar: true, out var _);
			}
		}

		public bool TryRegistrarPedido(string PiezaID, bool puedeDesvestir, bool forzar, UnityEngine.Object by)
		{
			if (m_ConjuntoDeRopaLoader == null)
			{
				return false;
			}
			if (forzar)
			{
				m_ConjuntoDeRopaLoader.FlagPiezaID = PiezaID;
				return m_ConjuntoDeRopaLoader.OcultarPieza(ocultar: true, by);
			}
			PiezaDeRopaBase piezaDeRopaBase = m_ConjuntoDeRopaLoader.ObtenerPieza(PiezaID);
			if (piezaDeRopaBase == null)
			{
				return false;
			}
			if (by != null && SiendoDesvestidoFrameData.TryObtenerCharacter(by, out var result))
			{
				SiendoDesvestidoFrameData item = new SiendoDesvestidoFrameData(result, PiezaID, m_ConjuntoDeRopaLoader.character, piezaDeRopaBase, esParcial: false, SoloUnaVez: true);
				item.flagToFail = !puedeDesvestir;
				m_pedidosEnFrame.Add(item);
				return true;
			}
			return false;
		}

		public void InyectData(ref SiendoDesvestidoFrameData data)
		{
			m_pedidosEnFrame.Add(data);
		}

		protected override CustomMonobehaviourBotonConfig Boton5()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "CrearPedido",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar5()
		{
			base.OnAplicar5();
			TryRegistrarPedido(m_flagID_Debug, puedeDesvestir: true, m_forzar_Debug, MainChar.current);
			m_flagID_Debug = string.Empty;
		}
	}
}
