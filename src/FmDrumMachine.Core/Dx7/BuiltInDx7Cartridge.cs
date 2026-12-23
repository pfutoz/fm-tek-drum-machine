namespace FmDrumMachine.Core.Dx7;

/// <summary>
/// Built-in 32-voice authentic Yamaha DX7 cartridge crafted specifically for
/// futuristic techno, FM drums, metallic percussion, FM bass, and classic DX7 tones.
/// Every patch is a genuine 155-byte DX7 voice compatible with Dexed and hardware DX7.
/// </summary>
public static class BuiltInDx7Cartridge
{
    public static Dx7Cartridge Create()
    {
        var cart = new Dx7Cartridge
        {
            Name = "FM-TEK Factory DX7 (32)"
        };

        // 01-04: Kicks
        cart.Patches.Add(BuildKick("CYBER KICK", algo: 4, fb: 5, pitchPeak: 82, pitchRate: 76, op1Decay: 44, modLevel: 76, modCoarse: 1, modFine: 50, modDecay: 72));
        cart.Patches.Add(BuildKick("DX SUB BD ", algo: 0, fb: 3, pitchPeak: 78, pitchRate: 72, op1Decay: 38, modLevel: 68, modCoarse: 1, modFine: 0, modDecay: 78));
        cart.Patches.Add(BuildKick("909 FM BD ", algo: 4, fb: 4, pitchPeak: 74, pitchRate: 78, op1Decay: 48, modLevel: 72, modCoarse: 2, modFine: 0, modDecay: 82));
        cart.Patches.Add(BuildKick("METAL KICK", algo: 15, fb: 7, pitchPeak: 86, pitchRate: 70, op1Decay: 40, modLevel: 86, modCoarse: 1, modFine: 37, modDecay: 64));

        // 05-09: Snares & Claps
        cart.Patches.Add(BuildSnare("PLASMA SD ", fb: 7, bodyCoarse: 2, noiseCoarse: 11, noiseFine: 47, decay: 58, bodyLevel: 94, noiseLevel: 92));
        cart.Patches.Add(BuildSnare("DX SNAP SD", fb: 7, bodyCoarse: 3, noiseCoarse: 14, noiseFine: 23, decay: 64, bodyLevel: 90, noiseLevel: 90));
        cart.Patches.Add(BuildSnare("NEURO RIM ", fb: 6, bodyCoarse: 4, noiseCoarse: 9, noiseFine: 61, decay: 72, bodyLevel: 96, noiseLevel: 82));
        cart.Patches.Add(BuildClap("CYBER CLAP", fb: 7, coarse: 13, fine: 71, decay: 56));
        cart.Patches.Add(BuildClap("NOISE CLAP", fb: 7, coarse: 17, fine: 33, decay: 50));

        // 10-13: Hi-Hats & Cymbals (using DX7 Fixed Hz + Feedback 7 metallic noise!)
        cart.Patches.Add(BuildHat("TITAN CH  ", fb: 7, fixedCoarse: 3, decay: 78, op5Level: 94, op6Level: 97));
        cart.Patches.Add(BuildHat("LASER CH  ", fb: 7, fixedCoarse: 3, decay: 72, op5Level: 96, op6Level: 99));
        cart.Patches.Add(BuildHat("CYBER OH  ", fb: 7, fixedCoarse: 3, decay: 46, op5Level: 93, op6Level: 96));
        cart.Patches.Add(BuildHat("METAL RIDE", fb: 6, fixedCoarse: 2, decay: 38, op5Level: 88, op6Level: 94));

        // 14-18: Toms & FM Bass-Perc
        cart.Patches.Add(BuildTom("RUMBLE TOM", pitchPeak: 66, pitchRate: 70, decay: 48, modCoarse: 1, modFine: 50, modLevel: 76, fb: 4));
        cart.Patches.Add(BuildTom("ACID SUB  ", pitchPeak: 62, pitchRate: 76, decay: 52, modCoarse: 2, modFine: 0, modLevel: 84, fb: 5));
        cart.Patches.Add(BuildTom("DX LOW TOM", pitchPeak: 70, pitchRate: 68, decay: 46, modCoarse: 1, modFine: 41, modLevel: 72, fb: 3));
        cart.Patches.Add(BuildTom("DX HI TOM ", pitchPeak: 68, pitchRate: 72, decay: 54, modCoarse: 2, modFine: 50, modLevel: 78, fb: 4));
        cart.Patches.Add(BuildFmBass("SLAP FM BS", fb: 6, modLevel: 88, modDecay: 64, carDecay: 48));

        // 19-32: Rims, Bells, Sci-Fi FM Percs & Iconic DX7 Sounds
        cart.Patches.Add(BuildPerc("QUANTUM RM", algo: 4, fb: 6, c1: 2, f1: 0, c2: 5, f2: 75, m2: 88, decay: 78, pPeak: 64));
        cart.Patches.Add(BuildPerc("GLASS RIM ", algo: 4, fb: 4, c1: 3, f1: 0, c2: 7, f2: 14, m2: 82, decay: 68, pPeak: 54));
        cart.Patches.Add(BuildBell("CYBER BELL", c1: 1, c2: 3, f2: 50, c3: 1, c4: 7, f4: 14, fb: 5, decay: 46));
        cart.Patches.Add(BuildBell("TUBULAR BL", c1: 1, c2: 3, f2: 50, c3: 2, c4: 5, f4: 27, fb: 3, decay: 34));
        cart.Patches.Add(BuildBell("GAMELAN FM", c1: 1, c2: 2, f2: 75, c3: 1, c4: 4, f4: 23, fb: 6, decay: 40));
        cart.Patches.Add(BuildPerc("HYPER ZAP ", algo: 2, fb: 6, c1: 1, f1: 0, c2: 3, f2: 14, m2: 92, decay: 60, pPeak: 88));
        cart.Patches.Add(BuildPerc("ALIEN BEEP", algo: 15, fb: 6, c1: 2, f1: 0, c2: 4, f2: 23, m2: 90, decay: 58, pPeak: 72));
        cart.Patches.Add(BuildPerc("LASER SWP ", algo: 4, fb: 5, c1: 1, f1: 0, c2: 2, f2: 0, m2: 86, decay: 56, pPeak: 94));
        cart.Patches.Add(BuildChordStab("TECHNO STB", fb: 5, decay: 50));
        cart.Patches.Add(BuildPerc("GLITCH PRC", algo: 12, fb: 7, c1: 3, f1: 17, c2: 7, f2: 83, m2: 96, decay: 72, pPeak: 78));
        cart.Patches.Add(BuildBell("SONAR PING", c1: 2, c2: 4, f2: 82, c3: 2, c4: 6, f4: 18, fb: 2, decay: 42));
        cart.Patches.Add(BuildPerc("ANVIL CLNG", algo: 15, fb: 7, c1: 1, f1: 0, c2: 2, f2: 41, m2: 98, decay: 44, pPeak: 52));
        cart.Patches.Add(BuildEPiano("DX E.PIANO"));
        cart.Patches.Add(BuildFmBass("LATELY BS ", fb: 5, modLevel: 84, modDecay: 60, carDecay: 44));

        return cart;
    }

    private static Dx7Patch BuildKick(string name, int algo, int fb, int pitchPeak, int pitchRate, int op1Decay, int modLevel, int modCoarse, int modFine, int modDecay)
    {
        var p = new Dx7Patch
        {
            Name = name,
            Algorithm = algo,
            Feedback = fb,
            OscKeySync = 1,
            PitchEgRate1 = 99,
            PitchEgRate2 = pitchRate,
            PitchEgRate3 = 68,
            PitchEgRate4 = 99,
            PitchEgLevel1 = pitchPeak,
            PitchEgLevel2 = 50,
            PitchEgLevel3 = 50,
            PitchEgLevel4 = 50
        };

        // OP1: Sub Carrier
        var op1 = p.GetOp(1);
        op1.OutputLevel = 99;
        op1.FreqCoarse = 1;
        op1.EgRate1 = 99; op1.EgLevel1 = 99;
        op1.EgRate2 = op1Decay; op1.EgLevel2 = 0;
        op1.EgRate3 = 45; op1.EgLevel3 = 0;
        op1.EgRate4 = 60; op1.EgLevel4 = 0;

        // OP2: Punch Modulator
        var op2 = p.GetOp(2);
        op2.OutputLevel = modLevel;
        op2.FreqCoarse = modCoarse;
        op2.FreqFine = modFine;
        op2.EgRate1 = 99; op2.EgLevel1 = 99;
        op2.EgRate2 = modDecay; op2.EgLevel2 = 0;
        op2.EgRate3 = 70; op2.EgLevel3 = 0;
        op2.EgRate4 = 80; op2.EgLevel4 = 0;

        // OP5/OP6: Transient Click stack
        var op5 = p.GetOp(5);
        op5.OutputLevel = 76;
        op5.FreqCoarse = 3;
        op5.EgRate1 = 99; op5.EgLevel1 = 99;
        op5.EgRate2 = 90; op5.EgLevel2 = 0;
        op5.EgRate3 = 90; op5.EgLevel3 = 0;
        op5.EgRate4 = 90; op5.EgLevel4 = 0;

        var op6 = p.GetOp(6);
        op6.OutputLevel = 84;
        op6.FreqCoarse = 7;
        op6.FreqFine = 41;
        op6.EgRate1 = 99; op6.EgLevel1 = 99;
        op6.EgRate2 = 92; op6.EgLevel2 = 0;
        op6.EgRate3 = 92; op6.EgLevel3 = 0;
        op6.EgRate4 = 92; op6.EgLevel4 = 0;

        return p;
    }

    private static Dx7Patch BuildSnare(string name, int fb, int bodyCoarse, int noiseCoarse, int noiseFine, int decay, int bodyLevel, int noiseLevel)
    {
        // Algorithm 5 (index 4): [6↺->5] (metallic snare wire noise) + [4->3] + [2->1] (punchy tonal body)
        var p = new Dx7Patch
        {
            Name = name,
            Algorithm = 4,
            Feedback = fb,
            OscKeySync = 1,
            PitchEgRate1 = 99, PitchEgRate2 = 82, PitchEgRate3 = 75, PitchEgRate4 = 99,
            PitchEgLevel1 = 68, PitchEgLevel2 = 50, PitchEgLevel3 = 50, PitchEgLevel4 = 50
        };

        // OP1/OP2: Tonal FM body
        var op1 = p.GetOp(1);
        op1.OutputLevel = bodyLevel;
        op1.FreqCoarse = bodyCoarse;
        op1.EgRate1 = 99; op1.EgLevel1 = 99;
        op1.EgRate2 = decay + 10; op1.EgLevel2 = 0;
        op1.EgRate3 = decay; op1.EgLevel3 = 0;
        op1.EgRate4 = 72; op1.EgLevel4 = 0;

        var op2 = p.GetOp(2);
        op2.OutputLevel = 84;
        op2.FreqCoarse = bodyCoarse * 2 + 1;
        op2.FreqFine = 41;
        op2.EgRate1 = 99; op2.EgLevel1 = 99;
        op2.EgRate2 = decay + 16; op2.EgLevel2 = 0;
        op2.EgRate3 = 75; op2.EgLevel3 = 0;
        op2.EgRate4 = 80; op2.EgLevel4 = 0;

        // OP5/OP6: High-feedback FM snare wire noise
        var op5 = p.GetOp(5);
        op5.OutputLevel = noiseLevel;
        op5.OscMode = 1; // Fixed Hz
        op5.FreqCoarse = 2; // ~100-999 Hz
        op5.FreqFine = noiseFine;
        op5.EgRate1 = 99; op5.EgLevel1 = 99;
        op5.EgRate2 = decay; op5.EgLevel2 = 0;
        op5.EgRate3 = decay; op5.EgLevel3 = 0;
        op5.EgRate4 = 68; op5.EgLevel4 = 0;

        var op6 = p.GetOp(6);
        op6.OutputLevel = 99;
        op6.OscMode = 1;
        op6.FreqCoarse = 3; // ~1k-9.9kHz
        op6.FreqFine = (noiseCoarse * 7) % 99;
        op6.EgRate1 = 99; op6.EgLevel1 = 99;
        op6.EgRate2 = decay - 4; op6.EgLevel2 = 0;
        op6.EgRate3 = decay; op6.EgLevel3 = 0;
        op6.EgRate4 = 68; op6.EgLevel4 = 0;

        return p;
    }

    private static Dx7Patch BuildClap(string name, int fb, int coarse, int fine, int decay)
    {
        // Algorithm 13 (index 12): [4+5+6↺->3] + [2->1]
        var p = new Dx7Patch { Name = name, Algorithm = 12, Feedback = fb, OscKeySync = 1 };

        var op3 = p.GetOp(3);
        op3.OutputLevel = 96;
        op3.OscMode = 1;
        op3.FreqCoarse = 2;
        op3.FreqFine = fine;
        op3.EgRate1 = 99; op3.EgLevel1 = 99;
        op3.EgRate2 = 88; op3.EgLevel2 = 72;
        op3.EgRate3 = decay; op3.EgLevel3 = 0;
        op3.EgRate4 = 64; op3.EgLevel4 = 0;

        var op4 = p.GetOp(4);
        op4.OutputLevel = 92;
        op4.OscMode = 1;
        op4.FreqCoarse = 3;
        op4.FreqFine = (fine + 27) % 99;
        op4.EgRate1 = 99; op4.EgLevel1 = 99;
        op4.EgRate2 = decay + 4; op4.EgLevel2 = 0;
        op4.EgRate3 = decay; op4.EgLevel3 = 0;
        op4.EgRate4 = 68; op4.EgLevel4 = 0;

        var op6 = p.GetOp(6);
        op6.OutputLevel = 99;
        op6.OscMode = 1;
        op6.FreqCoarse = 3;
        op6.FreqFine = (coarse * 5) % 99;
        op6.EgRate1 = 99; op6.EgLevel1 = 99;
        op6.EgRate2 = decay; op6.EgLevel2 = 0;
        op6.EgRate3 = decay; op6.EgLevel3 = 0;
        op6.EgRate4 = 68; op6.EgLevel4 = 0;

        return p;
    }

    private static Dx7Patch BuildHat(string name, int fb, int fixedCoarse, int decay, int op5Level, int op6Level)
    {
        // Algorithm 5 (index 4): 3 parallel 2-op metallic FM stacks in Fixed Hz mode!
        var p = new Dx7Patch { Name = name, Algorithm = 4, Feedback = fb, OscKeySync = 0 };

        void SetPair(int car, int mod, int cFine, int mFine, int cLvl, int mLvl)
        {
            var c = p.GetOp(car);
            c.OutputLevel = cLvl;
            c.OscMode = 1;
            c.FreqCoarse = fixedCoarse;
            c.FreqFine = cFine;
            c.EgRate1 = 99; c.EgLevel1 = 99;
            c.EgRate2 = decay; c.EgLevel2 = 0;
            c.EgRate3 = decay; c.EgLevel3 = 0;
            c.EgRate4 = Math.Min(99, decay + 12); c.EgLevel4 = 0;

            var m = p.GetOp(mod);
            m.OutputLevel = mLvl;
            m.OscMode = 1;
            m.FreqCoarse = fixedCoarse;
            m.FreqFine = mFine;
            m.EgRate1 = 99; m.EgLevel1 = 99;
            m.EgRate2 = Math.Max(30, decay - 4); m.EgLevel2 = 0;
            m.EgRate3 = decay; m.EgLevel3 = 0;
            m.EgRate4 = Math.Min(99, decay + 10); m.EgLevel4 = 0;
        }

        SetPair(5, 6, 47, 83, op5Level, op6Level);
        SetPair(3, 4, 62, 91, op5Level - 4, op6Level - 2);
        SetPair(1, 2, 74, 29, op5Level - 6, op6Level - 4);
        return p;
    }

    private static Dx7Patch BuildTom(string name, int pitchPeak, int pitchRate, int decay, int modCoarse, int modFine, int modLevel, int fb)
    {
        var p = new Dx7Patch
        {
            Name = name,
            Algorithm = 4,
            Feedback = fb,
            OscKeySync = 1,
            PitchEgRate1 = 99, PitchEgRate2 = pitchRate, PitchEgRate3 = 65, PitchEgRate4 = 99,
            PitchEgLevel1 = pitchPeak, PitchEgLevel2 = 50, PitchEgLevel3 = 50, PitchEgLevel4 = 50
        };

        var op1 = p.GetOp(1);
        op1.OutputLevel = 98;
        op1.FreqCoarse = 1;
        op1.EgRate1 = 99; op1.EgLevel1 = 99;
        op1.EgRate2 = decay; op1.EgLevel2 = 0;
        op1.EgRate3 = decay; op1.EgLevel3 = 0;
        op1.EgRate4 = 64; op1.EgLevel4 = 0;

        var op2 = p.GetOp(2);
        op2.OutputLevel = modLevel;
        op2.FreqCoarse = modCoarse;
        op2.FreqFine = modFine;
        op2.EgRate1 = 99; op2.EgLevel1 = 99;
        op2.EgRate2 = decay + 12; op2.EgLevel2 = 0;
        op2.EgRate3 = 60; op2.EgLevel3 = 0;
        op2.EgRate4 = 72; op2.EgLevel4 = 0;

        return p;
    }

    private static Dx7Patch BuildBell(string name, int c1, int c2, int f2, int c3, int c4, int f4, int fb, int decay)
    {
        var p = new Dx7Patch { Name = name, Algorithm = 4, Feedback = fb, OscKeySync = 1 };

        var op1 = p.GetOp(1);
        op1.OutputLevel = 95; op1.FreqCoarse = c1;
        op1.EgRate1 = 99; op1.EgLevel1 = 99; op1.EgRate2 = decay; op1.EgLevel2 = 0; op1.EgRate3 = decay; op1.EgLevel3 = 0; op1.EgRate4 = 55; op1.EgLevel4 = 0;

        var op2 = p.GetOp(2);
        op2.OutputLevel = 84; op2.FreqCoarse = c2; op2.FreqFine = f2;
        op2.EgRate1 = 99; op2.EgLevel1 = 99; op2.EgRate2 = decay + 8; op2.EgLevel2 = 0; op2.EgRate3 = decay; op2.EgLevel3 = 0; op2.EgRate4 = 60; op2.EgLevel4 = 0;

        var op3 = p.GetOp(3);
        op3.OutputLevel = 88; op3.FreqCoarse = c3; op3.Detune = 9;
        op3.EgRate1 = 99; op3.EgLevel1 = 99; op3.EgRate2 = decay + 4; op3.EgLevel2 = 0; op3.EgRate3 = decay; op3.EgLevel3 = 0; op3.EgRate4 = 55; op3.EgLevel4 = 0;

        var op4 = p.GetOp(4);
        op4.OutputLevel = 80; op4.FreqCoarse = c4; op4.FreqFine = f4;
        op4.EgRate1 = 99; op4.EgLevel1 = 99; op4.EgRate2 = decay + 12; op4.EgLevel2 = 0; op4.EgRate3 = decay; op4.EgLevel3 = 0; op4.EgRate4 = 60; op4.EgLevel4 = 0;

        return p;
    }

    private static Dx7Patch BuildPerc(string name, int algo, int fb, int c1, int f1, int c2, int f2, int m2, int decay, int pPeak)
    {
        var p = new Dx7Patch
        {
            Name = name,
            Algorithm = algo,
            Feedback = fb,
            OscKeySync = 1,
            PitchEgRate1 = 99, PitchEgRate2 = 76, PitchEgRate3 = 70, PitchEgRate4 = 99,
            PitchEgLevel1 = pPeak, PitchEgLevel2 = 50, PitchEgLevel3 = 50, PitchEgLevel4 = 50
        };

        var op1 = p.GetOp(1);
        op1.OutputLevel = 96; op1.FreqCoarse = c1; op1.FreqFine = f1;
        op1.EgRate1 = 99; op1.EgLevel1 = 99; op1.EgRate2 = decay; op1.EgLevel2 = 0; op1.EgRate3 = decay; op1.EgLevel3 = 0; op1.EgRate4 = 72; op1.EgLevel4 = 0;

        var op2 = p.GetOp(2);
        op2.OutputLevel = m2; op2.FreqCoarse = c2; op2.FreqFine = f2;
        op2.EgRate1 = 99; op2.EgLevel1 = 99; op2.EgRate2 = decay + 8; op2.EgLevel2 = 0; op2.EgRate3 = decay; op2.EgLevel3 = 0; op2.EgRate4 = 74; op2.EgLevel4 = 0;

        var op3 = p.GetOp(3);
        op3.OutputLevel = 84; op3.FreqCoarse = Math.Max(1, c1 + 1); op3.FreqFine = 23;
        op3.EgRate1 = 99; op3.EgLevel1 = 99; op3.EgRate2 = decay + 6; op3.EgLevel2 = 0; op3.EgRate3 = decay; op3.EgLevel3 = 0; op3.EgRate4 = 72; op3.EgLevel4 = 0;

        var op6 = p.GetOp(6);
        op6.OutputLevel = 86; op6.FreqCoarse = Math.Min(31, c2 + 2); op6.FreqFine = 61;
        op6.EgRate1 = 99; op6.EgLevel1 = 99; op6.EgRate2 = decay + 10; op6.EgLevel2 = 0; op6.EgRate3 = decay; op6.EgLevel3 = 0; op6.EgRate4 = 72; op6.EgLevel4 = 0;

        return p;
    }

    private static Dx7Patch BuildFmBass(string name, int fb, int modLevel, int modDecay, int carDecay)
    {
        var p = new Dx7Patch { Name = name, Algorithm = 15, Feedback = fb, OscKeySync = 1 };

        var op1 = p.GetOp(1);
        op1.OutputLevel = 99; op1.FreqCoarse = 1;
        op1.EgRate1 = 99; op1.EgLevel1 = 99; op1.EgRate2 = carDecay; op1.EgLevel2 = 65; op1.EgRate3 = 48; op1.EgLevel3 = 0; op1.EgRate4 = 68; op1.EgLevel4 = 0;

        var op2 = p.GetOp(2);
        op2.OutputLevel = modLevel; op2.FreqCoarse = 1;
        op2.EgRate1 = 99; op2.EgLevel1 = 99; op2.EgRate2 = modDecay; op2.EgLevel2 = 30; op2.EgRate3 = 52; op2.EgLevel3 = 0; op2.EgRate4 = 72; op2.EgLevel4 = 0;

        var op5 = p.GetOp(5);
        op5.OutputLevel = 78; op5.FreqCoarse = 2;
        op5.EgRate1 = 99; op5.EgLevel1 = 99; op5.EgRate2 = modDecay + 10; op5.EgLevel2 = 0; op5.EgRate3 = 60; op5.EgLevel3 = 0; op5.EgRate4 = 74; op5.EgLevel4 = 0;

        var op6 = p.GetOp(6);
        op6.OutputLevel = 82; op6.FreqCoarse = 4;
        op6.EgRate1 = 99; op6.EgLevel1 = 99; op6.EgRate2 = modDecay + 12; op6.EgLevel2 = 0; op6.EgRate3 = 60; op6.EgLevel3 = 0; op6.EgRate4 = 74; op6.EgLevel4 = 0;

        return p;
    }

    private static Dx7Patch BuildChordStab(string name, int fb, int decay)
    {
        // Algorithm 5: 3 carriers tuned to minor triad (1.0, 1.19, 1.50)
        var p = new Dx7Patch { Name = name, Algorithm = 4, Feedback = fb, OscKeySync = 1 };

        void Pair(int car, int mod, int cC, int cF, int mC, int mLvl)
        {
            var c = p.GetOp(car);
            c.OutputLevel = 92; c.FreqCoarse = cC; c.FreqFine = cF;
            c.EgRate1 = 99; c.EgLevel1 = 99; c.EgRate2 = decay; c.EgLevel2 = 0; c.EgRate3 = decay; c.EgLevel3 = 0; c.EgRate4 = 60; c.EgLevel4 = 0;

            var m = p.GetOp(mod);
            m.OutputLevel = mLvl; m.FreqCoarse = mC;
            m.EgRate1 = 99; m.EgLevel1 = 99; m.EgRate2 = decay + 14; m.EgLevel2 = 0; m.EgRate3 = decay; m.EgLevel3 = 0; m.EgRate4 = 65; m.EgLevel4 = 0;
        }

        Pair(1, 2, 1, 0, 2, 82);   // Root
        Pair(3, 4, 1, 19, 2, 78);  // Minor 3rd (~1.189)
        Pair(5, 6, 1, 50, 3, 80);  // Perfect 5th (1.50)
        return p;
    }

    private static Dx7Patch BuildEPiano(string name)
    {
        // Classic DX7 E.Piano 1 style (Algorithm 5: warm tine + body)
        var p = new Dx7Patch { Name = name, Algorithm = 4, Feedback = 6, OscKeySync = 0 };

        var op1 = p.GetOp(1);
        op1.OutputLevel = 98; op1.FreqCoarse = 1;
        op1.EgRate1 = 96; op1.EgLevel1 = 99; op1.EgRate2 = 28; op1.EgLevel2 = 70; op1.EgRate3 = 22; op1.EgLevel3 = 0; op1.EgRate4 = 58; op1.EgLevel4 = 0;

        var op2 = p.GetOp(2);
        op2.OutputLevel = 62; op2.FreqCoarse = 14;
        op2.EgRate1 = 99; op2.EgLevel1 = 99; op2.EgRate2 = 66; op2.EgLevel2 = 0; op2.EgRate3 = 60; op2.EgLevel3 = 0; op2.EgRate4 = 72; op2.EgLevel4 = 0;

        var op3 = p.GetOp(3);
        op3.OutputLevel = 92; op3.FreqCoarse = 1; op3.Detune = 9;
        op3.EgRate1 = 96; op3.EgLevel1 = 99; op3.EgRate2 = 26; op3.EgLevel2 = 65; op3.EgRate3 = 20; op3.EgLevel3 = 0; op3.EgRate4 = 58; op3.EgLevel4 = 0;

        var op4 = p.GetOp(4);
        op4.OutputLevel = 78; op4.FreqCoarse = 1;
        op4.EgRate1 = 96; op4.EgLevel1 = 99; op4.EgRate2 = 38; op4.EgLevel2 = 20; op4.EgRate3 = 30; op4.EgLevel3 = 0; op4.EgRate4 = 62; op4.EgLevel4 = 0;

        return p;
    }
}
