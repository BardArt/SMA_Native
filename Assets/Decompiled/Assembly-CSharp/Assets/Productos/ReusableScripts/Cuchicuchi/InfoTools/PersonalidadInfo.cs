using Assets._ReusableScripts.CuchiCuchi.AI;
using UnityEngine;

namespace Assets.Productos.ReusableScripts.Cuchicuchi.InfoTools
{
	public class PersonalidadInfo : AplicableCustomMonobehaviour
	{
		[Header("Flotantes")]
		[ReadOnlyUI]
		[SerializeField]
		private float m_perverticidad;

		[ReadOnlyUI]
		[SerializeField]
		private float m_exhibicionismo;

		[ReadOnlyUI]
		[SerializeField]
		private float m_honestidad;

		[ReadOnlyUI]
		[SerializeField]
		private float m_deshonestidad;

		[ReadOnlyUI]
		[SerializeField]
		private float m_extroversion;

		[ReadOnlyUI]
		[SerializeField]
		private float m_optimismo;

		[ReadOnlyUI]
		[SerializeField]
		private float m_timidez;

		[ReadOnlyUI]
		[SerializeField]
		private float m_respeto;

		[ReadOnlyUI]
		[SerializeField]
		private float m_iRespeto;

		[Header("Sex Flotantes")]
		[ReadOnlyUI]
		[SerializeField]
		private float m_dominancia;

		[ReadOnlyUI]
		[SerializeField]
		private float m_masiquismo;

		[ReadOnlyUI]
		[SerializeField]
		private float m_hibristofilia;

		[ReadOnlyUI]
		[SerializeField]
		private float m_sumicion;

		[Header("Boleans")]
		[ReadOnlyUI]
		[SerializeField]
		private bool m_pervertido;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_exhibicionista;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_honesto;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_deshonesto;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_extrovertido;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_sumiso;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_optimista;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_timido;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_respetuoso;

		[ReadOnlyUI]
		[SerializeField]
		private bool m_grosero;

		public void Actualizar()
		{
			Personalidad componentEnRoot = this.GetComponentEnRoot<Personalidad>();
			m_perverticidad = componentEnRoot.perverticidad;
			m_exhibicionismo = componentEnRoot.exhibicionismo;
			m_honestidad = componentEnRoot.honestidad;
			m_deshonestidad = componentEnRoot.deshonestidad;
			m_extroversion = componentEnRoot.extroversion;
			m_sumicion = componentEnRoot.sumicion;
			m_optimismo = componentEnRoot.optimismo;
			m_timidez = componentEnRoot.timidez;
			m_respeto = componentEnRoot.respeto;
			m_iRespeto = componentEnRoot.iRespeto;
			m_dominancia = componentEnRoot.dominanciaPorPersonalidad;
			m_masiquismo = componentEnRoot.masoquismoPorPersonalidad;
			m_sumicion = componentEnRoot.sumicionPorPersonalidad;
			m_hibristofilia = componentEnRoot.hibristofiliaPorPersonalidad;
			m_pervertido = componentEnRoot.pervertido;
			m_exhibicionista = componentEnRoot.exhibicionista;
			m_honesto = componentEnRoot.honesto;
			m_deshonesto = componentEnRoot.deshonesto;
			m_extrovertido = componentEnRoot.extrovertido;
			m_sumiso = componentEnRoot.sumiso;
			m_optimista = componentEnRoot.optimista;
			m_timido = componentEnRoot.timido;
			m_respetuoso = componentEnRoot.respetuoso;
			m_grosero = componentEnRoot.grosero;
		}

		protected override CustomMonobehaviourBotonConfig Boton1()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar()
		{
			base.OnAplicar();
			Actualizar();
		}
	}
}
