using System;
using System.Collections.Generic;
using Assets.TValle.IU.Runtime.Interacciones.Donas;
using Assets._ReusableScripts.UI.Drawing.Elementos;
using UnityEngine;

namespace Assets._ReusableScripts.UI.Interacciones.Donas.Testing
{
	[RequireComponent(typeof(DonaDeInteraccion))]
	public class DonaDeInteraccionTEST : AplicableCustomMonobehaviour
	{
		public BotonElementConValor prefab;

		public List<DonaDeInteraccionBase.Item> toTest = new List<DonaDeInteraccionBase.Item>();

		private DonaDeInteraccion m_dona;

		protected override void AwakeUnityEvent()
		{
			base.AwakeUnityEvent();
			m_dona = GetComponent<DonaDeInteraccion>();
			if (m_dona == null)
			{
				throw new ArgumentNullException("m_dona", "m_dona null reference.");
			}
			if (prefab == null)
			{
				throw new ArgumentNullException("prefab", "prefab null reference.");
			}
		}

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "dibujar",
				editorTimeVisible = false
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
			List<DonaDeInteraccionBase.Item> list = new List<DonaDeInteraccionBase.Item>(toTest);
			for (int i = 0; i < list.Count; i++)
			{
				int index = i;
				list[i].clickedCallbackCompleto = delegate
				{
					Debug.Log("Test: " + index);
				};
			}
			m_dona.Draw(this, prefab, list);
		}
	}
}
