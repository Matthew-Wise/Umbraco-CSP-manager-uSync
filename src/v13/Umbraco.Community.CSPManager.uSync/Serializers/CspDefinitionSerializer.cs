using System.Xml.Linq;
using Microsoft.Extensions.Logging;
using Umbraco.Community.CSPManager.Models;
using Umbraco.Community.CSPManager.Services;

namespace Umbraco.Community.CSPManager.uSync.Serializers;

[SyncSerializer("f8c88eea-50c1-4146-95e9-a3c148339aea", "Csp Manager Serializer", "CspManager")]
public class CspDefinitionSerializer : SyncSerializerRoot<CspDefinition>, ISyncSerializer<CspDefinition>
{
    private readonly ICspService _cspService;

    public CspDefinitionSerializer(
        ILogger<CspDefinitionSerializer> logger,
        ICspService cspService) : base(logger)
    {
        _cspService = cspService;
    }

    /// <summary>
    ///  delete - you can't delete the csp definitions, so we just ignore this.
    /// </summary>
    /// <param name="item"></param>
    public override void DeleteItem(CspDefinition item)
    { }

    public override CspDefinition FindItem(int id) => null;
    public override CspDefinition FindItem(Guid key) => null;

    public override CspDefinition FindItem(string alias)
        => _cspService.GetCspDefinition(alias.Equals("backoffice", StringComparison.InvariantCultureIgnoreCase));

    public override string ItemAlias(CspDefinition item) => item.IsBackOffice ? "backoffice" : "front-end";

    public override Guid ItemKey(CspDefinition item) => item.Id;

    /// <summary>
    ///  these values are async in v16. but in v13 they are not. 
    /// </summary>
    public override void SaveItem(CspDefinition item)
    {
        _cspService.SaveCspDefinitionAsync(item).Wait();
    }

    protected override SyncAttempt<CspDefinition> DeserializeCore(XElement node, SyncSerializerOptions options)
    {
        // find item is a base class method it will look for the item by key and alias.
        var item = FindItem(node);
        if (item is null)
        {
            // assuming the two CspDefinition's exist - as we can't create them here?
            return SyncAttempt<CspDefinition>.Fail(node.GetAlias(), ChangeType.Fail, "Cannot find CSPDefinition ?");
        }

        var infoNode = node.Element("Info");
        if (infoNode is null)
        {
            return SyncAttempt<CspDefinition>.Fail(node.GetAlias(), ChangeType.Fail, "No Info node");
        }
        item.Enabled = infoNode.Element("Enabled").ValueOrDefault(false); // default to false
        item.ReportOnly = infoNode.Element("ReportOnly").ValueOrDefault(false); // default to false
        item.ReportUri = infoNode.Element("ReportUri").ValueOrDefault(string.Empty);

        item.Sources = DeserializeSources(node, options);

        return SyncAttempt<CspDefinition>.Succeed(ItemAlias(item), item, ChangeType.Import, []);
    }

    private static List<CspDefinitionSource> DeserializeSources(XElement node, SyncSerializerOptions options)
    {
        var sources = new List<CspDefinitionSource>();
        var sourcesNode = node.Element("Sources");
        if (sourcesNode is null)
            return sources;

        foreach (var sourceNode in sourcesNode.Elements("Source"))
        {
            var source = new CspDefinitionSource
            {
                DefinitionId = sourceNode.Attribute("definitionId").ValueOrDefault(Guid.Empty),
                Source = sourceNode.Element("Value").ValueOrDefault(string.Empty),
                Directives = sourceNode.Element("Directives")?.Elements("Directive").Select(x => x.Value).ToList() ?? []
            };
            sources.Add(source);
        }
        return sources;
    }

    protected override SyncAttempt<XElement> SerializeCore(CspDefinition item, SyncSerializerOptions options)
    {
        var alias = ItemAlias(item);

        var node = new XElement(ItemType,
            new XAttribute("Key", item.Id),
            new XAttribute("Alias", alias));

        var info = new XElement("Info",
            new XElement("IsBackOffice", item.IsBackOffice),
            new XElement("Enabled", item.Enabled),
            new XElement("ReportOnly", item.ReportOnly),
            new XElement("ReportUri", item.ReportUri ?? string.Empty)
        );

        node.Add(info);
        node.Add(SerializeSources(item, options));

        return SyncAttempt<XElement>.Succeed(alias, node, ChangeType.Export, []);
    }

    private static XElement SerializeSources(CspDefinition item, SyncSerializerOptions options)
    {
        // you can do this, turn the item in to a xelement, or you could just serialize it all in json
        // and get it back, the diffrence if the xml lets you have better change tracking in the uSync ui.
        // but if you just want to blob it inand out the json line is way easier. 

        var sources = new XElement("Sources");
        foreach (CspDefinitionSource source in item.Sources)
        {
            var sourceNode = new XElement("Source",
                new XAttribute("definitionId", source.DefinitionId),
                new XElement("Value", source.Source));

            var directives = new XElement("Directives");

            foreach (var directive in source.Directives)
            {
                directives.Add(new XElement("Directive", directive));
            }

            sourceNode.Add(directives);
            sources.Add(sourceNode);
        }
        return sources;
    }
}