<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="DefineUsers.aspx.vb" Inherits="Security_DefineUsers" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<%@ Import Namespace="SmartV.UTILITIES" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />
            <div class="Svpanel mb-0">
                <div class="row">
                    <div class="col-md-3">
                        <asp:Label ID="lblUserID" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, UserID %>"></asp:Label>
                        <asp:TextBox ID="txtUserID" runat="server" TabIndex="1"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblName" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, FullName %>"></asp:Label>
                        <asp:TextBox ID="txtFullName" runat="server" TabIndex="2"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblUserType" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, UserType %>"></asp:Label>
                        <asp:DropDownList ID="ddlUserType" runat="server" TabIndex="3" CssClass="dropDwonListblack"
                            AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblPrivilagesGroups" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, PrivilagesGroups %>"></asp:Label>
                        <asp:DropDownList ID="ddlGroups" runat="server" TabIndex="4" CssClass="dropDwonListblack"
                            AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblCompanyGroup" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                        <asp:DropDownList ID="ddlCompanyGroup" runat="server" TabIndex="5" CssClass="dropDwonListblack" AppendDataBoundItems="true" AutoPostBack="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblbuilding" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Building %>"></asp:Label>
                        <asp:DropDownList ID="ddlbuilding" runat="server" CssClass="dropDwonListblack" AppendDataBoundItems="true"
                            TabIndex="6">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblSection" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, Function %>"></asp:Label>
                        <asp:DropDownList ID="ddlSection" runat="server" TabIndex="7" CssClass="dropDwonListblack"
                            AutoPostBack="true" AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblDivision" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, Division %>"></asp:Label>
                        <asp:DropDownList ID="ddlDivision" runat="server" TabIndex="8" CssClass="dropDwonListblack"
                            AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblEmail" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, Email %>"></asp:Label>
                        <asp:TextBox ID="txtEmail" runat="server" TabIndex="9"></asp:TextBox>
                    </div>

                    <div class="col-md-2 mar-t45 text-center">
                        <asp:CheckBox ID="chkSearchActive" Text="<%$ Resources:Strings,Active %>" runat="server" Checked="True" CssClass="Profiletitletxt" />
                    </div>
                    <div class="col-md-2 mar-t45 text-center">
                        <asp:CheckBox ID="chkIsEvs" Text="<%$ Resources:Strings,IsEvs %>" runat="server" CssClass="Profiletitletxt" />
                    </div>
                    <div class="col-md-6 mar-t22">
                        <ul class="list-inline btn-list-block-sub">
                            <li>
                                <a href="AddUsers.aspx" class="btn-primary-sub Bt-Add add-bt-middle">
                                    <%= Resources.Strings.Add %>
                                </a>
                            </li>
                            <li>
                                <asp:Button ID="imgDelete" runat="server" SkinID="Delete" Text="<%$ Resources:Strings,btnDelete %>" />
                            </li>
                            <li>
                                <asp:Button ID="imgSearch" runat="server" SkinID="Search" Text="<%$ Resources:Strings,btnSearch %>" />
                            </li>
                            <li>
                                <asp:Button ID="imgClear" runat="server" SkinID="Clear" Text="<%$ Resources:Strings,btnClear %>" />
                            </li>
                        </ul>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <div class="table-responsive coloricon visit-table-block">
                        <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" CssClass="mGrid" AllowSorting="true" Width="100%">
                            <Columns>
                                <asp:TemplateField meta:resourcekey="TemplateFieldResource1" HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkUser" CssClass="ui-checkbox" runat="server" Text="&nbsp;" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="20px" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0">
                                            <tr>
                                                <td>
                                                    <asp:ImageButton ID="imgViewData" runat="server" ImageUrl="~/UserControls/img/View.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgView %>" CommandName="View" CommandArgument='<%#Eval("ID") %>' />
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="imgEdit" runat="server" ImageUrl="~/UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%#Eval("ID") %>' />
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="imgDelete" runat="server" ImageUrl="~/UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%#Eval("ID") %>' />
                                                    <asp:HiddenField ID="hfUserID" runat="server" Value='<%#Eval("ID") %>' />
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
                                    <HeaderStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="User_FullName" SortExpression="User_FullName" HeaderText="<%$ Resources:Strings,FullName %>" />
                                <asp:BoundField DataField="GROUPNAME" SortExpression="GROUPNAME" HeaderText="<%$ Resources:Strings,PrivilagesGroups %>" />
                                <asp:BoundField DataField="LoginName" SortExpression="LoginName" HeaderText="<%$ Resources:Strings,UserID %>" />
                                <asp:BoundField DataField="UserEmail" SortExpression="UserEmail" HeaderText="<%$ Resources:Strings,Email %>" />
                                <asp:BoundField DataField="UserTypeName" SortExpression="UserTypeName" HeaderText="<%$ Resources:Strings,UserType %>" />
                                <asp:TemplateField SortExpression="UserStatus" HeaderText="<%$ Resources:Strings,Active %>">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUserStatus" runat="server"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <asp:Repeater ID="rptPager" runat="server">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkPage" runat="server" CssClass="PagerStyler" Text='<%#Eval("Text") %>' CommandArgument='<%# Eval("Value") %>' Enabled='<%# Eval("Enabled") %>' CommandName="Paging"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </div>

        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
