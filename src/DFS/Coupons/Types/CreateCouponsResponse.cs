// ReSharper disable NullableWarningSuppressionIsUsed
// ReSharper disable InconsistentNaming

using DFS.Core;
using global::System.Text.Json;
using global::System.Text.Json.Nodes;
using global::System.Text.Json.Serialization;

namespace DFS;

[JsonConverter(typeof(CreateCouponsResponse.JsonConverter))]
[Serializable]
public record CreateCouponsResponse
{
    internal CreateCouponsResponse(string type, object? value)
    {
        Result = type;
        Value = value;
    }

    /// <summary>
    /// Create an instance of CreateCouponsResponse with <see cref="CreateCouponsResponse.Success"/>.
    /// </summary>
    public CreateCouponsResponse(CreateCouponsResponse.Success value)
    {
        Result = "success";
        Value = value.Value;
    }

    /// <summary>
    /// Create an instance of CreateCouponsResponse with <see cref="CreateCouponsResponse.Error"/>.
    /// </summary>
    public CreateCouponsResponse(CreateCouponsResponse.Error value)
    {
        Result = "error";
        Value = value.Value;
    }

    /// <summary>
    /// Discriminant value
    /// </summary>
    [JsonPropertyName("result")]
    public string Result { get; internal set; }

    /// <summary>
    /// Discriminated union value
    /// </summary>
    public object? Value { get; internal set; }

    /// <summary>
    /// Returns true if <see cref="Result"/> is "success"
    /// </summary>
    public bool IsSuccess => Result == "success";

    /// <summary>
    /// Returns true if <see cref="Result"/> is "error"
    /// </summary>
    public bool IsError => Result == "error";

    /// <summary>
    /// Returns the value as a <see cref="DFS.UpsertSuccessResponse"/> if <see cref="Result"/> is 'success', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Result"/> is not 'success'.</exception>
    public DFS.UpsertSuccessResponse AsSuccess() =>
        IsSuccess
            ? (DFS.UpsertSuccessResponse)Value!
            : throw new global::System.Exception("CreateCouponsResponse.Result is not 'success'");

    /// <summary>
    /// Returns the value as a <see cref="DFS.CouponErrorResponse"/> if <see cref="Result"/> is 'error', otherwise throws an exception.
    /// </summary>
    /// <exception cref="Exception">Thrown when <see cref="Result"/> is not 'error'.</exception>
    public DFS.CouponErrorResponse AsError() =>
        IsError
            ? (DFS.CouponErrorResponse)Value!
            : throw new global::System.Exception("CreateCouponsResponse.Result is not 'error'");

    public T Match<T>(
        Func<DFS.UpsertSuccessResponse, T> onSuccess,
        Func<DFS.CouponErrorResponse, T> onError,
        Func<string, object?, T> onUnknown_
    )
    {
        return Result switch
        {
            "success" => onSuccess(AsSuccess()),
            "error" => onError(AsError()),
            _ => onUnknown_(Result, Value),
        };
    }

    public void Visit(
        Action<DFS.UpsertSuccessResponse> onSuccess,
        Action<DFS.CouponErrorResponse> onError,
        Action<string, object?> onUnknown_
    )
    {
        switch (Result)
        {
            case "success":
                onSuccess(AsSuccess());
                break;
            case "error":
                onError(AsError());
                break;
            default:
                onUnknown_(Result, Value);
                break;
        }
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="DFS.UpsertSuccessResponse"/> and returns true if successful.
    /// </summary>
    public bool TryAsSuccess(out DFS.UpsertSuccessResponse? value)
    {
        if (Result == "success")
        {
            value = (DFS.UpsertSuccessResponse)Value!;
            return true;
        }
        value = null;
        return false;
    }

    /// <summary>
    /// Attempts to cast the value to a <see cref="DFS.CouponErrorResponse"/> and returns true if successful.
    /// </summary>
    public bool TryAsError(out DFS.CouponErrorResponse? value)
    {
        if (Result == "error")
        {
            value = (DFS.CouponErrorResponse)Value!;
            return true;
        }
        value = null;
        return false;
    }

    public override string ToString() => JsonUtils.Serialize(this);

    public static implicit operator CreateCouponsResponse(CreateCouponsResponse.Success value) =>
        new(value);

    public static implicit operator CreateCouponsResponse(CreateCouponsResponse.Error value) =>
        new(value);

    [Serializable]
    internal sealed class JsonConverter : JsonConverter<CreateCouponsResponse>
    {
        public override bool CanConvert(global::System.Type typeToConvert) =>
            typeof(CreateCouponsResponse).IsAssignableFrom(typeToConvert);

        public override CreateCouponsResponse Read(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var json = JsonElement.ParseValue(ref reader);
            if (!json.TryGetProperty("result", out var discriminatorElement))
            {
                throw new JsonException("Missing discriminator property 'result'");
            }
            if (discriminatorElement.ValueKind != JsonValueKind.String)
            {
                if (discriminatorElement.ValueKind == JsonValueKind.Null)
                {
                    throw new JsonException("Discriminator property 'result' is null");
                }

                throw new JsonException(
                    $"Discriminator property 'result' is not a string, instead is {discriminatorElement.ToString()}"
                );
            }

            var discriminator =
                discriminatorElement.GetString()
                ?? throw new JsonException("Discriminator property 'result' is null");

            // Strip the discriminant property to prevent it from leaking into AdditionalProperties
            var jsonObject = System.Text.Json.Nodes.JsonObject.Create(json);
            jsonObject?.Remove("result");
            var jsonWithoutDiscriminator =
                jsonObject != null ? JsonSerializer.SerializeToElement(jsonObject, options) : json;

            var value = discriminator switch
            {
                "success" => jsonWithoutDiscriminator.Deserialize<DFS.UpsertSuccessResponse?>(
                    options
                ) ?? throw new JsonException("Failed to deserialize DFS.UpsertSuccessResponse"),
                "error" => json.Deserialize<DFS.CouponErrorResponse?>(options)
                    ?? throw new JsonException("Failed to deserialize DFS.CouponErrorResponse"),
                _ => json.Deserialize<object?>(options),
            };
            return new CreateCouponsResponse(discriminator, value);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CreateCouponsResponse value,
            JsonSerializerOptions options
        )
        {
            JsonNode json =
                value.Result switch
                {
                    "success" => JsonSerializer.SerializeToNode(value.Value, options),
                    "error" => JsonSerializer.SerializeToNode(value.Value, options),
                    _ => JsonSerializer.SerializeToNode(value.Value, options),
                } ?? new JsonObject();
            json["result"] = value.Result;
            json.WriteTo(writer, options);
        }

        public override CreateCouponsResponse ReadAsPropertyName(
            ref Utf8JsonReader reader,
            global::System.Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new JsonException("The JSON property name could not be read as a string.");
            return new CreateCouponsResponse(stringValue, stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CreateCouponsResponse value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Result);
        }
    }

    /// <summary>
    /// Discriminated union type for success
    /// </summary>
    [Serializable]
    public struct Success
    {
        public Success(DFS.UpsertSuccessResponse value)
        {
            Value = value;
        }

        internal DFS.UpsertSuccessResponse Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateCouponsResponse.Success(
            DFS.UpsertSuccessResponse value
        ) => new(value);
    }

    /// <summary>
    /// Discriminated union type for error
    /// </summary>
    [Serializable]
    public struct Error
    {
        public Error(DFS.CouponErrorResponse value)
        {
            Value = value;
        }

        internal DFS.CouponErrorResponse Value { get; set; }

        public override string ToString() => Value.ToString() ?? "null";

        public static implicit operator CreateCouponsResponse.Error(
            DFS.CouponErrorResponse value
        ) => new(value);
    }
}
