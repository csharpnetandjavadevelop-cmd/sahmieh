namespace Sahmie.Core.Domain.Common.Translators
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
        public const string VALIDATION_ERROR_CANNOTDELETE_ENTITYFOUND = nameof(VALIDATION_ERROR_CANNOTDELETE_ENTITYFOUND);
        public const string VALIDATION_ERROR_MUST_BE_UNIQUE = nameof(VALIDATION_ERROR_MUST_BE_UNIQUE);
        public const string VALIDATION_ERROR_NOT_EXIST = nameof(VALIDATION_ERROR_NOT_EXIST);
        public const string VALIDATION_ERROR_MAX_LENGTH = nameof(VALIDATION_ERROR_MAX_LENGTH);
        public const string VALIDATION_ERROR_MIN_LENGTH = nameof(VALIDATION_ERROR_MIN_LENGTH);
        public const string VALIDATION_ERROR_Not_MAX_VALUE = nameof(VALIDATION_ERROR_Not_MAX_VALUE);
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
        public const string VALIDATION_ERROR_ZaerHasSanad = nameof(VALIDATION_ERROR_ZaerHasSanad);
        public const string VALIDATION_ERROR_OrganWithOrganTypeCannotBeDeletedOrUpdated = nameof(VALIDATION_ERROR_ZaerHasSanad);
        public const string VALIDATION_ERROR_INVALID_ServiceData = nameof(VALIDATION_ERROR_INVALID_ServiceData);
        public const string VALIDATION_ERROR_Sarfasl_Has_Organ = nameof(VALIDATION_ERROR_Sarfasl_Has_Organ);
        #endregion

        #region Person

        public const string VALIDATION_ERROR_Can_Not_Change_NationalCode = nameof(VALIDATION_ERROR_Can_Not_Change_NationalCode);
        public const string VALIDATION_ERROR_Exist_NationalCode = nameof(VALIDATION_ERROR_Exist_NationalCode);
        public const string VALIDATION_ERROR_NOT_Exist_NationalCode = nameof(VALIDATION_ERROR_NOT_Exist_NationalCode);
        public const string VALIDATION_ERROR_INVALID_STATE_SANAD_UMRAH = nameof(VALIDATION_ERROR_INVALID_STATE_SANAD_UMRAH);
        public const string VALIDATION_ERROR_INVALID_BANK_SANAD_UMRAH = nameof(VALIDATION_ERROR_INVALID_BANK_SANAD_UMRAH);
        public const string VALIDATION_ERROR_NOT_Exist_NationalCodeANDSANADNUMBER = nameof(VALIDATION_ERROR_NOT_Exist_NationalCodeANDSANADNUMBER);
        public const string VALIDATION_ERROR_PERSON_IS_IN_PASSENGER_GROUP = nameof(VALIDATION_ERROR_PERSON_IS_IN_PASSENGER_GROUP);
        public const string VALIDATION_ERROR_PERSON_Has_Dispatched_In_Recent_Years = nameof(VALIDATION_ERROR_PERSON_Has_Dispatched_In_Recent_Years);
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
        public const string VALIDATION_ERROR_SahmieIsRegisteredInKarevan = nameof(VALIDATION_ERROR_SahmieIsRegisteredInKarevan);
        public const string VALIDATION_ERROR_SahmieSubPeriodDateIsOver = nameof(VALIDATION_ERROR_SahmieSubPeriodDateIsOver);
        public const string VALIDATION_ERROR_NOT_Exist_NationalCodeANDSANADNUMBERFollower = nameof(VALIDATION_ERROR_NOT_Exist_NationalCodeANDSANADNUMBERFollower);
        public const string VALIDATION_ERROR_NOT_EMPTY_NationalCodeANDSANADNUMBERFollower = nameof(VALIDATION_ERROR_NOT_EMPTY_NationalCodeANDSANADNUMBERFollower);
        public const string VALIDATION_ERROR_NOT_Valid_FollowerStateSanadNumber = nameof(VALIDATION_ERROR_NOT_Valid_FollowerStateSanadNumber);
        public const string VALIDATION_ERROR_Sahmie_NOT_Created_In_CompletionInfo = nameof(VALIDATION_ERROR_Sahmie_NOT_Created_In_CompletionInfo);
        public const string VALIDATION_ERROR_Sahmie_Is_Duplicate = nameof(VALIDATION_ERROR_Sahmie_Is_Duplicate);
        public const string VALIDATION_ERROR_Sahmie_FOUND = nameof(VALIDATION_ERROR_Sahmie_FOUND);
        public const string VALIDATION_ERROR_FORUPDATE_ISNotActive = nameof(VALIDATION_ERROR_FORUPDATE_ISNotActive);

        public const string KargroupId = nameof(KargroupId);

        public const string FirstName = nameof(FirstName);
        public const string LastName = nameof(LastName);
        public const string FatherName = nameof(FatherName);
        public const string Sex = nameof(Sex);
        public const string MobileNo = nameof(MobileNo);
        public const string BirthDate = nameof(BirthDate);
        public const string PostalCode = nameof(PostalCode);
        public const string NationalCode = nameof(NationalCode);
        public const string NationalCodeFollower = nameof(NationalCodeFollower);
        public const string SanadNumberFollower = nameof(SanadNumberFollower);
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

        public const string Organ = nameof(Organ);
        public const string OrganId = nameof(OrganId);
        public const string OrganTitle = nameof(OrganTitle);
        public const string OrganDescription = nameof(OrganDescription);
        
        public const string OrganType = nameof(OrganType);

        public const string RoleTitle = nameof(RoleTitle);
        public const string RoleDescription = nameof(RoleDescription);

        public const string VALIDATION_ERROR_UserHasThisRole = nameof(VALIDATION_ERROR_UserHasThisRole);

        public const string OrganSarfasl = nameof(OrganSarfasl);
        public const string OrganSarfaslSahmiehCount = nameof(OrganSarfaslSahmiehCount);
        
        public const string Sahmie = nameof(Sahmie);
        public const string VALIDATION_ERROR_SahmieCountIsOver = nameof(VALIDATION_ERROR_SahmieCountIsOver);
        public const string VALIDATION_ERROR_SahmieCountSarfasl_IsOver = nameof(VALIDATION_ERROR_SahmieCountSarfasl_IsOver);

        public const string SarfaslTitle = nameof(SarfaslTitle);

        public const string SarfaslSahmiehCount = nameof(SarfaslSahmiehCount);

        public const string VALIDATION_ERROR_OrganHasOrganSarfasl = nameof(VALIDATION_ERROR_OrganHasOrganSarfasl);
        public const string VALIDATION_ERROR_OrganCanNotDelete = nameof(VALIDATION_ERROR_OrganCanNotDelete);
        public const string VALIDATION_ERROR_OrganSarfaslHasSahmie = nameof(VALIDATION_ERROR_OrganSarfaslHasSahmie);

        public const string Period = nameof(Period);
        public const string PeriodId = nameof(PeriodId);
        public const string PeriodFromDate = nameof(PeriodFromDate);
        public const string PeriodToDate = nameof(PeriodToDate);
        public const string PeriodTitle = nameof(PeriodTitle);
        public const string PeriodDescription = nameof(PeriodDescription);
        public const string PeriodDuration = nameof(PeriodDuration);
        public const string PeriodType = nameof(PeriodType);

        public const string SubPeriod = nameof(SubPeriod);
        public const string SubPeriodId = nameof(SubPeriodId);
        public const string SubPeriodFromDate = nameof(SubPeriodFromDate);
        public const string SubPeriodToDate = nameof(SubPeriodToDate);
        public const string SubPeriodTitle = nameof(SubPeriodTitle);
        public const string SubPeriodDescription = nameof(SubPeriodDescription);
        public const string SubPeriodDuration = nameof(SubPeriodDuration);
        public const string VALIDATION_ERROR_Overlaps_WithAnotherSubPeriod = nameof(VALIDATION_ERROR_Overlaps_WithAnotherSubPeriod);

        public const string SarfaslId = nameof(SarfaslId);
        public const string Sarfasl = nameof(Sarfasl);
        public const string BonyadShahid = nameof(BonyadShahid);

        public const string IsFollowParent = nameof(IsFollowParent);
        public const string TypeRegistry = nameof(TypeRegistry);
        public const string IsActive = nameof(IsActive);
        public const string SahmiehCount = nameof(SahmiehCount);
        public const string ManagerUserId = nameof(ManagerUserId);
        public const string ManagerUserFirstName = nameof(ManagerUserFirstName);
        public const string ManagerUserLastName = nameof(ManagerUserLastName);
        public const string ManagerUserNationalCode = nameof(ManagerUserNationalCode);
        public const string ManagerUserMobileNo = nameof(ManagerUserMobileNo);


        #endregion


        #endregion

        #region PropertyRegion


        #endregion

        #region Enums

        public const string Haj = nameof(Haj);
        public const string Umrah = nameof(Umrah);

        #endregion

    }
}
