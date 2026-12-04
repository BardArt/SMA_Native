using System;
using System.Linq;
using Assets.TValle.BeachGirl;
using Assets.TValle.BeachGirl.Estimulos;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Chains.CharacterScripts.Boquita;
using Assets.TValle.BeachGirl.Runtime.PhysicsScripts.Controlladores;
using Assets.TValle.BeachGirl.Sexual;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.AI.ReactoresDeEstimulos;
using Assets._ReusableScripts.CuchiCuchi.Estimulos;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Ai.Reactores.Orales
{
	public class ReactorSuckPenePartePorTocar : ReactorACalculoDeEstimulo<ICalculoDeEstimuloTactil>
	{
		private ControlladorDeSuccionJoints m_ControlladorDeToChainPointJoints;

		private ControlladorDeSuccion m_ControlladorDeSuckPose;

		private IBocaHole m_IBocaHole;

		public int prioridadParaConstroller = 10;

		public float duracion = 0.666f;

		public float inTime = 0.333f;

		public float outTime = 0.1f;

		public float inPhyscisTimeMod = 1f;

		public float outPhyscisTimeMod = 1f;

		public float maxSuckWeight = 0.55f;

		public float breakForce = 0.01f;

		private ICharacter m_ICharacter;

		private OralPosibilidadScore m_paraPene;

		private OralPosibilidadScore m_paraDedo;

		private Personalidad m_Personalidad;

		private bool m_wasPenetrated;

		private ICharacterConversador m_conversador;

		private ICharacterHablador m_hablador;

		private TouchesByMainInFrame m_TouchesByMainInFrame;

		private Func<bool> m_isValidToSuck;

		private ConsentCorrupted m_ConsentForzado;

		private ICharacterGestuable m_characterGestuable;

		protected override void ResetUnityEvent()
		{
			base.ResetUnityEvent();
			baseConfig.unIntentoDeReaccionPorFrame = true;
		}

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_ConsentForzado = this.GetComponentEnRoot<ConsentCorrupted>();
			if (m_ConsentForzado == null)
			{
				throw new ArgumentNullException("m_ConsentForzado", "m_ConsentForzado null reference.");
			}
			m_isValidToSuck = IsValidToSuck;
			m_IBocaHole = this.GetComponentEnRoot<IBocaHole>();
			if (m_IBocaHole == null)
			{
				throw new ArgumentNullException("m_IBocaHole", "m_IBocaHole null reference.");
			}
			m_conversador = this.GetComponentEnRoot<ICharacterConversador>();
			if (m_conversador == null)
			{
				throw new ArgumentNullException("m_conversador", "m_IBocaHole null reference.");
			}
			m_hablador = this.GetComponentEnRoot<ICharacterHablador>();
			if (m_hablador == null)
			{
				throw new ArgumentNullException("m_hablador", "m_IBocaHole null reference.");
			}
			m_ICharacter = this.GetComponentEnRoot<ICharacter>();
			if (m_ICharacter == null)
			{
				throw new ArgumentNullException("m_ICharacter", "m_ICharacter null reference.");
			}
			m_characterGestuable = this.GetComponentEnRoot<ICharacterGestuable>();
			if (m_characterGestuable == null)
			{
				throw new ArgumentNullException("m_characterGestuable", "m_characterGestuable null reference.");
			}
			m_ControlladorDeToChainPointJoints = this.GetComponentEnRoot<ControlladorDeSuccionJoints>();
			if (m_ControlladorDeToChainPointJoints == null)
			{
				throw new ArgumentNullException("m_ControlladorDeToChainPointJoints", "m_ControlladorDeToChainPointJoints null reference.");
			}
			m_ControlladorDeSuckPose = this.GetComponentEnRoot<ControlladorDeSuccion>();
			if (m_ControlladorDeSuckPose == null)
			{
				throw new ArgumentNullException("m_ControlladorDeSuckPose", "m_ControlladorDeSuckPose null reference.");
			}
			m_Personalidad = this.GetComponentEnRoot<Personalidad>();
			if (m_Personalidad == null)
			{
				throw new ArgumentNullException("m_Personalidad", "m_Personalidad null reference.");
			}
			m_TouchesByMainInFrame = this.GetComponentEnRoot<TouchesByMainInFrame>();
			if (m_TouchesByMainInFrame == null)
			{
				throw new ArgumentNullException("m_TouchesByMainInFrame", "m_TouchesByMainInFrame null reference.");
			}
			OralPosibilidadScore[] componentsInParent = GetComponentsInParent<OralPosibilidadScore>();
			m_paraPene = componentsInParent.First((OralPosibilidadScore c) => c.paraParte == ParteQuePuedeEstimular.pene);
			m_paraDedo = componentsInParent.First((OralPosibilidadScore c) => c.paraParte == ParteQuePuedeEstimular.dedo);
		}

		protected override bool CalculoEsValido(ICalculoDeEstimuloTactil calculo)
		{
			if (calculo.estimuloBasico.tipo != DireccionDeEstimulo.recibida)
			{
				return false;
			}
			if (m_IBocaHole.isPenetrated || m_characterGestuable.estadoDeBocaPorUser == CharacterEstadoDeBoca.sellada)
			{
				return false;
			}
			if (!calculo.estimuloBasico.ContineParte(ParteDelCuerpoHumano.labios) && !calculo.estimuloBasico.ContineParte(ParteDelCuerpoHumano.bocaInterno))
			{
				return false;
			}
			if (!calculo.estimulanteParte.EsPenetrador())
			{
				return false;
			}
			if (!(calculo.estimuloBasico.estimulante is TocanteObjeto))
			{
				return false;
			}
			return true;
		}

		protected override float CoolDownModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			if (m_IBocaHole.isPenetrated != m_wasPenetrated)
			{
				m_wasPenetrated = m_IBocaHole.isPenetrated;
				return 0f;
			}
			return 1f;
		}

		protected override float ProbabilidadPorSegundoModificadorParaCalculo(ICalculoDeEstimuloTactil calculo)
		{
			return 1f;
		}

		private bool IsValidToSuck()
		{
			if (m_IBocaHole.isPenetrated)
			{
				return false;
			}
			if (m_hablador.estaHablando)
			{
				return false;
			}
			if (m_conversador.estaConversando)
			{
				return false;
			}
			DictionaryDeEstimulosTactiles frameTouchesConPrioridad = m_TouchesByMainInFrame.frameTouchesConPrioridad;
			frameTouchesConPrioridad.TryGetValue(DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.pene, out (EstimuloTactil, (EstimuloTactil, int)) value);
			frameTouchesConPrioridad.TryGetValue(DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.dedo, out (EstimuloTactil, (EstimuloTactil, int)) value2);
			frameTouchesConPrioridad.TryGetValue(DireccionDeEstimulo.recibida, ParteQuePuedeEstimular.propSexToy, out (EstimuloTactil, (EstimuloTactil, int)) value3);
			if (value.Item1?.ContineParte(ParteDelCuerpoHumano.labios) != true && value.Item1?.ContineParte(ParteDelCuerpoHumano.bocaInterno) != true && value2.Item1?.ContineParte(ParteDelCuerpoHumano.labios) != true && value2.Item1?.ContineParte(ParteDelCuerpoHumano.bocaInterno) != true && value3.Item1?.ContineParte(ParteDelCuerpoHumano.labios) != true)
			{
				return value3.Item1?.ContineParte(ParteDelCuerpoHumano.bocaInterno) == true;
			}
			return true;
		}

		protected override bool ReaccionarCalculo(ICalculoDeEstimuloTactil calculo)
		{
			MaleChar maleChar = (MaleChar)MainChar.instance.character;
			calculo.estimulo.estimulante.TryGetComponent<PenisPart>(out var component);
			Penetrador penetrador = component?.penis;
			if (penetrador == null)
			{
				return false;
			}
			IPeneConPartes peneConPartes;
			int prioridadResult;
			AutoSexPosibilidadScore.Resultados resultados;
			if (maleChar.ObjetoEsMiPene(penetrador))
			{
				peneConPartes = penetrador;
				m_paraPene.DoUpdate(peneConPartes, calculo, prioridadParaConstroller, out prioridadResult);
				resultados = m_paraPene.resultados;
			}
			else
			{
				if (!maleChar.ObjetoEsMiDedo(penetrador))
				{
					if (maleChar.ObjetoEsProp(penetrador.transform))
					{
						Debug.LogException(new NotImplementedException(), this);
						return false;
					}
					return false;
				}
				peneConPartes = penetrador;
				m_paraDedo.DoUpdate(peneConPartes, calculo, prioridadParaConstroller, out prioridadResult);
				resultados = m_paraDedo.resultados;
			}
			bool flag = m_ConsentForzado.EsCorrupted(calculo);
			bool penetracionEsConsentida = resultados.penetracionEsConsentida;
			float value = ((flag && !penetracionEsConsentida) ? resultados.scoreByDesires : resultados.scoreV2);
			float num = Mathf.InverseLerp(resultados.thresholds.scoreParaAsistencia, resultados.thresholds.scoreParaConstantAsistencia, value);
			float num2 = Mathf.Lerp(0f, maxSuckWeight, num);
			if (num2 <= 0f)
			{
				return false;
			}
			if (!penetracionEsConsentida && !flag)
			{
				return false;
			}
			int num3 = ((resultados.indexDeParte < 0) ? (peneConPartes.countDePartes - 1) : resultados.indexDeParte);
			float num4 = duracion.Random(0.2f);
			Rigidbody physicBone = peneConPartes.partesEnOrden[num3].physicBone;
			float num5 = Vector3.Distance(m_IBocaHole.rootParaNoPenetracionSuckJoints.position, physicBone.position);
			float num6 = Mathf.Max(peneConPartes.worldTipPartLength, peneConPartes.worldTipPartWidth);
			if (num5 >= num6)
			{
				return false;
			}
			float maxWorldDistance = Mathf.Clamp(num5 * 2f, 0.001f, num6);
			ControlladorDeSuccion.JointData jointData = ControlladorDeSuccion.JointData.Nuevo(num, maxWorldDistance, num3, physicBone, inTime * inPhyscisTimeMod, outTime * outPhyscisTimeMod, breakForce);
			if (m_ControlladorDeSuckPose.Chupar(num2, prioridadResult, ControllerPrioridadConfig.prioridad, num4, inTime, outTime, m_isValidToSuck, m_isValidToSuck, jointData))
			{
				return true;
			}
			return false;
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Emular Reaccion",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			float num = maxSuckWeight;
			int prioridad = 1;
			Penis obj = (MainChar.current as MaleChar)?.pene;
			int num2 = obj.countDePartes - 1;
			Rigidbody physicBone = obj.partesEnOrden[num2].physicBone;
			float maxWorldDistance = Vector3.Distance(m_IBocaHole.rootParaNoPenetracionSuckJoints.position, physicBone.position) * 1.25f;
			ControlladorDeSuccion.JointData jointData = ControlladorDeSuccion.JointData.Nuevo(num, maxWorldDistance, num2, physicBone, inTime * inPhyscisTimeMod, outTime * outPhyscisTimeMod);
			m_ControlladorDeSuckPose.Chupar(num, prioridad, ControllerPrioridadConfig.prioridad, duracion, inTime, outTime, m_isValidToSuck, m_isValidToSuck, jointData);
		}
	}
}
