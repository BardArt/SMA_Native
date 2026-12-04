using System;
using Assets.TValle.IU.Runtime.Drawing.Elementos.Paneles.Abstracts;

namespace Assets.TValle.BeachGirl.UI.Runtime.Modelos.Abstracts
{
	public interface IConfigModel
	{
		IUIPanel panel { get; }

		bool isDirty { get; set; }

		event Action<IConfigModel> reseting;

		event Action<IConfigModel> canceling;

		event Action<IConfigModel> applying;
	}
}
