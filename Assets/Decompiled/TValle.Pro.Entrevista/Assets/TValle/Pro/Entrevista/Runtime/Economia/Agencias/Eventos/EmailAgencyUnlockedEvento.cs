using System;
using Assets._ReusableScripts;
using Assets._ReusableScripts.Globales;
using Assets._ReusableScripts.Memorias.JsonMemorias;

namespace Assets.TValle.Pro.Entrevista.Runtime.Economia.Agencias.Eventos
{
	[Serializable]
	public sealed class EmailAgencyUnlockedEvento : EmailFromAgenciesRecivedEvento
	{
		protected override void NoVolatilStared()
		{
			base.NoVolatilStared();
			GlobalSingletonV2<MemoriaJson>.instance.LeerDeep("Agencias", crear: true).FindChildNotNull<IJsonMemoryNode>(agencyID).AddData("EsUnlocked", data: true);
		}
	}
}
