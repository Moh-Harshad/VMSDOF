<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme"
    AutoEventWireup="false" CodeFile="ApprovalGroups.aspx.vb" Inherits="Security_UserGroups" %>

<%@ Import Namespace="SmartV.UTILITIES" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel mb-0">
                <div class="row">
                    <div class="col-md-6">
                        <asp:Label ID="lblNameAr" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,ArabicName %>"></asp:Label>
                        <asp:TextBox ID="txtSearchArName" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-6">
                        <asp:Label ID="lblNameEn" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,EnglishName %>"></asp:Label>
                        <asp:TextBox ID="txtSearchNameEn" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">

                            <li>
                                <a href="AddApprovalGroups.aspx" class="btn-primary-sub Bt-Add add-bt-middle">
                                    <%= Resources.Strings.Add %>
                                </a>
                            </li>
                            <li>
                                <asp:Button ID="btnDel" runat="server" SkinID="Delete" Text="<%$ Resources:Strings,btnDelete %>" />
                            </li>
                            <li>
                                <asp:Button ID="btnSearch" runat="server" SkinID="Search" Text="<%$ Resources:Strings,btnSearch %>" />
                            </li>
                            <li>
                                <asp:Button ID="btnClear" runat="server" SkinID="Clear" Text="<%$ Resources:Strings,btnClear %>" />
                            </li>
                        </ul>
                    </div>

                </div>

            </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="table-responsive coloricon visit-table-block">
                        <asp:GridView ID="gvGroups" runat="server" AllowPaging="True" AutoGenerateColumns="False" AllowSorting="true" Width="100%">
                            <PagerStyle CssClass="pgr" />
                            <Columns>
                                <asp:TemplateField HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkGroup" runat="server" Text="&nbsp;" CssClass="Checkbox" meta:resourcekey="chkGroupResource1" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="20px"></HeaderStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1">
                                            <tr>
                                                <td style="border-width: 0px;">
                                                    <asp:ImageButton ID="imgViewData" runat="server" ImageUrl="../UserControls/img/View.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgView %>" CommandName="View" CommandArgument='<%# Eval("ApprovalGroupID") %>' />
                                                </td>
                                                <td style="border-width: 0px;">
                                                    <asp:ImageButton ID="imgEdit" runat="server" ImageUrl="../UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%# Eval("ApprovalGroupID") %>' />
                                                </td>
                                                <td style="border-width: 0px;">
                                                    <asp:ImageButton ID="imgDelete" runat="server" ImageUrl="../UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%# Eval("ApprovalGroupID") %>' />
                                                    <asp:HiddenField ID="hfApprovalGroupID" runat="server" Value='<%#Eval("ApprovalGroupID") %>' />
                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="#" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex + 1%>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField SortExpression="Desc_En" HeaderText="<%$ Resources:Strings,EnglishName %>">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEngname" runat="server" Text='<%# DataBinder.Eval(Container,"DataItem.Desc_En") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField SortExpression="Desc_Ar" HeaderText="<%$ Resources:Strings,ArabicName %>">
                                    <ItemTemplate>
                                        <asp:Label ID="lblArname" CssClass="grdlblArabic" runat="server" Text='<%# Eval("Desc_Ar") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
            </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
