using System;
using System.Collections.Generic;
using Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts;

namespace Assets.TValle.IU.Runtime.Drawing.Paneles.Modelos
{
	[Serializable]
	public class GamePlayObjectiveModel
	{
		private static GamePlayObjectiveModel m_empty = new GamePlayObjectiveModel
		{
			id = "None",
			completed = true,
			description = string.Empty,
			progress = string.Empty,
			subObjetives = new List<(string, bool)>(),
			tooltip = string.Empty
		};

		public string id;

		public bool completed;

		public string description;

		public string progress;

		public List<(string, bool)> subObjetives = new List<(string, bool)>();

		public string tooltip;

		public static GamePlayObjectiveModel empty => m_empty;

		public event Action<int, GamePlayObjectiveModel> onClicked;

		internal void OnClicked(IUIElementoClickable elemento, int index)
		{
			this.onClicked?.Invoke(index, this);
		}
	}
}
