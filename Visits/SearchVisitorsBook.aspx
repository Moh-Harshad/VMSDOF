<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="SearchVisitorsBook.aspx.vb" Inherits="Visits_SearchVisitorsABook" %>
<%@ Register src="~/UserControls/SearchVisitorBook.ascx" tagname="VisitBookSearch" tagprefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<uc1:VisitBookSearch ID="SearchAll1" runat="server" />
</asp:Content>

