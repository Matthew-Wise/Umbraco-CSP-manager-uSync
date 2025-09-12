using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Cache;
using Umbraco.Cms.Core.Strings;
using Umbraco.Community.CSPManager.Models;
using Umbraco.Community.CSPManager.Services;


namespace Umbraco.Community.CSPManager.uSync.Handlers;

[SyncHandler("CspDefinitionHandler", "CSP", "CspDefinitions", 3000, Icon = "icon-shield")]
public class CspDefinitionHandler : SyncHandlerRoot<CspDefinition, CspDefinition>, ISyncHandler
{
    private readonly ICspService _cspService;

    public override string Group => "Settings";

    public CspDefinitionHandler(
        ILogger<CspDefinitionHandler> logger,
        AppCaches appCaches,
        IShortStringHelper shortStringHelper,
        SyncFileService syncFileService,
        uSyncEventService mutexService,
        uSyncConfigService uSyncConfig,
        ISyncItemFactory itemFactory,
        ICspService cspService)
        : base(logger, appCaches, shortStringHelper, syncFileService, mutexService, uSyncConfig, itemFactory)
    {
        _cspService = cspService;
    }

    /// <summary>
    ///  can be called - if uSync.Complete is attempting to delete items that might not exist on the target. 
    ///  we can ignore this, if the things are not directly pushed - normal syncs when things get deleted will 
    ///  produce the 'empty' files that delete things.
    /// </summary>
    protected override IEnumerable<uSyncAction> DeleteMissingItems(CspDefinition parent, IEnumerable<Guid> keysToKeep, bool reportOnly)
        => [];

    /// <summary>
    ///  return child items - if there are none, return an empty list
    /// </summary>
    protected override IEnumerable<CspDefinition> GetChildItems(CspDefinition parent)
    {
        if (parent != null) return [];

        return [_cspService.GetCspDefinition(true), _cspService.GetCspDefinition(false)];
    }

    /// <summary>
    ///  returns any folders - we don't have any so just return an empty list
    /// </summary>
    protected override IEnumerable<CspDefinition> GetFolders(CspDefinition parent) => [];

    // fetches it from a service. 
    protected override CspDefinition GetFromService(CspDefinition item)
        => _cspService.GetCspDefinition(item.IsBackOffice);

    /// <summary>
    ///  name doesn't really matter, its what is shown via the ui, if there isn't one, the id is fine.
    /// </summary>
    protected override string GetItemName(CspDefinition item) => item.Id.ToString();
}
