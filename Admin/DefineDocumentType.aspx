<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master" AutoEventWireup="false" CodeFile="DefineDocumentType.aspx.vb" Inherits="Admin_DefineDocumentType" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="~/UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>


            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel mb-0">
                <div class="row">
                    <div class="col-md-5">
                        <asp:Label ID="lblEnglishName" runat="server" CssClass="normaltxt" Text="<%$ Resources:Strings,EnglishName %>"></asp:Label>
                        <asp:TextBox ID="txtEnglishName" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-5">
                        <asp:Label ID="lblArabicName" runat="server" CssClass="normaltxt" Text="<%$ Resources:Strings,ArabicName %>"></asp:Label>
                        <asp:TextBox ID="txtArabicName" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-2 mar-35">
                        <asp:Label ID="Label4" runat="server">&nbsp;</asp:Label>
                        <asp:CheckBox ID="chkSearchActive" runat="server" Checked="True" CssClass="Profiletitletxt" TabIndex="1" Text="<%$ Resources:Strings,Active %>" />

                    </div>
                    <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">
                            <li>
                                <a href="AddDocumentType.aspx" class="btn-primary-sub Bt-Add add-bt-middle">
                                    <%= Resources.Strings.Add %>
                                </a>
                            </li>
                            <li>
                                <asp:Button ID="lnkDelete" runat="server" SkinID="Delete" Text="<%$ Resources:Strings,btnDelete %>" />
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
            <div class="table-responsive coloricon visit-table-block mar-minus-5">
                <asp:GridView ID="gvDoc" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" Width="100%" >
                    <Columns>
                        <asp:TemplateField HeaderStyle-Width="20px">
                            <ItemTemplate>
                                <asp:CheckBox Text=" " ID="chkDoc" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                            <ItemTemplate>
                                <table cellpadding="1" cellspacing="1" border="0" class="icons-tables-tr">
                                    <tr>
                                        <td class="td-i1">
                                            <asp:ImageButton ID="btnView" runat="server" ImageUrl="../UserControls/img/View.png" ToolTip="<%$ Resources:Strings,imgView %>" CommandName="View" CommandArgument='<%#Eval("Doc_ID") %>' />
                                        </td>
                                        <td class="td-i1">
                                            <asp:ImageButton ID="btnUpd" runat="server" ImageUrl="../UserControls/img/edit.png" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%#Eval("Doc_ID") %>' />
                                        </td>
                                        <td class="td-i1">
                                            <asp:ImageButton ID="btnDel" runat="server" ImageUrl="../UserControls/img/deleten.png" ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%#Eval("Doc_ID") %>' />
                                            <asp:HiddenField ID="hfDocID" runat="server" Value='<%#Eval("Doc_ID") %>' />
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="20px">
                            <ItemTemplate>
                                <%#Container.DataItemIndex + 1%>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="DocumentNameAr" SortExpression="DocumentNameAr" HeaderText="<%$ Resources:Strings,ArabicName %>" />
                        <asp:BoundField DataField="DocumentNameEn" SortExpression="DocumentNameEn" HeaderText="<%$ Resources:Strings,EnglishName %>" />
                        <asp:BoundField DataField="Active" SortExpression="Active" HeaderText="<%$ Resources:Strings,Active %>" />
                    </Columns>
                </asp:GridView>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

