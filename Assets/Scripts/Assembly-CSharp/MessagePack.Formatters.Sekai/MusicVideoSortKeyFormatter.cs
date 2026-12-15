using Sekai;

namespace MessagePack.Formatters.Sekai
{
	public sealed class MusicVideoSortKeyFormatter : global::MessagePack.Formatters.IMessagePackFormatter<global::Sekai.MusicVideoSortKey>, global::MessagePack.Formatters.IMessagePackFormatter
	{
		public int Serialize(ref byte[] bytes, int offset, global::Sekai.MusicVideoSortKey value, global::MessagePack.IFormatterResolver formatterResolver)
		{
			return global::MessagePack.MessagePackBinary.WriteInt32(ref bytes, offset, (int)value);
		}

		public global::Sekai.MusicVideoSortKey Deserialize(byte[] bytes, int offset, global::MessagePack.IFormatterResolver formatterResolver, out int readSize)
		{
			return (global::Sekai.MusicVideoSortKey)global::MessagePack.MessagePackBinary.ReadInt32(bytes, offset, out readSize);
		}
	}
}
