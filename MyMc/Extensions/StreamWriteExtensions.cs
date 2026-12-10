namespace MyMc.Extensions;

public static class StreamWriteExtensions
{
    extension(Stream stream)
    {
        public void WriteNullBytes(int count)
        {
            for (int i = 0; i < count; i++)
                stream.WriteByte(0x00);
        }

        public void WriteMaxBytes(int count)
        {
            for (int i = 0; i < count; i++)
                stream.WriteByte(0xFF);
        }
    }
}
