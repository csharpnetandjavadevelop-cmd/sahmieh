using Maad.Core.Domain.Entities;
using Maad.Core.Domain.Toolkits.ValueObjects;
using Sahmie.Core.Domain.Common.DomainBusiness;
using Sahmie.Core.Domain.Common.Enums.MaritalStatus;
using Sahmie.Core.Domain.Common.Enums.Sex;
using Sahmie.Core.Domain.Common.Translators;
using Sahmie.Core.Domain.Common.ValueObjects.Addresses;
using Sahmie.Core.Domain.Common.ValueObjects.PersonNames;
using Sahmie.Core.Domain.Common.ValueObjects.Phones;
using Sahmie.Core.Domain.Exceptions.Parameters;
using Sahmie.Core.Domain.Periods.Entities;
using Sahmie.Core.Domain.Periods.Enums;
using Sahmie.Core.Domain.SahmiehCerts.Parameters;
using System.Net;

namespace Sahmie.Core.Domain.Exceptions.Entities
{
    public class Exception : AggregateRoot
    {
        public NationalCode NationalCode { get; private set; }
        public DateTime BirthDate { get; private set; }
        public FullName FullName { get; private set; }
        public Title FatherName { get; private set; }
        public Sex Sex { get; private set; }
        public long LetterNo { get; private set; }
        public Description Description { get; private set; }
        public PeriodType Type { get; private set; }
        public long Year { get; private set; }
        public bool IsDeleted { get; private set; }


        public Exception(ExceptionCreateParameter parameters)
        {
            NationalCode = NationalCode.FromString(parameters.NationalCode);
            BirthDate = parameters.BirthDate;
            FullName = FullName.FromString(parameters.FirstName, parameters.LastName);
            FatherName = parameters.FatherName;
            Sex = parameters.Sex;
            LetterNo = parameters.LetterNo;
            Description = parameters.Description;
            Type = (PeriodType)parameters.TypeId;
            Year = parameters.Year;
            IsDeleted = false;
        }
        private Exception() { }

        public static DomainBusinessResult<Exception> Create(ExceptionCreateParameter parameters)
        {
            DomainBusinessResult<Exception> businessResult = new();

            if (string.IsNullOrWhiteSpace(parameters.NationalCode))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.NationalCode);

            if (string.IsNullOrWhiteSpace(parameters.FirstName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.FirstName);

            if (string.IsNullOrWhiteSpace(parameters.LastName))
                businessResult.AddError(TranslatorKeys.VALIDATION_ERROR_NOT_EMPTY, TranslatorKeys.LastName);


            if (!businessResult.IsSuccess)
                return businessResult;

            //var res = CheckValidation(parameters.NationalCode, parameters.FatherName, parameters.LastName, parameters.MobileNumber);


            businessResult.Result = new Exception(parameters);

            return businessResult;
        }

        public DomainBusinessResult<Exception> CheckValidation(string nationalCode,
                                   string firstName,
                                   string lastName,
                                   string mobile)
        {
            DomainBusinessResult<Exception> businessResult = new();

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

        public DomainBusinessResult<Exception> Update(ExceptionUpdateParameter parameters)
        {
            DomainBusinessResult<Exception> businessResult = new();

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

        public void doUpdate(ExceptionUpdateParameter parameters)
        {
            LetterNo = parameters.LetterNo;
            Description = Description.FromString(parameters.Descrption);
        }  

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
