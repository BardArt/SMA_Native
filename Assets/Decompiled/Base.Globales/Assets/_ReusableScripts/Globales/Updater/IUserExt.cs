using System;
using UnityEngine;

namespace Assets._ReusableScripts.Globales.Updater
{
	[Obsolete("", true)]
	internal static class IUserExt
	{
		[Obsolete("", true)]
		public static UnityEngine.Object AsObject(this GlobalUpdater.IUser user)
		{
			return user as UnityEngine.Object;
		}
	}
}
