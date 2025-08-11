using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Enums.MaritalStatus; 
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.SahmiehCerts.Parameters;
using SingelWindow.CompletionInfo.GrpcClientService.protos.CompletionInfoUmrah;
using System.Net;

namespace Sahmie.Core.Domain.SahmiehCerts.Entities
{
    public class SahmieCertificate : AggregateRoot
    {
        public long PeriodId { get; private set; }
        public long SubPeriodId { get; private set; }
        public long SarfaslId { get; private set; }
        public long OrganSarfaslId { get; private set; }
        public NationalCode NationalCode { get; private set; }
        public FullName FullName { get; private set; }
        public Title FatherName { get; private set; }
        public Sex Sex { get; private set; }
        public long? SanadNumber { get; private set; }
        public Mobile Mobile { get; private set; }
        public DateTime BirthDate { get; private set; }
        public long CityBirthPlaceId { get; private set; }
        public long CityDispatchId { get; private set; }
        public PostalCode PostalCode { get; private set; }
        //public string Iban { get; private set; }
        public string Address { get; private set; }
        //public bool IsRegisteredInKarevan { get; private set; }
        public string KarevanDetail { get; set; } = string.Empty;
        public long? KargroupId { get; private set; }
        public bool IsDeleted { get; private set; }
        public long? SanadNumberFollower { get; private set; }
        public NationalCode? NationalCodeFollower { get; private set; }
        public long InviteNo { get; private set; }
        public long JobId { get; private set; }
        public long EducationId { get; private set; }
        public MaritalStatus MaritalStatus { get; private set; }
        public Religion Religion { get; private set; }



        public SahmieCertificate(SahmieCreateParameter parameters)
        {

            PeriodId = parameters.PeriodId;
            SubPeriodId = parameters.SubPeriodId;
            SarfaslId = parameters.SarfaslId;
            OrganSarfaslId = parameters.OrganSarfalId;
            NationalCode = NationalCode.FromString(parameters.NationalCode);
            FullName = FullName.FromString(parameters.FirstName, parameters.LastName);
            FatherName = parameters.FatherName;
            SanadNumber = parameters.SanadNumber;
            Mobile = Mobile.FromString(parameters.MobileNumber);
            BirthDate = parameters.BirthDate;
            CityBirthPlaceId = parameters.CityBirthPlaceId;
            CityDispatchId = parameters.CityDispatchId;
            PostalCode = PostalCode.FromString(parameters.PostalCode);
            //Iban = parameters.Iban;
            Address = parameters.Address;
            KargroupId = parameters.KargroupId;
            IsDeleted = false;
            SanadNumberFollower = parameters.SanadNumberFollower;
            NationalCodeFollower = parameters.NationalCodeFollower is null ? null : NationalCode.FromString(parameters.NationalCodeFollower);
            InviteNo = GenerateInviteNo();
            Sex = parameters.Sex;
            JobId = parameters.JobId;
            EducationId = parameters.EducationId;
            MaritalStatus = parameters.MaritalStatus;
            Religion = parameters.Religion;
        }
        private SahmieCertificate() { }

        public static long GenerateInviteNo()
        {
            long baseNumber = long.Parse(DateTime.UtcNow.ToString("yyMMddHHmmssfff"));
            if (baseNumber % 2 == 0)
            {
                baseNumber++;
            }

            string baseString = baseNumber.ToString();
            //if (baseString.Length > 7)
            //{
            //    baseString = baseString.Substring(baseString.Length - 7);
            //}
            return long.Parse(baseString);
        }
        public static DomainBusinessResult<SahmieCertificate> Create(SahmieCreateParameter parameters)
        {
            DomainBusinessResult<SahmieCertificate> businessResult = new();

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

            //var res = CheckValidation(parameters.NationalCode, parameters.FatherName, parameters.LastName, parameters.MobileNumber);

            var mobile = new Mobile(parameters.MobileNumber);


            businessResult.Result = new SahmieCertificate(parameters);

            return businessResult;
        }

        public DomainBusinessResult<SahmieCertificate> CheckValidation(string nationalCode,
                                   string firstName,
                                   string lastName,
                                   string mobile)
        {
            DomainBusinessResult<SahmieCertificate> businessResult = new();

            if (string.IsNullOrWhiteSpace(nationalCode))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.NationalCode);

            if (string.IsNullOrWhiteSpace(firstName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.FirstName);

            if (string.IsNullOrWhiteSpace(lastName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.LastName);

            if (!Mobile.IsMobileNumber(mobile))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.MobileNo);

            return businessResult;
        }

        public DomainBusinessResult<SahmieCertificate> Update(SahmieUpdateParameter parameters)
        {
            DomainBusinessResult<SahmieCertificate> businessResult = new();

            //if (string.IsNullOrWhiteSpace(parameters.NationalCode))
            //    businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.NationalCode);

            //if (string.IsNullOrWhiteSpace(parameters.FirstName))
            //    businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.FirstName);

            //if (string.IsNullOrWhiteSpace(parameters.LastName))
            //    businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.LastName);

            //if (!Mobile.IsMobileNumber(parameters.MobileNumber))
            //    businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_VALID, TranslatorKeys.MobileNo);


            if (!businessResult.IsSuccess)
                return businessResult;

            doUpdate(parameters);

            return businessResult;
        }

        public void doUpdate(SahmieUpdateParameter parameters)
        {
            //Iban = parameters.Iban;
            PostalCode = new PostalCode(parameters.PostalCode);
            CityBirthPlaceId = parameters.CityBirthPlaceId;
            CityDispatchId = parameters.CityDispatchId;
            Address = parameters.Address;
            KargroupId = parameters.KargroupId;
            JobId = parameters.JobId;
            EducationId = parameters.EducationId;
            MaritalStatus = parameters.MaritalStatus;
        }

        public void AddKarevanDetail(string karevanDetail)
        {
            //IsRegisteredInKarevan = true;
            KarevanDetail = karevanDetail;
        }

        public void RemoveKarevanDetail()
        {
            //IsRegisteredInKarevan = false;
            KarevanDetail = string.Empty;
        }

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
