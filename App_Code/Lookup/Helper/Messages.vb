Imports Microsoft.VisualBasic

Public Class Messages
    Public Const success As String = "success"
    Public Const err As String = "error"
    Public Const info As String = "info"
    Public Const warning As String = "warning"

    Public Const SavingSuccessAr As String = "تمت عملية الحفظ بنجاح"
    Public Const SavingSuccessEn As String = "Saved successfully"
    Public Const SavingErrorAr As String = "خطا في عملية الحفظ"
    Public Const SavingErrorEn As String = "Error while saving"

    Public Const DeleteSuccessAr As String = "تمت عملية الحذف بنجاح"
    Public Const DeleteSuccessEn As String = "Deleted successfully"
    Public Const DeleteErrorAr As String = "خطا في عملية الحذف"
    Public Const DeleteErrorEn As String = "Error while deleting"

    Public Const UpdateSuccessAr As String = "تمت عملية التعديل بنجاح"
    Public Const UpdateSuccessEn As String = "Updated successfully"
    Public Const UpdateErrorAr As String = "خطا في عملية التعديل"
    Public Const UpdateErrorEn As String = "Error while updating"

    Public Const AppNoAr As String = "يجب انشاء طلب الزيارة اولا"
    Public Const AppNoEn As String = "Please, create visit application first"

    Public Const IDNoAr As String = "رقم الهوية غير صحيح"
    Public Const IDNoEn As String = "Please, enter correct Emirates ID No"

    Public Const DeleteConfirmAr As String = "هل انت متاكد من الحذف"
    Public Const DeleteConfirmEn As String = "Are you sure you want to delete?"

    Public Const AppProcessErrorAr As String = "خطا في اعتماد الطلب"
    Public Const AppProcessErrorEn As String = "Request Action error"

    Public Const AppProcessSuccessAr As String = "تم اعتماد الطلب"
    Public Const AppProcessSuccessEn As String = "Application Done"

    Public Const NotExistIDNAr As String = "لا يوجد زيارات لهذا الشخص"
    Public Const NotExistIDNEn As String = "No visits for this person"

    Public Const AppUnderProcessAr As String = "الطلب قيد التعديل من قبل موظف آخر، لا يمكن تعديله"
    Public Const AppUnderProcessEn As String = "The application is under process by another employee, can not be edit."

    Public Const AppApprovedAr As String = "الطلب تم الموافقة عليه، لا يمكن تعديله"
    Public Const AppApprovedEn As String = "The application is approved can not be edit."

    Public Const AppRejectedAr As String = "الطلب تم رفضه، لا يمكن تعديله"
    Public Const AppRejectedEn As String = "The application is rejected, can not be edit."

    Public Const AppCanceledAr As String = "الطلب تم الغاءه، لا يمكن تعديله"
    Public Const AppCanceledEn As String = "The application is Canceled, can not be edit."

    Public Const ExpireGateDateAr As String = "تصريح الزيارة منتهي الصلاحية"
    Public Const ExpireGateDateEn As String = "Visit Permit date is expired"

    Public Const CheckInAlreadyDoneAr As String = "تمت عملية الدخول مسبقا"
    Public Const CheckInAlreadyDoneEn As String = "Checkin is already done"

    Public Const VisitorCheckedInAr As String = "لا يمكن التعديل ، لديك زوار سجلواالدخول"
    Public Const VisitorCheckedInEn As String = "Cannot edit, you have visitors already checked in"

    Public Const CheckInNotAllowAr As String = "لا يمكن تسجيل الوصول قبل موعد بدء الزيارة"
    Public Const CheckInNotAllowEn As String = "Cannot check-in before visit start time"

    Public Const CheckInErrorAr As String = "خطأ في عملية الدخول"
    Public Const CheckInErrorEn As String = "Error in Checkin"

    Public Const HostApproveAr As String = "تم إرسال الطلب للإعتماد"
    Public Const HostApproveEn As String = "Send for host approval"

    Public Const SelectedAssetsAr As String = "الرجاء التاكد من جميع مقتنيات الزائر"
    Public Const SelectedAssetsEn As String = "Please, checl all visitor's assets"

    Public Const SelectedCheckOutAr As String = "الرجاء التاكد من سجل واحد على الاقل"
    Public Const SelectedCheckOutEn As String = "Please, at least select one record"

    Public Const CheckOutSuccessAr As String = "تم تسجيل خروج الزائر"
    Public Const CheckOutSuccessEn As String = "Check-out done"

    Public Const CheckOutErrorAr As String = "خطأ في تسجيل خروج الزائر"
    Public Const CheckOutErrorEn As String = "Error in checkout process"

    Public Const SystemErrAr As String = "خطا في النظام"
    Public Const SystemErrEn As String = "System Error"

    Public Const CompanyVisitDurationAr As String = "يجب ان لا تزيد فترة زيارة الشركات عن 13 يوم"
    Public Const CompanyVisitDurationEn As String = "Company visit duration, it should not be more than 13 days"

    Public Const DeleteVisitWithAllRelationDataAr As String = "النظام سوف يحذف كل البيانات المتعلقة بهذا الطلب"
    Public Const DeleteVisitWithAllRelationDataEn As String = "Are you sure to delete?"

    Public Const CloseAppAr As String = "تم اغلاق الطلب"
    Public Const CloseAppEn As String = "Application Closed"

    Public Const CancelAppAr As String = "تم الغاء الطلبات المختارة"
    Public Const CancelAppEn As String = "Selected visit requests have been Cancelled"

    Public Const UserSettingsAr As String = "لا يوجد اعدادات"
    Public Const UserSettingsEn As String = "No settings"

    Public Const VisitorEmailNotMatchAr As String = "البريد الالكتروني غير متطابق مع الزائر"
    Public Const VisitorEmailNotMatchEn As String = "The inserted email is not matching with visitor email"

    Public Const CurrentStartVisitDateAr As String = "يجب ان يكون تاريخ بدء الزيارة في الحاضر"
    Public Const CurrentStartVisitDateEn As String = "Visit start Date should be in present dates"

    Public Const CurrentEndVisitDateAr As String = "يجب ان يكون تاريخ انتهاء الزيارة في الحاضر"
    Public Const CurrentEndVisitDateEn As String = "Visit end Date should be in present dates"

    Public Const VisitEndTimeBiggerStartTimeAr As String = "يجب أن يكون وقت انتهاء الزيارة أكبر من وقت بدء الزيارة"
    Public Const VisitEndTimeBiggerStartTimeEn As String = "Visit end time should be bigger than visit start time"

    Public Const VisitorPhotoAr As String = "ادخل صورة الزائر"
    Public Const VisitorPhotoEn As String = "Insert Visitor's photo"

    Public Const PrintVisitCardErrAr As String = "خطا في طباعة بطاقة الزائر"
    Public Const PrintVisitCardErrEn As String = "Error in printing visit card"

    Public Const VisitorEIDANoNotMatchAr As String = "رقم الهوية الاماراتية غير متطابقة مع الزائر"
    Public Const VisitorEIDANoNotMatchEn As String = "Emirates ID No is not matching with selected visitor"

    Public Const VisitorEIDANoReqAr As String = "الرجاء ادخال رقم الهوية"
    Public Const VisitorEIDANoReqEn As String = "Please insert Emirates ID No"

    Public Const VisitorEIDANoExpiredAr As String = "الهوية منتهية الصلاحية"
    Public Const VisitorEIDANoExpiredEn As String = "Expired Emirates ID"

    Public Const VisitorDocExpiredAr As String = "الوثيقة منتهية الصلاحية"
    Public Const VisitorDocExpiredEn As String = "Document is expired"

    Public Const DocNoRequiredAr As String = "رقم الوثيقة مطلوب"
    Public Const DocNoRequiredEn As String = "Document number is required"

    Public Const DocExpiryDateRequiredAr As String = "تاريخ الوثيقة مطلوب"
    Public Const DocExpiryDateRequiredEn As String = "Document expiry date is required"

    Public Const VisitorPassportNoReqAr As String = "الرجاء ادخال رقم جواز السفر"
    Public Const VisitorPassportNoReqEn As String = "Please insert Passport No"

    Public Const VisitorPassportExpiredAr As String = "جواز السفر منتهي الصلاحية"
    Public Const VisitorPassportExpiredEn As String = "Expired Passport"

    Public Const RePrintVisitCardErrAr As String = "البيانات غير متوفرة للطباعة"
    Public Const RePrintVisitCardErrEn As String = "Card details is not avilable to Reprint"

    Public Const GateExpireAr As String = "يجب ان يكون تاريخ انتهاء التصريح اكبر من التاريخ الحالي"
    Public Const GateExpireEn As String = "Gate pass should be larger than current date"

    Public Const UserNotExistAr As String = "المستخدم غير موجود بقاعدة البيانات"
    Public Const UserNotExistEn As String = "User not exist in DB"

    Public Const VisitorsRequiredAr As String = "يجب إضافة الزوار اولا"
    Public Const VisitorsRequiredEn As String = "Please, insert visitors"

    Public Const WatchListExistAr As String = "لا يمكن المتابعة, يوجد زوار محظورين"
    Public Const WatchListExistEn As String = "Can not complete, Watch list visitors"

    Public Const WatchListExistWarningAr As String = "لديك زوار في القائمة المحظورة، هل تريد المتابعة؟"
    Public Const WatchListExistWarningEn As String = "You have watch list visitors, continue?"

    Public Const CantAddVisitorFromSameGroupAr As String = "لا يمكن إضافة الزائر والمضيف في نفس المجموعة"
    Public Const CantAddVisitorFromSameGroupEn As String = "Can not add, visitor and host are on the same group"

    Public Const HostRequiredAr As String = "يجب إضافة المضيف"
    Public Const HostRequiredEn As String = "Please, insert the host"

    Public Const BuildingRequiredAr As String = "يجب إضافة المبنى"
    Public Const BuildingRequiredEn As String = "Please, select the building"

    Public Const FloorRequiredAr As String = "يجب إضافة الطابق"
    Public Const FloorRequiredEn As String = "Please, select the floor"

    Public Const SectionRequiredAr As String = "يجب إضافة القسم"
    Public Const SectionRequiredEn As String = "Please, select section"

    Public Const DivisionRequiredAr As String = "يجب إضافة الادارة"
    Public Const DivisionRequiredEn As String = "Please, select division"

    Public Const HostNotAvailableAr As String = "المضيف غير موجود حاليا"
    Public Const HostNotAvailableEn As String = "Sorry, host not available"

    Public Const VisitorsSameDocNoAr As String = "لا تستطيع اضافة زائر, رقم الوثيقة مستخدم من قبل زائر اخر"
    Public Const VisitorsSameDocNoEn As String = "Can not add new visitor with, document number already exist"

    Public Const EmailReuiredAr As String = "البريد الالكتروني مطلوب"
    Public Const EmailReuiredEn As String = "Email Is required"

    Public Const EmailWrongFormatAr As String = "خطأ في البريد الالكتروني"
    Public Const EmailWrongFormatEn As String = "Wrong Email format"

    Public Const MobileNoReuiredAr As String = "رقم الهاتف مطلوب"
    Public Const MobileNoReuiredEn As String = "Mobile number Is required"

    Public Const VisitorNameReuiredAr As String = "اسم الزائر مطلوب"
    Public Const VisitorNameReuiredEn As String = "Visitor name Is required"

    Public Const CompanyNameReuiredAr As String = "اسم الشركة مطلوب"
    Public Const CompanyNameReuiredEn As String = "Company name Is required"

    Public Const CompanyNameLengthAr As String = "الحد الأدنى المطلوب 3 أحرف لاسم الشركة"
    Public Const CompanyNameLengthEn As String = "Minimum 3 characters required for company name"

    Public Const CompanyNameSpecialCharAr As String = "لا توجد أحرف خاصة لاسم الشركة"
    Public Const CompanyNameSpecialCharEn As String = "No special characters for company name"

    Public Const NationalityReuiredAr As String = "الجنسية مطلوب"
    Public Const NationalityReuiredEn As String = "Nationality Is required"

    Public Const DocumentTypeReuiredAr As String = "نوع الوثيقة مطلوب"
    Public Const DocumentTypeReuiredEn As String = "Document type Is required"

    Public Const UserIDReuiredAr As String = "إسم المستخدم مطلوب"
    Public Const UserIDReuiredEn As String = "User ID Is required"

    Public Const EmpCardNoReuiredAr As String = "الرقم الوظيفي مطلوب"
    Public Const EmpCardNoReuiredEn As String = "Employee Number Is required"

    Public Const UnitReuiredAr As String = "الوحدة مطلوب"
    Public Const UnitReuiredEn As String = "Unit Is required"

    Public Const AttachmentReuiredAr As String = "الرجاء وضع الملف المناسب"
    Public Const AttachmentReuiredEn As String = "Please, upload proper file"

    Public Const DepartmentReuiredAr As String = "الإدارة مطلوبة"
    Public Const DepartmentReuiredEn As String = "Division Is required"

    Public Const EmailExistAr As String = "البريد الألكتروني موجود"
    Public Const EmailExistEn As String = "Email already exist"

    Public Const UserIDExistAr As String = "إسم المستخدم موجود"
    Public Const UserIDExistEn As String = "User ID already exist"

    Public Const CardNoExistAr As String = "الرقم الوظيفي موجود"
    Public Const CardNoExistEn As String = "Card number already exist"

    Public Const CancelAppConfirmAr As String = "إلغاء طلبات الزيارة, استمرار؟"
    Public Const CancelAppConfirmEn As String = "Selected visits will be cancelled, continue?"

    Public Const AlreadyRejectAppAr As String = "تم رفض الطلب مسبقا"
    Public Const AlreadyRejectAppEn As String = "Visit request already rejected before."

    Public Const AlreadyApproveAppAr As String = "تم الموافقة على الطلب مسبقا"
    Public Const AlreadyApproveAppEn As String = "Visit request already approved before."

    Public Const ExpiredUrlAr As String = "الرابط غير مفعل"
    Public Const ExpiredUrlEn As String = "Expired Url"

    Public Const VisitorsSheetEmptyAr As String = "لا يوجد بيانات"
    Public Const VisitorsSheetEmptyEn As String = "No available data"

    Public Const FloorsRequiredAr As String = "يجب اختيار الطوابق"
    Public Const FloorsRequiredEn As String = "Floors is required to activate the card"

    Public Const CardInactiveAr As String = "البطاقة غير مفعلة"
    Public Const CardInactiveEn As String = "The card is inactive"

    Public Const VisitorNotActiveAr As String = "عدم السماح بدخول هذا الزائر"
    Public Const VisitorNotActiveEn As String = "Not allow to enter this visitor"

    Public Const CardNotAvailableAr As String = "البطاقة غير متوفرة للإلغاء"
    Public Const CardNotAvailableEn As String = "Card not available to cancel"

    Public Const CardIsUsedAr As String = "البطاقة مستخدمة من قبل موظف آخر"
    Public Const CardIsUsedEn As String = "Card is used by other employee"


    Public Const MaxVisitorsAr As String = "لا يمكن إضافة زوار ، وصلت إلى الحد الأقصى للزوار"
    Public Const MaxVisitorsEn As String = "Cannot add visitors, reached the maximum visitors limit"

    Public Const MaxVisitRequestAr As String = "لا يمكن إنشاء طلب زيارة ، تم الوصول إلى الحد الأقصى لطلبات الزيارة"
    Public Const MaxVisitRequestEn As String = "Cannot create visit request for current date, reached maximum number of visitors allowed"

    Public Const MaxVisitorsPerRequestAr As String = "لا يمكن إضافة زوار ، تم الوصول إلى الحد الأقصى لعدد الزوار لكل طلب واحد"
    Public Const MaxVisitorsPerRequestEn As String = "Cannot add visitors, reached maximum number of visitors allowed per single request"

    Public Const CeactivateCardsAr As String = "سيتم إلغاء البطاقة، هل تريد المتابعة؟"
    Public Const CeactivateCardsEn As String = "Selected card will be deactivate, continue?"

    Public Const CardAlreadyIsUsedAr As String = "البطاقة مستخدمة من قبل زائر اخر"
    Public Const CardAlreadyIsUsedEn As String = "Access Card No is used by other visitor, please use different Access Card No."

    Public Const AccessCardRequiredAr As String = "بطاقة الدخول مطلوبة"
    Public Const AccessCardRequiredEn As String = "Access Card No is required"

    Public Const ActionErrorAr As String = "لا يمكن إتمام هذا الإجراء ، الرجاء مراجعة المسؤول"
    Public Const ActionErrorEn As String = "Can not complete this action, Please review the administrator"

    Public Const WaitingSecurityApproveAr As String = "تم إرسال الطلب للحصول على الموافقة الأمنية"
    Public Const WaitingSecurityApproveEn As String = "Application has been sent for security approve"

    Public Const VisitorBookSaveErrorAr As String = "خطأ في حفظ كتاب الزائر"
    Public Const VisitorBookSaveErrorEn As String = "Error in save visitor book"

    Public Const SecurityApproveSaveErrorAr As String = "خطأ في إرسال الطلب إلى الأمن"
    Public Const SecurityApproveSaveErrorEn As String = "Error in sending the request to the security"

    Public Const EvacuationNotificationAr As String = "تم إرسال اشعار للزوار"
    Public Const EvacuationNotificationEn As String = "Notification sent to visitors"
    Public Const ErrorBuldingSelectAr As String = "يرجى اختيار مبنى واحد على الاقل"
    Public Const ErrorBuldingSelectEn As String = "Please select one building at least"

    Public Const ErrorBuldingAlreadyExistAr As String = "تم الادخال من قبل"
    Public Const ErrorBuldingAlreadyExistEn As String = "Already you entered this slection"

    Public Const SecurityVisitorApproveAr As String = "تمت الموافقة على الزائر"
    Public Const SecurityVisitorApproveEn As String = "Visitor has been approved"

    Public Const SecurityVisitorRejectAr As String = "تم رفض الزائر"
    Public Const SecurityVisitorRejectEn As String = "Visitor has been rejected"

    Public Const WrongQrAr As String = "خطا في رمز الاجابة"
    Public Const WrongQrEn As String = "Wrong Qr"

    Public Shared Sub ShowMessage(Message As String, type As String, Page As Page)
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), System.Guid.NewGuid().ToString(), "ShowMessage('" + Message + "','" + type + "');", True)
    End Sub

    Public Class DbMessages
        Public Const VisitorsAr As String = "يجب اضافة الزوار اولا"
        Public Const VisitorsEn As String = "Please, create visitors first"
    End Class
End Class
