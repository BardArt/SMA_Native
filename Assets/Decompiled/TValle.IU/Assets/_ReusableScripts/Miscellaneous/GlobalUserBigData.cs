using System;

namespace Assets._ReusableScripts.Miscellaneous
{
	[Serializable]
	public abstract class GlobalUserBigData : BaseGlobalUserData
	{
		[Obsolete("", true)]
		public abstract long id { get; }

		protected sealed override void GenerateID(out string ID, out string displayID)
		{
			displayID = organizacion + "." + categoria + "." + nombreCompleto;
			ID = displayID.RemoveSpecialCharacters().Trim().ToLower();
		}

		protected override bool TryGenerateID(out string ID, out string displayID)
		{
			displayID = null;
			ID = null;
			if (string.IsNullOrWhiteSpace(organizacion))
			{
				return false;
			}
			if (string.IsNullOrWhiteSpace(categoria))
			{
				return false;
			}
			if (string.IsNullOrWhiteSpace(nombreCompleto))
			{
				return false;
			}
			GenerateID(out ID, out displayID);
			return true;
		}

		public sealed override bool IsPostInitValid()
		{
			return base.IsPostInitValid();
		}
	}
}
