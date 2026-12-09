namespace MyMc.Extensions;

public static class StreamReadExtensions
{
    extension(Stream stream)
    {
        public Span<byte> ReadWord()
        {
            Span<byte> buffer = new byte[ByteLengths.Word];
            stream.ReadExactly(buffer);
            return buffer;
        }

        public Span<byte> ReadHalf()
        {
            Span<byte> buffer = new byte[ByteLengths.Half];
            stream.ReadExactly(buffer);
            return buffer;
        }
    }
}
