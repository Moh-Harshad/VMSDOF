<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme" AutoEventWireup="false" CodeFile="DefineKioskMessage.aspx.vb" Inherits="Admin_DefineKioskMessage" %>

<%@ Register Src="~/UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel mb-0">
                <div class="row">
                    <div class="col-md-3">
                        <asp:Label ID="lblCompanyGroup" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                        <asp:DropDownList ID="ddlCompanyGroup" runat="server" Width="320px" TabIndex="1" CssClass="dropDwonListblack" AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">
                            <li>
                                <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="<%$ Resources:Strings,btnSearch %>" />
                            </li>
                        </ul>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="table-responsive coloricon visit-table-block">
                        <asp:GridView ID="gvMessage" runat="server" AllowPaging="True" AutoGenerateColumns="False" Width="100%">
                            <PagerStyle CssClass="pgr" />
                            <Columns>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" class="icons-tables-tr">
                                            <tr>
                                                <td>
                                                    <div class="td-i1">
                                                        <asp:ImageButton ID="imgEdit" runat="server" ImageUrl="../UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%# Eval("MessageID") %>' />
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                                <asp:BoundField DataField="CompanyName" HeaderText="<%$Resources:Strings, Groups %>" SortExpression="CompanyName" />
                                <asp:BoundField DataField="TitleEn" HeaderText="<%$Resources:Strings, EnglishName %>" SortExpression="TitleEn" />
                                <asp:BoundField DataField="TitleAr" HeaderText="<%$Resources:Strings, ArabicName %>" SortExpression="TitleAr" />

                            </Columns>
                            <RowStyle CssClass="raw" />
                            <SelectedRowStyle BackColor="GrayText" />
                        </asp:GridView>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>


