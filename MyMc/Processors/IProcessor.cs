namespace MyMc.Processors;

public interface IProcessor
{
    public void ReadData(Stream stream);
    public void WriteData(Stream stream);
}
