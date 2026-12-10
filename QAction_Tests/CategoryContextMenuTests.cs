extern alias RefreshAction;

namespace Skyline.Protocol.Tests
{
    using System;
    using System.IO;
    using System.Xml;

    using Microsoft.VisualStudio.TestTools.UnitTesting;
    using Moq;

    using Skyline.DataMiner.Scripting;

    [TestClass]
    public class CategoryContextMenuTests
    {
        [DataTestMethod]
        [DataRow("")]
        [DataRow(" ")]
        [DataRow(null)]
        public void Run_RefreshWithoutValidKey_DoesNotWriteParameters(string key)
        {
            var protocol = new Mock<SLProtocol>();

            RefreshAction::QAction.Run(protocol.Object, new[] { "user", "Refresh", key });

            protocol.Verify(p => p.SetParameter(It.IsAny<int>(), It.IsAny<object>()), Times.Never);
        }

        [TestMethod]
        public void Run_UnsupportedAction_DoesNotWriteParameters()
        {
            var protocol = new Mock<SLProtocol>();

            RefreshAction::QAction.Run(protocol.Object, new[] { "user", "DeleteSelectedRows", "category" });

            protocol.Verify(p => p.SetParameter(It.IsAny<int>(), It.IsAny<object>()), Times.Never);
        }
    }
}
