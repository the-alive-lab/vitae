using System.Diagnostics;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

// T5.2 experimental harness. Synthetic data only; NOT Vitae's event contract.
// First milestone: JSON formats x built-in compressors x binary/Base64Url.
var sizes = args.Length > 2 ? args[2].Split(',').Select(int.Parse).ToArray() : new[] { 256, 1024, 4096, 16384, 65536, 262144, 1048576 };
var categories = args.Length > 3 ? args[3].Split(',') : new[] { "small-event", "multi-effect", "events", "snapshot", "text", "repeated", "unicode", "relations", "incompressible" };
var formats = new[] { "json-pretty", "json", "json-short", "json-positional", "messagepack", "cbor" };
var compressors = new[] { "none", "deflate", "zlib", "gzip", "brotli", "brotli-fast", "brotli-small", "zstd-3", "zstd-9" };
var transports = new[] { "binary", "base64url", "base45" };
int repeat = args.Length > 0 ? int.Parse(args[0]) : 9;
string directory = args.Length > 1 ? args[1] : "results";
Directory.CreateDirectory(directory);
var results = new List<object>();
var keyNames = new[] { "kind", "items", "eventId", "at", "operation", "targetId", "parentId", "content", "effects", "snapshot", "status" };
var shortKeys = keyNames.Select((name, n) => (name,n)).ToDictionary(k => k.name, k => "k"+k.n);
var longKeys = shortKeys.ToDictionary(k => k.Value,k => k.Key);
foreach(int target in sizes)
foreach(string category in categories)
{
    var root = new JsonObject { ["kind"] = category, ["items"] = new JsonArray() };
    var items = (JsonArray)root["items"]!;
    var random = new Random(unchecked(42 * 397 + target + category.Aggregate(0, (a,c) => a * 31 + c)));
    int i=0;
    while(JsonSerializer.SerializeToUtf8Bytes(root).Length < target && i < target)
    {
        var bytes = new byte[32]; random.NextBytes(bytes);
        string content = category switch {
            "unicode" => "Español, English, 日本語, العربية, 🧠",
            "incompressible" => Convert.ToHexString(bytes),
            "text" => "La persona decide qué conocimiento conservar y compartir.",
            _ => "Experiencia voluntariamente aportada a una trayectoria personal."
        };
        var item = new JsonObject {
            ["eventId"] = $"e-{i:D6}", ["at"] = "2026-12-19T00:00:00Z",
            ["operation"] = category == "multi-effect" ? "consolidate" : "change",
            ["targetId"] = $"t-{i%7}", ["parentId"] = i==0 ? null : $"t-{(i-1)%7}",
            ["content"] = content
        };
        if(category=="multi-effect") item["effects"] = new JsonArray("state","representation","history");
        if(category=="snapshot") item["snapshot"] = new JsonObject { ["status"]="active", ["revision"]=i };
        if(category=="repeated") item["status"] = "active";
        items.Add(item); i++;
    }
    byte[] baseline = JsonSerializer.SerializeToUtf8Bytes(root);
    foreach(string format in formats)
    foreach(string compressor in compressors)
    foreach(string transport in transports)
    {
        string? error = null; bool verified = false; long[] lengths = new long[3];
        var durations = new List<double>(); var allocations = new List<double>();
        try
        {
            void Cycle()
            {
                byte[] serialized = Serialize(root, format);
                byte[] compressed = Compress(serialized, compressor);
                byte[] transported = Encode(compressed, transport);
                lengths[0]=serialized.Length; lengths[1]=compressed.Length; lengths[2]=transported.Length;
                byte[] decoded = Decode(transported, transport);
                byte[] expanded = Expand(decoded, compressor, Math.Max(baseline.Length*16, 2*1024*1024));
                var recovered = Deserialize(expanded, format);
                if(!JsonNode.DeepEquals(root, recovered)) throw new InvalidDataException("Roundtrip mismatch");
            }
            Cycle(); for(int n=0;n<2;n++) Cycle();
            for(int n=0;n<repeat;n++)
            {
                long allocated=GC.GetAllocatedBytesForCurrentThread();
                long start=Stopwatch.GetTimestamp();
                Cycle();
                durations.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
                allocations.Add(GC.GetAllocatedBytesForCurrentThread()-allocated);
            }
            verified=true;
        }
        catch(Exception e) { error=e.GetType().Name+": "+e.Message; }
        double? median = verified ? Percentile(durations,.5) : null;
        double? p95 = verified ? Percentile(durations,.95) : null;
        results.Add(new {
            category,target,baseline=baseline.Length,format,compressor,transport,
            serialized=verified?lengths[0]:(long?)null,compressed=verified?lengths[1]:(long?)null,
            encoded=verified?lengths[2]:(long?)null,median_ms=median,p95_ms=p95,
            median_allocated_bytes=verified?Percentile(allocations,.5):(double?)null,verified,error
        });
    }
}
var environment = new {
    timestamp=DateTimeOffset.UtcNow, runtime=System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription,
    os=System.Runtime.InteropServices.RuntimeInformation.OSDescription,
    architecture=System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString(),
    warmup=3,repetitions=repeat,seed=42,
    note="Round-trip benchmark includes validation. Times are not isolated stage measurements."
};
File.WriteAllText(Path.Combine(directory,"results.json"),JsonSerializer.Serialize(new {environment,results},new JsonSerializerOptions{WriteIndented=true}));
using(var w=new StreamWriter(Path.Combine(directory,"results.csv"),false,new UTF8Encoding(false)))
{
    w.WriteLine("category,target,baseline,format,compressor,transport,serialized,compressed,encoded,median_ms,p95_ms,median_allocated_bytes,verified,error");
    using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(directory,"results.json")));
    foreach(var row in doc.RootElement.GetProperty("results").EnumerateArray())
    {
        string[] columns={"category","target","baseline","format","compressor","transport","serialized","compressed","encoded","median_ms","p95_ms","median_allocated_bytes","verified","error"};
        w.WriteLine(string.Join(",",columns.Select(name => Csv(row.GetProperty(name)))));
    }
}
Console.WriteLine($"Wrote {results.Count} combinations to {directory}.");
static string Csv(JsonElement value)
{
    string raw=value.ValueKind==JsonValueKind.String?value.GetString()??"":value.ToString();
    return raw.Contains(',')||raw.Contains('"')||raw.Contains('\n')?"\""+raw.Replace("\"","\"\"")+"\"":raw;
}
static double Percentile(List<double> numbers,double p)
{
    var values=numbers.Order().ToArray();
    double index=(values.Length-1)*p;int low=(int)index;
    return values[low]+(values[Math.Min(low+1,values.Length-1)]-values[low])*(index-low);
}
byte[] Serialize(JsonNode node,string format) => format switch {
    "json-pretty" => Encoding.UTF8.GetBytes(node.ToJsonString(new JsonSerializerOptions{WriteIndented=true})),
    "json" => JsonSerializer.SerializeToUtf8Bytes(node),
    "json-short" => JsonSerializer.SerializeToUtf8Bytes(Rename(node,shortKeys)),
    "json-positional" => JsonSerializer.SerializeToUtf8Bytes(Positional(node)),
    "messagepack" => BinaryCodecs.MessagePackEncode(node),
    "cbor" => BinaryCodecs.CborEncode(node),
    _ => throw new NotSupportedException(format)
};
JsonNode Deserialize(byte[] bytes,string format)
{
    if(format=="messagepack")return BinaryCodecs.MessagePackDecode(bytes);
    if(format=="cbor")return BinaryCodecs.CborDecode(bytes);
    var parsed=JsonNode.Parse(bytes)??throw new InvalidDataException("Empty document");
    return format switch {
        "json-pretty" or "json" => parsed,
        "json-short" => Rename(parsed,longKeys),
        "json-positional" => Unpositional(parsed),
        _ => throw new NotSupportedException(format)
    };
}
JsonNode Rename(JsonNode node,Dictionary<string,string> names)
{
    if(node is JsonObject obj) {var o=new JsonObject();foreach(var kv in obj)o[names.GetValueOrDefault(kv.Key,kv.Key)]=kv.Value is null?null:Rename(kv.Value,names);return o;}
    if(node is JsonArray arr){var a=new JsonArray();foreach(var child in arr)a.Add(child is null?null:Rename(child,names));return a;}
    return node.DeepClone();
}
JsonNode Positional(JsonNode node)
{
    if(node is JsonObject obj) {
        var pairs=new JsonArray();
        foreach(var kv in obj) { int ix=Array.IndexOf(keyNames,kv.Key); JsonNode key=ix>=0 ? JsonValue.Create(ix)! : JsonValue.Create(kv.Key)!; pairs.Add(new JsonArray(key,kv.Value is null?null:Positional(kv.Value))); }
        return new JsonArray("@map",pairs);
    }
    if(node is JsonArray arr){var a=new JsonArray();foreach(var child in arr)a.Add(child is null?null:Positional(child));return a;}
    return node.DeepClone();
}
JsonNode Unpositional(JsonNode node)
{
    if(node is JsonArray a && a.Count==2 && a[0] is JsonValue v && v.TryGetValue<string>(out var tag) && tag=="@map") {
        var o=new JsonObject();
        foreach(var pair in (JsonArray)a[1]!) {
            var p=(JsonArray)pair!;
            string key=p[0] is JsonValue x && x.TryGetValue<int>(out var n) ? keyNames[n] : p[0]!.GetValue<string>();
            o[key]=p[1] is null?null:Unpositional(p[1]!);
        }
        return o;
    }
    if(node is JsonArray arr){var result=new JsonArray();foreach(var child in arr)result.Add(child is null?null:Unpositional(child));return result;}
    return node.DeepClone();
}
static byte[] Compress(byte[] payload,string name)
{
    if(name=="none")return payload;
    if(name.StartsWith("zstd-")) {using var compressor=new ZstdSharp.Compressor(int.Parse(name[5..]));return compressor.Wrap(payload).ToArray();}
    var algorithm=name.Split('-')[0];
    CompressionLevel level=name.EndsWith("-fast") ? CompressionLevel.Fastest : name.EndsWith("-small") ? CompressionLevel.SmallestSize : CompressionLevel.Optimal;
    using var dst=new MemoryStream();
    using(Stream s=algorithm switch {
        "gzip" => new GZipStream(dst,level,true),
        "deflate" => new DeflateStream(dst,level,true),
        "zlib" => new ZLibStream(dst,level,true),
        "brotli" => new BrotliStream(dst,level,true),
        _ => throw new NotSupportedException(name)
    })s.Write(payload);
    return dst.ToArray();
}
static byte[] Expand(byte[] payload,string name,int maxBytes)
{
    if(name=="none") {if(payload.Length>maxBytes)throw new InvalidDataException("Size limit");return payload;}
    if(name.StartsWith("zstd-")) {using var decompressor=new ZstdSharp.Decompressor();var output=decompressor.Unwrap(payload).ToArray(); if(output.Length>maxBytes)throw new InvalidDataException("Size limit (post-decompression only; NOT safe for untrusted input)");return output;}
    var algorithm=name.Split('-')[0];
    using var src=new MemoryStream(payload);
    using Stream stream=algorithm switch {
        "gzip" => new GZipStream(src,CompressionMode.Decompress),
        "deflate" => new DeflateStream(src,CompressionMode.Decompress),
        "zlib" => new ZLibStream(src,CompressionMode.Decompress),
        "brotli" => new BrotliStream(src,CompressionMode.Decompress),
        _ => throw new NotSupportedException(name)
    };
    using var dst=new MemoryStream();
    var buffer=new byte[8192];int read;
    while((read=stream.Read(buffer))>0) {if(dst.Length+read>maxBytes)throw new InvalidDataException("Decompression limit");dst.Write(buffer,0,read);}
    return dst.ToArray();
}
static byte[] Encode(byte[] payload,string name) => name switch {
    "binary" => payload,
    "base45" => Encoding.ASCII.GetBytes(Base45.Encode(payload)),
    "base64url" => Encoding.ASCII.GetBytes(Convert.ToBase64String(payload).TrimEnd('=').Replace('+','-').Replace('/','_')),
    _ => throw new NotSupportedException(name)
};
static byte[] Decode(byte[] payload,string name)
{
    if(name=="binary")return payload;
    if(name=="base45")return Base45.Decode(Encoding.ASCII.GetString(payload));
    if(name!="base64url")throw new NotSupportedException(name);
    string s=Encoding.ASCII.GetString(payload).Replace('-','+').Replace('_','/');
    return Convert.FromBase64String(s.PadRight((s.Length+3)/4*4,'='));
}

static class Base45
{
    const string Alphabet="0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ $%*+-./:";
    public static string Encode(ReadOnlySpan<byte> input)
    {
        var text=new StringBuilder((input.Length*3+1)/2);
        int i=0;
        for(;i+1<input.Length;i+=2)
        {
            int v=(input[i]<<8)|input[i+1];
            text.Append(Alphabet[v%45]);text.Append(Alphabet[(v/45)%45]);text.Append(Alphabet[v/2025]);
        }
        if(i<input.Length) {int v=input[i];text.Append(Alphabet[v%45]);text.Append(Alphabet[v/45]);}
        return text.ToString();
    }
    public static byte[] Decode(string input)
    {
        if(input.Length%3==1)throw new FormatException("Invalid Base45 length");
        using var output=new MemoryStream();
        int i=0;
        for(;i+2<input.Length;i+=3)
        {
            int v=Digit(input[i])+45*Digit(input[i+1])+2025*Digit(input[i+2]);
            if(v>65535)throw new FormatException("Invalid Base45 value");
            output.WriteByte((byte)(v>>8));output.WriteByte((byte)v);
        }
        if(i<input.Length) {
            int v=Digit(input[i])+45*Digit(input[i+1]);
            if(v>255)throw new FormatException("Invalid Base45 tail");
            output.WriteByte((byte)v);
        }
        return output.ToArray();
    }
    static int Digit(char c) {int i=Alphabet.IndexOf(c);return i<0?throw new FormatException("Invalid Base45 digit"):i;}
}
