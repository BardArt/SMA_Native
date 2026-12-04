using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Assets.TValle.BeachGirl.MapasDeAlteradores.Runtime
{
	public abstract class DiccionarioDeStrings<TDic> where TDic : DiccionarioDeStrings<TDic>, new()
	{
		private static TDic m_instance;

		protected static bool m_ignoreConstants;

		[NonSerialized]
		protected Dictionary<string, MemberInfo> m_members;

		[NonSerialized]
		protected string[] m_nombres;

		[NonSerialized]
		protected HashSet<string> m_nombresSet;

		[NonSerialized]
		protected Dictionary<string, string> m_ParDe;

		public static TDic instance
		{
			get
			{
				if (m_instance == null)
				{
					m_instance = new TDic();
				}
				return m_instance;
			}
		}

		public static IReadOnlyDictionary<string, MemberInfo> memberDeNombre
		{
			get
			{
				_ = nombres;
				return instance.m_members;
			}
		}

		public static HashSet<string> nombresSet
		{
			get
			{
				if (instance.m_nombresSet == null || instance.m_nombresSet.Count == 0 || instance.m_nombresSet.Count != nombres.Length)
				{
					instance.m_nombresSet = new HashSet<string>(nombres);
				}
				return instance.m_nombresSet;
			}
		}

		public static string[] nombres
		{
			get
			{
				if (instance.m_nombres == null || instance.m_nombres.Length == 0)
				{
					FieldInfo[] fields = typeof(TDic).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
					PropertyInfo[] properties = typeof(TDic).GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
					instance.m_members = new Dictionary<string, MemberInfo>();
					List<MemberInfo> list = new List<MemberInfo>();
					list.AddRange(fields);
					list.AddRange(properties);
					HashSet<string> hashSet = new HashSet<string>();
					List<string> list2 = new List<string>();
					foreach (MemberInfo item in list)
					{
						if (item.IsDefined(typeof(ObsoleteAttribute), inherit: false) || item.IsDefined(typeof(IgnoreDiccionarioDeStringsAttribute), inherit: false))
						{
							continue;
						}
						try
						{
							FieldInfo fieldInfo = item as FieldInfo;
							PropertyInfo propertyInfo = item as PropertyInfo;
							bool flag = Attribute.IsDefined(item, typeof(AddToDiccionarioDeStringsAttribute));
							if (fieldInfo != null)
							{
								if (m_ignoreConstants && fieldInfo.IsLiteral)
								{
									continue;
								}
								if (fieldInfo.FieldType == typeof(string))
								{
									string text = fieldInfo.GetValue(null) as string;
									if (!string.IsNullOrWhiteSpace(text))
									{
										list2.Add(text);
										instance.m_members.Add(text, fieldInfo);
									}
								}
								else if (flag && typeof(IEnumerable<string>).IsAssignableFrom(fieldInfo.FieldType) && fieldInfo.GetValue(null) is IEnumerable<string> enumerable)
								{
									foreach (string item2 in enumerable)
									{
										if (!string.IsNullOrWhiteSpace(item2))
										{
											list2.Add(item2);
										}
									}
								}
								goto IL_02a6;
							}
							if (!(propertyInfo != null))
							{
								continue;
							}
							if (propertyInfo.PropertyType == typeof(string))
							{
								string text2 = propertyInfo.GetValue(null) as string;
								if (!string.IsNullOrWhiteSpace(text2))
								{
									list2.Add(text2);
									instance.m_members.Add(text2, propertyInfo);
								}
							}
							else if (flag && typeof(IEnumerable<string>).IsAssignableFrom(propertyInfo.PropertyType) && propertyInfo.GetValue(null) is IEnumerable<string> enumerable2)
							{
								foreach (string item3 in enumerable2)
								{
									if (!string.IsNullOrWhiteSpace(item3))
									{
										list2.Add(item3);
									}
								}
							}
							goto IL_02a6;
							IL_02a6:
							for (int i = 0; i < list2.Count; i++)
							{
								if (!hashSet.Add(list2[i]))
								{
									Debug.LogError("String: " + list2[i] + ", ya estaba en nombres: " + typeof(TDic).Name);
								}
							}
						}
						finally
						{
							list2.Clear();
						}
					}
					instance.m_nombres = hashSet.ToArray();
				}
				return instance.m_nombres;
			}
		}
	}
}
