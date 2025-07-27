using Maad.Core.ApplicationServices.Queries;
using Sahmie.Core.Domain.Common.Enums.Bank;

namespace Sahmie.Core.RequestResponse.SahmiehCerts.Queries.SahmiehCerts.GetSahmieBankStatus;

public class GetSahmieBankStatusQuery : IQuery<GetSahmieBankStatusResponse>
{
    public string NationalCode { get; set; } 
    public long? SanadNumber { get; set; } 
    public Bank Bank { get; set; } 
}
