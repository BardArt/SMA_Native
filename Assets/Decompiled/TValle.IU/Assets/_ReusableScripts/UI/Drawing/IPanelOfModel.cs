using System;
using Assets.TValle.IU.Runtime.Drawing.Abstracts;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;

namespace Assets._ReusableScripts.UI.Drawing
{
	public interface IPanelOfModel
	{
		bool isShowing { get; }

		bool isBinded { get; }

		[Obsolete("Mal hecho", true)]
		GenericUserPanelBase genericUserPanel { get; }

		void Clear();

		void Show();

		void Hide();

		void CrearYDibujar(DibujadorDynamico.ExtraData extraData = null);

		bool CanShow();

		object CurrentModelObjectAndState(out bool changed);

		object GetLastDrawModel();

		void ActualizarValoresDeModelo();
	}
}
