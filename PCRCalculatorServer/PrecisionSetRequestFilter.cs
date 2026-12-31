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
    // This opt-in shape gate runs before MVC model binding, where unknown and repeated
    // JSON properties would otherwise be silently ignored/overwritten. Legacy rows are
    // left to the original model binder; this filter does not deserialize them itself.
    internal sealed class PrecisionSetRequestFilterAttribute : Attribute, IAsyncResourceFilter
    {
        private const string Field = "PrecisionSetEvents";
        private static readonly HashSet<string> RequestFields = new HashSet<string>(
            typeof(BattleSimulationRequest).GetProperties().Select(x => x.Name)
            .Concat(typeof(BattleSimulationRequest).GetFields().Select(x => x.Name)), StringComparer.OrdinalIgnoreCase);
        private static readonly HashSet<string> EventFields = new HashSet<string>(
            new[] { "RequestId", "Mode", "Phase", "Lane", "Frame", "Enabled" }, StringComparer.Ordinal);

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
                        return "PrecisionSetEvents request contains an unknown or duplicate property.";
                var field = properties.Single(p => string.Equals(p.Name, Field, StringComparison.OrdinalIgnoreCase));
                if (field.Name != Field) return "PrecisionSetEvents requires the exact property name.";
                if (field.Value.ValueKind == JsonValueKind.Null) continue; // explicit legacy disabled
                if (field.Value.ValueKind != JsonValueKind.Array || field.Value.GetArrayLength() > 1)
                    return "PrecisionSetEvents must be an empty array or contain one fixture object.";
                foreach (var item in field.Value.EnumerateArray())
                {
                    if (item.ValueKind != JsonValueKind.Object) return "PrecisionSetEvents requires a fixture object.";
                    var keys = new HashSet<string>(StringComparer.Ordinal);
                    foreach (var p in item.EnumerateObject())
                    {
                        if (!keys.Add(p.Name) || !EventFields.Contains(p.Name))
                            return "PrecisionSetEvents fixture contains an unknown or duplicate property.";
                        bool valid = p.Name == "Frame" || p.Name == "Lane"
                            ? p.Value.ValueKind == JsonValueKind.Number && p.Value.TryGetInt32(out _)
                            : p.Name == "Enabled" ? p.Value.ValueKind == JsonValueKind.True
                            : p.Value.ValueKind == JsonValueKind.String;
                        if (!valid) return "PrecisionSetEvents fixture has an invalid JSON type or SET value.";
                    }
                    if (!keys.SetEquals(EventFields)) return "PrecisionSetEvents fixture requires every field.";
                }
            }
            return null;
        }

        public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
        {
            var request = context.HttpContext.Request;
            // Preserve the normal model-binding bytes after validation. No execution or
            // dispatch occurs in this filter; malformed legacy JSON is handled by MVC.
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
