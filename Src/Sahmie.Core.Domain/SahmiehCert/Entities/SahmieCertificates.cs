using CompletionInfo.Core.Domain.Common.DomainBusiness;
using CompletionInfo.Core.Domain.Common.Translators;
using CompletionInfo.Core.Domain.Common.ValueObjects.PersonNames;
using CompletionInfo.Core.Domain.Common.ValueObjects.Phones;
using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.SahmiehCert.Parameters;

namespace Sahmie.Core.Domain.SahmiehCert.Entities
{
    public class SahmieCertificates : AggregateRoot
    {
        public long PeriodId { get; private set; }
        public long SubPeriodId { get; private set; }
        public long SarfaslId { get; private set; }
        public long OrganSarfalId { get; private set; }
        public NationalCode NationalCode { get; private set; }
        public FullName FullName { get; private set; }
        public Title FatherName { get; private set; }
        public long? SanadNumber { get; private set; }
        public Mobile Mobile { get; private set; }
        public DateTime BirthDate { get; private set; }
        public string BirthPlace { get; private set; }

        private SahmieCertificates(long periodId,
                                   long subPeriodId,
                                   long sarfaslId,
                                   long organSarfalId,
                                   NationalCode nationalCode,
                                   FullName fullName,
                                   Title fatherName,
                                   long? sanadNumber,
                                   Mobile mobile,
                                   DateTime birthDate,
                                   string birthPlace)
        {

            PeriodId = periodId;
            SubPeriodId = subPeriodId;
            SarfaslId = sarfaslId;
            OrganSarfalId = organSarfalId;
            NationalCode = nationalCode;
            FullName = fullName;
            FatherName = fatherName;
            SanadNumber = sanadNumber;
            Mobile = mobile;
            BirthDate = birthDate;
            BirthPlace = birthPlace;
        }

        public static DomainBusinessResult<SahmieCertificates> Create(SahmieCertCreateParamter parameters)
        {
            DomainBusinessResult<SahmieCertificates> businessResult = new();

            if (string.IsNullOrWhiteSpace(parameters.NationalCode))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.NationalCode);

            if (string.IsNullOrWhiteSpace(parameters.FirstName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.FirstName);

            if (string.IsNullOrWhiteSpace(parameters.LastName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.LastName);

            if (!Mobile.IsMobileNumber(parameters.MobileNumber))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.MobileNo);


            if (!businessResult.IsSuccess)
                return businessResult;

            var mobile = new Mobile(parameters.MobileNumber);


            businessResult.Result =  new SahmieCertificates(parameters.PeriodId,
                                                            parameters.SubPeriodId,
                                                            parameters.SarfaslId,
                                                            parameters.OrganSarfalId,
                                                            NationalCode.FromString(parameters.NationalCode),
                                                            FullName.FromString(parameters.FirstName, parameters.LastName),
                                                            Title.FromString(parameters.FatherName),
                                                            parameters.SanadNumber,
                                                            mobile,
                                                            parameters.BirthDate,
                                                            parameters.BirthPlace);

            return businessResult;
        }
    }
}
