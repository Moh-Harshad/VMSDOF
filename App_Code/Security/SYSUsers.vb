
Imports System.Data
Imports System.Runtime.Serialization

Namespace SmartV.Security

    <Serializable>
    Public Class SYSUsers
        Implements ISerializable
#Region "MEMBERS"
        Private _pUserID As String
        Private _ID As Integer
        Private _gate As Integer
        Private _section As Integer
        Private _division As Integer

        Private _sysID As Integer
        Private _userID As String
        Private _loginName As String
        Private _employeename As String
        Private _password As String
        Private _groupid As Integer
        Private _locid As Integer
        Private _encryptPass As String
        Private _status As Boolean
        Private _encrptPassOld As String
        Private _encrptPassNew As String
        Private _updatetime As Date
        Private _fullName As String
        Private _fullNameAR As String
        Private _LocationName As String
        Private _LocationNameEn As String
        Private _UserType As Integer
        Private _UserTypeNameEn As String
        Private _UserTypeName As String
        Private _CompanyGrp As Integer

        Private _AllowedFormsIDs As String

        Private _GroupType As String
        Private _printPerv As Boolean
        Private _approvePerv As Boolean
        Private _savePerv As Boolean
        Private _deletePerv As Boolean

        Private _UserEmail As String
        Private _UserPhone As String
        Private _Active As Integer
        Private _IsFirstLogin As Integer


        Private _CardNo As String
        Private _LoginTime As String
        Private _ActiveDirectory As Integer
        Private _SystemType As Integer
        Private _isadmin As Integer


        Private _Section_Desc As String
        Private _Division_Desc As String
        Private _Section_Desc_Ar As String
        Private _Division_Desc_Ar As String
        Private _Mobile As String
        Private _Email As String

        Private _BuildingID As Integer
        Private _BuildingLogo As String
        Private _FloorID As Integer
        Private _RoomID As Integer
        Private _CheckAvailability As Integer
        Private _CompanyUserTypeID As Integer
        Private _CompanyUserTypeNameEn As String
        Private _CompanyUserTypeNameAr As String

        Private _GroupAr As String
        Private _GroupEn As String
        Private _TransYear As String
        Private _Extension As String
        Private _CompanyGrpID As Integer
        Private _SystemTypeEn As String
        Private _SystemTypeAr As String
        Private _Adprivilege As DataTable
        Private _VehicleGraceFrom As String

        Private _IsWatchListGlobal As Integer
        Private _AllowWatchListDelete As Integer
        Private _VipVisitType As Integer
        Private _UserPin As String
        Private _PhoneNumber As String
        Private _BuildingAr As String
        Private _BuildingEn As String
        Private _IsRbsIntegration As Integer
        Private _IsMoiIntegration As Integer
        Private _EnableOtherDocuments As Integer
        Private _IsEvs As Integer
#End Region


#Region "PROPERTIES"
        Public Property IsEvs() As Integer
            Get
                Return _IsEvs
            End Get
            Set(ByVal value As Integer)
                _IsEvs = value
            End Set

        End Property

        Public Property EnableOtherDocuments() As Integer
            Get
                Return _EnableOtherDocuments
            End Get
            Set(ByVal value As Integer)
                _EnableOtherDocuments = value
            End Set


        End Property
        Public Property IsMoiIntegration() As Integer
            Get
                Return _IsMoiIntegration
            End Get
            Set(ByVal value As Integer)
                _IsMoiIntegration = value
            End Set

        End Property

        Public Property BuildingAr() As String
            Get
                Return _BuildingAr
            End Get
            Set(ByVal value As String)
                _BuildingAr = value
            End Set

        End Property
        Public Property BuildingEn() As String
            Get
                Return _BuildingEn
            End Get
            Set(ByVal value As String)
                _BuildingEn = value
            End Set

        End Property
        Public Property IsRbsIntegration() As Integer
            Get
                Return _IsRbsIntegration
            End Get
            Set(ByVal value As Integer)
                _IsRbsIntegration = value
            End Set

        End Property
        Public Property PhoneNumber() As String
            Get
                Return _PhoneNumber
            End Get
            Set(ByVal value As String)
                _PhoneNumber = value
            End Set

        End Property

        Public Property UserPin() As String
            Get
                Return _UserPin
            End Get
            Set(ByVal value As String)
                _UserPin = value
            End Set

        End Property

        Public Property VipVisitType() As Integer
            Get
                Return _VipVisitType
            End Get
            Set(ByVal value As Integer)
                _VipVisitType = value
            End Set

        End Property
        Public Property IsWatchListGlobal() As Integer
            Get
                Return _IsWatchListGlobal
            End Get
            Set(ByVal value As Integer)
                _IsWatchListGlobal = value
            End Set

        End Property
        Public Property AllowWatchListDelete() As Integer
            Get
                Return _AllowWatchListDelete
            End Get
            Set(ByVal value As Integer)
                _AllowWatchListDelete = value
            End Set

        End Property
        Public Property BuildingLogo() As String
            Get
                Return _BuildingLogo
            End Get
            Set(ByVal value As String)
                _BuildingLogo = value
            End Set
        End Property
        Public Property SystemTypeEn() As String
            Get
                Return _SystemTypeEn
            End Get
            Set(ByVal value As String)
                _SystemTypeEn = value
            End Set
        End Property

        Public Property SystemTypeAr() As String
            Get
                Return _SystemTypeAr
            End Get
            Set(ByVal value As String)
                _SystemTypeAr = value
            End Set
        End Property


        Public Property CompanyGrpID() As Integer
            Get
                Return _CompanyGrpID
            End Get
            Set(ByVal value As Integer)
                _CompanyGrpID = value
            End Set

        End Property
        Public Property TransYear() As String
            Get
                Return _TransYear
            End Get
            Set(ByVal value As String)
                _TransYear = value
            End Set
        End Property

        Public Property GroupAr() As String
            Get
                Return _GroupAr
            End Get
            Set(ByVal value As String)
                _GroupAr = value
            End Set
        End Property

        Public Property GroupEn() As String
            Get
                Return _GroupEn
            End Get
            Set(ByVal value As String)
                _GroupEn = value
            End Set
        End Property

        Public Property CompanyUserTypeNameEn() As String
            Get
                Return _CompanyUserTypeNameEn
            End Get
            Set(ByVal value As String)
                _CompanyUserTypeNameEn = value
            End Set
        End Property

        Public Property CompanyUserTypeNameAr() As String
            Get
                Return _CompanyUserTypeNameAr
            End Get
            Set(ByVal value As String)
                _CompanyUserTypeNameAr = value
            End Set
        End Property

        Public Property Extension() As String
            Get
                Return _Extension
            End Get
            Set(ByVal value As String)
                _Extension = value
            End Set
        End Property

        Public Property CompanyUserTypeID() As Integer
            Get
                Return _CompanyUserTypeID
            End Get
            Set(ByVal value As Integer)
                _CompanyUserTypeID = value
            End Set
        End Property

        Public Property CheckAvailability() As Integer
            Get
                Return _CheckAvailability
            End Get
            Set(ByVal value As Integer)
                _CheckAvailability = value
            End Set
        End Property

        Public Property pUserID() As String
            Get
                Return _pUserID
            End Get
            Set(ByVal value As String)
                _pUserID = value
            End Set
        End Property

        Public Property CompanyGrp() As Integer
            Get
                Return _CompanyGrp
            End Get
            Set(ByVal value As Integer)
                _CompanyGrp = value
            End Set
        End Property

        Public Property Division() As Integer
            Get
                Return _division
            End Get
            Set(ByVal value As Integer)
                _division = value
            End Set
        End Property
        Public Property Section() As Integer
            Get
                Return _section
            End Get
            Set(ByVal value As Integer)
                _section = value
            End Set
        End Property
        Public Property Gate() As Integer
            Get
                Return _gate
            End Get
            Set(ByVal value As Integer)
                _gate = value
            End Set
        End Property

        Public Property Email() As String
            Get
                Return _Email
            End Get
            Set(ByVal value As String)
                _Email = value
            End Set
        End Property
        Public Property EncrptPassOld() As String
            Get
                Return _encrptPassOld
            End Get
            Set(ByVal value As String)
                _encrptPassOld = value
            End Set
        End Property

        Public Property UpdateTime() As Date
            Get
                Return _updatetime
            End Get
            Set(ByVal value As Date)
                _updatetime = value
            End Set
        End Property
        Public Property EncrptPassNew() As String
            Get
                Return _encrptPassNew
            End Get
            Set(ByVal value As String)
                _encrptPassNew = value
            End Set
        End Property

        Public Property Status() As Boolean
            Get
                Return _status
            End Get
            Set(ByVal value As Boolean)
                _status = value
            End Set
        End Property

        Public Property EncryptPass() As String
            Get
                Return _encryptPass
            End Get
            Set(ByVal value As String)
                _encryptPass = value
            End Set
        End Property

        Public Property UsrID() As String
            Get
                Return _userID
            End Get
            Set(ByVal value As String)
                _userID = value
            End Set
        End Property
        Public Property Mobile() As String
            Get
                Return _Mobile
            End Get
            Set(ByVal value As String)
                _Mobile = value
            End Set
        End Property
        Public Property ID() As Integer
            Get
                Return _ID
            End Get
            Set(ByVal value As Integer)
                _ID = value
            End Set
        End Property
        Public Property SysID() As Integer
            Get
                Return _sysID
            End Get
            Set(ByVal value As Integer)
                _sysID = value
            End Set
        End Property
        Public Property UserType() As Integer
            Get
                Return _UserType
            End Get
            Set(ByVal value As Integer)
                _UserType = value
            End Set
        End Property
        Public Property UserTypeNameEn() As String
            Get
                Return _UserTypeNameEn
            End Get
            Set(ByVal value As String)
                _UserTypeNameEn = value
            End Set
        End Property
        Public Property UserTypeName() As String
            Get
                Return _UserTypeName
            End Get
            Set(ByVal value As String)
                _UserTypeName = value
            End Set
        End Property
        Public Property LoginName() As String
            Get
                Return _loginName
            End Get
            Set(ByVal value As String)
                _loginName = value
            End Set
        End Property
        Public Property EmployeeID() As String
            Get
                Return _employeename
            End Get
            Set(ByVal value As String)
                _employeename = value
            End Set
        End Property

        Public Property Password() As String
            Get
                Return _password
            End Get
            Set(ByVal value As String)
                _password = value
            End Set
        End Property

        Public Property GroupId() As Integer
            Get
                Return _groupid
            End Get
            Set(ByVal value As Integer)
                _groupid = value
            End Set
        End Property
        Public Property LocID() As Integer
            Get
                Return _locid
            End Get
            Set(ByVal value As Integer)
                _locid = value
            End Set
        End Property
        Public Property fullName() As String
            Get
                Return _fullName
            End Get
            Set(ByVal value As String)
                _fullName = value
            End Set
        End Property

        Public Property fullNameAR() As String
            Get
                Return _fullNameAR
            End Get
            Set(ByVal value As String)
                _fullNameAR = value
            End Set
        End Property

        Public Property LocationName() As String
            Get
                Return _LocationName
            End Get
            Set(ByVal value As String)
                _LocationName = value
            End Set
        End Property
        Public Property LocationNameEn() As String
            Get
                Return _LocationNameEn
            End Get
            Set(ByVal value As String)
                _LocationNameEn = value
            End Set
        End Property
        Public Property AllowedFormsIDs() As String
            Get
                Return _AllowedFormsIDs
            End Get
            Set(ByVal value As String)
                _AllowedFormsIDs = value
            End Set
        End Property



        Public Property Section_Desc_Ar() As String
            Get
                Return _Section_Desc_Ar
            End Get
            Set(ByVal value As String)
                _Section_Desc_Ar = value
            End Set
        End Property



        Public Property Section_Desc_en() As String
            Get
                Return _Section_Desc
            End Get
            Set(ByVal value As String)
                _Section_Desc = value
            End Set
        End Property


        Public Property Division_Desc_Ar() As String
            Get
                Return _Division_Desc_Ar
            End Get
            Set(ByVal value As String)
                _Division_Desc_Ar = value
            End Set
        End Property



        Public Property Division_Desc_en() As String
            Get
                Return _Division_Desc
            End Get
            Set(ByVal value As String)
                _Division_Desc = value
            End Set
        End Property

        Public Property GroupType() As String
            Get
                Return _GroupType
            End Get
            Set(ByVal value As String)
                _GroupType = value
            End Set
        End Property
        Public Property ApprovePerv() As Boolean
            Get
                Return _approvePerv
            End Get
            Set(ByVal value As Boolean)
                _approvePerv = value
            End Set
        End Property

        Public Property SavePerv() As Boolean
            Get
                Return _savePerv
            End Get
            Set(ByVal value As Boolean)
                _savePerv = value
            End Set
        End Property
        Public Property DeletePerv() As Boolean
            Get
                Return _deletePerv
            End Get
            Set(ByVal value As Boolean)
                _deletePerv = value
            End Set
        End Property
        Public Property PrintPerv() As Boolean
            Get
                Return _printPerv
            End Get
            Set(ByVal value As Boolean)
                _printPerv = value
            End Set
        End Property

        Public Property UserEmail() As String
            Get
                Return _UserEmail
            End Get
            Set(ByVal value As String)
                _UserEmail = value
            End Set
        End Property

        Public Property UserPhone() As String
            Get
                Return _UserPhone
            End Get
            Set(ByVal value As String)
                _UserPhone = value
            End Set
        End Property
        Public Property Isadmin() As Integer
            Get
                Return _isadmin
            End Get
            Set(ByVal value As Integer)
                _isadmin = value
            End Set
        End Property

        Public Property Active() As Integer
            Get
                Return _Active
            End Get
            Set(ByVal value As Integer)
                _Active = value
            End Set
        End Property
        Public Property ActiveDirectory() As Integer
            Get
                Return _ActiveDirectory
            End Get
            Set(ByVal value As Integer)
                _ActiveDirectory = value
            End Set
        End Property
        Public Property IsFirstLogin() As Integer
            Get
                Return _IsFirstLogin
            End Get
            Set(ByVal value As Integer)
                _IsFirstLogin = value
            End Set
        End Property

        Public Property CardNo() As String
            Get
                Return _CardNo
            End Get
            Set(ByVal value As String)
                _CardNo = value
            End Set
        End Property


        Public Property Division_Desc() As String
            Get
                Return _Division_Desc
            End Get
            Set(ByVal value As String)
                _Division_Desc = value
            End Set
        End Property
        Public Property Section_Desc() As String
            Get
                Return _Section_Desc
            End Get
            Set(ByVal value As String)
                _Section_Desc = value
            End Set
        End Property

        Public Property LoginTime() As String
            Get
                Return _LoginTime
            End Get
            Set(ByVal value As String)
                _LoginTime = value
            End Set
        End Property
        Public Property SystemType() As Integer
            Get
                Return _SystemType
            End Get
            Set(ByVal value As Integer)
                _SystemType = value
            End Set
        End Property


        Public Property BuildingID() As Integer
            Get
                Return _BuildingID
            End Get
            Set(ByVal value As Integer)
                _BuildingID = value
            End Set
        End Property
        Public Property FloorID() As Integer
            Get
                Return _FloorID
            End Get
            Set(ByVal value As Integer)
                _FloorID = value
            End Set
        End Property
        Public Property RoomID() As Integer
            Get
                Return _RoomID
            End Get
            Set(ByVal value As Integer)
                _RoomID = value
            End Set
        End Property
        Public Property Adprivilege() As DataTable
            Get
                Return _Adprivilege
            End Get
            Set(ByVal value As DataTable)
                _Adprivilege = value
            End Set
        End Property



#End Region

#Region "CONSTRUCTOR"

        Public Sub New()
            _ID = 0
        End Sub

        Public Sub New(ByVal i_userID As Integer)
            _ID = i_userID
        End Sub


#End Region


        Public Sub GetObjectData(info As SerializationInfo, context As StreamingContext) Implements ISerializable.GetObjectData
            Throw New NotImplementedException()
        End Sub


    End Class



End Namespace
