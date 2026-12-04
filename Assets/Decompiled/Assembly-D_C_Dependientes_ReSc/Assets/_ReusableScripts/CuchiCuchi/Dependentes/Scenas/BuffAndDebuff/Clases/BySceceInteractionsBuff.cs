using System;
using Assets.TValle.Tools.Runtime.Characters.BuffAndDebuff;
using Assets._ReusableScripts.CuchiCuchi.Dependentes.BuffAndDebuff;
using UnityEngine;

namespace Assets._ReusableScripts.CuchiCuchi.Dependentes.Scenas.BuffAndDebuff.Clases
{
	[Serializable]
	public class BySceceInteractionsBuff : DisplayableBuff
	{
		protected override void OnStackingUp(BuffEvento other)
		{
			if (!(efectoArgumento is IByInteraccionEnScenaArg byInteraccionEnScenaArg))
			{
				Debug.LogException(new ArgumentNullException("IByInteraccionEnScenaArg is null"));
				return;
			}
			if (!(other.efectoArgumento is IByInteraccionEnScenaArg byInteraccionEnScenaArg2))
			{
				Debug.LogException(new ArgumentNullException("other.IByInteraccionEnScenaArg is null"));
				return;
			}
			IStackableBuff stackableBuff = byInteraccionEnScenaArg.buffOnCopy as IStackableBuff;
			IStackableBuff stackableBuff2 = byInteraccionEnScenaArg2.buffOnCopy as IStackableBuff;
			if (stackableBuff == null)
			{
				Debug.LogException(new ArgumentNullException("struck buff is not StackableBuff"));
				return;
			}
			if (stackableBuff2 == null)
			{
				Debug.LogException(new ArgumentNullException("other struck buff is not StackableBuff"));
				return;
			}
			if (!stackableBuff.IsStackableWith(stackableBuff2))
			{
				Debug.LogError(byInteraccionEnScenaArg.buffOnCopy.id?.ToString() + " and " + byInteraccionEnScenaArg2.buffOnCopy.id?.ToString() + " canot be stacked, the invalid one or the oldest will be discarted");
				if (byInteraccionEnScenaArg2.buffOnCopy is IValidableBuff && (byInteraccionEnScenaArg2.buffOnCopy as IValidableBuff).isValid)
				{
					stackableBuff = stackableBuff2;
				}
			}
			else
			{
				stackableBuff.StackToSelf(stackableBuff2);
			}
			if (!byInteraccionEnScenaArg.TrySetyInteraccionEnScenaBuffValue(stackableBuff as IIdentifiableBuff))
			{
				Debug.LogException(new InvalidOperationException());
			}
			byInteraccionEnScenaArg.flagUpdateNonLocalizedTextV2 = true;
		}

		protected override void OnStackingDown(BuffEvento other)
		{
			if (!(efectoArgumento is IByInteraccionEnScenaArg byInteraccionEnScenaArg))
			{
				Debug.LogException(new ArgumentNullException("IByInteraccionEnScenaArg is null"));
				return;
			}
			if (!(other.efectoArgumento is IByInteraccionEnScenaArg byInteraccionEnScenaArg2))
			{
				Debug.LogException(new ArgumentNullException("other.IByInteraccionEnScenaArg is null"));
				return;
			}
			IStackableBuff stackableBuff = byInteraccionEnScenaArg.buffOnCopy as IStackableBuff;
			IFloatValuableBuff floatValuableBuff = byInteraccionEnScenaArg2.buffOnCopy as IFloatValuableBuff;
			if (stackableBuff == null)
			{
				Debug.LogException(new ArgumentNullException("struck buff is not StackableBuff"));
				return;
			}
			if (floatValuableBuff == null)
			{
				Debug.LogException(new ArgumentNullException("other struck buff is not StackableBuff"));
				return;
			}
			floatValuableBuff.InverseValue();
			stackableBuff.StackToSelf(floatValuableBuff);
			if (!byInteraccionEnScenaArg.TrySetyInteraccionEnScenaBuffValue(stackableBuff as IIdentifiableBuff))
			{
				Debug.LogException(new InvalidOperationException());
			}
			byInteraccionEnScenaArg.flagUpdateNonLocalizedTextV2 = true;
		}
	}
}
