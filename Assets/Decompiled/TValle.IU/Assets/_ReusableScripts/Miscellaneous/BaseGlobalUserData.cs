using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales;
using Assets._ReusableScripts.UI;
using UnityEngine;

namespace Assets._ReusableScripts.Miscellaneous
{
	[Serializable]
	public abstract class BaseGlobalUserData
	{
		[Serializable]
		public class Autor
		{
			public string name;

			public string URL;
		}

		[ReadOnlyUI]
		[SerializeField]
		private string m_stringDisplayId;

		[ReadOnlyUI]
		[SerializeField]
		private string m_stringId;

		public string organizacion;

		public string categoria;

		public string nombreCompleto;

		public string nombreCorto;

		public string version;

		public bool displayAutorsOnUsed;

		public List<Autor> autores = new List<Autor>();

		[NonSerialized]
		protected bool init;

		public string stringId => m_stringId;

		public string stringDisplayId => m_stringDisplayId;

		public bool iniciado => init;

		public void Init()
		{
			if (!init)
			{
				if (Application.isPlaying)
				{
					init = true;
				}
				OnInit();
				InitID();
				OnInitiatedID();
				nombreCorto = nombreCorto.Trim();
				nombreCompleto = nombreCompleto.Trim();
				RegexOptions options = RegexOptions.None;
				Regex regex = new Regex("[ ]{2,}", options);
				nombreCompleto = regex.Replace(nombreCompleto, " ");
				nombreCorto = regex.Replace(nombreCorto, " ");
				if (string.IsNullOrEmpty(nombreCorto) && string.IsNullOrEmpty(nombreCompleto))
				{
					nombreCompleto = (nombreCorto = "????");
				}
				else if (string.IsNullOrEmpty(nombreCorto))
				{
					nombreCorto = ((nombreCompleto.IndexOf(" ") > -1) ? nombreCompleto.Substring(0, nombreCompleto.IndexOf(" ")) : nombreCompleto);
				}
				else if (string.IsNullOrEmpty(nombreCompleto))
				{
					nombreCompleto = nombreCorto;
				}
			}
		}

		public virtual void InitID()
		{
			GenerateID(out var ID, out var displayID);
			m_stringId = ID;
			m_stringDisplayId = displayID;
		}

		public bool TryInitID()
		{
			if (TryGenerateID(out var ID, out var displayID))
			{
				m_stringId = ID;
				m_stringDisplayId = displayID;
				return true;
			}
			return false;
		}

		protected abstract void GenerateID(out string ID, out string displayID);

		protected abstract bool TryGenerateID(out string ID, out string displayID);

		protected abstract void OnInitiatedID();

		public bool IsPreInitValid()
		{
			return OnIsPreInitValid();
		}

		public virtual bool IsPostInitValid()
		{
			if (string.IsNullOrWhiteSpace(m_stringId) || string.IsNullOrWhiteSpace(m_stringDisplayId) || !Application.isPlaying)
			{
				return OnIsPostInitValid();
			}
			return init;
		}

		protected abstract bool OnIsPreInitValid();

		protected abstract bool OnIsPostInitValid();

		protected abstract void OnInit();

		public virtual void OnUsed()
		{
			if (!displayAutorsOnUsed)
			{
				return;
			}
			for (int i = 0; i < autores.Count; i++)
			{
				Autor au = autores[i];
				Singleton<MainCanvas>.instance.MostrartMsg(nombreCompleto, "Version:".GetLocalizedText() + " <B>" + version + "</B>\n" + "From:".GetLocalizedText() + " <B>" + au.name + "</B>\n" + au.URL, 2f, waitInFront: true, null, null, delegate
				{
					Application.OpenURL(au.URL);
				});
			}
		}
	}
}
