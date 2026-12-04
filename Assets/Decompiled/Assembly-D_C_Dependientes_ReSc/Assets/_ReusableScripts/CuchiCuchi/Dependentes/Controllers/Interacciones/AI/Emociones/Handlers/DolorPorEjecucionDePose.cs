using System;
using System.Linq;
using Assets._ReusableScripts.CuchiCuchi.AI;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Handlers;
using Assets._ReusableScripts.CuchiCuchi.AI.Emociones.Mapas;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers.Abstracts;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Controllers.Interacciones.AI.Emociones.Handlers
{
	public class DolorPorEjecucionDePose : CalculoDeEmocionesPorEjecutarDePose
	{
		private DolorPorToques m_DolorPorToques;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor;

		protected sealed override float maxEmocionValuePorGrupoMod => 1f;

		protected sealed override DatosDeUmbral datosDeUmbral => m_emocionesDeOwner.mapas.umbralData.dolor_Caricias.porCaricias;

		protected sealed override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.seinsibilidad;

		protected sealed override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.seinsibilidadEstimulados;

		protected override FloatPorGrupoDicc maxEmocionValuePorGrupo => null;

		protected override float GetNextCoolDown()
		{
			return 0f;
		}

		protected sealed override bool EmocionPadreEsValida(Emocion emo)
		{
			return emo is Dolor;
		}

		protected sealed override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_DolorPorToques = this.GetComponentEnRoot<DolorPorToques>();
			if (m_DolorPorToques == null)
			{
				throw new ArgumentNullException("m_DolorPorToques", "m_DolorPorToques null reference.");
			}
		}

		protected override bool EstimuloEsValido(ParteQuePuedeEstimular estimulanteParte, EstimuloPorCambiarPose estimulo)
		{
			if (base.EstimuloEsValido(estimulanteParte, estimulo))
			{
				return ParteQuePuedeEstimularHelper.puedenManipularSet.Contains((int)estimulanteParte);
			}
			return false;
		}

		protected override void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloPorCambiarPose estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
		{
			EmocionesFemeninasValues? emocionesValoresMods = null;
			m_DolorPorToques.ModificarUmbralesDeCalculo(parteEstimulante, parteEstimulada, estimulo, ref cambio, ref intervalo, ref estimulacionGenerada, ref emocionesValoresMods);
		}

		protected override void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloPorCambiarPose estimulo, ref float estimulacionGenerada)
		{
		}

		protected override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, ParteQuePuedeEstimular parteEstimulante, EstimuloPorCambiarPose estimulo, ref float maxEmotionValue)
		{
		}
	}
}
