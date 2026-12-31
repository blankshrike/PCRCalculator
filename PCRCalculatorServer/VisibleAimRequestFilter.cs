using Elements.Battle;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace PCRCalculatorServer
{
    // Opt-in strict JSON shape gate for VisibleAimEvents, running before MVC model binding
    // so unknown, duplicate, or case-mismatched properties are rejected rather than ignored.
    internal sealed class VisibleAimRequestFilterAttribute : Attribute, IAsyncResourceFilter
    {
        private const string Field = "VisibleAimEvents";
        private static readonly HashSet<string> RequestFields = new HashSet<string>(
            typeof(BattleSimulationRequest).GetProperties().Select(x => x.Name)
            .Concat(typeof(BattleSimulationRequest).GetFields().Select(x => x.Name)), StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> RuleFields = new HashSet<string>(
            new[]
            {
                "RequestId", "Mode", "Phase", "TriggerActorLane", "SkillId",
                "TriggerKind", "CastOrdinal", "HitIndex", "OffsetFrames",
                "TargetLane", "ActionKind"
            }, StringComparer.Ordinal);
        private static readonly HashSet<string> RequiredFields = new HashSet<string>(
            new[]
            {
                "RequestId", "Mode", "Phase", "TriggerActorLane", "SkillId",
                "TriggerKind", "CastOrdinal", "OffsetFrames", "TargetLane", "ActionKind"
            }, StringComparer.Ordinal);

        internal static string ValidateShape(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Array) return null;
            foreach (var row in root.EnumerateArray())
            {
                if (row.ValueKind != JsonValueKind.Object) continue;
                var properties = row.EnumerateObject().ToList();
                if (!properties.Any(p => string.Equals(p.Name, Field, StringComparison.OrdinalIgnoreCase))) continue;
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var p in properties)
                    if (!seen.Add(p.Name) || !RequestFields.Contains(p.Name))
                        return "VisibleAimEvents request contains an unknown or duplicate property.";
                var field = properties.Single(p => string.Equals(p.Name, Field, StringComparison.OrdinalIgnoreCase));
                if (field.Name != Field) return "VisibleAimEvents requires the exact property name.";
                if (field.Value.ValueKind == JsonValueKind.Null) continue;
                if (field.Value.ValueKind != JsonValueKind.Array)
                    return "VisibleAimEvents must be null or an array of rule objects.";
                foreach (var item in field.Value.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Object)
                        return "VisibleAimEvents requires rule objects.";
                    var keys = new HashSet<string>(StringComparer.Ordinal);
                    string triggerKind = null;
                    bool hasHitIndex = false;
                    int? hitIndex = null;
                    foreach (var p in item.EnumerateObject())
                    {
                        if (!keys.Add(p.Name) || !RuleFields.Contains(p.Name))
                            return "VisibleAimEvents rule contains an unknown or duplicate property.";
                        switch (p.Name)
                        {
                            case "RequestId":
                                if (p.Value.ValueKind != JsonValueKind.String || string.IsNullOrWhiteSpace(p.Value.GetString()))
                                    return "VisibleAimEvents RequestId must be a nonempty string.";
                                break;
                            case "Mode":
                                if (p.Value.ValueKind != JsonValueKind.String || p.Value.GetString() != "visible-aim-v1")
                                    return "VisibleAimEvents Mode must be 'visible-aim-v1'.";
                                break;
                            case "Phase":
                                if (p.Value.ValueKind != JsonValueKind.String || p.Value.GetString() != "AfterUpdatesBeforeUBSelection")
                                    return "VisibleAimEvents Phase must be 'AfterUpdatesBeforeUBSelection'.";
                                break;
                            case "TriggerActorLane":
                            case "TargetLane":
                                if (p.Value.ValueKind != JsonValueKind.Number || !p.Value.TryGetInt32(out int lane) || lane < 0 || lane > 4)
                                    return $"VisibleAimEvents {p.Name} must be an integer in 0..4.";
                                break;
                            case "SkillId":
                            case "CastOrdinal":
                                if (p.Value.ValueKind != JsonValueKind.Number || !p.Value.TryGetInt32(out int pos) || pos < 1)
                                    return $"VisibleAimEvents {p.Name} must be an integer >= 1.";
                                break;
                            case "TriggerKind":
                                if (p.Value.ValueKind != JsonValueKind.String)
                                    return "VisibleAimEvents TriggerKind must be 'cast' or 'hit'.";
                                triggerKind = p.Value.GetString();
                                if (triggerKind != "cast" && triggerKind != "hit")
                                    return "VisibleAimEvents TriggerKind must be 'cast' or 'hit'.";
                                break;
                            case "HitIndex":
                                hasHitIndex = true;
                                if (p.Value.ValueKind == JsonValueKind.Null) { hitIndex = null; }
                                else if (p.Value.ValueKind == JsonValueKind.Number && p.Value.TryGetInt32(out int hi) && hi >= 1) { hitIndex = hi; }
                                else return "VisibleAimEvents HitIndex must be null or an integer >= 1.";
                                break;
                            case "OffsetFrames":
                                if (p.Value.ValueKind != JsonValueKind.Number || !p.Value.TryGetInt32(out int off) || off < 0)
                                    return "VisibleAimEvents OffsetFrames must be an integer >= 0.";
                                break;
                            case "ActionKind":
                                if (p.Value.ValueKind != JsonValueKind.String)
                                    return "VisibleAimEvents ActionKind must be 'set_on' or 'tap_ub'.";
                                string ak = p.Value.GetString();
                                if (ak != "set_on" && ak != "tap_ub")
                                    return "VisibleAimEvents ActionKind must be 'set_on' or 'tap_ub'.";
                                break;
                        }
                    }
                    if (!RequiredFields.IsSubsetOf(keys))
                        return "VisibleAimEvents rule is missing one or more required properties.";
                    if (triggerKind == "cast" && hasHitIndex && hitIndex.HasValue)
                        return "VisibleAimEvents HitIndex must be null when TriggerKind is 'cast'.";
                    if (triggerKind == "hit" && !hitIndex.HasValue)
                        return "VisibleAimEvents HitIndex must be an integer >= 1 when TriggerKind is 'hit'.";
                }
            }
            return null;
        }

        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            var request = context.HttpContext.Request;
            request.EnableBuffering();
            string error = null;
            try
            {
                using var doc = await JsonDocument.ParseAsync(request.Body, cancellationToken: context.HttpContext.RequestAborted);
                error = ValidateShape(doc.RootElement);
            }
            catch (JsonException) { }
            finally { request.Body.Position = 0; }
            if (error != null) { context.Result = new BadRequestObjectResult(new { Message = error }); return; }
            await next();
        }
    }
}
