using System.Text.Json;
using System.Text.Json.Serialization;

namespace StressTestProject.DTOs
{

    public class Initiation
    {

        public string TransferItemId { get; set; }
        public int? Sequence { get; set; }
        public string InstructionIdentification { get; set; }
        public string EndToEndIdentification { get; set; }
        public Amount InstructedAmount { get; set; }
        public Amount Amount { get; set; }

        [JsonConverter(typeof(CreditorAccountConverter))]
        public CreditorAccountTransfer CreditorAccount { get; set; }
        public string TransferType { get; set; }
        public string OurShare { get; set; }

        public string ValueDate { get; set; }

        [JsonConverter(typeof(BooleanOrStringConverter))]
        public bool? BlockFunds { get; set; }

        public string? DebtorAccount { get; set; }
        public string? DebtorInformation { get; set; }
        public RemittanceInformation RemittanceInformation { get; set; }
        public string IntermediaryBankBIC { get; set; }
        public string CreditorAddress { get; set; }
        public string DebtorPhone { get; set; }

        public string BoPCode { get; set; }
        public string CreatedAt { get; set; }
        public string Status { get; set; }
        public Risk Risk { get; set; }
        public string DateSubmitted { get; set; }
        public string TransferScope { get; set; }
        public string BookingDateTime { get; set; }
        public string ValueDateTime { get; set; }
        public string DateStart { get; set; }
        public string DateStop { get; set; }
        public string CreditorReason { get; set; }
        public ExecutionPlan ExecutionPlan { get; set; }
        public string Name { get; set; }
    }

    public class CreditorAccountConverter : JsonConverter<CreditorAccountTransfer>
    {
        public override CreditorAccountTransfer Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.String)
            {
                // If it's just a string, map it to the primary ID field of your class
                return new CreditorAccountTransfer { AccountCode = reader.GetString() };
            }

            // If it's an object, use the default deserializer
            return JsonSerializer.Deserialize<CreditorAccountTransfer>(ref reader, options);
        }

        public override void Write(Utf8JsonWriter writer, CreditorAccountTransfer value, JsonSerializerOptions options)
        {
            // If other fields are empty, just write the string value to match the API expectation
            if (string.IsNullOrEmpty(value.OwnerName) && string.IsNullOrEmpty(value.SchemeName) && string.IsNullOrEmpty(value.BICCode) && !string.IsNullOrEmpty(value.AccountCode))
            {
                writer.WriteStringValue(value.AccountCode);
            }
            else
            {
                // Otherwise write the full object
                JsonSerializer.Serialize(writer, value, options);
            }
        }
    }

    public class BooleanOrStringConverter : JsonConverter<bool?>
    {
        public override bool? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                JsonTokenType.True => true,
                JsonTokenType.False => false,
                JsonTokenType.String => reader.GetString()?.ToLower() switch
                {
                    "true" => true,
                    "false" => false,
                    _ => null
                },
                JsonTokenType.Null => null,
                _ => throw new JsonException($"Unexpected token type: {reader.TokenType}")
            };
        }

        public override void Write(Utf8JsonWriter writer, bool? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteBooleanValue(value.Value);
            else
                writer.WriteNullValue();
        }
    }
}