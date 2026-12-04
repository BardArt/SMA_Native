using System;
using System.Collections.Generic;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI
{
	public class PeticionEstadoDeInteraccionesConAI : AplicableBehaviour, ICambioDePoseEnFrameDataCollector, ICambioDePoseRegistrador
	{
		private List<CambioDePoseData> m_ejecutadasEnFrame = new List<CambioDePoseData>();

		private List<CambioDePoseData> m_detenidasEnFrame = new List<CambioDePoseData>();

		public int poseIDFlag;

		private Character m_character;

		private ConsentNecesario m_ConsentNecesario;

		private IInteraccionesDeCharacter m_interacciones;

		private SiendoPedidoEjecutarPosePorCharacter m_SiendoPedidoEjecutarPosePorCharacter;

		private IParteDelCuerpoHumanoPrioridades m_PrioridadesDeObjetoEstimulado;

		public override int updateEvent1Index => 69;

		public IReadOnlyList<CambioDePoseData> ejecutadasEnFrame => m_ejecutadasEnFrame;

		public IReadOnlyList<CambioDePoseData> detenidasEnFrame => m_detenidasEnFrame;

		public Character character => m_character;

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

		public SiendoPedidoEjecutarPosePorCharacter siendoPedidoEjecutarPosePorCharacter => m_SiendoPedidoEjecutarPosePorCharacter;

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
				m_SiendoPedidoEjecutarPosePorCharacter = new SiendoPedidoEjecutarPosePorCharacter(this, m_PrioridadesDeObjetoEstimulado);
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
				m_SiendoPedidoEjecutarPosePorCharacter?.Update_();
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

		public static void CrearPedido(Character por, bool unaSolaVez, ParteQuePuedeEstimular estimulante, Character own, int poseID, Interaccion inter, IParteDelCuerpoHumanoPrioridades PrioridadesDeObjetoEstimulado, bool fueConsentido, bool ejecutarAnimacionForzando, bool CambiaPoseActual, bool tryUsarTransicion, float? VelocidadDeCambio, List<CambioDePoseData> targetData)
		{
			if (por == null || own == null || inter == null)
			{
				return;
			}
			InteraccionPersonalidadData component = inter.GetComponent<InteraccionPersonalidadData>();
			if (!(component == null))
			{
				component.ObtenerExponiendoPartes(out var exponiendo, out var exponiendoSet, ParteDelCuerpoHumano.ojos);
				if (exponiendo.Count == 0)
				{
					Debug.LogError("Siempre debe haber uan parte siendo expuesta para que los pedidos se ejecuten");
					return;
				}
				HumanBodyBones humanBoneId = exponiendo.ObtenerLaDeMayorPrioridadCoital(PrioridadesDeObjetoEstimulado, PrioridadDeParteDelCuerpoHumanoContexto.privadoMayor).ParceToHumanBodyBones(Side.R);
				Transform boneTransform = own.bodyAnimator.GetBoneTransform(humanBoneId);
				CambioDePoseData item = new CambioDePoseData(por, unaSolaVez, poseID, boneTransform, fueConsentido, ejecutarAnimacionForzando, CambiaPoseActual, tryUsarTransicion, VelocidadDeCambio, estimulante, exponiendo, exponiendoSet);
				targetData.Add(item);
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
						CrearPedido(por, unaSolaVez, estimulante, m_character, poseIDFlag, interaccionDeCharacter.instancia, m_PrioridadesDeObjetoEstimulado, fueConsentido, ejecutarAnimacionForzando, CambiaPoseActual, tryUsarTransicion, VelocidadDeCambio, m_detenidasEnFrame);
					}
					else
					{
						CrearPedido(por, unaSolaVez, estimulante, m_character, poseIDFlag, interaccionDeCharacter.instancia, m_PrioridadesDeObjetoEstimulado, fueConsentido, ejecutarAnimacionForzando, CambiaPoseActual, tryUsarTransicion, VelocidadDeCambio, m_ejecutadasEnFrame);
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
				RegistrarToggle(MainChar.current, unaSolaVez: true, ParteQuePuedeEstimular.boca, fueConsentido: false, ejecutarAnimacionForzando: false, null);
			}
		}
	}
}
