using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;
using UnityEngine;
using UnityEngine.Events;

namespace Assets._ReusableScripts.UI.Drawing
{
	public interface ICustomDrawingModel
	{
		IUIPanel Draw(Transform target);

		void SetControlesAPanel(IUIPanel panel, UnityAction destruir, UnityAction hide);

		void SetValoresAPanel(IUIPanel panel, bool silenced);

		void SetValoresAModelo(IUIPanel panel);
	}
}
