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
    // Opt-in strict JSON shape gate for BossControlEvents, running before MVC model binding
    // so unknown, duplicate, or case-mismatched properties are rejected rather than ignored.
    internal sealed class BossControlRequestFilterAttribute : Attribute, IAsyncResourceFilter
    {
        private const string Field = "BossControlEvents";
        private static readonly HashSet<string> RequestFields = new HashSet<string>(
            typeof(BattleSimulationRequest).GetProperties().Select(x => x.Name)
            .Concat(typeof(BattleSimulationRequest).GetFields().Select(x => x.Name)), StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> RuleFields = new HashSet<string>(
            new[] { "RuleId", "ActorKind", "UbOrdinal", "BossUnitId", "SetChanges", "AutoEnabled" }, StringComparer.Ordinal);
        private static readonly HashSet<string> ChangeFields = new HashSet<string>(
            new[] { "Lane", "Enabled" }, StringComparer.Ordinal);

        internal static string ValidateShape(JsonElement root)
        {
            if (root.ValueKind != JsonValueKind.Array) return null; // ordinary binder error
            foreach (var row in root.EnumerateArray())
            {
                if (row.ValueKind != JsonValueKind.Object) continue;
                var properties = row.EnumerateObject().ToList();
                if (!properties.Any(p => string.Equals(p.Name, Field, StringComparison.OrdinalIgnoreCase))) continue;
                var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var p in properties)
                    if (!seen.Add(p.Name) || !RequestFields.Contains(p.Name))
                        return "BossControlEvents request contains an unknown or duplicate property.";
                var field = properties.Single(p => string.Equals(p.Name, Field, StringComparison.OrdinalIgnoreCase));
                if (field.Name != Field) return "BossControlEvents requires the exact property name.";
                if (field.Value.ValueKind == JsonValueKind.Null) continue; // explicit legacy disabled
                if (field.Value.ValueKind != JsonValueKind.Array)
                    return "BossControlEvents must be null or an array of rule objects.";
                foreach (var item in field.Value.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Object)
                        return "BossControlEvents requires rule objects.";
                    var keys = new HashSet<string>(StringComparer.Ordinal);
                    string ruleId = null;
                    string actorKind = null;
                    int ubOrdinal = 0;
                    bool hasSetChanges = false;
                    bool hasAutoEnabled = false;
                    foreach (var p in item.EnumerateObject())
                    {
                        if (!keys.Add(p.Name) || !RuleFields.Contains(p.Name))
                            return "BossControlEvents rule contains an unknown or duplicate property.";
                        if (p.Name == "RuleId")
                        {
                            if (p.Value.ValueKind != JsonValueKind.String)
                                return "BossControlEvents RuleId must be a nonempty string.";
                            ruleId = p.Value.GetString();
                            if (string.IsNullOrWhiteSpace(ruleId))
                                return "BossControlEvents RuleId must be a nonempty string.";
                        }
                        else if (p.Name == "ActorKind")
                        {
                            if (p.Value.ValueKind != JsonValueKind.String)
                                return "BossControlEvents ActorKind must be 'boss'.";
                            actorKind = p.Value.GetString();
                            if (actorKind != "boss")
                                return "BossControlEvents ActorKind must be 'boss'.";
                        }
                        else if (p.Name == "UbOrdinal")
                        {
                            if (p.Value.ValueKind != JsonValueKind.Number || !p.Value.TryGetInt32(out ubOrdinal) || ubOrdinal < 1)
                                return "BossControlEvents UbOrdinal must be an integer >= 1.";
                        }
                        else if (p.Name == "BossUnitId")
                        {
                            if (p.Value.ValueKind != JsonValueKind.Null &&
                                (p.Value.ValueKind != JsonValueKind.Number || !p.Value.TryGetInt32(out int bossUnitId) || bossUnitId < 1))
                                return "BossControlEvents BossUnitId must be null or an integer >= 1.";
                        }
                        else if (p.Name == "AutoEnabled")
                        {
                            if (p.Value.ValueKind != JsonValueKind.Null &&
                                p.Value.ValueKind != JsonValueKind.True &&
                                p.Value.ValueKind != JsonValueKind.False)
                                return "BossControlEvents AutoEnabled must be null or boolean.";
                            if (p.Value.ValueKind == JsonValueKind.True || p.Value.ValueKind == JsonValueKind.False)
                                hasAutoEnabled = true;
                        }
                        else if (p.Name == "SetChanges")
                        {
                            if (p.Value.ValueKind == JsonValueKind.Null) continue;
                            if (p.Value.ValueKind != JsonValueKind.Array)
                                return "BossControlEvents SetChanges must be null or an array.";
                            var lanes = new HashSet<int>();
                            foreach (var ch in p.Value.EnumerateArray())
                            {
                                if (ch.ValueKind != JsonValueKind.Object)
                                    return "BossControlEvents SetChanges item must be an object.";
                                var ckeys = new HashSet<string>(StringComparer.Ordinal);
                                int lane = -1;
                                foreach (var cp in ch.EnumerateObject())
                                {
                                    if (!ckeys.Add(cp.Name) || !ChangeFields.Contains(cp.Name))
                                        return "BossControlEvents SetChanges item contains an unknown or duplicate property.";
                                    if (cp.Name == "Lane")
                                    {
                                        if (cp.Value.ValueKind != JsonValueKind.Number || !cp.Value.TryGetInt32(out lane) || lane < 0 || lane > 4)
                                            return "BossControlEvents SetChanges Lane must be an integer in 0..4.";
                                    }
                                    else if (cp.Name == "Enabled")
                                    {
                                        if (cp.Value.ValueKind != JsonValueKind.True && cp.Value.ValueKind != JsonValueKind.False)
                                            return "BossControlEvents SetChanges Enabled must be boolean.";
                                    }
                                }
                                if (!ckeys.SetEquals(ChangeFields))
                                    return "BossControlEvents SetChanges item requires Lane and Enabled.";
                                if (!lanes.Add(lane))
                                    return "BossControlEvents SetChanges contains a duplicate Lane.";
                                hasSetChanges = true;
                            }
                        }
                    }
                    if (!keys.Contains("RuleId") || !keys.Contains("ActorKind") || !keys.Contains("UbOrdinal"))
                        return "BossControlEvents rule requires RuleId, ActorKind, and UbOrdinal.";
                    if (!hasSetChanges && !hasAutoEnabled)
                        return "BossControlEvents rule requires non-empty SetChanges or non-null AutoEnabled.";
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
