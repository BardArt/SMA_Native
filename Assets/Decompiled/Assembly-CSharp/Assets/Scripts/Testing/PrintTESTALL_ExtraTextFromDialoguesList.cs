using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Assets._ReusableScripts;
using Assets._ReusableScripts.CuchiCuchi.Dialogos;
using UnityEngine;

namespace Assets.Scripts.Testing
{
	public class PrintTESTALL_ExtraTextFromDialoguesList : AplicableBehaviour
	{
		public readonly string pathExport = Path.Combine("DEBUG_PRINT", "DiagsExtraFromMaps");

		public const string oriName = "DialoguesOriginales.txt";

		[SerializeField]
		private List<ListaDeDialogosBase> m_extraDialogosToExport = new List<ListaDeDialogosBase>();

		protected override CustomMonobehaviourBotonConfig Boton2()
		{
			return new CustomMonobehaviourBotonConfig
			{
				text = "Print Dialogos",
				playTimeVisible = false,
				confirmar = true
			};
		}

		protected override void OnAplicar2()
		{
			base.OnAplicar2();
		}

		private IEnumerator PrintDialogos()
		{
			string directoryName = Path.GetDirectoryName(Path.Combine(pathExport, "DialoguesOriginales.txt"));
			if (!string.IsNullOrEmpty(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			StreamWriter streamWriter = new StreamWriter(Path.Combine(pathExport, "DialoguesOriginales.txt"));
			foreach (ListaDeDialogosBase item in m_extraDialogosToExport)
			{
				foreach (DialogoInfo item2 in item.dialogosInfoBase)
				{
					string text = ((IDialogoInfoTextMods)item2).text;
					if (!string.IsNullOrWhiteSpace(text))
					{
						if (text.EndsWith('\n') || text.EndsWith('\r') || text.EndsWith(Environment.NewLine))
						{
							Debug.LogError("linea termina con salto de linea, NO es compatible con esto:\n" + text);
							continue;
						}
						string value = text.CreatePrefix() + "_" + text.ToHashHexa();
						streamWriter.Write(value);
						streamWriter.Write('\t');
						streamWriter.WriteLine(text);
					}
				}
			}
			streamWriter.Dispose();
			yield break;
		}
	}
}
