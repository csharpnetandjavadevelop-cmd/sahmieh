using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using CompletionInfo.Core.Domain.Common.ValueObjects.PersonNames;
using CompletionInfo.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.SahmiehCert.Parameters;

namespace Sahmie.Core.Domain.SahmiehCert.Entities
{
    public class SahmieCertificates : AggregateRoot
    {
        public long PeriodId { get; private set; }
        public long SubPeriodId { get; private set; }
        public long SarfaslId { get; private set; }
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
            NationalCode = nationalCode;
            FullName = fullName;
            FatherName = fatherName;
            SanadNumber = sanadNumber;
            Mobile = mobile;
            BirthDate = birthDate;
            BirthPlace = birthPlace;
        }

        public static SahmieCertificates Create(SahmieCertCreateParamter parameters)
        {
            var nationalCodeVo = new NationalCode(parameters.NationalCode);
            var fullNameVo = new FullName(parameters.FirstName, parameters.LastName);
            var fatherNameVo = new Title(parameters.FatherName);
            var mobileVo = new Mobile(parameters.MobileNumber);
            return new SahmieCertificates(
                parameters.PeriodId,
                parameters.SubPeriodId,
                parameters.SarfaslId,
                nationalCodeVo,
                fullNameVo,
                fatherNameVo,
                parameters.SanadNumber,
                mobileVo,
                parameters.BirthDate,
                parameters.BirthPlace);
        }
    }
}
