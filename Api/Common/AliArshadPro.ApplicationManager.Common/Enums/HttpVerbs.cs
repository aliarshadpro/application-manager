namespace AliArshadPro.ApplicationManager.Common.Enums;

public enum HttpVerbs
{
    [Description("GET")]
    Get,
    [Description("POST")]
    Post,
    [Description("PUT")]
    Put,
    [Description("DELETE")]
    Delete,
    [Description("PATCH")]
    Patch,
    [Description("HEAD")]
    Head,
    [Description("OPTIONS")]
    Options,
    [Description("CONNECT")]
    Connect,
    [Description("TRACE")]
    Trace,
    [Description("MERGE")] 
    Merge,
    [Description("OTHER")]
    Other,
    [Description("UNKNOWN")]
    Unknown
}