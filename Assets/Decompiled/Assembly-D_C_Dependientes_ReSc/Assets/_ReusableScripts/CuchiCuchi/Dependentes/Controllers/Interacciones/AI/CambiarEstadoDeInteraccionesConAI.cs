using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	public class CambiarEstadoDeInteraccionesConAI : AplicableBehaviour, ICambioDePoseEnFrameDataCollector, ICambioDePoseRegistrador
	{
		private List<CambioDePoseData> m_ejecutadasEnFrame = new List<CambioDePoseData>();

		private List<CambioDePoseData> m_detenidasEnFrame = new List<CambioDePoseData>();

		public int poseIDFlag;

		private Character m_character;

		private ConsentNecesario m_ConsentNecesario;

		private IInteraccionesDeCharacter m_interacciones;

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		private SiendoCambiadoEjecutarPosePorCharacterConManos m_SiendoCambiadoEjecutarPosePorCharacterConManos;

		private SiendoCambiadoEjecutarPosePorCharacterConVoz m_SiendoCambiadoEjecutarPosePorCharacterConVoz;

		public override int updateEvent1Index => 69;

		public IReadOnlyList<CambioDePoseData> ejecutadasEnFrame => m_ejecutadasEnFrame;

		public IReadOnlyList<CambioDePoseData> detenidasEnFrame => m_detenidasEnFrame;

		public Character character => m_character;

		public SiendoCambiadoEjecutarPosePorCharacterConManos siendoCambiadoEjecutarPosePorCharacterConManos => m_SiendoCambiadoEjecutarPosePorCharacterConManos;

		public SiendoCambiadoEjecutarPosePorCharacterConVoz siendoCambiadoEjecutarPosePorCharacterConVoz => m_SiendoCambiadoEjecutarPosePorCharacterConVoz;

		public int IDFlag
		{
			get
			{
				return poseIDFlag;
			}
			set
			{
				poseIDFlag = value;
			}
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_character = this.GetComponentEnRoot<Character>();
			if (m_character == null)
			{
				throw new ArgumentNullException("m_character", "m_character null reference.");
			}
			m_PrioridadesDeObjetoEstimulado = this.GetComponentEnRoot<IParteDelCuerpoHumanoPrioridades>();
			if (m_PrioridadesDeObjetoEstimulado == null)
			{
				throw new ArgumentNullException("m_PrioridadesDeObjetoEstimulado", "m_PrioridadesDeObjetoEstimulado null reference.");
			}
			m_ConsentNecesario = this.GetComponentEnRoot<ConsentNecesario>();
			if (m_ConsentNecesario == null)
			{
				throw new ArgumentNullException("m_ConsentNecesario", "m_ConsentNecesario null reference.");
			}
			m_interacciones = this.GetComponentEnRoot<IInteraccionesDeCharacter>();
			if (m_interacciones != null)
			{
				m_SiendoCambiadoEjecutarPosePorCharacterConManos = new SiendoCambiadoEjecutarPosePorCharacterConManos(this, m_PrioridadesDeObjetoEstimulado);
				m_SiendoCambiadoEjecutarPosePorCharacterConVoz = new SiendoCambiadoEjecutarPosePorCharacterConVoz(this, m_PrioridadesDeObjetoEstimulado);
			}
		}

		private InteraccionDeCharacter Obtener()
		{
			if (poseIDFlag == 0)
			{
				return null;
			}
			return m_interacciones.ObtenerBase(poseIDFlag);
		}

		public override void OnUpdateEvent1()
		{
			try
			{
				m_SiendoCambiadoEjecutarPosePorCharacterConManos?.Update_();
				m_SiendoCambiadoEjecutarPosePorCharacterConVoz?.Update_();
				ResolverPedidos();
			}
			finally
			{
				m_detenidasEnFrame.Clear();
				m_ejecutadasEnFrame.Clear();
			}
		}

		private void ResolverPedidos()
		{
			for (int i = 0; i < m_detenidasEnFrame.Count; i++)
			{
				CambioDePoseData cambioDePoseData = m_detenidasEnFrame[i];
				if (cambioDePoseData.cambiaPoseActual)
				{
					InteraccionDeCharacter interaccionDeCharacter = m_interacciones.ObtenerBase(cambioDePoseData.poseID);
					if (interaccionDeCharacter != null && !(interaccionDeCharacter.instancia == null))
					{
						interaccionDeCharacter.instancia.Detener();
					}
				}
			}
			for (int j = 0; j < m_ejecutadasEnFrame.Count; j++)
			{
				CambioDePoseData cambioDePoseData2 = m_ejecutadasEnFrame[j];
				if (!cambioDePoseData2.cambiaPoseActual)
				{
					continue;
				}
				InteraccionDeCharacter interaccionDeCharacter2 = m_interacciones.ObtenerBase(cambioDePoseData2.poseID);
				if (interaccionDeCharacter2 != null && !(interaccionDeCharacter2.instancia == null))
				{
					if (cambioDePoseData2.ejecutarAnimacionForzando)
					{
						interaccionDeCharacter2.instancia.ForzarEjecucion(-1f, 1f, 1f, 1f, terminarDeInmediatoEjecutandosen: false, cambioDePoseData2.tryUsarTransicion);
					}
					else if (cambioDePoseData2.fueConsentido)
					{
						interaccionDeCharacter2.instancia.Ejecutar(int.MaxValue, -1f, ControllerPrioridadConfig.interrumpir, 1f, 1f, cambioDePoseData2.tryUsarTransicion);
					}
				}
			}
		}

		public void RegistrarToggle(Character por, bool unaSolaVez, ParteQuePuedeEstimular estimulante, bool fueConsentido, bool ejecutarAnimacionForzando, float? VelocidadDeCambio, bool CambiaPoseActual = true, bool tryUsarTransicion = false)
		{
			if (m_interacciones == null)
			{
				return;
			}
			try
			{
				InteraccionDeCharacter interaccionDeCharacter = m_interacciones.ObtenerBase(poseIDFlag);
				if (interaccionDeCharacter != null && !(interaccionDeCharacter.instancia == null))
				{
					if (CambiaPoseActual && interaccionDeCharacter.instancia.algunaEstaEjecutandose)
					{
						PeticionEstadoDeInteraccionesConAI.CrearPedido(por, unaSolaVez, estimulante, m_character, poseIDFlag, interaccionDeCharacter.instancia, m_PrioridadesDeObjetoEstimulado, fueConsentido, ejecutarAnimacionForzando, CambiaPoseActual, tryUsarTransicion, VelocidadDeCambio, m_detenidasEnFrame);
					}
					else
					{
						PeticionEstadoDeInteraccionesConAI.CrearPedido(por, unaSolaVez, estimulante, m_character, poseIDFlag, interaccionDeCharacter.instancia, m_PrioridadesDeObjetoEstimulado, fueConsentido, ejecutarAnimacionForzando, CambiaPoseActual, tryUsarTransicion, VelocidadDeCambio, m_ejecutadasEnFrame);
					}
				}
			}
			finally
			{
				poseIDFlag = 0;
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				editorTimeVisible = false,
				text = "Crear Toggle Pedido De Main"
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			if (poseIDFlag != 0)
			{
				RegistrarToggle(MainChar.current, unaSolaVez: true, ParteQuePuedeEstimular.manos, fueConsentido: false, ejecutarAnimacionForzando: true, null);
			}
		}
	}
}
