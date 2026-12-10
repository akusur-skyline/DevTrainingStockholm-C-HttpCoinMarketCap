namespace Skyline.Protocol.Responses
{
    using Newtonsoft.Json;

    /// <summary>
    /// Represents the blockchain platform hosting a token.
    /// </summary>
    public sealed class Platform
    {
        /// <summary>Gets the platform identifier.</summary>
        [JsonProperty("id")]
        public string Id { get; private set; }

        /// <summary>Gets the platform name.</summary>
        [JsonProperty("name")]
        public string Name { get; private set; }

        /// <summary>Gets the platform symbol.</summary>
        [JsonProperty("symbol")]
        public string Symbol { get; private set; }

        /// <summary>Gets the platform URL slug.</summary>
        [JsonProperty("slug")]
        public string Slug { get; private set; }

        /// <summary>Gets the token contract address.</summary>
        [JsonProperty("token_address")]
        public string TokenAddress { get; private set; }
    }
}
