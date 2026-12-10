namespace Skyline.Protocol.Tests
{
    using System;
    using System.Collections.Generic;
    using System.IO;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Moq;
    using Newtonsoft.Json;

    using Skyline.DataMiner.Scripting;
    using Skyline.Protocol.Responses;

    [TestClass]
    public class ResponseParsingTests
    {
        [TestMethod]
        public void ParseLatestListings_ArrayQuotes_PreservesValuesAndNulls()
        {
            string json = ReadExample("Latest Listings.json");

            var listings = ResponseParser.ParseLatestListings(json);

            Assert.AreEqual(4, listings.Count);
            Assert.AreEqual("1", listings[0].Id);
            Assert.AreEqual(63120.9551166723, listings[0].Quote["USD"].Price.Value);
            Assert.AreEqual("2026-06-19T14:02:00.000Z", listings[0].Quote["USD"].LastUpdated);
            Assert.IsNull(listings[0].Platform);
            Assert.IsNull(listings[1].MaxSupply);
            Assert.AreEqual("Ethereum", listings[1].Platform.Name);
            Assert.AreEqual(0.85231497, listings[3].TvlRatio.Value);
        }

        [TestMethod]
        public void ParseCategories_Example_MapsCategoryMetrics()
        {
            string json = ReadExample("Categories.json");

            var categories = ResponseParser.ParseCategories(json);

            Assert.AreEqual(1, categories.Count);
            Assert.AreEqual("605e2ce9d41eae1066535f7c", categories[0].Id);
            Assert.AreEqual(12d, categories[0].NumberOfTokens.Value);
            Assert.AreEqual(-10.538325849854, categories[0].VolumeChange.Value);
            Assert.AreEqual("2021-11-10T10:35:12.354Z", categories[0].LastUpdated);
        }

        [TestMethod]
        public void ParseCategory_ObjectQuotes_MapsCoins()
        {
            string json = ReadExample("Category.json");

            var category = ResponseParser.ParseCategory(json);

            Assert.AreEqual("169267882822616", category.Id);
            Assert.AreEqual(1, category.Coins.Count);
            Assert.AreEqual(9283.92, category.Coins[0].Quote["USD"].Price.Value);
            Assert.AreEqual(158055024432d, category.Coins[0].MarketCapByTotalSupply.Value);
            Assert.AreEqual(0, category.Coins[0].IsActive.Value);
        }

        [TestMethod]
        public void ParseResponses_AlternateWrappers_RemainSupported()
        {
            var categories = ResponseParser.ParseCategories("{\"data\":{\"categories\":[{\"id\":\"a\"}]}}");
            var category = ResponseParser.ParseCategory("{\"data\":[{\"id\":\"a\",\"coins\":[]}]}");
            var listings = ResponseParser.ParseLatestListings("{\"data\":{\"categories\":[]}}");

            Assert.AreEqual("a", categories[0].Id);
            Assert.AreEqual(0, category.Coins.Count);
            Assert.AreEqual(0, listings.Count);
        }

        [DataTestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow("null")]
        [DataRow("{}")]
        [DataRow("{\"data\":null}")]
        [DataRow("{\"data\":{}}")]
        [DataRow("{\"data\":[null]}")]
        [DataRow("{\"data\":[{}]}")]
        [DataRow("{\"data\":[{\"id\":\" \"}]}")]
        public void ParseLatestListings_InvalidData_RejectsBeforeTableReplacement(string json)
        {
            Assert.ThrowsException<InvalidDataException>(() => ResponseParser.ParseLatestListings(json));
        }

        [TestMethod]
        public void ParseLatestListings_MalformedJson_ThrowsJsonException()
        {
            Assert.ThrowsException<JsonSerializationException>(() => ResponseParser.ParseLatestListings("{"));
        }

        [TestMethod]
        public void ParseLatestListings_NullAndMissingOptionalValues_RemainUnset()
        {
            var listings = ResponseParser.ParseLatestListings("{\"data\":[{\"id\":1,\"quote\":null},{\"id\":2,\"quote\":{\"USD\":{\"price\":null}}}]}");

            Assert.IsNull(listings[0].Quote);
            Assert.IsNull(listings[0].Rank);
            Assert.IsNull(listings[1].Quote["USD"].Price);
        }

        [DataTestMethod]
        [DataRow("{\"data\":{}}")]
        [DataRow("{\"data\":{\"coins\":null}}")]
        [DataRow("{\"data\":{\"coins\":[{}]}}")]
        [DataRow("{\"data\":[]}")]
        public void ParseCategory_InvalidCoins_RejectsResponse(string json)
        {
            Assert.ThrowsException<InvalidDataException>(() => ResponseParser.ParseCategory(json));
        }

        [DataTestMethod]
        [DataRow("{\"data\":[null]}")]
        [DataRow("{\"data\":[{}]}")]
        public void ParseCategories_InvalidRecord_RejectsResponse(string json)
        {
            Assert.ThrowsException<InvalidDataException>(() => ResponseParser.ParseCategories(json));
        }

        [DataTestMethod]
        [DataRow("Latest Listings.json", Parameter.latestlistingsresponse, Parameter.latestlistingsstatus, Parameter.Latestlistings.tablePid, 4, 63120.9551166723)]
        public void Run_CoinExamples_FillsUsdTableValues(string file, int trigger, int status, int table, int count, double price)
        {
            var protocol = CreateProtocol(trigger, status, ReadExample(file));
            List<object[]> actualRows = null;
            protocol.Setup(p => p.FillArray(table, It.IsAny<List<object[]>>(), NotifyProtocol.SaveOption.Full))
                .Callback<int, List<object[]>, NotifyProtocol.SaveOption>((id, rows, option) => actualRows = rows);

            QAction.Run(protocol.Object);

            Assert.IsNotNull(actualRows);
            Assert.AreEqual(count, actualRows.Count);
            Assert.AreEqual("1", actualRows[0][0]);
            Assert.AreEqual(price, actualRows[0][4]);
            CollectionAssert.AreEqual(new[] { "1", "825", "3408", "5176" }, actualRows.ConvertAll(row => (string)row[0]));
            Assert.AreEqual(4140.00782542524, actualRows[3][4]);
        }

        [TestMethod]
        public void Run_CategoryExample_UpdatesOnlySelectedCategoryRow()
        {
            var protocol = CreateProtocol(Parameter.categoryresponse, Parameter.categorystatus, ReadExample("Category.json"));
            string actualKey = null;
            object[] actualRow = null;
            protocol.Setup(p => p.SetRow(Parameter.Categories.tablePid, It.IsAny<string>(), It.IsAny<object[]>()))
                .Callback<int, string, object>((id, key, row) =>
                {
                    actualKey = key;
                    actualRow = (object[])row;
                });

            QAction.Run(protocol.Object);

            Assert.IsNotNull(actualRow);
            Assert.AreEqual("169267882822616", actualKey);
            CollectionAssert.AreEqual(
                new object[] { actualKey, "A16Z Portfolio", "A16Z Portfolio", 12d, 121020662982d, 121020662982d, 0.03 },
                actualRow);
            protocol.Verify(p => p.FillArray(It.IsAny<int>(), It.IsAny<List<object[]>>(), It.IsAny<NotifyProtocol.SaveOption>()), Times.Never);
        }

        [TestMethod]
        public void Run_MultipleCategories_FillsEveryRowInColumnOrder()
        {
            string response = "{\"data\":[{\"id\":\"a\",\"name\":\"First\",\"num_tokens\":2},{\"id\":\"b\",\"title\":\"Second\",\"market_cap\":123}]}";
            var protocol = CreateProtocol(Parameter.categoriesresponse, Parameter.categoriesstatus, response);
            List<object[]> actualRows = null;
            protocol.Setup(p => p.FillArray(Parameter.Categories.tablePid, It.IsAny<List<object[]>>(), NotifyProtocol.SaveOption.Full))
                .Callback<int, List<object[]>, NotifyProtocol.SaveOption>((id, rows, option) => actualRows = rows);

            QAction.Run(protocol.Object);

            Assert.IsNotNull(actualRows);
            Assert.AreEqual(2, actualRows.Count);
            CollectionAssert.AreEqual(new object[] { "a", "First", String.Empty, 2d, null, null, null }, actualRows[0]);
            CollectionAssert.AreEqual(new object[] { "b", String.Empty, "Second", null, 123d, null, null }, actualRows[1]);
        }

        [TestMethod]
        public void Run_CategoriesExample_FillsCategoryTable()
        {
            var protocol = CreateProtocol(Parameter.categoriesresponse, Parameter.categoriesstatus, ReadExample("Categories.json"));
            List<object[]> actualRows = null;
            protocol.Setup(p => p.FillArray(Parameter.Categories.tablePid, It.IsAny<List<object[]>>(), NotifyProtocol.SaveOption.Full))
                .Callback<int, List<object[]>, NotifyProtocol.SaveOption>((id, rows, option) => actualRows = rows);

            QAction.Run(protocol.Object);

            Assert.IsNotNull(actualRows);
            Assert.AreEqual(1, actualRows.Count);
            Assert.AreEqual(12d, actualRows[0][3]);
            Assert.AreEqual(29429241867.031097, actualRows[0][4]);
        }

        [TestMethod]
        public void Run_InvalidListing_DoesNotReplaceExistingTable()
        {
            var protocol = CreateProtocol(Parameter.latestlistingsresponse, Parameter.latestlistingsstatus, "{\"data\":[{}]}");

            QAction.Run(protocol.Object);

            protocol.Verify(p => p.FillArray(It.IsAny<int>(), It.IsAny<List<object[]>>(), It.IsAny<NotifyProtocol.SaveOption>()), Times.Never);
        }

        private static string ReadExample(string name)
        {
            return File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TestData", name));
        }

        private static Mock<SLProtocolExt> CreateProtocol(int trigger, int status, string response)
        {
            var protocol = new Mock<SLProtocolExt>();
            protocol.Setup(p => p.GetTriggerParameter()).Returns(trigger);
            protocol.Setup(p => p.GetParameter(status)).Returns("HTTP/1.1 200 OK");
            protocol.Setup(p => p.GetParameter(trigger)).Returns(response);
            return protocol;
        }
    }
}
