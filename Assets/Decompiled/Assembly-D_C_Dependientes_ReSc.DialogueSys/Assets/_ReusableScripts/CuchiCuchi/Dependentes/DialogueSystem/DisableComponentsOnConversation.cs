using System;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem.Abstracts;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.DialogueSystem
{
	[Obsolete("usar activables", true)]
	public sealed class DisableComponentsOnConversation : OnConversationBase
	{
		protected override Transform ObtenerCurrentActor()
		{
			throw new NotImplementedException();
		}

		protected override void OnConversationComienza(Transform currentActor, Transform currentConversant)
		{
			throw new NotImplementedException();
		}

		protected override void OnConversationTermina(Transform currentActor, Transform currentConversant)
		{
			throw new NotImplementedException();
		}
	}
}
