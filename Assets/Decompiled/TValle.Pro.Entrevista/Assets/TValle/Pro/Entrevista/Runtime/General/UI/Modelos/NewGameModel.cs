using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets.TValle.IU.Runtime.Drawing.Modelos.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using UnityEngine;

namespace Assets.TValle.Pro.Entrevista.Runtime.General.UI.Modelos
{
	[Serializable]
	[Panel(height = 650, posX = -195, posY = -26, backgroundColor = PanelBackgroundColor.white, backgroundType = PanelBackgroundType.window, backgroundAlpha = 1f)]
	[Modelo]
	[UnTittle]
	public class NewGameModel : BindableModel
	{
		public delegate void onPanelValuesChangedHandler(IUIElementoConValor nameInputField);

		[Espacio(height = 30)]
		[InputConToolTip(contentType = InputConToolTipAttribute.ContentType.Name)]
		[Label("The main character's name is...", "US", color = ColorEnum.black)]
		public string mainCharName;

		[Separador(height = 30)]
		[Label("Height (Cost x2)", "US", color = ColorEnum.black)]
		[DescripcionLocalizado("It also increases member size.", "US")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(-1f, 3f)]
		public int altura;

		[Label("Physique", "US", color = ColorEnum.black)]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(-1f, 3f)]
		public int musculos;

		[Label("Slimness ", "US", color = ColorEnum.black)]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(-1f, 3f)]
		public int slimness;

		[Label("Youngness (Cost x2)", "US", color = ColorEnum.black)]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[DescripcionLocalizado("Increases the number of times the hero can ejaculate. (upgradeable later in the game).", "US")]
		[Range(-1f, 3f)]
		public int youngness;

		[Label("Funds (Cost x2)", "US", color = ColorEnum.black)]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[DescripcionLocalizado("Change your starting clothes, money, and location (upgradeable later in the game).", "US")]
		[Range(-1f, 3f)]
		public int money;

		[Label("Office by Funds", "US", color = ColorEnum.black)]
		[Toggle(useTooltip = true)]
		[DescripcionLocalizado("Start in an office matching your Funds tier (-1: Back Alley, 0: Basic Dark, 1: Basic Bright, 2: Spacious Interior, 3: Executive Office).", "US")]
		public bool officeByFunds;

		[Label("Member size", "US", color = ColorEnum.black)]
		[DescripcionLocalizado("Most girls will be unable to take on a member that is too large.", "US")]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(-1f, 3f)]
		public int dickSize;

		[Label("Available Points for allocation", "US", color = ColorEnum.black)]
		[LabelPar]
		public int pointsLeft = 6;

		[Separador]
		[Label("Skin tone", "US", color = ColorEnum.black)]
		[DeslizableConToolTip(decimalesDibujar = 0, wholeNumbers = true)]
		[Range(0f, 100f)]
		public int skinColor = 25;

		private IUIElementoConValorSoloEscritura m_pointsLeftElemento;

		[ActivatedDelegates(para = "Start")]
		public bool isValid { get; set; }

		public event Action onAttreibutoShapeChanged;

		public event Action onAttreibutoAlturaChanged;

		public event Action onAttreibutoPenisChanged;

		public event Func<int, bool> canChangeAttreibutoMoney;

		public event Action onAttreibutoMoneyChanged;

		public event onPanelValuesChangedHandler onPanelValuesChanged;

		public event Action onSkinChanged;

		public event Action onCancel;

		public event Action onStart;

		[Label("Cancel", "US")]
		[BotonDePanel]
		public void Cancel()
		{
			this.onCancel?.Invoke();
		}

		[Label("Start", "US")]
		[BotonDePanel]
		public void Start()
		{
			this.onStart?.Invoke();
		}

		protected override void Binded(IUIPanel to)
		{
			base.Binded(to);
			m_pointsLeftElemento = to.elementoPorModelo["pointsLeft"] as IUIElementoConValorSoloEscritura;
			if (m_pointsLeftElemento == null)
			{
				throw new ArgumentNullException("m_pointsLeftElemento", "m_pointsLeftElemento null reference.");
			}
		}

		[ModelValueChangedListener]
		protected void OnSomeValueChanged(IUIElementoConValor elemento)
		{
			this.onPanelValuesChanged?.Invoke((IUIElementoConValor)base.panel.elementoPorModelo["mainCharName"]);
			RefreshStartButton();
		}

		public void RefreshStartButton()
		{
			((IUIElementoRefreshable)base.panel.elementoPorModelo["Start"]).Refresh();
		}

		[MemberValueChangedListener(member = "skinColor")]
		protected void OnValorSkinColorChanged(IUIElementoConValor elemento)
		{
			int value = Convert.ToInt32(elemento.GetValor());
			skinColor = Mathf.Clamp(value, 0, 100);
			this.onSkinChanged?.Invoke();
		}

		[MemberValueChangedListener(member = "altura")]
		protected void OnValorAlturaChanged(IUIElementoConValor elemento)
		{
			CheckValues(ref altura, elemento, ref pointsLeft, m_pointsLeftElemento, 2);
			this.onAttreibutoAlturaChanged?.Invoke();
		}

		[MemberValueChangedListener(member = "musculos")]
		protected void OnValorMusculosChanged(IUIElementoConValor elemento)
		{
			CheckValues(ref musculos, elemento, ref pointsLeft, m_pointsLeftElemento, 1);
			this.onAttreibutoShapeChanged?.Invoke();
		}

		[MemberValueChangedListener(member = "slimness")]
		protected void OnValorBodyFatChanged(IUIElementoConValor elemento)
		{
			CheckValues(ref slimness, elemento, ref pointsLeft, m_pointsLeftElemento, 1);
			this.onAttreibutoShapeChanged?.Invoke();
		}

		[MemberValueChangedListener(member = "youngness")]
		protected void OnValorAgeChanged(IUIElementoConValor elemento)
		{
			CheckValues(ref youngness, elemento, ref pointsLeft, m_pointsLeftElemento, 2);
			this.onAttreibutoShapeChanged?.Invoke();
		}

		[MemberValueChangedListener(member = "money")]
		protected void OnValorMoneyChanged(IUIElementoConValor elemento)
		{
			ClampValue(ref money, elemento, out var newValor);
			if (!(this.canChangeAttreibutoMoney?.Invoke(newValor) ?? true))
			{
				UndoValue(ref money, elemento);
				return;
			}
			CheckValues(ref money, elemento, ref pointsLeft, m_pointsLeftElemento, 2);
			this.onAttreibutoMoneyChanged?.Invoke();
		}

		[MemberValueChangedListener(member = "officeByFunds")]
		protected void OnValorOfficeByFundsChanged(IUIElementoConValor elemento)
		{
			officeByFunds = Convert.ToBoolean(elemento.GetValor());
		}

		[MemberValueChangedListener(member = "dickSize")]
		protected void OnValorDickSizeChanged(IUIElementoConValor elemento)
		{
			CheckValues(ref dickSize, elemento, ref pointsLeft, m_pointsLeftElemento, 1);
			this.onAttreibutoPenisChanged?.Invoke();
		}

		private static void ClampValue(ref int atributo, IUIElementoConValor attibutoElemento, out int newValor)
		{
			newValor = Convert.ToInt32(attibutoElemento.GetValor());
			int num = -1;
			int num2 = 3;
			if (newValor < num)
			{
				newValor = num;
			}
			if (atributo < num)
			{
				atributo = num;
				attibutoElemento.SetValor(num, silenced: true);
			}
			if (newValor > num2)
			{
				newValor = num2;
			}
			if (atributo > num2)
			{
				atributo = num2;
				attibutoElemento.SetValor(num2, silenced: true);
			}
		}

		private static void UndoValue(ref int atributo, IUIElementoConValor attibutoElemento)
		{
			ClampValue(ref atributo, attibutoElemento, out var _);
			attibutoElemento.SetValor(atributo, silenced: true);
		}

		private static void CheckValues(ref int atributo, IUIElementoConValor attibutoElemento, ref int pointsLeft, IUIElementoConValorSoloEscritura pointsLeftElemento, int cost)
		{
			ClampValue(ref atributo, attibutoElemento, out var newValor);
			pointsLeft = Mathf.Clamp(pointsLeft, 0, 12);
			int num = Mathf.Clamp(newValor - atributo + atributo, -1, 3) - atributo;
			int num2 = num * cost;
			if (num2 > 0 && num2 > pointsLeft)
			{
				num = Mathf.Clamp(num, 0, Mathf.FloorToInt(pointsLeft / cost));
				num2 = num * cost;
			}
			int num3 = atributo + num;
			if (num3 != newValor)
			{
				attibutoElemento.SetValor(num3, silenced: true);
			}
			atributo = num3;
			pointsLeft -= num2;
			pointsLeftElemento.SetValor(pointsLeft, silenced: true);
		}
	}
}
