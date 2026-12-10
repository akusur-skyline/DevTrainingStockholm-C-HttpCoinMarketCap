namespace Skyline.Protocol.Responses
{
    using System.Collections.Generic;

    using Newtonsoft.Json;
    using Skyline.DataMiner.Scripting;

    /// <summary>
    /// Represents category metadata and aggregate market metrics.
    /// </summary>
    public class Category
    {
        /// <summary>Gets the category identifier.</summary>
        [JsonProperty("id")]
        public string Id { get; private set; }

        /// <summary>Gets the category name.</summary>
        [JsonProperty("name")]
        public string Name { get; private set; }

        /// <summary>Gets the category title.</summary>
        [JsonProperty("title")]
        public string Title { get; private set; }

        /// <summary>Gets the category description.</summary>
        [JsonProperty("description")]
        public string Description { get; private set; }

        /// <summary>Gets the number of tokens.</summary>
        [JsonProperty("num_tokens")]
        public double? NumberOfTokens { get; private set; }

        /// <summary>Gets the average price change.</summary>
        [JsonProperty("avg_price_change")]
        public double? AveragePriceChange { get; private set; }

        /// <summary>Gets the aggregate market capitalization.</summary>
        [JsonProperty("market_cap")]
        public double? MarketCap { get; private set; }

        /// <summary>Gets the market capitalization change.</summary>
        [JsonProperty("market_cap_change")]
        public double? MarketCapChange { get; private set; }

        /// <summary>Gets the trading volume.</summary>
        [JsonProperty("volume")]
        public double? Volume { get; private set; }

        /// <summary>Gets the trading volume change.</summary>
        [JsonProperty("volume_change")]
        public double? VolumeChange { get; private set; }

        /// <summary>Gets the last update timestamp as supplied by the API.</summary>
        [JsonProperty("last_updated")]
        public string LastUpdated { get; private set; }

        public CategoriesQActionRow ToQActionRow()
		{
			return new CategoriesQActionRow
			{
				Categoriesindex_1101 = Id,
				Categoriesname_1102 = Name ?? string.Empty,
				Categoriestitle_1103 = Title ?? string.Empty,
				Categoriestokencount_1104 = NumberOfTokens,
				Categoriesmarketcapusd_1105 = MarketCap,
				Categoriesvolume24husd_1106 = Volume,
				Categorieschange24h_1107 = AveragePriceChange,
			};
		}
	}

    /// <summary>
    /// Represents a selected category including its constituent coins.
    /// </summary>
    public sealed class CategoryDetails : Category
    {
        /// <summary>Gets the cryptocurrencies in this category.</summary>
        [JsonProperty("coins")]
        public List<Cryptocurrency> Coins { get; private set; }
    }
}
