using AliArshadPro.ApplicationManager.Application.Proxy.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Proxy.Queries;

public sealed record GetProxyRoutesQuery() : IQuery<Response<List<ProxyRouteDto>>>;