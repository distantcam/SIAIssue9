namespace SIAIssue9;

public record ExternalObject(int Id)
{
    public string Value { get; set; } = "";
}

public interface IExternalService
{
    ExternalObject? GetExternalObject(int externalObjectId);
    int CreateNewExternalObject();
    void UpdateExternalObject(int externalObjectId, string value);
}

// This is a wrapper around a 3rd party service
public class ExternalService : IExternalService
{
    private readonly List<ExternalObject> _externalObjects;

    public ExternalService()
    {
        _externalObjects = [new(0) { Value = "template_[MARKER]" }];
    }

    public int CreateNewExternalObject()
    {
        var newExternalObject = new ExternalObject(_externalObjects.Count);
        _externalObjects.Add(newExternalObject);
        return newExternalObject.Id;
    }

    public ExternalObject? GetExternalObject(int externalObjectId)
    {
        return externalObjectId < _externalObjects.Count
            ? _externalObjects[externalObjectId]
            : null;
    }

    public void UpdateExternalObject(int externalObjectId, string value)
    {
        _externalObjects[externalObjectId].Value = value;
    }
}

public class DoThings
{
    // Would come from DI
    private readonly IExternalService _externalService = new ExternalService();

    private int CopyTemplate(int templateExternalObjectId)
    {
        var template = _externalService.GetExternalObject(templateExternalObjectId)
            ?? throw new Exception("Bad template id");

        var newExternalObjectId = _externalService.CreateNewExternalObject();

        _externalService.UpdateExternalObject(newExternalObjectId, template.Value);

        return newExternalObjectId;
    }

    private void SetMarker(int newExternalObjectId, string marker)
    {
        var externalObject = _externalService.GetExternalObject(newExternalObjectId)
            ?? throw new Exception("Bad id");
        externalObject.Value = externalObject.Value.Replace("[MARKER]", marker);
    }

    public void DoStuff()
    {
        var newExternalObjectId = CopyTemplate(0);

        SetMarker(newExternalObjectId, "Marker Updated");
    }
}
