using System.Collections;
using Assets._ReusableScripts.CuchiCuchi.AI.Estimulos.ObjetosEstimulantes;
using Assets._ReusableScripts.CuchiCuchi.Interactables;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Props
{
	public sealed class GuiaDeGrabbableProp : GuiaVisualInteractable
	{
		public interface IHandler
		{
			bool interactable { get; }

			IEnumerator EfectuarInteraccion(AgarranteObjeto agarrante);

			void Stop();

			bool PuedeEfectuarInteraccionPara(AgarranteObjeto agarrante);
		}

		private IHandler m_handler;

		protected override float recorridoWeigthToInteract => 0.95f;

		protected override float agarradoWeigthToInteract => 0.35f;

		protected override bool agarrarObjetoPhysicoToInteract => true;

		public override bool interactable => m_handler.interactable;

		protected override bool interactuarDespuesDeSoltar => false;

		public override bool PuedeEfectuarInteraccionPara(AgarranteObjeto agarrante)
		{
			return m_handler.PuedeEfectuarInteraccionPara(agarrante);
		}

		public void Init(IHandler handler, Renderer guiaVisualPrefab, Config Config, ModificadorDeBool drawGuiaVisualOnTop, params Transform[] ExtraPuntos)
		{
			m_handler = handler;
			Init(guiaVisualPrefab, Config, drawGuiaVisualOnTop, Vector3.forward * Config.guiaRadius * 0.5f, ExtraPuntos);
		}

		protected override void OnDestroyUnityEvent(bool quitting)
		{
			base.OnDestroyUnityEvent(quitting);
		}

		public override void UpdateInteraction()
		{
		}

		protected override void ClearAgarrando()
		{
			base.ClearAgarrando();
			m_handler.Stop();
		}

		protected override IEnumerator EfectuarInteraccion(AgarranteObjeto agarrante)
		{
			ClearAgarrando();
			yield return m_handler.EfectuarInteraccion(agarrante);
		}
	}
}
