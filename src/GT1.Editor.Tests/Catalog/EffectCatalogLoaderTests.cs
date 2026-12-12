using Xunit;
using GT1.Editor.Effects.Catalog;

namespace GT1.Editor.Tests.Catalog;

public sealed class EffectCatalogLoaderTests
{
    private readonly EffectCatalogLoader _loader = new();

    private static string FixturePath => Path.Combine(
        AppContext.BaseDirectory, "Fixtures", "gt1-catalog.v0.1.json");

    [Fact]
    public void LoadsCurrentCatalogAndRetainsPartialStatus()
    {
        var result = _loader.Load(File.ReadAllText(FixturePath));

        Assert.Equal("0.1.0", result.SchemaVersion);
        Assert.Equal("BOSS / Roland", result.Manufacturer);
        Assert.Equal("GT-1", result.Model);
        Assert.Equal("partial", result.Status);
        Assert.Equal(14, result.BlockFamilies.Count);
        Assert.Equal(35, result.Effects.Count);
        Assert.Contains(result.Warnings, warning => warning.Contains("not production-complete", StringComparison.Ordinal));
        Assert.Contains(result.Effects, effect => effect.DisplayName == "PREAMP" &&
            effect.EvidenceStatus == "partially-transcribed");
    }


    [Fact]
    public void LoadsParameterUnitsPagesEnumSourcesAndConditions()
    {
        var result = _loader.Load(File.ReadAllText(FixturePath));

        var compressor = Assert.Single(result.Effects, effect => effect.DisplayName == "COMP");
        var compressorType = Assert.Single(compressor.Parameters, parameter => parameter.DisplayName == "TYPE");
        Assert.Equal("documented", compressorType.EvidenceStatus);
        Assert.Equal("COMPRESSOR TYPE table; display order only; internal numeric IDs unverified", compressorType.EnumSource);
        Assert.Equal(6, compressorType.SourcePage);

        var graphicEq = Assert.Single(result.Effects, effect => effect.DisplayName == "GEQ");
        var band = Assert.Single(graphicEq.Parameters, parameter => parameter.DisplayName == "100Hz");
        Assert.Equal("dB", band.Unit);
        Assert.Equal(-20m, band.Minimum);
        Assert.Equal(20m, band.Maximum);
        Assert.Equal(7, band.SourcePage);

        var toneModify = Assert.Single(result.Effects, effect => effect.DisplayName == "TONE MOD");
        var resonance = Assert.Single(toneModify.Parameters, parameter => parameter.DisplayName == "RESONANCE");
        Assert.Equal("TYPE = RESO 1, RESO 2 or RESO 3", resonance.AvailabilityCondition);

        var chorus = Assert.Single(result.Effects, effect => effect.DisplayName == "CHORUS");
        var rate = Assert.Single(chorus.Parameters, parameter => parameter.DisplayName == "RATE");
        Assert.Equal("MASTER BPM", rate.SyncMode);
    }


    [Fact]
    public void LoadsDelayReverbAndControllerDependentParameterMetadata()
    {
        var result = _loader.Load(File.ReadAllText(FixturePath));

        var delay = Assert.Single(result.Effects, effect => effect.DisplayName == "DELAY");
        var delayType = Assert.Single(delay.Parameters, parameter => parameter.DisplayName == "TYPE");
        Assert.Equal(7, delayType.AllowedValues!.Count);
        var delayTime = Assert.Single(delay.Parameters, parameter => parameter.DisplayName == "TIME");
        Assert.Equal("MASTER BPM", delayTime.SyncMode);
        var panTap = Assert.Single(delay.Parameters, parameter => parameter.DisplayName == "TAP TIME");
        Assert.Equal("TYPE = PAN", panTap.AvailabilityCondition);

        var reverb = Assert.Single(result.Effects, effect => effect.DisplayName == "REVERB");
        var spring = Assert.Single(reverb.Parameters, parameter => parameter.DisplayName == "SPRING");
        Assert.Equal("TYPE = SPRING", spring.AvailabilityCondition);

        var reverbDelayTime = Assert.Single(reverb.Parameters, parameter => parameter.DisplayName == "DELAY TIME");
        Assert.Equal("TYPE = DELAY", reverbDelayTime.AvailabilityCondition);
        Assert.Equal(new[] { "reverb_dd_delaytime", "reverb_dd_delaytime_h", "reverb_dd_delaytime_l" }, reverbDelayTime.TslKeys);
        Assert.NotNull(reverbDelayTime.TslKeyEncoding);

        var pedalFx = Assert.Single(result.Effects, effect => effect.DisplayName == "PEDAL FX");
        var bendPitch = Assert.Single(pedalFx.Parameters, parameter => parameter.DisplayName == "PITCH (PEDAL BEND)");
        Assert.Equal("TYPE = PEDAL BND", bendPitch.AvailabilityCondition);
    }


    [Fact]
    public void LoadsObservedTslKeyBindingsWithoutTreatingThemAsDecodedValues()
    {
        var result = _loader.Load(File.ReadAllText(FixturePath));

        var compressor = Assert.Single(result.Effects, effect => effect.DisplayName == "COMPRESSOR DEDICATED");
        var type = Assert.Single(compressor.Parameters, parameter => parameter.DisplayName == "TYPE");
        Assert.Equal(new[] { "comp_type" }, type.TslKeys);

        var fxCompressor = Assert.Single(result.Effects, effect => effect.DisplayName == "COMP");
        var fxSustain = Assert.Single(fxCompressor.Parameters, parameter => parameter.DisplayName == "SUSTAIN");
        Assert.Equal(new[] { "fx1_adv_comp_sustain", "fx2_adv_comp_sustain" }, fxSustain.TslKeys);

        var preamp = Assert.Single(result.Effects, effect => effect.DisplayName == "PREAMP");
        var gain = Assert.Single(preamp.Parameters, parameter => parameter.DisplayName == "GAIN");
        Assert.Equal(new[] { "preamp_a_gain", "preamp_b_gain" }, gain.TslKeys);

        var chorus = Assert.Single(result.Effects, effect => effect.DisplayName == "CHORUS DEDICATED");
        var mode = Assert.Single(chorus.Parameters, parameter => parameter.DisplayName == "MODE");
        Assert.Equal(new[] { "chorus_mode" }, mode.TslKeys);

        var delay = Assert.Single(result.Effects, effect => effect.DisplayName == "DELAY");
        var delayTime = Assert.Single(delay.Parameters, parameter => parameter.DisplayName == "TIME");
        Assert.Equal(new[] { "delay_delay_time", "delay_delay_time_h", "delay_delay_time_l" }, delayTime.TslKeys);
        Assert.Equal("base = high * 128 + low (observed exact match in 201/201 patches across three LiveSets)", delayTime.TslKeyEncoding);

        var master = Assert.Single(result.Effects, effect => effect.DisplayName == "MASTER SETTING");
        var bpm = Assert.Single(master.Parameters, parameter => parameter.DisplayName == "BPM");
        Assert.Equal(new[] { "master_bpm", "master_bpm_h", "master_bpm_l" }, bpm.TslKeys);
        Assert.NotNull(bpm.TslKeyEncoding);

        var pedalFx = Assert.Single(result.Effects, effect => effect.DisplayName == "PEDAL FX");
        var wahPosition = Assert.Single(pedalFx.Parameters, parameter => parameter.DisplayName == "PDL POS");
        Assert.Equal(new[] { "pedal_fx_wah_position" }, wahPosition.TslKeys);

        var sendReturn = Assert.Single(result.Effects, effect => effect.DisplayName == "SEND/RETURN");
        var sendMode = Assert.Single(sendReturn.Parameters, parameter => parameter.DisplayName == "MODE");
        Assert.Equal("unverified", sendMode.EvidenceStatus);
        Assert.Equal(new[] { "send_return_mode" }, sendMode.TslKeys);
    }


    [Fact]
    public void EveryDeclaredTslKeyExistsInTheObservedKeyInventory()
    {
        var catalog = _loader.Load(File.ReadAllText(FixturePath));
        var auditPath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "gt1-tsl-key-audit.v0.1.json");
        using var audit = System.Text.Json.JsonDocument.Parse(File.ReadAllText(auditPath));
        var observed = audit.RootElement.GetProperty("keys").EnumerateArray()
            .Select(item => item.GetProperty("key").GetString())
            .Where(key => !string.IsNullOrWhiteSpace(key))
            .ToHashSet(StringComparer.Ordinal);
        var missing = catalog.Effects
            .SelectMany(effect => effect.Parameters.SelectMany(parameter =>
                (parameter.TslKeys ?? Array.Empty<string>()).Select(key => $"{effect.DisplayName}.{parameter.DisplayName}: {key}")))
            .Where(binding => !observed.Contains(binding.Split(": ", 2)[1]))
            .ToArray();

        Assert.Empty(missing);
    }


    [Fact]
    public void CompositeTslHighLowFieldsMatchTheObservedFourteenBitFormula()
    {
        var auditPath = Path.Combine(AppContext.BaseDirectory, "Fixtures", "gt1-tsl-key-audit.v0.1.json");
        using var audit = System.Text.Json.JsonDocument.Parse(File.ReadAllText(auditPath));
        var composite = audit.RootElement.GetProperty("compositeFieldEncodings");

        Assert.Equal(40, composite.GetProperty("tripletCount").GetInt32());
        Assert.True(composite.GetProperty("allTripletsMatch").GetBoolean());
        foreach (var triplet in composite.GetProperty("triplets").EnumerateArray())
        {
            Assert.Equal(
                triplet.GetProperty("samples").GetInt32(),
                triplet.GetProperty("matches").GetInt32());
            Assert.Equal(0, triplet.GetProperty("mismatches").GetInt32());
        }
    }

    [Fact]
    public void RejectsDuplicateEffectIdentifiers()
    {
        const string json = """
        {
          "schemaVersion":"0.1","product":{"manufacturer":"BOSS","model":"GT-1"},
          "status":"partial",
          "blockFamilies":[{"id":"FX1","label":"FX1","kind":"multi","status":"documented"}],
          "effects":[
            {"name":"A-B","blocks":["FX1"],"status":"family-listed","parameters":[]},
            {"name":"A B","blocks":["FX1"],"status":"family-listed","parameters":[]}
          ]
        }
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }

    [Fact]
    public void RejectsUnknownBlockReference()
    {
        const string json = """
        {
          "schemaVersion":"0.1","product":{"manufacturer":"BOSS","model":"GT-1"},
          "status":"partial",
          "blockFamilies":[{"id":"FX1","label":"FX1","kind":"multi","status":"documented"}],
          "effects":[{"name":"COMP","blocks":["FX9"],"status":"family-listed","parameters":[]}]
        }
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }

    [Fact]
    public void RejectsInvertedParameterRange()
    {
        const string json = """
        {
          "schemaVersion":"0.1","product":{"manufacturer":"BOSS","model":"GT-1"},
          "status":"partial",
          "blockFamilies":[{"id":"FX1","label":"FX1","kind":"multi","status":"documented"}],
          "effects":[{"name":"COMP","blocks":["FX1"],"status":"partially-transcribed",
            "parameters":[{"name":"LEVEL","type":"integer","min":100,"max":0,"status":"documented"}]}]
        }
        """;

        Assert.Throws<InvalidDataException>(() => _loader.Load(json));
    }

    [Fact]
    public void RejectsMalformedJson()
    {
        Assert.ThrowsAny<System.Text.Json.JsonException>(() => _loader.Load("{ invalid"));
    }

    [Fact]
    public void LoadsExplicitPedalColorCategoriesFromEffectMetadata()
    {
        var result = _loader.Load(File.ReadAllText(FixturePath));

        Assert.Equal("phaser", Assert.Single(result.Effects, effect => effect.DisplayName == "PHASER").CategoryKey);
        Assert.Equal("flanger", Assert.Single(result.Effects, effect => effect.DisplayName == "FLANGER").CategoryKey);
        Assert.Equal("modulation", Assert.Single(result.Effects, effect => effect.DisplayName == "CHORUS").CategoryKey);
        Assert.Equal("delay", Assert.Single(result.Effects, effect => effect.DisplayName == "DELAY").CategoryKey);
        Assert.Equal("drive-distortion", Assert.Single(result.Effects, effect => effect.DisplayName == "OD/DS").CategoryKey);
        Assert.Null(Assert.Single(result.Effects, effect => effect.DisplayName == "REVERB").CategoryKey);
    }
}
