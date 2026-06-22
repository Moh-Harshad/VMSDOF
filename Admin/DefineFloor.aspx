<%@ Page Title="" Language="VB" Theme="SvTheme" MasterPageFile="~/Default/DefaultMaster.master"
    AutoEventWireup="false" CodeFile="DefineFloor.aspx.vb" Inherits="Admin_Definefloor" %>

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
                        <asp:Label ID="lblGroupName" runat="server" CssClass="Profiletitletxt" Text="<%$Resources:Strings, Groups %>"></asp:Label>
                        <asp:DropDownList ID="ddlGroup" runat="server" AppendDataBoundItems="true" AutoPostBack="true"></asp:DropDownList>
                    </div>

                    <div class="col-md-3">
                        <asp:Label ID="lblBuilding" runat="server" CssClass="normaltxt" Text="<%$Resources:Strings, Building %>"></asp:Label>
                        <asp:DropDownList ID="ddlsearchBuilding" runat="server" AppendDataBoundItems="true">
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

                </div>

                <div class="row">
                    
                    <div class="col-md-2 martl-3-20">
                        <asp:CheckBox ID="chkSearchActive" runat="server" Checked="True" Text="<%$Resources:Strings, Active %>" />
                    </div>
                    <div class="col-lg-12">
                        <ul class="list-inline btn-list-block-sub">
                            <li>
                                <a href="AddFloor.aspx" class="btn-primary-sub Bt-Add add-bt-middle">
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
                            <asp:GridView ID="gvFloors" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" Width="100%">
                                <PagerStyle CssClass="pgr" />
                                <Columns>
                                    <asp:TemplateField HeaderStyle-Width="20px">
                                        <ItemTemplate>
                                            <asp:CheckBox ID="chkMofa" Text=" " runat="server" meta:resourcekey="chkUserResource1" />
                                        </ItemTemplate>
                                        <HeaderStyle Width="20px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField ItemStyle-HorizontalAlign="Center" ItemStyle-Width="80px">
                                        <ItemTemplate>
                                            <table cellpadding="1" cellspacing="1" border="0" class="icons-tables-tr">
                                                <tr>
                                                    <td>
                                                        <div class="td-i1">
                                                        <asp:ImageButton ID="imgViewData" runat="server" ImageUrl="../UserControls/img/View.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgView %>" CommandName="View" CommandArgument='<%# Eval("FloorID") %>' />
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="td-i1">
                                                        <asp:ImageButton ID="imgEdit" runat="server" ImageUrl="../UserControls/img/edit.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,imgEdit %>" CommandName="Upd" CommandArgument='<%# Eval("FloorID") %>' />
                                                        </div>
                                                    </td>
                                                    <td>
                                                        <div class="td-i1">
                                                        <asp:ImageButton ID="imgDelete" runat="server" ImageUrl="../UserControls/img/deleten.png" CssClass="Imagebtn" ToolTip="<%$ Resources:Strings,ImgDel %>" CommandName="Del" CommandArgument='<%# Eval("FloorID") %>' />
                                                        <asp:HiddenField ID="hfFloorID" runat="server" Value='<%#Eval("FloorID") %>' />
                                                            </div>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="CompanyGroupDesc" HeaderText="<%$Resources:Strings, Groups %>" SortExpression="CompanyGroup" />
                                    <asp:BoundField DataField="DescEn" HeaderText="<%$Resources:Strings, EnglishName %>" SortExpression="DescEn" />
                                    <asp:BoundField DataField="DescAr" HeaderText="<%$Resources:Strings, ArabicName %>" SortExpression="DescAr" />
                                    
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
