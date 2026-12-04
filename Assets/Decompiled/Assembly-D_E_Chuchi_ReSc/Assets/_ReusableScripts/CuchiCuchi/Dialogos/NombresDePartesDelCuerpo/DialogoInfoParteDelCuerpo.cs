using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dialogos.NombresDePartesDelCuerpo
{
	[Serializable]
	public class DialogoInfoParteDelCuerpo : DialogoInfo
	{
		[SerializeField]
		private bool m_esNombreReal;

		[SerializeField]
		private bool m_singular;

		[SerializeField]
		private bool m_plural;

		public bool singular => m_singular;

		public bool plural => m_plural;

		public bool esNombreReal => m_esNombreReal;

		protected override void OnCloneNoInicializado<T>(T clonado)
		{
			base.OnCloneNoInicializado(clonado);
			if (clonado is DialogoInfoParteDelCuerpo dialogoInfoParteDelCuerpo)
			{
				dialogoInfoParteDelCuerpo.m_plural = m_plural;
				dialogoInfoParteDelCuerpo.m_singular = m_singular;
				dialogoInfoParteDelCuerpo.m_esNombreReal = m_esNombreReal;
			}
		}

		public override void Init(string OwnerName, float provTotal, int index, IList<DialogoInfo> anteriores)
		{
			base.Init(OwnerName, provTotal, index, anteriores);
			if (!m_singular && !m_plural)
			{
				Debug.LogError("DialogoInfoParteDelCuerpo no es para plurar ni singular: " + base.seccionado);
			}
		}
	}
}
