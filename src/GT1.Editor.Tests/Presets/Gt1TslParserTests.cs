using System.Text;
using System.Text.Json;
using GT1.Editor.Presets.Parsing;
using Xunit;

namespace GT1.Editor.Tests.Presets;

public sealed class Gt1TslParserTests
{
    private readonly Gt1TslParser _parser = new();

    [Fact]
    public void Parse_RecognizesSinglePatchLiveSetAndPreservesSource()
    {
        const string json = """
        {
          "device": "GT-1",
          "version": "1.0.0",
          "liveSetData": { "name": "Test LiveSet" },
          "patchList": [
            {
              "name": "Clean  ",
              "patchNo": "U01",
              "category": "STUDIO",
              "category2": "CLEAN",
              "params": {
                "patchname": "Clean",
                "chainParams": { "positionList": [1,2,3,4] },
                "reverb_on_off": 1,
                "reverb_type": 0,
                "ns1_on_off": 1,
                "fx1_on_off": 0,
                "chorus_on_off": 1,
                "comp_on_off": 1,
                "comp_type": 2,
                "delay_on_off": 1,
                "delay_type": 3,
                "od_ds_on_off": 1,
                "od_ds_type": 4,
                "send_return_on_off": 1,
                "level": 50
              }
            }
          ]
        }
        """;
        var bytes = Encoding.UTF8.GetBytes(json);

        var result = _parser.Parse(bytes);

        Assert.NotNull(result.TslMetadata);
        Assert.Equal("GT-1", result.TslMetadata.Device);
        Assert.Equal("Test LiveSet", result.TslMetadata.LiveSetName);
        var patch = Assert.Single(result.TslMetadata.Patches);
        Assert.Equal("Clean", patch.Name);
        Assert.Equal("U01", patch.PatchNumber);
        Assert.Equal("STUDIO", patch.Category);
        Assert.Equal(15, patch.ParameterFieldCount);
        Assert.Equal(4, patch.ChainPositionCount);
        Assert.Equal(new[]
        {
            "FX1",
            "Chorus",
            "Tipo 2 (mapeamento pendente)",
            "Analog",
            "Natural OD",
            "Noise Suppressor 1",
            "Send/Return",
            "Ambience"
        }, patch.ActiveEffects.Select(effect => effect.EffectName));
        Assert.False(result.Document.IsComplete);
        Assert.Empty(result.Document.Blocks);
        Assert.Equal(bytes, result.Document.SourceBytes.ToArray());
        Assert.Equal(bytes, result.Document.UnparsedRecords[0].Bytes.ToArray());
    }

    [Fact]
    public void Parse_MapsVerifiedFx1TypeIdsAndLeavesUnknownIdsExplicit()
    {
        const string json = """
        {
          "device": "GT-1",
          "patchList": [
            { "params": {
              "fx1_on_off": 1,
              "fx1_fx_type": 22
            } },
            { "params": {
              "fx1_on_off": 1,
              "fx1_fx_type": 23
            } }
          ]
        }
        """;

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));
        var patches = result.TslMetadata!.Patches;

        Assert.Equal("Sub Delay", Assert.Single(patches[0].ActiveEffects).EffectName);
        Assert.Equal("Tipo 23 (mapeamento pendente)", Assert.Single(patches[1].ActiveEffects).EffectName);
    }

    [Theory]
    [InlineData(0, "Compressor")]
    [InlineData(1, "Limiter")]
    [InlineData(2, "T.Wah")]
    [InlineData(3, "Graphic EQ")]
    [InlineData(4, "Parametric EQ")]
    [InlineData(5, "Tone Modify")]
    [InlineData(6, "Guitar Sim")]
    [InlineData(7, "Acoustic Sim")]
    [InlineData(8, "Slow Gear")]
    [InlineData(9, "Octave")]
    [InlineData(10, "Pitch Shifter")]
    [InlineData(11, "Harmonist")]
    [InlineData(12, "Overtone")]
    [InlineData(13, "Feedbacker")]
    [InlineData(14, "Acoustic Processor")]
    [InlineData(15, "Phaser")]
    [InlineData(16, "Flanger")]
    [InlineData(17, "Tremolo")]
    [InlineData(18, "Rotary")]
    [InlineData(19, "Uni-V")]
    [InlineData(20, "Vibrato")]
    [InlineData(21, "Chorus")]
    [InlineData(22, "Sub Delay")]
    public void Parse_MapsEveryCatalogVerifiedFx1TypeId(int typeId, string expectedName)
    {
        var json = $$"""
        {
          "device": "GT-1",
          "patchList": [
            { "params": {
              "fx1_on_off": 1,
              "fx1_fx_type": {{typeId}}
            } }
          ]
        }
        """;

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));

        var effect = Assert.Single(Assert.Single(result.TslMetadata!.Patches).ActiveEffects);
        Assert.Equal("FX1", effect.Module);
        Assert.Equal("Ligado", effect.ActivationState);
        Assert.Equal(typeId, effect.TypeValue);
        Assert.Equal(expectedName, effect.EffectName);
    }

    [Theory]
    [InlineData(0, "Compressor")]
    [InlineData(1, "Limiter")]
    [InlineData(2, "T.Wah")]
    [InlineData(3, "Graphic EQ")]
    [InlineData(4, "Parametric EQ")]
    [InlineData(5, "Tone Modify")]
    [InlineData(6, "Guitar Sim")]
    [InlineData(7, "Acoustic Sim")]
    [InlineData(8, "Slow Gear")]
    [InlineData(9, "Octave")]
    [InlineData(10, "Pitch Shifter")]
    [InlineData(11, "Harmonist")]
    [InlineData(12, "Overtone")]
    [InlineData(13, "Feedbacker")]
    [InlineData(14, "Acoustic Processor")]
    [InlineData(15, "Phaser")]
    [InlineData(16, "Flanger")]
    [InlineData(17, "Tremolo")]
    [InlineData(18, "Rotary")]
    [InlineData(19, "Uni-V")]
    [InlineData(20, "Vibrato")]
    [InlineData(21, "Chorus")]
    [InlineData(22, "Sub Delay")]
    public void Parse_MapsSharedFx2TypeIdsAndLeavesUnknownIdsExplicit(int typeId, string expectedName)
    {
        const string jsonTemplate = """
        {
          "device": "GT-1",
          "patchList": [
            { "params": {
              "fx2_on_off": 1,
              "fx2_fx_type": 0
            } }
          ]
        }
        """;
        var json = jsonTemplate.Replace("\"fx2_fx_type\": 0", $"\"fx2_fx_type\": {typeId}");

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));

        var effect = Assert.Single(Assert.Single(result.TslMetadata!.Patches).ActiveEffects);
        Assert.Equal("FX2", effect.Module);
        Assert.Equal("Ligado", effect.ActivationState);
        Assert.Equal(typeId, effect.TypeValue);
        Assert.Equal(expectedName, effect.EffectName);
    }


    [Theory]
    [InlineData(16, "BG Lead")]
    [InlineData(17, "BG Drive")]
    public void Parse_MapsObservedPreampAIds(int typeId, string expectedName)
    {
        const string jsonTemplate = """
        {
          "device": "GT-1",
          "patchList": [
            { "params": {
              "preamp_a_on_off": 1,
              "preamp_a_type": 0
            } }
          ]
        }
        """;
        var json = jsonTemplate.Replace("\"preamp_a_type\": 0", $"\"preamp_a_type\": {typeId}");

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));
        var effect = Assert.Single(Assert.Single(result.TslMetadata!.Patches).ActiveEffects);
        Assert.Equal("Preamp A", effect.Module);
        Assert.Equal(typeId, effect.TypeValue);
        Assert.Equal(expectedName, effect.EffectName);
    }

    [Theory]
    [InlineData(0, "Mono")]
    [InlineData(1, "Stereo 1")]
    [InlineData(2, "Stereo 2")]
    public void Parse_MapsDocumentedChorusModes(int mode, string expectedName)
    {
        const string jsonTemplate = """
        {
          "device": "GT-1",
          "patchList": [
            { "params": {
              "chorus_on_off": 1,
              "chorus_mode": 0
            } }
          ]
        }
        """;
        var json = jsonTemplate.Replace("\"chorus_mode\": 0", $"\"chorus_mode\": {mode}");

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));
        var effect = Assert.Single(Assert.Single(result.TslMetadata!.Patches).ActiveEffects);
        Assert.Equal("Chorus", effect.Module);
        Assert.Equal("Ligado", effect.ActivationState);
        Assert.Equal(mode, effect.TypeValue);
        Assert.Equal(expectedName, effect.EffectName);
    }

    [Fact]
    public void Parse_LeavesUnknownChorusModeExplicit()
    {
        const string json = """
        {
          "device": "GT-1",
          "patchList": [
            { "params": { "chorus_on_off": 1, "chorus_mode": 3 } }
          ]
        }
        """;

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));
        var effect = Assert.Single(Assert.Single(result.TslMetadata!.Patches).ActiveEffects);
        Assert.Equal("Tipo 3 (mapeamento pendente)", effect.EffectName);
    }

    [Fact]
    public void Parse_LeavesUnknownFx2TypeIdExplicit()
    {
        const string json = """
        {
          "device": "GT-1",
          "patchList": [
            { "params": { "fx2_on_off": 1, "fx2_fx_type": 23 } }
          ]
        }
        """;

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));
        var effect = Assert.Single(Assert.Single(result.TslMetadata!.Patches).ActiveEffects);
        Assert.Equal("Tipo 23 (mapeamento pendente)", effect.EffectName);
    }

    [Theory]
    [InlineData(0, "Cry Wah")]
    [InlineData(1, "VO Wah")]
    [InlineData(2, "Fat Wah")]
    [InlineData(3, "Light Wah")]
    [InlineData(4, "7String Wah")]
    [InlineData(5, "Reso Wah")]
    [InlineData(6, "Pedal Bend")]
    [InlineData(7, "Tipo 7 (mapeamento pendente)")]
    public void Parse_MapsCatalogVerifiedPedalFxTypesAndLeavesUnknownIdsExplicit(int typeId, string expectedName)
    {
        var json = $$"""
        {
          "device": "GT-1",
          "patchList": [
            { "params": {
              "pedal_fx_on_off": 1,
              "pedal_fx_wah_type": {{typeId}}
            } }
          ]
        }
        """;

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));

        var effect = Assert.Single(Assert.Single(result.TslMetadata!.Patches).ActiveEffects);
        Assert.Equal("Pedal FX", effect.Module);
        Assert.Equal("Ligado", effect.ActivationState);
        Assert.Equal(typeId, effect.TypeValue);
        Assert.Equal(expectedName, effect.EffectName);
    }

    [Fact]
    public void Parse_ReportsModuleActivationSeparatelyFromEffectTypeId()
    {
        const string json = """
        {
          "device": "GT-1",
          "patchList": [
            { "params": {
              "ns1_on_off": 1,
              "ns2_on_off": 0,
              "preamp_b_on_off": 1,
              "preamp_b_type": 0,
              "chorus_on_off": "invalid"
            } }
          ]
        }
        """;

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));
        var effects = Assert.Single(result.TslMetadata!.Patches).ActiveEffects;

        Assert.Equal("Ligado", Assert.Single(effects.Where(x => x.Module == "Noise Suppressor 1")).ActivationState);
        Assert.Equal("Desligado", Assert.Single(effects.Where(x => x.Module == "Noise Suppressor 2")).ActivationState);
        var preampB = Assert.Single(effects.Where(x => x.Module == "Preamp B"));
        Assert.Equal("Ligado", preampB.ActivationState);
        Assert.Equal(0, preampB.TypeValue);
        Assert.Equal("Não identificado", Assert.Single(effects.Where(x => x.Module == "Chorus")).ActivationState);
    }

    [Fact]
    public void Parse_RecognizesAllPatchesInMultiPatchLiveSet()
    {
        const string json = """
        {
          "device": "GT-1",
          "patchList": [
            { "name": "One", "patchNo": "U01", "params": { "patchname": "One" } },
            { "name": "Two", "patchNo": "U02", "params": { "patchname": "Two" } },
            { "name": "Three", "patchNo": "U03", "params": { "patchname": "Three" } }
          ]
        }
        """;

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));

        Assert.NotNull(result.TslMetadata);
        Assert.Equal(new[] { "One", "Two", "Three" }, result.TslMetadata.Patches.Select(p => p.Name));
        Assert.Equal(new[] { "U01", "U02", "U03" }, result.TslMetadata.Patches.Select(p => p.PatchNumber));
    }


    [Fact]
    public void Parse_PreservesRawTslParameterNamesKindsAndValues()
    {
        const string json = """
        {
          "device": "GT-1",
          "patchList": [
            { "params": {
              "delay_on_off": 1,
              "delay_type": 4,
              "delay_delay_time_h": 7,
              "delay_delay_time_l": 208,
              "delay_f_back": 42,
              "delay_high_cut": "FLAT",
              "delay_effect_level": 96,
              "custom_flag": true,
              "custom_payload": [1, "two"]
            } }
          ]
        }
        """;
        var bytes = Encoding.UTF8.GetBytes(json);

        var result = _parser.Parse(bytes);

        var patch = Assert.Single(result.TslMetadata!.Patches);
        var parameters = patch.Parameters.ToDictionary(parameter => parameter.Name);
        Assert.Equal(JsonValueKind.Number, parameters["delay_delay_time_h"].ValueKind);
        Assert.Equal("7", parameters["delay_delay_time_h"].RawJson);
        Assert.Equal(JsonValueKind.Number, parameters["delay_delay_time_l"].ValueKind);
        Assert.Equal("208", parameters["delay_delay_time_l"].RawJson);
        Assert.Equal("42", parameters["delay_f_back"].RawJson);
        Assert.Equal(JsonValueKind.String, parameters["delay_high_cut"].ValueKind);
        Assert.Equal("\"FLAT\"", parameters["delay_high_cut"].RawJson);
        Assert.Equal("96", parameters["delay_effect_level"].RawJson);
        Assert.Equal(JsonValueKind.True, parameters["custom_flag"].ValueKind);
        Assert.Equal("true", parameters["custom_flag"].RawJson);
        Assert.Equal(JsonValueKind.Array, parameters["custom_payload"].ValueKind);
        Assert.Equal("[1, \"two\"]", parameters["custom_payload"].RawJson);
        Assert.Equal(bytes, result.Document.SourceBytes.ToArray());
        Assert.Equal(bytes, result.Document.UnparsedRecords[0].Bytes.ToArray());
    }

    [Fact]
    public void Parse_ReturnsEmptyRawParameterListWhenParamsAreMissingOrNotAnObject()
    {
        const string json = """
        {
          "device": "GT-1",
          "patchList": [
            { "name": "Missing params" },
            { "name": "Null params", "params": null }
          ]
        }
        """;

        var result = _parser.Parse(Encoding.UTF8.GetBytes(json));

        Assert.All(result.TslMetadata!.Patches, patch => Assert.Empty(patch.Parameters));
    }

    [Theory]
    [InlineData("{ invalid json")]
    [InlineData("{ \"device\": \"SY-300\", \"patchList\": [] }")]
    [InlineData("{ \"device\": \"GT-1\", \"patchList\": [] }")]
    public void Parse_UnknownOrInvalidContainerFallsBackToOpaquePreservation(string json)
    {
        var bytes = Encoding.UTF8.GetBytes(json);

        var result = _parser.Parse(bytes);

        Assert.Null(result.TslMetadata);
        Assert.False(result.Document.IsComplete);
        Assert.Equal(bytes, result.Document.SourceBytes.ToArray());
        Assert.NotEmpty(result.Warnings);
    }
}
