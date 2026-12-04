namespace Assets._ReusableScripts.UI.Drawing.Elementos.Abstracts
{
	public static class IUIElementoConInvertLinkedElementsEXT
	{
		public static void RefreshInvertLinked(this IUIElementoConInvertLinkedElements linkable)
		{
			for (int i = 0; i < linkable.InvertLinked.Count; i++)
			{
				(linkable.InvertLinked[i] as IUIElementoRefreshable)?.Refresh();
			}
		}
	}
}
