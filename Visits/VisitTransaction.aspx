<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="VisitTransaction.aspx.vb" Inherits="VisitTransaction" Theme="SvTheme" Culture="auto" UICulture="auto" %>
<%@ Register src="~/UserControls/VisitTransSearch.ascx" tagname="VisitTransSearch" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:VisitTransSearch ID="VisitTransSearch1" runat="server" />
</asp:Content>

