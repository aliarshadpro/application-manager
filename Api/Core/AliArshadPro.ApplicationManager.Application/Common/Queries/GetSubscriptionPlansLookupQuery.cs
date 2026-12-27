using AliArshadPro.ApplicationManager.Application.Common.Dto;
using AliArshadPro.ApplicationManager.Common.Models.Responses;

namespace AliArshadPro.ApplicationManager.Application.Common.Queries;

public record GetSubscriptionPlansLookupQuery : IQuery<Response<List<LookupDto>>>;