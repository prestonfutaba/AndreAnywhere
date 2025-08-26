using System;
using UnityEngine;
using System.IO;

public static class WavUtility
{
    public static byte[] GetRawPCM(AudioClip clip)
    {
        float[] samples = new float[clip.samples * clip.channels];
        clip.GetData(samples, 0);

        byte[] pcm = new byte[samples.Length * 2];
        int offset = 0;

        foreach (float sample in samples)
        {
            short intSample = (short)(Mathf.Clamp(sample, -1f, 1f) * short.MaxValue);
            pcm[offset++] = (byte)(intSample & 0xFF);
            pcm[offset++] = (byte)((intSample >> 8) & 0xFF);
        }

        return pcm;
    }

    public static AudioClip ToAudioClip(byte[] wavData, string clipName)
    {
        using (var stream = new MemoryStream(wavData))
        using (var reader = new BinaryReader(stream))
        {
            if (wavData.Length < 44)
            {
                Debug.LogError("WAV data too short to contain valid header.");
                return null;
            }

            stream.Position = 22;
            ushort channels = reader.ReadUInt16();

            int sampleRate = reader.ReadInt32();
            stream.Position = 34;
            ushort bitDepth = reader.ReadUInt16();

            stream.Position = 40;
            int subchunk2Size = reader.ReadInt32();

            if (bitDepth != 16)
            {
                Debug.LogError("Only 16-bit WAV files are supported.");
                return null;
            }

            int sampleCount = subchunk2Size / 2;
            float[] samples = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                short sample = reader.ReadInt16();
                samples[i] = sample / 32768f;
            }

            AudioClip clip = AudioClip.Create(clipName, sampleCount / channels, channels, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
