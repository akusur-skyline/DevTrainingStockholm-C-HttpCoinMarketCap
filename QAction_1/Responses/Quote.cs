namespace Skyline.Protocol.Responses
{
    using Newtonsoft.Json;

    /// <summary>
    /// Represents market metrics in one quote currency.
    /// </summary>
    public sealed class Quote
    {
        /// <summary>Gets the quote currency identifier.</summary>
        [JsonProperty("id")]
        public string Id { get; private set; }

        /// <summary>Gets the quote currency symbol.</summary>
        [JsonProperty("symbol")]
        public string Symbol { get; private set; }

        /// <summary>Gets the price in the quote currency.</summary>
        [JsonProperty("price")]
        public double? Price { get; private set; }

        /// <summary>Gets the 24-hour trading volume.</summary>
        [JsonProperty("volume_24h")]
        public double? Volume24H { get; private set; }

        /// <summary>Gets the centralized-exchange 24-hour volume.</summary>
        [JsonProperty("cex_volume_24h")]
        public double? CentralizedExchangeVolume24H { get; private set; }

        /// <summary>Gets the decentralized-exchange 24-hour volume.</summary>
        [JsonProperty("dex_volume_24h")]
        public double? DecentralizedExchangeVolume24H { get; private set; }

        /// <summary>Gets the 24-hour volume change.</summary>
        [JsonProperty("volume_change_24h")]
        public double? VolumeChange24H { get; private set; }

        /// <summary>Gets the one-hour price percentage change.</summary>
        [JsonProperty("percent_change_1h")]
        public double? PercentChange1H { get; private set; }

        /// <summary>Gets the 24-hour price percentage change.</summary>
        [JsonProperty("percent_change_24h")]
        public double? PercentChange24H { get; private set; }

        /// <summary>Gets the seven-day price percentage change.</summary>
        [JsonProperty("percent_change_7d")]
        public double? PercentChange7D { get; private set; }

        /// <summary>Gets the 30-day price percentage change.</summary>
        [JsonProperty("percent_change_30d")]
        public double? PercentChange30D { get; private set; }

        /// <summary>Gets the 60-day price percentage change.</summary>
        [JsonProperty("percent_change_60d")]
        public double? PercentChange60D { get; private set; }

        /// <summary>Gets the 90-day price percentage change.</summary>
        [JsonProperty("percent_change_90d")]
        public double? PercentChange90D { get; private set; }

        /// <summary>Gets the market capitalization.</summary>
        [JsonProperty("market_cap")]
        public double? MarketCap { get; private set; }

        /// <summary>Gets the market capitalization dominance.</summary>
        [JsonProperty("market_cap_dominance")]
        public double? MarketCapDominance { get; private set; }

        /// <summary>Gets the fully diluted market capitalization.</summary>
        [JsonProperty("fully_diluted_market_cap")]
        public double? FullyDilutedMarketCap { get; private set; }

        /// <summary>Gets the minted market capitalization.</summary>
        [JsonProperty("minted_market_cap")]
        public double? MintedMarketCap { get; private set; }

        /// <summary>Gets the total value locked, when available.</summary>
        [JsonProperty("tvl")]
        public double? Tvl { get; private set; }

        /// <summary>Gets the last update timestamp as supplied by the API.</summary>
        [JsonProperty("last_updated")]
        public string LastUpdated { get; private set; }
    }
}
