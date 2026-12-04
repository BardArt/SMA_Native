using Unity.Collections;
using Unity.Mathematics;

namespace Assets.SingletonesAndSystemasGlobales.AbstractLayer.Globales
{
	public delegate void OnUsersChangedHandler(bool usersHadChanged, NativeArray<int2> usersWentFromToIndex, int wentFromToCount, NativeArray<int> newUsersIndexes, int newUsersIndexesCount);
}
