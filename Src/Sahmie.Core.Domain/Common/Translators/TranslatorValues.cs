namespace Sahmie.Core.Domain.Common.Translators
{
    public class TranslatorValues
    {
        #region ValidationMessage

        #region Commom

        public const string SOME_KIND_OF_ERROR_OCCURRED_IN_THE_API = "خطای پیش بینی نشده رخ داده است، لطفا با پشتیبان تماس حاصل نمایید";
        public const string VALIDATION_ERROR_NOT_EMPTY = "{0} باید مقدار داشته باشد.";
        public const string VALIDATION_ERROR_NOT_NULL = "{0} نباید نال باشد.";
        public const string VALIDATION_ERROR_IS_REQUIRED = "{0} اجباری است.";
        public const string VALIDATION_ERROR_IS_DUPLICATED = "{0} تکراری است.";
        public const string VALIDATION_ERROR_NOT_FOUND = "{0} یافت نشد.";
        public const string VALIDATION_ERROR_CANNOTDELETE_ENTITYFOUND = "{0} نمیتواند حذف شود. دارای {1} میباشد.";
        public const string VALIDATION_ERROR_MUST_BE_UNIQUE = "{0} باید یکتا باشد";
        public const string VALIDATION_ERROR_NOT_EXIST = "{0} وجود ندارد.";
        public const string VALIDATION_ERROR_MAX_LENGTH = "{0} باید حداکثر {1} کاراکتر باشد";
        public const string VALIDATION_ERROR_MIN_LENGTH = "{0} باید حداقل {1} کاراکتر باشد";
        public const string VALIDATION_ERROR_STRING_LENGTH_BETWEEN = "{0} باید بین {2} و {1} کاراکتر باشد";
        public const string VALIDATION_ERROR_MAX_VALUE = "مقدار {0} باید کوچکتر از {1} باشد";
        public const string VALIDATION_ERROR_MIN_VALUE = "مقدار {0} باید بزرگتر از {1} باشد";
        public const string VALIDATION_ERROR_Not_MAX_VALUE = "مقدار {0} نباید بزرگتر از {1} باشد";
        public const string VALIDATION_ERROR_VALUE_BETWEEN = "{0} باید بین {2} و {1} باشد";
        public const string VALIDATION_ERROR_NOT_EQUAL = "{0} برابر  {1} نیست ";
        public const string VALIDATION_ERROR_EQUAL = "{0}باید برابر {1} باشد";
        public const string VALIDATION_ERROR_NOT_ACCESS = "شما به {0} دسترسی ندارید";
        public const string VALIDATION_ERROR_NOT_AUTHENTICATED = "شما احراز هویت نشده اید.";
        public const string VALIDATION_ERROR_NOT_AUTHORIZED = "دسترسی شما احراز نشده است";
        public const string VALIDATION_ERROR_NOT_VALID = "مقدار {0} نامعتبر است.";
        public const string VALIDATION_ERROR_MUST_BE = "{0} باید {1} باشد.";
        public const string VALIDATION_ERROR_MUST_NOT_BE = "{0} نباید {1} باشد.";
        public const string VALIDATION_ERROR_MUST_HAVE = "{0} باید {1} داشته باشد.";
        public const string VALIDATION_ERROR_MUST_HAVE_NOT = "{0} نباید {1} داشته باشد.";
        public const string VALIDATION_ERROR_FORMAT_INCORRECT = "فرمت {0} نا معتبر است.";
        public const string VALIDATION_ERROR_FORM_VALUE_LESS_THAN_TO_VALUE = "مقدار {0} از {1} کوچکتر است.";
        public const string VALIDATION_ERROR_FORM_VALUE_GREATER_THAN_TO_VALUE = "مقدار {0} از {1} بزرگتر است.";
        public const string VALIDATION_ERROR_REQUEST = "درخواست شما نامعتبر است";
        public const string VALIDATION_INPUT_MODEL = "ورودی";
        public const string NameDefault = "مشتری گرامی";
        public const string VALIDATION_ERROR_MUST_HAVE_BE_NUMBER = "{0} باید مقدار عددی باشد";
        public const string VALIDATION_ERROR_MUST_HAVE_BE_NationalCode = "{0} باید {1} رقم و عددی و معتبر باشد";
        public const string VALIDATION_ERROR_CAN_NOT_GET_TOKEN = "خطا در ورود به سامانه";
        public const string VALIDATION_ERROR_CAN_NOT_CONNECT_TO_MICROSERVICE = "خطا در برقراری ارتباط با سرویس {0} رخ داد";
        public const string VALIDATION_ERROR_AccordingToOrderOfOrganizationRegistrationOfCompletingInformationIsInactive = "بنا به اعلام سازمان حج و زیارت، تکمیل اطلاعات تا اطلاع ثانوی غیر فعال می باشد";
        public const string VALIDATION_ERROR_ZaerHasSanad = "این زایر دارای سند میباشد. امکان استفاده از این سرفصل ندارد.";
        public const string VALIDATION_ERROR_OrganWithOrganTypeCannotBeDeletedOrUpdated = "ارگان با این نوع، قابل حذف و ویرایش نمیباشد.";
        public const string VALIDATION_ERROR_INVALID_STATE = "وضعیت {0} نا معتبر است.";
        public const string VALIDATION_ERROR_INVALID_ServiceData = "جواب سرویس  {0} نا معتبر است.";
        public const string VALIDATION_ERROR_Sarfasl_Has_Organ = "به علت تخصیص سرفصل به استان امکان تعییر ارگان وجود ندارد.";
        public const string VALIDATION_ERROR_FORUPDATE_ISNotActive = "سامانه در حال بروزرسانی نسخه جدید میباشد، لطفا تا 15 دقیقه دیگر مراجعه نفرمائید.";

        #endregion Commom

        #region Person

        public const string VALIDATION_ERROR_Can_Not_Change_NationalCode = "امکان تغییر کد ملی و تاریخ تولد وجود ندارد";
        public const string VALIDATION_ERROR_Exist_NationalCode = "کد ملی تکراری می باشد";
        public const string VALIDATION_ERROR_NOT_Exist_NationalCode = "کد ملی وجود ندارد";
        public const string VALIDATION_ERROR_INVALID_STATE_SANAD_UMRAH = "سند شماره {0} در وضعیت صحیح نمی باشد";
        public const string VALIDATION_ERROR_INVALID_BANK_SANAD_UMRAH = "سند اعلامی سهمیه ای نمی باشد و نمی توان آن را ابطال کرد";
        public const string VALIDATION_ERROR_NOT_Exist_NationalCodeANDSANADNUMBER = "کد ملی و شماره سند یافت نشد";
        public const string VALIDATION_ERROR_PERSON_IS_IN_PASSENGER_GROUP = "اطلاعات شما قابل ویرایش نمی باشد.ابندا از گروه خارج شوید و سپس افدام نمایید";
        public const string VALIDATION_ERROR_PERSON_Has_Dispatched_In_Recent_Years = "زایر در سالهای گذشته مشرف شده است";
        public const string VALIDATION_ERROR_FollowNationalCodeNotFoundInSingleWindow = "کد ملی تبع در پنجره واحد یافت نشد.";
        public const string VALIDATION_ERROR_DueToRegistrationInCaravanNotPossibleToCancelQuota = "به علت ثبت نام در کاروان امکان ابطال سهمیه وجود ندارد";
        public const string VALIDATION_ERROR_DueToExistInKaravanNotPossibleToCancelQuota = "به علت گروه بندی ابطال سهمیه وجود ندارد";
        public const string VALIDATION_ERROR_FollowPersonSanadCannotBeSahmie = "سند شخص تبع نمیتواند سهمیه ای باشد.";
        public const string VALIDATION_ERROR_FollowPersonSanadCannotBeTransitional = "سند شخص تبع نمیتواند انتقالی باشد.";
        public const string VALIDATION_ERROR_FollowSanadNotFoundInSingleWindow = "سند فرد طبع در پنجره واحد یافت نشد";
        public const string VALIDATION_ERROR_Can_Not_Update_ProvinceDispatch_PersonWithSahmie = "با توجه به اخذ سهمیه، امکان تغییر استان محل اعزام را ندارید";
        public const string VALIDATION_ERROR_OrderToAllocateSahmieWithSanadApplicantMustCompleteInformationInSingleWindow = "جهت تخصیص سهمیه با سند، متقاضی می بایست در پنجره واحد، تکمیل اطلاعات نماید.";
        public const string VALIDATION_ERROR_InvalidInviteNumber = "شماره دعوت نامه اشتباه میباشد.";
        public const string VALIDATION_ERROR_SahmieHasSanad = "سهمیه دارای سند است.";
        public const string VALIDATION_ERROR_SahmieIsRegisteredInKarevan = "سهمیه دارای ثبت نام در کاروان میباشد.";
        public const string VALIDATION_ERROR_SahmieSubPeriodDateIsOver = "تاریخ سهمیه گذشته و غیر قابل ویرایش میباشد.";
        public const string VALIDATION_ERROR_NOT_Exist_NationalCodeANDSANADNUMBERFollower = "کد ملی و شماره سند تبع یافت نشد";
        public const string VALIDATION_ERROR_NOT_EMPTY_NationalCodeANDSANADNUMBERFollower = "کدملی و شماره سند تبع باید مقدار داشته باشد.";
        public const string VALIDATION_ERROR_NOT_Valid_FollowerStateSanadNumber = "فرد تبع در کاروان ثبت نام نکرده است.";
        public const string VALIDATION_ERROR_Sahmie_NOT_Created_In_CompletionInfo = "اطلاعات سهمیه در سامانه پنجره واحد ثبت نگردید.";
        public const string VALIDATION_ERROR_Sahmie_Is_Duplicate = "این سهمیه قبلا در استان {0} صادر شده است.";
        public const string VALIDATION_ERROR_Sahmie_FOUND = "به علت وجود سهمیه مجاز به ویرایش نمیباشید.";


        public const string KargroupId = "شناسه کاروان";

        public const string FirstName = "نام";
        public const string LastName = "نام خانوادگی";
        public const string FatherName = "نام پدر";
        public const string Sex = "جنسیت";
        public const string MobileNo = "شماره موبایل";
        public const string BirthDate = "تاریخ تولد";
        public const string PostalCode = "کد پستی";
        public const string NationalCode = "کد ملی";
        public const string NationalCodeFollower = "کدملی تبع";
        public const string SanadNumberFollower = "سند تبع";
        public const string IdNumber = "شماره شناسنامه";
        public const string MariagesStatus = "وضعیت تاهل";
        public const string DeathStatus = "وضعیت حیات";
        public const string Religion = "مذهب";
        public const string Address = "آدرس";
        public const string City = "شهر";
        public const string CityId = "آی دی شهر";
        public const string CityBirthPlaceId = "شهر محل تولد";
        public const string CityDispatchId = "شهر محل اعزام";
        public const string SanadNumber = "شماره سند";
        public const string Priority = "اولویت";
        public const string VadieAmount = "مبلغ ودیعه";
        public const string Bank = "بانک";
        public const string JobId = "آی دی شغل";
        public const string EducationId = "تحصیلات";
        public const string UmrahSanad = "سند عمره";

        public const string Organ = "ارگان";
        public const string OrganId = "شناسه ارگان";
        public const string OrganTitle = "عنوان ارگان";
        public const string OrganDescription = "توضیحات ارگان";

        public const string OrganType = "نوع ارگان";

        public const string RoleTitle = "عنوان دسترسی";
        public const string RoleDescription = "توضیحات دسترسی";
        public const string VALIDATION_ERROR_UserHasThisRole = "کاربر انتخابی این دسترسی را دارد";

        public const string Sarfasl = "سرفصل";
        public const string SarfaslId = "شناسه سرفصل";
        public const string SarfaslTitle = "عنوان سرفصل";

        public const string Sahmie = " سهمیه ";
        public const string VALIDATION_ERROR_SahmieCountIsOver = " ظرفیت سهمیه تکمیل میباشد ";
        public const string VALIDATION_ERROR_SahmieCountSarfasl_IsOver = " ظرفیت سهمیه سرفصل تکمیل میباشد ";

        public const string OrganSarfaslSahmiehCount = "تعداد سهمیه تخصیصی یافته به استان";
        public const string OrganSarfasl = "ارگان سرفصل";        
        public const string SarfaslSahmiehCount = "تعداد سهمیه سرفصل";

        public const string VALIDATION_ERROR_OrganHasOrganSarfasl = "به این ارگان و استان سهمیه تخصیص داده شده";
        public const string VALIDATION_ERROR_OrganCanNotDelete = "این ارگان قابل حذف نمیباشد";
        public const string VALIDATION_ERROR_OrganSarfaslHasSahmie = "به این ارگان سرفصل سهمیه تخصیص داده شده";


        public const string Period = "دوره";
        public const string PeriodId = "شناسه دوره";
        public const string PeriodFromDate = "تاریخ شروع دوره";
        public const string PeriodToDate = "تاریخ پایان دوره";
        public const string PeriodTitle = "نام دوره";
        public const string PeriodDescription = "توضیحات دوره";
        public const string PeriodDuration = "محدوده تاریخ  دوره";
        public const string PeriodType = "عملیات دوره";

        public const string SubPeriod = "زیر دوره";
        public const string SubPeriodId = "شناسه زیردوره";
        public const string SubPeriodFromDate = "تاریخ شروع زیر دوره";
        public const string SubPeriodToDate = "تاریخ پایان زیر دوره";
        public const string SubPeriodTitle = "نام زیر دوره";
        public const string SubPeriodDescription = "توضیحات زیر دوره";
        public const string SubPeriodDuration = "محدوده تاریخ زیر دوره";
        public const string VALIDATION_ERROR_Overlaps_WithAnotherSubPeriod = "در این بازه زمانی زیر دوره وجود دارد";
        public const string BonyadShahid = "بنیاد شهید";

        public const string IsFollowParent = "به تبع";
        public const string TypeRegistry = "نوع سهمیه";
        public const string IsActive = "فعال";
        public const string SahmiehCount = "تعداد سهمیه";
        public const string ManagerUserId = "شناسه کاربر";
        public const string ManagerUserFirstName = "نام کاربر";
        public const string ManagerUserLastName = "نام خانوادگی کاربر";
        public const string ManagerUserNationalCode = "کدملی کاربر";
        public const string ManagerUserMobileNo = "موبایل کاربر";
        #endregion Person

        #endregion ValidationMessage

        #region Enum

        public const string Haj = ("حج تمتع");
        public const string Umrah = ("عمره مفرده");

        #endregion
    }
}