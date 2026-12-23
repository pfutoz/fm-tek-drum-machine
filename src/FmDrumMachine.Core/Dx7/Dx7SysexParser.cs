using System.Text;

namespace FmDrumMachine.Core.Dx7;

/// <summary>
/// Parses and serializes standard Yamaha DX7 SysEx (.syx) files:
/// - 32-voice bulk dump (VMEM: 4,104 bytes with header/checksum/EOX, or 4,096 bytes raw)
/// - Single-voice dump (VCED: 163 bytes with header/checksum/EOX, or 155 bytes raw)
/// </summary>
public static class Dx7SysexParser
{
    public const int VmemVoiceSize = 128;
    public const int VmemBankVoiceCount = 32;
    public const int VmemPayloadSize = VmemVoiceSize * VmemBankVoiceCount; // 4096
    public const int VmemTotalSize = 6 + VmemPayloadSize + 2;             // 4104

    public const int VcedPayloadSize = 155;
    public const int VcedTotalSize = 6 + VcedPayloadSize + 2;             // 163

    public static Dx7Cartridge LoadFromFile(string filePath)
    {
        byte[] data = File.ReadAllBytes(filePath);
        string name = Path.GetFileNameWithoutExtension(filePath);
        var cart = ParseBytes(data, name);
        cart.FilePath = filePath;
        return cart;
    }

    public static Dx7Cartridge ParseBytes(byte[] data, string cartridgeName = "DX7 Cartridge")
    {
        var cart = new Dx7Cartridge { Name = cartridgeName };

        // Scan for standard DX7 32-voice VMEM header: F0 43 0n 09 20 00
        int vmemOffset = FindVmemPayloadOffset(data);
        if (vmemOffset >= 0 && vmemOffset + VmemPayloadSize <= data.Length)
        {
            for (int v = 0; v < VmemBankVoiceCount; v++)
            {
                cart.Patches.Add(UnpackVmemVoice(data.AsSpan(vmemOffset + v * VmemVoiceSize, VmemVoiceSize)));
            }
            return cart;
        }

        // Scan for single-voice VCED header: F0 43 0n 00 01 1B
        int vcedOffset = FindVcedPayloadOffset(data);
        if (vcedOffset >= 0 && vcedOffset + VcedPayloadSize <= data.Length)
        {
            cart.Patches.Add(ParseVcedVoice(data.AsSpan(vcedOffset, VcedPayloadSize)));
            return cart;
        }

        // Headerless raw 4096-byte VMEM bank fallback
        if (data.Length == VmemPayloadSize)
        {
            for (int v = 0; v < VmemBankVoiceCount; v++)
            {
                cart.Patches.Add(UnpackVmemVoice(data.AsSpan(v * VmemVoiceSize, VmemVoiceSize)));
            }
            return cart;
        }

        // Headerless raw 155-byte VCED voice fallback
        if (data.Length == VcedPayloadSize)
        {
            cart.Patches.Add(ParseVcedVoice(data.AsSpan(0, VcedPayloadSize)));
            return cart;
        }

        throw new InvalidDataException($"Unsupported DX7 SysEx format (length={data.Length} bytes). Expected 4104-byte VMEM or 163-byte VCED .syx file.");
    }

    public static byte[] ExportVmemBank(IReadOnlyList<Dx7Patch> patches)
    {
        var output = new byte[VmemTotalSize];
        output[0] = 0xF0; // SysEx start
        output[1] = 0x43; // Yamaha ID
        output[2] = 0x00; // Channel 1
        output[3] = 0x09; // 32-voice bulk format
        output[4] = 0x20; // Byte count MSB (4096 = 0x20 << 7)
        output[5] = 0x00; // Byte count LSB

        int sum = 0;
        for (int v = 0; v < VmemBankVoiceCount; v++)
        {
            var patch = v < patches.Count ? patches[v] : new Dx7Patch { Name = $"EMPTY {v + 1:00}" };
            byte[] packed = PackVmemVoice(patch);
            int dst = 6 + v * VmemVoiceSize;
            for (int i = 0; i < VmemVoiceSize; i++)
            {
                output[dst + i] = packed[i];
                sum += packed[i];
            }
        }

        output[6 + VmemPayloadSize] = (byte)((-sum) & 0x7F); // 7-bit two's complement checksum
        output[6 + VmemPayloadSize + 1] = 0xF7;              // EOX
        return output;
    }

    public static byte[] ExportVcedSingle(Dx7Patch patch)
    {
        var output = new byte[VcedTotalSize];
        output[0] = 0xF0;
        output[1] = 0x43;
        output[2] = 0x00;
        output[3] = 0x00; // 1-voice VCED format
        output[4] = 0x01; // 155 = (0x01 << 7) + 0x1B
        output[5] = 0x1B;

        byte[] payload = SerializeVcedVoice(patch);
        int sum = 0;
        for (int i = 0; i < VcedPayloadSize; i++)
        {
            output[6 + i] = payload[i];
            sum += payload[i];
        }

        output[6 + VcedPayloadSize] = (byte)((-sum) & 0x7F);
        output[6 + VcedPayloadSize + 1] = 0xF7;
        return output;
    }

    public static Dx7Patch UnpackVmemVoice(ReadOnlySpan<byte> vmem)
    {
        var p = new Dx7Patch();

        // 6 operators: OP6..OP1, 17 bytes each (bytes 0..101)
        for (int op = 0; op < 6; op++)
        {
            int o = op * 17;
            var dst = p.Operators[op];
            dst.EgRate1 = vmem[o + 0] & 0x7F;
            dst.EgRate2 = vmem[o + 1] & 0x7F;
            dst.EgRate3 = vmem[o + 2] & 0x7F;
            dst.EgRate4 = vmem[o + 3] & 0x7F;
            dst.EgLevel1 = vmem[o + 4] & 0x7F;
            dst.EgLevel2 = vmem[o + 5] & 0x7F;
            dst.EgLevel3 = vmem[o + 6] & 0x7F;
            dst.EgLevel4 = vmem[o + 7] & 0x7F;
            dst.KbdLevSclBrkPt = vmem[o + 8] & 0x7F;
            dst.KbdLevSclLftDepth = vmem[o + 9] & 0x7F;
            dst.KbdLevSclRhtDepth = vmem[o + 10] & 0x7F;
            dst.KbdLevSclLftCurve = vmem[o + 11] & 0x03;
            dst.KbdLevSclRhtCurve = (vmem[o + 11] >> 2) & 0x03;
            dst.KbdRateScaling = vmem[o + 12] & 0x07;
            dst.Detune = Math.Clamp((vmem[o + 12] >> 3) & 0x0F, 0, 14);
            dst.AmpModSensitivity = vmem[o + 13] & 0x03;
            dst.KeyVelocitySensitivity = (vmem[o + 13] >> 2) & 0x07;
            dst.OutputLevel = Math.Clamp(vmem[o + 14] & 0x7F, 0, 99);
            dst.OscMode = vmem[o + 15] & 0x01;
            dst.FreqCoarse = (vmem[o + 15] >> 1) & 0x1F;
            dst.FreqFine = Math.Clamp(vmem[o + 16] & 0x7F, 0, 99);
            dst.Enabled = true;
        }

        p.PitchEgRate1 = vmem[102] & 0x7F;
        p.PitchEgRate2 = vmem[103] & 0x7F;
        p.PitchEgRate3 = vmem[104] & 0x7F;
        p.PitchEgRate4 = vmem[105] & 0x7F;
        p.PitchEgLevel1 = vmem[106] & 0x7F;
        p.PitchEgLevel2 = vmem[107] & 0x7F;
        p.PitchEgLevel3 = vmem[108] & 0x7F;
        p.PitchEgLevel4 = vmem[109] & 0x7F;
        p.Algorithm = vmem[110] & 0x1F;
        p.Feedback = vmem[111] & 0x07;
        p.OscKeySync = (vmem[111] >> 3) & 0x01;
        p.LfoSpeed = vmem[112] & 0x7F;
        p.LfoDelay = vmem[113] & 0x7F;
        p.LfoPitchModDepth = vmem[114] & 0x7F;
        p.LfoAmpModDepth = vmem[115] & 0x7F;
        p.LfoSync = vmem[116] & 0x01;
        p.LfoWave = Math.Clamp((vmem[116] >> 1) & 0x07, 0, 5);
        p.PitchModSensitivity = (vmem[116] >> 4) & 0x07;
        p.Transpose = Math.Clamp(vmem[117] & 0x7F, 0, 48);
        p.Name = DecodeAsciiName(vmem.Slice(118, 10));

        return p;
    }

    public static byte[] PackVmemVoice(Dx7Patch p)
    {
        var vmem = new byte[VmemVoiceSize];

        for (int op = 0; op < 6; op++)
        {
            int o = op * 17;
            var src = p.Operators[op];
            vmem[o + 0] = (byte)Math.Clamp(src.EgRate1, 0, 99);
            vmem[o + 1] = (byte)Math.Clamp(src.EgRate2, 0, 99);
            vmem[o + 2] = (byte)Math.Clamp(src.EgRate3, 0, 99);
            vmem[o + 3] = (byte)Math.Clamp(src.EgRate4, 0, 99);
            vmem[o + 4] = (byte)Math.Clamp(src.EgLevel1, 0, 99);
            vmem[o + 5] = (byte)Math.Clamp(src.EgLevel2, 0, 99);
            vmem[o + 6] = (byte)Math.Clamp(src.EgLevel3, 0, 99);
            vmem[o + 7] = (byte)Math.Clamp(src.EgLevel4, 0, 99);
            vmem[o + 8] = (byte)Math.Clamp(src.KbdLevSclBrkPt, 0, 99);
            vmem[o + 9] = (byte)Math.Clamp(src.KbdLevSclLftDepth, 0, 99);
            vmem[o + 10] = (byte)Math.Clamp(src.KbdLevSclRhtDepth, 0, 99);
            vmem[o + 11] = (byte)((src.KbdLevSclLftCurve & 0x03) | ((src.KbdLevSclRhtCurve & 0x03) << 2));
            vmem[o + 12] = (byte)((src.KbdRateScaling & 0x07) | ((Math.Clamp(src.Detune, 0, 14) & 0x0F) << 3));
            vmem[o + 13] = (byte)((src.AmpModSensitivity & 0x03) | ((src.KeyVelocitySensitivity & 0x07) << 2));
            vmem[o + 14] = (byte)Math.Clamp(src.OutputLevel, 0, 99);
            vmem[o + 15] = (byte)((src.OscMode & 0x01) | ((src.FreqCoarse & 0x1F) << 1));
            vmem[o + 16] = (byte)Math.Clamp(src.FreqFine, 0, 99);
        }

        vmem[102] = (byte)Math.Clamp(p.PitchEgRate1, 0, 99);
        vmem[103] = (byte)Math.Clamp(p.PitchEgRate2, 0, 99);
        vmem[104] = (byte)Math.Clamp(p.PitchEgRate3, 0, 99);
        vmem[105] = (byte)Math.Clamp(p.PitchEgRate4, 0, 99);
        vmem[106] = (byte)Math.Clamp(p.PitchEgLevel1, 0, 99);
        vmem[107] = (byte)Math.Clamp(p.PitchEgLevel2, 0, 99);
        vmem[108] = (byte)Math.Clamp(p.PitchEgLevel3, 0, 99);
        vmem[109] = (byte)Math.Clamp(p.PitchEgLevel4, 0, 99);
        vmem[110] = (byte)(p.Algorithm & 0x1F);
        vmem[111] = (byte)((p.Feedback & 0x07) | ((p.OscKeySync & 0x01) << 3));
        vmem[112] = (byte)Math.Clamp(p.LfoSpeed, 0, 99);
        vmem[113] = (byte)Math.Clamp(p.LfoDelay, 0, 99);
        vmem[114] = (byte)Math.Clamp(p.LfoPitchModDepth, 0, 99);
        vmem[115] = (byte)Math.Clamp(p.LfoAmpModDepth, 0, 99);
        vmem[116] = (byte)((p.LfoSync & 0x01) | ((Math.Clamp(p.LfoWave, 0, 5) & 0x07) << 1) | ((p.PitchModSensitivity & 0x07) << 4));
        vmem[117] = (byte)Math.Clamp(p.Transpose, 0, 48);
        EncodeAsciiName(p.Name, vmem.AsSpan(118, 10));

        return vmem;
    }

    public static Dx7Patch ParseVcedVoice(ReadOnlySpan<byte> vced)
    {
        var p = new Dx7Patch();
        for (int op = 0; op < 6; op++)
        {
            int o = op * 21;
            var dst = p.Operators[op];
            dst.EgRate1 = vced[o + 0] & 0x7F;
            dst.EgRate2 = vced[o + 1] & 0x7F;
            dst.EgRate3 = vced[o + 2] & 0x7F;
            dst.EgRate4 = vced[o + 3] & 0x7F;
            dst.EgLevel1 = vced[o + 4] & 0x7F;
            dst.EgLevel2 = vced[o + 5] & 0x7F;
            dst.EgLevel3 = vced[o + 6] & 0x7F;
            dst.EgLevel4 = vced[o + 7] & 0x7F;
            dst.KbdLevSclBrkPt = vced[o + 8] & 0x7F;
            dst.KbdLevSclLftDepth = vced[o + 9] & 0x7F;
            dst.KbdLevSclRhtDepth = vced[o + 10] & 0x7F;
            dst.KbdLevSclLftCurve = vced[o + 11] & 0x03;
            dst.KbdLevSclRhtCurve = vced[o + 12] & 0x03;
            dst.KbdRateScaling = vced[o + 13] & 0x07;
            dst.AmpModSensitivity = vced[o + 14] & 0x03;
            dst.KeyVelocitySensitivity = vced[o + 15] & 0x07;
            dst.OutputLevel = Math.Clamp(vced[o + 16] & 0x7F, 0, 99);
            dst.OscMode = vced[o + 17] & 0x01;
            dst.FreqCoarse = vced[o + 18] & 0x1F;
            dst.FreqFine = Math.Clamp(vced[o + 19] & 0x7F, 0, 99);
            dst.Detune = Math.Clamp(vced[o + 20] & 0x0F, 0, 14);
        }

        p.PitchEgRate1 = vced[126] & 0x7F;
        p.PitchEgRate2 = vced[127] & 0x7F;
        p.PitchEgRate3 = vced[128] & 0x7F;
        p.PitchEgRate4 = vced[129] & 0x7F;
        p.PitchEgLevel1 = vced[130] & 0x7F;
        p.PitchEgLevel2 = vced[131] & 0x7F;
        p.PitchEgLevel3 = vced[132] & 0x7F;
        p.PitchEgLevel4 = vced[133] & 0x7F;
        p.Algorithm = vced[134] & 0x1F;
        p.Feedback = vced[135] & 0x07;
        p.OscKeySync = vced[136] & 0x01;
        p.LfoSpeed = vced[137] & 0x7F;
        p.LfoDelay = vced[138] & 0x7F;
        p.LfoPitchModDepth = vced[139] & 0x7F;
        p.LfoAmpModDepth = vced[140] & 0x7F;
        p.LfoSync = vced[141] & 0x01;
        p.LfoWave = Math.Clamp(vced[142] & 0x07, 0, 5);
        p.PitchModSensitivity = vced[143] & 0x07;
        p.Transpose = Math.Clamp(vced[144] & 0x7F, 0, 48);
        p.Name = DecodeAsciiName(vced.Slice(145, 10));
        return p;
    }

    public static byte[] SerializeVcedVoice(Dx7Patch p)
    {
        var vced = new byte[VcedPayloadSize];
        for (int op = 0; op < 6; op++)
        {
            int o = op * 21;
            var src = p.Operators[op];
            vced[o + 0] = (byte)Math.Clamp(src.EgRate1, 0, 99);
            vced[o + 1] = (byte)Math.Clamp(src.EgRate2, 0, 99);
            vced[o + 2] = (byte)Math.Clamp(src.EgRate3, 0, 99);
            vced[o + 3] = (byte)Math.Clamp(src.EgRate4, 0, 99);
            vced[o + 4] = (byte)Math.Clamp(src.EgLevel1, 0, 99);
            vced[o + 5] = (byte)Math.Clamp(src.EgLevel2, 0, 99);
            vced[o + 6] = (byte)Math.Clamp(src.EgLevel3, 0, 99);
            vced[o + 7] = (byte)Math.Clamp(src.EgLevel4, 0, 99);
            vced[o + 8] = (byte)Math.Clamp(src.KbdLevSclBrkPt, 0, 99);
            vced[o + 9] = (byte)Math.Clamp(src.KbdLevSclLftDepth, 0, 99);
            vced[o + 10] = (byte)Math.Clamp(src.KbdLevSclRhtDepth, 0, 99);
            vced[o + 11] = (byte)(src.KbdLevSclLftCurve & 0x03);
            vced[o + 12] = (byte)(src.KbdLevSclRhtCurve & 0x03);
            vced[o + 13] = (byte)(src.KbdRateScaling & 0x07);
            vced[o + 14] = (byte)(src.AmpModSensitivity & 0x03);
            vced[o + 15] = (byte)(src.KeyVelocitySensitivity & 0x07);
            vced[o + 16] = (byte)Math.Clamp(src.OutputLevel, 0, 99);
            vced[o + 17] = (byte)(src.OscMode & 0x01);
            vced[o + 18] = (byte)(src.FreqCoarse & 0x1F);
            vced[o + 19] = (byte)Math.Clamp(src.FreqFine, 0, 99);
            vced[o + 20] = (byte)Math.Clamp(src.Detune, 0, 14);
        }

        vced[126] = (byte)Math.Clamp(p.PitchEgRate1, 0, 99);
        vced[127] = (byte)Math.Clamp(p.PitchEgRate2, 0, 99);
        vced[128] = (byte)Math.Clamp(p.PitchEgRate3, 0, 99);
        vced[129] = (byte)Math.Clamp(p.PitchEgRate4, 0, 99);
        vced[130] = (byte)Math.Clamp(p.PitchEgLevel1, 0, 99);
        vced[131] = (byte)Math.Clamp(p.PitchEgLevel2, 0, 99);
        vced[132] = (byte)Math.Clamp(p.PitchEgLevel3, 0, 99);
        vced[133] = (byte)Math.Clamp(p.PitchEgLevel4, 0, 99);
        vced[134] = (byte)(p.Algorithm & 0x1F);
        vced[135] = (byte)(p.Feedback & 0x07);
        vced[136] = (byte)(p.OscKeySync & 0x01);
        vced[137] = (byte)Math.Clamp(p.LfoSpeed, 0, 99);
        vced[138] = (byte)Math.Clamp(p.LfoDelay, 0, 99);
        vced[139] = (byte)Math.Clamp(p.LfoPitchModDepth, 0, 99);
        vced[140] = (byte)Math.Clamp(p.LfoAmpModDepth, 0, 99);
        vced[141] = (byte)(p.LfoSync & 0x01);
        vced[142] = (byte)Math.Clamp(p.LfoWave, 0, 5);
        vced[143] = (byte)(p.PitchModSensitivity & 0x07);
        vced[144] = (byte)Math.Clamp(p.Transpose, 0, 48);
        EncodeAsciiName(p.Name, vced.AsSpan(145, 10));
        return vced;
    }

    private static int FindVmemPayloadOffset(byte[] data)
    {
        for (int i = 0; i <= data.Length - 6; i++)
        {
            if (data[i] == 0xF0 && data[i + 1] == 0x43 && (data[i + 2] & 0xF0) == 0x00 &&
                data[i + 3] == 0x09 && data[i + 4] == 0x20 && data[i + 5] == 0x00)
            {
                return i + 6;
            }
        }
        return -1;
    }

    private static int FindVcedPayloadOffset(byte[] data)
    {
        for (int i = 0; i <= data.Length - 6; i++)
        {
            if (data[i] == 0xF0 && data[i + 1] == 0x43 && (data[i + 2] & 0xF0) == 0x00 &&
                data[i + 3] == 0x00 && data[i + 4] == 0x01 && data[i + 5] == 0x1B)
            {
                return i + 6;
            }
        }
        return -1;
    }

    private static string DecodeAsciiName(ReadOnlySpan<byte> bytes)
    {
        var sb = new StringBuilder(10);
        for (int i = 0; i < bytes.Length; i++)
        {
            byte b = (byte)(bytes[i] & 0x7F);
            sb.Append(b >= 32 && b <= 126 ? (char)b : ' ');
        }
        string trimmed = sb.ToString().Trim();
        return trimmed.Length > 0 ? trimmed : "UNNAMED";
    }

    private static void EncodeAsciiName(string name, Span<byte> dest)
    {
        string src = (name ?? string.Empty).PadRight(10)[..10];
        for (int i = 0; i < 10; i++)
        {
            char c = src[i];
            dest[i] = (byte)(c >= 32 && c <= 126 ? c : ' ');
        }
    }
}
