using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets._ReusableScripts.UI.Drawing.Reflecciones;

namespace Assets._ReusableScripts.UI.Drawing
{
	public class SecondaryModelAttribute : Attribute
	{
		public class SecondaryModelEstructura
		{
			public DibujadorDynamico.ModelEstructura modelEstructura;

			public SecondaryModelAttribute ownSecondaryModel;

			public Func<object> secondaryModelValueGetter;

			public List<SecondaryModelEstructura> children = new List<SecondaryModelEstructura>();
		}

		public Type type { get; set; }

		public string member { get; set; }

		public int index { get; set; } = -1;

		public static Func<object> GetGetter(SecondaryModelAttribute att, object model)
		{
			if (att == null)
			{
				return null;
			}
			Func<object> result = null;
			if (!string.IsNullOrWhiteSpace(att.member) && att.type != null)
			{
				MemberInfo memberInfo = att.type.GetMember(att.member, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy).FirstOrDefault();
				if (memberInfo != null)
				{
					if (memberInfo is PropertyInfo)
					{
						PropertyInfo propertyInfo = memberInfo as PropertyInfo;
						result = (Func<object>)Delegate.CreateDelegate(typeof(Func<object>), model, propertyInfo.GetMethod);
					}
					else if (memberInfo is MethodInfo)
					{
						MethodInfo method = memberInfo as MethodInfo;
						result = (Func<object>)Delegate.CreateDelegate(typeof(Func<object>), model, method);
					}
					else
					{
						result = null;
					}
				}
			}
			return result;
		}

		public static SecondaryModelEstructura GetSecondaryModelEstructura(object model, object secondaryModel = null)
		{
			return GetSecondaryModelEstructura(DibujadorDynamico.instance.GetModelEstructura(model), secondaryModel);
		}

		private static SecondaryModelEstructura GetSecondaryModelEstructura(DibujadorDynamico.ModelEstructura modelEstructura, object secondaryModel)
		{
			SecondaryModelEstructura secondaryModelEstructura = new SecondaryModelEstructura();
			secondaryModelEstructura.modelEstructura = modelEstructura;
			secondaryModelEstructura.ownSecondaryModel = modelEstructura.attributes.FirstOrDefault((Attribute a) => a is SecondaryModelAttribute) as SecondaryModelAttribute;
			secondaryModelEstructura.secondaryModelValueGetter = GetGetter(secondaryModelEstructura.ownSecondaryModel, secondaryModel);
			for (int num = 0; num < modelEstructura.children.Count; num++)
			{
				DibujadorDynamico.ModelEstructura modelEstructura2 = modelEstructura.children[num];
				secondaryModelEstructura.children.Add(GetSecondaryModelEstructura(modelEstructura2, secondaryModel));
			}
			return secondaryModelEstructura;
		}
	}
}
