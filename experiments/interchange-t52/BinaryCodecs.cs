using System.Formats.Cbor;
using System.Text.Json;
using System.Text.Json.Nodes;
using MessagePack;

// Comparison adapters: operate on the same JSON semantic tree as all JSON baselines.
// MessagePack's JSON conversion is a convenience adapter, NOT a typed AOT serializer.
// Performance measurements include this conversion; conclusions are only about this adapter.
static class BinaryCodecs
{
    public static byte[] MessagePackEncode(JsonNode node) =>
        MessagePackSerializer.ConvertFromJson(node.ToJsonString());
    public static JsonNode MessagePackDecode(byte[] bytes) =>
        JsonNode.Parse(MessagePackSerializer.ConvertToJson(bytes))
        ?? throw new InvalidDataException("Empty MessagePack document");

    public static byte[] CborEncode(JsonNode node)
    {
        var writer = new CborWriter(CborConformanceMode.Lax);
        Write(writer, JsonSerializer.SerializeToElement(node));
        return writer.Encode();
    }
    static void Write(CborWriter writer, JsonElement node)
    {
        switch (node.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartMap(node.EnumerateObject().Count());
                foreach (var p in node.EnumerateObject())
                {
                    writer.WriteTextString(p.Name);
                    Write(writer, p.Value);
                }
                writer.WriteEndMap(); break;
            case JsonValueKind.Array:
                writer.WriteStartArray(node.GetArrayLength());
                foreach (var child in node.EnumerateArray()) Write(writer, child);
                writer.WriteEndArray(); break;
            case JsonValueKind.String:
                writer.WriteTextString(node.GetString()!); break;
            case JsonValueKind.Number:
                if (node.TryGetInt64(out long integral)) writer.WriteInt64(integral);
                else writer.WriteDouble(node.GetDouble());
                break;
            case JsonValueKind.True: writer.WriteBoolean(true); break;
            case JsonValueKind.False: writer.WriteBoolean(false); break;
            case JsonValueKind.Null: writer.WriteNull(); break;
            default: throw new InvalidDataException("Unsupported JSON kind");
        }
    }
    public static JsonNode CborDecode(byte[] bytes)
    {
        var reader = new CborReader(bytes, CborConformanceMode.Lax);
        JsonNode result = Read(reader);
        if (reader.BytesRemaining != 0) throw new InvalidDataException("Trailing CBOR data");
        return result;
    }
    static JsonNode Read(CborReader reader)
    {
        switch (reader.PeekState())
        {
            case CborReaderState.StartMap:
            {
                int count = reader.ReadStartMap() ?? throw new InvalidDataException("Indefinite CBOR map");
                if(count > 1000000) throw new InvalidDataException("CBOR map limit exceeded");
                var obj=new JsonObject();
                for (int i=0;i<count;i++)
                {
                    string key=reader.ReadTextString();
                    obj[key]=ReadNullable(reader);
                }
                reader.ReadEndMap();
                return obj;
            }
            case CborReaderState.StartArray:
            {
                int count=reader.ReadStartArray() ?? throw new InvalidDataException("Indefinite CBOR array");
                if(count > 1000000) throw new InvalidDataException("CBOR array limit exceeded");
                var array=new JsonArray();
                for(int i=0;i<count;i++) array.Add(ReadNullable(reader));
                reader.ReadEndArray();
                return array;
            }
            case CborReaderState.TextString: return JsonValue.Create(reader.ReadTextString())!;
            case CborReaderState.UnsignedInteger:
            case CborReaderState.NegativeInteger: return JsonValue.Create(reader.ReadInt64())!;
            case CborReaderState.Boolean: return JsonValue.Create(reader.ReadBoolean())!;
            case CborReaderState.DoublePrecisionFloat: return JsonValue.Create(reader.ReadDouble())!;
            case CborReaderState.SinglePrecisionFloat: return JsonValue.Create(reader.ReadSingle())!;
            default: throw new InvalidDataException("Unsupported CBOR state: "+reader.PeekState());
        }
    }
    static JsonNode? ReadNullable(CborReader reader)
    {
        if(reader.PeekState() == CborReaderState.Null) {reader.ReadNull();return null;}
        return Read(reader);
    }
}
