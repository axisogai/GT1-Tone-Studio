using System.Text.Json;
using GT1.Editor.Core.Models;

namespace GT1.Editor.Presets.Parsing;

/// <summary>
/// Structural, read-only reader for BOSS GT-1 Tone Studio LiveSet (.TSL) JSON files.
/// It validates the container and exposes patch metadata without guessing effect IDs
/// or parameter meanings that have not yet been verified.
/// </summary>
public sealed class Gt1TslParser : IPresetParser
{
    public const string Version = "0.2.0-gt1-tsl-json";
    private readonly UnrecognizedPresetParser _fallback = new();

    public PresetParseResult Parse(ReadOnlyMemory<byte> source)
    {
        try
        {
            using var json = JsonDocument.Parse(source);
            var root = json.RootElement;
            if (root.ValueKind != JsonValueKind.Object ||
                !root.TryGetProperty("device", out var device) ||
                device.ValueKind != JsonValueKind.String ||
                !string.Equals(device.GetString(), "GT-1", StringComparison.OrdinalIgnoreCase) ||
                !root.TryGetProperty("patchList", out var patchList) ||
                patchList.ValueKind != JsonValueKind.Array ||
                patchList.GetArrayLength() == 0)
            {
                return Fallback(source, "O arquivo JSON não corresponde a um LiveSet GT-1 reconhecível.");
            }

            var patches = new List<Gt1TslPatchSummary>();
            var index = 0;
            foreach (var patch in patchList.EnumerateArray())
            {
                if (patch.ValueKind != JsonValueKind.Object)
                    return Fallback(source, $"O item {index + 1} de patchList não é um objeto JSON.");

                var parameters = GetObject(patch, "params");
                var chain = parameters is JsonElement p ? GetObject(p, "chainParams") : null;
                var positionCount = chain is JsonElement c &&
                    c.TryGetProperty("positionList", out var positions) &&
                    positions.ValueKind == JsonValueKind.Array
                        ? positions.GetArrayLength()
                        : 0;

                var patchName = GetString(parameters, "patchname") ?? GetString(patch, "name") ?? $"Patch {index + 1}";
                patches.Add(new Gt1TslPatchSummary(
                    index + 1,
                    patchName.Trim(),
                    GetString(patch, "patchNo"),
                    GetString(patch, "category"),
                    GetString(patch, "category2"),
                    parameters is JsonElement parameterObject && parameterObject.ValueKind == JsonValueKind.Object
                        ? parameterObject.EnumerateObject().Count()
                        : 0,
                    positionCount,
                    ReadActiveEffects(parameters),
                    ReadRawParameters(parameters)));
                index++;
            }

            var liveSet = GetObject(root, "liveSetData");
            var liveSetName = liveSet is JsonElement live ? GetString(live, "name") : null;
            var firstName = patches[0].Name;
            var diagnostics = new List<string>
            {
                $"Container JSON GT-1 reconhecido: {patches.Count} patch(es).",
                $"LiveSet: {liveSetName ?? "(sem nome)"}; versão do formato: {GetString(root, "version") ?? "(não informada)"}.",
                "Metadados dos patches e estrutura de parâmetros identificados. Mapeamento semântico dos efeitos e controles ainda não validado; nenhum valor foi reinterpretado."
            };

            var raw = new RawRecord(0, 0, source.Span,
                "JSON TSL reconhecido; bytes originais preservados enquanto o mapeamento semântico dos parâmetros é desenvolvido.");
            var document = new PresetDocument(
                firstName,
                source.Span,
                Array.Empty<EffectBlock>(),
                new[] { raw },
                isComplete: false,
                diagnostics);

            var metadata = new Gt1TslMetadata(
                GetString(root, "device")!,
                GetString(root, "version"),
                liveSetName,
                patches);
            return new PresetParseResult(document, Version, diagnostics, metadata);
        }
        catch (JsonException exception)
        {
            return Fallback(source, $"JSON inválido: {exception.Message}");
        }
        catch (InvalidOperationException exception)
        {
            return Fallback(source, $"Estrutura JSON inesperada: {exception.Message}");
        }
    }

    private PresetParseResult Fallback(ReadOnlyMemory<byte> source, string reason)
    {
        var result = _fallback.Parse(source);
        var warnings = result.Warnings.Concat(new[] { reason }).ToArray();
        var diagnostics = result.Document.Diagnostics.Concat(new[] { reason }).ToArray();
        var document = new PresetDocument(
            result.Document.Name,
            result.Document.SourceBytes.Span,
            result.Document.Blocks,
            result.Document.UnparsedRecords,
            isComplete: false,
            diagnostics);
        return new PresetParseResult(document, Version, warnings);
    }

    private static IReadOnlyList<Gt1TslRawParameter> ReadRawParameters(JsonElement? parameters)
    {
        if (parameters is not JsonElement p || p.ValueKind != JsonValueKind.Object)
            return Array.Empty<Gt1TslRawParameter>();

        return p.EnumerateObject()
            .Select(property => new Gt1TslRawParameter(
                property.Name,
                property.Value.ValueKind,
                property.Value.GetRawText()))
            .ToArray();
    }

    private static IReadOnlyList<Gt1TslEffectSummary> ReadActiveEffects(JsonElement? parameters)
    {
        if (parameters is not JsonElement p || p.ValueKind != JsonValueKind.Object)
            return Array.Empty<Gt1TslEffectSummary>();

        var effects = new List<Gt1TslEffectSummary>();
        Add("Preamp A", "preamp_a_on_off", "preamp_a_type", new Dictionary<int, string>
        {
            [0] = "Natural Clean", [1] = "Full Range", [2] = "Combo Crunch", [3] = "Stack Crunch",
            [4] = "HiGain Stack", [5] = "Power Drive", [6] = "Extreme Lead", [7] = "Core Metal",
            [8] = "JC-120", [9] = "Clean Twin", [10] = "Pro Crunch", [11] = "Tweed",
            [12] = "Deluxe Crunch", [13] = "VO Drive", [14] = "VO Lead", [15] = "Match Drive", [16] = "BG Lead",
            [17] = "BG Drive", [18] = "BMS1959 I", [19] = "BMS1959 I+II", [20] = "R-Fier Vintage",
            [21] = "R-Fier Modern", [22] = "T-Amp Lead", [23] = "SLDN", [24] = "5150 Drive",
            [25] = "BGNR UB Metal", [26] = "Orng Rock Reverb"
        });
        Add("Preamp B", "preamp_b_on_off", "preamp_b_type");
        Add("FX1", "fx1_on_off", "fx1_fx_type", new Dictionary<int, string>
        {
            [0] = "Compressor", [1] = "Limiter", [2] = "T.Wah", [3] = "Graphic EQ",
            [4] = "Parametric EQ", [5] = "Tone Modify", [6] = "Guitar Sim",
            [7] = "Acoustic Sim", [8] = "Slow Gear", [9] = "Octave",
            [10] = "Pitch Shifter", [11] = "Harmonist", [12] = "Overtone",
            [13] = "Feedbacker", [14] = "Acoustic Processor", [15] = "Phaser",
            [16] = "Flanger", [17] = "Tremolo", [18] = "Rotary", [19] = "Uni-V",
            [20] = "Vibrato", [21] = "Chorus", [22] = "Sub Delay"
        });
        Add("FX2", "fx2_on_off", "fx2_fx_type", new Dictionary<int, string>
        {
            [0] = "Compressor", [1] = "Limiter", [2] = "T.Wah", [3] = "Graphic EQ",
            [4] = "Parametric EQ", [5] = "Tone Modify", [6] = "Guitar Sim",
            [7] = "Acoustic Sim", [8] = "Slow Gear", [9] = "Octave",
            [10] = "Pitch Shifter", [11] = "Harmonist", [12] = "Overtone",
            [13] = "Feedbacker", [14] = "Acoustic Processor", [15] = "Phaser",
            [16] = "Flanger", [17] = "Tremolo", [18] = "Rotary", [19] = "Uni-V",
            [20] = "Vibrato", [21] = "Chorus", [22] = "Sub Delay"
        });
        Add("Chorus", "chorus_on_off", "chorus_mode", new Dictionary<int, string>
        {
            [0] = "Mono", [1] = "Stereo 1", [2] = "Stereo 2"
        });
        Add("Compressor", "comp_on_off", "comp_type");
        Add("Delay", "delay_on_off", "delay_type", new Dictionary<int, string>
        {
            [0] = "Standard", [1] = "Pan", [2] = "Reverse", [3] = "Analog",
            [4] = "Tape", [5] = "Modulate", [6] = "Tera Echo"
        });
        Add("OD/DS", "od_ds_on_off", "od_ds_type", new Dictionary<int, string>
        {
            [0] = "Mid Boost", [1] = "Clean Boost", [2] = "Treble Boost", [3] = "Crunch",
            [4] = "Natural OD", [5] = "Warm OD", [6] = "Fat DS", [7] = "Lead DS",
            [8] = "Metal DS", [9] = "Oct Fuzz", [10] = "A-Dist", [11] = "Blues OD",
            [12] = "OD-1", [13] = "T-Scream", [14] = "Turbo OD", [15] = "Distortion",
            [16] = "Rat", [17] = "Guv DS", [18] = "DST+", [19] = "Metal Zone",
            [20] = "60s Fuzz", [21] = "Muff Fuzz"
        });
        Add("EQ", "eq_on_off", null);
        Add("Pedal FX", "pedal_fx_on_off", "pedal_fx_wah_type", new Dictionary<int, string>
        {
            [0] = "Cry Wah", [1] = "VO Wah", [2] = "Fat Wah", [3] = "Light Wah",
            [4] = "7String Wah", [5] = "Reso Wah", [6] = "Pedal Bend"
        });
        Add("Noise Suppressor 1", "ns1_on_off", null);
        Add("Noise Suppressor 2", "ns2_on_off", null);
        Add("Send/Return", "send_return_on_off", null);
        Add("Reverb", "reverb_on_off", "reverb_type", new Dictionary<int, string>
        {
            [0] = "Ambience", [1] = "Room", [2] = "Hall 1", [3] = "Hall 2",
            [4] = "Plate", [5] = "Spring", [6] = "Modulate", [7] = "Delay"
        });
        return effects;

        void Add(string module, string enabledKey, string? typeKey,
            IReadOnlyDictionary<int, string>? knownTypes = null)
        {
            if (!p.TryGetProperty(enabledKey, out var enabledElement))
                return;

            var activationState = TryGetInt(p, enabledKey, out var enabled)
                ? enabled == 1 ? "Ligado" : enabled == 0 ? "Desligado" : $"Valor inválido ({enabled})"
                : "Não identificado";

            int? typeValue = typeKey is not null && TryGetInt(p, typeKey, out var value)
                ? value
                : null;
            var effectName = typeValue is int id && knownTypes is not null && knownTypes.TryGetValue(id, out var known)
                ? known
                : typeValue is int rawType ? $"Tipo {rawType} (mapeamento pendente)" : module;

            effects.Add(new Gt1TslEffectSummary(module, activationState, effectName, typeValue));
        }
    }

    private static bool TryGetInt(JsonElement parent, string name, out int value)
    {
        value = 0;
        if (parent.ValueKind != JsonValueKind.Object || !parent.TryGetProperty(name, out var element))
            return false;
        if (element.ValueKind == JsonValueKind.Number && element.TryGetInt32(out value))
            return true;
        if (element.ValueKind == JsonValueKind.True) { value = 1; return true; }
        if (element.ValueKind == JsonValueKind.False) { value = 0; return true; }
        return false;
    }

    private static JsonElement? GetObject(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object &&
        parent.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.Object ? value : null;

    private static string? GetString(JsonElement? parent, string name) =>
        parent is JsonElement element ? GetString(element, name) : null;

    private static string? GetString(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object &&
        parent.TryGetProperty(name, out var value) &&
        value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}

public sealed record Gt1TslMetadata(
    string Device,
    string? FormatVersion,
    string? LiveSetName,
    IReadOnlyList<Gt1TslPatchSummary> Patches);

public sealed record Gt1TslPatchSummary(
    int Index,
    string Name,
    string? PatchNumber,
    string? Category,
    string? Subcategory,
    int ParameterFieldCount,
    int ChainPositionCount,
    IReadOnlyList<Gt1TslEffectSummary> ActiveEffects,
    IReadOnlyList<Gt1TslRawParameter> Parameters);

public sealed record Gt1TslRawParameter(
    string Name,
    JsonValueKind ValueKind,
    string RawJson);

public sealed record Gt1TslEffectSummary(
    string Module,
    string ActivationState,
    string EffectName,
    int? TypeValue);
