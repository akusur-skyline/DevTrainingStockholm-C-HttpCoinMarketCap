namespace Skyline.Protocol.Responses
{
    using System.Collections.Generic;

    using Newtonsoft.Json;

    /// <summary>
    /// Represents a cryptocurrency in listings or category responses.
    /// </summary>
    public sealed class Cryptocurrency
    {
        /// <summary>Gets the cryptocurrency identifier.</summary>
        [JsonProperty("id")]
        public string Id { get; private set; }

        /// <summary>Gets the cryptocurrency name.</summary>
        [JsonProperty("name")]
        public string Name { get; private set; }

        /// <summary>Gets the ticker symbol.</summary>
        [JsonProperty("symbol")]
        public string Symbol { get; private set; }

        /// <summary>Gets the URL slug.</summary>
        [JsonProperty("slug")]
        public string Slug { get; private set; }

        /// <summary>Gets the CoinMarketCap rank.</summary>
        [JsonProperty("cmc_rank")]
        public double? Rank { get; private set; }

        /// <summary>Gets the number of market pairs.</summary>
        [JsonProperty("num_market_pairs")]
        public double? NumberOfMarketPairs { get; private set; }

        /// <summary>Gets the circulating supply.</summary>
        [JsonProperty("circulating_supply")]
        public double? CirculatingSupply { get; private set; }

        /// <summary>Gets the total supply.</summary>
        [JsonProperty("total_supply")]
        public double? TotalSupply { get; private set; }

        /// <summary>Gets the maximum supply, when available.</summary>
        [JsonProperty("max_supply")]
        public double? MaxSupply { get; private set; }

        /// <summary>Gets market capitalization based on total supply.</summary>
        [JsonProperty("market_cap_by_total_supply")]
        public double? MarketCapByTotalSupply { get; private set; }

        /// <summary>Gets the minted market capitalization.</summary>
        [JsonProperty("minted_market_cap")]
        public double? MintedMarketCap { get; private set; }

        /// <summary>Gets the self-reported circulating supply.</summary>
        [JsonProperty("self_reported_circulating_supply")]
        public double? SelfReportedCirculatingSupply { get; private set; }

        /// <summary>Gets the self-reported market capitalization.</summary>
        [JsonProperty("self_reported_market_cap")]
        public double? SelfReportedMarketCap { get; private set; }

        /// <summary>Gets the total value locked ratio.</summary>
        [JsonProperty("tvl_ratio")]
        public double? TvlRatio { get; private set; }

        /// <summary>Gets whether the supply is unlimited.</summary>
        [JsonProperty("infinite_supply")]
        public bool? InfiniteSupply { get; private set; }

        /// <summary>Gets the API's active flag.</summary>
        [JsonProperty("is_active")]
        public int? IsActive { get; private set; }

        /// <summary>Gets the API's fiat flag.</summary>
        [JsonProperty("is_fiat")]
        public int? IsFiat { get; private set; }

        /// <summary>Gets the listing timestamp as supplied by the API.</summary>
        [JsonProperty("date_added")]
        public string DateAdded { get; private set; }

        /// <summary>Gets the last update timestamp as supplied by the API.</summary>
        [JsonProperty("last_updated")]
        public string LastUpdated { get; private set; }

        /// <summary>Gets the cryptocurrency tags.</summary>
        [JsonProperty("tags")]
        public List<string> Tags { get; private set; }

        /// <summary>Gets the hosting blockchain, when applicable.</summary>
        [JsonProperty("platform")]
        public Platform Platform { get; private set; }

        /// <summary>Gets market quotes keyed by currency symbol.</summary>
        [JsonProperty("quote")]
        [JsonConverter(typeof(QuoteConverter))]
        public Dictionary<string, Quote> Quote { get; private set; }
    }
}
