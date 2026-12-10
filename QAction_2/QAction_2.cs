using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Skyline.DataMiner.Scripting;
using Skyline.Protocol.Responses;

/// <summary>
/// DataMiner QAction Class: Process CoinMarketCap API Responses.
/// </summary>
public static class QAction
{
    /// <summary>
    /// The QAction entry point.
    /// </summary>
    /// <param name="protocol">Link with SLProtocol process.</param>
    public static void Run(SLProtocolExt protocol)
    {
        try
        {
            int triggerParameter = Convert.ToInt32(protocol.GetTriggerParameter(), CultureInfo.InvariantCulture);
            switch (triggerParameter)
            {
                case Parameter.latestlistingsresponse_101:
                case Parameter.Write.getlatestlistings_2:
                    ProcessLatestListings(protocol);
                    break;
                case Parameter.categoriesresponse_111:
                case Parameter.Write.getcategories_3:
                    ProcessCategories(protocol);
                    break;
                case Parameter.categoryresponse_121:
                    ProcessCategory(protocol);
                    break;
                default:
                    protocol.Log($"QA{protocol.QActionID}|Run|Unexpected trigger parameter {triggerParameter}.", LogType.Error, LogLevel.NoLogging);
                    break;
            }
        }
        catch (Exception ex)
        {
            protocol.Log($"QA{protocol.QActionID}|Run|Exception thrown:{Environment.NewLine}{ex}", LogType.Error, LogLevel.NoLogging);
        }
    }

    private static void ProcessLatestListings(SLProtocolExt protocol)
    {
        string response = GetSuccessfulResponse(
            protocol,
            Parameter.latestlistingsstatus,
            Parameter.latestlistingsresponse);

        if (response == null)
        {
            return;
        }

        List<Cryptocurrency> listings = ResponseParser.ParseLatestListings(response);
        var rows = new List<object[]>();

        foreach (Cryptocurrency listing in listings)
        {
            Quote quote = GetUsdQuote(listing);
            rows.Add(new LatestlistingsQActionRow
            {
                Latestlistingsindex_1001 = listing.Id,
                Latestlistingsname_1002 = listing.Name ?? String.Empty,
                Latestlistingssymbol_1003 = listing.Symbol ?? String.Empty,
                Latestlistingsrank_1004 = listing.Rank,
                Latestlistingspriceusd_1005 = quote?.Price,
                Latestlistingsmarketcapusd_1006 = quote?.MarketCap,
                Latestlistingsvolume24husd_1007 = quote?.Volume24H,
                Latestlistingschange24h_1008 = quote?.PercentChange24H,
                Latestlistingslastupdated_1009 = quote?.LastUpdated ?? String.Empty,
            });
        }

        protocol.FillArray(
            Parameter.Latestlistings.tablePid,
            rows,
            NotifyProtocol.SaveOption.Full);
    }

    private static void ProcessCategories(SLProtocolExt protocol)
    {
        string response = GetSuccessfulResponse(
            protocol,
            Parameter.categoriesstatus,
            Parameter.categoriesresponse);
        if (response == null)
        {
            return;
        }

        List<Category> categories = ResponseParser.ParseCategories(response);
        var rows = new List<object[]>();
        foreach (Category category in categories)
        {
            var row = new CategoriesQActionRow
            {
                Categoriesindex_1101 = category.Id,
                Categoriesname_1102 = category.Name ?? String.Empty,
                Categoriestitle_1103 = category.Title ?? String.Empty,
                Categoriestokencount_1104 = category.NumberOfTokens,
                Categoriesmarketcapusd_1105 = category.MarketCap,
                Categoriesvolume24husd_1106 = category.Volume,
                Categorieschange24h_1107 = category.AveragePriceChange,
            };

            rows.Add(row);
        }

        protocol.FillArray(Parameter.Categories.tablePid, rows, NotifyProtocol.SaveOption.Full);
    }

    private static void ProcessCategory(SLProtocolExt protocol)
    {
        string response = GetSuccessfulResponse(
            protocol,
            Parameter.categorystatus,
            Parameter.categoryresponse);
        if (response == null)
        {
            return;
        }

        Category category = ResponseParser.ParseCategory(response);
        var categoryRow = category.ToQActionRow();

        protocol.SetRow(Parameter.Categories.tablePid, category.Id, categoryRow.ToObjectArray());
    }

    private static string GetSuccessfulResponse(SLProtocolExt protocol, int statusParameter, int responseParameter)
    {
        string status = Convert.ToString(protocol.GetParameter(statusParameter), CultureInfo.InvariantCulture);
        if (!HasHttpSuccessStatus(status))
        {
            protocol.Log($"QA{protocol.QActionID}|GetSuccessfulResponse|CoinMarketCap request failed with status '{status}'.", LogType.Error, LogLevel.NoLogging);
            return null;
        }

        string response = Convert.ToString(protocol.GetParameter(responseParameter), CultureInfo.InvariantCulture);
        if (String.IsNullOrWhiteSpace(response))
        {
            protocol.Log($"QA{protocol.QActionID}|GetSuccessfulResponse|CoinMarketCap returned an empty response.", LogType.Error, LogLevel.NoLogging);
            return null;
        }

        return response;
    }

    private static bool HasHttpSuccessStatus(string status)
    {
        if (String.IsNullOrWhiteSpace(status))
        {
            return false;
        }

        string[] statusParts = status.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string statusPart in statusParts)
        {
            if (statusPart == "200")
            {
                return true;
            }
        }

        return false;
    }

    private static Quote GetUsdQuote(Cryptocurrency coin)
    {
        if (coin.Quote != null && coin.Quote.TryGetValue("USD", out Quote quote))
        {
            return quote;
        }

        return null;
    }
}
