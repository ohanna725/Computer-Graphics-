using System.Media;

#pragma warning disable CA1416   // SoundPlayer works on Windows

// builds two short sounds in memory and plays them (no audio files needed)
static class Sounds
{
    const int Rate = 44100;
    static SoundPlayer? hazardPlayer, safePlayer;

    public static void Init()
    {
        try
        {
            hazardPlayer = new SoundPlayer(new MemoryStream(MakeAlarm()));
            hazardPlayer.Load();
            safePlayer = new SoundPlayer(new MemoryStream(MakeChime()));
            safePlayer.Load();
        }
        catch (Exception ex) { Console.WriteLine("Sound not available: " + ex.Message); }
    }

    public static void PlayHazard() { try { hazardPlayer?.Play(); } catch { } }
    public static void PlaySafe() { try { safePlayer?.Play(); } catch { } }

    // alarm: a siren that jumps between two high notes
    static byte[] MakeAlarm()
    {
        int n = (int)(Rate * 1.4);
        var data = new short[n];
        double phase = 0;
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / Rate;
            double freq = ((int)(t / 0.18) % 2 == 0) ? 1000 : 680;
            phase += 2 * Math.PI * freq / Rate;
            double env = Math.Min(1.0, t / 0.01) * Math.Min(1.0, (1.4 - t) / 0.15);
            double s = (Math.Sin(phase) + 0.35 * Math.Sin(2 * phase)) * 0.4 * env;
            data[i] = (short)(s * short.MaxValue);
        }
        return ToWav(data);
    }

    // safe: two soft notes going up, like a small bell
    static byte[] MakeChime()
    {
        int n = (int)(Rate * 1.0);
        var data = new short[n];
        double[] freqs = { 659.25, 880.0 };
        double[] starts = { 0.0, 0.17 };
        for (int i = 0; i < n; i++)
        {
            double t = (double)i / Rate;
            double s = 0;
            for (int k = 0; k < 2; k++)
            {
                double lt = t - starts[k];
                if (lt < 0) continue;
                double env = Math.Exp(-5.0 * lt) * Math.Min(1.0, lt / 0.005);
                s += (Math.Sin(2 * Math.PI * freqs[k] * lt) + 0.25 * Math.Sin(4 * Math.PI * freqs[k] * lt)) * env;
            }
            data[i] = (short)(Math.Clamp(s * 0.30, -1.0, 1.0) * short.MaxValue);
        }
        return ToWav(data);
    }

    // wraps raw samples in a WAV file header
    static byte[] ToWav(short[] data)
    {
        using var ms = new MemoryStream();
        using var w = new BinaryWriter(ms);
        int bytes = data.Length * 2;
        w.Write("RIFF".ToCharArray()); w.Write(36 + bytes); w.Write("WAVE".ToCharArray());
        w.Write("fmt ".ToCharArray()); w.Write(16); w.Write((short)1); w.Write((short)1);
        w.Write(Rate); w.Write(Rate * 2); w.Write((short)2); w.Write((short)16);
        w.Write("data".ToCharArray()); w.Write(bytes);
        foreach (var s in data) w.Write(s);
        w.Flush();
        return ms.ToArray();
    }
}