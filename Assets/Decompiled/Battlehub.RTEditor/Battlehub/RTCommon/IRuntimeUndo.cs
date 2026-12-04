using System;
using System.Reflection;
using UnityEngine;

namespace Battlehub.RTCommon
{
	public interface IRuntimeUndo
	{
		bool Enabled { get; set; }

		bool CanUndo { get; }

		bool CanRedo { get; }

		bool IsRecording { get; }

		event RuntimeUndoEventHandler BeforeUndo;

		event RuntimeUndoEventHandler UndoCompleted;

		event RuntimeUndoEventHandler BeforeRedo;

		event RuntimeUndoEventHandler RedoCompleted;

		event RuntimeUndoEventHandler StateChanged;

		void BeginRecord();

		void EndRecord();

		void Redo();

		void Undo();

		void Purge();

		void Erase(object oldRef, object newRef, bool ignoreLock = false);

		void Store();

		void Restore();

		Record CreateRecord(UndoRedoCallback redoCallback, UndoRedoCallback undoCallback, PurgeCallback purgeCallback = null, EraseReferenceCallback eraseCallback = null);

		Record CreateRecord(object target, object newState, object oldState, UndoRedoCallback redoCallback, UndoRedoCallback undoCallback, PurgeCallback purgeCallback = null, EraseReferenceCallback eraseCallback = null);

		void Select(IRuntimeSelection selection, UnityEngine.Object[] objects, UnityEngine.Object activeObject);

		void RegisterCreatedObjects(ExposeToEditor[] createdObjects, Action afterRedo = null, Action afterUndo = null);

		void DestroyObjects(ExposeToEditor[] destoryedObjects, Action afterRedo = null, Action afterUndo = null);

		void RecordValue(object target, MemberInfo memberInfo, Action afterRedo = null, Action afterUndo = null);

		void RecordValue(object target, object accessor, MemberInfo memberInfo, Action afterRedo = null, Action afterUndo = null);

		void BeginRecordValue(object target, MemberInfo memberInfo);

		void BeginRecordValue(object target, object accessor, MemberInfo memberInfo);

		void EndRecordValue(object target, MemberInfo memberInfo, Action afterRedo = null, Action afterUndo = null);

		void EndRecordValue(object target, object accessor, MemberInfo memberInfo, Action<object, object> targetErased = null, Action afterRedo = null, Action afterUndo = null);

		void BeginRecordTransform(Transform target, Transform parent = null, int siblingIndex = -1);

		void EndRecordTransform(Transform target, Transform parent = null, int siblingIndex = -1);

		void AddComponent(ExposeToEditor obj, Type type);

		void DestroyComponent(Component destroy, MemberInfo[] memberInfo);

		[Obsolete("Use void Select(IRuntimeSelection selection, UnityObject[] objects, UnityObject activeObject) instead")]
		void Select(UnityEngine.Object[] objects, UnityEngine.Object activeObject);
	}
}
