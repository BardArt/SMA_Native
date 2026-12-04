using System;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets._ReusableScripts
{
	public sealed class ConfiguracionGeneralDeMouse : Singleton<ConfiguracionGeneralDeMouse>
	{
		[Obsolete("", true)]
		public static class Config
		{
			[Serializable]
			public class Mouse
			{
				[Serializable]
				public class MouseWheel : Input
				{
					[Obsolete("", true)]
					public Sensivilidad sensivilidad = new Sensivilidad(1f);

					public Sensivilidad sensivilidadPositiva = new Sensivilidad(1f);

					public Sensivilidad sensivilidadNegativa = new Sensivilidad(1f);
				}

				public Sensivilidad sensivilidad = new Sensivilidad(1f, 1f);

				public Sensivilidad sensivilidadX = new Sensivilidad(1f, 1f);

				public Sensivilidad sensivilidadY = new Sensivilidad(1f, 1f);

				public MouseWheel wheel = new MouseWheel();

				[Obsolete]
				public float screenModX => 1280f / (float)Screen.width;

				[Obsolete]
				public float screenModY => 720f / (float)Screen.height;

				public void Actualizar()
				{
				}
			}

			[Serializable]
			public abstract class Input
			{
				public bool active = true;

				public bool inverted;
			}
		}

		[Obsolete("", true)]
		public class Sensivilidad
		{
			[SerializeField]
			[Range(0f, 10f)]
			private float m_mod = 0.5f;

			[SerializeField]
			[Range(0f, 9999999f)]
			private float m_valor = 1000f;

			public float valor
			{
				get
				{
					return Mathf.Abs(m_valor);
				}
				set
				{
					m_valor = Mathf.Abs(value);
				}
			}

			public float mod
			{
				get
				{
					return Mathf.Clamp01(m_mod);
				}
				set
				{
					m_mod = Mathf.Clamp01(value);
				}
			}

			public float total => m_valor * m_mod;

			public Sensivilidad()
			{
			}

			public Sensivilidad(float valor)
			{
				this.valor = valor;
			}

			public Sensivilidad(float valor, float mod)
			{
				this.valor = valor;
				this.mod = mod;
			}
		}

		[SerializeField]
		private ModificableDeBool m_canHideCursorModificable;

		private ModificadorDeBool m_canHideCursorModificador;

		[SerializeField]
		private bool showCursor;

		[NonSerialized]
		[Obsolete("", true)]
		public Config.Mouse mouse;

		[SerializeField]
		private float m_cursorInScreenWeight;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_cursorJustEntered;

		[SerializeField]
		[ReadOnlyUI]
		private bool m_EDITOR_confined = true;

		public ModificableDeBool canHideCursorModificableAnd => m_canHideCursorModificable;

		public float cursorInScreenWeight => m_cursorInScreenWeight;

		public bool cursorInScreen => m_cursorInScreenWeight <= 1f;

		public bool cursorJustEntered => m_cursorJustEntered;

		public float screenModX => 1920f / (float)Screen.width;

		public float screenModY => 1080f / (float)Screen.height;

		protected override void InitData(bool esEditorTime)
		{
			m_canHideCursorModificable = new ModificableDeBool(DefaultValueDeModificadorAlInstanciar: true);
			m_canHideCursorModificador = m_canHideCursorModificable.ObtenerModificadorNotNull(this);
			Cursor.lockState = (m_EDITOR_confined ? CursorLockMode.Confined : CursorLockMode.None);
		}

		private void Update()
		{
			if (!Application.isEditor)
			{
				Cursor.lockState = CursorLockMode.Confined;
			}
			bool flag = cursorInScreen;
			Camera main = Camera.main;
			if (main != null)
			{
				Vector2 vector = ((Mouse.current != null) ? Mouse.current.position.ReadValue() : Vector2.zero);
				vector = main.ScreenToViewportPoint(vector);
				float a = MathfExtension.InverseLerpUnclampedAlMedio(0f, 0.5f, 1f, vector.y);
				float b = MathfExtension.InverseLerpUnclampedAlMedio(0f, 0.5f, 1f, vector.x);
				m_cursorInScreenWeight = Mathf.Max(a, b);
			}
			m_cursorJustEntered = !flag && cursorInScreen;
			if (cursorInScreen || main == null)
			{
				bool flag2 = m_canHideCursorModificable.And(!showCursor);
				if (flag2 != !Cursor.visible)
				{
					Cursor.visible = !flag2;
				}
			}
			else
			{
				Cursor.visible = true;
			}
		}

		private void OnGUI()
		{
		}
	}
}
