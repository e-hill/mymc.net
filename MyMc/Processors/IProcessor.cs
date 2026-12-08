namespace MyMc.Processors;

public interface IProcessor
{
    public void ReadData(FileStream fs);
    public void WriteData(FileStream fs);
}
