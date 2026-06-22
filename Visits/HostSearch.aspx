<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false"
    CodeFile="HostSearch.aspx.vb" Inherits="Visits_HostSearch" Theme="SvTheme" Culture="auto"
    UICulture="auto" %>
<%@ Register Src="~/UserControls/visitfollowup.ascx" TagName="visitfollowup" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <uc1:visitfollowup ID="visitfollowup1" runat="server" />
</asp:Content>
