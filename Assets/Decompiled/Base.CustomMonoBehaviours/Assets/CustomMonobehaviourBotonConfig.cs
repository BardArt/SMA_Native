using System;

namespace Assets
{
	[Serializable]
	public class CustomMonobehaviourBotonConfig
	{
		public bool confirmar;

		public bool activado = true;

		public string text = "Aplicar";

		[Obsolete("", true)]
		public bool soloEnRunTime = true;

		public bool editorTimeVisible = true;

		public bool playTimeVisible = true;
	}
}
