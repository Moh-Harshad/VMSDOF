<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme" AutoEventWireup="false" CodeFile="DashboardCheckIn.aspx.vb" Inherits="VIP_DashboardCheckIn" %>

<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />
    <div class="close_button1">
        <a href="DashBoard.aspx">
            <img src="../Images/Icons/Cancelo.png" />
        </a>
    </div>
    <asp:UpdatePanel ID="upEIDA" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsCheckIn" runat="server" ShowMessageBox="true" ShowSummary="false" ValidationGroup="CheckIn" />

            <div class="Svpanel">
                <h3>
                    <asp:Label ID="lblLegendtxt" runat="server" CssClass="newHeaderPagetxt" meta:resourcekey="lblLegendtxt"></asp:Label>
                </h3>

                <div class="row" id="divReader">
                    <div class="col-md-12">
                        <div class="panel with-nav-tabs panel-default changebg">
                            <div class="tab-content">
                                <div>
                                    <div class="row">
                                        <div class="col-md-4">
                                            <div class="pull-left">
                                                <asp:Label ID="lblDocType" runat="server" Text="<%$ Resources:Strings,DocumentType %>"></asp:Label>
                                            </div>
                                            <asp:DropDownList ID="ddlDocType" runat="server" AppendDataBoundItems="True" onchange="SetFields();" ClientIDMode="Static">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-5 mar-33">
                                            <asp:Label ID="Label1" runat="server" Text="&nbsp;"></asp:Label>
                                            <input type="button" style="margin: 0" class="btn btn-default btn-sml Bt-Add" id="btnRead" onclick="ReadData();" value="<%=Resources.Strings.btnReadOwnerData %>" />
                                        </div>
                                        <div class="col-md-3 img-profile-parent">
                                            <div class="checkinsucess img-profile-user">
                                                <asp:Image runat="server" ClientIDMode="Static" ID="imgPhoto" CssClass="pro_img" Style="border: 1px solid #d5d5db;" ImageUrl="~/assets/img/profileImg.jpg" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblEmail" runat="server" Text="<%$ Resources:Strings,Email %>"></asp:Label>
                                            </div>
                                            <asp:TextBox runat="server" ID="txtEmail" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblMobNo" runat="server" Text="<%$ Resources:Strings,MobileNo %>"></asp:Label>
                                            </div>
                                            <asp:TextBox runat="server" ID="txtMobileNo" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblNameAr" runat="server" Text="<%$ Resources:Strings,ArabicName %>"></asp:Label>
                                            </div>
                                            <asp:TextBox runat="server" ID="txtNameAr" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblNameEn" runat="server" Text="<%$ Resources:Strings,EnglishName %>"></asp:Label>
                                            </div>
                                            <asp:TextBox runat="server" ID="txtNameEn" ClientIDMode="Static"></asp:TextBox>
                                            <asp:HiddenField ID="hfPhoto" runat="server" ClientIDMode="Static" />
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblNationality" runat="server" Text="<%$ Resources:Strings,Nationality %>"></asp:Label>
                                            </div>
                                            <asp:DropDownList ID="ddlNationality" runat="server" AppendDataBoundItems="True" ClientIDMode="Static">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblDateofbirth" runat="server" Text="<%$ Resources:Strings,DOB %>"></asp:Label>
                                            </div>
                                            <Telerik:RadDatePicker ID="txtDob" runat="server" TabIndex="1" MinDate="1900-01-01" ClientIDMode="Static"
                                                Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                                WrapperTableSummary="Table holding date picker control for selection of dates.">
                                                <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                    <SpecialDays>
                                                        <Telerik:RadCalendarDay Repeatable="Today" Date="">
                                                            <ItemStyle CssClass="rcToday" />
                                                        </Telerik:RadCalendarDay>
                                                    </SpecialDays>
                                                </Calendar>
                                                <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                                                    <ClientEvents OnFocus="Dob_Popup" />
                                                </DateInput>
                                                <DatePopupButton Visible="false"></DatePopupButton>
                                            </Telerik:RadDatePicker>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblGender" runat="server" Text="<%$ Resources:Strings,Gender %>"></asp:Label>
                                            </div>
                                            <asp:DropDownList ID="ddlGender" runat="server" AppendDataBoundItems="True" ClientIDMode="Static">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblCompany" runat="server" Text="<%$ Resources:Strings,Company %>"></asp:Label>
                                            </div>
                                            <asp:TextBox runat="server" ID="txtCompany" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblDocumentNo" runat="server" Text="<%$ Resources:Strings,DocumentNo %>"></asp:Label>
                                            </div>
                                            <asp:TextBox runat="server" ID="txtDocNo" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblIssueDate" runat="server" Text="<%$ Resources:Strings,IssueDate %>"><span>(dd/mm/yyyy)</span></asp:Label>
                                            </div>
                                            <Telerik:RadDatePicker ID="txtIssueDate" runat="server" TabIndex="1" MinDate="1900-01-01" ClientIDMode="Static"
                                                Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                                WrapperTableSummary="Table holding date picker control for selection of dates.">
                                                <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                    <SpecialDays>
                                                        <Telerik:RadCalendarDay Repeatable="Today" Date="">
                                                            <ItemStyle CssClass="rcToday" />
                                                        </Telerik:RadCalendarDay>
                                                    </SpecialDays>
                                                </Calendar>
                                                <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                                                    <ClientEvents OnFocus="IssuDate_Popup" />
                                                </DateInput>
                                                <DatePopupButton Visible="false"></DatePopupButton>
                                            </Telerik:RadDatePicker>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblExpiryDate" runat="server" Text="<%$ Resources:Strings,ExpiryDate %>"></asp:Label>
                                            </div>
                                            <Telerik:RadDatePicker ID="txtExpiryDate" runat="server" TabIndex="1" MinDate="1900-01-01" ClientIDMode="Static"
                                                Culture="en-US" HiddenInputTitleAttibute="Visually hidden input created for functionality purposes."
                                                WrapperTableSummary="Table holding date picker control for selection of dates.">
                                                <Calendar UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" ViewSelectorText="x">
                                                    <SpecialDays>
                                                        <Telerik:RadCalendarDay Repeatable="Today" Date="">
                                                            <ItemStyle CssClass="rcToday" />
                                                        </Telerik:RadCalendarDay>
                                                    </SpecialDays>
                                                </Calendar>
                                                <DateInput DisplayDateFormat="dd/MM/yyyy" DateFormat="dd/MM/yyyy" TabIndex="1" LabelWidth="64px">
                                                    <ClientEvents OnFocus="ExpiryDate_Popup" />
                                                </DateInput>
                                                <DatePopupButton Visible="false"></DatePopupButton>
                                            </Telerik:RadDatePicker>
                                        </div>
                                        <div id="divResidencyNumber" class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblResidencyNumber" runat="server" Text="<%$ Resources:Strings,ResidencyNo %>"></asp:Label>
                                            </div>
                                            <asp:TextBox runat="server" ID="txtResidencyNumber" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div id="divCardNo" class="col-md-3">
                                            <div class="pull-left">
                                                <asp:Label ID="lblCardNo" runat="server" Text="<%$ Resources:Strings,CardNo %>"></asp:Label>
                                            </div>
                                            <asp:TextBox runat="server" ID="txtCardNo" ClientIDMode="Static"></asp:TextBox>
                                        </div>
                                        <div class="col-md-3">
                                            <asp:Panel ID="pnlAccessCardNo" runat="server" Visible="false">
                                                <div class="row">
                                                    <div class="col-md-12">
                                                        <div class="pull-left">
                                                            <asp:Label ID="lblAccessCardNo" runat="server" Text="<%$ Resources:Strings,AccessCardNo %>"></asp:Label>
                                                        </div>
                                                        <asp:TextBox ID="txtAccessCardNo" runat="server"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </asp:Panel>
                                        </div>
                                    </div>
                               
                                </div>
                            </div>
                        </div>
                    </div>
                </div>


                <div class="space"></div>
                <div class="row">
                    <div class="col-md-6">
                        <asp:Button ID="btnSaveNew" SkinID="Save" CssClass="btn btn-default btn-sml Bt-Save" runat="server" Style="margin-top: 0px;" Text="<%$ Resources:Strings,Submit %>" ValidationGroup="CheckIn" OnClientClick="return hfEnableOtherDocumentsConfirmMessage();" />
                    </div>
                </div>
            </div>
            </div>
            </div>
            </div>
            <asp:HiddenField ID="hfEnableOtherDocuments" runat="server" ClientIDMode="Static" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <script src="../assets/js/VipDashBoardCheckIn.js"></script>
    <script src="../assets/js/EIDAReader.js"></script>
</asp:Content>

