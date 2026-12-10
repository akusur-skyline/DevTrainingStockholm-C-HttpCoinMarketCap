namespace Skyline.Protocol.Responses
{
    using Newtonsoft.Json;

    /// <summary>
    /// Represents a CoinMarketCap response envelope.
    /// </summary>
    /// <typeparam name="T">The endpoint's data type.</typeparam>
    public sealed class ApiResponse<T>
    {
        /// <summary>Gets the endpoint data.</summary>
        [JsonProperty("data")]
        public T Data { get; private set; }

        /// <summary>Gets the request status.</summary>
        [JsonProperty("status")]
        public ResponseStatus Status { get; private set; }
    }

    /// <summary>
    /// Represents CoinMarketCap request status and usage metadata.
    /// </summary>
    public sealed class ResponseStatus
    {
        /// <summary>Gets the response timestamp as supplied by the API.</summary>
        [JsonProperty("timestamp")]
        public string Timestamp { get; private set; }

        /// <summary>Gets the API error code, or zero on success.</summary>
        [JsonProperty("error_code")]
        public int? ErrorCode { get; private set; }

        /// <summary>Gets the API error description.</summary>
        [JsonProperty("error_message")]
        public string ErrorMessage { get; private set; }

        /// <summary>Gets the request processing time.</summary>
        [JsonProperty("elapsed")]
        public double? Elapsed { get; private set; }

        /// <summary>Gets the number of credits consumed.</summary>
        [JsonProperty("credit_count")]
        public int? CreditCount { get; private set; }

        /// <summary>Gets any additional API notice.</summary>
        [JsonProperty("notice")]
        public string Notice { get; private set; }

        /// <summary>Gets the total available record count.</summary>
        [JsonProperty("total_count")]
        public int? TotalCount { get; private set; }
    }
}
