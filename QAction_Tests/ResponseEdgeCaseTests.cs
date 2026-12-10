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
    public class ResponseEdgeCaseTests
    {
        [DataTestMethod]
        [DataRow("{\"data\":[{\"id\":1,\"quote\":42}]}")]
        [DataRow("{\"data\":[{\"id\":1,\"quote\":[{}]}]}")]
        [DataRow("{\"data\":[{\"id\":1,\"quote\":[null]}]}")]
        public void ParseLatestListings_InvalidQuotes_ThrowsJsonException(string json)
        {
            Assert.ThrowsException<JsonSerializationException>(() => ResponseParser.ParseLatestListings(json));
        }

        [TestMethod]
        public void ParseLatestListings_MultipleCurrencies_SelectsBySymbolNotPosition()
        {
            var listings = ResponseParser.ParseLatestListings("{\"data\":[{\"id\":1,\"quote\":[{\"symbol\":\"EUR\",\"price\":2},{\"symbol\":\"USD\",\"price\":3}]}]}");

            Assert.AreEqual(2d, listings[0].Quote["EUR"].Price.Value);
            Assert.AreEqual(3d, listings[0].Quote["USD"].Price.Value);
        }

        [TestMethod]
        public void ParseLatestListings_ApiErrorWithData_RejectsResponse()
        {
            Assert.ThrowsException<InvalidDataException>(() => ResponseParser.ParseLatestListings("{\"data\":[],\"status\":{\"error_code\":1001}}"));
        }

        [TestMethod]
        public void Run_MissingUsdQuote_PreservesUnsetNumbersAndTimestamp()
        {
            var protocol = new Mock<SLProtocolExt>();
            protocol.Setup(p => p.GetTriggerParameter()).Returns(Parameter.latestlistingsresponse);
            protocol.Setup(p => p.GetParameter(Parameter.latestlistingsstatus)).Returns("200");
            protocol.Setup(p => p.GetParameter(Parameter.latestlistingsresponse)).Returns("{\"data\":[{\"id\":1}]}");
            List<object[]> actualRows = null;
            protocol.Setup(p => p.FillArray(Parameter.Latestlistings.tablePid, It.IsAny<List<object[]>>(), NotifyProtocol.SaveOption.Full))
                .Callback<int, List<object[]>, NotifyProtocol.SaveOption>((id, rows, option) => actualRows = rows);

            QAction.Run(protocol.Object);

            Assert.IsNotNull(actualRows);
            Assert.AreEqual(String.Empty, actualRows[0][1]);
            Assert.IsNull(actualRows[0][4]);
            Assert.AreEqual(String.Empty, actualRows[0][8]);
        }

        [DataTestMethod]
        [DataRow("HTTP/1.1 500 Error", "{}")]
        [DataRow("", "{}")]
        [DataRow("200", "")]
        [DataRow("200", "null")]
        [DataRow("200", "{")]
        public void Run_UnsuccessfulOrInvalidResponse_DoesNotReplaceTable(string status, string response)
        {
            var protocol = new Mock<SLProtocolExt>();
            protocol.Setup(p => p.GetTriggerParameter()).Returns(Parameter.latestlistingsresponse);
            protocol.Setup(p => p.GetParameter(Parameter.latestlistingsstatus)).Returns(status);
            protocol.Setup(p => p.GetParameter(Parameter.latestlistingsresponse)).Returns(response);

            QAction.Run(protocol.Object);

            protocol.Verify(p => p.FillArray(It.IsAny<int>(), It.IsAny<List<object[]>>(), It.IsAny<NotifyProtocol.SaveOption>()), Times.Never);
        }

        [TestMethod]
        public void Run_EmptyListings_ReplacesTableWithEmptyRows()
        {
            var protocol = new Mock<SLProtocolExt>();
            protocol.Setup(p => p.GetTriggerParameter()).Returns(Parameter.latestlistingsresponse);
            protocol.Setup(p => p.GetParameter(Parameter.latestlistingsstatus)).Returns("200");
            protocol.Setup(p => p.GetParameter(Parameter.latestlistingsresponse)).Returns("{\"data\":[]}");
            List<object[]> actualRows = null;
            protocol.Setup(p => p.FillArray(Parameter.Latestlistings.tablePid, It.IsAny<List<object[]>>(), NotifyProtocol.SaveOption.Full))
                .Callback<int, List<object[]>, NotifyProtocol.SaveOption>((id, rows, option) => actualRows = rows);

            QAction.Run(protocol.Object);

            Assert.IsNotNull(actualRows);
            Assert.AreEqual(0, actualRows.Count);
        }
    }
}
