namespace Skyline.Protocol.Responses
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;

    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;

    /// <summary>
    /// Deserializes and validates CoinMarketCap response data before table updates.
    /// </summary>
    public static class ResponseParser
    {
        /// <summary>
        /// Parses the latest listings response, supporting both quote formats.
        /// </summary>
        /// <param name="json">The response body.</param>
        /// <returns>The cryptocurrency listings.</returns>
        public static List<Cryptocurrency> ParseLatestListings(string json)
        {
            var listings = ParseArray<Cryptocurrency>(json);
            ValidateCoins(listings);
            return listings;
        }

        /// <summary>
        /// Parses the categories response.
        /// </summary>
        /// <param name="json">The response body.</param>
        /// <returns>The available categories.</returns>
        public static List<Category> ParseCategories(string json)
        {
            var categories = ParseArray<Category>(json);
            if (categories.Any(category => String.IsNullOrWhiteSpace(category?.Id)))
            {
                throw new InvalidDataException("A CoinMarketCap category did not contain the required 'id' value.");
            }

            return categories;
        }

        /// <summary>
        /// Parses the selected category and validates its coins.
        /// </summary>
        /// <param name="json">The response body.</param>
        /// <returns>The category details.</returns>
        public static CategoryDetails ParseCategory(string json)
        {
            JToken data = GetData(json);
            if (data is JArray categories)
            {
                data = categories.FirstOrDefault();
            }

            if (!(data is JObject))
            {
                throw new InvalidDataException("The selected category response did not contain a category object.");
            }

            var category = data.ToObject<CategoryDetails>(CreateSerializer());
            if (category?.Coins == null)
            {
                throw new InvalidDataException("The selected category response did not contain a coins array.");
            }

            ValidateCoins(category.Coins);
            return category;
        }

        private static List<T> ParseArray<T>(string json)
        {
            JToken data = GetData(json);
            JArray array = data as JArray;
            if (array == null && data is JObject wrapper)
            {
                array = wrapper["categories"] as JArray;
            }

            if (array == null)
            {
                throw new InvalidDataException("The CoinMarketCap response did not contain a data array.");
            }

            return array.ToObject<List<T>>(CreateSerializer());
        }

        private static JToken GetData(string json)
        {
            if (String.IsNullOrWhiteSpace(json))
            {
                throw new InvalidDataException("CoinMarketCap returned an empty response.");
            }

            var response = JsonConvert.DeserializeObject<ApiResponse<JToken>>(json, CreateSettings());
            if (response?.Data == null || response.Data.Type == JTokenType.Null)
            {
                throw new InvalidDataException("The CoinMarketCap response did not contain data.");
            }

            if (response.Status?.ErrorCode != null && response.Status.ErrorCode != 0)
            {
                throw new InvalidDataException("CoinMarketCap reported an API error.");
            }

            return response.Data;
        }

        private static void ValidateCoins(List<Cryptocurrency> coins)
        {
            if (coins.Any(coin => String.IsNullOrWhiteSpace(coin?.Id)))
            {
                throw new InvalidDataException("A CoinMarketCap coin did not contain the required 'id' value.");
            }
        }

        private static JsonSerializer CreateSerializer()
        {
            return JsonSerializer.Create(CreateSettings());
        }

        private static JsonSerializerSettings CreateSettings()
        {
            return new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.None,
                DateParseHandling = DateParseHandling.None,
                MaxDepth = 64,
            };
        }
    }
}
