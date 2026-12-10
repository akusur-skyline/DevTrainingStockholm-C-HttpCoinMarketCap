namespace Skyline.Protocol.Responses
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    internal sealed class QuoteConverter : JsonConverter
    {
        public override bool CanWrite => false;

        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(Dictionary<string, Quote>);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JToken token = JToken.Load(reader);
            if (token.Type == JTokenType.Null)
            {
                return null;
            }

            if (token.Type == JTokenType.Object)
            {
                return token.ToObject<Dictionary<string, Quote>>(serializer);
            }

            if (token.Type != JTokenType.Array)
            {
                throw new JsonSerializationException("CoinMarketCap quotes must be an object or array.");
            }

            var quotes = token.ToObject<List<Quote>>(serializer);
            if (quotes.Any(quote => String.IsNullOrWhiteSpace(quote?.Symbol)))
            {
                throw new JsonSerializationException("A CoinMarketCap array quote did not contain a currency symbol.");
            }

            return quotes.ToDictionary(quote => quote.Symbol, StringComparer.Ordinal);
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotSupportedException("The default serializer writes quote dictionaries.");
        }
    }
}
