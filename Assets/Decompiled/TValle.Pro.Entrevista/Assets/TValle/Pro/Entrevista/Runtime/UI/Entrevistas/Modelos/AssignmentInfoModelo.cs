using System;
using Assets.Base.Plugins.Runtime.UI;
using Assets.TValle.IU.Runtime.Drawing;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using Assets._ReusableScripts.UI.Drawing;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;
using TMPro;

namespace Assets.TValle.Pro.Entrevista.Runtime.UI.Entrevistas.Modelos
{
	[Serializable]
	[Modelo]
	[Label("Assignment", alignment = TextAlignmentOptions.MidlineRight)]
	[Panel(tipo = TipoDePanel.nestedContainerConTitulo, controlChildHeight = false, controlChildWidth = true, childForceExpandHeight = false, childForceExpandWidth = true, width = 625)]
	public class AssignmentInfoModelo
	{
		[Ignore]
		public string id;

		[Ignore]
		public bool levelIsValid;

		[Ignore]
		public float[] incomes;

		[Modelo]
		public JobImageModelo portrait = new JobImageModelo();

		[LabelCortoLabelLargoPar]
		public LabelParData assignmentName = new LabelParData();

		[Label("Model Exp", "US")]
		[Descripcion("The model's experience in carrying out this assignment", "US")]
		[LevelLabelCorto]
		public LevelParData modelExperience = new LevelParData();

		[Label("Level", "US")]
		[Descripcion("-A higher level can be chosen here as the model gains experience in this job; some jobs only have one level.", "US")]
		[DesplegableLabelCorto]
		public int level;

		[LabelCortoLabelLargoPar]
		[LayoutDynamicUI(height = 120)]
		public LabelParData assignmentDesc = new LabelParData();

		[LabelCortoLabelLargoPar]
		public LabelParData assignmentSalarioAtSelectedLevel = new LabelParData();

		[ModeloExtraData(para = "level")]
		public string[] nivelesDisponiblesParaEsteJobParaEstaModelo { get; set; } = new string[1] { "None" };

		public string[] DescDeNivelesDisponiblesParaEsteJobParaEstaModelo { get; set; }

		public string[] SalarioDeNivelesDisponiblesParaEsteJobParaEstaModelo { get; set; }

		[MemberValueChangedListener(member = "level")]
		protected void OnLvlChanged(IUIElementoConValor elemento)
		{
			int num = (level = Convert.ToInt32(elemento.GetValor()));
			IUIPanel component = elemento.panelTransform.GetComponent<IUIPanel>();
			string text = DescDeNivelesDisponiblesParaEsteJobParaEstaModelo[num];
			assignmentDesc.label2 = text;
			((LabelParElement)component.elementoPorModelo["assignmentDesc"]).label2.text = text;
			string text2 = SalarioDeNivelesDisponiblesParaEsteJobParaEstaModelo[num];
			assignmentSalarioAtSelectedLevel.label2 = text2;
			((LabelParElement)component.elementoPorModelo["assignmentSalarioAtSelectedLevel"]).label2.text = text2;
		}
	}
}
