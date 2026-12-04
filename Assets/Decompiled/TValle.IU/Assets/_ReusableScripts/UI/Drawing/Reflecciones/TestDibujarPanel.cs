using System;
using Assets.Base.Plugins.Runtime.UI;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Drawing.Reflecciones
{
	[RequireComponent(typeof(GenericFlotanteUserPanel))]
	public class TestDibujarPanel : AplicableBehaviour
	{
		[Serializable]
		[Cerrable(accion = CerrableAttribute.Accion.ocultar)]
		[Label("Panel title ingles", "US")]
		[Modelo]
		public class Model
		{
			[Serializable]
			[Modelo]
			public class ModelNested
			{
				[Descripcion("*a Nested descripcion 1", "US")]
				[Descripcion("*a Nested descripcion 2", "US")]
				[Label("a Nested label ingles", "US")]
				[Deslizable(decimalesDibujar = 0)]
				[Range(0f, 10f)]
				public float aNested;

				[Descripcion("*b Nested descripcion 1", "US")]
				[Label("b Nested label ingles", "US")]
				[Deslizable(decimalesDibujar = 0)]
				[Range(0f, 10f)]
				public float bNested;

				[Label("c Nested label ingles", "US")]
				[Desplegable]
				public DayOfWeek cNested;
			}

			[Descripcion("*a descripcion 1", "US")]
			[Descripcion("*a descripcion 2", "US")]
			[Label("a label ingles", "US")]
			[Deslizable(decimalesDibujar = 0)]
			[Range(0f, 10f)]
			public float a;

			[Label("b label ingles", "US")]
			[Desplegable]
			public DayOfWeek b;

			[Descripcion("*c descripcion 1", "US")]
			[Label("c label ingles", "US")]
			[Deslizable(decimalesDibujar = 0)]
			[Range(0f, 10f)]
			public float c;

			[PanelLayout(alturaMinima = 100f)]
			[Label("Panel Nested title ingles", "US")]
			[Modelo]
			public ModelNested nested = new ModelNested();

			[BotonDePanel]
			public void Boton1()
			{
				Debug.Log("Boton1 undido");
			}

			[Label("Guardar TEsting ingles", "US")]
			[BotonDePanel]
			public void Boton2()
			{
				Debug.Log("Boton2 undido");
			}
		}

		public Model model = new Model();

		private GenericFlotanteUserPanel m_userPanel;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_userPanel = GetComponent<GenericFlotanteUserPanel>();
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Dibujar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			Dibijar();
		}

		protected override CustomMonobehaviourBotonConfig Boton3()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Actualizar Modelo",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar3()
		{
			base.OnAplicar3();
			ActualizarModelo();
		}

		public void Dibijar()
		{
			if (m_userPanel.isBinded)
			{
				m_userPanel.Clear();
			}
			m_userPanel.Bind(model, model);
		}

		public void ActualizarModelo()
		{
			if (m_userPanel.isBinded)
			{
				m_userPanel.ActualizarValoresDeModelo();
				Debug.Log(model.a.ToString());
				Debug.Log(model.b.ToString());
				Debug.Log(model.c.ToString());
			}
		}
	}
}
