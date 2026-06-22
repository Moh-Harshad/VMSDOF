<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="VisitTransactionDetails.aspx.vb" Inherits="VisitTransactionDetails" Theme="SvTheme" Culture="auto" UICulture="auto" %>
<%@ Register Src="~/UserControls/VisitTrans.ascx" TagName="VisitTrans" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<%@ Register Src="~/UserControls/VisitHeader.ascx" TagName="visitheader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PageHeader ID="PageHeader1" runat="server" />
    <div class="Svpanel">
    <uc1:visitheader ID="VisitHeader1" runat="server"></uc1:visitheader>
    <uc1:VisitTrans ID="VisitTrans1" runat="server"></uc1:VisitTrans>    
    </div>
</asp:Content>

