using System.Media;
using System.Text;

namespace Trio;

internal sealed class Chime : IDisposable
{
    private readonly SoundPlayer player = new();
    private readonly MemoryStream[] sounds =
    [
        Notes(440,440), Notes(523,659,784), Notes(392,294)
    ];

    public void Play(Outcome result)
    {
        MemoryStream stream = sounds[(int)result];
        stream.Position = 0;
        player.Stream = stream;
        player.Play();
    }

    static MemoryStream Notes(params int[] frequencies)
    {
        const int rate = 22050, length = 2205;
        int bytes = length * frequencies.Length * 2;
        MemoryStream stream = new();
        using var w = new BinaryWriter(stream, Encoding.ASCII, true);
        w.Write("RIFF"u8);
        w.Write(bytes + 36);
        w.Write("WAVEfmt "u8);
        w.Write(16);
        w.Write((short)1);
        w.Write((short)1);
        w.Write(rate);
        w.Write(rate * 2);
        w.Write((short)2);
        w.Write((short)16);
        w.Write("data"u8);
        w.Write(bytes);
        foreach (int hz in frequencies)
            for (int i = 0; i < length; i++)
            {
                double envelope = Math.Sin(Math.PI * i / length);
                w.Write((short)(5000 * envelope * Math.Sin(2 * Math.PI * i * hz / rate)));
            }
        stream.Position = 0;
        return stream;
    }
    public void Dispose()
    {
        player.Dispose();
        foreach (var stream in sounds) stream.Dispose();
    }
}
