using System;
using System.Runtime.CompilerServices;
using MessagePack.Internal;
using Sekai;
using Sekai.ApiData;

namespace MessagePack.Formatters.Sekai
{
	public sealed class SnippetMasterCostume3dModelDefaultHairCacheDataFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.SnippetMasterCostume3dModelDefaultHairCacheData>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		private readonly global::MessagePack.Internal.AutomataDictionary ____keyMapping;

		private readonly byte[][] ____stringByteKeys;

		public SnippetMasterCostume3dModelDefaultHairCacheDataFormatter()
		{
			____keyMapping = new global::MessagePack.Internal.AutomataDictionary { { "costume3dModelDefaultHairs", 0 } };
			____stringByteKeys = new byte[1][] { global::MessagePack.MessagePackBinary.GetEncodedStringBytes("costume3dModelDefaultHairs") };
		}

		public int Serialize(ref byte[] bytes, int offset, global::Sekai.SnippetMasterCostume3dModelDefaultHairCacheData value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			global::System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(global::MessagePack.MessagePackBinary).TypeHandle);
			if (value == null)
			{
				return global::MessagePack.MessagePackBinary.WriteNil(ref bytes, offset);
			}
			int num = global::MessagePack.MessagePackBinary.WriteFixedMapHeaderUnsafe(ref bytes, offset, 1);
			int num2 = global::MessagePack.MessagePackBinary.WriteRaw(ref bytes, num + offset, ____stringByteKeys[0]);
			return num2 + num + formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelDefaultHair[]>().Serialize(ref bytes, num2 + (num + offset), value.costume3dModelDefaultHairs, formatterResolver);
		}

		public global::Sekai.SnippetMasterCostume3dModelDefaultHairCacheData Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			global::Sekai.SnippetMasterCostume3dModelDefaultHairCacheData snippetMasterCostume3dModelDefaultHairCacheData;
			if (global::MessagePack.MessagePackBinary.IsNil(bytes, offset))
			{
				readSize = 1;
				snippetMasterCostume3dModelDefaultHairCacheData = null;
			}
			else
			{
				int num = global::MessagePack.MessagePackBinary.ReadMapHeader(bytes, offset, out readSize);
				int num2 = readSize;
				global::Sekai.ApiData.MasterCostume3dModelDefaultHair[] costume3dModelDefaultHairs;
				int num7;
				if (num >= 1)
				{
					int num3 = num2 + offset;
					int num4 = 0;
					costume3dModelDefaultHairs = null;
					int num5;
					int num6;
					while (true)
					{
						global::System.ArraySegment<byte> key = global::MessagePack.MessagePackBinary.ReadStringSegment(bytes, num3, out readSize);
						global::MessagePack.Internal.AutomataDictionary ___keyMapping = ____keyMapping;
						num5 = readSize;
						if (!___keyMapping.TryGetValueSafe(key, out var value) || value != 0)
						{
							num6 = (readSize = global::MessagePack.MessagePackBinary.ReadNextBlock(bytes, num5 + num3));
						}
						else
						{
							costume3dModelDefaultHairs = formatterResolver.GetFormatterWithVerify<global::Sekai.ApiData.MasterCostume3dModelDefaultHair[]>().Deserialize(bytes, num5 + num3, formatterResolver, out readSize);
							num6 = readSize;
						}
						if (num4 + 1 == num)
						{
							break;
						}
						num3 = num6 + (num5 + num3);
						num4++;
					}
					num7 = num6 + (num5 + num3);
				}
				else
				{
					num7 = num2 + offset;
					costume3dModelDefaultHairs = null;
				}
				readSize = num7 - offset;
				snippetMasterCostume3dModelDefaultHairCacheData = new global::Sekai.SnippetMasterCostume3dModelDefaultHairCacheData();
				snippetMasterCostume3dModelDefaultHairCacheData.costume3dModelDefaultHairs = costume3dModelDefaultHairs;
			}
			return snippetMasterCostume3dModelDefaultHairCacheData;
		}
	}
}
