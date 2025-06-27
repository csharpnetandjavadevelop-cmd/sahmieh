namespace CompletionInfo.Core.Domain.Common.Translators
{
    public class TranslatorKeys
    {
        #region ValidationMessage

        #region Common

        public const string SOME_KIND_OF_ERROR_OCCURRED_IN_THE_API = nameof(SOME_KIND_OF_ERROR_OCCURRED_IN_THE_API);
        public const string VALIDATION_ERROR_NOT_EMPTY = nameof(VALIDATION_ERROR_NOT_EMPTY);
        public const string VALIDATION_ERROR_NOT_NULL = nameof(VALIDATION_ERROR_NOT_NULL);
        public const string VALIDATION_ERROR_IS_REQUIRED = nameof(VALIDATION_ERROR_IS_REQUIRED);
        public const string VALIDATION_ERROR_IS_DUPLICATED = nameof(VALIDATION_ERROR_IS_DUPLICATED);
        public const string VALIDATION_ERROR_NOT_FOUND = nameof(VALIDATION_ERROR_NOT_FOUND);
        public const string VALIDATION_ERROR_MUST_BE_UNIQUE = nameof(VALIDATION_ERROR_MUST_BE_UNIQUE);
        public const string VALIDATION_ERROR_NOT_EXIST = nameof(VALIDATION_ERROR_NOT_EXIST);
        public const string VALIDATION_ERROR_MAX_LENGTH = nameof(VALIDATION_ERROR_MAX_LENGTH);
        public const string VALIDATION_ERROR_MIN_LENGTH = nameof(VALIDATION_ERROR_MIN_LENGTH);
        public const string VALIDATION_ERROR_STRING_LENGTH_BETWEEN = nameof(VALIDATION_ERROR_STRING_LENGTH_BETWEEN);
        public const string VALIDATION_ERROR_MAX_VALUE = nameof(VALIDATION_ERROR_MAX_VALUE);
        public const string VALIDATION_ERROR_MIN_VALUE = nameof(VALIDATION_ERROR_MIN_VALUE);
        public const string VALIDATION_ERROR_VALUE_BETWEEN = nameof(VALIDATION_ERROR_VALUE_BETWEEN);
        public const string VALIDATION_ERROR_NOT_EQUAL = nameof(VALIDATION_ERROR_NOT_EQUAL);
        public const string VALIDATION_ERROR_EQUAL = nameof(VALIDATION_ERROR_EQUAL);
        public const string VALIDATION_ERROR_NOT_ACCESS = nameof(VALIDATION_ERROR_NOT_ACCESS);
        public const string VALIDATION_ERROR_NOT_AUTHENTICATED = nameof(VALIDATION_ERROR_NOT_AUTHENTICATED);
        public const string VALIDATION_ERROR_NOT_AUTHORIZED = nameof(VALIDATION_ERROR_NOT_AUTHORIZED);
        public const string VALIDATION_ERROR_NOT_VALID = nameof(VALIDATION_ERROR_NOT_VALID);
        public const string VALIDATION_ERROR_MUST_BE = nameof(VALIDATION_ERROR_MUST_BE);
        public const string VALIDATION_ERROR_MUST_NOT_BE = nameof(VALIDATION_ERROR_MUST_NOT_BE);
        public const string VALIDATION_ERROR_MUST_HAVE = nameof(VALIDATION_ERROR_MUST_HAVE);
        public const string VALIDATION_ERROR_MUST_HAVE_NOT = nameof(VALIDATION_ERROR_MUST_HAVE_NOT);
        public const string VALIDATION_ERROR_INVALID_STATE = nameof(VALIDATION_ERROR_INVALID_STATE);
        public const string VALIDATION_ERROR_FORMAT_INCORRECT = nameof(VALIDATION_ERROR_FORMAT_INCORRECT);
        public const string VALIDATION_ERROR_FORM_VALUE_LESS_THAN_TO_VALUE = nameof(VALIDATION_ERROR_FORM_VALUE_LESS_THAN_TO_VALUE);
        public const string VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE = nameof(VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE);
        public const string VALIDATION_ERROR_REQUEST = nameof(VALIDATION_ERROR_REQUEST);
        public const string VALIDATION_INPUT_MODEL = nameof(VALIDATION_INPUT_MODEL);
        public const string NameDefault = nameof(NameDefault);
        public const string VALIDATION_ERROR_MUST_HAVE_BE_NUMBER = nameof(VALIDATION_ERROR_MUST_HAVE_BE_NUMBER);
        public const string VALIDATION_ERROR_MUST_HAVE_BE_NationalCode = nameof(VALIDATION_ERROR_MUST_HAVE_BE_NationalCode);
        public const string VALIDATION_ERROR_CAN_NOT_GET_TOKEN = nameof(VALIDATION_ERROR_CAN_NOT_GET_TOKEN);
        public const string VALIDATION_ERROR_CAN_NOT_CONNECT_TO_MICROSERVICE = nameof(VALIDATION_ERROR_CAN_NOT_CONNECT_TO_MICROSERVICE);
        public const string VALIDATION_ERROR_AccordingToOrderOfOrganizationRegistrationOfCompletingInformationIsInactive = nameof(VALIDATION_ERROR_AccordingToOrderOfOrganizationRegistrationOfCompletingInformationIsInactive);

        #endregion

        #region Person

        public const string VALIDATION_ERROR_Can_Not_Change_NationalCode = nameof(VALIDATION_ERROR_Can_Not_Change_NationalCode);
        public const string VALIDATION_ERROR_Exist_NationalCode = nameof(VALIDATION_ERROR_Exist_NationalCode);
        public const string VALIDATION_ERROR_NOT_Exist_NationalCode = nameof(VALIDATION_ERROR_NOT_Exist_NationalCode);
        public const string VALIDATION_ERROR_INVALID_STATE_SANAD_UMRAH = nameof(VALIDATION_ERROR_INVALID_STATE_SANAD_UMRAH);
        public const string VALIDATION_ERROR_INVALID_BANK_SANAD_UMRAH = nameof(VALIDATION_ERROR_INVALID_BANK_SANAD_UMRAH);
        public const string VALIDATION_ERROR_NOT_Exist_NationalCodeANDSANADNUMBER = nameof(VALIDATION_ERROR_NOT_Exist_NationalCodeANDSANADNUMBER);
        public const string VALIDATION_ERROR_PERSON_IS_IN_PASSENGER_GROUP = nameof(VALIDATION_ERROR_PERSON_IS_IN_PASSENGER_GROUP);
        public const string VALIDATION_ERROR_FollowNationalCodeNotFoundInSingleWindow = nameof(VALIDATION_ERROR_FollowNationalCodeNotFoundInSingleWindow);
        public const string VALIDATION_ERROR_FollowSanadNotFoundInSingleWindow = nameof(VALIDATION_ERROR_FollowSanadNotFoundInSingleWindow);
        public const string VALIDATION_ERROR_DueToRegistrationInCaravanNotPossibleToCancelQuota = nameof(VALIDATION_ERROR_DueToRegistrationInCaravanNotPossibleToCancelQuota);
        public const string VALIDATION_ERROR_DueToExistInKaravanNotPossibleToCancelQuota = nameof(VALIDATION_ERROR_DueToExistInKaravanNotPossibleToCancelQuota);
        public const string VALIDATION_ERROR_FollowPersonSanadCannotBeSahmie = nameof(VALIDATION_ERROR_FollowPersonSanadCannotBeSahmie);
        public const string VALIDATION_ERROR_FollowPersonSanadCannotBeTransitional = nameof(VALIDATION_ERROR_FollowPersonSanadCannotBeTransitional);
        public const string VALIDATION_ERROR_Can_Not_Update_ProvinceDispatch_PersonWithSahmie = nameof(VALIDATION_ERROR_Can_Not_Update_ProvinceDispatch_PersonWithSahmie);
        public const string VALIDATION_ERROR_OrderToAllocateSahmieWithSanadApplicantMustCompleteInformationInSingleWindow = nameof(VALIDATION_ERROR_OrderToAllocateSahmieWithSanadApplicantMustCompleteInformationInSingleWindow);
        public const string VALIDATION_ERROR_InvalidInviteNumber = nameof(VALIDATION_ERROR_InvalidInviteNumber);
        public const string VALIDATION_ERROR_SahmieHasSanad = nameof(VALIDATION_ERROR_SahmieHasSanad);
        public const string FirstName = nameof(FirstName);
        public const string LastName = nameof(LastName);
        public const string FatherName = nameof(FatherName);
        public const string Sex = nameof(Sex);
        public const string MobileNo = nameof(MobileNo);
        public const string BirthDate = nameof(BirthDate);
        public const string PostalCode = nameof(PostalCode);
        public const string NationalCode = nameof(NationalCode);
        public const string IdNumber = nameof(IdNumber);
        public const string MariagesStatus = nameof(MariagesStatus);
        public const string DeathStatus = nameof(DeathStatus);
        public const string Religion = nameof(Religion);
        public const string Address = nameof(Address);
        public const string City = nameof(City);
        public const string CityId = nameof(CityId);
        public const string CityBirthPlaceId = nameof(CityBirthPlaceId);
        public const string CityDispatchId = nameof(CityDispatchId);
        public const string SanadNumber = nameof(SanadNumber);
        public const string Priority = nameof(Priority);
        public const string VadieAmount = nameof(VadieAmount);
        public const string Bank = nameof(Bank);
        public const string JobId = nameof(JobId);
        public const string EducationId = nameof(EducationId);
        public const string UmrahSanad = nameof(UmrahSanad);

        #endregion


        #endregion

        #region PropertyRegion


        #endregion

        #region Enums


        #endregion

    }
}
