using System.Collections.Generic;
using UnityEngine;

namespace Sekai
{
	public class MusicVideoFilterDialog : Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsCheckBox[] mvFilterTypeCheckBoxes;

		public void Setup(MusicSelectMVFilterType[] unCheckedFilterMVTypes)
		{
			int i = 0;
			UIPartsCheckBox[] array = mvFilterTypeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				array[(nint)num2].Check = unCheckedFilterMVTypes.All((MusicSelectMVFilterType x) => i != (int)x);
				int num3 = i;
				i = num3 + 1;
				array = mvFilterTypeCheckBoxes;
				num = num3 + 1;
				num2 = (uint)(num3 + 1);
			}
		}

		public MusicSelectMVFilterType[] GetUnCheckedMVTypes()
		{
			global::System.Collections.Generic.List<global::Sekai.MusicSelectMVFilterType> list = new global::System.Collections.Generic.List<global::Sekai.MusicSelectMVFilterType>();
			UIPartsCheckBox[] array = mvFilterTypeCheckBoxes;
			int num = 0;
			long num2 = 0L;
			while (num < array.Length)
			{
				if (!array[(nint)num2].Check)
				{
					list.Add((MusicSelectMVFilterType)num);
					array = mvFilterTypeCheckBoxes;
				}
				num++;
				num2++;
			}
			return list.ToArray();
		}
	}
}
