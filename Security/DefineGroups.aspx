<%@ Page Title="" Language="VB" MasterPageFile="~/Default/DefaultMaster.master" Theme="SvTheme"
    AutoEventWireup="false" CodeFile="DefineGroups.aspx.vb" Inherits="Security_DefineGroups" %>

<%@ Import Namespace="SmartV.UTILITIES" %>
<%@ Register Src="../UserControls/PageHeader.ascx" TagName="PageHeader" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript">
        function ShowUsers() {
            HideModalBackground();
            $('#divUsers').modal('show');
            $("#divUsers").appendTo("body");
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <uc1:PageHeader ID="PageHeader1" runat="server" />

            <div class="Svpanel mb-0">
                <div class="row">
                    <div class="col-md-5">
                        <asp:Label ID="lblNameAr" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,ArabicName %>"></asp:Label>
                        <asp:TextBox ID="txtNameAr" runat="server" Width="209px" CssClass="txtboxar" TabIndex="1"></asp:TextBox>

                    </div>
                    <div class="col-md-5">
                        <asp:Label ID="lblNameEn" runat="server" CssClass="Profiletitletxt" Text="<%$ Resources:Strings,EnglishName %>"></asp:Label>
                        <asp:TextBox ID="txtNameEn" runat="server" TabIndex="1" CssClass="txtbox"></asp:TextBox>

                    </div>

                    <div class="col-md-2 mar-40">
                        <asp:Label ID="Label3" runat="server" Text=""> </asp:Label>
                        <asp:CheckBox ID="chkSearchActive" runat="server" Checked="True" CssClass="Profiletitletxt" TabIndex="1" Text="<%$ Resources:Strings,Active %>" />
                    </div>
                    <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">
                            <li>
                                <a href="AddDefineGroups.aspx" class="btn-primary-sub Bt-Add add-bt-middle">
                                    <%= Resources.Strings.Add %>
                                </a>
                            </li>
                            <li>
                                <asp:Button ID="btnDelete" runat="server" SkinID="Delete" Text="<%$ Resources:Strings,btnDelete %>" />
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
                            <asp:GridView ID="gvGroups" runat="server" AllowPaging="True" AutoGenerateColumns="False" AllowSorting="true" Width="100%" CssClass="mGrid">
                                <PagerStyle CssClass="pgr" />
                                <AlternatingRowStyle CssClass="alt" />
                                <Columns>
                                    <asp:TemplateField HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkGroup" runat="server" Text="&nbsp;" CssClass="Checkbox" />
                                            <asp:HiddenField ID="hfGroupID" runat="server" Value='<%#Eval("GroupID") %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <table class="icons-tables-tr" cellpadding="1" cellspacing="1">
                                                <tr>
                                                    <td>
                                                        <div class="td-i1">
                                                            <asp:ImageButton ID="imgViewData" runat="server" ImageUrl="~/UserControls/img/View.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgView %>" CommandName="View" CommandArgument='<%#Eval("GroupID") %>' />
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="td-i1">
                                                            <asp:ImageButton ID="imgEdit" runat="server" ImageUrl="~/UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%#Eval("GroupID") %>' />
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="td-i1">
                                                            <asp:ImageButton ID="imgDelete" runat="server" ImageUrl="~/UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%#Eval("GroupID") %>' />
                                                        </div>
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
                                    <asp:BoundField DataField="Desc_En" SortExpression="Desc_En" HeaderText="<%$ Resources:Strings,EnglishName %>" />
                                    <asp:BoundField DataField="Desc_Ar" SortExpression="Desc_Ar" HeaderText="<%$ Resources:Strings,ArabicName %>" />
                                    <asp:TemplateField HeaderText="<%$ Resources:Strings,Status %>" SortExpression="Status">
                                        <ItemTemplate>
                                            <asp:Label ID="lblStatus" runat="server"  Text='<%#IIf(Eval("Status") = 0, Resources.Strings.NotActive, Resources.Strings.Active) %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="imgViewUser" runat="server" ImageUrl="~/UserControls/img/users.png" CssClass="Imagebtn" meta:resourcekey="lnkViewUserResource1" CommandName="ViewUsers" CommandArgument='<%#Eval("GroupID") %>' />
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
            <div id="divUsers" class="modal fade" role="dialog">
                <div class="modal-dialog">
                    <!-- Modal content-->
                    <div class="modal-content">
                        <div class="modal-header file-upload-header">
                            <button type="button" class="close" data-dismiss="modal">&times;</button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-xs-12">
                                    <div class="table-responsive coloricon visit-table-block mar-minus-10 rd-block-visit groups-table">
                                    <asp:GridView ID="gvUsers" runat="server" AllowPaging="True" AllowSorting="false" PageSize="5" AutoGenerateColumns="False" CssClass="mGrid_1" PagerStyle-CssClass="pgr" Width="100%">
                                        <RowStyle CssClass="raw" />
                                        <EmptyDataRowStyle CssClass="Emptygrd" ForeColor="Red" HorizontalAlign="Center" />
                                        <Columns>
                                            <asp:TemplateField SortExpression="UserID" HeaderText="#" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <%#Container.DataItemIndex + 1%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:BoundField DataField="UserID" SortExpression="UserID" HeaderText="<%$ Resources:Strings,UserID %>" />
                                            <asp:BoundField DataField="User_FullName" SortExpression="User_FullName" HeaderText="<%$ Resources:Strings,EnglishName %>" />
                                            <asp:BoundField DataField="UserEmail" SortExpression="UserEmail" HeaderText="<%$ Resources:Strings,Email %>" />
                                            <asp:BoundField DataField="PhoneNo" SortExpression="PhoneNo" HeaderText="<%$ Resources:Strings,MobileNo %>" />
                                            <asp:BoundField DataField="UserType" SortExpression="UserType" HeaderText="<%$ Resources:Strings,UserType %>" />
                                        </Columns>
                                        <EmptyDataTemplate>
                                            <div class="no-notification">
                                                <asp:Label ID="lblNoData" runat="server" Text="<%$ Resources:Strings,NoData %>"></asp:Label>
                                            </div>
                                        </EmptyDataTemplate>
                                        <PagerStyle CssClass="pgr"></PagerStyle>
                                    </asp:GridView>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
