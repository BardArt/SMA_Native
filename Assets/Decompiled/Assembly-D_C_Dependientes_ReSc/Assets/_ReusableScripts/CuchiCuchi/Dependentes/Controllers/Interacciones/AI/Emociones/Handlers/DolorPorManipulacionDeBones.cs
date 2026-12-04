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
	public sealed class DolorPorManipulacionDeBones : CalculoDeEmocionesPorManipulacionDeBones
	{
		private DolorPorToques m_DolorPorToques;

		protected override PrioridadDeParteDelCuerpoHumanoContexto contextoDePrioridadDeParteHumana => PrioridadDeParteDelCuerpoHumanoContexto.sensibleMayor;

		protected override float maxEmocionValuePorGrupoMod => 1f;

		protected override PartesHumanasPorGrupo mapaDeParteHumanaEstimuladaGrupo => m_emocionesDeOwner.mapas.gruposDePartesHumanas.seinsibilidad;

		protected override FloatPorGrupoDicc modEstimuloGeneradoPorGrupoDeParteEstimulada => m_emocionesDeOwner.mapas.modificadoresDeGeneradoPorGrupo.seinsibilidadEstimulados;

		protected override DatosDeUmbral datosDeUmbral => m_emocionesDeOwner.mapas.umbralData.dolor_Caricias.porCaricias;

		protected override FloatPorGrupoDicc maxEmocionValuePorGrupo => null;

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

		protected override bool EstimuloEsValido(ParteQuePuedeEstimular estimulanteParte, EstimuloPorManipulacionDeBone estimulo)
		{
			if (base.EstimuloEsValido(estimulanteParte, estimulo))
			{
				return ParteQuePuedeEstimularHelper.puedenManipularSet.Contains((int)estimulanteParte);
			}
			return false;
		}

		protected override void OnPreUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, ParteDelCuerpoHumano parteEstimulada, EstimuloPorManipulacionDeBone estimulo, ref float cambio, ref RangeValueV2 intervalo, ref ValorModificable estimulacionGenerada)
		{
			EmocionesFemeninasValues? emocionesValoresMods = null;
			m_DolorPorToques.ModificarUmbralesDeCalculo(parteEstimulante, parteEstimulada, estimulo, ref cambio, ref intervalo, ref estimulacionGenerada, ref emocionesValoresMods);
		}

		protected override void OnPostUmbralCalculo(ParteQuePuedeEstimular parteEstimulante, EstimuloPorManipulacionDeBone estimulo, ref float estimulacionGenerada)
		{
		}

		protected override void OnPreLimitarMaxEmocionValue(GrupoQueCompartenValores grupoEstimulado, ParteQuePuedeEstimular parteEstimulante, EstimuloPorManipulacionDeBone estimulo, ref float maxEmotionValue)
		{
		}

		protected override float GetNextCoolDown()
		{
			return 0f;
		}
	}
}
