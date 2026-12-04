using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputIcons
{
	public class InputIconsBindingResolver
	{
		public int GetIndexOfBindingType(InputAction action, InputIconsUtility.BindingType bindingType, string controlScheme, int bindingNumberInList = 0)
		{
			if (action == null)
			{
				return -1;
			}
			int num = 0;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (!BindingGroupContainsControlScheme(action.bindings[i].groups, controlScheme))
				{
					continue;
				}
				if (!ActionIsComposite(action, controlScheme))
				{
					if (bindingNumberInList == 0)
					{
						return i;
					}
					if (bindingNumberInList == num)
					{
						return i;
					}
					num++;
				}
				else if (action.bindings[i].name.ToUpper() == bindingType.ToString().ToUpper())
				{
					if (bindingNumberInList == num)
					{
						return i;
					}
					num++;
				}
			}
			return -1;
		}

		public int GetIndexOfBindingType(InputAction action, InputIconsUtility.CompositeType compositeType, InputIconsUtility.BindingType bindingType, string controlScheme, int bindingNumberInList = 0)
		{
			if (action == null)
			{
				return -1;
			}
			int num = 0;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (!BindingGroupContainsControlScheme(action.bindings[i].groups, controlScheme))
				{
					continue;
				}
				if (!BindingIsComposite(action.bindings[i], controlScheme) && compositeType == InputIconsUtility.CompositeType.NonComposite)
				{
					if (bindingNumberInList == 0)
					{
						return i;
					}
					if (bindingNumberInList == num)
					{
						return i;
					}
					num++;
				}
				else if (action.bindings[i].name.ToUpper() == bindingType.ToString().ToUpper() && compositeType == InputIconsUtility.CompositeType.Composite)
				{
					if (bindingNumberInList == num)
					{
						return i;
					}
					num++;
				}
			}
			InputIconsLogger.LogWarning("Binding not found, returning -1 as index");
			return -1;
		}

		public List<int> GetIndexesOfBindingType(InputAction action, InputIconsUtility.BindingType bindingType, string controlScheme)
		{
			List<int> list = new List<int>();
			if (action == null)
			{
				return list;
			}
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (BindingGroupContainsControlScheme(action.bindings[i].groups, controlScheme))
				{
					if (!BindingIsComposite(action.bindings[i], controlScheme))
					{
						list.Add(i);
					}
					else if (action.bindings[i].name.ToUpper() == bindingType.ToString().ToUpper())
					{
						list.Add(i);
					}
				}
			}
			return list;
		}

		public List<int> GetIndexesOfBindingTypeDeviceSpecific(InputAction action, InputIconsUtility.CompositeType compositeType, InputIconsUtility.BindingType bindingType, string controlScheme)
		{
			List<int> list = new List<int>();
			if (action == null)
			{
				return list;
			}
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (BindingGroupContainsControlScheme(action.bindings[i].groups, controlScheme))
				{
					if (!BindingIsComposite(action.bindings[i], controlScheme) && compositeType == InputIconsUtility.CompositeType.NonComposite)
					{
						list.Add(i);
					}
					else if (action.bindings[i].name.ToUpper() == bindingType.ToString().ToUpper() && compositeType == InputIconsUtility.CompositeType.Composite)
					{
						list.Add(i);
					}
				}
			}
			return list;
		}

		public List<List<int>> GetGroupIndexesOfActionDeviceSpecific(InputAction action, string controlScheme)
		{
			List<List<int>> list = new List<List<int>>();
			List<int> list2 = new List<int>();
			if (action == null)
			{
				return list;
			}
			bool flag = false;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				InputBinding inputBinding = action.bindings[i];
				bool isPartOfComposite = inputBinding.isPartOfComposite;
				bool isComposite = inputBinding.isComposite;
				if (isComposite)
				{
					if (list2.Count > 0)
					{
						list.Add(new List<int>(list2));
					}
					list2.Clear();
				}
				else
				{
					if (!BindingGroupContainsControlScheme(inputBinding.groups, controlScheme))
					{
						continue;
					}
					if (!isComposite && !isPartOfComposite)
					{
						if (list2.Count > 0)
						{
							list.Add(new List<int>(list2));
						}
						list2.Clear();
						list2.Add(i);
						list.Add(new List<int>(list2));
						list2.Clear();
						flag = false;
					}
					else if (isPartOfComposite)
					{
						if (!flag)
						{
							if (list2.Count > 0)
							{
								list.Add(new List<int>(list2));
							}
							list2.Clear();
						}
						list2.Add(i);
						flag = true;
					}
					else if (isComposite)
					{
						flag = false;
					}
				}
			}
			if (list2.Count > 0)
			{
				list.Add(list2);
			}
			return list;
		}

		public List<List<int>> GetGroupIndexesOfActionDeviceSpecific(InputAction action, InputIconsUtility.CompositeType compositeType, string controlScheme)
		{
			List<List<int>> list = new List<List<int>>();
			List<int> list2 = new List<int>();
			if (action == null)
			{
				return list;
			}
			bool flag = false;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				InputBinding inputBinding = action.bindings[i];
				bool isPartOfComposite = inputBinding.isPartOfComposite;
				bool isComposite = inputBinding.isComposite;
				if (isComposite)
				{
					if (list2.Count > 0)
					{
						list.Add(new List<int>(list2));
					}
					list2.Clear();
				}
				else
				{
					if (!BindingGroupContainsControlScheme(inputBinding.groups, controlScheme))
					{
						continue;
					}
					if ((!isComposite && !isPartOfComposite && compositeType == InputIconsUtility.CompositeType.NonComposite) || (isPartOfComposite && compositeType == InputIconsUtility.CompositeType.Composite))
					{
						if (compositeType == InputIconsUtility.CompositeType.NonComposite)
						{
							list2.Clear();
							list2.Add(i);
							list.Add(new List<int>(list2));
							list2.Clear();
						}
						if (compositeType == InputIconsUtility.CompositeType.Composite)
						{
							list2.Add(i);
							flag = true;
						}
						continue;
					}
					if (flag)
					{
						if (list2.Count > 0)
						{
							list.Add(new List<int>(list2));
						}
						list2.Clear();
					}
					flag = false;
				}
			}
			if (list2.Count > 0)
			{
				list.Add(list2);
			}
			return list;
		}

		public bool IsDifferentBindingGroup(InputAction action, InputBinding binding1, InputBinding binding2, string controlSchemeName)
		{
			if (action == null)
			{
				return false;
			}
			if (!binding1.isPartOfComposite || !binding2.isPartOfComposite)
			{
				return true;
			}
			bool flag = false;
			InputBinding inputBinding = default(InputBinding);
			InputBinding inputBinding2 = default(InputBinding);
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (action.bindings[i] == binding1)
				{
					if (!flag)
					{
						inputBinding = action.bindings[i];
						flag = true;
					}
					else
					{
						inputBinding2 = action.bindings[i];
					}
				}
				if (action.bindings[i] == binding2)
				{
					if (!flag)
					{
						inputBinding = action.bindings[i];
						flag = true;
					}
					else
					{
						inputBinding2 = action.bindings[i];
					}
				}
			}
			bool flag2 = false;
			for (int j = 0; j < action.bindings.Count; j++)
			{
				if (action.bindings[j] == inputBinding)
				{
					flag2 = true;
				}
				else
				{
					if (!flag2)
					{
						continue;
					}
					if (action.bindings[j] == binding2)
					{
						if (inputBinding.isPartOfComposite && inputBinding2.isPartOfComposite)
						{
							return false;
						}
						return true;
					}
					if (action.bindings[j] != inputBinding2 && BindingGroupContainsControlScheme(action.bindings[j].groups, controlSchemeName) && (action.bindings[j].isComposite || !action.bindings[j].isPartOfComposite))
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool BindingIsComposite(InputBinding binding)
		{
			string activeDeviceString = GetActiveDeviceString();
			return BindingIsComposite(binding, activeDeviceString);
		}

		public bool BindingIsComposite(InputBinding binding, string controlSchemeName)
		{
			if (BindingGroupContainsControlScheme(binding.groups, controlSchemeName) && binding.isPartOfComposite)
			{
				return true;
			}
			return false;
		}

		public bool ActionIsComposite(InputAction action)
		{
			if (action == null)
			{
				return false;
			}
			string activeDeviceString = GetActiveDeviceString();
			return ActionIsComposite(action, activeDeviceString);
		}

		public bool ActionIsComposite(InputAction action, string controlSchemeName)
		{
			if (action == null)
			{
				return false;
			}
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (BindingGroupContainsControlScheme(action.bindings[i].groups, controlSchemeName) && action.bindings[i].isPartOfComposite)
				{
					return true;
				}
			}
			return false;
		}

		public HashSet<InputIconsUtility.CompositeType> GetAvailableCompositeTypesOfAction(InputAction inputAction, string controlSchemeName)
		{
			HashSet<InputIconsUtility.CompositeType> hashSet = new HashSet<InputIconsUtility.CompositeType>();
			foreach (InputBinding binding in inputAction.bindings)
			{
				if (BindingGroupContainsControlScheme(binding.groups, controlSchemeName))
				{
					if (binding.isPartOfComposite)
					{
						hashSet.Add(InputIconsUtility.CompositeType.Composite);
					}
					if (!binding.isComposite && !binding.isPartOfComposite)
					{
						hashSet.Add(InputIconsUtility.CompositeType.NonComposite);
					}
				}
			}
			return hashSet;
		}

		public int GetNumberOfBindingsAllMatchingBindingsDeviceSpecific(InputAction action, string controlSchemeName)
		{
			if (action == null)
			{
				return 0;
			}
			List<int> list = new List<int>();
			InputBinding binding = default(InputBinding);
			int num = 1;
			bool flag = false;
			for (int i = 0; i < action.bindings.Count; i++)
			{
				if (list.Count > 0 && IsDifferentBindingGroup(action, binding, action.bindings[i], controlSchemeName))
				{
					flag = true;
				}
				if (BindingGroupContainsControlScheme(action.bindings[i].groups, controlSchemeName))
				{
					if (flag)
					{
						list.Add(-1);
						flag = false;
						num++;
					}
					list.Add(i);
				}
				binding = action.bindings[i];
			}
			return num;
		}

		private string GetActiveDeviceString()
		{
			if (InputIconsManagerSO.GetCurrentInputDevice() is Gamepad)
			{
				return InputIconsManagerSO.GetGamepadControlSchemeName(0);
			}
			return InputIconsManagerSO.GetKeyboardControlSchemeName(0);
		}

		public void LogBindingInfo(InputBinding binding)
		{
			Debug.Log("binding: " + binding.name + " ___ composite: " + binding.isComposite + " ___ partOfComposite:" + binding.isPartOfComposite);
		}

		public bool BindingGroupContainsControlScheme(string group, string controlScheme)
		{
			if (string.IsNullOrWhiteSpace(group))
			{
				return false;
			}
			foreach (string item in group.Split(';').ToList())
			{
				if (item.Trim().ToUpper() == controlScheme.Trim().ToUpper())
				{
					return true;
				}
			}
			return false;
		}
	}
}
