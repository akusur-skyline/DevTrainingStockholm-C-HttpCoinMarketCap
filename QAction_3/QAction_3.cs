using System;
using System.Globalization;

using Skyline.DataMiner.Scripting;
using Skyline.DataMiner.Utils.Table.ContextMenu;

/// <summary>
/// DataMiner QAction Class: Refresh a Selected CoinMarketCap Category.
/// </summary>
public static class QAction
{
    /// <summary>
    /// The QAction entry point.
    /// </summary>
    /// <param name="protocol">Link with SLProtocol process.</param>
    /// <param name="contextData">Selected category context-menu data.</param>
    public static void Run(SLProtocol protocol, object contextData)
    {
        try
        {
            var contextMenu = new CategoryContextMenu(protocol, contextData);
            protocol.Log($"QA{protocol.QActionID}|Run|Triggered by parameter {protocol.GetTriggerParameter()} and context menu action {string.Join(", ", contextMenu.Data)}.", LogType.Information, LogLevel.NoLogging);
            contextMenu.ProcessContextMenuAction();
        }
        catch (Exception ex)
        {
            protocol.Log($"QA{protocol.QActionID}|Run|Exception thrown:{Environment.NewLine}{ex}", LogType.Error, LogLevel.NoLogging);
        }
    }
}

internal enum CategoryAction
{
    Refresh,
}

internal sealed class CategoryContextMenu : ContextMenu<CategoryAction>
{
    public CategoryContextMenu(SLProtocol protocol, object contextData)
        : base(protocol, contextData, Parameter.Categories.tablePid)
    {
    }

    public override void ProcessContextMenuAction()
    {
        if (Action != CategoryAction.Refresh)
        {
            Protocol.Log($"QA{Protocol.QActionID}|ProcessContextMenuAction|Unsupported action '{ActionRaw}'.", LogType.Error, LogLevel.NoLogging);
            return;
        }

        if (Data == null || Data.Length == 0 || String.IsNullOrWhiteSpace(Data[Data.Length - 1]))
        {
            Protocol.Log($"QA{Protocol.QActionID}|ProcessContextMenuAction|Refresh requires one selected category.", LogType.Error, LogLevel.NoLogging);
            return;
        }

        string categoryId = Data[Data.Length - 1];
        string requestUrl = "v1/cryptocurrency/category?id=" + Uri.EscapeDataString(categoryId);
        Protocol.SetParameter(Parameter.categoryrequesturl, requestUrl);
    }
}
