<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="DefineRooms.aspx.vb" Inherits="Admin_DefineRooms" %>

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
                    <div class="col-md-3">
                        <asp:Label ID="lblCompanyGroup" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                        <asp:DropDownList ID="ddlCompanyGroup" runat="server" AppendDataBoundItems="true" AutoPostBack="True">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblBuilding" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Building %>"></asp:Label>
                        <asp:DropDownList ID="ddlBuilding" runat="server" AutoPostBack="True" CssClass="dropDwonList" AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblFloor" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Floor %>"></asp:Label>
                        <asp:DropDownList ID="ddlFloor" runat="server" AutoPostBack="false" CssClass="dropDwonList" AppendDataBoundItems="true">
                        </asp:DropDownList>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblNameAr" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, ArabicName %>"></asp:Label>
                        <asp:TextBox ID="txtNameAr" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-3">
                        <asp:Label ID="lblNameEn" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, EnglishName %>"></asp:Label>
                        <asp:TextBox ID="txtNameEn" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-md-3  mar-40">
                        <asp:CheckBox ID="chkSearchActive" runat="server" Checked="True" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Active %>" />
                    </div>
                    <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">

                            <li>
                                <a href="AddRoom.aspx" class="btn-primary-sub Bt-Add add-bt-middle">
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
                    <div class="table-responsive coloricon visit-table-block mar-minus-10">
                        <asp:GridView ID="gvRooms" runat="server" AllowPaging="True" AllowSorting="True" Width="100%" AutoGenerateColumns="False">
                            <PagerStyle CssClass="pgr" />
                            <Columns>
                                <asp:TemplateField HeaderStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkRoom" Text=" " runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle Width="20px" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <table cellpadding="1" cellspacing="1" border="0" class="icons-tables-tr">
                                            <tr>
                                                <td>
                                                    <asp:ImageButton ID="btnView" runat="server" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/View.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgView %>" CommandName="View" CommandArgument='<%#Eval("ID") %>' />
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="btnUpd" runat="server" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%#Eval("ID") %>' />
                                                </td>
                                                <td>
                                                    <asp:ImageButton ID="btnDel" runat="server" ImageAlign="AbsMiddle" ImageUrl="../UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%#Eval("ID") %>' />
                                                    <asp:HiddenField ID="hfRoomID" runat="server" Value='<%#Eval("ID") %>' />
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
                                <asp:BoundField DataField="GroupDesc" SortExpression="GroupDesc" HeaderText="<%$Resources:Strings, Groups %>" />
                                <asp:BoundField DataField="bd" SortExpression="bd" HeaderText="<%$Resources:Strings, Building %>" />
                                <asp:BoundField DataField="DescAr" SortExpression="DescAr" HeaderText="<%$Resources:Strings, ArabicName %>" />
                                <asp:BoundField DataField="DescEn" SortExpression="DescEn" HeaderText="<%$Resources:Strings, EnglishName %>" />
                                <asp:BoundField DataField="Seq" SortExpression="Seq" HeaderText="<%$Resources:Strings, SequenceNumber %>" />
                                <asp:BoundField DataField="statusEn" SortExpression="statusEn" HeaderText="<%$Resources:Strings, Active %>" />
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
