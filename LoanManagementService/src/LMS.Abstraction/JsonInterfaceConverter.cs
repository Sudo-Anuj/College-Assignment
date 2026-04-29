using System.Text.Json;
using System.Text.Json.Serialization;

namespace LMS.Serialization
{
    public class InterfaceConverter<TInterface, TConcrete>
        : JsonConverter<TInterface>
        where TConcrete : class, TInterface
    {
        public override TInterface? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            return JsonSerializer.Deserialize<TConcrete>(ref reader, options);
        }

        public override void Write(
            Utf8JsonWriter writer,
            TInterface value,
            JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, (TConcrete)value!, options);
        }
    }
    public class InterfaceListConverter<TInterface, TConcrete>
    : JsonConverter<List<TInterface>>
    where TConcrete : class, TInterface
    {
        public override List<TInterface>? Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options)
        {
            var concreteList = JsonSerializer.Deserialize<List<TConcrete>>(ref reader, options);

            return concreteList?.Cast<TInterface>().ToList();
        }

        public override void Write(
            Utf8JsonWriter writer,
            List<TInterface> value,
            JsonSerializerOptions options)
        {
            var concreteList = value.Cast<TConcrete>().ToList();

            JsonSerializer.Serialize(writer, concreteList, options);
        }
    }
}