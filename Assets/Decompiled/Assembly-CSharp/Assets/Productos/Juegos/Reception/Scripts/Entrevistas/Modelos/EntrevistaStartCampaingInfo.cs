using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets.Productos.Juegos.Reception.Scripts.Entrevistas.Modelos
{
	[Serializable]
	[Panel(width = 400, height = 550)]
	[Modelo]
	[UnTittle]
	public class EntrevistaStartCampaingInfo
	{
		public const float allPublicCost = 100f;

		public const float amateurCost = 700f;

		public const float profesionalsCost = 5000f;

		[Texto(height = 90)]
		public string GuiaInfo = "*Please choose a campaign type. The models participating in the new campaign are required to meet a minimum standard.";

		[Separador]
		[Toggle]
		[Label("Free For All", "US")]
		[Descripcion("Pay someone to distribute pamphlets in the street.", "US")]
		public bool allPublic;

		[Toggle]
		[Label("Amateur", "US")]
		[Descripcion("Social Media & Local Print Ads", "US")]
		public bool amateur;

		[Toggle]
		[Label("Professionals", "US")]
		[Descripcion("Social Media, Events & Shows Ads", "US")]
		public bool profesionals;

		[Separador]
		[Label("Cost in Total", "US")]
		[Descripcion("asdasdas asd a asd as ads", "US")]
		[InfoLabel]
		public string costo = 0f.ToString("C");

		public float costMoney;

		public float currentMoney;

		private IUIElementoConValorSoloEscritura m_allPublicElemento;

		private IUIElementoConValorSoloEscritura m_amateurElemento;

		private IUIElementoConValorSoloEscritura m_profesionalsElemento;

		private IUIElementoConValorSoloEscritura m_costoElemento;

		public event Action onNoEnoughMoney;

		public void Binded(IUIPanel to)
		{
			m_allPublicElemento = to.elementoPorModelo["allPublic"] as IUIElementoConValorSoloEscritura;
			m_amateurElemento = to.elementoPorModelo["amateur"] as IUIElementoConValorSoloEscritura;
			m_profesionalsElemento = to.elementoPorModelo["profesionals"] as IUIElementoConValorSoloEscritura;
			m_costoElemento = to.elementoPorModelo["costo"] as IUIElementoConValorSoloEscritura;
			if (m_costoElemento == null)
			{
				throw new ArgumentNullException("m_costoElemento", "m_costoElemento null reference.");
			}
			if (m_profesionalsElemento == null)
			{
				throw new ArgumentNullException("m_profesionalsElemento", "m_profesionalsElemento null reference.");
			}
			if (m_amateurElemento == null)
			{
				throw new ArgumentNullException("m_amateurElemento", "m_amateurElemento null reference.");
			}
			if (m_allPublicElemento == null)
			{
				throw new ArgumentNullException("m_allPublicElemento", "m_allPublicElemento null reference.");
			}
		}

		[MemberValueChangedListener(member = "allPublic")]
		protected void OnAllPublicChanged(IUIElementoConValor elemento)
		{
			if (!Convert.ToBoolean(elemento.GetValor()))
			{
				elemento.SetValor(true, silenced: false);
				return;
			}
			allPublic = true;
			amateur = false;
			profesionals = false;
			m_amateurElemento.SetValor(false, silenced: true);
			m_profesionalsElemento.SetValor(false, silenced: true);
			costMoney = 100f;
			costo = 100f.ToString("C");
			m_costoElemento.SetValor(costo, silenced: true);
			if (costMoney > currentMoney)
			{
				this.onNoEnoughMoney?.Invoke();
			}
		}

		[MemberValueChangedListener(member = "amateur")]
		protected void OnAmateurChanged(IUIElementoConValor elemento)
		{
			if (!Convert.ToBoolean(elemento.GetValor()))
			{
				elemento.SetValor(true, silenced: false);
				return;
			}
			amateur = true;
			allPublic = false;
			profesionals = false;
			m_allPublicElemento.SetValor(false, silenced: true);
			m_profesionalsElemento.SetValor(false, silenced: true);
			costMoney = 700f;
			costo = 700f.ToString("C");
			m_costoElemento.SetValor(costo, silenced: true);
			if (costMoney > currentMoney)
			{
				this.onNoEnoughMoney?.Invoke();
			}
		}

		[MemberValueChangedListener(member = "profesionals")]
		protected void OnProfesionalsChanged(IUIElementoConValor elemento)
		{
			if (!Convert.ToBoolean(elemento.GetValor()))
			{
				elemento.SetValor(true, silenced: false);
				return;
			}
			profesionals = true;
			allPublic = false;
			amateur = false;
			m_allPublicElemento.SetValor(false, silenced: true);
			m_amateurElemento.SetValor(false, silenced: true);
			costMoney = 5000f;
			costo = 5000f.ToString("C");
			m_costoElemento.SetValor(costo, silenced: true);
			if (costMoney > currentMoney)
			{
				this.onNoEnoughMoney?.Invoke();
			}
		}
	}
}
